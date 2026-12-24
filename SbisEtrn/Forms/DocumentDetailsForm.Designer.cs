namespace SbisEtrn.Forms
{
    partial class DocumentDetailsForm
    {
        private System.ComponentModel.IContainer components = null;

        private RoundedPanel card;
        private System.Windows.Forms.PropertyGrid propertyGrid;
        private UiButton btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.card = new RoundedPanel();
            this.propertyGrid = new System.Windows.Forms.PropertyGrid();
            this.btnClose = new UiButton();
            this.card.SuspendLayout();
            this.SuspendLayout();

            // Карточка с таблицей свойств
            this.card.Anchor = System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            this.card.BorderColor = UiTheme.Border;
            this.card.BorderThickness = 1;
            this.card.CornerRadius = 14;
            this.card.FillColor = UiTheme.Card;
            this.card.Location = new System.Drawing.Point(16, 16);
            this.card.Name = "card";
            this.card.Padding = new System.Windows.Forms.Padding(8);
            this.card.Size = new System.Drawing.Size(672, 480);
            this.card.TabIndex = 0;

            // propertyGrid
            this.propertyGrid.BackColor = UiTheme.Card;
            this.propertyGrid.CategorySplitterColor = UiTheme.Border;
            this.propertyGrid.CommandsActiveLinkColor = UiTheme.Primary;
            this.propertyGrid.CommandsBackColor = UiTheme.Card;
            this.propertyGrid.CommandsDisabledLinkColor = UiTheme.TextMuted;
            this.propertyGrid.CommandsForeColor = UiTheme.Text;
            this.propertyGrid.DisabledItemForeColor = UiTheme.TextSecondary;
            this.propertyGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.propertyGrid.Font = UiTheme.BodyFont;
            this.propertyGrid.ForeColor = UiTheme.Text;
            this.propertyGrid.HelpBackColor = UiTheme.CardAlt;
            this.propertyGrid.HelpForeColor = UiTheme.TextSecondary;
            this.propertyGrid.HelpVisible = false;
            this.propertyGrid.LineColor = UiTheme.Border;
            this.propertyGrid.Name = "propertyGrid";
            this.propertyGrid.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.propertyGrid.SelectedItemWithFocusBackColor = UiTheme.RowSelected;
            this.propertyGrid.SelectedItemWithFocusForeColor = UiTheme.Text;
            this.propertyGrid.Size = new System.Drawing.Size(656, 464);
            this.propertyGrid.TabIndex = 0;
            this.propertyGrid.ToolbarVisible = false;
            this.propertyGrid.ViewBackColor = UiTheme.Card;
            this.propertyGrid.ViewBorderColor = UiTheme.Card;
            this.propertyGrid.ViewForeColor = UiTheme.Text;

            this.card.Controls.Add(this.propertyGrid);

            // btnClose — secondary
            this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right;
            this.btnClose.Kind = UiButtonKind.Secondary;
            this.btnClose.Location = new System.Drawing.Point(584, 510);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(104, 34);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Закрыть";
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.OK;

            // DocumentDetailsForm
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = UiTheme.Window;
            this.ClientSize = new System.Drawing.Size(704, 560);
            this.Controls.Add(this.card);
            this.Controls.Add(this.btnClose);
            this.Font = UiTheme.BodyFont;
            this.ForeColor = UiTheme.Text;
            this.MinimumSize = new System.Drawing.Size(520, 420);
            this.Name = "DocumentDetailsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Детали накладной";
            this.card.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
