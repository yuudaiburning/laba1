using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Федин_Учет
{
    public partial class frmMaterialEdit : Form
    {
        private string _materialName = "";
        public bool IsNew { get; set; } = true;

        private readonly string connStr =
            "Server=ADCLG1;Database=Федин;Integrated Security=True;TrustServerCertificate=True;";

        public frmMaterialEdit(string materialName = "")
        {
            InitializeComponent();
            _materialName = materialName;
        }

        private void frmMaterialEdit_Load(object sender, EventArgs e)
        {
            LoadMaterialTypes();
            LoadProductTypes();
            LoadSuppliers();

            if (!IsNew)
                LoadMaterialData();
        }

        // =======================
        //  ЗАГРУЗКА ТИПОВ ИЗ БД
        // =======================
        private void LoadMaterialTypes()
        {
            using var conn = new SqlConnection(connStr);
            conn.Open();

            var da = new SqlDataAdapter("SELECT Тип_материала FROM Типы_материалов ORDER BY Тип_материала", conn);
            var dt = new DataTable();
            da.Fill(dt);

            cmbType.DataSource = dt;
            cmbType.DisplayMember = "Тип_материала";
            cmbType.ValueMember = "Тип_материала";
        }

        private void LoadProductTypes()
        {
            using var conn = new SqlConnection(connStr);
            conn.Open();

            var da = new SqlDataAdapter("SELECT Тип_продукции FROM Типы_продукции ORDER BY Тип_продукции", conn);
            var dt = new DataTable();
            da.Fill(dt);

            cmbProductType.DataSource = dt;
            cmbProductType.DisplayMember = "Тип_продукции";
            cmbProductType.ValueMember = "Тип_продукции";
        }

        private void LoadSuppliers()
        {
            using var conn = new SqlConnection(connStr);
            conn.Open();

            var cmd = new SqlCommand("SELECT Наименование_поставщика FROM Поставщики ORDER BY Наименование_поставщика", conn);
            var dr = cmd.ExecuteReader();

            checkedListSuppliers.Items.Clear();
            while (dr.Read())
                checkedListSuppliers.Items.Add(dr[0].ToString(), false);
        }

        // =======================
        //  ЗАГРУЗКА МАТЕРИАЛА
        // =======================
        private void LoadMaterialData()
        {
            using var conn = new SqlConnection(connStr);
            conn.Open();

            var cmd = new SqlCommand(
                "SELECT * FROM Материалы WHERE Наименование_материала = @name", conn);

            cmd.Parameters.AddWithValue("@name", _materialName);

            using var dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                txtName.Text = dr["Наименование_материала"].ToString();
                cmbType.SelectedValue = dr["Тип_материала"].ToString();
                cmbProductType.SelectedValue = dr["Тип_продукции"].ToString();
                txtPrice.Text = dr["Цена_единицы"].ToString();
                txtStock.Text = dr["Количество_на_складе"].ToString();
                txtMin.Text = dr["Минимальное_количество"].ToString();
                txtPack.Text = dr["Количество_в_упаковке"] is DBNull ? "" :
                               dr["Количество_в_упаковке"].ToString();
                txtUnit.Text = dr["Единица_измерения"].ToString();
            }
            dr.Close();

            // Загружаем поставщиков
            cmd = new SqlCommand(
                "SELECT Наименование_поставщика FROM Связь_Материалы_Поставщики WHERE Наименование_материала = @name",
                conn);

            cmd.Parameters.AddWithValue("@name", _materialName);

            using var dr2 = cmd.ExecuteReader();
            while (dr2.Read())
            {
                for (int i = 0; i < checkedListSuppliers.Items.Count; i++)
                {
                    if (checkedListSuppliers.Items[i].ToString() == dr2.GetString(0))
                        checkedListSuppliers.SetItemChecked(i, true);
                }
            }
        }

        // =======================
        //  СОХРАНЕНИЕ
        // =======================
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() == "" || txtPrice.Text.Trim() == "")
            {
                MessageBox.Show("Заполните обязательные поля.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out _) ||
                !int.TryParse(txtStock.Text, out _) ||
                !int.TryParse(txtMin.Text, out _))
            {
                MessageBox.Show("Введите корректные числовые значения.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var conn = new SqlConnection(connStr);
            conn.Open();

            using var tr = conn.BeginTransaction();

            try
            {
                // Основная запись
                var sql = IsNew
                    ? @"INSERT INTO Материалы 
                       (Наименование_материала, Тип_материала, Тип_продукции, Цена_единицы, 
                        Количество_на_складе, Минимальное_количество, Количество_в_упаковке, Единица_измерения)
                        VALUES (@name, @type, @prod, @price, @stock, @min, @pack, @unit)"
                    : @"UPDATE Материалы SET
                        Тип_материала=@type,
                        Тип_продукции=@prod,
                        Цена_единицы=@price,
                        Количество_на_складе=@stock,
                        Минимальное_количество=@min,
                        Количество_в_упаковке=@pack,
                        Единица_измерения=@unit
                        WHERE Наименование_материала=@name";

                var cmd = new SqlCommand(sql, conn, tr);

                cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@type", cmbType.SelectedValue);
                cmd.Parameters.AddWithValue("@prod", cmbProductType.SelectedValue);
                cmd.Parameters.AddWithValue("@price", decimal.Parse(txtPrice.Text));
                cmd.Parameters.AddWithValue("@stock", int.Parse(txtStock.Text));
                cmd.Parameters.AddWithValue("@min", int.Parse(txtMin.Text));
                cmd.Parameters.AddWithValue("@pack",
                    string.IsNullOrWhiteSpace(txtPack.Text) ? (object)DBNull.Value : int.Parse(txtPack.Text));
                cmd.Parameters.AddWithValue("@unit", txtUnit.Text);

                cmd.ExecuteNonQuery();

                // Удаляем старые связи
                cmd = new SqlCommand("DELETE FROM Связь_Материалы_Поставщики WHERE Наименование_материала=@name",
                    conn, tr);

                cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                cmd.ExecuteNonQuery();

                // Добавляем выбранных поставщиков
                foreach (var item in checkedListSuppliers.CheckedItems)
                {
                    cmd = new SqlCommand(
                        "INSERT INTO Связь_Материалы_Поставщики VALUES (@mat, @sup)",
                        conn, tr);

                    cmd.Parameters.AddWithValue("@mat", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@sup", item.ToString());
                    cmd.ExecuteNonQuery();
                }

                tr.Commit();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                tr.Rollback();
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }
    }
}
