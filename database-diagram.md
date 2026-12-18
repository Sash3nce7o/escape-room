# Database Schema — Escape Room Platform

## Entity Relationship Diagram

```mermaid
erDiagram
    USER ||--o{ GAME : creates
    CATEGORY ||--o{ GAME : groups
    GAME ||--o{ PUZZLE : contains
    PUZZLE ||--o{ HINT : offers
    GAME ||--o{ GAME_SESSION : "is played in"
    USER ||--o{ GAME_SESSION : "plays solo"
    TEAM ||--o{ GAME_SESSION : "plays together"
    TEAM ||--o{ TEAM_MEMBER : "has"
    USER ||--o{ TEAM_MEMBER : "joins as"
    GAME_SESSION ||--o{ PUZZLE_ATTEMPT : records
    PUZZLE ||--o{ PUZZLE_ATTEMPT : "receives"
    GAME_SESSION ||--o{ HINT_USAGE : records
    HINT ||--o{ HINT_USAGE : "is revealed via"
    GAME_SESSION ||--o| GAME_RESULT : produces
    USER ||--o{ REPORT : submits

    USER {
        string Id PK "nvarchar(450), GUID"
        string UserName
        string Email
        string PasswordHash
        string PhoneNumber
    }

    CATEGORY {
        string Id PK "nvarchar(450), GUID"
        string Name "unique, max 60"
        string Description "nullable, max 2500"
    }

    GAME {
        string Id PK
        string Title "max 200"
        string Description "max 2500"
        string Story "nullable, max 2500 — puzzle clues live here"
        string CoverImageUrl "nullable"
        int Difficulty "enum: Easy / Medium / Hard"
        int Status "enum: Draft / PendingReview / Published / Unpublished / Rejected"
        int TimeLimitMinutes
        string CategoryId FK
        string AuthorId FK "to AspNetUsers"
        datetime CreatedAt
    }

    PUZZLE {
        string Id PK
        string GameId FK
        string Title "max 200"
        string Question "max 2000"
        string AnswerHash "protected, never sent to client"
        int CheckType "enum: ExactMatch / CaseInsensitive / Numeric / NormalizedText"
        int Points
        int Order "unique per game, unlock sequence"
    }

    HINT {
        string Id PK
        string PuzzleId FK
        string Text "max 1000, points back to the story"
        int PenaltyPoints "deducted from puzzle score"
        int Order "unique per puzzle"
    }

    GAME_SESSION {
        string Id PK
        string GameId FK
        string PlayerId FK "nullable — solo play"
        string TeamId FK "nullable — team play"
        datetime StartedAt "UTC"
        datetime FinishedAt "nullable, UTC"
        int Status "enum: Active / Finished / Expired"
        int CurrentPuzzleOrder "player progress"
    }

    TEAM {
        string Id PK
        string Name
        string JoinCode "code used to join the team"
        datetime CreatedAt
    }

    TEAM_MEMBER {
        string Id PK
        string TeamId FK
        string UserId FK "to AspNetUsers"
        datetime JoinedAt
    }

    PUZZLE_ATTEMPT {
        string Id PK
        string GameSessionId FK
        string PuzzleId FK
        string SubmittedAnswer
        boolean IsCorrect
        datetime AttemptedAt
    }

    HINT_USAGE {
        string Id PK
        string GameSessionId FK
        string HintId FK
        datetime UsedAt
    }

    GAME_RESULT {
        string Id PK
        string GameSessionId FK
        int Score "points minus hint penalties"
        int HintsUsed
        int CompletionTimeSeconds
        datetime FinishedAt
    }

    REPORT {
        string Id PK
        string ReporterId FK "to AspNetUsers"
        int TargetType "enum: Game / User"
        string TargetId "Id of the reported entity (polymorphic)"
        string Reason "max 1000"
        int Status "enum: Open / Resolved / Dismissed"
        datetime CreatedAt
    }
```

## Implementation status

| Entity        | Table                           | Status                                      |
| ------------- | ------------------------------- | ------------------------------------------- |
| User          | AspNetUsers (+ Identity tables) | Implemented — `InitialCreate`               |
| Category      | Categories                      | Implemented — `AddedCategory`               |
| Game          | Games                           | Implemented — `AddedGame`, `AddStoryToGame` |
| Puzzle        | Puzzles                         | Implemented — `AddedPuzzle`                 |
| Hint          | Hints                           | Implemented — `AddedHint`                   |
| GameSession   | GameSessions                    | Implemented — `AddedGameSession`            |
| Team          | Teams                           | Implemented — `AddedTeam`                   |
| TeamMember    | TeamMembers                     | Implemented — `AddedTeamMember`             |
| PuzzleAttempt | PuzzleAttempts                  | Implemented — `AddedPuzzleAttempt`          |
| HintUsage     | HintUsages                      | Implemented — `AddedHintUsage`              |
| GameResult    | GameResults                     | Implemented — `AddedGameResult`             |
| Report        | Reports                         | Implemented — `AddedReport`                 |

## Design notes

- All primary keys are **string GUIDs** (`Guid.NewGuid().ToString()` in the constructor), matching ASP.NET Core Identity's string user IDs.
- **Game.Story** holds the narrative that makes the puzzles solvable. It is included in game details and session responses so players can reread the clues while playing. Seeded stories contain the exact numbers, names, and formulas used by the seeded puzzle answers.
- **AnswerHash** stores the protected answer representation server-side; it is never sent to the client before the puzzle is solved (anti-cheating requirement).
- **Hint.Text** points the player back to the relevant part of the story. **HintUsage** records each revealed hint, so a hint is only penalized once per session.
- **Hint.PenaltyPoints** is deducted from the puzzle score when a hint is used (scoring rule).
- **Puzzle.Order** drives the sequential unlock: a correct answer unlocks the puzzle with the next order value.
- **GameSession.PlayerId** is set for solo play; **GameSession.TeamId** is set for team play. Exactly one should identify the participant.
- Session timestamps are stored and serialized as **UTC** so the frontend countdown is correct regardless of the browser's local timezone.
- Deleting a **Category** or **User** does not cascade to its **Games** (Restrict); deleting a **Game** cascades to its **Puzzles**, and deleting a **Puzzle** cascades to its **Hints**.
