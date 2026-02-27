namespace Main;

class MyLinkedList
{
    class Metadata
    {
        public MyLinkedListNode? Head {get; internal set;} = null;
        public MyLinkedListNode? Tail {get; internal set;} = null;
        public int Size {get; internal set;} = 0;

    }
    class MyLinkedListNode(string data, MyLinkedList.MyLinkedListNode? next, MyLinkedList.MyLinkedListNode? previous)
    {
        public string Data { get; private set; } = data;
        public MyLinkedListNode? Next { get; internal set; } = next;
        public MyLinkedListNode? Previous { get; internal set; } = previous;

    }

    readonly Metadata metadata = new ();

    public void AddFirst(string value)
    {
        MyLinkedListNode newNode = new (value, metadata.Head, null);
        if (metadata.Size == 0)
        {
            metadata.Tail = newNode;
        }
        else metadata.Head!.Previous = newNode;

        metadata.Head = newNode;

        metadata.Size++;
    }

        public void AddLast(string value)
    {
        MyLinkedListNode newNode = new (value, null, metadata.Tail);
        if (metadata.Size == 0) 
        {
            metadata.Head = newNode;
        }
        else metadata.Tail!.Next = newNode;

        metadata.Tail = newNode;

        metadata.Size++;
    }

    public string PopFirst()
    {
        if (metadata.Size == 0) throw new Exception("List is empty");
        string returnValue = metadata.Head!.Data;
        metadata.Head = metadata.Head.Next;
        if (metadata.Size == 1) 
        {
            metadata.Tail = null;
        }
        else metadata.Head!.Previous = null;

        metadata.Size--;
        return returnValue;
    }

        public string PopLast()
    {
        if (metadata.Size == 0) throw new Exception("List is empty");
        string returnValue = metadata.Tail!.Data;
        metadata.Tail = metadata.Tail.Previous;
        if (metadata.Size == 1) 
        {
            metadata.Head = null;
        }
        else metadata.Tail!.Next = null;
        metadata.Size--;
        return returnValue;
    }

    public void PrintList()
    {
        if (metadata.Size == 0) throw new Exception("List is empty");
        int currentSize;
        MyLinkedListNode? currentNode = metadata.Head!; 
        for (currentSize = metadata.Size; currentSize > 0; currentSize--)
        {
            Console.WriteLine($"{currentNode!.Data}");
            currentNode = currentNode.Next;
        }
    }
}