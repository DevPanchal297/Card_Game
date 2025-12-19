# Card Game API

A modern RESTful API built with **ASP.NET Core 10** and **.NET 10** that simulates a standard deck of 52 playing cards. This API provides endpoints for card drawing, shuffling, deck management, and game state control.

## Features

- 🎴 **Complete Deck Management** - Initialize, shuffle, and manage a standard 52-card deck
- 🔄 **Card Drawing** - Draw cards one at a time from the deck
- 🎲 **Shuffle Operations** - Randomize card order using Fisher-Yates algorithm
- 🔙 **Card Restoration** - Put drawn cards back into the deck
- 📊 **Deck Inspection** - View all remaining cards in the deck
- 🔄 **Game Reset** - Restart the game with a fresh deck
- 📖 **API Documentation** - Built-in Swagger UI for easy endpoint exploration

## Technology Stack

- **.NET 10** - Latest .NET runtime
- **ASP.NET Core** - Web API framework
- **Swagger/OpenAPI** - API documentation
- **C# 14** - Modern language features

## Prerequisites

- .NET 10 SDK or later
- Visual Studio 2026 (or any compatible IDE)
- Git (for cloning the repository)

## Getting Started

### Clone the Repository

```bash
git clone https://github.com/yourusername/CardGame.git
cd CardGame
```

### Build the Project

```bash
dotnet build
```

### Run the Application

```bash
dotnet run
```

The API will be available at `https://localhost:5000` (or the configured port).

## API Endpoints

### 1. Draw Card
**Endpoint:** `GET /drawcard`

Draws the top card from the deck and returns it.

**Response:**
```json
{
  "cardName": "The Ace of Clubs",
  "remaining": 51
}
```

**Response (Empty Deck):**
```json
{
  "cardName": "No card left",
  "remaining": 0
}
```

---

### 2. Shuffle Deck
**Endpoint:** `POST /shuffle`

Shuffles the remaining cards in the deck using Fisher-Yates algorithm.

**Response:**
```json
{
  "success": "true",
  "remaining": 52
}
```

---

### 3. Show Deck
**Endpoint:** `GET /show`

Displays all remaining cards currently in the deck.

**Response:**
```json
{
  "count": 52,
  "remainingCards": [
    "The King of Spades",
    "The Queen of Hearts",
    "The Five of Diamonds",
    ...
  ]
}
```

---

### 4. Put Card Back
**Endpoint:** `POST /putcard`

Returns a previously drawn card back to the deck.

**Request Body:**
```json
{
  "m_suit": 0,
  "m_face": 0
}
```

**Card Suits:**
- `0` = Clubs
- `1` = Diamonds
- `2` = Hearts
- `3` = Spades

**Card Faces:**
- `0` = Ace
- `1` = Two
- `2` = Three
- `3` = Four
- `4` = Five
- `5` = Six
- `6` = Seven
- `7` = Eight
- `8` = Nine
- `9` = Ten
- `10` = Jack
- `11` = Queen
- `12` = King

**Response (Success):**
```json
{
  "success": "true",
  "remaining": 51
}
```

**Response (Failure):**
```json
{
  "success": "false",
  "remaining": 50
}
```

---

### 5. Restart Game
**Endpoint:** `POST /restart`

Resets the deck to its initial state with all 52 cards shuffled.

**Response:**
```json
{
  "success": "true",
  "remaining": 52
}
```

---


## Project Structure

```
CardGame/
├── Controllers/
│   └── CardGameController.cs      # API endpoints
├── Models/
│   └── Card.cs                    # Card model and enums
├── Services/
│   └── DeckService.cs             # Deck management logic
├── Program.cs                     # Application startup
├── CardGame.csproj               # Project configuration
└── README.md                      # This file
```

## Code Architecture

### Models
- **Card** - Represents a single playing card with suit and face
- **CardSuit** - Enum: Clubs, Diamonds, Hearts, Spades
- **CardFace** - Enum: Ace through King

### Services
- **DeckService** - Core business logic for deck operations:
  - Card initialization
  - Shuffle algorithm
  - Draw and restore operations
  - Deck state management

### Controllers
- **CardGameController** - Exposes REST endpoints for client interaction

## Best Practices Implemented

- ✅ Dependency Injection for service management
- ✅ Separation of concerns (Models, Services, Controllers)
- ✅ RESTful API design principles
- ✅ Comprehensive Swagger documentation
- ✅ Nullable reference types enabled
- ✅ Implicit using statements for cleaner code
- ✅ Standard HTTP status codes and responses

## Author

**Dev Panchal**

## Support

For issues, questions, or suggestions, please open an issue on the GitHub repository.

---

**Last Updated:** December 2025
