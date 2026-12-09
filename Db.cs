using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Media3D;

namespace HolaMundoWPF
{    
    public class Db
    {
        private const string Cadena = "Data Source=Ropero.db";

        public static SQLiteConnection Abrir()
        {
            SQLiteConnection con = new SQLiteConnection(Cadena);
            con.Open();

            using (SQLiteCommand cmd =
                new SQLiteCommand("PRAGMA foreign_keys = ON;", con))
            {
                cmd.ExecuteNonQuery();
            }

            return con;
        }

        public static void Inicializar()
        {
            using (SQLiteConnection con = Abrir())
            {
                string tabla = @"
                    CREATE TABLE IF NOT EXISTS Prenda (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nombre TEXT NOT NULL,
                        TipoPrenda TEXT NOT NULL,
                        Color TEXT,
                        Temporada TEXT,
                        Estilo TEXT,
                        Descripcion TEXT,
                        Icono TEXT
                    );";

                new SQLiteCommand(tabla, con).ExecuteNonQuery();
            }
        }

        public static DataTable Consultar(
            string sql, params SQLiteParameter[] ps)
        {
            using (SQLiteConnection con = Abrir())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, con))
            {
                cmd.Parameters.AddRange(ps);

                SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);

                DataTable tabla = new DataTable();
                da.Fill(tabla);

                return tabla;
            }
        }

        public static int Ejecutar(
            string sql, params SQLiteParameter[] ps)
        {
            using (SQLiteConnection con = Abrir())
            using (SQLiteCommand cmd = new SQLiteCommand(sql, con))
            {
                cmd.Parameters.AddRange(ps);

                return cmd.ExecuteNonQuery();
            }
        }
    }
}
