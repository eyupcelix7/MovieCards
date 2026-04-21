namespace MovieCards.Forms
{
    partial class AddActorForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dtpBornDate = new DateTimePicker();
            txtNationality = new TextBox();
            txtName = new TextBox();
            label6 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnSave = new Button();
            SuspendLayout();
            // 
            // dtpBornDate
            // 
            dtpBornDate.Format = DateTimePickerFormat.Short;
            dtpBornDate.Location = new Point(100, 96);
            dtpBornDate.Name = "dtpBornDate";
            dtpBornDate.Size = new Size(200, 23);
            dtpBornDate.TabIndex = 52;
            // 
            // txtNationality
            // 
            txtNationality.Location = new Point(100, 55);
            txtNationality.Name = "txtNationality";
            txtNationality.Size = new Size(204, 23);
            txtNationality.TabIndex = 51;
            // 
            // txtName
            // 
            txtName.Location = new Point(100, 15);
            txtName.Name = "txtName";
            txtName.Size = new Size(204, 23);
            txtName.TabIndex = 50;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 102);
            label6.Name = "label6";
            label6.Size = new Size(82, 15);
            label6.TabIndex = 49;
            label6.Text = "Doğum Tarihi:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 63);
            label2.Name = "label2";
            label2.Size = new Size(52, 15);
            label2.TabIndex = 48;
            label2.Text = "Milliyeti:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 18);
            label1.Name = "label1";
            label1.Size = new Size(28, 15);
            label1.TabIndex = 47;
            label1.Text = "Adı:";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(289, 234);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 53;
            btnSave.Text = "Kaydet";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // AddActorForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(376, 269);
            Controls.Add(btnSave);
            Controls.Add(dtpBornDate);
            Controls.Add(txtNationality);
            Controls.Add(txtName);
            Controls.Add(label6);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AddActorForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Oyuncu Ekle";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dtpBornDate;
        private TextBox txtNationality;
        private TextBox txtName;
        private Label label6;
        private Label label2;
        private Label label1;
        private Button btnSave;
    }
}