namespace SbisEtrn.Forms
{
    partial class DocumentDetailsForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.PropertyGrid propertyGrid;
        private System.Windows.Forms.Button btnClose;

        // Палитра в стиле СБИС
        private static readonly System.Drawing.Color SbisBackground = System.Drawing.Color.FromArgb(245, 247, 250);
        private static readonly System.Drawing.Color SbisSurface = System.Drawing.Color.White;
        private static readonly System.Drawing.Color SbisPrimary = System.Drawing.Color.FromArgb(43, 121, 233);
        private static readonly System.Drawing.Color SbisPrimaryHover = System.Drawing.Color.FromArgb(30, 105, 214);
        private static readonly System.Drawing.Color SbisBorder = System.Drawing.Color.FromArgb(224, 228, 235);
        private static readonly System.Drawing.Color SbisTextPrimary = System.Drawing.Color.FromArgb(31, 35, 40);
        private static readonly System.Drawing.Color SbisTextMuted = System.Drawing.Color.FromArgb(110, 118, 129);

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.propertyGrid = new System.Windows.Forms.PropertyGrid();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // propertyGrid
            this.propertyGrid.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            this.propertyGrid.Location = new System.Drawing.Point(16, 16);
            this.propertyGrid.Name = "propertyGrid";
            this.propertyGrid.Size = new System.Drawing.Size(652, 472);
            this.propertyGrid.PropertySort =
                System.Windows.Forms.PropertySort.Categorized;
            this.propertyGrid.ToolbarVisible = false;
            this.propertyGrid.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.propertyGrid.BackColor = SbisSurface;
            this.propertyGrid.ViewBackColor = SbisSurface;
            this.propertyGrid.ViewForeColor = SbisTextPrimary;
            this.propertyGrid.HelpBackColor = SbisBackground;
            this.propertyGrid.HelpForeColor = SbisTextMuted;
            this.propertyGrid.LineColor = SbisBorder;
            this.propertyGrid.CategorySplitterColor = SbisBorder;
            this.propertyGrid.CommandsBackColor = SbisSurface;
            this.propertyGrid.CommandsForeColor = SbisTextPrimary;

            // btnClose — secondary
            this.btnClose.Anchor =
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right;
            this.btnClose.Location = new System.Drawing.Point(572, 496);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(96, 30);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "Закрыть";
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnClose.BackColor = SbisSurface;
            this.btnClose.ForeColor = SbisTextPrimary;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.FlatAppearance.BorderSize = 1;
            this.btnClose.FlatAppearance.BorderColor = SbisBorder;
            this.btnClose.FlatAppearance.MouseOverBackColor = SbisBackground;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;

            // DocumentDetailsForm
            this.ClientSize = new System.Drawing.Size(684, 542);
            this.Controls.Add(this.propertyGrid);
            this.Controls.Add(this.btnClose);
            this.BackColor = SbisBackground;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(500, 400);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Детали накладной";

            this.ResumeLayout(false);
        }
    }
}