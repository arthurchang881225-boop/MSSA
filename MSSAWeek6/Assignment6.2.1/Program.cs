/*
1. Write a C# program to implement a stack by using array with push and pop operations.

*/



MyStack stack = new(5);
stack.Push(10);
stack.Push(20);
stack.Push(30);
stack.Push(40);
stack.Pop(); // Output: 40
stack.Pop(); // Output: 30
stack.Pop(); // Output: 20

class MyStack
{
  private int [] items;
  private int top;
  
  public MyStack (int capacity)
  {
    items = new int[capacity];
    top = -1;
  }

  public void Push(int value)
  {
    if (top == items.Length - 1)
    {
      Console.WriteLine("Stack is full. Cannot push item.");
      return;
    }
    items[++top] = value;
    Console.WriteLine($"Pushed {value} onto the stack.");
  }
  
  public int Pop()
  {
    if (top == -1)
    {
      Console.WriteLine("Stack is empty. Cannot pop item.");
      return -1; // Return a sentinel value to indicate stack is empty
    }
    int poppedValue = items[top--];
    Console.WriteLine($"Popped {poppedValue} from the stack.");
    return poppedValue;
  }
}


