public static class ComplexStack {
    public static bool DoSomethingComplicated(string line) {    /* Hace algo, recibe un parametro string llamado line */
        var stack = new Stack<char>();  /* Crea un stack y le asigna un lugar en la memoria */
        foreach (var item in line) {
            if (item is '(' or '[' or '{') {    /* si encuentra esos caracteres, entra en el stack */
                stack.Push(item);
            }
            else if (item is ')') {
                if (stack.Count == 0 || stack.Pop() != '(')
                    return false;
            }
            else if (item is ']') {
                if (stack.Count == 0 || stack.Pop() != '[')
                    return false;
            }
            else if (item is '}') {
                if (stack.Count == 0 || stack.Pop() != '{')
                    return false;
            }
        }

        return stack.Count == 0;
    }
}