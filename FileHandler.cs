using SmartStudent_Data_Processing_System;
using System;
using System.Collections.Generic;
using System.IO;

class FileHandler
{
    private string path = "students.txt";

    public void WriteFile(List<Student> students)
    {
        using (StreamWriter sw = new StreamWriter(path))
        {
            foreach (var s in students)
            {
                sw.WriteLine(s.ToString());
            }
        }
    }

    public void AppendFile(Student s)
    {
        using (StreamWriter sw = new StreamWriter(path, true))
        {
            sw.WriteLine(s.ToString());
        }
    }

    public void ReadFile()
    {
        if (File.Exists(path))
        {
            string[] lines = File.ReadAllLines(path);
            foreach (var line in lines)
            {
                Console.WriteLine(line);
            }
        }
    }

    public void CopyFile(string newPath)
    {
        if (File.Exists(path))
        {
            File.Copy(path, newPath, true);
            Console.WriteLine("File copied");
        }
    }

    public void DeleteFile()
    {
        if (File.Exists(path))
        {
            File.Delete(path);
            Console.WriteLine("File deleted");
        }
    }
}