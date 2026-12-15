namespace InventoryAndSalesManagementSystem
{
    partial class frmReceipt
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHolder = new Panel();
            this.txtPaper = new TextBox();
            this.pnlLine = new Panel();
            this.pnlFooter = new Panel();
            this.btnCopy = new Button();
            this.btnPrint = new Button();
            this.pnlSpacer = new Panel();
            this.btnClose = new Button();

            this.pnlHolder.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();

            // pnlHolder (the "paper" area; fills the window and scrolls)
            this.pnlHolder.AutoScroll = true;
            this.pnlHolder.Dock = DockStyle.Fill;
            this.pnlHolder.Name = "pnlHolder";
            this.pnlHolder.Padding = new Padding(20, 16, 20, 16);
            this.pnlHolder.Controls.Add(this.txtPaper);

            // txtPaper (the receipt text itself)
            this.txtPaper.BackColor = Color.White;
            this.txtPaper.BorderStyle = BorderStyle.FixedSingle;
            this.txtPaper.Dock = DockStyle.Fill;
            this.txtPaper.Font = new Font("Consolas", 9.5F);
            this.txtPaper.Multiline = true;
            this.txtPaper.Name = "txtPaper";
            this.txtPaper.ReadOnly = true;
            this.txtPaper.ScrollBars = ScrollBars.Both;
            this.txtPaper.TabStop = false;
            this.txtPaper.WordWrap = false;

            // pnlLine (thin divider above the footer)
            this.pnlLine.BackColor = Color.FromArgb(229, 231, 235);
            this.pnlLine.Dock = DockStyle.Bottom;
            this.pnlLine.Height = 1;
            this.pnlLine.Name = "pnlLine";

            // pnlFooter (action buttons)
            this.pnlFooter.BackColor = Color.White;
            this.pnlFooter.Dock = DockStyle.Bottom;
            this.pnlFooter.Height = 64;
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Padding = new Padding(16, 12, 16, 12);
            // Right-docked controls are laid out in reverse add order, so the add order below puts Close at the far right.
            this.pnlFooter.Controls.Add(this.btnCopy);
            this.pnlFooter.Controls.Add(this.btnPrint);
            this.pnlFooter.Controls.Add(this.pnlSpacer);
            this.pnlFooter.Controls.Add(this.btnClose);

            // btnCopy
            this.btnCopy.Dock = DockStyle.Left;
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new Size(100, 38);
            this.btnCopy.Text = "Copy text";

            // btnPrint
            this.btnPrint.BackColor = Color.FromArgb(15, 118, 110);
            this.btnPrint.Dock = DockStyle.Right;
            this.btnPrint.ForeColor = Color.White;
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new Size(120, 38);
            this.btnPrint.Text = "Print";

            // pnlSpacer
            this.pnlSpacer.Dock = DockStyle.Right;
            this.pnlSpacer.Name = "pnlSpacer";
            this.pnlSpacer.Width = 10;

            // btnClose
            this.btnClose.DialogResult = DialogResult.OK;
            this.btnClose.Dock = DockStyle.Right;
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new Size(100, 38);
            this.btnClose.Text = "Close";

            // frmReceipt
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.AcceptButton = this.btnClose;
            this.BackColor = Color.FromArgb(243, 246, 250);
            this.CancelButton = this.btnClose;
            this.ClientSize = new Size(460, 640);
            this.Font = new Font("Segoe UI", 9.5F);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmReceipt";
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Receipt";
            // Fill is added first so the docked footer is laid out before it.
            this.Controls.Add(this.pnlHolder);
            this.Controls.Add(this.pnlLine);
            this.Controls.Add(this.pnlFooter);

            this.pnlHolder.ResumeLayout(false);
            this.pnlHolder.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private Panel pnlHolder;
        private TextBox txtPaper;
        private Panel pnlLine;
        private Panel pnlFooter;
        private Button btnCopy;
        private Button btnPrint;
        private Panel pnlSpacer;
        private Button btnClose;
    }
}
