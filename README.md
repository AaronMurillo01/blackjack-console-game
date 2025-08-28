# Blackjack Game

A C# console app for the classic casino card game, Blackjack, with added features and clean architecture.

## Project Description

This project was developed to demonstrate professional software development principles through a complete Blackjack implementation. The implementation is mindful of clean code architecture, object-oriented design principles, and current technologies in C#.

## Key Features

- **Game Engine**: Fully functional Blackjack with real-world casino rules
- **User Interface**: Enhanced console interface with ASCII card representation
- **Persistence**: Statistical tracking with JSON persistence
- **Customization**: Can customize rules and display options
- **Architecture**: Modular code based on SOLID design principles
- **Documentation**: Contains comments that explain the algorithms and business logic

## Installation

To clone the repository:

```bash
git clone <repository-url>
cd blackjack-game
```

To run the game:

```bash
dotnet run
```

To build in release:

```bash
dotnet build --configuration Release
```

### Requirements

- .NET 8.0 SDK
- Windows/macOS/Linux console with Unicode support

## How to Play

When you start the game, you will see the main menu with the following options:

- **Start New Game** - Begin fresh game with default bankroll
- **Continue Game** - Resume from saved state
- **View Statistics** - View how you have performed
- **Game Settings** - Change the rules and betting options
- **Exit** - Quit the game

### Game Controls

Game controls:

- **H** or **Hit** - Take another card
- **S** or **Stand** - Keep your hand
- **D** or **Double** - Double your bet and take one more card (only for the first two cards)
- **I** or **Insurance** - Make an insurance bet when the dealer is showing an Ace

### Betting

You will be starting with a bankroll amount of $1,000.

The minimum betting amount is $10.

The maximum betting amount is $500.

You can change betting amounts in the settings.

## Game Settings and Options

You will be able to access the settings menu from the main menu and adjust:

### Betting Settings

- Starting bankroll amount (default $1,000)
- Minimum bet limit (default $10)
- Maximum bet limit (default $500)

### Game Rules

- Allow double-down options yes or no
- Allow split cards yes or no (this has not been fully implemented)
- Allow insurance betting yes or no
- Dealer Hits Soft 17: Standard casino rule variation
- Blackjack Payout: 3:2 (standard) or other ratios
- Deck Count: Currently supports single deck

### Display Options

- Use ASCII Cards: Toggle between ASCII art and text cards
- Enable Sounds: Turn game sound effects on/off
- Card Animation Delay: Speed of card dealing animation
- Show Hints: Display basic strategy hints (if added)

### Data Options

- Auto Save: Automatically save progress after every hand played
- Reset Statistics: Delete all recorded history of performance
- Reset to Defaults: Reset all settings back to their original state

## Gameplay Example

```
Blackjack Game - Professional Edition

Dealer's cards:
┌─────────┐  ┌─────────┐
│K        │  │░░░░░░░░░│
│         │  │░░░░░░░░░│
│    ♠    │  │░░░░░░░░░│
│         │  │░░░░░░░░░│
│        K│  │░░░░░░░░░│
└─────────┘  └─────────┘

Your cards:
┌─────────┐  ┌─────────┐
│A        │  │Q        │
│         │  │         │
│    ♥    │  │    ♦    │
│         │  │         │
│        A│  │        Q│
└─────────┘  └─────────┘

Player: Ace of Hearts, Queen of Diamonds (Value: 21)
BLACKJACK! You win $150.00!
```

## Technical Architecture

The design patterns utilized:

- **SOLID Principles**: Each class has a single responsibility
- **Template Method**: Base game flow with customizable steps
- **Strategy Pattern**: Display mode and rules apply differently
- **Repository Pattern**: Clean access to data for statistics and configuration

### Project Organization

**Core Game Classes:**

- `Card.cs`, `Deck.cs`, `Hand.cs` - Base card game mechanics
- `Player.cs`, `Dealer.cs` - Players and logic
- `BlackjackGame.cs` - Main game engine
- `EnhancedBlackjackGame.cs` - Extended version of the game with complete features

**Game Systems:**

- `BettingSystem.cs` - Money and betting system
- `GameStatistics.cs` - Wins/losses/performance
- `GameConfiguration.cs` - Game settings

**User Interface:**

- `ConsoleUI.cs` - Console display utilities
- `CardDisplay.cs` - ASCII graphic for cards
- `MainMenu.cs` - Navigation and menus
- `SoundEffects.cs` - Audio feedback

**Data Management:**

- `GameSaveState.cs` - Save and load game progress

## Code Quality Features

### Code Style

The project contains clean, readable code, using variable names followed by their intended use. At strategic points, comments were used so the code is more maintainable and clarifies any logic that may not seem straight-forward to a future programmer to review. The code adheres to C# naming convention principles consistently.

### Error Handling

Efficient validation of user input with friendly error messages; exception handling, minimizing degradation of the application; file operations are safe, utilizing auto-recovery techniques if an error occurs.

### Performance Considerations

Efficient Fisher-Yates shuffling algorithm. Efficient hand value calculations. Minimizes memory allocations during game play.

## Game Features

### Core Gameplay

Authentic casino Blackjack rules. Automatic values for Aces (soft/hard hands). Actions available: Hit, Stand, Double Down, Insurance. Correctly returning 3:2 payouts for blackjack wins.

### Betting System

Starting bankroll: $1,000. Customizable betting limits $10 - $500. Bankroll management, checks to validate limits, save feature for sessions.

### Statistics Tracking

Win/loss/push tracking. Performance analytics. Session statistics and career (overall) statistics. Streak tracking for wins/losses.

### Configuration Options

Customization of game rules. Display options. Audio options. Betting limits.

## Technology Stack

- **Framework**: .NET 8.0 LTS
- **Language**: C# 11.0, with the most modern features of the language
- **Serialization**: System.Text.Json for configuration and saves
- **Architecture**: Object-oriented design and architecture backed by SOLID principles
- **Platform**: Cross-platform (Windows, macOS, Linux)

## User Interface

### Visual Design

ASCII art cards with cards in color format, where suits are color coded. Console output was organized to provide clear separation between sections. The user received color coded feedback for notifications (gain, loss, action). The application will resize for each user's console window depending on display size.

### Game Flow

Main menu, listing options to start new game or view statistics. Betting interface with betting validation. Card dealing with user feedback. Player prompts on decision (Hit, Stand, Double Down). Display outcome of the event plus updated statistics for user to view.

## Implementation Notes

### Development Approach

The game was built on a clean approach with modular architecture using SOLID principles in mind. I provided extensive error handling and input validations. I provided extensive comments, to make future modifications and provide context for the review of my application. I used configuration driven architecture principles where applicable to allow for extensibility and customization for users.

### Key Technical Decisions

I used System.Text.Json, as it provides lightweight data persistence. Standardized the randomization of cards by implementing Fisher-Yates shuffle. I separated concerns into files in the implementation of game logic, UI and data management. I designed, implemented, and tested for extensibility dependent on future enhancements (multiplayer, web interface, tournament mode).

## Future Enhancements

Areas for future enhancements may include:

- Card splitting functionality
- Multiplayer support
- Unit tests
- Web interface
- Tournament mode

## Building and Running

```bash
# Build the project
dotnet build

# Run in development
dotnet run

# Create release build
dotnet build --configuration Release
```

## Skills Demonstrated

This project demonstrates modern programming in C# and .NET development, object-oriented design and high quality architecture, clean code principles and documentation, development for console applications, configuration and data persistence using JSON, professional software development principles.
