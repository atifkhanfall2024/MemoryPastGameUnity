# Memory of the Past

## Overview
Memory of the Past is a 2D memory-matching card game built in Unity, themed around
Pakistani culture and heritage. The player is presented with 16 cards (8 matching pairs)
representing cultural symbols — Ajrak, truck art, the Basant kite, khussa, the
auto-rickshaw, Minar-e-Pakistan, qawwali, and the Lok Mela folk festival. Clicking a
card reveals it; clicking a second card checks for a match. Matched pairs remain
face-up, while mismatched pairs flip back down after a short delay. The player must
match all 8 pairs before a 60-second countdown timer runs out.

This project began from an open-source Unity memory-card template and was extended
with a main menu, a lose condition, sound effects, background music, and a full
theme rework, in line with the course's Asset Usage Policy.

## Theme
**Culture and Heritage** — Pakistani cultural symbols and traditions.

## Features
- 4x4 memory-matching card grid (8 pairs)
- Main menu with Start / Quit, gating gameplay until the player is ready
- Win condition: match all 8 pairs before time runs out
- Lose condition: 60-second countdown timer; game ends automatically if it reaches zero
- Live on-screen timer
- Game over screen with distinct messages for winning and losing, plus a restart option
- Sound effects for matches, mismatches, winning, and losing (generated procedurally, no external audio files)
- Looping background music (also generated procedurally)
- Custom-made culture-themed card artwork, replacing the original template's generic cartoon images

## Method

### Card.cs
Manages an individual card's state — whether it is currently flipped, its assigned
cultural-item index, and displaying the correct face when revealed.

### GameManager.cs
Controls the overall game logic:
- Instantiates and shuffles the 16 cards at the start of a round
- Tracks which two cards are currently visible and checks them for a match
- Counts matched pairs and triggers the win condition once all 8 pairs are found
- Runs a countdown timer coroutine and triggers the lose condition if it reaches zero
- Plays sound effects for matches, mismatches, winning, and losing
- Generates and plays a looping background music track
- Builds the on-screen timer UI at runtime

### GameOverController.cs
Manages the game-over popup. Displays a "You Win!" message when all pairs are matched,
or a "Time's Up! Game Over" message when the timer expires, along with a Play Again button.

### MainMenuController.cs
Builds the main menu UI at runtime (title, description, Start Game and Quit buttons).
Keeps the `GameManager` component disabled until the player presses Start, so gameplay
does not begin until the menu is dismissed.

## Gameplay

*Fig 1.1: Main Menu screen with game title, description, Start Game and Quit options.*

*Fig 1.2: Gameplay in progress — 4x4 culture-themed card grid with live countdown timer.*

*Fig 1.3: Lose condition triggered — "Time's Up! Game Over" screen with Play Again option.*

> Replace the figures above with your own screenshots (drag image files into this
> README on GitHub, or use `![Fig 1.1](path/to/image.png)` syntax) before submitting.

## Requirements Checklist
| Requirement | Status |
|---|---|
| Clear objective | Met |
| Win and/or lose condition | Met |
| Main menu | Met |
| Playable scene | Met |
| Basic user interface | Met |
| Sound effects / background music | Met |
| Game over / completion screen | Met |

## Credits
- Base template: [memory-game-unity by dronv](https://github.com/dronv/memory-game-unity), used under the course's Asset Usage Policy permitting open-source assets.
- Theme artwork, main menu, lose condition, sound, and music: created for this submission.

## Author
Muhammad Atif Khan
Semester Project — Game Development
Submitted to: Sir Behram