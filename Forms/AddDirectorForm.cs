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
    public partial class AddDirectorForm : Form
    {
        public AddDirectorForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Director newDirector = new Director
            {
                Name = txtName.Text
            };
            Database.Database.AddDirector(newDirector);
            MessageBox.Show("Yönetmen başarıyla eklendi", "Başarılı", MessageBoxButtons.OK,MessageBoxIcon.Information);
        }
    }
}
