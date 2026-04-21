using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using System.Windows.Forms;

namespace MovieCards.Forms
{
    public partial class MovieCardDetailsForm : Form
    {
        int _movieId;
        public MovieCardDetailsForm(int id)
        {
            _movieId = id;
            InitializeComponent();
        }
        private void MovieCardDetails_Load(object sender, EventArgs e)
        {
            var movieDetails = Database.Database.GetMovieById(_movieId);
            txtName.Text = movieDetails.Name;
            txtOriginalName.Text = movieDetails.OriginalName;
            txtImdb.Text = movieDetails.Imdb.ToString();
            txtGenre.Text = movieDetails.Genre;
            txtSummary.Text = movieDetails.Summary;
            txtDuration.Text = movieDetails.Duration.TotalMinutes.ToString();
            txtDate.Text = movieDetails.Date.ToString();

            // ACtors
            var actors = Database.Database.GetActorsByMovie(_movieId);
            foreach (var actor in actors)
            {
                var actorDetails = Database.Database.GetActorById(actor.ActorId);
                lstActors.Items.Add(actorDetails.Name);
            }

            // Directors
            var directors = Database.Database.GetDirectorsByMovie(_movieId);
            foreach (var director in directors)
            {
                var directorDetails = Database.Database.GetDirectorById(director.DirectorId);
                lstDirectors.Items.Add(directorDetails.Name);
            }
        }
        private void btnPrint_Click(object sender, EventArgs e)
        {
            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = printDocument1;
            preview.ShowDialog();
        }
        private void printDocument1_BeginPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            printDocument1.DefaultPageSettings.Landscape = true;
            printDocument1.DefaultPageSettings.PaperSize = new PaperSize("A4", 827, 1169);

        }
        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            string actors = string.Join(", ", lstActors.Items.Cast<object>().Select(x => x.ToString()));
            string directors = string.Join(", ", lstDirectors.Items.Cast<object>().Select(x => x.ToString()));

            Graphics g = e.Graphics;

            Font titleFont = new Font("Arial", 18, FontStyle.Bold);
            Font headerFont = new Font("Arial", 12, FontStyle.Bold); // güncellenecek
            Font textFont = new Font("Arial", 12);

            int marginLeft = 50;
            int y = 50;

            
            g.DrawString("Film Kartı", titleFont, Brushes.Black, marginLeft, y);
            y += 50;

            g.DrawString("Film Adı: ", headerFont, Brushes.Black, marginLeft, y);
            g.DrawString(txtName.Text, textFont, Brushes.Black, marginLeft + 120, y);
            y += 30;

            g.DrawString("Oyuncular: ", headerFont, Brushes.Black, marginLeft, y);
            g.DrawString(actors, textFont, Brushes.Black, marginLeft + 120, y);
            y += 30;

            g.DrawString("Yönetmenler: ", headerFont, Brushes.Black, marginLeft, y);
            g.DrawString(directors, textFont, Brushes.Black, marginLeft + 120, y);
            y += 30;

            g.DrawString("Tür: ", headerFont, Brushes.Black, marginLeft, y);
            g.DrawString(txtGenre.Text, textFont, Brushes.Black, marginLeft + 120, y);
            y += 30;

            g.DrawString("Süre (dk): ", headerFont, Brushes.Black, marginLeft, y);
            g.DrawString(txtDuration.Text, textFont, Brushes.Black, marginLeft + 120, y);
            y += 30;

            g.DrawString("IMDB: ", headerFont, Brushes.Black, marginLeft, y);
            g.DrawString(txtImdb.Text, textFont, Brushes.Black, marginLeft + 120, y);
            y += 30;

            g.DrawString("Özet:", headerFont, Brushes.Black, marginLeft, y);
            y += 25;

            RectangleF ozetAlani = new RectangleF(marginLeft, y, 700, 200);
            g.DrawString(txtSummary.Text, textFont, Brushes.Black, ozetAlani);

        }
    }
}
