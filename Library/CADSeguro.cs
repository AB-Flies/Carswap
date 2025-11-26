using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace Library
{
    class CADSeguro
    {
        private static string connectionString = ConfigurationManager.ConnectionStrings["Database"].ToString();

        public CADSeguro() { }

        public bool Create(ENSeguro seguro, uint usuario)
        {
            // Query SQL para insertar un nuevo seguro en la base de datos

            string query = "INSERT INTO seguro (tipo, fechaInicio, producto_id, precio, usuario_id) " +
                           "VALUES (@tipo, @fechaInicio, @producto_id, @precio, @usuario_id)";

            try
            {
                // Establecer la conexión con la base de datos
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    // Abrir la conexión
                    connection.Open();


                    using (SqlCommand command = new SqlCommand(query, connection))
                    {

                        command.Parameters.AddWithValue("@tipo", seguro.TipoSeguro);
                        command.Parameters.AddWithValue("@fechaInicio", seguro.FechaContratacion.ToString("dd/MM/yyyy"));
                        command.Parameters.AddWithValue("@precio", seguro.Precio);
                        command.Parameters.AddWithValue("@producto_id", (long)seguro.Producto.Id);
                        command.Parameters.AddWithValue("@usuario_id", (long)usuario);



                        int rowsAffected = command.ExecuteNonQuery();


                        if (rowsAffected > 0)
                        {
                            connection.Close();
                            return true;
                        }
                        else
                        {
                            connection.Close();
                            return false;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al intentar crear el seguro en la base de datos: " + ex.Message);
                return false; //esto es por si falla
            }
        }


        public bool Read(ENSeguro seguro)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Seguros WHERE id = @id";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@id", seguro.Id);
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {

                        seguro.Id = Convert.ToUInt32(reader["id"]);
                        seguro.TipoSeguro = (ENSeguro._tipoSeguroEnum)reader["TipoSeguro"];
                        seguro.FechaContratacion = Convert.ToDateTime(reader["FechaContratacion"]);
                        seguro.Precio = Convert.ToSingle(reader["Precio"]);

            
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al leer el seguro: " + ex.Message);
                return false;
            }
        }

        public bool Update(ENSeguro seguro)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "UPDATE Seguros SET tipoSeguro = @tipoSeguro, fechaContratacion = @fechaContratacion, precio = @precio WHERE id = @id";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@id", seguro.Id);
                    command.Parameters.AddWithValue("@tipoSeguro", seguro.TipoSeguro);
                    command.Parameters.AddWithValue("@fechaContratacion", seguro.FechaContratacion);
                    command.Parameters.AddWithValue("@precio", seguro.Precio);

                    int rowsAffected = command.ExecuteNonQuery();

                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error actualizando el seguro: " + ex.Message);
                return false;
            }
        }


        public bool Delete(ENSeguro seguro)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "DELETE FROM Seguros WHERE id = @id";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@id", seguro.Id);

                    int rowsAffected = command.ExecuteNonQuery();

                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al eliminar el seguro: " + ex.Message);
                return false;
            }
        }


        public List<ENSeguro> ReadAll()
        {
            List<ENSeguro> seguros = new List<ENSeguro>();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT code, tipo, fechaInicio, seguro.precio, nombre, producto.precio as producto_precio, tipoProducto, marca FROM seguro join producto on seguro.producto_id = producto.id";
                    SqlCommand command = new SqlCommand(query, connection);
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        ENSeguro seguro = new ENSeguro();
                        seguro.Id = Convert.ToUInt32(reader["code"]);
                        seguro.TipoSeguro = (ENSeguro._tipoSeguroEnum)Enum.Parse(typeof(ENSeguro._tipoSeguroEnum), reader["tipo"].ToString());
                        seguro.FechaContratacion = Convert.ToDateTime(reader["fechaInicio"]);
                        seguro.Precio = (float)Convert.ToDouble(reader["precio"]);
                        seguro.Producto = new ENProducto()
                        {
                            Precio = (float)Convert.ToDouble(reader["producto_precio"]),
                            Nombre = reader["nombre"].ToString(),
                            Marca = new ENMarca() { Marca = reader["marca"].ToString() },
                            Tipo = new ENTipoProducto() { Tipo = reader["tipoProducto"].ToString() }
                        };

                        seguros.Add(seguro);
                    }
                    return seguros;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al leer todos los seguros: " + ex.Message);
                return null;
            }
        }


        public List<ENSeguro> ReadAll(uint usuario)
        {
            List<ENSeguro> seguros = new List<ENSeguro>();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = $"SELECT code, tipo, fechaInicio, seguro.precio, nombre, producto.precio as producto_precio, tipoProducto, marca, producto.id as producto_id, descripcionCorta FROM seguro join producto on seguro.producto_id = producto.id where seguro.usuario_id = {(long)usuario}";
                    SqlCommand command = new SqlCommand(query, connection);
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        ENSeguro seguro = new ENSeguro();
                        seguro.Id = Convert.ToUInt32(reader["code"]);
                        seguro.TipoSeguro = (ENSeguro._tipoSeguroEnum)Enum.Parse(typeof(ENSeguro._tipoSeguroEnum), reader["tipo"].ToString());
                        seguro.FechaContratacion = Convert.ToDateTime(reader["fechaInicio"]);
                        seguro.Precio = (float)Convert.ToDouble(reader["precio"]);
                        seguro.Producto = new ENProducto()
                        {
                            Precio = (float)Convert.ToDouble(reader["producto_precio"]),
                            Nombre = reader["nombre"].ToString(),
                            Marca = new ENMarca() { Marca = reader["marca"].ToString() },
                            Tipo = new ENTipoProducto() { Tipo = reader["tipoProducto"].ToString() },
                            Id = Convert.ToUInt32(reader["producto_id"]),
                            DescripcionCorta = reader["descripcionCorta"].ToString()
                        };

                        seguros.Add(seguro);
                    }
                    return seguros;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al leer todos los seguros: " + ex.Message);
                return null;
            }
        }
    }
}