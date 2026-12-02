using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using SistemaInventario.Entidades;

namespace SistemaInventario.Datos
{
    public class CategoriaDAL
    {
        private readonly Conexion _conexion = new Conexion();

        public List<Categoria> Listar()
        {
            var lista = new List<Categoria>();

            using (SqlConnection con = _conexion.ObtenerConexion())
            {
                string query = "SELECT Categoriaid, Nombre FROM Categoria ORDER BY Nombre ASC";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Categoria
                            {
                                CategoriaId = Convert.ToInt32(dr["Categoriaid"]),
                                Nombre = dr["Nombre"].ToString() ?? string.Empty
                            });
                        }
                    }
                }
            }

            return lista;
        }

        public bool Insertar(Categoria categoria)
        {
            using (SqlConnection con = _conexion.ObtenerConexion())
            {
                string query = "INSERT INTO Categoria (Nombre) VALUES (@Nombre)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 50).Value = categoria.Nombre;
                    con.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Actualizar(Categoria categoria)
        {
            using (SqlConnection con = _conexion.ObtenerConexion())
            {
                string query = "UPDATE Categoria SET Nombre = @Nombre WHERE Categoriaid = @Categoriaid";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 50).Value = categoria.Nombre;
                    cmd.Parameters.Add("@Categoriaid", SqlDbType.Int).Value = categoria.CategoriaId;
                    con.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Eliminar(int categoriaId)
        {
            using (SqlConnection con = _conexion.ObtenerConexion())
            {
                string query = "DELETE FROM Categoria WHERE Categoriaid = @Categoriaid";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Categoriaid", SqlDbType.Int).Value = categoriaId;
                    con.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool TieneProductosAsociados(int categoriaId)
        {
            using (SqlConnection con = _conexion.ObtenerConexion())
            {
                string query = "SELECT COUNT(1) FROM Producto WHERE Categoriaid = @Categoriaid";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Categoriaid", SqlDbType.Int).Value = categoriaId;
                    con.Open();
                    int cantidad = Convert.ToInt32(cmd.ExecuteScalar());
                    return cantidad > 0;
                }
            }
        }

        public bool ExisteNombre(string nombre, int categoriaIdExcluir = 0)
        {
            using (SqlConnection con = _conexion.ObtenerConexion())
            {
                string query = "SELECT COUNT(1) FROM Categoria WHERE LOWER(Nombre) = LOWER(@Nombre) AND Categoriaid <> @Categoriaid";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 50).Value = nombre;
                    cmd.Parameters.Add("@Categoriaid", SqlDbType.Int).Value = categoriaIdExcluir;
                    con.Open();
                    int cantidad = Convert.ToInt32(cmd.ExecuteScalar());
                    return cantidad > 0;
                }
            }
        }
    }
}