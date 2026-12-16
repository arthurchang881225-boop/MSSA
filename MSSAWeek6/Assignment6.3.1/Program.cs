/*
1. You are developing a program to manage a call queue of customers using the Queue in C#. The program creates a queue of callers and demonstrates the functionality of enqueueing elements into the queue and iterating over the elements and dequeuing.

Use linked lists.

*/

Queue<string> callQueue = new Queue<string>();
// Enqueue elements into the queue
callQueue.Enqueue("Alice");
callQueue.Enqueue("Bob");
callQueue.Enqueue("Charlie");

// Iterate over the elements in the queue
Console.WriteLine("Elements in the queue:");
foreach (string caller in callQueue)
{
    Console.WriteLine(caller);
}

// Dequeue elements from the queue
Console.WriteLine("\nDequeuing elements from the queue:");
while (callQueue.Count > 0)
{
    string dequeuedCaller = callQueue.Dequeue();
    Console.WriteLine($"Dequeued caller: {dequeuedCaller}");
}

/*
// ===== Option B: custom queue built on a singly linked list =====

Console.WriteLine("\n--- Linked-list call queue ---");
LinkedListQueue<string> calls = new LinkedListQueue<string>();

calls.Enqueue("Alice");
calls.Enqueue("Bob");
calls.Enqueue("Carol");

Console.WriteLine($"Callers waiting ({calls.Count}):");
calls.Print();

Console.WriteLine($"\nNext caller: {calls.Peek()}");

while (!calls.IsEmpty)
{
    Console.WriteLine($"Now serving: {calls.Dequeue()}");
}

Console.WriteLine("No more callers in queue.");

// One node in the chain: holds a value and a reference to the node behind it.
class Node<T>
{
    public T Value;
    public Node<T>? Next;

    public Node(T value)
    {
        Value = value;
    }
}

// FIFO queue: enqueue at the tail, dequeue from the head. Both are O(1)
// because we keep a reference to each end.
class LinkedListQueue<T>
{
    private Node<T>? head; // front: next to be served
    private Node<T>? tail; // back: most recent arrival

    public int Count { get; private set; }
    public bool IsEmpty => head == null;

    public void Enqueue(T value)
    {
        Node<T> node = new Node<T>(value);

        if (tail == null)
        {
            // Empty queue: the new node is both front and back.
            head = node;
            tail = node;
        }
        else
        {
            tail.Next = node;
            tail = node;
        }

        Count++;
    }

    public T Dequeue()
    {
        if (head == null)
            throw new InvalidOperationException("Queue is empty.");

        T value = head.Value;
        head = head.Next;

        // Removed the last node: clear tail so it doesn't point at a detached node.
        if (head == null)
            tail = null;

        Count--;
        return value;
    }

    public T Peek()
    {
        if (head == null)
            throw new InvalidOperationException("Queue is empty.");

        return head.Value;
    }

    public void Print()
    {
        Node<T>? current = head;
        while (current != null)
        {
            Console.WriteLine(current.Value);
            current = current.Next;
        }
    }
}
*/