namespace Main;

class MyStack
{
    class Metadata
    {
        public StackNode? Head {get; set;} = null;
        public int Size {get; set;} = 0;

    }
    class StackNode(string data, MyStack.StackNode? next)
    {
        public string Data { get; private set; } = data;
        public StackNode? Next { get; private set; } = next;
    }

    Metadata metadata = new ();

    public void Push(string value)
    {
        StackNode newNode = new (value, metadata.Head);
        metadata.Head = newNode;
        metadata.Size++;
    }

    public string Pop()
    {
        if (metadata.Size == 0) throw new Exception("List is empty");
        string returnValue = metadata.Head!.Data;
        metadata.Head = metadata.Head.Next;
        metadata.Size--;
        return returnValue;
    }

    public void PrintStack()
    {
        if (metadata.Size == 0) throw new Exception("List is empty");
        int currentSize;
        StackNode? currentNode = metadata.Head!; 
        for (currentSize = metadata.Size; currentSize > 0; currentSize--)
        {
            Console.WriteLine($"{currentNode!.Data}");
            currentNode = currentNode.Next;
        }
    }
}