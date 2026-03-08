namespace Main;

class ShuntingYard()
{
    

    static public MyList<string> RPNSort(string expression)
    {
        MyList<string> _Stack = new ();
        MyList<string> _Output = new ();
        Dictionary<string, (int Priority, bool IsLeft)> operators = new()
        {
            ["-"] = (2, true),
            ["+"] = (2, true),
            ["/"] = (3, true),
            ["*"] = (3, true),
            ["^"] = (4, false)
        };        

        MyList<string> Expression = Tokenizer.StringToTokens(expression);
        for (int i = 0; i <= Expression.Size - 1; i++) {
            string token = Expression.Get(i);
            if (token.All(char.IsNumber))
            {
                _Output.Add(token);
            }
            else if (token.All(char.IsLetter))
            {
                _Stack.Add(token);
            }
            else if (operators.ContainsKey(token))
            {
                while (_Stack.Size != 0 
                    && operators.ContainsKey(_Stack.Top()!)
                    && (operators[token].Priority < operators[_Stack.Top()!].Priority 
                        || (operators[token].Priority == operators[_Stack.Top()!].Priority 
                            && operators[token].IsLeft)))
                {
                    _Output.Add(_Stack.Pop());
                }
                _Stack.Add(token);
            }
            else if (token == "(")
            {
                _Stack.Add(token);
            }
            else if (token == ")")
            {
                while (_Stack.Size > 0 && _Stack.Top() != "(")
                {
                    _Output.Add(_Stack.Pop());
                }
                _Stack.Pop();
                if (_Stack.Size > 0 && _Stack.Top()!.All(char.IsLetter)) _Output.Add(_Stack.Pop());
            }
        }
        while (_Stack.Size > 0)
        {
            _Output.Add(_Stack.Pop());
        }
        return _Output;
    }
}