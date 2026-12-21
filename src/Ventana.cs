// Ventana de la pregunta, con los colores y letras de Arcanos UI
// (claro u oscuro según el tema de Windows).

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Arcanos.UI;
using Microsoft.Win32;

namespace CodeLock
{
    public enum Resultado { Correcta, Incorrecta, NoSe, Saltada }

    public class VentanaPregunta : Form
    {
        const int Ancho = 560;

        readonly Pregunta pregunta;
        readonly List<Button> botones = new List<Button>();
        readonly Label lblResultado;
        readonly Label lblExplicacion;
        readonly Label lblFuente;
        readonly Button btnDocumentacion;
        readonly Button btnNoSe;
        readonly Button btnSaltar;
        readonly Button btnOtra;
        readonly Button btnCerrar;
        bool respondida;

        /// <summary>Se llama una sola vez con el resultado (saltada si se cierra sin responder).</summary>
        public event Action<Resultado> Respondio;
        /// <summary>El usuario pidió otra pregunta al terminar.</summary>
        public bool QuiereOtra { get; private set; }

        public VentanaPregunta(Pregunta p, string contador)
        {
            pregunta = p;
            Text = "CodeLock";
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            ShowInTaskbar = true;
            KeyPreview = true;
            BackColor = Paleta.Fondo;
            ForeColor = Paleta.Tinta;
            Font = Paleta.Fuente(ArcanosTipos.Cuerpo);
            AutoScaleMode = AutoScaleMode.Dpi;
            Padding = new Padding(ArcanosEspacios.Esp6, ArcanosEspacios.Esp6, ArcanosEspacios.Esp6, ArcanosEspacios.Esp6);

            var panel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Dock = DockStyle.Fill,
                BackColor = Paleta.Fondo,
            };

            panel.Controls.Add(Etiqueta("V · CodeLock   ·   " + p.Categoria + "   ·   " + contador,
                Paleta.Fuente(ArcanosTipos.Etiqueta), Paleta.AcentoTexto, new Padding(0, 0, 0, ArcanosEspacios.Esp3)));
            panel.Controls.Add(Etiqueta(p.Enunciado, Paleta.Fuente(ArcanosTipos.TituloSeccion), Paleta.Tinta, new Padding(0, 0, 0, ArcanosEspacios.Esp4)));

            for (int i = 0; i < p.Opciones.Count; i++)
            {
                int indice = i;
                var b = new Button
                {
                    Text = (i + 1) + "   " + p.Opciones[i],
                    TextAlign = ContentAlignment.MiddleLeft,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Paleta.Superficie,
                    ForeColor = Paleta.Tinta,
                    Width = Ancho,
                    Margin = new Padding(0, 0, 0, ArcanosEspacios.Esp2),
                    Padding = new Padding(ArcanosEspacios.Esp3, 6, ArcanosEspacios.Esp3, 6),
                    Cursor = Cursors.Hand,
                    UseMnemonic = false,
                    TabStop = true,
                };
                b.FlatAppearance.BorderColor = Paleta.BordeControl;
                b.FlatAppearance.BorderSize = 1;
                b.FlatAppearance.MouseOverBackColor = Paleta.SuperficieAlta;
                b.Height = Math.Max(ArcanosTamanos.ToqueMin, TextRenderer.MeasureText(b.Text, Font, new Size(Ancho - 40, 0), TextFormatFlags.WordBreak).Height + 18);
                b.Click += delegate { Responder(indice); };
                botones.Add(b);
                panel.Controls.Add(b);
            }

            lblResultado = Etiqueta("", Paleta.Fuente(ArcanosTipos.CuerpoFuerte), Paleta.AcentoTexto, new Padding(0, ArcanosEspacios.Esp2, 0, ArcanosEspacios.Esp1));
            lblExplicacion = Etiqueta("", Font, Paleta.Tinta, new Padding(0, 0, 0, ArcanosEspacios.Esp2));
            lblResultado.Visible = false;
            lblExplicacion.Visible = false;
            panel.Controls.Add(lblResultado);
            panel.Controls.Add(lblExplicacion);

            // "De dónde sale": fuente + archivo, y botón para abrir la documentación.
            var fuente = p.Fuente.Length > 0 ? p.Fuente : "Sin fuente guardada";
            lblFuente = Etiqueta("De dónde sale:  " + fuente + "   ·   " + p.Archivo,
                Paleta.Fuente(ArcanosTipos.Secundario), Paleta.TintaTenue, new Padding(0, 2, 0, ArcanosEspacios.Esp2));
            lblFuente.Visible = false;
            panel.Controls.Add(lblFuente);
            btnDocumentacion = Boton(Enlaces.EsWeb(p.FuenteUrl) ? "Ver documentación  (D)" : "Buscar en la web  (D)", false);
            btnDocumentacion.Margin = new Padding(0, 0, 0, ArcanosEspacios.Esp2);
            btnDocumentacion.Click += delegate { AbrirDocumentacion(); };
            btnDocumentacion.Visible = false;
            panel.Controls.Add(btnDocumentacion);

            var fila = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true,
                Width = Ancho,
                MinimumSize = new Size(Ancho, 0),
                Margin = new Padding(0, ArcanosEspacios.Esp2, 0, 0),
                BackColor = Paleta.Fondo,
            };
            btnCerrar = Boton("Cerrar  (Esc)", false);
            btnCerrar.Click += delegate { Close(); };
            btnOtra = Boton("Otra pregunta", true);
            btnOtra.Click += delegate { QuiereOtra = true; Close(); };
            btnOtra.Visible = false;
            btnSaltar = Boton("Saltar", false);
            btnSaltar.Click += delegate { Close(); };
            btnNoSe = Boton("No sé  (0)", false);
            btnNoSe.Click += delegate { Responder(-1); };
            fila.Controls.Add(btnCerrar);
            fila.Controls.Add(btnOtra);
            fila.Controls.Add(btnSaltar);
            fila.Controls.Add(btnNoSe);
            panel.Controls.Add(fila);

            Controls.Add(panel);
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;

            KeyDown += AlPresionarTecla;
            FormClosed += delegate { if (!respondida) Avisar(Resultado.Saltada); };
        }

        /// <summary>Centra la ventana en la pantalla donde está el mouse.</summary>
        public void Ubicar()
        {
            var area = Screen.FromPoint(Cursor.Position).WorkingArea;
            Location = new Point(area.Left + (area.Width - Width) / 2, area.Top + (area.Height - Height) / 3);
        }

        void AlPresionarTecla(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) { Close(); e.Handled = true; return; }
            if (respondida)
            {
                if (e.KeyCode == Keys.Enter) { Close(); e.Handled = true; }
                if (e.KeyCode == Keys.N) { QuiereOtra = true; Close(); e.Handled = true; }
                if (e.KeyCode == Keys.D) { AbrirDocumentacion(); e.Handled = true; }
                return;
            }
            if (e.KeyCode == Keys.D0 || e.KeyCode == Keys.NumPad0)
            {
                Responder(-1);
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }
            int indice = -1;
            if (e.KeyCode >= Keys.D1 && e.KeyCode <= Keys.D6) indice = e.KeyCode - Keys.D1;
            else if (e.KeyCode >= Keys.NumPad1 && e.KeyCode <= Keys.NumPad6) indice = e.KeyCode - Keys.NumPad1;
            else if (e.KeyCode >= Keys.A && e.KeyCode <= Keys.F) indice = e.KeyCode - Keys.A;
            if (indice >= 0 && indice < botones.Count)
            {
                Responder(indice);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        /// <summary>Responde con la opción elegida; -1 = "No sé".</summary>
        void Responder(int indice)
        {
            if (respondida) return;
            respondida = true;
            bool noSe = indice < 0;
            bool bien = indice == pregunta.Correcta;
            for (int i = 0; i < botones.Count; i++)
            {
                var b = botones[i];
                b.Enabled = false;
                b.Cursor = Cursors.Default;
                if (i == pregunta.Correcta)
                {
                    b.BackColor = Paleta.Primario;
                    b.ForeColor = Paleta.SobrePrimario;
                    b.FlatAppearance.BorderColor = Paleta.Primario;
                }
                else if (i == indice)
                {
                    b.BackColor = Paleta.ContenedorError;
                    b.ForeColor = Paleta.SobreContenedorError;
                    b.FlatAppearance.BorderColor = Paleta.Error;
                }
                // Botones deshabilitados: Windows los pinta en gris; los repintamos con sus colores.
                b.Paint += PintarBotonFijo;
                b.Invalidate();
            }
            lblResultado.Text = noSe ? "No pasa nada: la respuesta es la " + (pregunta.Correcta + 1) + ". Volverá pronto."
                : bien ? "✓  ¡Correcto!" : "✗  No era esa. La correcta: " + (pregunta.Correcta + 1) + ".";
            lblResultado.ForeColor = noSe ? Paleta.AcentoTexto : bien ? Paleta.Exito : Paleta.Error;
            lblResultado.Visible = true;
            if (pregunta.Explicacion.Length > 0)
            {
                lblExplicacion.Text = pregunta.Explicacion;
                lblExplicacion.Visible = true;
            }
            lblFuente.Visible = true;
            btnDocumentacion.Visible = true;
            btnSaltar.Visible = false;
            btnNoSe.Visible = false;
            btnOtra.Visible = true;
            btnCerrar.Text = "Cerrar  (Enter)";
            btnOtra.Focus();
            Avisar(noSe ? Resultado.NoSe : bien ? Resultado.Correcta : Resultado.Incorrecta);
        }

        void AbrirDocumentacion()
        {
            // Abre el navegador predeterminado. La ventana queda arriba (TopMost): la bajamos para que se vea la página.
            try
            {
                Process.Start(new ProcessStartInfo(Enlaces.Para(pregunta)) { UseShellExecute = true });
                TopMost = false;
            }
            catch (Exception)
            {
                lblFuente.Text = "No se pudo abrir el navegador. Enlace: " + Enlaces.Para(pregunta);
            }
        }

        void PintarBotonFijo(object sender, PaintEventArgs e)
        {
            var b = (Button)sender;
            using (var fondo = new SolidBrush(b.BackColor))
            using (var borde = new Pen(b.FlatAppearance.BorderColor))
            {
                e.Graphics.FillRectangle(fondo, b.ClientRectangle);
                e.Graphics.DrawRectangle(borde, 0, 0, b.Width - 1, b.Height - 1);
            }
            var rect = new Rectangle(b.Padding.Left, 0, b.Width - b.Padding.Horizontal, b.Height);
            TextRenderer.DrawText(e.Graphics, b.Text, b.Font, rect, b.ForeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }

        void Avisar(Resultado r)
        {
            var h = Respondio;
            Respondio = null;
            if (h != null) h(r);
        }

        Label Etiqueta(string texto, Font fuente, Color color, Padding margen)
        {
            return new Label
            {
                Text = texto,
                Font = fuente,
                ForeColor = color,
                BackColor = Paleta.Fondo,
                AutoSize = true,
                MaximumSize = new Size(Ancho, 0),
                Margin = margen,
                UseMnemonic = false,
            };
        }

        Button Boton(string texto, bool principal)
        {
            var b = new Button
            {
                Text = texto,
                AutoSize = true,
                FlatStyle = FlatStyle.Flat,
                Font = Paleta.Fuente(ArcanosTipos.Etiqueta),
                BackColor = principal ? Paleta.Primario : Paleta.Fondo,
                ForeColor = principal ? Paleta.SobrePrimario : Paleta.AcentoTexto,
                Padding = new Padding(ArcanosEspacios.Esp2, 4, ArcanosEspacios.Esp2, 4),
                Margin = new Padding(ArcanosEspacios.Esp2, 0, 0, 0),
                Cursor = Cursors.Hand,
            };
            b.FlatAppearance.BorderColor = principal ? Paleta.Primario : Paleta.BordeControl;
            return b;
        }
    }

    /// <summary>Colores de Arcanos UI según el tema de Windows (claro u oscuro) y letras con respaldo.</summary>
    static class Paleta
    {
        public static readonly bool Oscuro = WindowsOscuro();
        public static readonly Color Fondo = Oscuro ? ArcanosColores.Oscuro.Fondo : ArcanosColores.Claro.Fondo;
        public static readonly Color Superficie = Oscuro ? ArcanosColores.Oscuro.Superficie : ArcanosColores.Claro.Superficie;
        public static readonly Color SuperficieAlta = Oscuro ? ArcanosColores.Oscuro.SuperficieAlta : ArcanosColores.Claro.SuperficieAlta;
        public static readonly Color BordeControl = Oscuro ? ArcanosColores.Oscuro.BordeControl : ArcanosColores.Claro.BordeControl;
        public static readonly Color Tinta = Oscuro ? ArcanosColores.Oscuro.Tinta : ArcanosColores.Claro.Tinta;
        public static readonly Color TintaTenue = Oscuro ? ArcanosColores.Oscuro.TintaTenue : ArcanosColores.Claro.TintaTenue;
        public static readonly Color Primario = Oscuro ? ArcanosColores.Oscuro.Primario : ArcanosColores.Claro.Primario;
        public static readonly Color SobrePrimario = Oscuro ? ArcanosColores.Oscuro.SobrePrimario : ArcanosColores.Claro.SobrePrimario;
        public static readonly Color AcentoTexto = Oscuro ? ArcanosColores.Oscuro.AcentoTexto : ArcanosColores.Claro.AcentoTexto;
        public static readonly Color ContenedorAcento = Oscuro ? ArcanosColores.Oscuro.ContenedorAcento : ArcanosColores.Claro.ContenedorAcento;
        public static readonly Color SobreContenedorAcento = Oscuro ? ArcanosColores.Oscuro.SobreContenedorAcento : ArcanosColores.Claro.SobreContenedorAcento;
        public static readonly Color ContenedorError = Oscuro ? ArcanosColores.Oscuro.ContenedorError : ArcanosColores.Claro.ContenedorError;
        public static readonly Color SobreContenedorError = Oscuro ? ArcanosColores.Oscuro.SobreContenedorError : ArcanosColores.Claro.SobreContenedorError;
        public static readonly Color Error = Oscuro ? ArcanosColores.Oscuro.Error : ArcanosColores.Claro.Error;
        public static readonly Color Exito = Oscuro ? ArcanosColores.Oscuro.Exito : ArcanosColores.Claro.Exito;

        /// <summary>La letra del estilo; si su familia no está instalada (Windows 10 sin Segoe UI Variable), Segoe UI.</summary>
        public static Font Fuente(ArcanosEstilo estilo)
        {
            var familia = Instalada(estilo.Familia) ? estilo.Familia : "Segoe UI";
            return new Font(familia, estilo.TamanoPt, estilo.Negrita ? FontStyle.Bold : FontStyle.Regular);
        }

        static bool Instalada(string familia)
        {
            try { using (new FontFamily(familia)) return true; }
            catch (ArgumentException) { return false; }
        }

        static bool WindowsOscuro()
        {
            try
            {
                using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    var v = k == null ? null : k.GetValue("AppsUseLightTheme");
                    return v is int && (int)v == 0;
                }
            }
            catch (Exception) { return false; }
        }
    }
}
