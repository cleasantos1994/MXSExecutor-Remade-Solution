namespace MXSExecutor_Remade
{
    partial class Main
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.guna2ResizeForm1 = new Guna.UI2.WinForms.Guna2ResizeForm(this.components);
            this.guna2ShadowForm1 = new Guna.UI2.WinForms.Guna2ShadowForm(this.components);
            this.webView21 = new Microsoft.Web.WebView2.WinForms.WebView2();
            this.Run = new Guna.UI.WinForms.GunaAdvenceButton();
            this.Attach = new Guna.UI.WinForms.GunaAdvenceButton();
            this.Kill = new Guna.UI.WinForms.GunaAdvenceButton();
            ((System.ComponentModel.ISupportInitialize)(this.webView21)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2BorderlessForm1
            // 
            this.guna2BorderlessForm1.AnimateWindow = true;
            this.guna2BorderlessForm1.AnimationType = Guna.UI2.WinForms.Guna2BorderlessForm.AnimateWindowType.AW_CENTER;
            this.guna2BorderlessForm1.BorderRadius = 25;
            this.guna2BorderlessForm1.ContainerControl = this;
            this.guna2BorderlessForm1.DockIndicatorColor = System.Drawing.Color.SpringGreen;
            this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // guna2ResizeForm1
            // 
            this.guna2ResizeForm1.TargetForm = this;
            // 
            // guna2ShadowForm1
            // 
            this.guna2ShadowForm1.TargetForm = this;
            // 
            // webView21
            // 
            this.webView21.AllowExternalDrop = true;
            this.webView21.CreationProperties = null;
            this.webView21.DefaultBackgroundColor = System.Drawing.Color.White;
            this.webView21.Location = new System.Drawing.Point(290, 12);
            this.webView21.Name = "webView21";
            this.webView21.Size = new System.Drawing.Size(440, 202);
            this.webView21.TabIndex = 0;
            this.webView21.ZoomFactor = 1D;
            // 
            // Run
            // 
            this.Run.AnimationHoverSpeed = 0.07F;
            this.Run.AnimationSpeed = 0.03F;
            this.Run.BaseColor = System.Drawing.Color.Navy;
            this.Run.BorderColor = System.Drawing.Color.Indigo;
            this.Run.BorderSize = 3;
            this.Run.CheckedBaseColor = System.Drawing.Color.Gray;
            this.Run.CheckedBorderColor = System.Drawing.Color.Black;
            this.Run.CheckedForeColor = System.Drawing.Color.PaleTurquoise;
            this.Run.CheckedImage = ((System.Drawing.Image)(resources.GetObject("Run.CheckedImage")));
            this.Run.CheckedLineColor = System.Drawing.Color.DimGray;
            this.Run.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Run.ForeColor = System.Drawing.Color.White;
            this.Run.Image = ((System.Drawing.Image)(resources.GetObject("Run.Image")));
            this.Run.ImageSize = new System.Drawing.Size(25, 25);
            this.Run.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.Run.Location = new System.Drawing.Point(142, 12);
            this.Run.Name = "Run";
            this.Run.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.Run.OnHoverBorderColor = System.Drawing.Color.Black;
            this.Run.OnHoverForeColor = System.Drawing.Color.MediumTurquoise;
            this.Run.OnHoverImage = null;
            this.Run.OnHoverLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.Run.OnPressedColor = System.Drawing.Color.Black;
            this.Run.Size = new System.Drawing.Size(142, 34);
            this.Run.TabIndex = 1;
            this.Run.Text = "Execute";
            // 
            // Attach
            // 
            this.Attach.AnimationHoverSpeed = 0.07F;
            this.Attach.AnimationSpeed = 0.03F;
            this.Attach.BaseColor = System.Drawing.Color.Navy;
            this.Attach.BorderColor = System.Drawing.Color.Indigo;
            this.Attach.BorderSize = 3;
            this.Attach.CheckedBaseColor = System.Drawing.Color.Gray;
            this.Attach.CheckedBorderColor = System.Drawing.Color.Black;
            this.Attach.CheckedForeColor = System.Drawing.Color.PaleTurquoise;
            this.Attach.CheckedImage = ((System.Drawing.Image)(resources.GetObject("Attach.CheckedImage")));
            this.Attach.CheckedLineColor = System.Drawing.Color.DimGray;
            this.Attach.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Attach.ForeColor = System.Drawing.Color.White;
            this.Attach.Image = ((System.Drawing.Image)(resources.GetObject("Attach.Image")));
            this.Attach.ImageSize = new System.Drawing.Size(25, 25);
            this.Attach.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.Attach.Location = new System.Drawing.Point(142, 64);
            this.Attach.Name = "Attach";
            this.Attach.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.Attach.OnHoverBorderColor = System.Drawing.Color.Black;
            this.Attach.OnHoverForeColor = System.Drawing.Color.MediumTurquoise;
            this.Attach.OnHoverImage = null;
            this.Attach.OnHoverLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.Attach.OnPressedColor = System.Drawing.Color.Black;
            this.Attach.Size = new System.Drawing.Size(142, 34);
            this.Attach.TabIndex = 2;
            this.Attach.Text = "Attach";
            // 
            // Kill
            // 
            this.Kill.AnimationHoverSpeed = 0.07F;
            this.Kill.AnimationSpeed = 0.03F;
            this.Kill.BaseColor = System.Drawing.Color.Navy;
            this.Kill.BorderColor = System.Drawing.Color.Indigo;
            this.Kill.BorderSize = 3;
            this.Kill.CheckedBaseColor = System.Drawing.Color.Gray;
            this.Kill.CheckedBorderColor = System.Drawing.Color.Black;
            this.Kill.CheckedForeColor = System.Drawing.Color.Crimson;
            this.Kill.CheckedImage = ((System.Drawing.Image)(resources.GetObject("Kill.CheckedImage")));
            this.Kill.CheckedLineColor = System.Drawing.Color.DimGray;
            this.Kill.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Kill.ForeColor = System.Drawing.Color.DarkRed;
            this.Kill.Image = ((System.Drawing.Image)(resources.GetObject("Kill.Image")));
            this.Kill.ImageSize = new System.Drawing.Size(25, 25);
            this.Kill.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.Kill.Location = new System.Drawing.Point(142, 118);
            this.Kill.Name = "Kill";
            this.Kill.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.Kill.OnHoverBorderColor = System.Drawing.Color.Black;
            this.Kill.OnHoverForeColor = System.Drawing.Color.MediumTurquoise;
            this.Kill.OnHoverImage = null;
            this.Kill.OnHoverLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(58)))), ((int)(((byte)(170)))));
            this.Kill.OnPressedColor = System.Drawing.Color.Black;
            this.Kill.Size = new System.Drawing.Size(142, 34);
            this.Kill.TabIndex = 3;
            this.Kill.Text = "Kill Roblox";
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(742, 370);
            this.Controls.Add(this.Kill);
            this.Controls.Add(this.Attach);
            this.Controls.Add(this.Run);
            this.Controls.Add(this.webView21);
            this.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Main";
            ((System.ComponentModel.ISupportInitialize)(this.webView21)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private Guna.UI2.WinForms.Guna2ResizeForm guna2ResizeForm1;
        private Guna.UI2.WinForms.Guna2ShadowForm guna2ShadowForm1;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView21;
        private Guna.UI.WinForms.GunaAdvenceButton Kill;
        private Guna.UI.WinForms.GunaAdvenceButton Attach;
        private Guna.UI.WinForms.GunaAdvenceButton Run;
    }
}

