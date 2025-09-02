namespace MyExecutor
{
    partial class XExecutorRemaked
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.X = new Guna.UI2.WinForms.Guna2Button();
            this.ExecutorName = new System.Windows.Forms.Label();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.consoleBox = new System.Windows.Forms.RichTextBox();
            this.Attach = new Guna.UI2.WinForms.Guna2Button();
            this.drag = new Guna.UI2.WinForms.Guna2Panel();
            this.Label = new System.Windows.Forms.Label();
            this.RunCode = new Guna.UI2.WinForms.Guna2Button();
            this.chromiumWebBrowser1 = new CefSharp.WinForms.ChromiumWebBrowser();
            this.ExitApp = new Guna.UI2.WinForms.Guna2Button();
            this.MinimizeTheApp = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Panel2.SuspendLayout();
            this.drag.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2BorderlessForm1
            // 
            this.guna2BorderlessForm1.AnimateWindow = true;
            this.guna2BorderlessForm1.BorderRadius = 15;
            this.guna2BorderlessForm1.ContainerControl = this;
            this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm1.ResizeForm = false;
            this.guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // X
            // 
            this.X.Animated = true;
            this.X.BackColor = System.Drawing.Color.Transparent;
            this.X.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.X.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.X.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.X.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.X.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.X.ForeColor = System.Drawing.Color.White;
            this.X.Location = new System.Drawing.Point(778, 0);
            this.X.Name = "X";
            this.X.Size = new System.Drawing.Size(20, 18);
            this.X.TabIndex = 5;
            this.X.Text = "X";
            this.X.TextFormatNoPrefix = true;
            this.X.UseTransparentBackground = true;
            this.X.Click += new System.EventHandler(this.X_Click);
            // 
            // ExecutorName
            // 
            this.ExecutorName.ForeColor = System.Drawing.SystemColors.Control;
            this.ExecutorName.Location = new System.Drawing.Point(-3, 0);
            this.ExecutorName.Name = "ExecutorName";
            this.ExecutorName.Size = new System.Drawing.Size(136, 18);
            this.ExecutorName.TabIndex = 0;
            this.ExecutorName.Text = "XExecutor Plus (REMAKE)";
            this.ExecutorName.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.ExecutorName.UseMnemonic = false;
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.BackColor = System.Drawing.Color.DarkViolet;
            this.guna2Panel2.Controls.Add(this.consoleBox);
            this.guna2Panel2.Location = new System.Drawing.Point(1, 390);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Size = new System.Drawing.Size(798, 59);
            this.guna2Panel2.TabIndex = 1;
            // 
            // consoleBox
            // 
            this.consoleBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.consoleBox.BackColor = System.Drawing.SystemColors.MenuText;
            this.consoleBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.consoleBox.Font = new System.Drawing.Font("Nirmala UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.consoleBox.ForeColor = System.Drawing.Color.LawnGreen;
            this.consoleBox.Location = new System.Drawing.Point(4, 3);
            this.consoleBox.Name = "consoleBox";
            this.consoleBox.Size = new System.Drawing.Size(791, 53);
            this.consoleBox.TabIndex = 0;
            this.consoleBox.Text = "";
            this.consoleBox.TextChanged += new System.EventHandler(this.consoleBox_TextChanged);
            // 
            // Attach
            // 
            this.Attach.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.Attach.Animated = true;
            this.Attach.AutoRoundedCorners = true;
            this.Attach.BackColor = System.Drawing.Color.DarkViolet;
            this.Attach.BorderRadius = 12;
            this.Attach.BorderStyle = System.Drawing.Drawing2D.DashStyle.DashDot;
            this.Attach.DefaultAutoSize = true;
            this.Attach.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Attach.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Attach.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Attach.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Attach.FillColor = System.Drawing.Color.DarkViolet;
            this.Attach.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Attach.ForeColor = System.Drawing.Color.White;
            this.Attach.Location = new System.Drawing.Point(264, 357);
            this.Attach.Name = "Attach";
            this.Attach.Size = new System.Drawing.Size(65, 27);
            this.Attach.TabIndex = 4;
            this.Attach.Text = "Attach";
            this.Attach.Click += new System.EventHandler(this.Attach_Click);
            // 
            // drag
            // 
            this.drag.BackColor = System.Drawing.Color.Transparent;
            this.drag.Controls.Add(this.Label);
            this.drag.Location = new System.Drawing.Point(1, 0);
            this.drag.Name = "drag";
            this.drag.Size = new System.Drawing.Size(746, 28);
            this.drag.TabIndex = 5;
            this.drag.UseTransparentBackground = true;
            this.drag.DragEnter += new System.Windows.Forms.DragEventHandler(this.drag_DragEnter);
            this.drag.Paint += new System.Windows.Forms.PaintEventHandler(this.drag_Paint);
            this.drag.MouseDown += new System.Windows.Forms.MouseEventHandler(this.drag_MouseDown);
            this.drag.MouseMove += new System.Windows.Forms.MouseEventHandler(this.drag_MouseMove);
            this.drag.MouseUp += new System.Windows.Forms.MouseEventHandler(this.drag_MouseUp);
            // 
            // Label
            // 
            this.Label.AutoSize = true;
            this.Label.ForeColor = System.Drawing.SystemColors.Control;
            this.Label.Location = new System.Drawing.Point(1, 0);
            this.Label.Name = "Label";
            this.Label.Size = new System.Drawing.Size(105, 13);
            this.Label.TabIndex = 14;
            this.Label.Text = "XExecutor Remaked";
            // 
            // RunCode
            // 
            this.RunCode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.RunCode.Animated = true;
            this.RunCode.AutoRoundedCorners = true;
            this.RunCode.BackColor = System.Drawing.Color.DarkViolet;
            this.RunCode.BorderRadius = 12;
            this.RunCode.BorderStyle = System.Drawing.Drawing2D.DashStyle.DashDot;
            this.RunCode.DefaultAutoSize = true;
            this.RunCode.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.RunCode.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.RunCode.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.RunCode.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.RunCode.FillColor = System.Drawing.Color.DarkViolet;
            this.RunCode.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.RunCode.ForeColor = System.Drawing.Color.White;
            this.RunCode.Location = new System.Drawing.Point(152, 357);
            this.RunCode.Name = "RunCode";
            this.RunCode.Size = new System.Drawing.Size(83, 27);
            this.RunCode.TabIndex = 10;
            this.RunCode.Text = "Run Code";
            this.RunCode.Click += new System.EventHandler(this.RunCode_Click);
            // 
            // chromiumWebBrowser1
            // 
            this.chromiumWebBrowser1.ActivateBrowserOnCreation = false;
            this.chromiumWebBrowser1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.chromiumWebBrowser1.Location = new System.Drawing.Point(2, 34);
            this.chromiumWebBrowser1.Name = "chromiumWebBrowser1";
            this.chromiumWebBrowser1.Size = new System.Drawing.Size(796, 312);
            this.chromiumWebBrowser1.TabIndex = 11;
            this.chromiumWebBrowser1.LoadingStateChanged += new System.EventHandler<CefSharp.LoadingStateChangedEventArgs>(this.chromiumWebBrowser1_LoadingStateChanged);
            // 
            // ExitApp
            // 
            this.ExitApp.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.ExitApp.Animated = true;
            this.ExitApp.AutoRoundedCorners = true;
            this.ExitApp.BackColor = System.Drawing.Color.Transparent;
            this.ExitApp.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.ExitApp.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.ExitApp.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.ExitApp.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.ExitApp.FillColor = System.Drawing.Color.Indigo;
            this.ExitApp.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ExitApp.ForeColor = System.Drawing.Color.White;
            this.ExitApp.Location = new System.Drawing.Point(776, 0);
            this.ExitApp.Name = "ExitApp";
            this.ExitApp.Size = new System.Drawing.Size(20, 19);
            this.ExitApp.TabIndex = 12;
            this.ExitApp.Text = "X";
            this.ExitApp.TextFormatNoPrefix = true;
            this.ExitApp.UseTransparentBackground = true;
            this.ExitApp.Click += new System.EventHandler(this.ExitApp_Click);
            // 
            // MinimizeTheApp
            // 
            this.MinimizeTheApp.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.MinimizeTheApp.Animated = true;
            this.MinimizeTheApp.AutoRoundedCorners = true;
            this.MinimizeTheApp.BackColor = System.Drawing.Color.Transparent;
            this.MinimizeTheApp.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.MinimizeTheApp.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.MinimizeTheApp.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.MinimizeTheApp.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.MinimizeTheApp.FillColor = System.Drawing.Color.Indigo;
            this.MinimizeTheApp.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimizeTheApp.ForeColor = System.Drawing.Color.White;
            this.MinimizeTheApp.Location = new System.Drawing.Point(753, 0);
            this.MinimizeTheApp.Name = "MinimizeTheApp";
            this.MinimizeTheApp.Size = new System.Drawing.Size(20, 19);
            this.MinimizeTheApp.TabIndex = 13;
            this.MinimizeTheApp.Text = "-";
            this.MinimizeTheApp.TextFormatNoPrefix = true;
            this.MinimizeTheApp.UseTransparentBackground = true;
            this.MinimizeTheApp.Click += new System.EventHandler(this.MinimizeTheApp_Click);
            // 
            // XExecutorRemaked
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.MinimizeTheApp);
            this.Controls.Add(this.ExitApp);
            this.Controls.Add(this.chromiumWebBrowser1);
            this.Controls.Add(this.RunCode);
            this.Controls.Add(this.drag);
            this.Controls.Add(this.Attach);
            this.Controls.Add(this.guna2Panel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "XExecutorRemaked";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.guna2Panel2.ResumeLayout(false);
            this.drag.ResumeLayout(false);
            this.drag.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
       
        private System.Windows.Forms.RichTextBox consoleBox;
        private Guna.UI2.WinForms.Guna2Button Attach;

        private Guna.UI2.WinForms.Guna2Button X;
        private System.Windows.Forms.Label ExecutorName;
        private Guna.UI2.WinForms.Guna2Panel drag;
        private Guna.UI2.WinForms.Guna2Button RunCode;
        private CefSharp.WinForms.ChromiumWebBrowser chromiumWebBrowser1;
        private Guna.UI2.WinForms.Guna2Button ExitApp;
        private Guna.UI2.WinForms.Guna2Button MinimizeTheApp;
        private System.Windows.Forms.Label Label;
    }
}

