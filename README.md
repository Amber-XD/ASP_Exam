# CINEMORA — Online Cinema Subscription Platform

CINEMORA is a full-stack online cinema platform built with **ASP.NET Core Web API**, **Entity Framework Core**, **SQL Server**, and **React**.

The application provides subscription-based access to a movie catalog. Users can choose between Free, Standard, and Premium plans, while the backend controls movie availability according to subscription tiers.

The project also integrates **Stripe Checkout** for subscription payments and webhook processing.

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
- MediatR
- Stripe.NET
- Swagger / OpenAPI
- Serilog

### Frontend
- React
- JavaScript
- Vite
- CSS
- Fetch API

## Features

### Authentication
- User registration and login.
- JWT-based authentication.
- ASP.NET Core Identity for user management.
- Protected endpoints for authenticated operations.

### Movie Management
- Retrieve available movies.
- View detailed movie information.
- Create, update, and delete movies.
- Movie catalog with subscription tier requirements.
- Movie availability is controlled by the user's subscription.

### Subscription Plans
The platform provides three subscription tiers:

| Plan | Price | Duration |
|---|---:|---|
| Free | 0 PLN | Free |
| Standard | 29.99 PLN | 30 days |
| Premium | 49.99 PLN | 30 days |

- Retrieve available subscription plans.
- View the current user's subscription.
- Track subscription expiration dates.
- Automatically fall back to the Free tier after expiration.
- Renew subscriptions while preserving unused subscription time.
- Upgrade to a higher subscription tier.
- Subscription prices and durations are controlled by the backend.

### Movie Access Control
- Movies have a required subscription tier.
- Users can access movies according to their active subscription.
- The backend validates subscription access before providing movie streaming URLs.
- Movie URLs are not exposed through the public movie catalog.
- Unauthorized access to restricted movies is rejected.

### Stripe Payment Integration
- Stripe Checkout integration for subscription purchases.
- Test-mode payment processing.
- Webhook handling for completed checkout sessions.
- Payment transaction records stored in the database.
- Webhook signature verification.
- Idempotent payment processing to prevent duplicate subscription updates.
- Payment amount and currency validation.

### Architecture and Validation
- Separate Domain, DLL, BLL, and UI layers.
- Repository and service-based architecture.
- MediatR Commands and Queries.
- DTO-based API communication.
- AutoMapper object mapping.
- FluentValidation for request validation.
- Asynchronous database operations.
- Structured logging with Serilog.

## API Endpoints

### Authentication

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/Auth/register` | Register a new user |
| POST | `/api/Auth/login` | Authenticate a user |

### Subscriptions

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Subscription/plans` | Get available subscription plans |
| GET | `/api/Subscription/me` | Get the current user's subscription |
| GET | `/api/Subscription/movies` | Get movies accessible to the current user |
| GET | `/api/Subscription/movies/{id}/watch` | Check access and retrieve movie URL |
| POST | `/api/Subscription/checkout` | Create a Stripe Checkout session |
| POST | `/api/Subscription/webhook` | Process Stripe webhook events |

### Movies

The Movie API supports retrieving movie information and performing movie management operations.

Movie visibility and management permissions are handled by the backend.

## Database

The application uses **SQL Server LocalDB** and **Entity Framework Core Code First migrations**.

Main database entities include:

- `User`
- `Movie`
- `MovieComment`
- `MovieSession`
- `SubscriptionPlan`
- `UserSubscription`
- `PaymentTransaction`

### Subscription Database Design

- Each user has one subscription record.
- Subscription plans define available tiers, prices, and durations.
- Subscription records contain start and expiration dates.
- Payment transactions are associated with subscription purchases.
- Unique database indexes help prevent duplicate payment processing.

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
- Stripe account for payment testing
- Stripe CLI for local webhook testing

### 1. Clone the Repository

```bash
git clone https://github.com/Amber-XD/ASP_Exam.git
cd ASP_Exam
```

### 2. Configure the Backend

Configure the database connection string and JWT settings in `UI/appsettings.json`.

Configure Stripe credentials using .NET User Secrets:

```bash
dotnet user-secrets init --project UI
dotnet user-secrets set "Stripe:SecretKey" "YOUR_STRIPE_SECRET_KEY" --project UI
dotnet user-secrets set "Stripe:WebhookSecret" "YOUR_STRIPE_WEBHOOK_SECRET" --project UI
```

Do not commit Stripe secret keys or webhook signing secrets to the repository.

### 3. Apply Database Migrations

From the solution directory:

```bash
dotnet ef database update --project DLL --startup-project UI
```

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

### 6. Configure Stripe Webhooks

For local webhook testing, run:

```bash
stripe listen --events checkout.session.completed --forward-to https://localhost:7178/api/Subscription/webhook
```

Store the webhook signing secret provided by Stripe CLI in User Secrets.

## Testing

The following functionality was tested:

- User registration and authentication.
- Retrieving available subscription plans.
- Retrieving the current user's subscription.
- Subscription expiration handling.
- Subscription tier-based movie access.
- Blocking access to restricted movies.
- Creating Stripe Checkout sessions.
- Processing completed Stripe Checkout webhooks.
- Payment transaction persistence.
- Duplicate webhook event protection.
- Payment amount and currency validation.
- Retrieving accessible movies.
- Retrieving movie streaming URLs after access validation.
- Database persistence after application restarts.
- Frontend production build using Vite.

## Project Structure

```text
ASP_Exam/
├── Bll/
│   ├── Commands/
│   ├── DTO/
│   ├── MapperProfile/
│   ├── Queries/
│   └── Service/
├── DLL/
│   ├── Context/
│   ├── Migrations/
│   └── Repository/
├── Domain/
│   ├── Enums/
│   └── Models/
├── UI/
│   ├── Configuration/
│   ├── Contracts/
│   ├── Controllers/
│   ├── MapperProfile/
│   ├── Validators/
│   └── Program.cs
├── client/
│   ├── src/
│   │   ├── components/
│   │   ├── services/
│   │   ├── App.jsx
│   │   └── App.css
│   └── package.json
└── README.md
```

## Author

**Amber-XD**

GitHub: https://github.com/Amber-XD