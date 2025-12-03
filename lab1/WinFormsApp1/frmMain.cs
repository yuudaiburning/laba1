using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Федин_Учет
{
    public partial class frmMain : Form
    {
        private DataTable dtMaterials = new DataTable();
        private DataTable dtSuppliers = new DataTable();
        private readonly string connStr = "Server=ADCLG1;Database=Федин;Integrated Security=True;TrustServerCertificate=True;";

        public frmMain()
        {
            InitializeComponent();
            this.Text = "Учёт материалов — Федин";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.White;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            lblUser.Text = $"Пользователь: {CurrentUser.FullName} ({CurrentUser.Role})";

            if (CurrentUser.Role == "Гость")
            {
                LoadMaterials();
                cmbFilterSupplier.Enabled = false;
                txtSearch.Enabled = false;
                btnAdd.Visible = btnEdit.Visible = btnDelete.Visible = btnCalculate.Visible = false;
                MessageBox.Show("Вы вошли как гость.\nДоступен только просмотр списка материалов.", "Режим гостя", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            LoadSuppliers();
            LoadMaterials();

            bool isAdmin = CurrentUser.Role == "Администратор";
            btnAdd.Visible = btnEdit.Visible = btnDelete.Visible = isAdmin;
            btnCalculate.Visible = true;
        }

        private void LoadSuppliers()
        {
            try
            {
                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    var da = new SqlDataAdapter("SELECT Наименование_поставщика FROM Поставщики ORDER BY Наименование_поставщика", conn);
                    dtSuppliers.Clear();
                    da.Fill(dtSuppliers);

                    var rowAll = dtSuppliers.NewRow();
                    rowAll["Наименование_поставщика"] = "Все поставщики";
                    dtSuppliers.Rows.InsertAt(rowAll, 0);

                    cmbFilterSupplier.DataSource = dtSuppliers;
                    cmbFilterSupplier.DisplayMember = "Наименование_поставщика";
                }
            }
            catch { }
        }

        private void LoadMaterials()
        {
            try
            {
                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string sql = @"
                        SELECT m.Наименование_материала, m.Тип_материала, m.Цена_единицы, m.Количество_на_складе,
                               m.Минимальное_количество, m.Количество_в_упаковке, m.Единица_измерения,
                               ISNULL(STUFF((SELECT ', ' + p.Наименование_поставщика
                                             FROM Связь_Материалы_Поставщики smp
                                             JOIN Поставщики p ON smp.Наименование_поставщика = p.Наименование_поставщика
                                             WHERE smp.Наименование_материала = m.Наименование_материала
                                             FOR XML PATH('')), 1, 2, ''), 'Нет поставщиков') AS Поставщики
                        FROM Материалы m";

                    var da = new SqlDataAdapter(sql, conn);
                    dtMaterials.Clear();
                    da.Fill(dtMaterials);

                    foreach (DataRow row in dtMaterials.Rows)
                    {
                        int onStock = Convert.ToInt32(row["Количество_на_складе"]);
                        int min = Convert.ToInt32(row["Минимальное_количество"]);
                        int pack = row["Количество_в_упаковке"] is DBNull ? 1 : Convert.ToInt32(row["Количество_в_упаковке"]);
                        decimal price = Convert.ToDecimal(row["Цена_единицы"]);

                        if (onStock < min)
                        {
                            int need = min - onStock;
                            int packs = (int)Math.Ceiling((double)need / pack);
                            int toBuy = packs * pack;
                            decimal cost = toBuy * price;
                            row["Наименование_материала"] += $" (докупить: {toBuy} {row["Единица_измерения"]}, {cost:F2} ₽)";
                        }
                    }

                    dgvMaterials.DataSource = dtMaterials;
                    dgvMaterials.Columns["Наименование_материала"].Width = 450;
                    dgvMaterials.Columns["Поставщики"].Width = 300;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) => ApplyFilters();
        private void cmbFilterSupplier_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilters();

        private void ApplyFilters()
        {
            if (dtMaterials.Rows.Count == 0) return;
            string filter = txtSearch.Text.Trim().ToLower();
            string supplier = cmbFilterSupplier.Text ?? "";

            var dv = dtMaterials.DefaultView;
            string rowFilter = !string.IsNullOrEmpty(filter)
                ? $"Наименование_материала LIKE '%{filter}%' OR Поставщики LIKE '%{filter}%'"
                : "";

            if (supplier != "Все поставщики" && !string.IsNullOrEmpty(supplier))
                rowFilter += string.IsNullOrEmpty(rowFilter) ? $"Поставщики LIKE '%{supplier}%'" : $" AND Поставщики LIKE '%{supplier}%'";

            dv.RowFilter = rowFilter;
            dgvMaterials.DataSource = dv;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            new frmLogin().Show();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var f = new frmMaterialEdit { IsNew = true };
            if (f.ShowDialog() == DialogResult.OK) LoadMaterials();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvMaterials.SelectedRows.Count == 0) return;
            string name = dgvMaterials.SelectedRows[0].Cells[0].Value.ToString().Split('(')[0].Trim();
            var f = new frmMaterialEdit(name) { IsNew = false };
            if (f.ShowDialog() == DialogResult.OK) LoadMaterials();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMaterials.SelectedRows.Count == 0) return;
            if (MessageBox.Show("Удалить материал навсегда?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            string name = dgvMaterials.SelectedRows[0].Cells[0].Value.ToString().Split('(')[0].Trim();
            try
            {
                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    var cmd = new SqlCommand("DELETE FROM Материалы WHERE Наименование_материала = @name", conn);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.ExecuteNonQuery();
                }
                LoadMaterials();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message);
            }
        }

    }
}