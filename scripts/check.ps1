#Requires -Version 7.0
$ErrorActionPreference = 'Stop'
Push-Location (Join-Path $PSScriptRoot '..')
try {
    dotnet build LowLevelDesign.slnx --configuration Release --nologo
    if ($LASTEXITCODE -ne 0) { throw 'C# build failed' }

    $sources = @(Get-ChildItem concurrency/src -Recurse -Filter *.java | ForEach-Object FullName)
    javac --release 21 -encoding UTF-8 -d concurrency/out @sources
    if ($LASTEXITCODE -ne 0) { throw 'Java build failed' }

    function Test-ConsoleExample([string]$directory, [string]$name, [string]$expected, [string[]]$lines = @('')) {
        $output = $lines | dotnet "$directory/bin/Release/net10.0/$name.dll" | Out-String
        if ($LASTEXITCODE -ne 0 -or $output -notmatch $expected) {
            throw "$name failed. Output was $output"
        }
        Write-Output "$name passed"
    }

    Test-ConsoleExample booking/console BMS 'Total Price: 500\s+Seats Booked: 1, 2, 3'
    Test-ConsoleExample expenses/settlement AmountSplit 'pays User John'
    Test-ConsoleExample expenses/cli CLIFrameWork 'Registration demo for demo@example.org' @('RegisterUser demo@example.org sample', '')
    Test-ConsoleExample games/snakes-and-ladders SnakeAndLadder 'Winner: Player [12] with position 100'
    # Try each cell once. Occupied cells are rejected and the bot can pick any free cell.
    $moves = @('Human', 'Bot') + @(foreach ($row in 0..2) { foreach ($column in 0..2) { $row; $column } })
    Test-ConsoleExample games/tic-tac-toe TicTacToe 'The winner is|The game is a draw' $moves

    $sorted = java -cp concurrency/out _3_Callable.Client
    if ($LASTEXITCODE -ne 0 -or $sorted -notcontains '[1, 2, 3, 5, 6, 7, 8, 9]') {
        throw 'Java merge sort failed'
    }
    Write-Output 'Java merge sort passed'
}
finally {
    Pop-Location
}
