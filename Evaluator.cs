namespace Main;

class Evaluator
{
    private static readonly Dictionary<string, Func<float, float, float>> operators = new()
    {
        { "-", (a, b) => a - b },
        { "+", (a, b) => a + b },
        { "*", (a, b) => a * b },
        { "/", (a, b) => a / b },
        { "^", (a, b) => MathF.Pow(a, b) },
        { "min", (a, b) => MathF.Min(a, b) },
        { "max", (a, b) => MathF.Max(a, b) },
    };
    private static readonly Dictionary<string, Func<float, float>> sincos = new()
    {
        { "cos", a => MathF.Cos(a) },
        { "sin", a => MathF.Sin(a) }
    };
    static public float Calculate(MyList<string> tokens)
    {

        MyList<float> stack = new ();
        for (int i = 0; i < tokens.Size; i++)
        {
            string token = tokens.Get(i);
            if (float.TryParse(token, out float num))
            {
                stack.Add(num);
            }
            else if (operators.TryGetValue(token, out var operation))
            {
                float operand2 = stack.Pop();
                float operand1 = stack.Pop();
                float result = operation(operand1, operand2);
                stack.Add(result);
            }
            else if (sincos.TryGetValue(token, out var sincosop))
            {
                float operand1 = stack.Pop();
                float result = sincosop(operand1);
                stack.Add(result);
            }
        }
        return stack.Pop();
    }
}