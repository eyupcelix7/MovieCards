namespace MovieCards.Forms
{
    partial class AddMovieForm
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
            txtImdb = new TextBox();
            txtSummary = new TextBox();
            txtGenre = new TextBox();
            txtDuration = new TextBox();
            txtOriginalName = new TextBox();
            txtName = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnPrint = new Button();
            label9 = new Label();
            label8 = new Label();
            btnReset = new Button();
            cbxDirectors = new ComboBox();
            label10 = new Label();
            label11 = new Label();
            lblSelectedActors = new Label();
            lblSelectedDirectors = new Label();
            cbxActors = new ComboBox();
            btnAddActor = new Button();
            btnAddDirector = new Button();
            dateTimePicker1 = new DateTimePicker();
            SuspendLayout();
            // 
            // txtImdb
            // 
            txtImdb.Location = new Point(121, 250);
            txtImdb.Name = "txtImdb";
            txtImdb.Size = new Size(204, 23);
            txtImdb.TabIndex = 30;
            // 
            // txtSummary
            // 
            txtSummary.Location = new Point(121, 169);
            txtSummary.Name = "txtSummary";
            txtSummary.Size = new Size(204, 23);
            txtSummary.TabIndex = 28;
            // 
            // txtGenre
            // 
            txtGenre.Location = new Point(121, 132);
            txtGenre.Name = "txtGenre";
            txtGenre.Size = new Size(204, 23);
            txtGenre.TabIndex = 27;
            // 
            // txtDuration
            // 
            txtDuration.Location = new Point(121, 92);
            txtDuration.Name = "txtDuration";
            txtDuration.Size = new Size(204, 23);
            txtDuration.TabIndex = 26;
            // 
            // txtOriginalName
            // 
            txtOriginalName.Location = new Point(121, 54);
            txtOriginalName.Name = "txtOriginalName";
            txtOriginalName.Size = new Size(204, 23);
            txtOriginalName.TabIndex = 25;
            // 
            // txtName
            // 
            txtName.Location = new Point(121, 15);
            txtName.Name = "txtName";
            txtName.Size = new Size(204, 23);
            txtName.TabIndex = 24;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(12, 253);
            label7.Name = "label7";
            label7.Size = new Size(98, 15);
            label7.TabIndex = 23;
            label7.Text = "Film IMDB Puanı:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 216);
            label6.Name = "label6";
            label6.Size = new Size(103, 15);
            label6.TabIndex = 22;
            label6.Text = "Film Vizyon Tarihi:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 172);
            label5.Name = "label5";
            label5.Size = new Size(60, 15);
            label5.TabIndex = 21;
            label5.Text = "Film Özet:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 132);
            label4.Name = "label4";
            label4.Size = new Size(54, 15);
            label4.TabIndex = 20;
            label4.Text = "Film Tür:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 95);
            label3.Name = "label3";
            label3.Size = new Size(88, 15);
            label3.TabIndex = 19;
            label3.Text = "Film Süresi(dk):";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 57);
            label2.Name = "label2";
            label2.Size = new Size(92, 15);
            label2.TabIndex = 18;
            label2.Text = "Film Orjinal Adı:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 18);
            label1.Name = "label1";
            label1.Size = new Size(54, 15);
            label1.TabIndex = 17;
            label1.Text = "Film Adı:";
            // 
            // btnPrint
            // 
            btnPrint.Location = new Point(563, 414);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(75, 23);
            btnPrint.TabIndex = 31;
            btnPrint.Text = "Kaydet";
            btnPrint.UseVisualStyleBackColor = true;
            btnPrint.Click += btnPrint_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(12, 346);
            label9.Name = "label9";
            label9.Size = new Size(77, 15);
            label9.TabIndex = 33;
            label9.Text = "Yönetmenler:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(12, 309);
            label8.Name = "label8";
            label8.Size = new Size(65, 15);
            label8.TabIndex = 32;
            label8.Text = "Oyuncular:";
            // 
            // btnReset
            // 
            btnReset.Location = new Point(563, 443);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(75, 23);
            btnReset.TabIndex = 36;
            btnReset.Text = "Sıfırla";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // cbxDirectors
            // 
            cbxDirectors.FormattingEnabled = true;
            cbxDirectors.Location = new Point(121, 343);
            cbxDirectors.Name = "cbxDirectors";
            cbxDirectors.Size = new Size(204, 23);
            cbxDirectors.TabIndex = 38;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(12, 404);
            label10.Name = "label10";
            label10.Size = new Size(105, 15);
            label10.TabIndex = 39;
            label10.Text = "Seçilen Oyuncular:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(12, 429);
            label11.Name = "label11";
            label11.Size = new Size(117, 15);
            label11.TabIndex = 40;
            label11.Text = "Seçilen Yönetmenler:";
            // 
            // lblSelectedActors
            // 
            lblSelectedActors.AutoSize = true;
            lblSelectedActors.Location = new Point(135, 404);
            lblSelectedActors.Name = "lblSelectedActors";
            lblSelectedActors.Size = new Size(0, 15);
            lblSelectedActors.TabIndex = 41;
            // 
            // lblSelectedDirectors
            // 
            lblSelectedDirectors.AutoSize = true;
            lblSelectedDirectors.Location = new Point(135, 429);
            lblSelectedDirectors.Name = "lblSelectedDirectors";
            lblSelectedDirectors.Size = new Size(0, 15);
            lblSelectedDirectors.TabIndex = 42;
            // 
            // cbxActors
            // 
            cbxActors.FormattingEnabled = true;
            cbxActors.Location = new Point(121, 306);
            cbxActors.Name = "cbxActors";
            cbxActors.Size = new Size(204, 23);
            cbxActors.TabIndex = 43;
            // 
            // btnAddActor
            // 
            btnAddActor.Location = new Point(331, 305);
            btnAddActor.Name = "btnAddActor";
            btnAddActor.Size = new Size(75, 23);
            btnAddActor.TabIndex = 44;
            btnAddActor.Text = "Ekle";
            btnAddActor.UseVisualStyleBackColor = true;
            btnAddActor.Click += btnAddActor_Click;
            // 
            // btnAddDirector
            // 
            btnAddDirector.Location = new Point(331, 342);
            btnAddDirector.Name = "btnAddDirector";
            btnAddDirector.Size = new Size(75, 23);
            btnAddDirector.TabIndex = 45;
            btnAddDirector.Text = "Ekle";
            btnAddDirector.UseVisualStyleBackColor = true;
            btnAddDirector.Click += btnAddDirector_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(125, 210);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 46;
            // 
            // AddMovieForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(650, 478);
            Controls.Add(dateTimePicker1);
            Controls.Add(btnAddDirector);
            Controls.Add(btnAddActor);
            Controls.Add(cbxActors);
            Controls.Add(lblSelectedDirectors);
            Controls.Add(lblSelectedActors);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(cbxDirectors);
            Controls.Add(btnReset);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(btnPrint);
            Controls.Add(txtImdb);
            Controls.Add(txtSummary);
            Controls.Add(txtGenre);
            Controls.Add(txtDuration);
            Controls.Add(txtOriginalName);
            Controls.Add(txtName);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AddMovieForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Film Ekle";
            Load += AddMovieForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtImdb;
        private TextBox txtSummary;
        private TextBox txtGenre;
        private TextBox txtDuration;
        private TextBox txtOriginalName;
        private TextBox txtName;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnPrint;
        private ListBox lstDirectors;
        private ListBox lstActors;
        private Label label9;
        private Label label8;
        private Button btnReset;
        private ComboBox comboBox1;
        private ComboBox cbxDirectors;
        private Label label10;
        private Label label11;
        private Label lblSelectedActors;
        private Label lblSelectedDirectors;
        private ComboBox cbxActors;
        private Button btnAddActor;
        private Button btnAddDirector;
        private DateTimePicker dateTimePicker1;
    }
}