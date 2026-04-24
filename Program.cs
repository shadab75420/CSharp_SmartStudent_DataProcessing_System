using System;

class Program
{
    static void Main()
    {
        StudentManager manager = new StudentManager();
        FileHandler fileHandler = new FileHandler();

        manager.AddStudent(new Student(3, "Ali", 70));
        manager.AddStudent(new Student(1, "Sara", 90));
        manager.AddStudent(new Student(2, "John", 80));

        Console.WriteLine("Original Data");
        manager.Display();

        Console.WriteLine("\nBubble Sort");
        manager.BubbleSort();
        manager.Display();

        Console.WriteLine("\nMerge Sort");
        manager.MergeSort(0, manager.GetStudents().Count - 1);
        manager.Display();

        manager.SortById();

        int index = manager.LinearSearch(2);
        Console.WriteLine(index != -1 ? $"Found at {index}" : "Not Found");

        index = manager.BinarySearch(3);
        Console.WriteLine(index != -1 ? $"Found at {index}" : "Not Found");

        fileHandler.WriteFile(manager.GetStudents());
        fileHandler.AppendFile(new Student(4, "Zara", 95));

        fileHandler.ReadFile();
        fileHandler.CopyFile("backup.txt");
        fileHandler.DeleteFile();

        Console.WriteLine(manager[0].Name);

        var attr = (StudentInfoAttribute)Attribute.GetCustomAttribute(
            typeof(Student),
            typeof(StudentInfoAttribute)
        );

        Console.WriteLine(attr.Description);
    }
}