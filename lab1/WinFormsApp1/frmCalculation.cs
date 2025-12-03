using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Федин_Учет
{
    public partial class frmCalculation : Form
    {
        private DataTable dtResult = new DataTable();
        private readonly string connStr = "Server=ADCLG1;Database=Федин;Integrated Security=True;TrustServerCertificate=True;";

        public frmCalculation()
        {
            InitializeComponent();
            this.Text = "Расчёт возможного производства";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1000, 700);
        }

        private void frmCalculation_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    var da = new SqlDataAdapter("SELECT [Наименование_типа] FROM Типы_продукции", conn);
                    var dt = new DataTable();
                    da.Fill(dt);

                    cmbProduct.DataSource = dt;
                    cmbProduct.DisplayMember = "Наименование_типа";
                    cmbProduct.ValueMember = "Наименование_типа";

                    if (dt.Rows.Count > 0)
                        CalculateProduction();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки типов продукции: " + ex.Message);
            }
        }

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculateProduction();
        }

        private void CalculateProduction()
        {
            string productType = cmbProduct.Text;
            if (string.IsNullOrWhiteSpace(productType)) return;

            dtResult.Clear();
            dtResult.Columns.Clear();
            dtResult.Columns.Add("Наименование_материала");
            dtResult.Columns.Add("Единица_измерения");
            dtResult.Columns.Add("Количество_на_складе", typeof(decimal));
            dtResult.Columns.Add("Минимальное_количество", typeof(decimal));
            dtResult.Columns.Add("Можно_использовать", typeof(decimal));

            int minPossible = int.MaxValue;

            try
            {
                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // Берем материалы, относящиеся к выбранной продукции (по Тип_продукции)
                    string sql = @"
                        SELECT Наименование_материала, Единица_измерения, Количество_на_складе, Минимальное_количество
                        FROM Материалы
                        WHERE Тип_продукции = @prodType";

                    var cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@prodType", productType);
                    var da = new SqlDataAdapter(cmd);
                    var dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        lblResult.Text = "Нет материалов для выбранного типа продукции.";
                        dgvCalc.DataSource = null;
                        return;
                    }

                    foreach (DataRow row in dt.Rows)
                    {
                        decimal stock = Convert.ToDecimal(row["Количество_на_складе"]);
                        decimal min = Convert.ToDecimal(row["Минимальное_количество"]);
                        decimal canUse = Math.Max(stock - min, 0);

                        dtResult.Rows.Add(
                            row["Наименование_материала"],
                            row["Единица_измерения"],
                            stock,
                            min,
                            canUse
                        );

                        // Определяем минимально возможное производство
                        int possible = (int)Math.Floor(canUse); // для упрощения считаем 1 единица материала = 1 единица продукции
                        minPossible = Math.Min(minPossible, possible);
                    }

                    dgvCalc.DataSource = dtResult;
                    dgvCalc.Columns["Наименование_материала"].Width = 250;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка расчета: " + ex.Message);
            }

            lblResult.Text = $"МАКСИМАЛЬНО ВОЗМОЖНО ИЗГОТОВИТЬ: {minPossible} шт. «{productType}»";
            lblResult.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblResult.ForeColor = minPossible > 0 ? Color.DarkGreen : Color.DarkRed;
        }
    }
}
