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
            ArteDB arte = new ArteDB();
            dataGridViewArtisti.DataSource = arte.GetArtisti();
        }

        private void dataGridViewArtisti_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DataTable dt = dataGridViewArtisti.DataSource as DataTable;
            String cod = dt.Rows[e.RowIndex]["CodiceArtista"].ToString();

            ArteDB arte = new ArteDB();
            dataGridViewQuadri.DataSource = arte.GetQuadri(cod);
        }
    }
}
