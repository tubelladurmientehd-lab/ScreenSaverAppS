using System;
using System.Drawing;
using System.Drawing.Drawing2D; // Necesario para degradados y pinceles avanzados
using System.Windows.Forms;

namespace ScreenSaverApp
{
    public class Form1 : Form
    {
        private System.Windows.Forms.Timer t;
        private float x, y; // Usamos float para movimiento más suave si quisiéramos
        private float vx = 6, vy = 5; // Un poco más rápido
        private Color currentColor = Color.Cyan; // Color inicial neón
        private readonly Random random = new Random();
        private const int BallSize = 80; // Bola un poco más grande

        private Point mouseLocation;

        public Form1()
        {
            InitializeComponent();

            // Posición inicial aleatoria segura
            x = random.Next(BallSize, Screen.PrimaryScreen.Bounds.Width - BallSize);
            y = random.Next(BallSize, Screen.PrimaryScreen.Bounds.Height - BallSize);
        }

        private void InitializeComponent()
        {
            // --- Configuración Inmersiva ---
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            BackColor = Color.Black; // Fondo negro puro (ahorra batería en OLED)
            DoubleBuffered = true;   // Vital para animación fluida
            TopMost = true;          // Se mantiene encima de todo
            Cursor.Hide();           // Ocultar el cursor del mouse

            // --- Eventos de Salida ---
            KeyDown += (s, e) => ExitScreenSaver();
            MouseClick += (s, e) => ExitScreenSaver();

            this.Load += (s, e) => {
                mouseLocation = Cursor.Position;
            };

            MouseMove += (s, e) =>
            {
                // Tolerancia de movimiento (sensibilidad)
                if (Math.Abs(Cursor.Position.X - mouseLocation.X) > 20 ||
                    Math.Abs(Cursor.Position.Y - mouseLocation.Y) > 20)
                {
                    ExitScreenSaver();
                }
            };

            // --- Timer de Animación ---
            t = new System.Windows.Forms.Timer { Interval = 16 }; // ~60 FPS
            t.Tick += Timer_Tick;
            t.Start();
        }

        private void ExitScreenSaver()
        {
            Cursor.Show(); // Restaurar cursor
            Close();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            // 1. Mover
            x += vx;
            y += vy;
            bool bounced = false;

            // 2. Rebotes (Lógica mejorada para bordes exactos)
            if (x < 0)
            {
                vx = Math.Abs(vx);
                x = 0;
                bounced = true;
            }
            else if (x > ClientSize.Width - BallSize)
            {
                vx = -Math.Abs(vx);
                x = ClientSize.Width - BallSize;
                bounced = true;
            }

            if (y < 0)
            {
                vy = Math.Abs(vy);
                y = 0;
                bounced = true;
            }
            else if (y > ClientSize.Height - BallSize)
            {
                vy = -Math.Abs(vy);
                y = ClientSize.Height - BallSize;
                bounced = true;
            }

            // 3. Cambio de color al rebotar
            if (bounced) ChangeBallColor();

            // 4. Repintar
            Invalidate();
        }

        private void ChangeBallColor()
        {
            // Generar solo colores brillantes (Pastel / Neón)
            // Truco: Asegurar que al menos dos componentes sean altos (>150)
            int r = random.Next(50, 256);
            int g = random.Next(50, 256);
            int b = random.Next(50, 256);

            // "Aclarar" el color si salió muy oscuro
            if (r < 100 && g < 100 && b < 100)
            {
                r = 255; g = 100; // Forzar rojo/naranja si falla
            }

            currentColor = Color.FromArgb(r, g, b);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.HighQuality; // Bordes suaves perfectos

            RectangleF rect = new RectangleF(x, y, BallSize, BallSize);

            // --- DIBUJAR ESFERA 3D ---

            // 1. Cuerpo principal con degradado sutil
            using (PathGradientBrush brush = new PathGradientBrush(GetCirclePath(x, y, BallSize)))
            {
                brush.CenterColor = Color.White; // Centro brillante
                brush.CenterPoint = new PointF(x + BallSize / 3, y + BallSize / 3); // Foco de luz desplazado
                brush.SurroundColors = new Color[] { currentColor }; // Color real en los bordes
                g.FillEllipse(brush, rect);
            }

            // 2. Brillo especular (Reflejo blanco puro arriba a la izquierda)
            // Esto le da el aspecto de "cristal" o "plástico pulido"
            int shineSize = BallSize / 4;
            using (SolidBrush shineBrush = new SolidBrush(Color.FromArgb(180, 255, 255, 255))) // Blanco semi-transparente
            {
                g.FillEllipse(shineBrush, x + (BallSize / 5), y + (BallSize / 5), shineSize, shineSize / 1.5f);
            }

            // 3. Borde sutil para definir la bola contra el negro
            using (Pen pen = new Pen(Color.FromArgb(100, currentColor), 2))
            {
                g.DrawEllipse(pen, x, y, BallSize, BallSize);
            }
        }

        // Helper para crear el camino del círculo (necesario para PathGradientBrush)
        private GraphicsPath GetCirclePath(float x, float y, float size)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(x, y, size, size);
            return path;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            t?.Stop();
            t?.Dispose();
            base.OnFormClosing(e);
        }
    }
}