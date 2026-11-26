namespace SbisEtrn.Forms
{
    partial class DocumentViewerForm
    {
        private System.ComponentModel.IContainer components = null;
        private Microsoft.Web.WebView2.WinForms.WebView2 _webView;
        private System.Windows.Forms.Panel _loadingPanel;
        private System.Windows.Forms.Label _lblLoading;
        private System.Windows.Forms.ProgressBar _progressBar;

        // Палитра в стиле СБИС
        private static readonly System.Drawing.Color SbisBackground = System.Drawing.Color.FromArgb(245, 247, 250);
        private static readonly System.Drawing.Color SbisSurface = System.Drawing.Color.White;
        private static readonly System.Drawing.Color SbisPrimary = System.Drawing.Color.FromArgb(43, 121, 233);
        private static readonly System.Drawing.Color SbisTextMuted = System.Drawing.Color.FromArgb(110, 118, 129);

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            //if (disposing && _webView != null)
            //    _webView.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this._webView = new Microsoft.Web.WebView2.WinForms.WebView2();
            this._loadingPanel = new System.Windows.Forms.Panel();
            this._lblLoading = new System.Windows.Forms.Label();
            this._progressBar = new System.Windows.Forms.ProgressBar();
            this._loadingPanel.SuspendLayout();
            this.SuspendLayout();

            // _webView
            this._webView.Dock = System.Windows.Forms.DockStyle.Fill;
            this._webView.Location = new System.Drawing.Point(0, 0);
            this._webView.Name = "_webView";
            this._webView.Size = new System.Drawing.Size(1000, 700);
            this._webView.TabIndex = 0;

            // _loadingPanel — поверх WebView2, пока идёт загрузка.
            this._loadingPanel.BackColor = SbisSurface;
            this._loadingPanel.Controls.Add(this._progressBar);
            this._loadingPanel.Controls.Add(this._lblLoading);
            this._loadingPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._loadingPanel.Location = new System.Drawing.Point(0, 0);
            this._loadingPanel.Name = "_loadingPanel";
            this._loadingPanel.Size = new System.Drawing.Size(1000, 700);
            this._loadingPanel.TabIndex = 1;

            // _lblLoading
            this._lblLoading.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblLoading.Font = new System.Drawing.Font("Segoe UI", 12F,
                System.Drawing.FontStyle.Regular);
            this._lblLoading.ForeColor = SbisTextMuted;
            this._lblLoading.Name = "_lblLoading";
            this._lblLoading.Size = new System.Drawing.Size(1000, 700);
            this._lblLoading.TabIndex = 0;
            this._lblLoading.Text = "Загрузка документа…";
            this._lblLoading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // _progressBar — тонкая полоска снизу экрана загрузки.
            this._progressBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._progressBar.Location = new System.Drawing.Point(0, 682);
            this._progressBar.MarqueeAnimationSpeed = 30;
            this._progressBar.Name = "_progressBar";
            this._progressBar.Size = new System.Drawing.Size(1000, 18);
            this._progressBar.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this._progressBar.TabIndex = 1;

            // DocumentViewerForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this._loadingPanel);
            this.Controls.Add(this._webView);
            this.BackColor = SbisBackground;
            this.MinimumSize = new System.Drawing.Size(600, 400);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Text = "Просмотр документа";
            this.Load += new System.EventHandler(this.DocumentViewerForm_Load);

            this._loadingPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}