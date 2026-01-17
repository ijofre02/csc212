# W02 – Learning Activity: Queues

## ¿Qué es una Queue?
Una **queue (cola)** es una estructura de datos que sigue el principio:

**FIFO — First In, First Out**  
> El primer elemento que entra es el primero que sale.

Se procesan los elementos **en orden de llegada**.

---

## Partes de una queue
- **Front**: elemento que será atendido primero
- **Back**: elemento que llegó más recientemente

---

## Operaciones básicas
- **Enqueue**: agregar un elemento al final (back)
- **Dequeue**: quitar el elemento del frente (front)
- ❌ No se puede insertar ni quitar elementos del medio

---

## Ejemplo: Cola del supermercado 🛒
- Las personas se agregan al final → **enqueue**
- La persona del frente es atendida → **dequeue**
- Nadie puede colarse en el medio

📌 Las queues garantizan **orden y equidad**.

---

## ¿Cuándo usar una queue?
Se usan cuando necesitamos procesar solicitudes de forma:
- Ordenada
- Justa
- Sin perder elementos

Ejemplos comunes:
- Web servers
- Sistemas concurrentes
- Acceso controlado a recursos compartidos

---

## Web Server Queue 🌐
Un servidor web recibe muchas solicitudes HTTP:
- Cada solicitud se **enqueue**
- El servidor las procesa **una por una**
- Ninguna solicitud se pierde

⚠️ Las queues suelen tener un tamaño máximo  
Si está llena, el servidor puede devolver un error.

---

## Reader / Writer Queue
En sistemas concurrentes:
- Varios procesos pueden **leer** al mismo tiempo
- Solo uno debe **escribir** a la vez

### ¿Cómo ayuda la queue?
- Los procesos que quieren escribir se **enqueue**
- Se permite escribir solo al proceso **dequeue**
- Cuando termina, se atiende al siguiente

✔️ Garantiza **integridad y orden** en datos compartidos.

---

## Queues en C#
Una queue es una **abstracción**:
- Puede implementarse con arrays o listas
- C# incluye `Queue<T>` para mejor rendimiento

---

## Operaciones comunes en C#

| Operación | Descripción | Código C# | Complejidad |
|---------|------------|----------|-------------|
| enqueue | Agrega un valor al final | `myQueue.Enqueue(value)` | O(1) |
| dequeue | Quita y devuelve el frente | `myQueue.Dequeue()` | O(1) |
| size | Cantidad de elementos | `myQueue.Count` | O(1) |
| empty | Verifica si está vacía | `myQueue.Count == 0` | O(1) |

---

## Nota sobre implementación con List
Se puede usar `List<T>` para crear una queue, pero:
- Quitar o agregar al frente cuesta **O(n)**
- Es menos eficiente que `Queue<T>`

👉 Por eso conviene usar la clase `Queue<T>`.

---

## Ejemplo en C#

```csharp
var q = new Queue<char>();
q.Enqueue('A');
char ch = q.Dequeue(); // obtiene 'A'
