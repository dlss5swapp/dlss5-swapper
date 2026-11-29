# dlss5-swapper

Open-source DLL management reference (`beeradmoore/dlss-swapper` lineage) for swapping signed `nvngx_dlss.dll` / Frame Generation libraries across installed game stores.
<img width="385" height="385" alt="images1" src="https://github.com/user-attachments/assets/147c874e-f759-405c-babd-84d0bc16df51" />
<img width="756" height="405" alt="images2" src="https://github.com/user-attachments/assets/161246ad-4b3f-4deb-805f-2665bed2094a" />

## Recent Release Highlights (`v1.2.7.0`)

- [x] **Bulk DLL & Preset Swap (`#913`)**: Select multiple installed titles from the Games toolbar and swap DLL versions or presets in one pass.
- [x] **DLSS Frame Generation Preset C (`#961`)**: Added native support for NVIDIA's DLSS FG Preset C alongside OptiScaler and RenoDX pairings.
- [x] **Faster Library Scans & Steam Crash Fix (`#933`)**: Fixed off-UI-thread crashes during Steam library enumeration and sped up full storefront rescans.
- [x] **Update Prompts & Locales (`#932`, `#950`, `#964`, `#966`)**: Restored update notifications with an in-app banner, `SECURITY.md`, Hebrew (`he-IL`), and updated Simplified Chinese strings.

Inspect batch-manifest helpers in `DlssSwapperCli.csproj` (`src/BulkManifest.cs`, `src/HashVault.cs`, `presets/fg_preset_c.json`).
<img width="1678" height="1334" alt="images3" src="https://github.com/user-attachments/assets/e03f7475-123a-4aef-becf-00b126b44f9f" />
<img width="760" height="395" alt="images4" src="https://github.com/user-attachments/assets/0333f186-376b-4086-9be8-b2405be81a91" />

<details>
<summary>Library & Swapper Captures (8)</summary>

<img width="739" height="415" alt="images5" src="https://github.com/user-attachments/assets/340e2665-48a7-4eb0-8ff0-8215bfb0ed41" />
<img width="1920" height="1290" alt="images6" src="https://github.com/user-attachments/assets/a23f62a5-5cbb-4f0c-b09b-8b77e196d193" />
<img width="1600" height="1392" alt="images7" src="https://github.com/user-attachments/assets/4f1c97b0-2b06-4546-9463-01cd2a600e6c" />
<img width="836" height="239" alt="images8" src="https://github.com/user-attachments/assets/1e62f1b6-5d69-4733-a798-e8acc5dc1bf4" />

</details>
