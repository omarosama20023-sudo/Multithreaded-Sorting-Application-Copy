# Multithreaded Sorting Application

## Project overview
This is a C# console application for the Operating Systems course. It demonstrates the use of threads by dividing an integer array, sorting the two parts concurrently, and merging the results.

## Thread responsibilities
| Thread | Responsibility |
|---|---|
| T1 | Read integer values from the user |
| T2 | Split the input array into two parts |
| T3 | Sort the first part using Quick Sort |
| T4 | Sort the second part using Insertion Sort |
| T5 | Merge the two sorted parts |
| T6 | Display the arrays and execution times |

T3 and T4 run concurrently. The program uses `Thread.Start()` to start a thread and `Thread.Join()` to wait for it to finish before starting a dependent task.

## Requirements
- .NET 8 SDK (or a compatible newer .NET SDK)
- Visual Studio 2022, Visual Studio Code, or the `dotnet` command-line tool

## Run using Visual Studio
1. Open `MultithreadedSortingApplication.csproj`.
2. Build the project.
3. Run the application.
4. Enter integers separated by spaces or commas.

## Run using the terminal
Open a terminal in this folder and run:

```bash
dotnet run
```

## Example input
```text
45 12 89 3 21 67 5 34 10 1
```

Expected final sorted array:
```text
1 3 5 10 12 21 34 45 67 89
```

## Notes
- The program accepts negative and positive integers.
- The input cannot be empty.
- The program checks that every entered value is a valid integer.
- The displayed execution times measure each sorting method on its own half of the input. They are not a controlled benchmark because the algorithms may process different data and have different input sizes.
