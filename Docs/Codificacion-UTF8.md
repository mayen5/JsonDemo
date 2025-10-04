# Información de Codificación - JsonEncriptación

## Configuración de Caracteres Especiales

Este proyecto está configurado para soportar completamente caracteres especiales del idioma español.

### Codificación Utilizada

- **README.md**: UTF-8 con BOM
- **Archivos .cs**: UTF-8 con BOM  
- **Archivos .json**: UTF-8 sin BOM
- **Archivos de documentación**: UTF-8 con BOM

### Caracteres Especiales Soportados

#### Vocales con Tilde
- á, é, í, ó, ú
- Á, É, Í, Ó, Ú

#### Caracteres Especiales del Español
- ñ, Ñ (eñe)
- ü, Ü (u con diéresis)

#### Símbolos y Caracteres Unicode
- → (flecha)
- © (copyright)
- ® (marca registrada)
- ™ (trademark)
- • (viñeta)
- – (guión corto)
- — (guión largo)

### Configuración en Visual Studio

Para asegurar la correcta visualización:

1. **Abrir archivo** → File → Advanced Save Options
2. **Seleccionar codificación**: UTF-8 with signature
3. **Line endings**: Windows (CRLF)

### Configuración en Visual Studio Code

```json
{
    "files.encoding": "utf8bom",
    "files.eol": "\r\n",
    "files.autoGuessEncoding": true
}
```

### Verificación de Codificación

Para verificar que los caracteres se muestran correctamente, el proyecto incluye ejemplos con:

- **Nombres**: José, María, Ángel, Sofía
- **Lugares**: España, México, Bogotá, São Paulo
- **Términos técnicos**: serialización, configuración, implementación

### Problemas Comunes y Soluciones

#### Problema: Caracteres aparecen como "?"
**Solución**: Guardar archivo como UTF-8 con BOM

#### Problema: Caracteres aparecen como códigos (ñ = \u00f1)
**Solución**: Configurar JsonSerializerOptions con UnsafeRelaxedJsonEscaping

#### Problema: Inconsistencia entre diferentes editores
**Solución**: Usar el archivo .editorconfig incluido en el proyecto

### Prueba de Caracteres

Si puedes leer correctamente los siguientes caracteres, la codificación está funcionando:

**Español**: ¿Cómo está usted? ¡Muy bien, gracias!
**Símbolos**: © 2025 → Configuración técnica ®
**Acentos**: Programación, configuración, información, educación

### Compatibilidad

Esta configuración es compatible con:
- Windows 10/11
- macOS (todas las versiones)
- Linux (distribuciones modernas)
- Navegadores web modernos
- IDEs: Visual Studio, VS Code, JetBrains Rider
