using MySql.Data.MySqlClient;
using System.Data;

namespace WinFormsLibraryDBarte
{
    public class ArteDB
    {
        public DataTable GetArtisti()
        {
            MySqlConnection mySqlConnection = new MySqlConnection("Server=localhost;uid='root';password='';Database='arte'");
            MySqlCommand mySqlCommand = new MySqlCommand("select * from artisti", mySqlConnection);
            DataTable artisti = new DataTable();
            MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
            mySqlDataAdapter.Fill(artisti);

            return artisti;
        }
        public DataTable GetQuadri(string codArtista)
        {
            MySqlConnection mySqlConnection = new MySqlConnection("Server=localhost;uid='root';password='';Database='arte'");
            MySqlCommand mySqlCommand = new MySqlCommand("select * from quadri where @cod=CodiceArtista", mySqlConnection);
            mySqlCommand.Parameters.AddWithValue("cod", codArtista);
            DataTable artisti = new DataTable();
            MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(mySqlCommand);
            mySqlDataAdapter.Fill(artisti);

            return artisti;
        }
    }

}
