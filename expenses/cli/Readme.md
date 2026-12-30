# Command dispatch

Run `dotnet run --project expenses/cli` from the repository root. Enter `RegisterUser demo@example.org sample` and press Enter. Submit an empty line to exit.

[CommandExecutor](CommandHandlers/CommandExecutor.cs) finds the first registered command whose `Matches` method accepts the input. [RegisterUserCommand](CommandHandlers/Commands/RegisterUserCommand.cs) prints a demonstration message. Use dummy input only. No account is created.

To add a command, implement [ICommand](CommandHandlers/ICommand.cs) and register the handler in [Program.cs](Program.cs).
