# W02 – Learning Activity: Stacks

## ¿Qué es una Stack?
Una **stack (pila)** es una estructura de datos que sigue el principio:

**LIFO — Last In, First Out**  
> El último elemento que entra es el primero que sale.

Las operaciones principales se realizan **solo desde un extremo** (el “tope” o *back*).

---

## Operaciones básicas
- **Push**: agregar un elemento a la stack
- **Pop**: quitar el último elemento agregado
- ❌ No se permite quitar elementos del medio

---

## Ejemplo: Stack de panqueques 🥞
- Cada panqueque nuevo se coloca arriba → **push**
- El primero que se come es el último agregado → **pop**
- El primer panqueque hecho queda abajo y puede enfriarse

📌 Esto muestra una desventaja del LIFO:  
algunos datos pueden quedar sin usarse por mucho tiempo.

---

## Uso real: función Undo (Deshacer)
Los editores de texto usan stacks para implementar **Undo**.

Ejemplo:
1. Se escriben palabras → cada acción se **push** a la stack
2. Al presionar Undo → se hace **pop**
3. Se deshace **la última acción realizada**

✔️ Garantiza que las acciones se reviertan en el orden correcto.

---

## Stacks y llamadas a funciones
Cada vez que un programa llama a una función:
- Se guarda **qué función se está ejecutando**
- Se guarda **a qué función volver cuando termine**

Esto se maneja con una **call stack (pila de llamadas)**.

### ¿Cómo funciona?
- Función llamada → **push**
- Función termina → **pop**
- La función actual siempre está en el tope de la stack

---

## Call Stack y errores
Cuando ocurre un error en tiempo de ejecución:
- El sistema muestra la **lista de funciones llamadas**
- Esta información viene directamente de la **function stack**

👉 Por eso los mensajes de error muestran el “camino” hasta el fallo.

---

## Stack en C#
C# incluye una clase integrada: `Stack<T>`

### Operaciones comunes

| Operación | Descripción | Código C# | Complejidad |
|---------|------------|----------|-------------|
| push | Agrega un valor | `myStack.Push(value)` | O(1) |
| pop | Quita y devuelve el último | `myStack.Pop()` | O(1) |
| size | Tamaño de la stack | `myStack.Count` | O(1) |
| empty | Verifica si está vacía | `myStack.Count == 0` | O(1) |

---

## ¿Para qué sirve una stack?
- Mantener **historial**
- Implementar **Undo**
- Manejar **llamadas a funciones**
- Recordar **dónde estuvimos y cómo volver**
