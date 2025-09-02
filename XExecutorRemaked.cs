using CefSharp;
using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using ByteForge;

namespace MyExecutor
{
    public partial class XExecutorRemaked : Form
    {
        public XExecutorRemaked()
        {
            InitializeComponent();
        }

        private bool mouseDown;
        private Point lastLocation;
       

        private void Startup()
        {
            chromiumWebBrowser1.Load(System.Windows.Forms.Application.StartupPath + "\\bin\\MonacoWithTabs\\monaco.html");
            try
            {
                string Exe = System.Reflection.Assembly.GetExecutingAssembly().Location;
                string dir = Path.GetDirectoryName(Exe);
                var files = Directory.GetFiles(dir);
                string Executorn = Path.GetFileName(Exe);
                foreach (string file in files)
                {
                    string filename = Path.GetFileName(file);
                    if (filename.Equals(Executorn, StringComparison.OrdinalIgnoreCase))
                        continue;
                    try
                    {
                        File.SetAttributes(file, File.GetAttributes(file) | FileAttributes.Hidden);
                    }
                    catch { MessageBox.Show("Error on File configuration"); }
                }
            }
            catch { MessageBox.Show("Error on fetching files"); }
        }



        private void Minimize()
        {
            this.WindowState = FormWindowState.Minimized;
        }
        private void Exit()
        {
            System.Windows.Forms.Application.Exit();
        }

        public enum LogType
        {
            INFO,
            ERROR,
            Warning,
            Success
        }

        public static class ConsoleLogger
        {
            public static Color GetLogColor(LogType type)
            {
                if (type == LogType.INFO)
                    return Color.White;
                if (type == LogType.ERROR)
                    return Color.Red;
                if (type == LogType.Warning)
                    return Color.Yellow;
                if (type == LogType.Success)
                    return Color.Green;

                return Color.White;
            }
        }

        private void LogToConsole(string message, LogType type)
        {
            string timestamp = DateTime.Now.ToString("HH:mm");
            Color logColor = ConsoleLogger.GetLogColor(type);

            consoleBox.SelectionStart = consoleBox.TextLength;
            consoleBox.SelectionLength = 0;


            consoleBox.SelectionColor = logColor;
            consoleBox.AppendText($"[ {type} ]");


            consoleBox.SelectionColor = Color.White;
            consoleBox.AppendText($" [{timestamp}] ");


            consoleBox.SelectionColor = logColor;
            consoleBox.AppendText($"{message}\n");

            consoleBox.ScrollToCaret();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Startup();
        }

        private void webView21_Click(object sender, EventArgs e)
        {

        }

        private void drag_DragEnter(object sender, DragEventArgs e)
        {

        }

        private void drag_MouseDown(object sender, MouseEventArgs e)
        {
            mouseDown = true;
            lastLocation = e.Location;
        }

        private void drag_MouseUp(object sender, MouseEventArgs e)
        {
            mouseDown = false;
        }

        private void drag_MouseMove(object sender, MouseEventArgs e)
        {
            if (mouseDown)
            {
                this.Location = new Point(
                    (this.Location.X - lastLocation.X) + e.X,
                    (this.Location.Y - lastLocation.Y) + e.Y);
                this.Update();
            }
        }

        private void drag_Paint(object sender, PaintEventArgs e)
        {

        }

        private void X_Click(object sender, EventArgs e)
        {

        }

        private async void guna2Button1_Click(object sender, EventArgs e)
        {

            
        }

        private async void Import_ClickAsync(object sender, EventArgs e)
        {
            
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            
        }

        private void Attach_Click(object sender, EventArgs e)
        {
            Internal.Inject();
        }

        private void Execute_Click(object sender, EventArgs e)
        {
            
        }

        private void consoleBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void Minimize_Click(object sender, EventArgs e)
        {

        }

        private void RunCode_Click(object sender, EventArgs e)
        {
            string Script = chromiumWebBrowser1.EvaluateScriptAsync("getEditorText()").Result.Result.ToString();    
            Internal.Execute(Script);
        }

        private void MinimizeTheApp_Click(object sender, EventArgs e)
        {
            Minimize();
        }

        private void ExitApp_Click(object sender, EventArgs e)
        {
            Exit();
        }

        private void chromiumWebBrowser1_LoadingStateChanged(object sender, LoadingStateChangedEventArgs e)
        {

        }
    }
}
