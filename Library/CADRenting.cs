using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Diagnostics;
using System.Reflection;


namespace Library
{
    class CADRenting
    {
        private static string constring = ConfigurationManager.ConnectionStrings["database"].ToString();

        public bool Create(ENRenting renting, uint usuarioId)
        {
            bool created = false;
            try
            {
                using (SqlConnection connection = new SqlConnection(constring))
                {
                    string query = "INSERT INTO renting (fechaInicio, precio, duracion, producto_id, usuario_id) VALUES (@FechaInicio, @Precio, @Duracion, @ProductoId, @UsuarioId);";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@FechaInicio", renting.FechaInicio.ToString("dd/MM/yyyy"));
                    command.Parameters.AddWithValue("@Precio", renting.Precio);
                    command.Parameters.AddWithValue("@Duracion", renting.Duracion.ToString());
                    command.Parameters.AddWithValue("@ProductoId", (long)renting.Producto.Id);
                    command.Parameters.AddWithValue("@UsuarioId", (long)usuarioId);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    created = rowsAffected > 0;
                }
            } catch (Exception ex)
            {
                
            }
            return created;
        }

        public bool Read(ENRenting renting)
        {
            using (SqlConnection connection = new SqlConnection(constring))
            {
                string query = "SELECT * FROM renting WHERE id = @Id;";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", (long)renting.Id);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    renting.Precio = Convert.ToSingle(reader["precio"]);
                    renting.FechaInicio = DateTime.ParseExact(reader["fechaInicio"].ToString(), "dd/MM/yyyy", null);
                    renting.Duracion = (ENRenting.DuracionRenting)Enum.Parse(typeof(ENRenting.DuracionRenting), reader["duracion"].ToString());
                    // Puedes cargar el producto si lo necesitas
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        public bool Update(ENRenting renting)
        {
            using (SqlConnection connection = new SqlConnection(constring))
            {
                string query = "UPDATE renting SET fechaInicio = @FechaInicio, precio = @Precio, duracion = @Duracion WHERE id = @Id;";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@FechaInicio", renting.FechaInicio.ToString("dd/MM/yyyy"));
                command.Parameters.AddWithValue("@Precio", renting.Precio);
                command.Parameters.AddWithValue("@Duracion", renting.Duracion.ToString());
                command.Parameters.AddWithValue("@Id", renting.Id);

                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool Delete(ENRenting renting)
        {
            using (SqlConnection connection = new SqlConnection(constring))
            {
                string query = "DELETE FROM renting WHERE id = @Id;";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", renting.Id);

                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public static List<ENRenting> ReadAll()
        {
            List<ENRenting> rentings = new List<ENRenting>();

            using (SqlConnection connection = new SqlConnection(constring))
            {
                string query = "select duracion, fechaInicio, renting.id, renting.precio, producto.precio as producto_precio, nombre, marca, tipoProducto from renting join producto on renting.producto_id = producto.id";
                SqlCommand command = new SqlCommand(query, connection);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    ENRenting renting = new ENRenting();
                    renting.Id = Convert.ToUInt32(reader["id"]);
                    renting.Precio = Convert.ToSingle(reader["precio"]);
                    renting.FechaInicio = DateTime.ParseExact(reader["fechaInicio"].ToString(), "dd/MM/yyyy", null);
                    renting.Duracion = (ENRenting.DuracionRenting)Enum.Parse(typeof(ENRenting.DuracionRenting), reader["duracion"].ToString());
                    renting.Producto = new ENProducto()
                    {
                        Precio = (float)Convert.ToDouble(reader["producto_precio"]),
                        Nombre = reader["nombre"].ToString(),
                        Marca = new ENMarca() { Marca = reader["marca"].ToString() },
                        Tipo = new ENTipoProducto() { Tipo = reader["tipoProducto"].ToString() }
                    };
                    // Puedes cargar el producto si lo necesitas
                    rentings.Add(renting);
                }
            }

            return rentings;
        }

        public static List<ENRenting> ReadAll(uint usuario)
        {
            List<ENRenting> rentings = new List<ENRenting>();

            try
            {
                using (SqlConnection connection = new SqlConnection(constring))
                {
                    string query = $"select duracion, fechaInicio, renting.id, renting.precio, producto.precio as producto_precio, nombre, marca, tipoProducto, producto.id as producto_id, descripcionCorta from renting join producto on renting.producto_id = producto.id where renting.usuario_id = {(long)usuario}";
                    SqlCommand command = new SqlCommand(query, connection);

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        ENRenting renting = new ENRenting();
                        renting.Id = Convert.ToUInt32(reader["id"]);
                        renting.Precio = Convert.ToSingle(reader["precio"]);
                        renting.FechaInicio = DateTime.ParseExact(reader["fechaInicio"].ToString(), "dd/MM/yyyy", null);
                        renting.Duracion = (ENRenting.DuracionRenting)Enum.Parse(typeof(ENRenting.DuracionRenting), reader["duracion"].ToString());
                        renting.Producto = new ENProducto()
                        {
                            Precio = (float)Convert.ToDouble(reader["producto_precio"]),
                            Nombre = reader["nombre"].ToString(),
                            Marca = new ENMarca() { Marca = reader["marca"].ToString() },
                            Tipo = new ENTipoProducto() { Tipo = reader["tipoProducto"].ToString() },
                            Id = Convert.ToUInt32(reader["producto_id"]),
                            DescripcionCorta = reader["descripcionCorta"].ToString()
                        };
                        // Puedes cargar el producto si lo necesitas
                        rentings.Add(renting);
                    }
                }
            }
            catch (Exception ex)
            {
                rentings = new List<ENRenting>();
            }


            return rentings;
        }
    }
}
