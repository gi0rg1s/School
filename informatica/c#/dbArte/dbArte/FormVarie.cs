using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinFormsLibraryDBarte;

namespace dbArte
{
    public partial class FormVarie : Form
    {
        ArteDB arte = new ArteDB(properties.Settings.Default.stringaConnessione);
        public FormVarie()
        {
            InitializeComponent();

            comboBoxMusei.DataSource = arte.GetCity();
            comboBoxMusei.DisplayMember = "Citta";
            comboBoxMusei.ValueMember = "Citta";

            comboBoxTecnica.DataSource = arte.GetTecniche();
            comboBoxTecnica.DisplayMember = "Tecnica";
            comboBoxTecnica.ValueMember = "Tecnica";
        }

        private void buttonArtistaAnno_Click(object sender, EventArgs e)
        {
            numericUpDownAnno1.Minimum = 0;
            numericUpDownAnno1.Maximum = 2026;
            numericUpDownAnno2.Minimum = 0;
            numericUpDownAnno2.Maximum = 2026;
            dataGridViewVarie.DataSource = arte.GetArtistiVissuti(
                Convert.ToInt32(numericUpDownAnno1.Value),
                Convert.ToInt32(numericUpDownAnno2.Value));
        }

        private void buttonArtistaNome_Click(object sender, EventArgs e)
        {
            dataGridViewVarie.DataSource = arte.GetArtistiNome(textBoxNome.Text.ToString());
        }

        private void buttonMuseiCitta_Click(object sender, EventArgs e)
        {
            dataGridViewVarie.DataSource = arte.GetMuseiCitta(comboBoxMusei.SelectedValue?.ToString() ?? string.Empty);
        }

        private void buttonQuadriTecnica_Click(object sender, EventArgs e)
        {
            dataGridViewVarie.DataSource = arte.GetQuadriTecnica(comboBoxTecnica.SelectedValue?.ToString() ?? string.Empty);
        }

        private void buttonQuadriAnno_Click(object sender, EventArgs e)
        {
            numericUpDownAnnoRealizzazione.Minimum = 0;
            numericUpDownAnnoRealizzazione.Maximum = 2026;
            dataGridViewVarie.DataSource = arte.GetQuadriAnno(Convert.ToInt32(numericUpDownAnnoRealizzazione.Value));
        }
    }
}
