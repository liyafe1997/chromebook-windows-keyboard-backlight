If Coolstar's driver doesn't work for you, you can try this one.

### CrosAcpiKeyboardLight

`CrosAcpiKeyboardLight` is the kernel driver. Should be install to the `ACPI\GOOG0002` device.

<img width="487" height="558" alt="{286A59C0-8FB7-41F6-9183-99C0A3D1BB27}" src="https://github.com/user-attachments/assets/062f2e13-126c-474d-847e-20fe810b5667" />


It calls `\_SB.KBLT.KBQC` / `\_SB.KBLT.KBCM` ACPI methods to get/set keyboard backlight brightness, and expose `IOCTL_KBDLIGHT_GET` and `IOCTL_KBDLIGHT_SET` to the userland.


### CrosKeyboardBacklightUser
Simple C# Winform program to communicate the above kernel driver, to get/set the backlight. Hot key is supported.

<img width="1276" height="498" alt="{F3751795-BDDD-4201-AC3A-B4954673588A}" src="https://github.com/user-attachments/assets/bb62d946-2aff-42fb-94ee-a2d2a10236f9" />
