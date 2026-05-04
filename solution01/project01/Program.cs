using System;
using System.Collections.Generic;

class Program
{
    static Dictionary<int, string> students = new Dictionary<int, string>();
    static Queue<int> serviceQueue = new Queue<int>();
    static Stack<int> servedStack = new Stack<int>();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n--- Student Service Center ---");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Update Student");
            Console.WriteLine("3. Remove Student");
            Console.WriteLine("4. Show All Students");
            Console.WriteLine("5. Join Service Queue");
            Console.WriteLine("6. Serve Next Student");
            Console.WriteLine("7. Undo Last Service");
            Console.WriteLine("8. Show Queue");
            Console.WriteLine("9. Exit");

            Console.Write("Choose: ");

            try
            {
                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1: AddStudent(); break;
                    case 2: UpdateStudent(); break;
                    case 3: RemoveStudent(); break;
                    case 4: ShowAllStudents(); break;
                    case 5: JoinQueue(); break;
                    case 6: ServeNext(); break;
                    case 7: UndoService(); break;
                    case 8: ShowQueue(); break;
                    case 9: return;
                    default: Console.WriteLine("Invalid choice"); break;
                }
            }
            catch
            {
                Console.WriteLine("Invalid input!");
            }
        }
    }

    // ================= DICTIONARY =================
    static void AddStudent()
    {
        try
        {
            Console.Write("Enter ID: ");
            int id = int.Parse(Console.ReadLine());

            if (students.ContainsKey(id))
            {
                Console.WriteLine("Student ID already exists!");
                return;
            }

            Console.Write("Enter Name: ");
            string name = Console.ReadLine();

            students.Add(id, name);

            Console.WriteLine($"Student {name} added!");
        }
        catch
        {
            Console.WriteLine("Invalid input!");
        }
    }

    static void UpdateStudent()
    {
        Console.Write("Enter ID: ");
        int id = int.Parse(Console.ReadLine());

        if (students.ContainsKey(id))
        {
            Console.Write("Enter new name: ");
            string name = Console.ReadLine();

            students[id] = name;

            Console.WriteLine("Student updated!");
        }
        else
        {
            Console.WriteLine("Student not found!");
        }
    }

    static void RemoveStudent()
    {
        Console.Write("Enter ID: ");
        int id = int.Parse(Console.ReadLine());

        if (students.ContainsKey(id))
        {
            students.Remove(id);
            Console.WriteLine("Student removed!");
        }
        else
        {
            Console.WriteLine("Student not found!");
        }
    }

    static void ShowAllStudents()
    {
        if (students.Count == 0)
        {
            Console.WriteLine("No students available.");
            return;
        }

        foreach (var s in students)
        {
            Console.WriteLine($"ID: {s.Key}, Name: {s.Value}");
        }
    }

    // ================= QUEUE =================
    static void JoinQueue()
    {
        Console.Write("Enter Student ID: ");
        int id = int.Parse(Console.ReadLine());

        if (!students.ContainsKey(id))
        {
            Console.WriteLine("Student not registered!");
            return;
        }

        serviceQueue.Enqueue(id);

        Console.WriteLine($"{students[id]} joined the queue.");
    }

    static void ServeNext()
    {
        if (serviceQueue.Count == 0)
        {
            Console.WriteLine("Queue is empty.");
            return;
        }

        int id = serviceQueue.Dequeue();
        servedStack.Push(id);

        Console.WriteLine($"Serving: {students[id]}");
    }

    // ================= STACK =================
    static void UndoService()
    {
        if (servedStack.Count == 0)
        {
            Console.WriteLine("No service to undo.");
            return;
        }

        int id = servedStack.Pop();
        serviceQueue.Enqueue(id);

        Console.WriteLine($"{students[id]} returned to queue.");
    }

    // ================= SHOW QUEUE =================
    static void ShowQueue()
    {
        if (serviceQueue.Count == 0)
        {
            Console.WriteLine("Queue is empty.");
            return;
        }

        Console.WriteLine($"Students in queue ({serviceQueue.Count}):");

        foreach (var id in serviceQueue)
        {
            Console.WriteLine($"{students[id]}");
        }

        // Bonus: next student
        Console.WriteLine($"Next: {students[serviceQueue.Peek()]}");
    }
}