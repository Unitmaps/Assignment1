namespace Main;

class MyList<T>
{
    private T[] _array = new T[4];
    public int Size {get; private set;} = 0;
    public void Add(T value)
    {
        if (Size == _array.Length)
        {
            Array.Resize(ref _array, _array.Length*2);
        }
        _array[Size] = value;
        Size++;
    }
    public void Del(int index)
    {
        if (index > Size - 1 || index < 0) throw new Exception("Index is out of range");
        for (int i = index; i < Size - 1; i++)
        {
            _array[i] = _array[i+1];
        }
        _array[Size-1] = default!;
        Size--;
        return;
    }
    public T Pop()
    {
        if (Size == 0) throw new Exception("List is empty");
        T returnValue = _array[Size-1];
        _array[Size - 1] = default!;
        Size--;
        return returnValue;
    }
    public T Top()
    {
        if (Size == 0) throw new Exception("List is empty");
        return _array[Size-1]; 
    }
    public T Get(int index)
    {
        if (index > Size - 1 || index < 0) throw new Exception("Index is out of range");
        return _array[index];
    }
    public void PrintList()
    {
        for (int i = 0; i <= Size - 1; i++)
        {
            Console.WriteLine(_array[i]);
        }
    }
}