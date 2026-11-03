# Slot Machine Game

## 1. Game Overview

This project is a retro-style slot machine game developed in **Unity**. The game recreates the experience of a classic casino slot machine with animated reels, a lever-based spin interaction, sound effects, and a virtual currency system.

The objective is to get matching symbols across the middle row of all three reels to win rewards.

### Main Features

- **Three-Reel Slot Machine:** Three animated reels display different symbols.
- **Lever Interaction:** Pull the lever to start a spin.
- **Random Symbol Generation:** Symbols are selected randomly as the reels scroll.
- **Winning System:** Matching three symbols across the middle row triggers a reward.
- **Betting System:** Players can increase or decrease their bet before spinning.
- **Currency System:** Players start with a fixed balance. Bets are deducted when spinning, and winnings are added to their balance.
- **Sequential Reel Animation:** Reels stop one after another to create a traditional slot machine experience.
- **Sound Effects:** Includes background music, button clicks, lever sounds, machine-running audio, and winning sounds.

### Winning Payouts

| Matching Symbols | Payout Multiplier |
|---|---:|
| 777 | 1000x |
| BAR BAR BAR | 500x |
| Bell Bell Bell | 100x |
| Cherry Cherry Cherry | 50x |

The reward is calculated using the selected bet amount multiplied by the corresponding payout multiplier.

---

## 2. Instructions to Run WebGL Build

### Playing the Game

1. Open the provided game link or launch the WebGL build through a supported web server.
2. Wait for the game to load.
3. Use the `+` and `-` buttons to adjust your bet.
4. Click the lever to start the slot machine.
5. Wait for all three reels to stop.
6. Check the middle row for matching symbols.
7. If all three symbols match, the corresponding reward is added to your balance.

### Running the WebGL Build Locally

1. Download or clone the project repository.
2. Locate the WebGL build folder.
3. Make sure the `index.html`, `Build`, and `TemplateData` files and folders are present.
4. Run the build using a local web server instead of opening `index.html` directly.
5. Open the local server address in a supported web browser.

**Important:** Unity WebGL builds may not work correctly when opened directly using `file://`. They should be hosted through a web server configured to serve the build files with the correct MIME types and compression headers.

---

## 3. Bonus Features

The project includes the following additional features:

- Adjustable betting amount.
- Different payout multipliers for different winning combinations.
- Sequential reel stopping for a more engaging animation.
- Looping machine-running sound while the reels are spinning.
- Separate sound effects for interactions and winning results.
- Automatic bet deduction and reward calculation.
- Lever animation that changes its appearance during a spin.

---

## 4. Thought Process and Approach

My approach was to recreate the core experience of a traditional slot machine while keeping the gameplay simple and easy to understand.

I divided the project into separate systems to keep the implementation organized and maintainable.

### System Design

**Slot Machine Controller**

Responsible for handling the lever interaction, reel movement, sequential stopping, and checking the final symbols.

**Currency Manager**

Manages the player's balance, betting amount, bet deduction, and reward calculation.

**Sound Manager**

Handles background music, button sounds, lever sounds, machine-running audio, and winning sounds.

### Reel Animation

Each reel contains three symbol images: top, middle, and bottom. During a spin, the symbols continuously scroll vertically. Once the spin duration is completed, the reels settle back into their configured positions.

The reels stop sequentially rather than simultaneously to create a more authentic slot machine experience.

### Randomization and Rewards

Symbols are randomly selected during the reel animation. After all three reels stop, the middle symbols are compared.

If all three symbols match, the game checks the winning combination and calculates the reward based on the selected bet and payout multiplier.

### Code Organization

I used separate scripts for the major gameplay systems rather than placing all functionality into one script. This makes the project easier to maintain, debug, and extend with additional features.

The main focus was on creating a functional slot machine experience with smooth animations, clear player feedback, and a straightforward gameplay loop.

---

**Engine:** Unity

**Platform:** WebGL

**Project Type:** 2D Slot Machine Game
