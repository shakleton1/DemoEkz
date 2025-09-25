namespace DemoEkz
{
    partial class ServiceHistoryForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ServiceHistoryForm));
            dgvHistory = new DataGridView();
            btnClose = new Button();
            btnCalcCost = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // dgvHistory
            // 
            dgvHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistory.Location = new Point(16, 18);
            dgvHistory.Margin = new Padding(4, 5, 4, 5);
            dgvHistory.Name = "dgvHistory";
            dgvHistory.RowHeadersWidth = 51;
            dgvHistory.Size = new Size(608, 595);
            dgvHistory.TabIndex = 0;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(698, 625);
            btnClose.Margin = new Padding(4, 5, 4, 5);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(100, 35);
            btnClose.TabIndex = 1;
            btnClose.Text = "Закрыть";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnCalcCost
            // 
            btnCalcCost.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCalcCost.Location = new Point(580, 625);
            btnCalcCost.Margin = new Padding(4, 5, 4, 5);
            btnCalcCost.Name = "btnCalcCost";
            btnCalcCost.Size = new Size(110, 35);
            btnCalcCost.TabIndex = 2;
            btnCalcCost.Text = "Рассчитать";
            btnCalcCost.UseVisualStyleBackColor = true;
            btnCalcCost.BackColor = System.Drawing.ColorTranslator.FromHtml("#00CED1");
            btnCalcCost.Font = new System.Drawing.Font("Franklin Gothic Medium", 10F);
            btnCalcCost.Click += new System.EventHandler(this.btnCalcCost_Click);
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Лого1;
            pictureBox1.Location = new Point(681, 18);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(102, 94);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // ServiceHistoryForm
            System.Drawing.Font franklinFont = new System.Drawing.Font("Franklin Gothic Medium", 10F);
            this.Font = franklinFont;
            this.dgvHistory.Font = franklinFont;
            this.btnClose.Font = franklinFont;
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(814, 678);
            Controls.Add(pictureBox1);
            Controls.Add(btnClose);
            Controls.Add(btnCalcCost);
            Controls.Add(dgvHistory);
            if (global::DemoEkz.Properties.Resources.Иконка != null)
            {
                using (var ms = new System.IO.MemoryStream(global::DemoEkz.Properties.Resources.Иконка))
                {
                    this.Icon = new System.Drawing.Icon(ms);
                }
            }
            Margin = new Padding(4, 5, 4, 5);
            Name = "ServiceHistoryForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "История услуг";
            Load += ServiceHistoryForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvHistory;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnCalcCost;
        private PictureBox pictureBox1;
    }
}