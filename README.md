# Rise Up — Heart Balloon Game

▶️ **[Play the WebGL demo](https://ahsan-rana007.github.io/Rise-Up/)**

A 2D arcade game built in Unity where a heart-shaped balloon rises continuously through a field of obstacles. Guide and protect the balloon as it climbs, dodging static, moving and rotating hazards to survive as long as possible.

## Gameplay / Features

- Endless rising-balloon gameplay with collision-based game over when the balloon breaks
- Classic and Challenge modes, with level buttons and a home screen
- Moving, rotating, grouped and special obstacles that block the balloon's path
- Protection power-up that shields the balloon, plus collectible rubies
- Shop for unlocking balloon icons/skins, with a continue option after a crash
- Achievements, progress saving with PlayerPrefs, background changer and compliment messages
- Music and sound effects with a sound manager
- AdMob banner, interstitial and rewarded ads

## Tech Stack

- Unity 2021.3.12f1
- C#
- TextMesh Pro, Unity UI (uGUI), Timeline
- Google Mobile Ads (AdMob) SDK

## Project Structure

- `Assets/RiseUp/_Scripts/` — player, obstacles, controllers, shop and challenge logic
- `Assets/RiseUp/Common/` — shared scripts, achievements, currency, pooling and UI helpers
- `Assets/RiseUp/_Scenes/` — LoadingPanel and Main scenes
- `Assets/GoogleMobileAds/` — AdMob SDK
- `Packages/` and `ProjectSettings/` — Unity package and project configuration

## Getting Started

1. Open the project in Unity 2021.3.12f1 (or a compatible 2021.3 LTS version).
2. Open `Assets/RiseUp/_Scenes/LoadingPanel.unity`, the first scene in the build settings.
3. Press Play in the editor, or build for Android/iOS from Build Settings.

## Notes

- AdMob app and ad-unit IDs in this repository are placeholders — replace them with your own IDs before publishing.
