# JsonDemo - Demo de Manejo de JSON

Este proyecto es una demostración completa del manejo de archivos JSON en .NET 8, diseñado para propósitos educativos.

## Autor

**Desarrollado por:** Carmelo Mayén - Proyecto educativo para demostración de manejo de JSON en .NET 8

## Estructura del Proyecto

```
JsonDemo/
├── Models/
│   ├── Persona.cs                  # Modelo principal de persona
│   ├── Ubicación.cs               # Modelo de ubicación geográfica
│   ├── País.cs                    # Modelo de país
│   ├── Estado.cs                  # Modelo de estado/provincia
│   ├── Condado.cs                 # Modelo de condado
│   ├── Coordenadas.cs             # Modelo de coordenadas GPS
│   ├── InformaciónAdicional.cs    # Información adicional del condado
│   ├── InformaciónProfesional.cs  # Modelo de información profesional
│   └── Educación.cs               # Modelo de información educativa
├── Services/
│   └── JsonFileService.cs         # Servicio para operaciones JSON
├── Data/
│   ├── DatosDemo.cs              # Generador de datos de prueba
│   └── personas.json             # Archivo JSON generado (creado automáticamente)
├── Docs/
│   ├── JsonFileService-Guía-Estudiantes.md  # Guía educativa detallada
│   └── Codificacion-UTF8.md      # Información sobre codificación
├── Program.cs                     # Aplicación principal
├── README.md                      # Este archivo
├── .editorconfig                  # Configuración de codificación
└── JsonDemo.csproj               # Archivo de proyecto .NET
```

## Características Implementadas

### 1. **Modelos de Datos Complejos**
- Propiedades con atributos `[JsonPropertyName]`
- Soporte para tipos complejos (List, DateTime, decimal)
- Jerarquía de objetos anidados (País → Estado → Condado)
- Métodos auxiliares y override de ToString()
- Documentación XML completa
- Manejo de propiedades opcionales (nullable types)

### 2. **Servicio JSON (JsonFileService.cs)**
- Operaciones asíncronas para E/S de archivos
- Manejo de errores robusto con try-catch
- Configuración personalizada de JsonSerializerOptions
- Métodos para serialización/deserialización individual
- Soporte para caracteres especiales (UTF-8)
- Programación defensiva (nunca retorna null)

### 3. **Datos de Demostración (DatosDemo.cs)**
- Datos de ejemplo basados en la familia Kardashian-Jenner
- Generador de personas aleatorias
- Ubicaciones geográficas reales (Los Ángeles, New York, etc.)
- Información profesional detallada
- Métodos utilitarios para testing

### 4. **Aplicación Principal (Program.cs)**
- Demo completa con múltiples casos de uso
- Manejo de errores y logging informativo
- Estadísticas y análisis de datos
- Interfaz de usuario amigable en consola
- Ejemplos paso a paso de serialización/deserialización

### 5. **Documentación Educativa**
- Guía detallada para estudiantes principiantes
- Explicaciones línea por línea del código
- Conceptos técnicos explicados en español
- Preguntas y ejercicios para reforzar el aprendizaje

## Tecnologías Utilizadas

- **.NET 8** - Framework principal
- **System.Text.Json** - Biblioteca JSON nativa de Microsoft
- **C# 12** - Lenguaje de programación
- **Async/Await** - Programación asíncrona
- **File I/O** - Operaciones de archivos
- **Reflection** - Para serialización automática

## Conceptos Demostrados

### Serialización JSON Avanzada
- Conversión de objetos C# complejos a JSON
- Configuración de opciones de serialización
- Manejo de nombres de propiedades personalizados
- Formateo legible (WriteIndented)
- Soporte para caracteres especiales y UTF-8
- Serialización de jerarquías de objetos anidados

### Deserialización JSON Avanzada
- Conversión de JSON a objetos C#
- Manejo de tipos genéricos
- Validación y manejo de errores
- Reconstrucción de objetos complejos
- Mapeo automático de propiedades

### Operaciones de Archivos
- Lectura y escritura asíncrona
- Creación automática de directorios
- Verificación de existencia de archivos
- Manejo de rutas de archivos

### Buenas Prácticas de Programación
- Separación de responsabilidades (Models, Services, Data)
- Documentación XML completa
- Manejo de excepciones robusto
- Programación asíncrona
- Logging informativo
- Programación defensiva
- Código limpio y mantenible

## Casos de Uso Demostrados

1. **Guardar colección compleja en archivo JSON**
2. **Cargar colección desde archivo JSON**
3. **Serialización de objeto individual**
4. **Deserialización de objeto individual**
5. **Manipulación de datos cargados**
6. **Generación de estadísticas y análisis**
7. **Manejo de datos jerárquicos complejos**
8. **Procesamiento de ubicaciones geográficas**

## Cómo Ejecutar

```bash
# Clonar o descargar el proyecto
cd JsonDemo

# Restaurar paquetes NuGet
dotnet restore

# Compilar el proyecto
dotnet build

# Ejecutar la aplicación
dotnet run
```

## Salida Esperada

El programa mostrará:
- Lista de personas de ejemplo (familia Kardashian-Jenner)
- Proceso de guardado en archivo JSON
- Carga desde archivo JSON
- Demostración de serialización individual
- Estadísticas finales con análisis de datos
- JSON generado con estructura jerárquica compleja

## Estructura del JSON Generado

El JSON incluye datos complejos como:
- Información personal básica
- Ubicación geográfica completa (País → Estado → Condado)
- Coordenadas GPS precisas
- Información profesional detallada
- Historial educativo
- Múltiples números de teléfono
- Fechas y horarios

## Uso Educativo

Este proyecto es ideal para enseñar:
- **Principiantes**: Conceptos básicos de JSON y serialización
- **Intermedio**: Patrones de diseño y programación asíncrona
- **Avanzado**: Arquitectura de software y manejo de datos complejos

## Posibles Extensiones

- Validación de esquemas JSON
- Soporte para múltiples formatos (XML, CSV)
- Interfaz gráfica (WPF/WinUI)
- API REST con ASP.NET Core
- Persistencia en base de datos
- Tests unitarios y de integración
- Implementación de caché
- Logging avanzado con Serilog

## Aprendizajes Clave

Este proyecto enseña:
- Fundamentos avanzados de JSON en .NET
- Patrones de diseño (Service Layer, Repository)
- Programación asíncrona y manejo de concurrencia
- Manejo robusto de errores y excepciones
- Organización y arquitectura de código
- Documentación técnica y comentarios efectivos
- Buenas prácticas de desarrollo en C#
- Modelado de datos complejos
- Operaciones de archivos y persistencia

## Requisitos del Sistema

- .NET 8 SDK o superior
- Visual Studio 2022 o Visual Studio Code
- Sistema operativo: Windows, macOS, o Linux

## Características de Internacionalización

Este proyecto incluye soporte completo para:
- **Caracteres especiales**: á, é, í, ó, ú, ñ, ü
- **Codificación UTF-8**: Manejo correcto de acentos y tildes
- **Texto en español**: Documentación completamente en español
- **Símbolos especiales**: →, ©, ®, y otros caracteres Unicode

## Licencia

Este proyecto es de uso educativo y está disponible bajo licencia MIT.

---

**Nota técnica**: Este archivo está codificado en UTF-8 para garantizar la correcta visualización de tildes, acentos y caracteres especiales en español.
