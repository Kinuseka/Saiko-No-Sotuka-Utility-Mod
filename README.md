# Saiko Utility Mod
This mod adds a bunch of utility features for the game Saiko No Sutoka

## Features
- **Camera Module**: Toggle between player and Saiko's camera view (F1)
- **AI Logger Module**: Real-time AI state tracking and distance monitoring
- **GUI Display**: In-game overlay showing AI information (toggle with F2)
- **Nightmare Mode Unlock**: Automatically unlocks Nightmare difficulty

## Architecture
The mod uses a modular architecture with completely independent modules:

### Modules
- `SaikoUtilityMod.cs` - Main mod entry point that coordinates all modules
- `SaikoCamera.cs` - Camera switching and Nightmare Mode unlock (independent)
- `SaikoAILogger.cs` - AI state detection and logging (independent)
- `SaikoGUI.cs` - Centralized GUI handling for input and rendering

### Module Independence
Each module is completely independent:
- **SaikoCamera**: Handles camera setup and switching, no dependencies
- **SaikoAILogger**: Handles AI tracking and logging, no dependencies
- **SaikoGUI**: Coordinates UI display and input, uses both Camera and Logger
