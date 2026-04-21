namespace MovieCards.Forms
{
    partial class MovieCardDetailsForm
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            btnPrint = new Button();
            txtName = new TextBox();
            txtOriginalName = new TextBox();
            txtDuration = new TextBox();
            txtGenre = new TextBox();
            txtSummary = new TextBox();
            txtDate = new TextBox();
            txtImdb = new TextBox();
            lstActors = new ListBox();
            lstDirectors = new ListBox();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 16);
            label1.Name = "label1";
            label1.Size = new Size(54, 15);
            label1.TabIndex = 0;
            label1.Text = "Film Adı:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 55);
            label2.Name = "label2";
            label2.Size = new Size(92, 15);
            label2.TabIndex = 1;
            label2.Text = "Film Orjinal Adı:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 93);
            label3.Name = "label3";
            label3.Size = new Size(67, 15);
            label3.TabIndex = 2;
            label3.Text = "Film Süresi:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 130);
            label4.Name = "label4";
            label4.Size = new Size(54, 15);
            label4.TabIndex = 3;
            label4.Text = "Film Tür:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 170);
            label5.Name = "label5";
            label5.Size = new Size(60, 15);
            label5.TabIndex = 4;
            label5.Text = "Film Özet:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 214);
            label6.Name = "label6";
            label6.Size = new Size(103, 15);
            label6.TabIndex = 5;
            label6.Text = "Film Vizyon Tarihi:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(12, 251);
            label7.Name = "label7";
            label7.Size = new Size(98, 15);
            label7.TabIndex = 6;
            label7.Text = "Film IMDB Puanı:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(14, 306);
            label8.Name = "label8";
            label8.Size = new Size(65, 15);
            label8.TabIndex = 7;
            label8.Text = "Oyuncular:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(14, 382);
            label9.Name = "label9";
            label9.Size = new Size(77, 15);
            label9.TabIndex = 8;
            label9.Text = "Yönetmenler:";
            // 
            // btnPrint
            // 
            btnPrint.Location = new Point(419, 415);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(75, 23);
            btnPrint.TabIndex = 9;
            btnPrint.Text = "Yazdır";
            btnPrint.UseVisualStyleBackColor = true;
            btnPrint.Click += btnPrint_Click;
            // 
            // txtName
            // 
            txtName.Location = new Point(121, 13);
            txtName.Name = "txtName";
            txtName.ReadOnly = true;
            txtName.Size = new Size(204, 23);
            txtName.TabIndex = 10;
            // 
            // txtOriginalName
            // 
            txtOriginalName.Location = new Point(121, 52);
            txtOriginalName.Name = "txtOriginalName";
            txtOriginalName.ReadOnly = true;
            txtOriginalName.Size = new Size(204, 23);
            txtOriginalName.TabIndex = 11;
            // 
            // txtDuration
            // 
            txtDuration.Location = new Point(121, 90);
            txtDuration.Name = "txtDuration";
            txtDuration.ReadOnly = true;
            txtDuration.Size = new Size(204, 23);
            txtDuration.TabIndex = 12;
            // 
            // txtGenre
            // 
            txtGenre.Location = new Point(121, 130);
            txtGenre.Name = "txtGenre";
            txtGenre.ReadOnly = true;
            txtGenre.Size = new Size(204, 23);
            txtGenre.TabIndex = 13;
            // 
            // txtSummary
            // 
            txtSummary.Location = new Point(121, 167);
            txtSummary.Name = "txtSummary";
            txtSummary.ReadOnly = true;
            txtSummary.Size = new Size(204, 23);
            txtSummary.TabIndex = 14;
            // 
            // txtDate
            // 
            txtDate.Location = new Point(121, 211);
            txtDate.Name = "txtDate";
            txtDate.ReadOnly = true;
            txtDate.Size = new Size(204, 23);
            txtDate.TabIndex = 15;
            // 
            // txtImdb
            // 
            txtImdb.Location = new Point(121, 248);
            txtImdb.Name = "txtImdb";
            txtImdb.ReadOnly = true;
            txtImdb.Size = new Size(204, 23);
            txtImdb.TabIndex = 16;
            // 
            // lstActors
            // 
            lstActors.FormattingEnabled = true;
            lstActors.Location = new Point(121, 306);
            lstActors.Name = "lstActors";
            lstActors.Size = new Size(204, 49);
            lstActors.TabIndex = 17;
            // 
            // lstDirectors
            // 
            lstDirectors.FormattingEnabled = true;
            lstDirectors.Location = new Point(121, 382);
            lstDirectors.Name = "lstDirectors";
            lstDirectors.Size = new Size(204, 49);
            lstDirectors.TabIndex = 18;
            // 
            // printDocument1
            // 
            printDocument1.BeginPrint += printDocument1_BeginPrint;
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // MovieCardDetailsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(506, 450);
            Controls.Add(lstDirectors);
            Controls.Add(lstActors);
            Controls.Add(txtImdb);
            Controls.Add(txtDate);
            Controls.Add(txtSummary);
            Controls.Add(txtGenre);
            Controls.Add(txtDuration);
            Controls.Add(txtOriginalName);
            Controls.Add(txtName);
            Controls.Add(btnPrint);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "MovieCardDetailsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Film Kartı";
            Load += MovieCardDetails_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Button btnPrint;
        private TextBox txtName;
        private TextBox txtOriginalName;
        private TextBox txtDuration;
        private TextBox txtGenre;
        private TextBox txtSummary;
        private TextBox txtDate;
        private TextBox txtImdb;
        private ListBox lstActors;
        private ListBox lstDirectors;
        private System.Drawing.Printing.PrintDocument printDocument1;
    }
}