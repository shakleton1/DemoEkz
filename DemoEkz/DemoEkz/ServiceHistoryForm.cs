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
    }
}