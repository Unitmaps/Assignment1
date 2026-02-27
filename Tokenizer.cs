using System.ComponentModel;
using System.Diagnostics;
using System.Text;

namespace Main;
class Tokenizer()
{
    
    static public MyLinkedList StringToTokens(string expression)
    {
        expression = expression.Replace(" ", "");
        MyLinkedList tokens = new ();
        StringBuilder tempString = new ();
        Dictionary<char, bool> numbers = [];

        for (int i = 0; i < 10; i++)
        {
            numbers.Add((char)(i + '0'), false);
        }
        
        char[] arrayOperands = ['+', '-', '*', '/'];
        Dictionary<char, bool> operands = [];
        foreach (char i in arrayOperands)
        {
            operands.Add(i, false);
        }
        foreach (char i in expression)
        {
            
            if (numbers.ContainsKey(i))
            {
                tempString.Append(i);
                continue;
            }
            if (operands.ContainsKey(i))
            {
                tokens.AddLast(tempString.ToString());
                tokens.AddLast(i.ToString());
                tempString.Clear();
            }
        }
        if (tempString.Length != 0)
        {
            tokens.AddLast(tempString.ToString());
            tempString.Clear();
        }

        return tokens;
    }
}
