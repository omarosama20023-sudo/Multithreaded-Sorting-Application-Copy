# Multithreaded Sorting Application
## Operating Systems – Project Report

**Student Name:** __________________________  
**Student ID:** ____________________________  
**Instructor:** _____________________________  
**University:** _____________________________  
**Date:** __________________________________

---

## 1. Introduction

The purpose of this project is to demonstrate the use of multithreading in an operating system environment. The application receives a group of integer values, divides the values into two parts, sorts each part using a different sorting algorithm, and then merges the two sorted parts into one final sorted array.

The project uses C# and the `System.Threading` library to create and manage threads.

## 2. Project Objectives

- Understand the basic concept of threads.
- Create and start multiple threads in a C# application.
- Use `Join()` to coordinate tasks and control their execution order.
- Apply Quick Sort and Insertion Sort to separate parts of an array.
- Run the two sorting operations concurrently.
- Merge the sorted parts and verify the final result.

## 3. Tools and Technologies

- Programming language: C#
- Application type: Console Application
- Platform: .NET 8
- Development environment: Visual Studio or Visual Studio Code
- Thread library: `System.Threading`
- Timing: `System.Diagnostics.Stopwatch`

## 4. Thread Design

The application is organized into six threads:

### T1 – Input Thread
This thread asks the user to enter integer values. It checks the input and makes sure that all values can be converted to integers.

### T2 – Split Thread
This thread divides the original array into two parts. If the number of elements is odd, the second part contains one extra element.

### T3 – Quick Sort Thread
This thread sorts the first part of the array using the Quick Sort algorithm. Quick Sort selects a pivot and divides the array into smaller sections.

### T4 – Insertion Sort Thread
This thread sorts the second part using Insertion Sort. The algorithm takes each element and places it in its correct position among the previously processed elements.

### T5 – Merge Thread
After both sorting threads finish, this thread combines the two sorted arrays into one sorted array.

### T6 – Output Thread
This thread displays the original array, both sorted parts, the final result, and the measured execution times.

## 5. Thread Synchronization and Execution

The program uses `Thread.Start()` to start each thread and `Thread.Join()` to wait for a thread to finish.

The input thread must finish before the array can be divided. The split thread must finish before sorting begins. T3 and T4 are started before the program waits for either one, so both sorting tasks can run concurrently. The merge thread starts only after both sorting threads finish. Finally, the output thread displays the result after merging is complete.

This order prevents a thread from using data before the previous task has prepared it.

## 6. Algorithms

### Quick Sort
Quick Sort uses a pivot to partition an array. Values smaller than or equal to the pivot are placed on one side, and larger values are placed on the other side. The same process is then applied recursively to each side.

Average time complexity: O(n log n)  
Worst-case time complexity: O(n²)

### Insertion Sort
Insertion Sort builds a sorted section one element at a time. Each new element is moved left until it reaches its correct position.

Best-case time complexity: O(n)  
Average and worst-case time complexity: O(n²)

### Merge
The merge operation compares the first available element from each sorted part. It copies the smaller value into the final array and continues until all values have been copied.

Time complexity: O(n)

## 7. Example

Input:

`45 12 89 3 21 67 5 34 10 1`

The first part is sorted using Quick Sort, and the second part is sorted using Insertion Sort. The two sorted parts are then merged.

Final sorted result:

`1 3 5 10 12 21 34 45 67 89`

## 8. Performance Measurement

The program uses the `Stopwatch` class to measure the time spent by each sorting method. The measurements are displayed in milliseconds.

These values are useful for observing the execution time during a run. However, they should not be treated as a fair performance comparison between Quick Sort and Insertion Sort because each algorithm sorts a different part of the input.

## 9. Conclusion

This project demonstrates how threads can divide a program into separate tasks. The two sorting threads run concurrently, while the remaining threads handle input, splitting, merging, and output in the required order.

The project also demonstrates thread coordination using `Start()` and `Join()`, and shows how different sorting algorithms can be used as part of one multithreaded application.

## 10. Possible Improvements

- Test the application with larger input sizes.
- Repeat timing tests and calculate average execution times.
- Compare the multithreaded approach with a single-threaded sorting approach.
- Try different ways of dividing the input array.
