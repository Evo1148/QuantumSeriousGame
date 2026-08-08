# QuantumSeriousGame

![Unity](https://img.shields.io/badge/Unity-Game%20Engine-000000?logo=unity&logoColor=white)
![C%23](https://img.shields.io/badge/C%23-Programming%20Language-512BD4?logo=csharp&logoColor=white)
![Estado](https://img.shields.io/badge/estado-proyecto%20acad%C3%A9mico-blue)

**QuantumSeriousGame** es un *serious game* educativo desarrollado con Unity y C# para introducir, de forma visual e interactiva, algunos conceptos fundamentales de la computación cuántica.

El proyecto utiliza minijuegos como recurso didáctico para acercar ideas abstractas —como la superposición, el entrelazamiento y la medición cuántica— a estudiantes y personas sin conocimientos avanzados de física cuántica.

> [!NOTE]
> El objetivo del proyecto es facilitar una primera aproximación intuitiva a la computación cuántica. No pretende sustituir una formación teórica completa ni funcionar como un simulador físico de propósito científico.

## Índice

- [Objetivos](#objetivos)
- [Características](#características)
- [Conceptos y minijuegos](#conceptos-y-minijuegos)
- [Estructura del proyecto](#estructura-del-proyecto)
- [Requisitos](#requisitos)
- [Instalación y ejecución](#instalación-y-ejecución)
- [Tecnologías](#tecnologías)
- [Estado del proyecto](#estado-del-proyecto)
- [Mejoras futuras](#mejoras-futuras)
- [Autor](#autor)

## Objetivos

- Introducir conceptos básicos de computación cuántica de manera accesible.
- Transformar contenidos abstractos en experiencias interactivas y comprensibles.
- Favorecer el aprendizaje mediante la experimentación y el juego.
- Servir como recurso educativo para estudiantes sin conocimientos previos especializados.
- Despertar interés por la física, la informática y las tecnologías cuánticas.

## Características

- Experiencia educativa desarrollada en Unity.
- Lógica de juego implementada en C#.
- Aprendizaje basado en minijuegos temáticos.
- Representación visual e interactiva de conceptos cuánticos introductorios.
- Diseño orientado a un contexto académico y divulgativo.
- Estructura compatible con el flujo de trabajo habitual de un proyecto Unity.

## Conceptos y minijuegos

El proyecto presenta conceptos introductorios mediante actividades jugables. Entre los contenidos trabajados se encuentran:

### Superposición cuántica

Introduce la idea de que un sistema cuántico puede describirse mediante una combinación de estados antes de ser medido. El minijuego busca ofrecer una representación intuitiva de este comportamiento.

### Entrelazamiento cuántico

Acerca al jugador a la relación existente entre sistemas cuánticos entrelazados, utilizando interacciones y resultados correlacionados como recurso educativo.

### Medición cuántica

Presenta el papel de la medición y cómo esta permite obtener un resultado concreto a partir del estado de un sistema cuántico.

Las mecánicas simplifican estos fenómenos para hacerlos más accesibles. Por ello, deben entenderse como analogías educativas y no como reproducciones científicas completas.

## Estructura del proyecto

El repositorio sigue la organización estándar de un proyecto Unity:

```text
QuantumSeriousGame/
├── Assets/              # Escenas, scripts, recursos y contenido del juego
├── Packages/            # Dependencias y paquetes utilizados por Unity
├── ProjectSettings/     # Configuración general del proyecto
└── README.md            # Documentación principal
```

Las carpetas generadas localmente por Unity, como `Library`, `Temp`, `Logs`, `Obj` o `UserSettings`, no son necesarias para reconstruir el proyecto y deben permanecer fuera del control de versiones.

## Requisitos

Para abrir y ejecutar el proyecto se necesita:

- [Unity Hub](https://unity.com/download).
- La versión de Unity indicada en `ProjectSettings/ProjectVersion.txt`.
- Git, si se desea clonar el repositorio desde la línea de comandos.
- Un sistema compatible con la versión de Unity utilizada por el proyecto.

No se fija aquí un número de versión de Unity para evitar discrepancias. El archivo `ProjectVersion.txt` incluido en el repositorio es la referencia correcta.

## Instalación y ejecución

### 1. Obtener el proyecto

Clona el repositorio:

```bash
git clone <URL_DEL_REPOSITORIO>
```

También puedes descargarlo desde GitHub mediante **Code > Download ZIP** y extraer el archivo en tu equipo.

### 2. Comprobar la versión de Unity

Consulta el archivo:

```text
ProjectSettings/ProjectVersion.txt
```

Si esa versión no está instalada, Unity Hub permite añadirla antes de abrir el proyecto.

### 3. Abrir el proyecto

1. Inicia Unity Hub.
2. Selecciona **Add** o **Open**.
3. Elige la carpeta raíz `QuantumSeriousGame`.
4. Espera a que Unity importe los recursos y compile los scripts.

La primera apertura puede tardar varios minutos porque Unity debe regenerar archivos locales que no se almacenan en Git.

### 4. Ejecutar el juego

1. Abre la escena principal desde la ventana **Project**.
2. Pulsa el botón **Play** del editor.

Si el repositorio incluye una compilación ejecutable, también puede iniciarse directamente desde la carpeta en la que se haya publicado dicha versión.

## Tecnologías

| Tecnología | Uso en el proyecto |
| --- | --- |
| Unity | Motor de desarrollo, escenas, interfaz e interacción |
| C# | Programación de mecánicas y comportamiento del juego |
| Git | Control de versiones |
| GitHub | Alojamiento y documentación del repositorio |

## Estado del proyecto

QuantumSeriousGame es un **proyecto académico** con una base desarrollada para presentar conceptos elementales de computación cuántica mediante minijuegos.

El proyecto puede continuar evolucionando tanto en contenido educativo como en experiencia de usuario. Su alcance actual debe valorarse como una herramienta introductoria y divulgativa.

## Mejoras futuras

Algunas líneas posibles de evolución son:

- Incorporar nuevos minijuegos sobre otros conceptos cuánticos.
- Ampliar las explicaciones teóricas y la retroalimentación después de cada actividad.
- Añadir diferentes niveles de dificultad.
- Mejorar la accesibilidad y la adaptación a distintos perfiles de usuario.
- Incluir un sistema de progreso y evaluación del aprendizaje.
- Añadir pruebas automatizadas para la lógica implementada en C#.
- Preparar versiones ejecutables para distintas plataformas.
- Incorporar más recursos visuales y sonoros.

Estas propuestas representan posibilidades de desarrollo futuro y no describen necesariamente funciones presentes en la versión actual.

## Autor

Desarrollado por **Jaime** como proyecto académico.

---

Si este proyecto te resulta útil como recurso educativo, puedes marcar el repositorio con una estrella para apoyar su desarrollo.
