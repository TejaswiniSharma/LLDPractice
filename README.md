# LLD Practice

A collection of Low-Level Design problems implemented in C# (.NET 10), each with a corresponding test suite.

## Problems

| Problem | File | Description |
|---|---|---|
| LRU Cache | `LRUPractice.cs` | Least-Recently-Used cache backed by a doubly-linked list and a dictionary for O(1) get/put. |
| Rate Limiter | `RateLimiter.cs` | Token-bucket rate limiter with lazy, time-based refill per user. |
| In-Memory Cache | `InMemoryCache.cs` | TTL-based cache with lazy expiry on access and an active background cleanup scheduler. |
| Pizza Price Calculator | `PizzaPriceCalculator.cs` | Calculates pizza price from configurable crust, sauce, toppings, and size using `appsettings.json`. |
| Product Fetcher | `ProductFetcher.cs` | Composable filter pipeline (category, brand, price range, rating, on-sale) over a product catalogue. |
| File Processing Aggregation | `FileProcessingAggregation.cs` | Parses an expense CSV and produces per-customer spend reports with date-range filtering. |
| Package Locker | `PackageLocker.cs` | Smart locker system — deposit a package into a size-matched compartment, receive a time-limited token, pick up with the token. |
| Log Anomalies | `LogAnamolies.cs` | Detects anomalous support tickets from a chronological action log (duplicate opens, wrong agent closes, intervening actions, unclosed tickets). |

## Project structure

```
LLDPractice/
├── *.cs              # Problem implementations
├── Test/
│   └── *Tests.cs     # Console-based test suites
├── appsettings.json  # Config for PizzaPriceCalculator
└── Program.cs        # Entry point — runs all test suites
```

## Running

```bash
dotnet run
```

Each test suite prints `[PASS]` / `[FAIL]` per case to stdout.
