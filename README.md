# Warisan Rasa

AR app for 5 Makassar foods: coto makassar, konro, pisang epe, jalangkote and pisang ijo.
Scan a printed card to see the food's serving animation with Indonesian narration, or view it in 3D without a card.

Unity 6.6 (6000.6.5f1), URP, Vuforia Engine 11.4.4, Android.

## Opening the project

Two things are not in this repo and must be added before opening it in Unity:

1. **Vuforia package.** Download `com.ptc.vuforia.engine-11.4.4.tgz` from the Vuforia developer portal and put it in
   `Packages/` (next to `manifest.json`). It is over GitHub's 100 MB file limit, so it is not committed.
2. **Vuforia license key.** It lives in `Assets/Resources/VuforiaConfiguration.asset`, which is not committed because
   the repo is public. Ask Keane for the key (privately) and paste it into Vuforia Configuration in Unity.

Then open the folder with Unity Hub using Unity 6000.6.5f1. The first import takes a while.

## Where things are

| Folder / file | What it is |
|---|---|
| `Assets/Foods/<Food>/` | One folder per food: `Model/` (FBX), `Textures/`, `Materials/`, `Audio/` (narration, one file per step), `Scripts/` (effects such as steam), the food prefab, its Timeline and its `_Narration` asset |
| `Assets/Scenes/ARScan.unity` | AR scan scene: one ImageTarget per food card |
| `Assets/Scenes/<Food>3DView.unity` | 3D view of each food (no card needed) |
| `Assets/Scripts/FoodPlayer.cs` | Plays a food's Timeline; pauses with the card, `Replay()` starts it again |
| `Assets/Editor/FoodNarration.cs` | Lines a food's Timeline up with its narration files |

To see a food: open its `<Food>3DView` scene and press Play.
Effects such as steam, sauce and colour changes only run in Play mode, not in the Scene view.

## Rules for the team

- Only Keane edits the shared scenes (`ARScan` and the `3DView` scenes). Work in your own scene or prefab and send
  notes or a pull request.
- Don't commit `Library/`, `Temp/`, builds or the Vuforia package (the `.gitignore` already skips them).
- Pull before you start, commit small changes with clear messages.
