# Ocean Flame Restaurant App

Ocean Flame is a restaurant website and admin dashboard built with ASP.NET Core 6 (Razor Pages and API controllers), Entity Framework Core and SQLite. Customers browse the menu, place orders and book tables; staff manage the menu, stock, orders, reservations and system settings from an admin area.

The project also demonstrates several design patterns: Repository and Unit of Work for data access, Adapter and Factory for payment providers, and Singleton for system configuration. `Documentation.pdf` describes the design in detail.

## Features

- **Menu:** dishes are loaded from the database, grouped by category, with images and stock levels.
- **Orders:** customers build an order in the browser and confirm it. The server checks stock, prices every line from the database and deducts stock.
- **Reservations:** a booking form stores name, contact details, party size and a message.
- **Admin area:** session-based login, menu editing (add, edit, delete, stock changes), order and reservation status updates, and a dashboard with daily sales, top-selling items, settings and a payment test.

## Requirements

- .NET SDK 6.0 or later. The project targets `net6.0`. With only a newer runtime installed (for example .NET 8), set `DOTNET_ROLL_FORWARD=Major` before running.

## Getting started

```bash
git clone https://github.com/ahmedtayel714/restaurant-app-Ocean-flame-.git
cd restaurant-app-Ocean-flame-/Restuarant

# Admin account (stored outside the repository, see below)
dotnet user-secrets init
dotnet user-secrets set "AdminCredentials:Email" "you@example.com"
dotnet user-secrets set "AdminCredentials:Password" "choose-a-strong-password"

dotnet restore
dotnet run
```

Open http://localhost:5000. The admin area is at http://localhost:5000/Admin/Login.

On the first run the app creates `restaurant.db` (SQLite) and seeds ten menu items, two sample orders and the default settings (14% tax, EGP).

## Admin account

The admin email and password are read from configuration under `AdminCredentials:Email` and `AdminCredentials:Password`. They are not stored in the source code. Set them in one of these ways:

- **User secrets** (recommended for development): the `dotnet user-secrets` commands above. Secrets are stored in your user profile, not in the project folder.
- **Environment variables:** `AdminCredentials__Email` and `AdminCredentials__Password` (note the double underscore).

If neither is set, the login page shows a message that admin login is not configured.

Every page under `/Admin` requires an admin session, for both viewing and form submissions. The order and reservation listing APIs and the dashboard's settings and payment-test actions return `401 Unauthorized` without one.

## Project structure

```
Restuarant/
├── Program.cs                     # Services, admin page protection, database seeding, routing
├── appsettings.json               # Connection string and logging
├── Core/Interfaces/               # IGenericRepository, IUnitOfWork
├── Data/                          # RestaurantContext (EF Core), GenericRepository, UnitOfWork
├── Filters/AdminAuthFilters.cs    # Admin session checks for pages and API actions
├── Models/                        # MenuItem, Order, OrderItem, Reservation, SystemSettings
├── Migrations/                    # EF Core migrations
├── controllers/
│   ├── OrderController.cs         # /api/Order
│   ├── ReservationController.cs   # /api/Reservation
│   └── AdminDashboardController.cs# /AdminDashboard (reports, settings, payment test)
├── Services/
│   ├── Adapter/                   # IPaymentProcessor, PayPalAdapter, StripeAdapter (simulated)
│   ├── Factory/PaymentFactory.cs  # Creates a payment adapter by name
│   ├── Configuration/RestaurantConfig.cs  # Singleton settings
│   └── Reporting/ReportingService.cs      # Daily sales, top items, pending reservations
├── Pages/
│   ├── Index.cshtml               # Public site: menu, order cart, booking form
│   └── Admin/                     # Login, Index, Menu, Orders, Reservations
├── Views/AdminDashboard/          # Dashboard view
└── wwwroot/                       # CSS, JavaScript (script.js), images and libraries
```

## API

| Method | Endpoint | Access | Description |
|---|---|---|---|
| POST | `/api/Order/confirm` | Public | Body: list of `{ "name", "quantity" }`. Prices come from the database; unknown items and quantities below 1 are rejected. |
| GET | `/api/Order/all` | Admin | All orders with their items |
| POST | `/api/Reservation/book` | Public | Body: a `Reservation` |
| GET | `/api/Reservation/all` | Admin | All reservations |

## Payments

The PayPal and Stripe adapters are simulations for the design-pattern demo. They do not contact any payment provider and no real payment is taken.

## License

No license has been chosen yet, so all rights are reserved by the author.
