using System.Text;

namespace Main;
class Tokenizer()
{
    
    static public MyList<string> StringToTokens(string expression)
    {
        expression = expression.Replace(" ", "");
        MyList<string> tokens = new ();
        StringBuilder tempString = new ();
        Dictionary<char, bool> numbers = [];

        for (int i = 0; i < 10; i++)
        {
            numbers.Add((char)(i + '0'), false);
        }
        
        char[] arrayOperands = ['+', '-', '*', '/', '^', '(', ')'];
        Dictionary<char, bool> operands = [];
        foreach (char i in arrayOperands)
        {
            operands.Add(i, false);
        }
        foreach (char i in expression)
        {
            
            if (char.IsLetterOrDigit(i))
            {
                tempString.Append(i);
                continue;
            }
            else if (operands.ContainsKey(i))
            {   
                if (tempString.Length > 0)
                {
                    tokens.Add(tempString.ToString());
                }
                tokens.Add(i.ToString());
                tempString.Clear();
                continue;
            }
            else if (i == ',')
            {
                tokens.Add(tempString.ToString());
                tempString.Clear();
            }

        }
        if (tempString.Length != 0)
        {
            tokens.Add(tempString.ToString());
            tempString.Clear();
        }

        return tokens;
    }
}
