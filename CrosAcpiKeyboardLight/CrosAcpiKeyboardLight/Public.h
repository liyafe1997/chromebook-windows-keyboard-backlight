/*++

Module Name:

    public.h

Abstract:

    This module contains the common declarations shared by driver
    and user applications.

Environment:

    user and kernel

--*/

#pragma once

//
// Define an Interface Guid so that apps can find the device and talk to it.
//

DEFINE_GUID (GUID_DEVINTERFACE_CrosAcpiKeyboardLight,
    0xd67bb707,0x26a6,0x4ca1,0x8d,0xcd,0x18,0x60,0xaf,0x77,0x02,0xd0);
// {d67bb707-26a6-4ca1-8dcd-1860af7702d0}

#define FILE_DEVICE_CROS_ACPI_KEYBOARD_LIGHT FILE_DEVICE_UNKNOWN

#define IOCTL_KBDLIGHT_GET CTL_CODE(           \
    FILE_DEVICE_CROS_ACPI_KEYBOARD_LIGHT,     \
    0x800,                                    \
    METHOD_BUFFERED,                          \
    FILE_READ_ACCESS)

#define IOCTL_KBDLIGHT_SET CTL_CODE(           \
    FILE_DEVICE_CROS_ACPI_KEYBOARD_LIGHT,     \
    0x801,                                    \
    METHOD_BUFFERED,                          \
    FILE_WRITE_ACCESS)

typedef struct _KBDLIGHT_BRIGHTNESS {
    ULONG Level;
} KBDLIGHT_BRIGHTNESS, *PKBDLIGHT_BRIGHTNESS;
