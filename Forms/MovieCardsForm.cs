using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MovieCards.Forms
{
    public partial class MovieCardsForm : Form
    {
        public MovieCardsForm()
        {
            InitializeComponent();
        }

        private void MovieCardsForm_Load(object sender, EventArgs e)
        {
            var movieList = Database.Database.GetAllMovies();
            dataGridView1.DataSource = movieList;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.Columns["Id"]!.Visible = false;
            dataGridView1.Columns["Duration"]!.Visible = false;
            dataGridView1.Columns["Summary"]!.Visible = false;
            dataGridView1.Columns["Name"]!.HeaderText = "Film Adı";
            dataGridView1.Columns["OriginalName"]!.HeaderText = "Orjinal Film Adı";
            dataGridView1.Columns["Genre"]!.HeaderText = "Tür";
            dataGridView1.Columns["Imdb"]!.HeaderText = "Imdb Puanı";
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var selectedRow = dataGridView1.Rows[e.RowIndex];
                int id = Convert.ToInt32(selectedRow.Cells["Id"].Value);

                MovieCardDetailsForm frm = new MovieCardDetailsForm(id);
                frm.Show();
            }

        }
    }
}
