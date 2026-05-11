# 🚀 Space War Game

A simple 2D space shooter game developed with **C# Windows Forms**.

Control your spaceship, destroy enemy UFOs, survive as long as possible, and achieve the highest score.

---

# 🎮 Game Features

✅ Smooth player movement
✅ Shooting mechanics
✅ Enemy AI tracking system
✅ Increasing difficulty over time
✅ Collision detection
✅ Score system
✅ Starfield background animation
✅ Restart system
✅ Double buffered rendering for smooth gameplay

---

# 🛠 Technologies Used

* C#
* .NET Windows Forms
* GDI+ Graphics
* Object-Oriented Programming (OOP)

---

# 📂 Project Structure

```bash id="mcz16l"
SpaceWarGame/
│
├── Program.cs
└── README.md
```

---

# 🚀 Gameplay

The player controls a spaceship at the bottom of the screen.

Enemy UFOs continuously spawn and move toward the player using simple tracking AI.

The game ends when:

* An enemy collides with the player
* An enemy reaches the bottom of the screen

---

# 🎯 Controls

| Key   | Action       |
| ----- | ------------ |
| ←     | Move Left    |
| →     | Move Right   |
| SPACE | Shoot        |
| R     | Restart Game |

---

# 🧠 Game Mechanics

## 🔫 Shooting System

The player can shoot bullets upward with a short cooldown to prevent spam shooting.

---

## 👾 Enemy AI

Enemies dynamically move toward the player's current position.

Enemy speed gradually increases over time, making the game harder.

---

## 💥 Collision Detection

The game checks:

* Bullet vs Enemy collisions
* Enemy vs Player collisions

Destroyed enemies increase the player's score.

---

# 🌌 Visual Features

* Animated moving star background
* Custom spaceship drawing
* UFO enemy rendering
* Smooth anti-aliased graphics

---

# ▶️ Running the Game

## Requirements

* Visual Studio
* .NET Framework / .NET Windows Forms support

---

## Run Steps

1. Open the project in Visual Studio
2. Build the solution
3. Run the application

Or compile manually:

```bash id="c7yig7"
dotnet run
```

---

# 📊 Scoring System

Each destroyed enemy gives:

```text id="k3r1p6"
+10 Score
```

The game becomes harder as your score and playtime increase.

---

# 🧱 Code Structure

## Main Components

### `Obj` Class

Represents:

* Player
* Enemies
* Bullets

Contains:

* Position
* Velocity
* Movement logic

---

### `Update()`

Main game loop:

* Handles movement
* Enemy spawning
* Collision detection
* Game state updates

---

### `OnPaint()`

Responsible for rendering:

* Player ship
* Enemies
* Bullets
* HUD
* Background stars

---

# 🎨 Graphics

The game uses:

* `Graphics`
* `Brush`
* `Pen`
* `RectangleF`
* `Polygon Drawing`

to render all game objects.

---

# 📈 Possible Improvements

Future ideas for the project:

* 🔊 Sound effects & music
* ❤️ Health system
* 🛡 Shield power-ups
* 💣 Different enemy types
* 🚀 Boss battles
* 🎇 Particle explosion effects
* 🎮 Main menu
* 💾 High score saving
* 🌐 Multiplayer support

---

# 🧩 Learning Objectives

This project helps practice:

* Game loops
* Collision systems
* Windows Forms graphics
* Real-time keyboard input
* OOP design
* Timer-based animation

---

# 📸 Example Gameplay

```text id="rf4r4y"
Player Ship → Shoots Bullets → Destroys UFOs → Score Increases
```

---

# 📄 License

This project is open-source and available under the MIT License.

---

# 👨‍💻 Author

Developed by **[Doğa Kartay]**

