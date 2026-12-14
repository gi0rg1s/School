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
    public partial class FormQuadri : Form
    {
        public FormQuadri(String cod)
        {
            ArteDB arte = new ArteDB(properties.Settings.Default.stringaConnessione);
            InitializeComponent();
            dataGridViewQuadri.DataSource = arte.GetQuadri(cod);

        }
    }
}
