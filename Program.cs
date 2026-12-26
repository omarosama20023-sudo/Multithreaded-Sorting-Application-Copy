using System;
using System.Diagnostics;
using System.Threading;

class Program
{
    static int[] numbers = Array.Empty<int>();
    static int[] firstPart = Array.Empty<int>();
    static int[] secondPart = Array.Empty<int>();
    static int[] sortedNumbers = Array.Empty<int>();

    static readonly Stopwatch quickSortWatch = new Stopwatch();
    static readonly Stopwatch insertionSortWatch = new Stopwatch();

    static void Main(string[] args)
    {
        Console.Title = "Multithreaded Sorting Application";

        Console.WriteLine("==========================================");
        Console.WriteLine("       MULTITHREADED SORTING PROJECT");
        Console.WriteLine("==========================================");

        // T1: Read the numbers
        Thread inputThread = new Thread(InputNumbers);
        inputThread.Start();
        inputThread.Join();

        // T2: Divide the array into two parts
        Thread splitThread = new Thread(SplitArray);
        splitThread.Start();
        splitThread.Join();

        // T3 and T4: Sort both parts at the same time
        Thread quickSortThread = new Thread(QuickSortTask);
        Thread insertionSortThread = new Thread(InsertionSortTask);

        Console.WriteLine("\nStarting sorting threads...");
        quickSortThread.Start();
        insertionSortThread.Start();

        quickSortThread.Join();
        insertionSortThread.Join();

        // T5: Merge the sorted parts
        Thread mergeThread = new Thread(MergeArrays);
        mergeThread.Start();
        mergeThread.Join();

        // T6: Display the results
        Thread outputThread = new Thread(DisplayResults);
        outputThread.Start();
        outputThread.Join();

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

    // T1: Input Thread
    static void InputNumbers()
    {
        Console.WriteLine("\nT1 - INPUT THREAD");

        while (true)
        {
            Console.Write("Enter integers separated by spaces or commas: ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Input cannot be empty. Try again.");
                continue;
            }

            string[] values = input.Split(
                new char[] { ' ', ',' },
                StringSplitOptions.RemoveEmptyEntries
            );

            int[] temporaryArray = new int[values.Length];
            bool validInput = true;

            for (int i = 0; i < values.Length; i++)
            {
                if (!int.TryParse(values[i], out temporaryArray[i]))
                {
                    validInput = false;
                    break;
                }
            }

            if (validInput)
            {
                numbers = temporaryArray;
                break;
            }

            Console.WriteLine("Invalid input. Please enter integers only.");
        }

        Console.WriteLine("Input completed. Number of elements: " + numbers.Length);
    }

    // T2: Split Thread
    static void SplitArray()
    {
        Console.WriteLine("\nT2 - SPLIT THREAD");

        int middle = numbers.Length / 2;

        firstPart = new int[middle];
        secondPart = new int[numbers.Length - middle];

        for (int i = 0; i < middle; i++)
        {
            firstPart[i] = numbers[i];
        }

        for (int i = middle; i < numbers.Length; i++)
        {
            secondPart[i - middle] = numbers[i];
        }

        Console.WriteLine("The array was divided into two parts.");
    }

    // T3: Quick Sort Thread
    static void QuickSortTask()
    {
        Console.WriteLine("T3 - QUICK SORT THREAD STARTED");

        quickSortWatch.Start();
        QuickSort(firstPart, 0, firstPart.Length - 1);
        quickSortWatch.Stop();

        Console.WriteLine("T3 - Quick Sort completed.");
    }

    static void QuickSort(int[] array, int low, int high)
    {
        if (low < high)
        {
            int pivotPosition = Partition(array, low, high);

            QuickSort(array, low, pivotPosition - 1);
            QuickSort(array, pivotPosition + 1, high);
        }
    }

    static int Partition(int[] array, int low, int high)
    {
        int pivot = array[high];
        int i = low - 1;

        for (int j = low; j < high; j++)
        {
            if (array[j] <= pivot)
            {
                i++;

                int temporary = array[i];
                array[i] = array[j];
                array[j] = temporary;
            }
        }

        int lastTemporary = array[i + 1];
        array[i + 1] = array[high];
        array[high] = lastTemporary;

        return i + 1;
    }

    // T4: Insertion Sort Thread
    static void InsertionSortTask()
    {
        Console.WriteLine("T4 - INSERTION SORT THREAD STARTED");

        insertionSortWatch.Start();

        for (int i = 1; i < secondPart.Length; i++)
        {
            int key = secondPart[i];
            int j = i - 1;

            while (j >= 0 && secondPart[j] > key)
            {
                secondPart[j + 1] = secondPart[j];
                j--;
            }

            secondPart[j + 1] = key;
        }

        insertionSortWatch.Stop();

        Console.WriteLine("T4 - Insertion Sort completed.");
    }

    // T5: Merge Thread
    static void MergeArrays()
    {
        Console.WriteLine("\nT5 - MERGE THREAD");

        sortedNumbers = new int[numbers.Length];

        int i = 0;
        int j = 0;
        int k = 0;

        while (i < firstPart.Length && j < secondPart.Length)
        {
            if (firstPart[i] <= secondPart[j])
            {
                sortedNumbers[k] = firstPart[i];
                i++;
            }
            else
            {
                sortedNumbers[k] = secondPart[j];
                j++;
            }

            k++;
        }

        while (i < firstPart.Length)
        {
            sortedNumbers[k] = firstPart[i];
            i++;
            k++;
        }

        while (j < secondPart.Length)
        {
            sortedNumbers[k] = secondPart[j];
            j++;
            k++;
        }

        Console.WriteLine("The two sorted parts were merged.");
    }

    // T6: Output Thread
    static void DisplayResults()
    {
        Console.WriteLine("\nT6 - OUTPUT THREAD");
        Console.WriteLine("------------------------------------------");

        Console.WriteLine("Original array:");
        PrintArray(numbers);

        Console.WriteLine("\nFirst part (Quick Sort):");
        PrintArray(firstPart);

        Console.WriteLine("\nSecond part (Insertion Sort):");
        PrintArray(secondPart);

        Console.WriteLine("\nFinal sorted array:");
        PrintArray(sortedNumbers);

        Console.WriteLine("\nPerformance information:");
        Console.WriteLine("Quick Sort time: " +
            quickSortWatch.Elapsed.TotalMilliseconds.ToString("F4") + " ms");

        Console.WriteLine("Insertion Sort time: " +
            insertionSortWatch.Elapsed.TotalMilliseconds.ToString("F4") + " ms");

        if (IsSorted(sortedNumbers))
            Console.WriteLine("Verification: The array is correctly sorted.");
        else
            Console.WriteLine("Verification: The array is not sorted correctly.");
    }

    static void PrintArray(int[] array)
    {
        foreach (int number in array)
            Console.Write(number + " ");

        Console.WriteLine();
    }

    static bool IsSorted(int[] array)
    {
        for (int i = 0; i < array.Length - 1; i++)
        {
            if (array[i] > array[i + 1])
                return false;
        }

        return true;
    }
}
