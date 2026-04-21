using MovieCards.Database;
using MovieCards.Forms;
using MovieCards.Models;

namespace MovieCards
{
    public partial class x : Form
    {
        public x()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
        private void btnMovieCards_Click(object sender, EventArgs e)
        {
            MovieCardsForm form = new MovieCardsForm();
            form.ShowDialog();
        }
        private void btnAddMovie_Click(object sender, EventArgs e)
        {
            AddMovieForm form = new AddMovieForm();
            form.ShowDialog();
        }
        private void btnAddActor_Click(object sender, EventArgs e)
        {
            AddActorForm form = new AddActorForm();
            form.ShowDialog();
        }

        private void btnAddDirector_Click(object sender, EventArgs e)
        {
            AddDirectorForm form = new AddDirectorForm();
            form.ShowDialog();
        }
    }
}
