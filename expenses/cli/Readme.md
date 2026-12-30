#  SplitwiseApp (Console-Based)

A simple CLI-based expense sharing app inspired by Splitwise. Built using the **Command Design Pattern** in C# for clean extensibility and modular command handling.

---

##  Project Structure

SplitwiseApp/
│
├── Program.cs
├── CommandHandler/
│ ├── ICommand.cs
│ ├── CommandExecutor.cs
│ ├── Commands/
│		└── RegisterUserCommand.cs




---

##  Design Pattern Used

### Command Design Pattern

- Each user command (e.g., `RegisterUser`) is encapsulated in a class.
- This allows you to add or remove commands without changing the core logic.
- Promotes **Open/Closed Principle** – extend behavior without modifying existing code.

---

##  Example Usage

### Input: RegisterUser john@example.com 123456


### Output: User registered with email: john@example.com, password: 123456



---

## 🚀 How It Works

1. **Program.cs**
   - Entry point.
   - Accepts user input.
   - Delegates execution to `CommandExecutor`.

2. **CommandExecutor**
   - Stores and runs the appropriate command handler.

3. **RegisterUserCommand**
   - Implements `ICommand` interface.
   - Matches and executes `RegisterUser` command.

---

## 🧩 Adding New Commands

To add a new command (e.g., `CreateGroup`):

1. Create a new file `CreateGroupCommand.cs` in `Commands/`
2. Implement the `ICommand` interface:
   ```csharp
   public class CreateGroupCommand : ICommand
   {
       public bool Matches(string input) => input.StartsWith("CreateGroup");
       public void Execute(string input) { /* your logic here */ }
   }

3. Register it in Program.cs:

commandExecutor.Add(new CreateGroupCommand());