/*
1. Implement a single linked list with each node having a data property representing a house.

Implement a list with 3 houses. You may add data in it like house number, brief address, type of house (like Ranch, Colonial).

Each house (node) will be linked to next.

Give facility to the user to search a house by its number and then display the details.
(Windows / Console)

*/

// Create the list with 3 houses
LinkedList<House> houses = new LinkedList<House>();
houses.Add(new House(101, "Ranch"));
houses.Add(new House(102, "Colonial"));
houses.Add(new House(103, "Victorian"));

// Ask the user for a house number
Console.Write("Enter a house number to search: ");
if (!int.TryParse(Console.ReadLine(), out int number))
{
    Console.WriteLine("Please enter a valid house number.");
    return;
}

// Search the list and display the details
House? found = houses.Find(house => house.HouseNumber == number);
if (found != null)
{
    Console.WriteLine($"House Number: {found.HouseNumber}");
    Console.WriteLine($"House Type: {found.HouseType}");
}
else
{
    Console.WriteLine($"House {number} not found.");
}


// Generic Linked List Node
public class LinkedListNode<T>
{
    public T Value { get; set; }                  // Data stored in the node
    public LinkedListNode<T>? Next { get; set; }  // Reference to the next node

    public LinkedListNode(T value)
    {
        Value = value;
    }
}

// Simple singly linked list
public class LinkedList<T>
{
    private LinkedListNode<T>? head;

    // Add a new node to the end of the list
    public void Add(T value)
    {
        LinkedListNode<T> newNode = new LinkedListNode<T>(value);

        // Empty list: the new node becomes the head
        if (head == null)
        {
            head = newNode;
            return;
        }

        // Otherwise walk to the last node and link the new node after it
        LinkedListNode<T> current = head;
        while (current.Next != null)
        {
            current = current.Next;
        }
        current.Next = newNode;
    }

    // Walk the list from the head and return the first value that matches
    public T? Find(Func<T, bool> match)
    {
        LinkedListNode<T>? current = head;
        while (current != null)
        {
            if (match(current.Value))
            {
                return current.Value;
            }
            current = current.Next;
        }
        return default; // Not found
    }
}

// The data stored in each node
public class House
{
    public int HouseNumber { get; set; }
    public string HouseType { get; set; }

    public House(int houseNumber, string houseType)
    {
        HouseNumber = houseNumber;
        HouseType = houseType;
    }
}
