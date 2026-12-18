# Project Bohemian

**A browser-playable forest horror game.**

Step into a dense woodland of tall pines, long shadows and drifting fog, and find
the old wooden house half-hidden among the trees. Project Bohemian runs entirely in
your browser — no install, no launcher, no account.

**▶ [Play in browser](https://nova-agent-code.github.io/Test/)** ·
**⬇ [Download the Web build](https://github.com/nova-agent-code/Test/releases/latest)**

![Project Bohemian gameplay](docs/preview.png)

---

## About

Project Bohemian is a first-person forest horror game built with **Unity 6** and the
**Universal Render Pipeline**, exported to **WebGL** so it can be played from any modern
browser. The forest, terrain, house, lighting and fog are all rendered live in the scene —
nothing is pre-rendered or faked.

This repository hosts the **release**: the GitHub Pages landing page, the deployment
workflow and the project documentation. The playable build itself is published through
**GitHub Releases** and served to visitors through **GitHub Pages**.

## Controls

### Desktop

| Action | Input |
| --- | --- |
| Move | `W` `A` `S` `D` or the arrow keys |
| Look | Mouse — click the view to capture the cursor |
| Run | `Shift` |
| Jump | `Space` |
| Release cursor | `Esc` |
| Settings menu | `Esc` or the **Settings** button |

### Touch / mobile

| Action | Input |
| --- | --- |
| Move | On-screen joystick (bottom left) |
| Look | Drag anywhere on the screen |
| Run | Hold **RUN** |
| Jump | Tap **JUMP** |
| Settings menu | Tap the **Settings** button |

## Settings & optimisation

The in-game Settings menu exposes the rendering controls, and changes save automatically
to the browser's local storage.

| Setting | Behaviour |
| --- | --- |
| **Frustum Culling** | Always on. Geometry outside the camera's view is never drawn. |
| **Distance Culling** | Adjustable draw distance for trees, bushes and scenery. **On by default at 150 m**, so the first launch is already optimised. |
| **Occlusion Culling** | Uses baked occlusion data so geometry hidden behind the terrain, trees and house is skipped. |

Fog, lighting and the environment are authored directly in the Unity scene. These
settings never modify them.

## Repository layout

```
.
├── .github/workflows/deploy-pages.yml   Deploys the landing page + game to GitHub Pages
├── docs/                                GitHub Pages source (landing page)
│   ├── index.html                       Landing page
│   ├── style.css                        Forest-horror styling
│   ├── preview.png                      In-game screenshot
│   └── .nojekyll                        Disables Jekyll processing
├── README.md                            This file
└── .gitignore                           Keeps builds and Unity caches out of Git
```

The Unity project (`Assets/`, `ProjectSettings/`, `Packages/`) and the WebGL build
(`Builds/WebGL/`) are **intentionally not committed** — see [Repository contents](#repository-contents).

## Why the game is not committed to Git

The WebGL build is **151 MB**, and a single file inside it — `WebGL.data.unityweb` — is
**141 MB**. GitHub **blocks any file larger than 100 MiB**, and recommends repositories
stay under 1 GB. Committing the build would either fail or bloat the repository forever.

Instead:

- The build is uploaded as a **Release asset** (GitHub allows up to 2 GiB per file, with
  no limit on total release size or bandwidth).
- The **Actions workflow** downloads that asset, combines it with the landing page, and
  publishes the result to **GitHub Pages**.
- Nothing large ever enters Git history, and clones stay fast.

### Repository contents

This is a **release-focused** repository. It deliberately excludes the Unity project,
whose `Assets/` folder is about **1.46 GB** — mostly third-party Asset Store packs — which
would exceed GitHub's recommended repository size and may fall under those packs'
redistribution terms.

To open-source the project later, delete the `/Assets/`, `/ProjectSettings/` and
`/Packages/` entries from `.gitignore` and commit them as usual.

## Releasing a new version

1. Build for WebGL in Unity (`File → Build Settings → WebGL → Build`).
2. Zip the **contents** of the build folder so `index.html` sits at the ZIP root.
   **Do not use `Compress-Archive`** — it writes backslashes (`Build\file.js`) as
   path separators and GitHub Pages rejects the archive. Use this instead, which
   forces forward slashes on every entry:
   ```powershell
   Add-Type -AssemblyName System.IO.Compression.FileSystem
   $src = (Resolve-Path "Builds\WebGL").Path
   $zip = [System.IO.Compression.ZipFile]::Open("ProjectBohemian-vX.Y.Z-webgl.zip", 'Create')
   Get-ChildItem "Builds\WebGL" -Recurse -File | ForEach-Object {
     $entry = $_.FullName.Substring($src.Length + 1).Replace('\', '/')
     [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $_.FullName, $entry, 'Optimal') | Out-Null
   }
   $zip.Dispose()
   ```
   (Python's `zipfile` module with `arcname` set to a `/`-separated path works too.)
3. Create a **Release** on GitHub, tag it `vX.Y.Z`, and upload the ZIP with the
   exact name `ProjectBohemian-vX.Y.Z-webgl.zip` — the deployment workflow looks
   the asset up by that name and fails if it is missing.
4. Publishing the Release automatically runs the **Deploy GitHub Pages** workflow,
   which extracts the ZIP into `game/` and then verifies that the live site really
   serves the new build (the run fails loudly if the site is stale).
5. Visit the Pages URL once the run completes.

## Requirements

- A modern browser with WebGL support.
- Roughly **151 MB** of download on the first visit; the browser caches it afterwards.
- Settings are stored per browser and per device, so they do not sync between machines.

## Credits

**Created by Manish Al Rabbani**

Built with [Unity](https://unity.com/) and the Universal Render Pipeline.

## Licence

The code in this repository is provided as-is for playing and reviewing Project Bohemian.
Third-party art and tooling packs remain under their own licences.
