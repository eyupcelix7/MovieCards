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
    public partial class AddActorForm : Form
    {
        public AddActorForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Actor newActor = new Actor
            {
                Name = txtName.Text,
                BornDate = DateOnly.FromDateTime(dtpBornDate.Value),
                Nationality = txtNationality.Text
            };
            Database.Database.AddActor(newActor);
            MessageBox.Show("Oyuncu başarıyla eklendi", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
