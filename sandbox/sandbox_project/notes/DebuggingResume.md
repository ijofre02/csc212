# 🐞 Guía Rápida: Debugging en VS Code

Para empezar a debuguear, recordá que primero tenés que poner un Breakpoint (el puntito rojo al lado del número de línea) en donde quieras que el código se detenga. Una vez que lanzás el proceso (F5), te va a aparecer la Barra de Herramientas de Depuración en la parte superior.

## Que hace cada comando?

|Icono|Nombre |Tecla|Función|
|-----|--------|-----|-------|
|▶️   |Continue|F5" | Soltá el código". Sigue ejecutando normal hasta que encuentre el próximo breakpoint.|
|↪️   |Step Over|F10|"Pasá a la siguiente línea". Ejecuta la línea actual y salta a la que sigue sin meterse adentro de las funciones.|
|⬇️   |Step Into|F11|"Metete adentro". Si la línea tiene una función, entra a ver qué pasa adentro de esa función paso a paso.|
|⬆️   |Step Out|Shift + F11|"Sacame de acá". Si te metiste en una función y ya entendiste qué hace, esto termina de ejecutarla y te devuelve a la línea donde fue llamada.|
|🔄   |Restart|Ctrl+Shift+F5|"Empezá de nuevo". Reinicia la app y vuelve a frenar en el primer breakpoint.|
|⏹️   |Stop   |Shift + F5|"Cortá todo". Apaga el debugger y detiene la ejecución del programa.|

## Tips Extra
-**Variables**: En el panel de la izquierda (mientras está pausado), podés ver el valor real de todas las variables en ese preciso instante.

-**Watch**: Si hay una variable específica que te está volviendo loco, agregala a la sección "Watch" para seguirle el rastro sin buscarla en toda la lista.

-**Debug Console**: Podés escribir código ahí mismo para probar hipótesis ("¿Qué pasa si esta variable vale 10?") sin reiniciar el programa.

