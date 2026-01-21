# 🧠 Machete rápido — Array vs List en C#

Pensado para estudiar, repasar o destrabar confusiones comunes 😁

---

## 🔤 `char` vs `string`

```csharp
char c = 'h';      // UNA letra
string s = "h";  // Texto (aunque tenga 1 letra)
```

👉 **Regla de oro**

* `' '` → `char`
* `" " ` → `string`

### `char` es un número

```csharp
char c = 'h';
int n = c;
Console.WriteLine(n); // 104
```

```csharp
char next = (char)(c + 1);
Console.WriteLine(next); // i
```

---

## 🧱 Arrays (`T[]`)

### Crear

```csharp
int[] a = new int[3];
int[] b = { 3, 1, 2 };
```

### Características

* Tamaño **fijo**
* Muy rápido
* Estructura básica del lenguaje

---

## 🧰 `System.Array` (A mayúscula)

👉 Es una **clase estática**, no una variable

### Ordenar

```csharp
int[] d = { 3, 1, 2 };
Array.Sort(d);
// d = { 1, 2, 3 }
```

⚠️ **Modifica el array original** (no devuelve uno nuevo)

### Otros métodos útiles

```csharp
Array.Reverse(d);
Array.IndexOf(d, 2);
Array.Copy(origen, destino, cantidad);
Array.Clear(d, 0, d.Length);
```

---

## 📦 `List<T>`

### Crear

```csharp
List<int> l = new List<int>();
List<int> m = new List<int> { 3, 1, 2 };
```

### Características

* Tamaño **dinámico**
* Más cómodo
* Usa un array por debajo

### Métodos comunes

```csharp
m.Add(5);
m.Remove(1);
m.Sort();
m.Count;
```

---

## 🧪 Array vs List (comparación rápida)

|                        | Array           | List           |
| ---------------------- | --------------- | -------------- |
| Tamaño                 | Fijo            | Dinámico       |
| Tipo                   | `int[]`         | `List<int>`    |
| Sort                   | `Array.Sort(a)` | `lista.Sort()` |
| Add / Remove           | ❌             | ✅              |
| Internamente usa array | —               | ✅              |

---

## 🧠 Cuándo usar cada uno

### Usá **Array** cuando:

* El tamaño no cambia
* Querés performance
* Te lo pide la consigna 😅

### Usá **List** cuando:

* No sabés cuántos elementos habrá
* Necesitás agregar / quitar
* Querés código más simple

---

## 🧠 Frases clave para examen

> “Un `Array` tiene tamaño fijo y se ordena usando `System.Array.Sort`, que modifica el array original.”

> “`List<T>` es una estructura dinámica que internamente utiliza un array.”

---

## 🧪 Mini ejemplos mentales

```csharp
'z' + 1  // '{' (ojo, no vuelve a 'a')
```

```csharp
string s = "hola";
s[0] // 'h'
```

---

📌 **Tip final**: escribí `Array.` o `lista.` y dejá que IntelliSense te muestre todo.

---

Si querés, después armamos otro machete solo de **strings**, **ASCII**, o **algoritmos básicos** 👊
