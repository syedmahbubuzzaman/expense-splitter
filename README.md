# Expense Splitter

A small C# console app that splits a bill between people without losing a cent.

Dividing 100.00 by 3 gives 33.33 each, which only adds up to 99.99. This app
hands the leftover cents out one at a time, so the shares always add up to the
exact total.

## Requirements

- .NET 8 SDK

## Usage

```bash
dotnet run -- <total> <people>
```

| Argument | Meaning | Rules |
| --- | --- | --- |
| `total` | Bill amount | 0 to 1,000,000, up to two decimal places |
| `people` | Number of people | Whole number, 1 or more |

Example:

```text
$ dotnet run -- 100 3
Person 1: 33.34
Person 2: 33.33
Person 3: 33.33
```

Invalid input prints the usage line and exits with code 1.

## Project files

- `Program.cs`: argument handling and the splitting logic
- `ExpenseSplitter.csproj`: project settings
- `README.md`: this guide
