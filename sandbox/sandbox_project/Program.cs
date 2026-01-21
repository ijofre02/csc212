using System;
using System.Collections.Generic;

public class Program
{
    static void Main(string[] args)
    {
        // This project is here for you to use as a "Sandbox" to play around
        // with any code or ideas you have that do not directly apply to
        // one of your projects.

        public static class MysteryStack2
    {
        private static bool IsFloat(string text)  //Create a function, IsFloat? It need a string text
        {
            return float.TryParse(text, out _);   // Te text is a valid number? bool answer
        }  // Esto no se ejecuta primero, aca decimos, che compilador, si algun dia alguien llama a IsFloat, esto tiene que hacer...

        public static float Run(string text)  //Create a function that calls Run and need a string text to work
        {
            var stack = new Stack();        // Create a new Stack
            foreach (var item in text.Split(' '))  // Lets take the spaces from the  text
            {
                if (item == "+" || item == "-" || item == "*" || item == "/")   // There is some + or - or * or / ??
                {
                    if (stack.Count < 2)   // If tha stack is 1 or 0, it will int into error secuences (It will be allwais 0 because never push)
                        throw new ApplicationException("Invalid Case 1!");  //e.j 3 +

                    var op2 = stack.Pop();
                    var op1 = stack.Pop();
                    float res;
                    if (item == "+")
                    {
                        res = op1 + op2;
                    }
                    else if (item == "-")
                    {
                        res = op1 - op2;
                    }
                    else if (item == "*")
                    {
                        res = op1 * op2;
                    }
                    else
                    {
                        if (op2 == 0)
                            throw new ApplicationException("Invalid Case 2!"); //6 2 + 5 5 - /

                        res = op1 / op2;
                    }

                    stack.Push(res);
                }
                else if (IsFloat(item))  
                {
                    stack.Push(float.Parse(item));  // I will turn it to a float number, not a string
                }
                else if (item == "")  // If there is nothing, dont do anything...
                {
                }
                else
                {
                    throw new ApplicationException("Invalid Case 3!"); // And said that is an error e.g "A", "$"
                }
            }

            if (stack.Count != 1)
                throw new ApplicationException("Invalid Case 4!"); //5 6 

            return stack.Pop();
        }
    }

}
}