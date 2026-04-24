using SmartStudent_Data_Processing_System;
using System;
using System.Collections.Generic;

class StudentManager
{
    private List<Student> students = new List<Student>();

    public Student this[int index]
    {
        get { return students[index]; }
        set { students[index] = value; }
    }

    public void AddStudent(Student s)
    {
        students.Add(s);
    }

    public List<Student> GetStudents()
    {
        return students;
    }

    public int LinearSearch(int id)
    {
        for (int i = 0; i < students.Count; i++)
        {
            if (students[i].Id == id)
                return i;
        }
        return -1;
    }

    public int BinarySearch(int id)
    {
        int left = 0, right = students.Count - 1;

        while (left <= right)
        {
            int mid = (left + right) / 2;

            if (students[mid].Id == id)
                return mid;
            else if (students[mid].Id < id)
                left = mid + 1;
            else
                right = mid - 1;
        }

        return -1;
    }

    public void BubbleSort()
    {
        for (int i = 0; i < students.Count - 1; i++)
        {
            for (int j = 0; j < students.Count - i - 1; j++)
            {
                if (students[j].Marks > students[j + 1].Marks)
                {
                    var temp = students[j];
                    students[j] = students[j + 1];
                    students[j + 1] = temp;
                }
            }
        }
    }

    public void MergeSort(int left, int right)
    {
        if (left >= right) return;

        int mid = (left + right) / 2;

        MergeSort(left, mid);
        MergeSort(mid + 1, right);

        Merge(left, mid, right);
    }

    private void Merge(int left, int mid, int right)
    {
        List<Student> temp = new List<Student>();

        int i = left, j = mid + 1;

        while (i <= mid && j <= right)
        {
            if (students[i].Marks <= students[j].Marks)
                temp.Add(students[i++]);
            else
                temp.Add(students[j++]);
        }

        while (i <= mid) temp.Add(students[i++]);
        while (j <= right) temp.Add(students[j++]);

        for (int k = 0; k < temp.Count; k++)
        {
            students[left + k] = temp[k];
        }
    }

    public void SortById()
    {
        students.Sort((a, b) => a.Id.CompareTo(b.Id));
    }

    public void Display()
    {
        foreach (var s in students)
        {
            Console.WriteLine($"ID: {s.Id}, Name: {s.Name}, Marks: {s.Marks}");
        }
    }
}