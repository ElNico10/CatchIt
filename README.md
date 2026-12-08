# CatchIt

CatchIt is a deal-finder and price-history desktop app. Search for a product, compare its price across
marketplaces, see how that price has moved over time, spot sales, find cheaper or better-reviewed alternatives,
and keep a watchlist with target prices.

It is a Windows Forms app written in C# on .NET 10, with a local SQLite database. It was built by Group 13
(Nicholas Cruz and Daniel Ramirez) for WSU CPTS 322.

> ## Important: the prices are simulated
>
> **Every price, price history and seller rating in CatchIt is simulated demonstration data.** The app makes no
> calls to any marketplace or other live service, and nothing here reflects what any real store charges.
> Product names, brands and review ratings come from the local seeded catalog (see
> [Where the data comes from](#where-the-data-comes-from)). The app says so on the search results, the product
> detail window, the watchlist and the dashboard.

## What you can do

| Feature | What it does |
| --- | --- |
| **Search** | Type a product name, brand or keyword; results update as you type. Every word you type must match the start of a word in the product's name or keywords, ignoring case ("wireless head" finds "Apex Wireless Headphones"). Results are listings, cheapest first, with the marketplace, seller rating and price. Press Search for the full, exact search. |
| **Filters** | Narrow by brand quality (Budget, Standard, Premium) and by minimum seller rating. With no text, the filters browse the whole catalog. |
| **On Sale flag** | A listing is marked *On Sale* when its price is at least 10% below its 90-day average. It is never marked without enough history to compute an average. |
| **Product detail** | Double-click a result for the price, lowest and highest recorded price with dates, the 90-day average, ratings, and a price-history chart you can switch between 3 months, 6 months, 12 months and all history. A product with under a week of history shows "Not enough price history available". |
| **Alternatives** | Up to three suggestions on the detail window: the cheapest option (cheaper and a lower brand tier), a better-reviewed one, and one that may drop soon (its biggest seasonal price drop last year, named by sale event). A product that qualifies for two slots is shown once with both reasons. |
| **Accounts** | Register with an email and password, log in and out, and change your name, email and password on the profile screen. Passwords need at least 8 characters with a letter and a number and are stored only as BCrypt hashes. |
| **Account confirmation** | New accounts show a banner and can still use the app. Confirm with a 6-digit code (valid for 15 minutes). The code is delivered by a **simulated email**: a window that appears on screen, nothing is sent. |
| **Password reset** | "Forgot password?" on the login screen asks for your email and sends a 6-digit code by **simulated email**. Enter the code and a new password to reset it. The code expires after 15 minutes and stops working after 5 wrong tries. |
| **Admin price refresh** | Administrators see a *Refresh prices (admin)* button on the main window. It moves every listing's **simulated** price by up to 5% and logs the refresh. Other users and guests cannot use it. |
| **Guest mode** | Search, prices, history, sale flags, filters and alternatives work without an account. The watchlist, dashboard and profile need one, because they save data. |
| **Watchlist** | Add a product from its detail window, remove it, and set an optional target price. Duplicates are not allowed and a target must be above $0. |
| **Dashboard** | Opens with a *Below Target Price* list of watched products whose lowest current price has reached the target, and a *Not at target yet* list sorted closest first. Each row shows the gap to the target and how the price compares with its 90-day average. There are no emails or push notifications. |

## Requirements

- Windows 10 or 11
- The [.NET 10 SDK](https://dotnet.microsoft.com/download) (to build and run from source)
- Git

No database server, account, API key or internet connection is needed to run the app.

## Setup and run

```bash
git clone https://github.com/ElNico10/CatchIt.git
cd CatchIt
dotnet build CatchIt.slnx
```

**1. Create the demo data** (do this once, before the first run):

```bash
src/CatchIt.App/bin/Debug/net10.0-windows/CatchIt.App.exe --seed
```

There is no console output. A message box appears and the program exits:

```
Database seeded with simulated demo data in X.Xs.
Within the 5-minute limit.
C:\Users\<you>\AppData\Local\CatchIt\catchit.db
```

(The seconds shown depend on your machine. The seed is expected to finish within 5 minutes and warns if it does not.)
Seeding is safe to repeat; it does not create duplicates. It creates a demo account, an admin account, a small catalog of headphones, monitors, keyboards and speakers sold on four simulated marketplaces
(ShopMart, BargainBay, MegaStore, QuickBuy), about 400 days of simulated price history for each listing, and
alternative-product links.

**2. Start the app:**

```bash
src/CatchIt.App/bin/Debug/net10.0-windows/CatchIt.App.exe
```

or press F5 in Visual Studio, or run `dotnet run --project src/CatchIt.App`. Choose **Continue as guest**,
register a new account, or log in with the demo account:

| Email | Password |
| --- | --- |
| `demo@catchit.test` | `Demo1234!` |

The demo account is already confirmed. A newly registered account is not; its confirmation code appears in the
simulated email window.

To try the admin price refresh, log in with the seeded administrator account instead:

| Email | Password |
| --- | --- |
| `admin@catchit.test` | `Admin1234!` |

The refresh can also be run without opening the app:

```bash
src/CatchIt.App/bin/Debug/net10.0-windows/CatchIt.App.exe --refresh-prices admin@catchit.test Admin1234!
```

A message box reports how many listings were updated. A non-admin account is refused and nothing changes.

To start over, close the app, delete `%LocalAppData%\CatchIt\catchit.db`, and seed again.

## Where the data comes from

- **The demo catalog** comes from the seeder (`--seed`), which writes fixed sample products and generates
  prices and seller ratings from a fixed random seed, so the same data is created every time.
- **A larger catalog (optional).** `--import` loads real product names, brands, review ratings and base prices
  from an [Amazon Reviews 2023](https://amazon-reviews-2023.github.io/) item-metadata file
  (`meta_<Category>.jsonl.gz`) and builds the rest (marketplace listings, seller ratings, price history, brand
  quality tiers and alternatives) as simulated data:

  ```bash
  src/CatchIt.App/bin/Debug/net10.0-windows/CatchIt.App.exe --import path\to\meta_Electronics.jsonl.gz --limit 100000
  ```

  `--limit` is optional; without it the whole file is loaded. The full Electronics file is about 1.3 GB,
  takes a few minutes and produces a database of several GB. **The dataset is not included in this repository**
  and is not needed to run the app. Check the dataset's own terms before using it.
- **Prices and ratings are never live.** Marketplace prices, price history and seller ratings are always
  generated by the app.

## Your data and privacy

Everything stays on your machine, in one SQLite file at `%LocalAppData%\CatchIt\catchit.db`. The app does not
use the network. Passwords are stored as BCrypt hashes, never in plain text, and a session ends when the app
closes.

## Tests

```bash
dotnet test CatchIt.slnx
```

The suite (about 460 tests, roughly 40 seconds) covers accounts and access rules, confirmation, profile, password reset and
password changes, search accuracy checked against an independent brute-force oracle, filters, price history,
sale detection, chart math, alternatives, the watchlist, the dashboard, and the bulk importers.

## Web app and deployment

A web version (`src/CatchIt.Web`, ASP.NET Core Razor Pages) runs on the same `CatchIt.Core` code and has every desktop screen:
search with filters, product pages with price history chart and alternatives, register and confirm account,
password reset, profile, watchlist with target prices, dashboard, and the admin price refresh. Run it with `docker compose up -d --build`
(site at http://localhost:8080, seeded demo data kept in a Docker volume). Each push to `main` builds the image,
publishes it to Docker Hub and deploys it to Render's free tier (`.github/workflows/docker-publish.yml`). Setup,
deploying and the free tier's limits are in [docs/DEPLOYMENT.md](docs/DEPLOYMENT.md).

Live demo: https://catchit-4kjh.onrender.com (free tier, so the first load after idle takes about a minute;
the demo login is in the account table above). The image is published at https://hub.docker.com/r/elnico10/catchit.

## Project layout

```
src/CatchIt.Core       Logic with no UI: Auth, Data (database, seeder, importers), Pricing, Search
src/CatchIt.App        The Windows Forms screens and Program.cs
src/CatchIt.Web        The web app (Razor Pages)
tests/CatchIt.Tests    xUnit tests
tests/CatchIt.WebTests Selenium tests against the running web app
scripts/smoke-test.sh  Post-deploy checks
scripts/load-test.sh   20 concurrent users and page-load times
docs/DEPLOYMENT.md     How the web app is deployed
github-issues/         The user stories, one file each
```

## Not included

- The desktop app does not cover requirements aimed at a hosted web app (HTTPS, many concurrent users,
  free-host page-load times). Those are being built in the web app; automated deployment is described in
  [docs/DEPLOYMENT.md](docs/DEPLOYMENT.md).
