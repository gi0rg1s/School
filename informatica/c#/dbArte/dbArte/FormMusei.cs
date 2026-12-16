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
    public partial class FormMusei : Form
    {
        ArteDB arte = new ArteDB(properties.Settings.Default.stringaConnessione);
        public FormMusei()
        {
            InitializeComponent();

            comboBoxMusei.DataSource = arte.GetMusei();
            comboBoxMusei.DisplayMember = "Nome";
            comboBoxMusei.ValueMember = "CodiceMuseo";
            comboBoxMusei.SelectedIndexChanged += comboBoxMusei_SelectedIndexChanged;

        }

        private void comboBoxMusei_SelectedIndexChanged(object sender, EventArgs e)
        {       
            dataGridViewOpere.DataSource = arte.GetOpereByMuseo(comboBoxMusei.SelectedValue?.ToString() ?? string.Empty);

        }
    }
}
