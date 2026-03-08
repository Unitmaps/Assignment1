namespace Main;

class Program
{
    static void Main()
    {
        MyList<string> tokens = new ();
        
        tokens = ShuntingYard.RPNSort("10*3+(min(9,2)^0-15)+sin(3)^2+cos(3)^2");
        float result = Evaluator.Calculate(tokens);
        Console.WriteLine(result);
    }
}