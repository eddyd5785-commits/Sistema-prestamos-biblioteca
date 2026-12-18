SISTEMA DE PRÉSTAMOS DE BIBLIOTECA

1. Nombre y Matricula:

* Nombre: [Eddy Antonio Mora Diaz]
* Matrícula: [2026-0224]
* Caso: Caso 3 – Préstamos de Biblioteca
* Lenguaje: C#
* Entorno: Visual Studio – Windows Forms

2. Descripción del proyecto

El sistema de préstamos de biblioteca permite registrar los préstamos de libros a los estudiantes y controlar sus fechas de devolución. También permite calcular automáticamente los días de retraso y la mora correspondiente cuando un libro se entrega después de la fecha límite.

3. Datos de entrada

Los datos que recibe el sistema son:

* Nombre del estudiante.
* Código del estudiante (4 dígitos).
* Título del libro.
* Fecha del préstamo.
* Cantidad de días del préstamo (entre 1 y 15).
* Fecha de devolución.

4. Proceso

El programa realiza los siguientes procesos:

1. Valida que los datos introducidos sean correctos.
2. Comprueba que el nombre contenga solamente letras y espacios.
3. Verifica que el código tenga exactamente cuatro dígitos.
4. Comprueba que el título no esté vacío.
5. Verifica que los días del préstamo estén entre 1 y 15.
6. Calcula la fecha límite de devolución sumando los días del préstamo a la fecha inicial.
7. Compara la fecha de devolución con la fecha límite.
8. Calcula los días de retraso.
9. Calcula la mora a razón de RD$25 por cada día de retraso.
10. Acumula el total de las moras.

Fórmula utilizada:

Mora = Días de retraso × RD$25

5. Salida

El sistema presenta los siguientes resultados:

* Fecha límite de devolución.
* Cantidad de días de retraso.
* Monto de la mora correspondiente.
* Total de mora acumulada.
* Mensajes de confirmación y validación mediante MessageBox y ErrorProvider.

6. Ejemplo de ejecución

Datos utilizados:

* Estudiante: Marta López.
* Código: 1001.
* Libro: Lógica.
* Fecha del préstamo: 01/12/2026.
* Días del préstamo: 3.
* Fecha de devolución: 08/12/2026.

Resultados:

* Fecha límite: 04/12/2026.
* Días de retraso: 4.
* Mora: RD$100.00.



7. Tecnologías utilizadas

* C#
* Windows Forms
* Visual Studio
* ErrorProvider
* MessageBox
* DateTimePicker

8. Conclusión

Este proyecto permitió poner en práctica los conocimientos de programación en C#, utilizando validaciones, estructuras condicionales, variables, eventos y operaciones matemáticas. Además, permitió desarrollar una aplicación sencilla para gestionar los préstamos y devoluciones de libros en una biblioteca.

