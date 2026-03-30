# A small, fast arcade game where a rocket dodges UFO enemies, collects energy orbs, and chases a high score.
## What the game does
- The player moves a rocket with the arrow keys 
- Coins fall, collect them to gain points.
- Enemies (UFOs) fall—touching one costs a life.
- When lives reach zero, the game shows Game Over and lets you restart.
- A looping background track plays softly; short sounds play for coin and hit.
## Controls
- Arrow keys to move
- Esc to quit
- Space to restart after Game Over
## Main classes
- Game
  - Creates the window, loads images/sounds, runs the loop (Update → Draw).
  - Holds lists of Enemy and Coin, the Player, score/lives, and game state.
- Sprite2D
  - Base class for anything drawn with a bitmap.
  - Stores Bitmap, X, Y, width/height, Draw() and Collides(...).
- Player : Sprite2D
  - Moves within the screen, tracks Lives, Score, and short invincibility frames
after a hit.
- Enemy : Sprite2D
  - Falls down at a random speed; when off-screen, respawns at the top at a
random X.
- Coin : Sprite2D
  - Falls down slowly; when collected or off-screen, respawns at the top.
    
## Relationships
- Inheritance: Player, Enemy, and Coin inherit from Sprite2D.
- Encapsulation: Positions, lives, score, and update logic are kept inside each class.
- Composition: Game holds lists of Enemy/Coin objects and a Player.

##Core game loop
1. Update:
- Read keys and move the player.
- Move enemies and coins downward.
- If player hits coin → add 10 points, play “coin” sound, respawn coin.
- If player hits enemy → lose a life (with brief invincibility), play “hit” sound,
respawn enemy.
If lives == 0 → set gameOver = true.
2. Draw:
- Tile the space background bitmap across the screen.
- Draw coins, enemies, then the player.
- Draw HUD: Score and Lives.
- If gameOver → draw overlay with “Game Over” and “Press SPACE”.
