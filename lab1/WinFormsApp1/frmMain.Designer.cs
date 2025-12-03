namespace Федин_Учет
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvMaterials = new DataGridView();
            txtSearch = new TextBox();
            cmbFilterSupplier = new ComboBox();
            lblUser = new Label();
            btnLogout = new Button();
            label1 = new Label();
            label2 = new Label();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnCalculate = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvMaterials).BeginInit();
            SuspendLayout();
            // 
            // dgvMaterials
            // 
            dgvMaterials.AllowUserToAddRows = false;
            dgvMaterials.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMaterials.Location = new Point(20, 130);
            dgvMaterials.Name = "dgvMaterials";
            dgvMaterials.ReadOnly = true;
            dgvMaterials.Size = new Size(1250, 550);
            dgvMaterials.TabIndex = 10;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(20, 80);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Поиск по названию или поставщику...";
            txtSearch.Size = new Size(300, 23);
            txtSearch.TabIndex = 8;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // cmbFilterSupplier
            // 
            cmbFilterSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilterSupplier.Location = new Point(480, 80);
            cmbFilterSupplier.Name = "cmbFilterSupplier";
            cmbFilterSupplier.Size = new Size(250, 23);
            cmbFilterSupplier.TabIndex = 6;
            cmbFilterSupplier.SelectedIndexChanged += cmbFilterSupplier_SelectedIndexChanged;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 10F);
            lblUser.Location = new Point(20, 700);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(0, 19);
            lblUser.TabIndex = 5;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.IndianRed;
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(1170, 739);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(100, 40);
            btnLogout.TabIndex = 4;
            btnLogout.Text = "Выйти";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label1.Location = new Point(20, 20);
            label1.Name = "label1";
            label1.Size = new Size(337, 30);
            label1.TabIndex = 9;
            label1.Text = "Список материалов на складе";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(340, 85);
            label2.Name = "label2";
            label2.Size = new Size(138, 15);
            label2.TabIndex = 7;
            label2.Text = "Фильтр по поставщику:";
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.MediumSeaGreen;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(20, 739);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 45);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.Orange;
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(146, 739);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(120, 45);
            btnEdit.TabIndex = 2;
            btnEdit.Text = "Редактировать";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Crimson;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(272, 739);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 45);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(0, 0);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(75, 23);
            btnCalculate.TabIndex = 0;
            // 
            // frmMain
            // 
            ClientSize = new Size(1300, 796);
            Controls.Add(btnCalculate);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(btnLogout);
            Controls.Add(lblUser);
            Controls.Add(cmbFilterSupplier);
            Controls.Add(label2);
            Controls.Add(txtSearch);
            Controls.Add(label1);
            Controls.Add(dgvMaterials);
            Name = "frmMain";
            Load += frmMain_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMaterials).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvMaterials;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbFilterSupplier;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;

        // Кнопки
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnCalculate;
    }
}