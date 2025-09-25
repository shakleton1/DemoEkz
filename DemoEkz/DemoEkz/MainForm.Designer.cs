namespace DemoEkz
{
    partial class MainForm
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

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            dgvPartners = new System.Windows.Forms.DataGridView();
            btnAdd = new System.Windows.Forms.Button();
            btnEdit = new System.Windows.Forms.Button();
            btnHistory = new System.Windows.Forms.Button();
            pictureBox1 = new System.Windows.Forms.PictureBox();
            this.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPartners).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            // 
            // dgvPartners
            // 
            dgvPartners.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvPartners.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPartners.Location = new System.Drawing.Point(16, 18);
            dgvPartners.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            dgvPartners.Name = "dgvPartners";
            dgvPartners.RowHeadersWidth = 51;
            dgvPartners.Size = new System.Drawing.Size(875, 611);
            dgvPartners.TabIndex = 0;
            dgvPartners.BackgroundColor = System.Drawing.ColorTranslator.FromHtml("#E0FFFF");
            dgvPartners.DefaultCellStyle.Font = new System.Drawing.Font("Franklin Gothic Medium", 10F);
            // 
            // btnAdd
            // 
            btnAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnAdd.Location = new System.Drawing.Point(16, 638);
            btnAdd.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new System.Drawing.Size(148, 35);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.BackColor = System.Drawing.ColorTranslator.FromHtml("#00CED1");
            btnAdd.Font = new System.Drawing.Font("Franklin Gothic Medium", 10F);
            btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            btnEdit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnEdit.Location = new System.Drawing.Point(172, 638);
            btnEdit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new System.Drawing.Size(148, 35);
            btnEdit.TabIndex = 2;
            btnEdit.Text = "Редактировать";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.BackColor = System.Drawing.ColorTranslator.FromHtml("#00CED1");
            btnEdit.Font = new System.Drawing.Font("Franklin Gothic Medium", 10F);
            btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnHistory
            // 
            btnHistory.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnHistory.Location = new System.Drawing.Point(328, 638);
            btnHistory.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new System.Drawing.Size(148, 35);
            btnHistory.TabIndex = 3;
            btnHistory.Text = "История услуг";
            btnHistory.UseVisualStyleBackColor = true;
            btnHistory.BackColor = System.Drawing.ColorTranslator.FromHtml("#00CED1");
            btnHistory.Font = new System.Drawing.Font("Franklin Gothic Medium", 10F);
            btnHistory.Click += new System.EventHandler(this.btnHistory_Click);
            // 
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Лого1;
            pictureBox1.Location = new System.Drawing.Point(939, 18);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(102, 94);
            pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 692);
            this.Controls.Add(pictureBox1);
            this.Controls.Add(btnHistory);
            this.Controls.Add(btnEdit);
            this.Controls.Add(btnAdd);
            this.Controls.Add(dgvPartners);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "MainForm";
            this.Text = "Управление партнерами";
            this.BackColor = System.Drawing.Color.White;
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)dgvPartners).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvPartners;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnHistory;
        private PictureBox pictureBox1;
    }
}