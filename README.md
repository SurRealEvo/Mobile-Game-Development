# WipeSlash

WipeSlash is a 2D endless-survival mobile game. Move through the arena, slash enemies, chain kills, and survive for as long as possible to achieve a new personal best.

The project is built with **Unity 6** (version **6000.3.27f2**) using **C#** and is targeted at iOS.

## Gameplay

- A floating joystick provides movement control.
- The directional dash makes the player invincible and able to phase through enemies while it is active.
- Every defeated enemy increases the score.
- Personal-best data is retained between runs and shown on the game-over screen.
- Beating the personal best displays **NEW PERSONAL BEST** when the run ends.
- The game-over screen includes the final score, personal best, and a restart option.
- A start menu provides the game title and a play button.

## Controls

- **Move:** Drag the floating joystick.
- **Dash / slash:** Use the directional action control.
- **Start:** Press **Play** on the start menu.
- **Restart:** Press **Restart** after a run ends.

## Requirements

### Playing on iOS

- iOS 15.0 or later
- A compatible iPhone or iPad
- An installation link or build supplied by the project maintainer

### Developing the project

- Unity Hub
- Unity Editor **6000.3.27f2**
- Unity iOS Build Support module
- macOS and Xcode for generating and deploying an iOS build
- An Apple Developer account and valid signing credentials for installation on a device

## Installation

### Install the game on iOS

Use the [TestFlight or App Store link](LINK_TO_RELEASE) supplied by the project maintainer. Follow the link on an iOS device and install the app using Apple's normal installation flow.

> **Note:** Installation may require approval or an invitation, depending on how the build is distributed.

### Open the project in Unity

1. Clone the repository:

   ```bash
   git clone https://github.com/SurRealEvo/Mobile-Game-Development.git
   cd Mobile-Game-Development
   ```

2. Open Unity Hub and choose **Add project from disk**.
3. Select the `Mobile game mhm` folder.
4. Open the project with Unity Editor **6000.3.27f2**.
5. In the Project window, open the project scene and press **Play** to run the game in the Unity editor.

Unity should restore the packages listed in `Mobile game mhm/Packages/manifest.json` automatically.

### Build for iOS

1. Open the project in Unity and install the iOS Build Support module if it is missing.
2. In Unity, open **File > Build Profiles** (or **Build Settings** in an earlier interface).
3. Select **iOS** and switch the active platform.
4. Configure the bundle identifier and other player settings under **Project Settings > Player**.
5. Connect signing credentials and, if needed, a provisioning profile in Xcode.
6. Choose **Build** and open the generated Xcode project.
7. In Xcode, select a device or destination and build, run, or distribute the app according to your Apple Developer setup.

## Project structure

```text
Mobile-Game-Development/
├── README.md
├── Wipe Slash Game Design Document.docx
└── Mobile game mhm/
    ├── Assets/
    │   ├── Scripts/
    │   ├── Scenes/
    │   ├── Prefabs/
    │   ├── Sprites/
    │   └── Settings/
    ├── Packages/
    └── ProjectSettings/
```

## Development notes

- Game logic is implemented with C# scripts under `Assets/Scripts`.
- Unity's Input System package is used for input handling.
- The project uses the Universal Render Pipeline (URP).
- Personal-best progress is saved locally on the device.

## Game design document

The original [Wipe Slash Game Design Document](Wipe%20Slash%20Game%20Design%20Document.docx) is included in the repository.

## Milestone and Final Release
For milestone 3 build #149 of the project was marked and this is the link to the build https://builds.rdsoftware.uk/i/5rCa9T-ZtwV7etGKI7zm6Q4N


## Assets and acknowledgements

Replace the placeholder entries below with the appropriate author, source, and license for every external asset used in the project. Keep original project work credited here as well.

| Asset or resource | Author / source | Licence or usage |
| --- | --- | --- |
| WipeSlash code, game logic, and original artwork | `SurRealEvo` | `Add licence or state “Original work”` |
| Unity engine and Unity packages | Unity Technologies | See the applicable Unity license and package documentation |
| TextMesh Pro | Unity Technologies | See the package license and Unity documentation |
| `PixelHeart png.png` | `[Add author/source]` | `[Add licence or usage terms]` |
| Additional sprites, sounds, fonts, UI, or effects | `[Add author/source]` | `[Add licence or usage terms]` |

## Licence

No project licence has been specified yet. A licence should be added before redistributing or publishing the game, especially when third-party assets are involved.
