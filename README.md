# Unity Multiplayer Card Game

A turn-based 1v1 card game built with Unity and Mirror networking.

## Setup

1. Clone the repository
2. Open in Unity (2022.3 or later)
3. Install Mirror from Package Manager
4. Open the main scene and hit play

## How It Works

**Game Rules:**
- 6 rounds total
- Each round, you get cost equal to the round number (Round 1 = 1 cost, Round 2 = 2 cost, etc.)
- Play multiple cards per turn as long as total cost doesn't exceed available cost
- After both players end their turn, cards are revealed alternately
- Player with higher score goes first (tie = random)
- Highest total score after 6 rounds wins

**Networking:**
- Using Mirror for multiplayer
- All messages sent as JSON strings
- Server handles turn timing and reveal sequence
- Clients receive updates via RPCs

## Key Features

- Real-time multiplayer using Mirror
- Turn-based card selection and reveal
- Initiative system (higher score goes first)
- Alternating card reveal sequence
- Score updates after each card reveal
- 30-second turn timer with auto-end

## Known Issues

- Card abilities system not added (planned)