# 90 Seconds to Christmas

[Play in your browser on itch.io](https://illiacode.itch.io/90-seconds-to-christmas) · [Jame Gam Christmas Edition](https://itch.io/jam/jame-gam-christmas-edition/rate/5727589)

Santa has 90 seconds to find ten presents and escape a dark maze. The mistletoe monster patrols the corridors and gives chase when it spots him. A spell buys five seconds of safety, but even a missed shot takes ten seconds to recharge.

## Controls

| Action | Input |
| --- | --- |
| Move | WASD or arrow keys |
| Aim | Mouse |
| Cast a spell | Left-click on the monster with a clear line of sight |

Collect all ten presents to open the exit at the top of the maze.

## Run the source project

1. Clone the repository or extract its ZIP archive. All required sprites are included in Git.
2. In Unity Hub, open the folder containing Assets, Packages and ProjectSettings with Unity 6.3 LTS (6000.3.11f1).
3. Let Unity import the packages, then open [SampleScene](Assets/Scenes/SampleScene.unity) and press Play.

The portfolio version runs silently. The [published game](https://illiacode.itch.io/90-seconds-to-christmas) includes the original audio. To use your own clips locally, assign the music to the Main Camera AudioSource, the pickup and spell sounds to PlayerController and PlayerMagic, and the victory and defeat sounds to GameManager. Assets/Sounds is ignored by Git.

## How the maze works

- [WaypointController](Assets/Scripts/WaypointController.cs) tests pairs of waypoints with a 2D box cast to find passages wide enough for the monster. It links reachable pairs in both directions.
- [Pathfinder](Assets/Scripts/Pathfinder.cs) uses A* with straight-line distance as the heuristic. Each search tracks its own costs and parent links. The route is reconstructed from the target back to the start.
- [EnemyScript](Assets/Scripts/EnemyScript.cs) uses those routes for random patrols and switches to direct pursuit when the player comes into view.
- [PlayerMagic](Assets/Scripts/PlayerMagic.cs) checks the click position and intervening walls. A radial indicator shows when the next spell is ready.

## Credits

Game by [IlliaCode](https://illiacode.itch.io/), made for Jame Gam Christmas Edition.

The published game uses the following audio. The source project omits these recordings.

- Music — [Dark Christmas Music Pack 1 by Dalassos](https://dalassos.itch.io/dark-christmas-pack-1)
- Victory and defeat — [Cozy Jingles by Spaceyyy](https://hiimspaceyyy.itch.io/cozy-jingles)
- Spell — [Magic Missile](https://pixelfx.io/sfx/magic-missile/) from PixelFX and [plinkfx by Maximilian Feix](https://github.com/maximilianfeix/plinkfx) (CC0)
- Pickup — Subway Surfers coin sound, [uploaded to Myinstants by UgliestHorseGamer](https://www.myinstants.com/en/instant/subway-surfers-coin-collect-51524/)

The included TextMesh Pro resources retain their [Liberation Sans license](Assets/TextMesh%20Pro/Fonts/LiberationSans%20-%20OFL.txt) and [EmojiOne attribution](Assets/TextMesh%20Pro/Sprites/EmojiOne%20Attribution.txt).
