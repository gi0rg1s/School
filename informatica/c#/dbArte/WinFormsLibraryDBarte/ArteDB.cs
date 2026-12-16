using Microsoft.VisualBasic.ApplicationServices;
using MySql.Data.MySqlClient;
using System.Data;

namespace WinFormsLibraryDBarte
{
    public class ArteDB
    {
        private string connectionString;
        public ArteDB(string connectionString)
        {
            this.connectionString = connectionString;
        }
        public DataTable GetArtisti()
        {
            MySqlConnection mySqlConnection = new MySqlConnection(connectionString);
            MySqlCommand mySqlCommand = new MySqlCommand("select * from artisti order by Nome", mySqlConnection);
            DataTable artisti = new DataTable();
            MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
            mySqlDataAdapter.Fill(artisti);

            return artisti;
        }
        public DataTable GetQuadri(string codArtista)
        {
            MySqlConnection mySqlConnection = new MySqlConnection(connectionString);
            MySqlCommand mySqlCommand = new MySqlCommand("select * from quadri where @cod=CodiceArtista", mySqlConnection);
            mySqlCommand.Parameters.AddWithValue("cod", codArtista);
            DataTable artisti = new DataTable();
            MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
            mySqlDataAdapter.Fill(artisti);

            return artisti;
        }
        public DataTable GetTecniche()
        {
            MySqlConnection mySqlConnection = new MySqlConnection(connectionString);
            MySqlCommand mySqlCommand = new MySqlCommand("SELECT DISTINCT Tecnica FROM quadri order by Tecnica", mySqlConnection);
            DataTable dataTableTecniche = new DataTable();
            MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
            mySqlDataAdapter.Fill(dataTableTecniche);

            return dataTableTecniche;
        }
        public DataTable GetMusei()
        {
            MySqlConnection mySqlConnection = new MySqlConnection(connectionString);
            MySqlCommand mySqlCommand = new MySqlCommand("select * from musei order by Nome", mySqlConnection);
            DataTable musei = new DataTable();
            MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
            mySqlDataAdapter.Fill(musei);

            return musei;
        }
        public DataTable GetOpereByMuseo(string codOpera)
        {
            MySqlConnection mySqlConnection = new MySqlConnection(connectionString);
            MySqlCommand mySqlCommand = new MySqlCommand("select * from quadri where @cod=codiceMuseo ", mySqlConnection);
            mySqlCommand.Parameters.AddWithValue("cod", codOpera);
            DataTable opere = new DataTable();
            MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
            mySqlDataAdapter.Fill(opere);

            return opere;
        }
        public DataTable GetArtistiVissuti(int n1, int n2)
        {
            MySqlConnection mySqlConnection = new MySqlConnection(connectionString);
            MySqlCommand mySqlCommand = new MySqlCommand("SELECT * FROM artisti WHERE AnnoNascita >= @n1 AND AnnoMorte <= @n2 ORDER BY Nome", mySqlConnection);
            mySqlCommand.Parameters.AddWithValue("n1", n1);
            mySqlCommand.Parameters.AddWithValue("n2", n2);
            DataTable dt = new DataTable();
            MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
            mySqlDataAdapter.Fill(dt);
            return dt;
        }
        public DataTable GetArtistiNome(string nome)
        {
            MySqlConnection mySqlConnection = new MySqlConnection(connectionString);
            MySqlCommand mySqlCommand = new MySqlCommand("SELECT Nome, AnnoNascita FROM artisti WHERE Nome LIKE @nome ORDER BY Nome", mySqlConnection);
            mySqlCommand.Parameters.AddWithValue("nome", nome + "%");
            DataTable dt = new DataTable();
            MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
            mySqlDataAdapter.Fill(dt);
            return dt;
        }
        public DataTable GetCity()
        {
            MySqlConnection mySqlConnection = new MySqlConnection(connectionString);
            MySqlCommand mySqlCommand = new MySqlCommand("SELECT DISTINCT Citta FROM musei ORDER BY Citta", mySqlConnection);
            DataTable dt = new DataTable();
            MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
            mySqlDataAdapter.Fill(dt);
            return dt;
        }

        public DataTable GetMuseiCitta(string citta)
        {
            MySqlConnection mySqlConnection = new MySqlConnection(connectionString);
            MySqlCommand mySqlCommand = new MySqlCommand("SELECT * FROM musei WHERE Citta = @citta ORDER BY Nome", mySqlConnection);
            mySqlCommand.Parameters.AddWithValue("citta", citta);
            DataTable dt = new DataTable();
            MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
            mySqlDataAdapter.Fill(dt);
            return dt;
        }

        public DataTable GetQuadriTecnica(string tecnica)
        {
            MySqlConnection mySqlConnection = new MySqlConnection(connectionString);
            MySqlCommand mySqlCommand = new MySqlCommand("SELECT * FROM quadri WHERE Tecnica = @tecnica ORDER BY TitoloQuadro", mySqlConnection);
            mySqlCommand.Parameters.AddWithValue("tecnica", tecnica);
            DataTable dt = new DataTable();
            MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
            mySqlDataAdapter.Fill(dt);
            return dt;
        }

        public DataTable GetQuadriAnno(int anno)
        {
            MySqlConnection mySqlConnection = new MySqlConnection(connectionString);
            MySqlCommand mySqlCommand = new MySqlCommand("SELECT * FROM quadri WHERE AnnoEsecuzione = @anno ORDER BY TitoloQuadro", mySqlConnection);
            mySqlCommand.Parameters.AddWithValue("anno", anno);
            DataTable dt = new DataTable();
            MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
            mySqlDataAdapter.Fill(dt);
            return dt;
        }
    }

}
