# Smart Student Data Processing System

## Overview

The Smart Student Data Processing System is a C# console-based application developed to efficiently manage student records. It demonstrates core concepts of Data Structures (searching and sorting), File Handling, and Object-Oriented Programming (OOP) including properties, indexers, and custom attributes.

---

## Key Features

### Searching

* Linear Search to find a student by ID
* Binary Search on sorted data
* Returns index or "Not Found"

### Sorting

* Bubble Sort (O(n²)) for simple datasets
* Merge Sort (O(n log n)) for efficient processing
* Sorting based on student marks

### Algorithm Comparison

* Time Complexity and Space Complexity analysis
* Identifies best algorithms:

  * Small datasets → Bubble Sort
  * Large datasets → Merge Sort

### File Handling

* Create and write student records to a file
* Append new student data
* Read and display stored data
* Copy file for backup
* Delete file for cleanup

### OOP Concepts Implemented

* Properties for encapsulation
* Indexer for array-like access to student list
* Custom Attribute `[StudentInfo]` for metadata

---

## Technologies Used

* C#
* .NET Console Application
* System.IO for file operations

---

## Project Structure

```
SmartStudentSystem/
│── Program.cs
│── Student.cs
│── StudentManager.cs
│── FileHandler.cs
│── README.md
```

---

## How to Run

### Prerequisites

* .NET SDK installed

### Steps

```
dotnet build
dotnet run
```

---

## Sample Functionalities

* Add and display student records
* Sort students by marks
* Search students by ID
* Perform file operations (write, append, read, copy, delete)
* Compare algorithm efficiencies

---

## Algorithm Complexity

| Algorithm     | Time Complexity | Space Complexity |
| ------------- | --------------- | ---------------- |
| Linear Search | O(n)            | O(1)             |
| Binary Search | O(log n)        | O(1)             |
| Bubble Sort   | O(n²)           | O(1)             |
| Merge Sort    | O(n log n)      | O(n)             |

---

## Best Use Cases

* Small Dataset → Bubble Sort
* Large Dataset → Merge Sort

---

## Example Output

```
Original Data
ID: 3, Name: Ali, Marks: 70
ID: 1, Name: Sara, Marks: 90
ID: 2, Name: John, Marks: 80

Bubble Sort by Marks
...

File copied
File deleted
```

---

## GitHub Repository Info

**Repository Name:** smart-student-data-processing-system
**Description:** C# console application demonstrating searching, sorting, file handling, and OOP concepts using a student management system
**Suggested Tags:**
`csharp` `dotnet` `data-structures` `file-handling` `oop` `algorithms` `student-management`


## Notes

* Designed for academic assignments and interview preparation
* Covers fundamental programming concepts in a structured way
* Can be extended into GUI or web-based applications

---

## Future Improvements

* Add database integration (SQL Server)
* Build a web interface using ASP.NET
* Add user authentication
* Implement advanced data structures

---
