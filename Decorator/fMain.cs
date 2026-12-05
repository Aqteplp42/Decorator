using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Decorator
{
    public partial class fMain : Form
    {

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool AllocConsole();

        private const int PixelsPerUnit = 20;
        private static bool _consoleReady;
        private Color _color = Color.SteelBlue;

        public fMain()
        {
            InitializeComponent();

            Load += frmMain_Load;
            btnColor.Click += btnColor_Click;
            Показати.Click += btnShow_Click;
            Очистити.Click += btnClear_Click;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            panColor.BackColor = _color;
            lbChain.Text = "Ланцюжок:";
            lbInfo.Text = "";
        }

        private static void EnsureConsole()
        {
            if (_consoleReady) return;

            AllocConsole();

            try
            {
                Console.OutputEncoding = Encoding.UTF8;
            }
            catch (Exception)
            {
            }

            var writer = new StreamWriter(Console.OpenStandardOutput(), new UTF8Encoding(false));
            writer.AutoFlush = true;
            Console.SetOut(writer);

            _consoleReady = true;
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            using (var dialog = new ColorDialog())
            {
                dialog.Color = _color;
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    _color = dialog.Color;
                    panColor.BackColor = _color;
                }
            }
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            Figure figure = new Triangle((int)nudBase.Value, (int)nudHeight.Value);
            string chain = "Triangle";

            if (chkConsole.Checked)
            {
                EnsureConsole();
                figure = new ConsoleDecorator(figure);
                chain += " → ConsoleDecorator";
            }
            if (chkVisual.Checked)
            {
                figure = new GraphicsDecorator(figure, _color, PixelsPerUnit);
                chain += " → GraphicsDecorator";
            }

            lbChain.Text = "Ланцюжок: " + chain;
            lbInfo.Text = figure.GetInfo();

            var bmp = new Bitmap(picCanvas.Width, picCanvas.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TranslateTransform(bmp.Width / 2f, bmp.Height / 2f);
                figure.Display(g);
            }

            if (picCanvas.Image != null) picCanvas.Image.Dispose();
            picCanvas.Image = bmp;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (picCanvas.Image != null)
            {
                picCanvas.Image.Dispose();
                picCanvas.Image = null;
            }
            lbChain.Text = "Ланцюжок:";
            lbInfo.Text = "";

            if (_consoleReady)
            {
                try { Console.Clear(); }
                catch (Exception) { }
            }
        }

        private void nudHeight_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
