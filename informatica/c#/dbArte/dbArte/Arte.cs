using System.Data;
using WinFormsLibraryDBarte;
namespace dbArte
{
    public partial class Arte : Form
    {
        public Arte()
        {
            InitializeComponent();
        }

        private void Arte_Load(object sender, EventArgs e)
        {
            ArteDB arte = new ArteDB(properties.Settings.Default.stringaConnessione);
            dataGridViewArtisti.DataSource = arte.GetArtisti();
            comboBoxArtisti.DataSource = arte.GetArtisti();
            comboBoxArtisti.DisplayMember = "Nome";
            comboBoxArtisti.ValueMember = "CodiceArtista";
            comboBoxArtisti.SelectedIndexChanged += comboBoxArtisti_SelectedIndexChanged;

            comboBoxTecniche.DataSource = arte.GetTecniche();
            comboBoxTecniche.DisplayMember = "Tecnica";
            comboBoxTecniche.ValueMember = "Tecnica";
            comboBoxTecniche.SelectedIndexChanged += comboBoxTecniche_SelectedIndexChanged;

        }

        private void dataGridViewArtisti_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DataTable dt = dataGridViewArtisti.DataSource as DataTable;
            String cod = dt.Rows[e.RowIndex]["CodiceArtista"].ToString();
            FormQuadri form = new FormQuadri(cod);
            form.Show();
        }

        private void comboBoxArtisti_SelectedIndexChanged(object sender, EventArgs e)
        {
            MessageBox.Show(comboBoxArtisti.SelectedValue.ToString());
        }

        private void comboBoxTecniche_SelectedIndexChanged(object sender, EventArgs e)
        {
            MessageBox.Show(comboBoxTecniche.SelectedValue.ToString());
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonMusei_Click(object sender, EventArgs e)
        {
            FormMusei musei = new FormMusei();
            musei.ShowDialog();
        }

        private void buttonVarie_Click(object sender, EventArgs e)
        {
            FormVarie varie = new FormVarie();
            varie.ShowDialog();
        }
    }
}
