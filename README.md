# Delivery Dash

Drive an ice cream van through a monster-filled neighborhood and deliver as many orders as you can in **60 seconds**. Each pickup reveals the next customer. Take a speed boost to make up time, but watch the fences and houses.

**[Download for Windows](https://github.com/tungvuhoang/Delivery-Dash/releases/download/v1.0.0/DeliveryDash-Windows-x64.zip)** · **[Watch gameplay](https://github.com/tungvuhoang/Delivery-Dash/releases/download/v1.0.0/DeliveryDash-Gameplay.mp4)** · [Credits](CREDITS.md)

[![Delivery Dash gameplay with the current objective, countdown and delivery score](docs/images/gameplay.jpg)](https://github.com/tungvuhoang/Delivery-Dash/releases/download/v1.0.0/DeliveryDash-Gameplay.mp4)

## Play

Extract the Windows ZIP and run `Delivery Dash.exe` from the extracted folder. Choose **Chơi ngay** to start. The interface is in Vietnamese.

| Action | Keyboard | Gamepad |
| --- | --- | --- |
| Drive forward or reverse | W / S or ↑ / ↓ | Left stick up / down |
| Turn | A / D or ← / → | Left stick left / right |

The mint arrow points to the active target when it is outside the visible play area. **Đi lấy hàng** means pick up a package. **Đi giao hàng** means deliver it to the customer. Each successful delivery earns one point.

Collect the speed pickup to double your speed. Hitting a world obstacle cancels the boost. The pickup returns after six seconds. At the end of the round, choose **Chơi lại** to retry or **Màn hình chính** to return to the menu.

| Main menu | Results |
| --- | --- |
| ![Vietnamese main menu](docs/images/menu.jpg) | ![Final score with retry and main menu buttons](docs/images/results.jpg) |

## Implementation

This Unity 2D student project builds on GameDev.tv's Delivery Driver exercise. The main additions are the timed round, target navigation, replay flow, input support and audio feedback.

- **Driving** — [Driver.cs](Assets/Scripts/Driver.cs) reads the Input System's `Player/Move` action in `Update`. It applies rotation and velocity to a dynamic `Rigidbody2D` in `FixedUpdate`, so steering and collision handling run on the physics timestep.
- **Orders** — [Spawner.cs](Assets/Scripts/Spawner.cs) chooses among six spawn points and skips the previous point. [Delivery.cs](Assets/Scripts/Delivery.cs) checks the active target before switching between package and customer. Only a completed delivery increases the score.
- **Navigation** — [GameSession.cs](Assets/Scripts/GameSession.cs) projects the target into camera viewport coordinates, scales the direction to the HUD dimensions and places the arrow on the first edge the direction intersects. It reserves extra space at the top for the timer and status panels.
- **Replay** — The menu, gameplay and results share one scene. Starting a new round resets the vehicle pose, score, package state, boost and timer. The camera snaps back to the starting position.
- **Sound** — [GameAudio.cs](Assets/Scripts/GameAudio.cs) adjusts engine pitch and volume with speed, limits repeated collision sounds and plays a countdown during the last five seconds. The downloadable demo and video use sound effects only.

## Run from source

Use **Unity 6.5 (6000.5.9f1)** and [Git LFS](https://git-lfs.com/). The project uses the Universal Render Pipeline, Cinemachine, TextMesh Pro and Unity's Input System.

```bash
git lfs install
git clone https://github.com/tungvuhoang/Delivery-Dash.git
cd Delivery-Dash
git lfs pull
```

Add the folder to Unity Hub, open it with the editor version in [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt), then open [SampleScene.unity](Assets/Scenes/SampleScene.unity) and press **Play**. For a local Windows build, install Windows Build Support and select Windows x86-64 in **File → Build Profiles**.

The [credits](CREDITS.md) list the course artwork, sound libraries, font and soundtrack.
