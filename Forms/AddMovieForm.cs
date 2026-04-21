using MovieCards.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MovieCards.Forms
{
    public partial class AddMovieForm : Form
    {
        Dictionary<int, string> _selectedActors;
        Dictionary<int, string> _selectedDirectors;
        public AddMovieForm()
        {
            InitializeComponent();
            _selectedActors = new Dictionary<int, string>();
            _selectedDirectors = new Dictionary<int, string>();
        }

        private void AddMovieForm_Load(object sender, EventArgs e)
        {
            var actors = Database.Database.GetAllActors();
            var directors = Database.Database.GetAllDirector();

            cbxActors.DataSource = actors;
            cbxActors.ValueMember = "Id";
            cbxActors.DisplayMember = "Name";

            cbxDirectors.DataSource = directors;
            cbxDirectors.ValueMember = "Id";
            cbxDirectors.DisplayMember = "Name";

            cbxActors.SelectedIndex = -1;
            cbxDirectors.SelectedIndex = -1;
        }

        private void btnAddActor_Click(object sender, EventArgs e)
        {
            if (cbxActors.SelectedIndex == -1) return;
            if (_selectedActors.ContainsKey((int)cbxActors.SelectedValue!))
            {
                MessageBox.Show("Bu oyuncuyu seçtiniz zaten!");
                return;
            }
            _selectedActors.Add((int)cbxActors.SelectedValue!, cbxActors.Text);
            if (_selectedActors.Count > 1)
                lblSelectedActors.Text += $", {cbxActors.Text}";
            else
                lblSelectedActors.Text += $"{cbxActors.Text}";

        }
        private void btnAddDirector_Click(object sender, EventArgs e)
        {
            if (cbxDirectors.SelectedIndex == -1) return;
            if (_selectedDirectors.ContainsKey((int)cbxDirectors.SelectedValue!))
            {
                MessageBox.Show("Bu yönetmeni seçtiniz zaten!");
                return;
            }
            _selectedDirectors.Add((int)cbxDirectors.SelectedValue!, cbxDirectors.Text);
            if (_selectedDirectors.Count > 1)
                lblSelectedDirectors.Text += $", {cbxDirectors.Text}";
            else
                lblSelectedDirectors.Text += $"{cbxDirectors.Text}";
        }
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtName.Text = "";
            dateTimePicker1.Value = DateTime.Now;
            txtDuration.Text = "";
            txtGenre.Text = "";
            txtImdb.Text = "";
            txtOriginalName.Text = "";
            txtSummary.Text = "";
            lblSelectedDirectors.Text = "";
            lblSelectedActors.Text = "";

            _selectedActors.Clear();
            _selectedDirectors.Clear();

            cbxActors.SelectedIndex = -1;
            cbxDirectors.SelectedIndex = -1;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            Movie newMovie = new()
            {
                Name = txtName.Text,
                OriginalName = txtOriginalName.Text,
                Date = DateOnly.FromDateTime(dateTimePicker1.Value.Date),
                Duration = TimeSpan.FromMinutes(Convert.ToDouble(txtDuration.Text)),
                Genre = txtGenre.Text,
                Imdb = Convert.ToInt32(txtImdb.Text),
                Summary = txtSummary.Text
            };
            var lastMovieId = Database.Database.AddMovie(newMovie);

            foreach (var actor in _selectedActors)
            {
                MovieActor newMovieActor = new()
                {
                    ActorId = actor.Key,
                    MovieId = lastMovieId
                };
                Database.Database.AddMovieActor(newMovieActor);
            }
            foreach (var director in _selectedDirectors)
            {
                MovieDirector newMovieDirector = new()
                {
                    DirectorId = director.Key,
                    MovieId = lastMovieId
                };
                Database.Database.AddMovieDirector(newMovieDirector);
            }
            MessageBox.Show("Film başarıyla eklendi.","Başarılı",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }
    }
}
