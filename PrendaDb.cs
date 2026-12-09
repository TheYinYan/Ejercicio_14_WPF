
using Ejercicio_14_WPF;
using HolaMundoWPF;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;

namespace Ejercicio_14_WPF
{
    public class PrendaDb
    {
        public static void Insertar(Prenda prenda)
        {
            string sql = @"
                INSERT INTO Prenda
                (Nombre, TipoPrenda, Color, Temporada,
                 Estilo, Descripcion, Icono)
                VALUES
                (@nombre, @tipo, @color, @temporada,
                 @estilo, @descripcion, @icono);";

            Db.Ejecutar(sql,
                new SQLiteParameter("@nombre", prenda.Nombre),
                new SQLiteParameter("@tipo", prenda.TipoPrenda),
                new SQLiteParameter("@color", prenda.Color),
                new SQLiteParameter("@temporada", prenda.Temporada),
                new SQLiteParameter("@estilo", prenda.Estilo),
                new SQLiteParameter("@descripcion", prenda.Descripcion),
                new SQLiteParameter("@icono", prenda.Icono));
        }

        public static void Actualizar(Prenda prenda)
        {
            string sql = @"
                UPDATE Prenda SET
                    Nombre = @nombre,
                    TipoPrenda = @tipo,
                    Color = @color,
                    Temporada = @temporada,
                    Estilo = @estilo,
                    Descripcion = @descripcion,
                    Icono = @icono
                WHERE Id = @id;";

            Db.Ejecutar(sql,
                new SQLiteParameter("@nombre", prenda.Nombre),
                new SQLiteParameter("@tipo", prenda.TipoPrenda),
                new SQLiteParameter("@color", prenda.Color),
                new SQLiteParameter("@temporada", prenda.Temporada),
                new SQLiteParameter("@estilo", prenda.Estilo),
                new SQLiteParameter("@descripcion", prenda.Descripcion),
                new SQLiteParameter("@icono", prenda.Icono),
                new SQLiteParameter("@id", prenda.Id));
        }

        public static void Eliminar(int id)
        {
            string sql = "DELETE FROM Prenda WHERE Id = @id;";

            Db.Ejecutar(sql,
                new SQLiteParameter("@id", id));
        }

        public static List<Prenda> ObtenerTodos()
        {
            DataTable tabla = Db.Consultar(
                "SELECT * FROM Prenda ORDER BY Nombre;");

            List<Prenda> lista = new List<Prenda>();

            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(DesdeFila(fila));
            }

            return lista;
        }

        private static Prenda DesdeFila(DataRow fila)
        {
            return new Prenda
            {
                Id = Convert.ToInt32(fila["Id"]),
                Nombre = fila["Nombre"].ToString(),
                TipoPrenda = fila["TipoPrenda"].ToString(),
                Color = fila["Color"].ToString(),
                Temporada = fila["Temporada"].ToString(),
                Estilo = fila["Estilo"].ToString(),
                Descripcion = fila["Descripcion"].ToString(),
                Icono = fila["Icono"].ToString()
            };
        }
    }
}
