# Low-level design

Eight small projects in C# and Java. Follow a reservation from a seat selection to a price, compare ways to settle a group expense, or see what changes when two threads share a counter.

## Start with a booking

With the .NET 10 SDK installed, run this from the repository root.

```sh
dotnet run --project booking/console
```

The demo books seats 1, 2 and 3 for a total of 500. Start in [Program.cs](booking/console/Program.cs), follow the request into [BookingService](booking/console/Services/BookingService.cs), then compare it with the [HTTP endpoint](booking/api/Controllers/BookingController.cs). The console demo uses in-memory data.

## Explore the projects

| Project | What to look for | How to try it |
| --- | --- | --- |
| [Ticket booking](booking/console) | How seat availability and pricing interact | `dotnet run --project booking/console` |
| [Booking API](booking/api) | Controllers, services, repositories and EF Core | [Inspect the routes](#api-exercises) |
| [Expense settlement](expenses/settlement) | Two priority queues match debtors with creditors | `dotnet run --project expenses/settlement` |
| [Expense CLI](expenses/cli) | How a command picks its handler | `dotnet run --project expenses/cli` |
| [Settlement API](expenses/api) | Request models, settlement strategies and migrations | [Inspect the routes](#api-exercises) |
| [Tic-tac-toe](games/tic-tac-toe) | A player factory and separate row and column win checks | `dotnet run --project games/tic-tac-toe` |
| [Snakes and ladders](games/snakes-and-ladders) | Building a random board and rotating turns in a queue | `dotnet run --project games/snakes-and-ladders` |
| [Concurrency](concurrency) | Executors, futures, locks and semaphores | [Run a Java example](concurrency/README.md) |

## Build and check

Open [LowLevelDesign.slnx](LowLevelDesign.slnx) or run `dotnet build LowLevelDesign.slnx` to compile all seven C# projects. The [Java exercises](concurrency) use JDK 21 or later.

With both toolchains and PowerShell 7 installed, run `pwsh -File scripts/check.ps1` to build both languages and check the console demos and Java merge sort. The checks run locally without a database.

## API exercises

Run either command from the repository root. Each development server exposes its OpenAPI document without requiring a database query.

| Command | OpenAPI document | Implementation notes |
| --- | --- | --- |
| `dotnet run --project booking/api --launch-profile http` | [localhost:5097](http://localhost:5097/openapi/v1.json) | Database requests use SQL Server. The context calls `EnsureCreated` when first resolved. |
| `dotnet run --project expenses/api --launch-profile http` | [localhost:5246](http://localhost:5246/openapi/v1.json) | The service registration and user settlement logic are unfinished. Use the console project for a complete sample calculation. |

For database experiments, point `ConnectionStrings__TbContext` or `ConnectionStrings__SplitWiseDatabase` at a disposable local SQL Server database. Keep credentials outside the repository.

## History

The original commits remain in the Git history. The [ticket booking base](https://github.com/shahbaaz12/low-level-design/tree/ticket-booking/base-structure) captures the earlier controller, service and repository example. Use `git log --first-parent` for the combined project timeline.
