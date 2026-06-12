using System;

public class Student
{
    public string[] names;
@

public Student(int size)
    {
        names = new string[size];
        for (int i = 0; i < size; i++)
        {
            names[i] = "AAA";
        }
    }

public string this[int pos]
    {
        get
        {
            return names[pos];
        }
        set
        {
            names[pos] = value;
        }
    }
}