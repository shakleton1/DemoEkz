using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Xml.Linq;

namespace DemoEkz
{
    public partial class AddEditPartnerForm : Form
    {
        private readonly int? _partnerId; // Null, если это добавление
        private readonly string _connectionString;

        public AddEditPartnerForm(int? partnerId, string connectionString)
        {
            InitializeComponent();
            _partnerId = partnerId;
            _connectionString = connectionString;
            var franklinFont = new System.Drawing.Font("Franklin Gothic Medium", 10F);
            this.Font = franklinFont;
            label1.Font = franklinFont;
            label2.Font = franklinFont;
            label3.Font = franklinFont;
            label4.Font = franklinFont;
            label5.Font = franklinFont;
            label6.Font = franklinFont;
            label7.Font = franklinFont;
            txtName.Font = franklinFont;
            cmbPartnerType.Font = franklinFont;
            txtDirector.Font = franklinFont;
            txtPhone.Font = franklinFont;
            txtEmail.Font = franklinFont;
            txtAddress.Font = franklinFont;
            numRating.Font = franklinFont;
            btnSave.Font = franklinFont;
            btnCancel.Font = franklinFont;
        }

        private void AddEditPartnerForm_Load(object sender, EventArgs e)
        {
            LoadPartnerTypes();

            if (_partnerId.HasValue) // Если это редактирование
            {
                this.Text = "Редактирование партнера";
                LoadPartnerData();
            }
            else
            {
                this.Text = "Добавление партнера";
            }
        }

        private void LoadPartnerTypes()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var adapter = new SqlDataAdapter("SELECT PartnerTypeID, TypeName FROM PartnerTypes", connection);
                var dt = new DataTable();
                adapter.Fill(dt);
                cmbPartnerType.DataSource = dt;
                cmbPartnerType.DisplayMember = "TypeName";
                cmbPartnerType.ValueMember = "PartnerTypeID";
            }
        }

        private void LoadPartnerData()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("SELECT * FROM Partners WHERE PartnerID = @ID", connection);
                command.Parameters.AddWithValue("@ID", _partnerId.Value);
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtName.Text = reader["PartnerName"].ToString();
                        txtDirector.Text = reader["Director"].ToString();
                        txtPhone.Text = reader["Phone"].ToString();
                        txtEmail.Text = reader["Email"].ToString();
                        txtAddress.Text = reader["LegalAddress"].ToString();
                        numRating.Value = Convert.ToDecimal(reader["Rating"]);
                        cmbPartnerType.SelectedValue = reader["PartnerTypeID"];
                    }
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Наименование не может быть пустым.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string sql = _partnerId.HasValue ?
                        "UPDATE Partners SET PartnerName=@Name, PartnerTypeID=@TypeID, Director=@Director, Phone=@Phone, Email=@Email, LegalAddress=@Address, Rating=@Rating WHERE PartnerID=@ID" :
                        "INSERT INTO Partners (PartnerName, PartnerTypeID, Director, Phone, Email, LegalAddress, Rating, INN) VALUES (@Name, @TypeID, @Director, @Phone, @Email, @Address, @Rating, @INN)";

                    var command = new SqlCommand(sql, connection);
                    command.Parameters.AddWithValue("@Name", txtName.Text);
                    command.Parameters.AddWithValue("@TypeID", cmbPartnerType.SelectedValue);
                    command.Parameters.AddWithValue("@Director", txtDirector.Text);
                    command.Parameters.AddWithValue("@Phone", txtPhone.Text);
                    command.Parameters.AddWithValue("@Email", txtEmail.Text);
                    command.Parameters.AddWithValue("@Address", txtAddress.Text);
                    command.Parameters.AddWithValue("@Rating", numRating.Value);

                    if (_partnerId.HasValue)
                    {
                        command.Parameters.AddWithValue("@ID", _partnerId.Value);
                    }
                    else
                    {
                        // Заглушка для ИНН, т.к. его нет на форме
                        command.Parameters.AddWithValue("@INN", new Random().Next(10000000, 99999999).ToString());
                    }
                    command.ExecuteNonQuery();
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}