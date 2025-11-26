using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace Library
{
    internal class CADTipoProducto
    {
        private string constring;

        public CADTipoProducto() {
            this.constring = ConfigurationManager.ConnectionStrings["Database"].ToString();
        }
        public bool Create(ENTipoProducto en)
        {

            bool created = false;
            try
            {
                using (SqlConnection connection = new SqlConnection(constring))
                {
                    connection.Open();

                    string query = "INSERT INTO tipoProducto (_tipo) VALUES (@_tipo)";

                    SqlCommand consulta = new SqlCommand(query, connection);
                    consulta.Parameters.AddWithValue("@_tipo", en.Tipo);
                   

                    consulta.ExecuteNonQuery();
                    created = true;
                }
            }
            catch (SqlException ex)
            {
                created = false;
                Console.WriteLine("TipoProducto operation has failed.Error: {0}", ex.Message);
            }
            catch (Exception ex)
            {
                created = false;
                Console.WriteLine("TipoProducto operation has failed.Error: {0}", ex.Message);
            }
            return created;
        }
        public bool Delete(ENTipoProducto en)
        {
            bool delete = false;
            try
            {
                using (SqlConnection connection = new SqlConnection(constring))
                {
                    connection.Open();

                    string query = "DELETE FROM tipoProducto WHERE _tipo=@_tipo";

                    SqlCommand consulta = new SqlCommand(query, connection);

                    consulta.Parameters.AddWithValue("@_tipo", en.Tipo);


                    int rows = consulta.ExecuteNonQuery();
                    if (rows > 0)
                        delete = true;
                }
            }
            catch (SqlException ex)
            {
                delete = false;
                Console.WriteLine("TipoProducto operation has failed.Error: {0}", ex.Message);
            }
            catch (Exception ex)
            {
                delete = false;
                Console.WriteLine("TipoProducto operation has failed.Error: {0}", ex.Message);
            }
            return delete;
        }

        public List<ENTipoProducto> ReadAll()
        {
            List<ENTipoProducto> TipoProducto = new List<ENTipoProducto>();

            try
            {
                using (SqlConnection connection = new SqlConnection(constring))
                {
                    connection.Open();

                    string query = "SELECT nombre FROM tipoProducto";

                    SqlCommand command = new SqlCommand(query, connection);
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        ENTipoProducto tipoProducto = new ENTipoProducto();
                        tipoProducto.Tipo = reader["nombre"].ToString();
                        TipoProducto.Add(tipoProducto);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("TipoProducto operation has failed.Error: {0}", ex.Message);
            }

            return TipoProducto;
        }
    }
}
