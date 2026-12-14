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
    }

}
