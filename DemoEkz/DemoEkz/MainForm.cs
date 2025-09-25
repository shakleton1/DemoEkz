using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace DemoEkz
{
    public partial class MainForm : Form
    {
        private ServiceCostCalculator _costCalculator;
        // Строка подключения к БД берется из App.config
        private readonly string _connectionString = "Server=localhost\\SQLEXPRESS;Database=CleaningServicesDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public MainForm()
        {
            InitializeComponent();
            // Настройка DataGridView для удобного отображения
            dgvPartners.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPartners.ReadOnly = true;
            dgvPartners.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPartners.AllowUserToAddRows = false;
            _costCalculator = new ServiceCostCalculator(_connectionString);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadPartners();
        }

        private void LoadPartners()
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    string sql = @"SELECT p.PartnerID, pt.TypeName as 'Тип', p.PartnerName as 'Наименование', p.Director as 'Руководитель', p.Phone as 'Телефон', p.Rating as 'Рейтинг'
                                   FROM Partners p
                                   JOIN PartnerTypes pt ON p.PartnerTypeID = pt.PartnerTypeID";
                    var adapter = new SqlDataAdapter(sql, connection);
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    dgvPartners.DataSource = dt;
                    dgvPartners.Columns["PartnerID"].Visible = false; // Скрываем ID
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Открываем форму добавления. Передаем null, т.к. это новый партнер.
            var form = new AddEditPartnerForm(null, _connectionString);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadPartners(); // Обновляем список, если сохранение прошло успешно
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvPartners.SelectedRows.Count == 0) return;

            // Получаем ID выбранного партнера
            var partnerId = Convert.ToInt32(dgvPartners.SelectedRows[0].Cells["PartnerID"].Value);

            // Открываем форму редактирования, передавая ID
            var form = new AddEditPartnerForm(partnerId, _connectionString);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadPartners(); // Обновляем список
            }
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            if (dgvPartners.SelectedRows.Count == 0) return;

            var partnerId = Convert.ToInt32(dgvPartners.SelectedRows[0].Cells["PartnerID"].Value);
            var partnerName = dgvPartners.SelectedRows[0].Cells["Наименование"].Value.ToString();

            var form = new ServiceHistoryForm(partnerId, partnerName, _connectionString);
            form.ShowDialog();
        }

        private void btnCalcCost_Click(object sender, EventArgs e)
        {
            if (dgvPartners.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите услугу для расчета.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            // Предполагаем, что PartnerID = ServiceID (или замените на нужный столбец)
            var serviceId = Convert.ToInt32(dgvPartners.SelectedRows[0].Cells["PartnerID"].Value);
            var cost = _costCalculator.CalculateServiceCost(serviceId);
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