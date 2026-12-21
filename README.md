# Shattered Light

A 2D action platformer made in **Unity 6** about a hero who is trying to save someone he already failed to save once.

Aren Vale is a blacksmith's apprentice in Luma Village. He keeps dreaming of a burning kingdom and of a girl calling his name. When shadow creatures attack and the time guardian Lira is captured, her last words to him are: *"This time… don't become him again…"* The world has already ended once. Lira rewound time to undo it, and the corrupted creatures, broken memories and glitches in reality are what's left of that first timeline. The full story is in [`Shattered Light.docx`](Shattered%20Light.docx).

## Features

- Combat with hitboxes, knockback and camera shake
- Abilities you unlock on a skill tree: **Light Dash**, **Time Echo** and **Shatter Burst**
- Memory fragments to collect, which unlock a secret ending
- Dialogue, cutscenes and several endings
- Custom 2D shaders (time echo, glitch, corruption aura) and parallax backgrounds
- Saves your progress, plus pause and settings menus

## Controls

| Action | Keyboard / mouse | Gamepad |
|---|---|---|
| Move | A / D or ← / → | Left stick |
| Jump | Space | South button |
| Attack | Left click or Enter | West button |
| Light Dash | Left Shift | Left shoulder |
| Time Echo | Q | West button |
| Shatter Burst | R | Right shoulder |
| Interact | E | North button |
| Pause | Esc | |

## Open and run

1. Install **Unity 6000.4.1f1** (Unity 6) from Unity Hub.
2. Clone the repo and open the folder in Unity Hub (**Add → Add project from disk**).
3. Open `Assets/Scenes/SampleScene.unity` and press **Play**. `RuntimeSceneBootstrap` builds the level, player, enemies and HUD when the scene starts.

## Project layout

```
Assets/Scripts/
  Bootstrap/    builds the playable world at runtime
  Core/         game manager, save system, audio, input, event bus
  Player/       movement, abilities
  Combat/       damage, health, hit/hurtboxes, knockback
  Enemies/ NPC/ Dialogue/ Progression/ Camera/ UI/ Timeline/ Data/ Utils/
Assets/Art/VFX/                 custom shaders
Assets/StreamingAssets/OpenSourceArt/   CC0 art packs (see credits)
```

## Credits

All art is public domain (CC0). See [`Assets/StreamingAssets/OpenSourceArt/CREDITS.md`](Assets/StreamingAssets/OpenSourceArt/CREDITS.md).

- [Platformer Pack Redux](https://opengameart.org/content/platformer-pack-redux-360-assets) by Kenney
- [Background Clouds and Mountains Parallax](https://opengameart.org/content/background-clouds-and-mountains-parallax) by FabinhoSC
- [Background Seaview Parallax](https://opengameart.org/content/background-seaview-parallax) by tigitalart
