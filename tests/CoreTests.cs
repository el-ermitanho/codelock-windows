// Pruebas del núcleo de CodeLock para Windows (sin interfaz).
// En Windows:  ver README (sección "Pruebas").  En Linux: mcs + mono.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CodeLock;

static class CoreTests
{
    static int ok, fallos;

    static void Check(bool cond, string nombre)
    {
        if (cond) { ok++; }
        else { fallos++; Console.WriteLine("FALLA: " + nombre); }
    }

    static string Banco1()
    {
        return "{\"version\":1,\"categories\":[{\"name\":\"Kotlin\",\"questions\":[" +
               "{\"statement\":\"¿Qué es val?\",\"options\":[\"Inmutable\",\"Mutable\"],\"correct\":0,\"explanation\":\"No se reasigna.\"}," +
               "{\"statement\":\"Sin opciones\",\"options\":[\"a\"],\"correct\":0}," +
               "{\"statement\":\"Índice malo\",\"options\":[\"a\",\"b\"],\"correct\":5}," +
               "{\"statement\":\"\",\"options\":[\"a\",\"b\"],\"correct\":0}" +
               "]},{\"name\":\"\",\"questions\":[]}]}";
    }

    static int Main(string[] args)
    {
        // --- carga y validación ---
        var errores = new List<string>();
        var ps = Banco.CargarTexto(Banco1(), "prueba.json", errores);
        Check(ps.Count == 1, "solo una pregunta válida");
        Check(errores.Count == 4, "cuatro errores (2 opciones, índice, enunciado, tema sin nombre): " + errores.Count);
        Check(ps[0].Categoria == "Kotlin" && ps[0].Opciones.Count == 2 && ps[0].Correcta == 0, "campos leídos");
        Check(ps[0].Id == Banco.Huella("Kotlin", "¿Qué es val?"), "huella estable");
        Check(Banco.Huella("kotlin", "x") == Banco.Huella("KOTLIN", "x"), "huella ignora mayúsculas del tema");

        errores.Clear();
        Banco.CargarTexto("{no es json", "roto.json", errores);
        Check(errores.Count == 1 && errores[0].Contains("no es un JSON válido"), "JSON inválido informado");

        errores.Clear();
        Banco.CargarTexto("﻿{\"version\":1}", "sin.json", errores);
        Check(errores.Count == 1 && errores[0].Contains("categories"), "falta categories (con BOM)");

        // --- banco real copiado de la app Android ---
        string carpeta = args.Length > 0 ? args[0] : "preguntas";
        errores.Clear();
        var todas = Banco.CargarCarpeta(carpeta, errores);
        Check(errores.Count == 0, "los bancos reales no tienen errores: " + string.Join(" | ", errores));
        var reales = todas.Where(p => p.Archivo == "programacion.json").ToList();
        Check(reales.Count == 32, "el banco real tiene 32 preguntas: " + reales.Count);
        Check(reales.Select(p => p.Categoria).Distinct().Count() == 6, "6 temas");

        // --- banco del libro «Programación desde cero» ---
        var libro = todas.Where(p => p.Archivo == "programacion-desde-cero.json").ToList();
        Check(libro.Count == 120, "el libro aporta 120 preguntas: " + libro.Count);
        Check(libro.Select(p => p.Categoria).Distinct().Count() == 3, "el libro tiene 3 niveles");
        Check(libro.All(p => p.Fuente.StartsWith("Programación desde cero · Cap. ")), "cada pregunta del libro cita su capítulo");
        Check(libro.All(p => p.FuenteUrl == null || Enlaces.EsWeb(p.FuenteUrl)), "los enlaces del libro son web");

        // --- banco del libro «Pruebas de software desde cero» ---
        var pruebas = todas.Where(p => p.Archivo == "pruebas-desde-cero.json").ToList();
        Check(pruebas.Count == 126, "el libro de pruebas aporta 126 preguntas: " + pruebas.Count);
        Check(pruebas.Select(p => p.Categoria).Distinct().Count() == 3, "el libro de pruebas tiene 3 niveles");
        Check(pruebas.All(p => p.Fuente.StartsWith("Pruebas desde cero · Cap. ")), "cada pregunta de pruebas cita su capítulo");
        Check(pruebas.All(p => p.FuenteUrl == null || Enlaces.EsWeb(p.FuenteUrl)), "los enlaces del libro de pruebas son web");

        // --- banco del libro «Git en equipo desde cero» ---
        var git = todas.Where(p => p.Archivo == "git-en-equipo-desde-cero.json").ToList();
        Check(git.Count == 120, "el libro de Git aporta 120 preguntas: " + git.Count);
        Check(git.Select(p => p.Categoria).Distinct().Count() == 3, "el libro de Git tiene 3 niveles");
        Check(git.All(p => p.Fuente.StartsWith("Git en equipo desde cero · Cap. ")), "cada pregunta de Git cita su capítulo");
        Check(git.All(p => p.FuenteUrl == null || Enlaces.EsWeb(p.FuenteUrl)), "los enlaces del libro de Git son web");

        // --- los otros 15 libros de la biblioteca «desde cero» ---
        var biblioteca = new Dictionary<string, string> {
            { "angular-desde-cero.json", "Angular desde cero" },
            { "aws-serverless-desde-cero.json", "AWS serverless desde cero" },
            { "ciberseguridad-aplicada-desde-cero.json", "Ciberseguridad desde cero" },
            { "datos-sql-analitico-desde-cero.json", "Datos y SQL desde cero" },
            { "devsecops-desde-cero.json", "DevSecOps desde cero" },
            { "gestion-agil-desde-cero.json", "Gestión ágil desde cero" },
            { "ia-desarrolladores-desde-cero.json", "IA para desarrolladores desde cero" },
            { "iac-desde-cero.json", "Infraestructura como código desde cero" },
            { "linux-powershell-desde-cero.json", "Linux y PowerShell desde cero" },
            { "mysql-desde-cero.json", "MySQL desde cero" },
            { "observabilidad-desde-cero.json", "Observabilidad desde cero" },
            { "privacidad-cumplimiento-desde-cero.json", "Privacidad y cumplimiento desde cero" },
            { "redes-desde-cero.json", "Redes desde cero" },
            { "sistemas-distribuidos-desde-cero.json", "Sistemas distribuidos desde cero" },
            { "typescript-nodejs-desde-cero.json", "TypeScript y Node.js desde cero" },
        };
        foreach (var par in biblioteca) {
            string prefijo = par.Value + " · Cap. ";
            var banco = todas.Where(p => p.Archivo == par.Key).ToList();
            Check(banco.Count == 120, par.Key + " aporta 120 preguntas: " + banco.Count);
            Check(banco.Select(p => p.Categoria).Distinct().Count() == 3, par.Key + " tiene 3 niveles");
            Check(banco.All(p => p.Fuente.StartsWith(prefijo)), par.Key + ": cada pregunta cita su capítulo");
            Check(banco.All(p => p.FuenteUrl == null || Enlaces.EsWeb(p.FuenteUrl)), par.Key + ": los enlaces son web");
        }
        // --- libros intermedios de IA (50 preguntas) y prácticos (40), un tema por libro ---
        var guias = new Dictionary<string, string> {
            { "agentes-mcp-intermedio.json", "Agentes y MCP: nivel intermedio" },
            { "android-compose-practico.json", "Android con Kotlin y Compose: guía práctica" },
            { "bedrock-aws-practico.json", "IA en AWS con Amazon Bedrock: guía práctica" },
            { "diseno-sistemas-practico.json", "Diseño de sistemas: guía práctica" },
            { "docker-practico.json", "Docker y contenedores: guía práctica" },
            { "dotnet-practico.json", "C# y .NET actuales: guía práctica" },
            { "ingles-entrevistas-practico.json", "Inglés técnico y entrevistas: guía práctica" },
            { "modelos-locales-intermedio.json", "Modelos locales y en el celular: nivel intermedio" },
            { "postgresql-practico.json", "PostgreSQL y búsqueda vectorial: guía práctica" },
            { "python-ia-practico.json", "Python para backend e IA: guía práctica" },
            { "rag-evaluacion-intermedio.json", "RAG y evaluación: nivel intermedio" },
            { "terraform-kubernetes-practico.json", "Terraform y Kubernetes, lo esencial: guía práctica" },
        };
        foreach (var par in guias) {
            int esperadas = par.Key.EndsWith("-intermedio.json") ? 50 : 40;
            var banco = todas.Where(p => p.Archivo == par.Key).ToList();
            Check(banco.Count == esperadas, par.Key + " aporta " + esperadas + " preguntas: " + banco.Count);
            Check(banco.Select(p => p.Categoria).Distinct().Count() == 1, par.Key + " tiene un tema");
            Check(banco.All(p => p.Fuente.StartsWith(par.Value + " · Cap. ")), par.Key + ": cada pregunta cita su capítulo");
        }
        Check(todas.Count == 2708, "en total 2708 preguntas: " + todas.Count);

        // duplicados entre archivos se ignoran
        var tmp = Path.Combine(Path.GetTempPath(), "codelock-test-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tmp);
        File.WriteAllText(Path.Combine(tmp, "a.json"), Banco1());
        File.WriteAllText(Path.Combine(tmp, "b.json"), Banco1());
        errores.Clear();
        Check(Banco.CargarCarpeta(tmp, errores).Count == 1, "duplicados entre archivos se ignoran");

        // --- pesos (mismas reglas que Android) ---
        long ahora = 1000L * 60 * 60 * 24 * 365 * 50;
        long dia = 24L * 60 * 60 * 1000;
        Check(Selector.Peso(null, ahora) == 4.0, "nunca preguntada pesa 4");
        Check(Math.Abs(Selector.Peso(new EstadoPregunta { Veces = 2, Fallos = 0, Ultima = ahora }, ahora) - 1.0) < 1e-9, "acertada hoy pesa 1");
        Check(Math.Abs(Selector.Peso(new EstadoPregunta { Veces = 2, Fallos = 2, Ultima = ahora }, ahora) - 5.0) < 1e-9, "fallada hoy pesa 5");
        Check(Math.Abs(Selector.Peso(new EstadoPregunta { Veces = 1, Fallos = 0, Ultima = ahora - 30 * dia }, ahora) - 3.0) < 1e-9, "acertada hace un mes pesa 3");

        // --- selección ---
        var h = new Historial();
        var azar = new Random(1);
        var conteo = new Dictionary<string, int>();
        foreach (var p in reales) conteo[p.Id] = 0;
        for (int i = 0; i < 200; i++)
        {
            var p = Selector.Elegir(reales, h, ahora, azar);
            Check(!h.Recientes.Take(Selector.VentanaRecientes).Contains(p.Id), "no repite recientes");
            h.Mostrada(p.Id, ahora);
            h.Respondida(p.Id, true, ahora);
            conteo[p.Id]++;
        }
        Check(conteo.Values.All(c => c > 0), "en 200 rondas salen todas las preguntas");
        Check(h.Recientes.Count == Selector.VentanaRecientes, "recientes limitado a 10");

        // fallada sale más que acertada
        var dos = reales.Take(2).ToList();
        var h2 = new Historial();
        h2.Respondida(dos[0].Id, false, ahora);
        h2.Respondida(dos[1].Id, true, ahora);
        int fallada = 0;
        for (int i = 0; i < 2000; i++) if (Selector.Elegir(dos, h2, ahora, azar).Id == dos[0].Id) fallada++;
        Check(fallada > 1500, "la fallada sale ~5 de cada 6 veces: " + fallada);

        // con una sola pregunta y reciente, igual devuelve algo
        var una = reales.Take(1).ToList();
        var h3 = new Historial();
        h3.Mostrada(una[0].Id, ahora);
        Check(Selector.Elegir(una, h3, ahora, azar) != null, "con una sola pregunta no se queda sin nada");
        Check(Selector.Elegir(new List<Pregunta>(), h3, ahora, azar) == null, "sin preguntas devuelve null");

        // --- frecuencia ---
        var a = new Ajustes();
        var hf = new Historial();
        Check(Frecuencia.TocaPorTiempo(a, hf, ahora), "primera vez toca");
        hf.UltimaMostrada = ahora - 29 * 60000L;
        Check(!Frecuencia.TocaPorTiempo(a, hf, ahora), "a los 29 min no toca");
        hf.UltimaMostrada = ahora - 30 * 60000L;
        Check(Frecuencia.TocaPorTiempo(a, hf, ahora), "a los 30 min toca");
        a.CadaMinutos = 0;
        Check(!Frecuencia.TocaPorTiempo(a, hf, ahora), "0 = nunca por tiempo");
        hf.UltimaMostrada = ahora - 4 * 60000L;
        Check(!Frecuencia.TocaAlDesbloquear(a, hf, ahora), "desbloqueo a los 4 min no toca");
        hf.UltimaMostrada = ahora - 5 * 60000L;
        Check(Frecuencia.TocaAlDesbloquear(a, hf, ahora), "desbloqueo a los 5 min toca");
        a.PausaHasta = ahora + 1;
        Check(!Frecuencia.TocaAlDesbloquear(a, hf, ahora) && Frecuencia.EnPausa(a, ahora), "en pausa no toca");
        a.PausaHasta = ahora;
        Check(!Frecuencia.EnPausa(a, ahora), "la pausa termina a la hora indicada");

        // --- historial y almacén ---
        var ruta = Path.Combine(tmp, "sub", "historial.json");
        h2.Mostrada(dos[0].Id, ahora);
        h2.Saltada(dos[1].Id, ahora);
        Almacen.Guardar(ruta, h2);
        var leido = Almacen.Cargar<Historial>(ruta);
        Check(leido.Respondidas == 2 && leido.Aciertos == 1 && leido.Saltadas == 1, "contadores guardados");
        Check(leido.Estado(dos[0].Id).Fallos == 1 && leido.UltimaMostrada == ahora, "estado por pregunta guardado");
        Check(leido.Recientes.Count == 1 && leido.Recientes[0] == dos[0].Id, "recientes guardados");

        File.WriteAllText(ruta, "{dañado");
        var nuevo = Almacen.Cargar<Historial>(ruta);
        Check(nuevo.Respondidas == 0 && File.Exists(ruta + ".dañado"), "archivo dañado: empieza de cero y guarda copia");
        Check(Almacen.Cargar<Ajustes>(Path.Combine(tmp, "no-existe.json")).CadaMinutos == 30, "ajustes por defecto: cada 30 min");

        // --- "no sé" y "de dónde sale" ---
        Check(reales.All(p => p.Fuente.Length > 0 && Enlaces.EsWeb(p.FuenteUrl)), "las 32 preguntas del banco traen fuente y enlace");
        Check(reales.All(p => p.Archivo == "programacion.json"), "cada pregunta sabe de qué archivo salió");
        var conFuente = reales.First(p => p.Categoria == "Git");
        Check(Enlaces.Para(conFuente) == conFuente.FuenteUrl, "ver documentación usa el enlace de la pregunta");
        var sinFuente = new Pregunta { Categoria = "Git", Enunciado = "¿Qué hace git stash?", FuenteUrl = Enlaces.Limpiar("javascript:alert(1)") };
        var busqueda = Enlaces.Para(sinFuente);
        Check(sinFuente.FuenteUrl == null && busqueda.StartsWith("https://www.google.com/search?q=Git+%C2%BFQu%C3%A9+hace+git+stash%3F"), "sin enlace válido busca en la web: " + busqueda);
        Check(Enlaces.Limpiar("  https://git-scm.com/book/es/v2 ") == "https://git-scm.com/book/es/v2", "limpia espacios del enlace");
        var hn = new Historial();
        hn.NoSabia(dos[0].Id, ahora);
        Check(hn.NoSe == 1 && hn.Respondidas == 0 && hn.Aciertos == 0, "no sé no cuenta en el porcentaje");
        Check(hn.Estado(dos[0].Id).Fallos == 1 && Selector.Peso(hn.Estado(dos[0].Id), ahora) > Selector.Peso(new EstadoPregunta { Veces = 1 }, ahora), "no sé hace que vuelva pronto");
        Almacen.Guardar(ruta, hn);
        Check(Almacen.Cargar<Historial>(ruta).NoSe == 1, "contador de no sé guardado");
        var viejo = Path.Combine(tmp, "viejo.json");
        File.WriteAllText(viejo, "{\"respondidas\":3,\"aciertos\":2}");
        Check(Almacen.Cargar<Historial>(viejo).NoSe == 0 && Almacen.Cargar<Historial>(viejo).Respondidas == 3, "historial de la versión anterior se lee bien");

        Directory.Delete(tmp, true);
        Console.WriteLine("ok=" + ok + " fallos=" + fallos);
        return fallos == 0 ? 0 : 1;
    }
}
