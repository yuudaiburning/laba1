namespace Федин_Учет
{
    partial class frmCalculation
    {
        private System.ComponentModel.IContainer components = null;
        private Label label1;
        private ComboBox cmbProduct;
        private DataGridView dgvCalc;
        private Label lblResult;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.label1 = new Label();
            this.cmbProduct = new ComboBox();
            this.dgvCalc = new DataGridView();
            this.lblResult = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvCalc)).BeginInit();
            this.SuspendLayout();

            this.label1.AutoSize = true;
            this.label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.label1.Location = new Point(20, 20);
            this.label1.Text = "Выберите тип продукции:";

            this.cmbProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbProduct.Font = new Font("Segoe UI", 12F);
            this.cmbProduct.Location = new Point(250, 15);
            this.cmbProduct.Size = new Size(400, 35);
            this.cmbProduct.SelectedIndexChanged += cmbProduct_SelectedIndexChanged;

            this.dgvCalc.Location = new Point(20, 70);
            this.dgvCalc.Size = new Size(940, 500);
            this.dgvCalc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCalc.ReadOnly = true;
            this.dgvCalc.AllowUserToAddRows = false;

            this.lblResult.AutoSize = true;
            this.lblResult.Location = new Point(20, 590);
            this.lblResult.ForeColor = Color.Navy;

            this.ClientSize = new Size(984, 661);
            this.Controls.Add(lblResult);
            this.Controls.Add(dgvCalc);
            this.Controls.Add(cmbProduct);
            this.Controls.Add(label1);
            this.Load += frmCalculation_Load;

            ((System.ComponentModel.ISupportInitialize)(this.dgvCalc)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
