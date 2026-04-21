namespace MovieCards
{
    partial class x
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnMovieCards = new Button();
            btnAddMovie = new Button();
            btnAddActor = new Button();
            btnAddDirector = new Button();
            SuspendLayout();
            // 
            // btnMovieCards
            // 
            btnMovieCards.BackColor = Color.DarkBlue;
            btnMovieCards.Font = new Font("Franklin Gothic Medium", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnMovieCards.ForeColor = Color.White;
            btnMovieCards.Location = new Point(22, 155);
            btnMovieCards.Name = "btnMovieCards";
            btnMovieCards.Size = new Size(199, 229);
            btnMovieCards.TabIndex = 0;
            btnMovieCards.Text = "Film Kartları";
            btnMovieCards.UseVisualStyleBackColor = false;
            btnMovieCards.Click += btnMovieCards_Click;
            // 
            // btnAddMovie
            // 
            btnAddMovie.BackColor = Color.DarkBlue;
            btnAddMovie.Font = new Font("Franklin Gothic Medium", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnAddMovie.ForeColor = Color.White;
            btnAddMovie.Location = new Point(258, 155);
            btnAddMovie.Name = "btnAddMovie";
            btnAddMovie.Size = new Size(199, 229);
            btnAddMovie.TabIndex = 1;
            btnAddMovie.Text = "Film Ekle";
            btnAddMovie.UseVisualStyleBackColor = false;
            btnAddMovie.Click += btnAddMovie_Click;
            // 
            // btnAddActor
            // 
            btnAddActor.BackColor = Color.DarkBlue;
            btnAddActor.Font = new Font("Franklin Gothic Medium", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnAddActor.ForeColor = Color.White;
            btnAddActor.Location = new Point(485, 155);
            btnAddActor.Name = "btnAddActor";
            btnAddActor.Size = new Size(199, 229);
            btnAddActor.TabIndex = 2;
            btnAddActor.Text = "Oyuncu Ekle";
            btnAddActor.UseVisualStyleBackColor = false;
            btnAddActor.Click += btnAddActor_Click;
            // 
            // btnAddDirector
            // 
            btnAddDirector.BackColor = Color.DarkBlue;
            btnAddDirector.Font = new Font("Franklin Gothic Medium", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnAddDirector.ForeColor = Color.White;
            btnAddDirector.Location = new Point(727, 155);
            btnAddDirector.Name = "btnAddDirector";
            btnAddDirector.Size = new Size(199, 229);
            btnAddDirector.TabIndex = 3;
            btnAddDirector.Text = "Yönetmen Ekle";
            btnAddDirector.UseVisualStyleBackColor = false;
            btnAddDirector.Click += btnAddDirector_Click;
            // 
            // x
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(977, 528);
            Controls.Add(btnAddDirector);
            Controls.Add(btnAddActor);
            Controls.Add(btnAddMovie);
            Controls.Add(btnMovieCards);
            Name = "x";
            Text = "Film Tanıtım Kartları";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnMovieCards;
        private Button btnAddMovie;
        private Button btnAddActor;
        private Button btnAddDirector;
    }
}
