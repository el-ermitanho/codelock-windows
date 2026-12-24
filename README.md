# CodeLock para Windows

<p align="center"><img src="docs/carta.svg" alt="V · El Hierofante (rama Windows)" width="180"></p>

App hermana de [CodeLock para Android](https://github.com/el-ermitanho/codelock-android): cada cierto tiempo, y al desbloquear Windows, aparece una pregunta de programación. Usa el **mismo banco de preguntas** y las **mismas reglas** que la app del celular.

## Qué hace

- **Pregunta cada 30 minutos** (se cambia a 15 min, 1 h, 2 h o "solo al desbloquear").
- **Pregunta al desbloquear Windows** (Win+L y volver), si pasaron al menos 5 minutos desde la última.
- **No molesta**: no pregunta si estás en pantalla completa (juego, video, presentación), con "No molestar" activo, con la sesión bloqueada o si llevas más de 5 minutos sin tocar el PC.
- **Elige bien la pregunta**: primero las que nunca viste, repite más las que fallaste, no repite las últimas 10.
- **Responde con el teclado**: `1`–`6` (o `A`–`F`) para elegir, `0` para **No sé**, `Esc` para cerrar o saltar, `Enter` para cerrar, `N` para otra, `D` para ver la documentación.
- **No sé**: muestra la respuesta y la explicación sin bajar tu porcentaje de aciertos; la pregunta vuelve pronto, como una fallada.
- **Claro u oscuro**: la ventana usa los colores de Arcanos UI y sigue el tema de Windows, sin reiniciar CodeLock.
- **De dónde sale**: después de responder, la fuente de la pregunta (y de qué archivo `.json` salió) con el botón **Ver documentación**, que la abre en tu navegador. Si la pregunta no trae enlace, el botón es **Buscar en la web**.
- Ícono del arcano **V · El Hierofante** (dos llaves cruzadas) junto al reloj, con menú: *Pregunta ahora* (o doble clic), *Frecuencia*, *Preguntar al desbloquear*, *Pausar 1 hora*, *Estadísticas*, *Abrir carpeta de preguntas*, *Recargar preguntas*, *Salir*.

No instala nada: lo compila el compilador de C# que ya trae Windows (.NET Framework 4) a un `.exe` pequeño en `%LOCALAPPDATA%\CodeLock`. Queda abierto solo ese `.exe` (unos pocos MB de RAM), no PowerShell.

## Instalar

1. Descarga `codelock-windows.zip` de la [última versión](https://github.com/el-ermitanho/codelock-windows/releases/latest) y descomprímelo en `C:\Git` (queda en `C:\Git\codelock-windows`).
2. Doble clic en **`Probar.bat`**: compila, abre CodeLock y muestra si hubo errores. Doble clic en el ícono de las llaves para ver una pregunta.
3. Si todo va bien, doble clic en **`Instalar.bat`**: desde ahí arranca solo al iniciar sesión.

Para quitarlo: **`Desinstalar.bat`** (cierra el programa y quita el arranque automático; tu historial se queda).

## Tus preguntas

Están en la carpeta `preguntas\`. Cada archivo `.json` es un banco en el **mismo formato que la app Android**, así que puedes copiar el mismo archivo a los dos:

```json
{
  "version": 1,
  "categories": [
    { "name": "Kotlin",
      "questions": [
        { "statement": "¿Qué palabra declara una variable que no se puede reasignar?",
          "options": ["var", "val", "let", "const"],
          "correct": 1,
          "explanation": "val es de solo lectura; var se puede reasignar.",
          "difficulty": 1,
          "source": "Documentación de Kotlin · Variables",
          "sourceUrl": "https://kotlinlang.org/docs/basic-syntax.html#variables" }
      ] }
  ]
}
```

- `correct` es la posición de la opción correcta, empezando en 0.
- Entre 2 y 6 opciones.
- `source` y `sourceUrl` son opcionales: de dónde sale la pregunta y el enlace a la documentación.
- Agrega archivos nuevos (por ejemplo `ingles.json`) y usa *Recargar preguntas* en el menú. Las preguntas repetidas se ignoran.

### Banco «Programación desde cero»

`preguntas\programacion-desde-cero.json`: 120 preguntas del libro *Programación desde cero*
(5 por cada uno de los 24 capítulos), en tres temas: **Nivel 1 Fundamentos**, **Nivel 2
Desarrollo práctico** y **Nivel 3 Profundización**. «De dónde sale» indica el capítulo
(«Programación desde cero · Cap. 13 Persistencia y SQL seguro») y, cuando aplica, enlaza la
documentación oficial de Python o Git. Es el mismo archivo que trae CodeLock para Android.

### Banco «Pruebas de software desde cero»

`preguntas\pruebas-desde-cero.json`: 126 preguntas del libro *Pruebas de software desde cero*
(5 o 6 por cada uno de los 24 capítulos), en tres temas: **Nivel 1 Fundamentos**, **Nivel 2
Automatización** y **Nivel 3 Profundización**. «De dónde sale» indica el capítulo
(«Pruebas desde cero · Cap. 15 Cobertura y mutación») y, cuando aplica, enlaza la documentación
oficial (pytest, Playwright, Maestro, OWASP, WCAG, AWS CDK…). Es el mismo archivo que trae CodeLock para Android.

### Banco «Git en equipo desde cero»

`preguntas\git-en-equipo-desde-cero.json`: 120 preguntas del libro *Git y trabajo en equipo desde cero*
(5 por capítulo, 24 capítulos) en tres temas: **Nivel 1 Fundamentos**, **Nivel 2 Historia y
seguridad** y **Nivel 3 Equipo y entrega**. Cada pregunta cita su capítulo («Git en equipo desde
cero · Cap. 11 …») y, cuando aplica, enlaza la documentación oficial (Git, SemVer, Azure DevOps…).
Es el mismo archivo que trae CodeLock para Android.

### Bancos de la biblioteca «desde cero»

Otros 15 libros de la biblioteca, cada uno en su archivo de `preguntas\`: 120 preguntas por libro
(5 por capítulo, 24 capítulos), 1.800 en total. Cada libro trae tres temas, uno por nivel. Cada
pregunta cita su capítulo («MySQL desde cero · Cap. 10 …») y, cuando aplica, enlaza la
documentación oficial. Son los mismos archivos que trae CodeLock para Android.

| Archivo | Libro | Niveles 1, 2 y 3 |
| --- | --- | --- |
| `angular-desde-cero.json` | Angular desde cero | Fundamentos · Aplicaciones reales · Profundización |
| `aws-serverless-desde-cero.json` | AWS serverless desde cero | Fundamentos · Servicios y flujos · Operación y producción |
| `ciberseguridad-aplicada-desde-cero.json` | Ciberseguridad desde cero | Fundamentos · Aplicaciones seguras · Sistemas y equipo |
| `datos-sql-analitico-desde-cero.json` | Datos y SQL desde cero | Fundamentos · Análisis con SQL · Del dato al informe |
| `devsecops-desde-cero.json` | DevSecOps desde cero | Fundamentos · Controles del pipeline · Entrega segura |
| `gestion-agil-desde-cero.json` | Gestión ágil desde cero | Fundamentos · Planificar y priorizar · Métricas y equipo |
| `ia-desarrolladores-desde-cero.json` | IA para desarrolladores desde cero | Fundamentos · Agentes y herramientas · Uso profesional |
| `iac-desde-cero.json` | Infraestructura como código desde cero | Fundamentos · Ambientes y herramientas · Entrega segura |
| `linux-powershell-desde-cero.json` | Linux y PowerShell desde cero | Fundamentos · Texto y scripts · Operación segura |
| `mysql-desde-cero.json` | MySQL desde cero | Fundamentos · Consultas y transacciones · Producción |
| `observabilidad-desde-cero.json` | Observabilidad desde cero | Fundamentos · Métricas, trazas y alarmas · Operación e incidentes |
| `privacidad-cumplimiento-desde-cero.json` | Privacidad y cumplimiento desde cero | Fundamentos y ley · Controles técnicos · Programa y evidencia |
| `redes-desde-cero.json` | Redes desde cero | Fundamentos · HTTP, TLS y servicios · Redes en la nube |
| `sistemas-distribuidos-desde-cero.json` | Sistemas distribuidos desde cero | Fundamentos · Mensajes y resiliencia · Consistencia y evolución |
| `typescript-nodejs-desde-cero.json` | TypeScript y Node.js desde cero | Fundamentos · Asincronía y datos · Calidad y producción |

### Bancos de IA y guías prácticas

Doce libros más de la biblioteca, un tema por libro y 5 preguntas por capítulo: 510 en total. Cada
pregunta cita su capítulo. Son los mismos archivos que trae CodeLock para Android.

| Archivo | Tema | Preguntas |
| --- | --- | --- |
| `agentes-mcp-intermedio.json` | Agentes y MCP: nivel intermedio | 50 |
| `android-compose-practico.json` | Android con Kotlin y Compose: guía práctica | 40 |
| `bedrock-aws-practico.json` | IA en AWS con Amazon Bedrock: guía práctica | 40 |
| `diseno-sistemas-practico.json` | Diseño de sistemas: guía práctica | 40 |
| `docker-practico.json` | Docker y contenedores: guía práctica | 40 |
| `dotnet-practico.json` | C# y .NET actuales: guía práctica | 40 |
| `ingles-entrevistas-practico.json` | Inglés técnico y entrevistas: guía práctica | 40 |
| `modelos-locales-intermedio.json` | Modelos locales y en el celular: nivel intermedio | 50 |
| `postgresql-practico.json` | PostgreSQL y búsqueda vectorial: guía práctica | 40 |
| `python-ia-practico.json` | Python para backend e IA: guía práctica | 40 |
| `rag-evaluacion-intermedio.json` | RAG y evaluación: nivel intermedio | 50 |
| `terraform-kubernetes-practico.json` | Terraform y Kubernetes, lo esencial: guía práctica | 40 |

## Dónde guarda las cosas

| Qué | Dónde |
|---|---|
| Ajustes (frecuencia, pausa) | `%APPDATA%\CodeLock\ajustes.json` |
| Historial (aciertos, fallos, recientes) | `%APPDATA%\CodeLock\historial.json` |
| Programa compilado | `%LOCALAPPDATA%\CodeLock\CodeLock.exe` |

Si cambias el código en `src\`, la próxima vez que abras CodeLock se vuelve a compilar solo.

## Código

| Archivo | Qué hace |
|---|---|
| `src/Core.cs` | Banco de preguntas (lectura y validación), selección con pesos, frecuencia, historial. Sin interfaz. |
| `src/Ventana.cs` | La ventana de la pregunta con Arcanos UI. Sigue el tema de Windows (claro u oscuro), también si cambia con la ventana abierta. |
| `src/ArcanosColores.cs` | Colores, letras y medidas de Arcanos UI. Lo genera [arcanos-ui](https://github.com/el-ermitanho/arcanos-ui) (`salidas/windows`): no se edita a mano. |
| `src/App.cs` | Ícono y menú, temporizador, aviso de desbloqueo, "no molestar", guardado. |
| `src/Program.cs` | Punto de entrada del `.exe`. |
| `tests/CoreTests.cs` | Pruebas del núcleo (351 comprobaciones). |
| `CodeLock.ps1` | Compila si hace falta y abre el programa. |
| `assets/codelock.ico` | Ícono del arcano V · El Hierofante (programa, bandeja, ventana y acceso directo). |

Pruebas en Windows (desde la carpeta del proyecto, en PowerShell):

```powershell
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $csc /nologo /out:$env:TEMP\CoreTests.exe /r:System.Runtime.Serialization.dll /r:System.Core.dll src\Core.cs tests\CoreTests.cs
& $env:TEMP\CoreTests.exe preguntas
```

En GitHub, `.github/workflows/pruebas.yml` corre estas pruebas y compila la app en cada PR y en cada cambio de `main`.

## Estado

**v1.1.0** (22 dic 2026). Primera versión: 4 nov 2026. Probada en Windows 11 (5 nov 2026): compila, pregunta por tiempo y al desbloquear, guarda el historial y arranca con Windows. Desde el 20 dic 2026 la ventana usa Arcanos UI, en claro y oscuro. En Linux con Mono: compila como C# 5 y las 251 pruebas del núcleo pasan (incluye los bancos de los dos libros). Con los 15 bancos de la biblioteca son 315, corridas en Windows 11 (23 dic 2026).

## Licencia

[MIT](LICENSE).
