# Movie Library — HW_15

A full-stack Movie Library application built with **ASP.NET Core Web API**, **Entity Framework Core**, **SQL Server**, and **React**.

This project extends the previous Movie Library implementation with movie screening schedules, session management, filtering, sorting, and movie details.

## Technologies

### Backend
- C#
- ASP.NET Core Web API (.NET 10)
- Entity Framework Core
- SQL Server LocalDB
- ASP.NET Core Identity
- JWT Authentication
- AutoMapper
- FluentValidation
- Swagger / OpenAPI

### Frontend
- React
- JavaScript
- Vite
- CSS
- Fetch API

## Features

### Movie Management
- Retrieve movies from the API.
- View movie details.
- Create and delete movies.
- Movie information includes title, description, release year, genre, director, country, poster URL, and other metadata.
- Movie deletion is rejected when the movie has upcoming screening sessions.

### Movie Sessions
- Create, retrieve, update, and delete movie sessions.
- Each session contains:
  - Movie ID
  - Start date and time
  - Hall name
  - Ticket price
  - Number of available seats
- Each session is associated with an existing movie.
- Session responses include the movie title.
- Only upcoming sessions are displayed in the schedule.
- Session data is stored in the SQL database.

### Validation
- The selected movie must exist.
- Hall name cannot be empty.
- Ticket price cannot be negative.
- Available seats cannot be negative.
- New sessions must have a future start date and time.
- Updating a session with a past date and time is not allowed.
- Invalid data is rejected before being saved.
- Movies with upcoming sessions cannot be deleted.

### Movie Schedule
- Display all upcoming movie sessions.
- Filter sessions by date.
- Filter sessions by maximum ticket price.
- Sort sessions by the nearest start time.
- Display movie title, date, time, hall, price, and available seats.
- Dates and times are displayed using the Europe/Warsaw timezone.

### Movie Details
- View detailed information about a selected movie.
- Display upcoming sessions associated with that movie.
- Navigate back to the movie list.

### Authentication
- User registration and login.
- JWT-based authentication for protected movie operations.
- ASP.NET Core Identity for user management.

## API Endpoints

### Movie Sessions

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/MovieSession` | Get all upcoming sessions |
| GET | `/api/MovieSession/{id}` | Get a session by ID |
| GET | `/api/MovieSession/movie/{movieId}` | Get upcoming sessions for a movie |
| POST | `/api/MovieSession` | Create a session |
| PUT | `/api/MovieSession/{id}` | Update a session |
| DELETE | `/api/MovieSession/{id}` | Delete a session |

### Movie Management

The Movie API supports retrieving, creating, updating, and deleting movies.

Movie deletion is additionally validated to prevent deleting movies that have upcoming sessions.

### Example: Create Movie Session

**POST** `/api/MovieSession`

```json
{
  "movieId": 8,
  "startsAt": "2027-01-15T18:30:00+01:00",
  "hallName": "Hall 1",
  "price": 35.50,
  "availableSeats": 120
}
```

## Project Structure

```text
MovieLibrary/
├── Bll/
│   ├── DTO/
│   ├── Service/
│   └── ...
├── DLL/
│   ├── Migrations/
│   ├── Repository/
│   └── ...
├── Domain/
│   ├── Models/
│   └── ...
├── UI/
│   ├── Controllers/
│   ├── ...
│   └── Program.cs
├── client/
│   ├── src/
│   │   ├── components/
│   │   │   ├── AddMovie.jsx
│   │   │   ├── Login.jsx
│   │   │   ├── Register.jsx
│   │   │   ├── MovieList.jsx
│   │   │   ├── MovieDetails.jsx
│   │   │   ├── MovieSessions.jsx
│   │   │   └── SessionManagement.jsx
│   │   ├── services/
│   │   │   └── api.js
│   │   ├── App.jsx
│   │   ├── App.css
│   │   └── index.css
│   └── package.json
└── README.md
```

## Database

The application uses SQL Server LocalDB and Entity Framework Core Code First migrations.

### MovieSession Migration

Migration name:

`AddMovieSessions`

The migration creates the `MovieSessions` table and configures the one-to-many relationship between `Movie` and `MovieSession`.

Each movie can have multiple screening sessions.

The session price uses decimal precision `(10, 2)`.

### Applying Migrations

Open the Package Manager Console in Visual Studio and run:

```powershell
Update-Database
```

Alternatively, from the solution directory:

```bash
dotnet ef database update --project DLL --startup-project UI
```

## Installation and Running

### Requirements

- .NET 10 SDK
- SQL Server LocalDB
- Node.js and npm
- Visual Studio or another compatible IDE

### 1. Clone the Repository

```bash
git clone https://github.com/Amber-XD/ASP_HW_15-MovieLibrary-.git
cd ASP_HW_15-MovieLibrary-
```

### 2. Configure the Backend

Open `UI/appsettings.json` and configure the database connection string and JWT settings.

Make sure SQL Server LocalDB is installed.

### 3. Apply Database Migrations

From Visual Studio Package Manager Console:

```powershell
Update-Database
```

Or use the .NET CLI command shown in the Database section.

### 4. Run the Backend

Set `UI` as the startup project in Visual Studio and run the application.

Swagger is available at:

`https://localhost:7178/swagger`

The exact URL may depend on the configured launch settings.

### 5. Run the Frontend

Open a terminal in the `client` directory:

```bash
npm install
npm run dev
```

Open the local URL provided by Vite in your browser.

## Testing

The following functionality was tested:

- Creating movie sessions with valid data.
- Retrieving sessions by ID.
- Retrieving sessions for a specific movie.
- Updating existing sessions.
- Deleting sessions.
- Rejecting negative ticket prices.
- Rejecting negative available seat counts.
- Rejecting sessions with past start dates.
- Rejecting sessions with an empty hall name.
- Rejecting sessions for non-existing movies.
- Returning 404 for non-existing sessions.
- Preventing deletion of movies with upcoming sessions.
- Filtering sessions by date and maximum price.
- Sorting sessions by start time.
- Displaying upcoming sessions on movie details pages.
- Verifying database persistence after restarting or refreshing the application.

## Demo Video

**HW_15 Application Demonstration (under 3 minutes):**

[Watch the Demo Video](https://youtu.be/yWZ0f73VPJI)

## Author

Amber-XD

GitHub: [Amber-XD](https://github.com/Amber-XD)