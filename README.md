# voidstrap-roblox

Configuration toolkit and **C# (.NET 8)** FastFlag preset validator for **Voidstrap (`KloBraticc/Voidstrap`)**—the open-source Bloxstrap-fork Roblox bootstrapper featuring a Fluent dark UI, safe **FastFlag Editor**, **Direct3D 11 / Vulkan** renderer selection, custom asset **Mods** (textures, cursors, audio, fonts), and **Discord Rich Presence** integration.
<img width="1100" height="720" alt="images1" src="https://github.com/user-attachments/assets/a9ac472a-c002-4bfe-bb7f-a894b2ab6f9a" />
<img width="1280" height="1000" alt="images2" src="https://github.com/user-attachments/assets/2537476b-d5ce-41d4-8422-ead2e31ccad8" />

> [!NOTE]
> Launcher configuration and FastFlag JSON validation helper only. Does not inject into or modify Roblox runtime memory.

<p align="center">
<img width="1071" height="693" alt="images3" src="https://github.com/user-attachments/assets/ce1bf3be-a068-4f31-91b8-a73567936203" />


## FastFlag Preset & Renderer Validator (C#)

- **ClientAppSettings Guard (`src/FastFlagValidator.cs`)** — validates `DFIntTaskSchedulerTargetFps`, checks mutual exclusion across `FFlagDebugGraphicsPreferVulkan` and `FFlagDebugGraphicsPreferD3D11`, and flags malformed FastFlag key prefixes before launch.
- **Starter Profile (`configs/voidstrap_flags.json`)** — clean JSON preset bundle for low-latency rendering, custom cursor themes, and Discord RPC status display.
<img width="802" height="632" alt="images4" src="https://github.com/user-attachments/assets/4d7bf418-6dd9-458e-b1e0-b73f8716b0ab" />

```bash
dotnet run --project VoidstrapTools.csproj -- configs/voidstrap_flags.json
```

<p align="center">
 <img width="812" height="548" alt="images5" src="https://github.com/user-attachments/assets/4e3f3c37-d3cf-43a4-b3f6-fbc15bf48146" />


## Installer Path & Cross-Platform Setup

Dedicated installer dialogs separate custom install paths, desktop/Start Menu shortcuts, and Roblox Studio channels cleanly without overwriting default client directories.

<p align="center">

