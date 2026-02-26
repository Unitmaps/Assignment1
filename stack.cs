namespace Main;

class MyStack
{
    class Metadata
    {
        public StackNode Head {get; private set;}
        public int Size {get; private set;}
    }
    class StackNode
    {
        public string Data {get; private set;}
        public StackNode Next {get; private set;}
    }
    
    Metadata metadata = new {null, 0};

    public void Push(string value)
    {
        StackNode newNode = new {value, metadata.Head};
        metadata.Head = newNode;
        metadata.Size++;
    }
}