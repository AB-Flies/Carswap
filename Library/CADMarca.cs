using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace Library
{
    internal class CADMarca
    {
        private string constring;

        public CADMarca() {
            this.constring = ConfigurationManager.ConnectionStrings["Database"].ToString();
        }

        public bool Create(ENMarca en)
        {

            bool created = false;
            try
            {
                using (SqlConnection connection = new SqlConnection(constring))
                {
                    connection.Open();

                    string query = "INSERT INTO marca (_marca) VALUES (@_marca)";

                    SqlCommand consulta = new SqlCommand(query, connection);
                    consulta.Parameters.AddWithValue("@_marca", en.Marca);


                    consulta.ExecuteNonQuery();
                    created = true;
                }
            }
            catch (SqlException ex)
            {
                created = false;
                Console.WriteLine("Marca operation has failed.Error: {0}", ex.Message);
            }
            catch (Exception ex)
            {
                created = false;
                Console.WriteLine("Marca operation has failed.Error: {0}", ex.Message);
            }
            return created;
        }
        public bool Delete(ENMarca en)
        {
            bool delete = false;
            try
            {
                using (SqlConnection connection = new SqlConnection(constring))
                {
                    connection.Open();

                    string query = "DELETE FROM marca WHERE _marca=@_marca";

                    SqlCommand consulta = new SqlCommand(query, connection);

                    consulta.Parameters.AddWithValue("@_marca", en.Marca);


                    int rows = consulta.ExecuteNonQuery();
                    if (rows > 0)
                        delete = true;
                }
            }
            catch (SqlException ex)
            {
                delete = false;
                Console.WriteLine("Marca operation has failed.Error: {0}", ex.Message);
            }
            catch (Exception ex)
            {
                delete = false;
                Console.WriteLine("Marca operation has failed.Error: {0}", ex.Message);
            }
            return delete;
        }

        public List<ENMarca> ReadAll()
        {
            List<ENMarca> Marca = new List<ENMarca>();

            try
            {
                using (SqlConnection connection = new SqlConnection(constring))
                {
                    connection.Open();

                    string query = "SELECT nombre FROM marca";

                    SqlCommand command = new SqlCommand(query, connection);
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        ENMarca marca = new ENMarca();
                        marca.Marca = reader["nombre"].ToString();
                        Marca.Add(marca);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Marca operation has failed.Error: {0}", ex.Message);
            }

            return Marca;
        }
    }
}