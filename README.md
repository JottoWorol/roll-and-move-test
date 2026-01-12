# Roll-and-Move Board Game

Simple dice-rolling board game made in Unity.

## Setup

1. Create a board layout in `BoardDefinitionScriptable`
2. Configure dice rotations in `DiceSkinData`
3. Hit play

## How it works

Players take turns rolling a die and moving their token around the board. Landing on certain nodes gives or takes points. Complete laps for bonus points.

## Code Structure

```
Scripts/Runtime/
├── Gameplay/
│   ├── Board/          - Board nodes and positioning
│   ├── Dice/           - Dice rolling and animations
│   ├── Player/         - Token movement
│   └── Score/          - Score tracking
├── GameStates/         - Turn management
├── UI/                 - UI views and buttons
└── Utils/              - Pooling and helpers
```

## Systems

**Board** - Nodes defined in ScriptableObjects. Supports different node types (regular, starting, special).

**Dice** - 3D dice with DOTween animations. Uses object pooling.

**Turns** - State machine handles turn flow (waiting → rolling → moving → scoring).

**Score** - Tracks points, shows animated counter.

## Tech Stack

- VContainer for DI
- UniTask for async
- DOTween for animations
- ScriptableObjects for data

