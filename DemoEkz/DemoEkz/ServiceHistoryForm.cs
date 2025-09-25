using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace DemoEkz
{
    public partial class ServiceHistoryForm : Form
    {
        private readonly int _partnerId;
        private readonly string _connectionString;

        public ServiceHistoryForm(int partnerId, string partnerName, string connectionString)
        {
            InitializeComponent();
            _partnerId = partnerId;
            _connectionString = connectionString;
            this.Text = $"История услуг: {partnerName}";
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.ReadOnly = true;
            dgvHistory.AllowUserToAddRows = false;
        }

        private void ServiceHistoryForm_Load(object sender, EventArgs e)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    string sql = @"SELECT s.ServiceName as 'Услуга', h.ServiceCount as 'Количество', h.ExecutionDate as 'Дата'
                                   FROM PartnerServiceHistory h
                                   JOIN Services s ON h.ServiceID = s.ServiceID
                                   WHERE h.PartnerID = @PartnerID ORDER BY h.ExecutionDate DESC";

                    var adapter = new SqlDataAdapter(sql, connection);
                    adapter.SelectCommand.Parameters.AddWithValue("@PartnerID", _partnerId);

                    var dt = new DataTable();
                    adapter.Fill(dt);
                    dgvHistory.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки истории: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCalcCost_Click(object sender, EventArgs e)
        {
            if (dgvHistory.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите услугу для расчёта.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int serviceId = -1;
            var row = dgvHistory.SelectedRows[0];
            // Попробуем найти ServiceID по имени столбца
            foreach (DataGridViewCell cell in row.Cells)
            {
                if (cell.OwningColumn != null && cell.OwningColumn.Name == "ServiceID")
                {
                    if (cell.Value != null && int.TryParse(cell.Value.ToString(), out serviceId))
                        break;
                }
            }
            // Если ServiceID не найден, ищем по названию услуги
            if (serviceId == -1)
            {
                string serviceName = null;
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.OwningColumn != null && (cell.OwningColumn.Name == "Услуга" || cell.OwningColumn.HeaderText == "Услуга"))
                    {
                        serviceName = cell.Value?.ToString();
                        break;
                    }
                }
                if (!string.IsNullOrEmpty(serviceName))
                {
                    using (var connection = new SqlConnection(_connectionString))
                    {
                        connection.Open();
                        string sql = "SELECT ServiceID FROM Services WHERE ServiceName = @ServiceName";
                        using (var cmd = new SqlCommand(sql, connection))
                        {
                            cmd.Parameters.AddWithValue("@ServiceName", serviceName);
                            var result = cmd.ExecuteScalar();
                            if (result != null)
                                serviceId = Convert.ToInt32(result);
                        }
                    }
                }
            }
            if (serviceId == -1)
            {
                MessageBox.Show("Не удалось определить услугу для расчёта. Проверьте, что название услуги совпадает с названием в справочнике услуг.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var calculator = new ServiceCostCalculator(_connectionString);
            var cost = calculator.CalculateServiceCost(serviceId);
            if (cost < 0)
            {
                MessageBox.Show("Не удалось рассчитать себестоимость: услуга или данные не найдены.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show($"Себестоимость услуги: {cost:F2} руб.", "Себестоимость", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}