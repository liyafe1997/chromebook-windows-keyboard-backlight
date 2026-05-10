using Microsoft.Win32.SafeHandles;
using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace CrosKeyboardBacklightUser
{
    internal sealed class KeyboardBacklightDevice : IDisposable
    {
        private static readonly Guid DeviceInterfaceGuid =
            new Guid("d67bb707-26a6-4ca1-8dcd-1860af7702d0");

        private const uint GenericRead = 0x80000000;
        private const uint GenericWrite = 0x40000000;
        private const uint FileShareRead = 0x00000001;
        private const uint FileShareWrite = 0x00000002;
        private const uint OpenExisting = 3;
        private const uint DigcfPresent = 0x00000002;
        private const uint DigcfDeviceInterface = 0x00000010;
        private const int InvalidHandleValue = -1;

        private static readonly uint IoctlKeyboardLightGet = CtlCode(0x00000022, 0x800, 0, 0x0001);
        private static readonly uint IoctlKeyboardLightSet = CtlCode(0x00000022, 0x801, 0, 0x0002);

        private SafeFileHandle _deviceHandle;

        public KeyboardBacklightDevice()
        {
            string devicePath = FindDevicePath();
            _deviceHandle = CreateFile(
                devicePath,
                GenericRead | GenericWrite,
                FileShareRead | FileShareWrite,
                IntPtr.Zero,
                OpenExisting,
                0,
                IntPtr.Zero);

            if (_deviceHandle.IsInvalid)
            {
                throw new Win32Exception(Marshal.GetLastWin32Error(), "Failed to open the keyboard backlight device.");
            }
        }

        public uint GetBrightness()
        {
            EnsureNotDisposed();

            KbdLightBrightness output;
            uint bytesReturned;
            bool result = DeviceIoControl(
                _deviceHandle,
                IoctlKeyboardLightGet,
                IntPtr.Zero,
                0,
                out output,
                (uint)Marshal.SizeOf(typeof(KbdLightBrightness)),
                out bytesReturned,
                IntPtr.Zero);

            if (!result)
            {
                throw new Win32Exception(Marshal.GetLastWin32Error(), "Failed to read the keyboard backlight brightness.");
            }

            return output.Level;
        }

        public void SetBrightness(uint level)
        {
            EnsureNotDisposed();

            KbdLightBrightness input = new KbdLightBrightness
            {
                Level = level > 100 ? 100u : level
            };

            uint bytesReturned;
            bool result = DeviceIoControl(
                _deviceHandle,
                IoctlKeyboardLightSet,
                ref input,
                (uint)Marshal.SizeOf(typeof(KbdLightBrightness)),
                IntPtr.Zero,
                0,
                out bytesReturned,
                IntPtr.Zero);

            if (!result)
            {
                throw new Win32Exception(Marshal.GetLastWin32Error(), "Failed to set the keyboard backlight brightness.");
            }
        }

        public void Dispose()
        {
            if (_deviceHandle != null && !_deviceHandle.IsClosed)
            {
                _deviceHandle.Dispose();
            }
        }

        private static string FindDevicePath()
        {
            Guid interfaceGuid = DeviceInterfaceGuid;
            IntPtr deviceInfoSet = SetupDiGetClassDevs(
                ref interfaceGuid,
                IntPtr.Zero,
                IntPtr.Zero,
                DigcfPresent | DigcfDeviceInterface);

            if (deviceInfoSet == IntPtr.Zero || deviceInfoSet.ToInt64() == InvalidHandleValue)
            {
                throw new Win32Exception(Marshal.GetLastWin32Error(), "Failed to enumerate keyboard backlight devices.");
            }

            try
            {
                SP_DEVICE_INTERFACE_DATA interfaceData = new SP_DEVICE_INTERFACE_DATA();
                interfaceData.cbSize = Marshal.SizeOf(typeof(SP_DEVICE_INTERFACE_DATA));

                bool found = SetupDiEnumDeviceInterfaces(
                    deviceInfoSet,
                    IntPtr.Zero,
                    ref interfaceGuid,
                    0,
                    ref interfaceData);

                if (!found)
                {
                    throw new Win32Exception(Marshal.GetLastWin32Error(), "The keyboard backlight device interface was not found.\nMake sure you have the kernel driver \"CrosAcpiKeyboardLight\" installed to the device ACPI\\GOOG0002");
                }

                uint requiredSize = 0;
                SetupDiGetDeviceInterfaceDetail(
                    deviceInfoSet,
                    ref interfaceData,
                    IntPtr.Zero,
                    0,
                    out requiredSize,
                    IntPtr.Zero);

                IntPtr detailBuffer = Marshal.AllocHGlobal((int)requiredSize);
                try
                {
                    int cbSize = IntPtr.Size == 8 ? 8 : 6;
                    Marshal.WriteInt32(detailBuffer, cbSize);

                    bool detailResult = SetupDiGetDeviceInterfaceDetail(
                        deviceInfoSet,
                        ref interfaceData,
                        detailBuffer,
                        requiredSize,
                        out requiredSize,
                        IntPtr.Zero);

                    if (!detailResult)
                    {
                        throw new Win32Exception(Marshal.GetLastWin32Error(), "Failed to resolve the keyboard backlight device path.");
                    }

                    IntPtr devicePathPtr = IntPtr.Add(detailBuffer, 4);
                    return Marshal.PtrToStringAuto(devicePathPtr);
                }
                finally
                {
                    Marshal.FreeHGlobal(detailBuffer);
                }
            }
            finally
            {
                SetupDiDestroyDeviceInfoList(deviceInfoSet);
            }
        }

        private void EnsureNotDisposed()
        {
            if (_deviceHandle == null || _deviceHandle.IsInvalid || _deviceHandle.IsClosed)
            {
                throw new ObjectDisposedException(nameof(KeyboardBacklightDevice));
            }
        }

        private static uint CtlCode(uint deviceType, uint function, uint method, uint access)
        {
            return (deviceType << 16) | (access << 14) | (function << 2) | method;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct KbdLightBrightness
        {
            public uint Level;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct SP_DEVICE_INTERFACE_DATA
        {
            public int cbSize;
            public Guid InterfaceClassGuid;
            public int Flags;
            public IntPtr Reserved;
        }

        [DllImport("setupapi.dll", SetLastError = true)]
        private static extern IntPtr SetupDiGetClassDevs(
            ref Guid classGuid,
            IntPtr enumerator,
            IntPtr hwndParent,
            uint flags);

        [DllImport("setupapi.dll", SetLastError = true)]
        private static extern bool SetupDiEnumDeviceInterfaces(
            IntPtr deviceInfoSet,
            IntPtr deviceInfoData,
            ref Guid interfaceClassGuid,
            uint memberIndex,
            ref SP_DEVICE_INTERFACE_DATA deviceInterfaceData);

        [DllImport("setupapi.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern bool SetupDiGetDeviceInterfaceDetail(
            IntPtr deviceInfoSet,
            ref SP_DEVICE_INTERFACE_DATA deviceInterfaceData,
            IntPtr deviceInterfaceDetailData,
            uint deviceInterfaceDetailDataSize,
            out uint requiredSize,
            IntPtr deviceInfoData);

        [DllImport("setupapi.dll", SetLastError = true)]
        private static extern bool SetupDiDestroyDeviceInfoList(IntPtr deviceInfoSet);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern SafeFileHandle CreateFile(
            string fileName,
            uint desiredAccess,
            uint shareMode,
            IntPtr securityAttributes,
            uint creationDisposition,
            uint flagsAndAttributes,
            IntPtr templateFile);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool DeviceIoControl(
            SafeFileHandle device,
            uint ioControlCode,
            IntPtr inBuffer,
            uint inBufferSize,
            out KbdLightBrightness outBuffer,
            uint outBufferSize,
            out uint bytesReturned,
            IntPtr overlapped);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool DeviceIoControl(
            SafeFileHandle device,
            uint ioControlCode,
            ref KbdLightBrightness inBuffer,
            uint inBufferSize,
            IntPtr outBuffer,
            uint outBufferSize,
            out uint bytesReturned,
            IntPtr overlapped);
    }
}
