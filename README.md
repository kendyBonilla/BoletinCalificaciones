nombre: Kendy Manuel Bonilla
Matricula: 2026-0068

# Boletín de Calificaciones

Aplicación de escritorio desarrollada en **C# con Windows Forms** para la asignatura de **Programación Básica**. Permite registrar las calificaciones de los 4 períodos por asignatura, validar el cumplimiento de la asistencia mínima, calcular promedios y determinar la situación académica del estudiante.

## Funcionalidades

- **Registro de datos del estudiante:** ingreso de nombre y selección de tanda (*Matutina* o *Vespertina*).
- **Registro de asignaturas:** selección desde un `ComboBox` (*Matemática*, *Lengua Española*, *Ciencias Naturales*, *Inglés* e *Informática*).
- **Cálculo de promedio por asignatura:** promedio de las 4 calificaciones (`0` a `100`).
- **Determinación de situación por asignatura:**
  - `70` o más: **Aprobada**
  - De `60` a `69.99`: **En recuperación**
  - Menos de `60`: **Reprobada**
  - Sin asistencia mínima (`80%`): **Reprobada por asistencia** (sin importar el promedio)
- **Resumen general:** muestra el promedio general con 2 decimales, conteo de asignaturas aprobadas, en recuperación y reprobadas, y la situación académica general del estudiante.
- **Validaciones:** verificación de nombre no vacío, tanda y asignatura seleccionadas, calificaciones numéricas válidas entre `0` y `100` (`double.TryParse`), y bloqueo del resumen si no hay asignaturas registradas.
- **Limpiar y Salir:** restablece el formulario al estado inicial o cierra la aplicación.

## Tecnologías utilizadas

- **Lenguaje:** C#
- **Interfaz gráfica:** Windows Forms (.NET)
- **IDE recomendado:** Visual Studio

## Capturas de Pantalla
<img width="1920" height="1080" alt="Screenshot 2026-12-17 173502" src="https://github.com/user-attachments/assets/f1928a6e-f74a-43a7-9ed3-377e6840c803" />
