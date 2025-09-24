💣 Minesweeper for Windows (UWP)

BuscaMinas is a classic Minesweeper game implemented in C# using UWP (Universal Windows Platform).
The game features a grid-based board, interactive tiles, flags, and a timer, providing a modern Windows UI experience.

🛠️ Features

🖥️ Windows UWP application

⏱️ Timer that tracks the duration of the game

💣 Mine detection: uncover tiles or trigger game over if a mine is revealed

🚩 Flag tiles to mark suspected mines

🎨 Graphical tiles and numbers with colors according to Minesweeper conventions:

1 → Blue

2 → Green

3+ → Red

Mines → Black

😀 Interactive UI: click tiles to reveal, right-click to flag

🏆 Win and Game Over detection with changing face icon

🔄 Automatic board reset when clicking the face icon

📂 How it works
Board mechanics

The board is a 16x16 grid with 40 randomly placed mines.

Each tile shows a number indicating the count of adjacent mines, or a mine *.

Tiles can be revealed by tapping or flagged by right-clicking.

The game detects win conditions automatically when all safe tiles are revealed.

If a mine is revealed, the game ends and shows a Game Over face.

Timer

A DispatcherTimer runs in the background, updating every second while the game is in progress.

Timer resets on board restart.

Events

OnGameOver: triggered when a mine is clicked

OnWin: triggered when all non-mine tiles are revealed

⚙️ Requirements

Windows 10+

Visual Studio 2019/2022 with UWP development workload installed

💻 How to Run

Clone the repository:

git clone https://github.com/YOUR_USERNAME/BuscaMinas.git


Open the solution in Visual Studio.

Build and run the BuscaMinas project.

Click the tiles to start the game!

Use the face icon to reset the board at any time.
