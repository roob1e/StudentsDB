namespace StudentsDB
{
    partial class About
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(About));
            this.tableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.logoPictureBox = new System.Windows.Forms.PictureBox();
            this.labelProductName1 = new System.Windows.Forms.Label();
            this.labelVersion1 = new System.Windows.Forms.Label();
            this.labelCopyright1 = new System.Windows.Forms.Label();
            this.labelCompanyName1 = new System.Windows.Forms.Label();
            this.textBoxDescription = new System.Windows.Forms.TextBox();
            this.okButton = new System.Windows.Forms.Button();
            this.tableLayoutPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel
            // 
            this.tableLayoutPanel.ColumnCount = 2;
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 67F));
            this.tableLayoutPanel.Controls.Add(this.logoPictureBox, 0, 0);
            this.tableLayoutPanel.Controls.Add(this.labelProductName1, 1, 0);
            this.tableLayoutPanel.Controls.Add(this.labelVersion1, 1, 1);
            this.tableLayoutPanel.Controls.Add(this.labelCopyright1, 1, 2);
            this.tableLayoutPanel.Controls.Add(this.labelCompanyName1, 1, 3);
            this.tableLayoutPanel.Controls.Add(this.textBoxDescription, 1, 4);
            this.tableLayoutPanel.Controls.Add(this.okButton, 1, 5);
            this.tableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel.Location = new System.Drawing.Point(9, 9);
            this.tableLayoutPanel.Name = "tableLayoutPanel";
            this.tableLayoutPanel.RowCount = 6;
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel.Size = new System.Drawing.Size(417, 270);
            this.tableLayoutPanel.TabIndex = 0;
            // 
            // logoPictureBox
            // 
            this.logoPictureBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.logoPictureBox.Image = ((System.Drawing.Image)(resources.GetObject("logoPictureBox.Image")));
            this.logoPictureBox.Location = new System.Drawing.Point(3, 3);
            this.logoPictureBox.Name = "logoPictureBox";
            this.tableLayoutPanel.SetRowSpan(this.logoPictureBox, 6);
            this.logoPictureBox.Size = new System.Drawing.Size(131, 264);
            this.logoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.logoPictureBox.TabIndex = 12;
            this.logoPictureBox.TabStop = false;
            // 
            // labelProductName1
            // 
            this.labelProductName1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelProductName1.Location = new System.Drawing.Point(143, 0);
            this.labelProductName1.Margin = new System.Windows.Forms.Padding(6, 0, 3, 0);
            this.labelProductName1.MaximumSize = new System.Drawing.Size(0, 17);
            this.labelProductName1.Name = "labelProductName1";
            this.labelProductName1.Size = new System.Drawing.Size(271, 17);
            this.labelProductName1.TabIndex = 19;
            this.labelProductName1.Text = "Название продукта: База данных учащихся";
            this.labelProductName1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelVersion1
            // 
            this.labelVersion1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelVersion1.Location = new System.Drawing.Point(143, 27);
            this.labelVersion1.Margin = new System.Windows.Forms.Padding(6, 0, 3, 0);
            this.labelVersion1.MaximumSize = new System.Drawing.Size(0, 17);
            this.labelVersion1.Name = "labelVersion1";
            this.labelVersion1.Size = new System.Drawing.Size(271, 17);
            this.labelVersion1.TabIndex = 0;
            this.labelVersion1.Text = "Версия: 1.0";
            this.labelVersion1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelCopyright1
            // 
            this.labelCopyright1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCopyright1.Location = new System.Drawing.Point(143, 54);
            this.labelCopyright1.Margin = new System.Windows.Forms.Padding(6, 0, 3, 0);
            this.labelCopyright1.MaximumSize = new System.Drawing.Size(0, 17);
            this.labelCopyright1.Name = "labelCopyright1";
            this.labelCopyright1.Size = new System.Drawing.Size(271, 17);
            this.labelCopyright1.TabIndex = 21;
            this.labelCopyright1.Text = "Разработчик: Даниленко А.Е., П-31";
            this.labelCopyright1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelCompanyName1
            // 
            this.labelCompanyName1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCompanyName1.Location = new System.Drawing.Point(143, 81);
            this.labelCompanyName1.Margin = new System.Windows.Forms.Padding(6, 0, 3, 0);
            this.labelCompanyName1.MaximumSize = new System.Drawing.Size(0, 17);
            this.labelCompanyName1.Name = "labelCompanyName1";
            this.labelCompanyName1.Size = new System.Drawing.Size(271, 17);
            this.labelCompanyName1.TabIndex = 22;
            this.labelCompanyName1.Text = "Название организации: УО ГТЭК Белкоопсоюза";
            this.labelCompanyName1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxDescription
            // 
            this.textBoxDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxDescription.Location = new System.Drawing.Point(143, 111);
            this.textBoxDescription.Margin = new System.Windows.Forms.Padding(6, 3, 3, 3);
            this.textBoxDescription.Multiline = true;
            this.textBoxDescription.Name = "textBoxDescription";
            this.textBoxDescription.ReadOnly = true;
            this.textBoxDescription.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.textBoxDescription.Size = new System.Drawing.Size(271, 129);
            this.textBoxDescription.TabIndex = 23;
            this.textBoxDescription.TabStop = false;
            this.textBoxDescription.Text = resources.GetString("textBoxDescription.Text");
            // 
            // okButton
            // 
            this.okButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.okButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.okButton.Location = new System.Drawing.Point(339, 246);
            this.okButton.Name = "okButton";
            this.okButton.Size = new System.Drawing.Size(75, 21);
            this.okButton.TabIndex = 24;
            this.okButton.Text = "&ОК";
            this.okButton.Click += new System.EventHandler(this.okButton_Click);
            // 
            // About
            // 
            this.AcceptButton = this.okButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(435, 288);
            this.Controls.Add(this.tableLayoutPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "About";
            this.Padding = new System.Windows.Forms.Padding(9);
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "О программе";
            this.Load += new System.EventHandler(this.AboutBox1_Load);
            this.tableLayoutPanel.ResumeLayout(false);
            this.tableLayoutPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel;
        private System.Windows.Forms.PictureBox logoPictureBox;
        private System.Windows.Forms.Label labelProductName1;
        private System.Windows.Forms.Label labelVersion1;
        private System.Windows.Forms.Label labelCopyright1;
        private System.Windows.Forms.Label labelCompanyName1;
        private System.Windows.Forms.TextBox textBoxDescription;
        private System.Windows.Forms.Button okButton;
    }
}
