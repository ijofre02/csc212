# Practicar un simple Loop 
---
## Este loop busca un denominador
1. Bucle |for|
-|int i = 1|: el contador empieza en 1.
-i < number: el bucle se repite mientras i sea menor que number.
-++i: en cada iteración, i aumenta en 1.
👉 Básicamente, el bucle recorre todos los números desde 1 hasta number - 1.

2. Condición |if (number % i == 0)|

-El operador % es el módulo: devuelve el resto de la división.
-Si number % i == 0, significa que i divide a number de manera exacta (sin resto).
-En otras palabras: está chequeando si i es un divisor de number.

3. Acción | results.Add(i) |

-Si la condición se cumple, agrega ese divisor a la lista results.

## Practicar varias veces:

```C#  <!-- Si escribo  tres comillas y el lenguaje, se da cuenta y me pone color al codigo -->
private static List<int> FindDivisors(int number) {
        List<int> results = new();
        for (int i = 1; i < number; ++i) {
            if (number % i == 0) {
                results.Add(i);
            }
        }
        return results;
    }
```
```C#
private static List<int> FindDivisors(int number) {
  Listt<int> results = new();
}
