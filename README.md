# ryujinx

High-accuracy **Nintendo Switch** emulator helper and **LDN / Vulkan** profile suite for **Ryujinx Avalonia**—covering owned-title room filtering, docked Amiibo emulation, multi-threaded shader compilation, and Nintendo Classics audio renderer checks.

<p align="center">
<img width="1280" height="1338" alt="images1" src="https://github.com/user-attachments/assets/a2b1b6f1-139d-475b-ab85-13f820b79543" />
<img width="1200" height="675" alt="images2" src="https://github.com/user-attachments/assets/96949326-d84c-40c5-9f30-13063eebc300" />


## Emulation & LDN Highlights

- **Vulkan & OpenGL Backends:** Low-overhead SPIR-V pipeline caching with async shader compilation.
- **LDN Room Viewer:** Filters active multiplayer lobbies by owned title IDs and hides locked or in-progress rooms.
- **Audio & Title Coverage:** Supports modern audio renderer revisions, docked Amiibo scanning, and custom mod directories.

<p align="center">
<img width="898" height="513" alt="images3" src="https://github.com/user-attachments/assets/fca5ac65-5482-4390-9320-7608e88d5482" />

<img width="739" height="415" alt="images4" src="https://github.com/user-attachments/assets/b99fe398-9bf0-498b-8aa8-cd6a4783962b" />

## Running the C# LDN & Cache Inspector

```bash
dotnet run --project RyujinxHelper.csproj -- --title-id 0100F2C0115B6000
```

<p align="center">
<img width="1200" height="675" alt="images5" src="https://github.com/user-attachments/assets/8219f4b6-00c9-4ec5-8b49-246c0b5ea796" />
<img width="1300" height="855" alt="images6" src="https://github.com/user-attachments/assets/7ed404fc-fd7d-4a08-befc-834821305f5a" />
