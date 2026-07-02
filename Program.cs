using System;
using System.Collections.Generic;

OurLinkedList list = new OurLinkedList();
Random random = new Random();
for (int i = 0; i < random.Next(10, 20); i++)
{
    list.Add(random.Next(100));
}
list.Print();
list.AverageMultiples4();

public class Node
{
    public Node(double data)
    {
        Data = data;
    }
    public double Data { get; set; }
    public Node Next { get; set; }
}

public class OurLinkedList
{
    Node head;
    Node tail;
    int count;

    public void Add(double data)
    {
        Node node = new Node(data);

        if (head == null)
            head = node;
        else
            tail.Next = node;
        tail = node;

        count++;
    }

    public void AverageMultiples4()
    {
        if (head == null)
        {
            Console.WriteLine("Список пуст");
            return;
        }

        Node current = head;
        double sum = 0;
        int cnt = 0;

        while (current != null)
        {
            if ((int)current.Data % 4 == 0)
            {
                sum += current.Data;
                cnt++;
            }
            current = current.Next;
        }

        if (cnt == 0)
        {
            Console.WriteLine("Нет элементов кратных 4");
            return;
        }

        double avg = sum / cnt;
        Console.WriteLine("Среднее арифметическое: " + avg);
    }

    public void Print()
    {
        if (head == null)
        {
            Console.WriteLine("Список пуст");
            return;
        }

        Node current = head;
        while (current != null)
        {
            Console.Write(current.Data + " ");
            current = current.Next;
        }
        Console.WriteLine();
    }
}
