using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;

namespace Library
{
    internal class CADCarrito
    {
        private static string constring = ConfigurationManager.ConnectionStrings["database"].ToString();

        public CADCarrito()
        {
        }

        public bool CheckOwner(uint id, uint? owner)
        {
            bool res = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(constring))
                {
                    connection.Open();
                    string query = $"select usuario_id from carrito where id = {id}";
                    SqlCommand consulta = new SqlCommand(query, connection);
                    object ret = consulta.ExecuteScalar();

                    if (ret != null)
                    {
                        if ((owner == null && ret == DBNull.Value) ||
                            (owner != null && ret != DBNull.Value && (uint)owner == Convert.ToUInt32(ret)))
                            res = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("CADCarrito operation has failed.Error: {0}", ex.Message);
            }

            return res;
        }
        public bool GetId(uint owner, out uint id)
        {
            bool res = false;
            id = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(constring))
                {
                    connection.Open();
                    string query = $"select id from carrito where usuario_id = {owner}";
                    SqlCommand consulta = new SqlCommand(query, connection);
                    object ret = consulta.ExecuteScalar();

                    if (ret != null)
                    {
                        id = Convert.ToUInt32(ret);
                        res = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("CADCarrito operation has failed.Error: {0}", ex.Message);
            }

            return res;
        }

        public bool Create(ENCarrito carrito, uint id)
        {
            bool created = true;
            try
            {
                using (SqlConnection connection = new SqlConnection(constring))
                {
                    connection.Open();

                    string query = "INSERT INTO [dbo].[Products] (usuario_id) OUTPUT INSERTED.id VALUES (@usuario_id)";

                    SqlCommand consulta = new SqlCommand(query, connection);
                    consulta.Parameters.AddWithValue("@usuario_id", id);

                    carrito.Id = Convert.ToUInt32(consulta.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                created = false;
                Debug.WriteLine("CADCarrito operation has failed.Error: {0}", ex.Message);
            }
            return created;
        }

        public bool Create(ENCarrito carrito)
        {
            bool created = true;
            try
            {
                using (SqlConnection connection = new SqlConnection(constring))
                {
                    connection.Open();

                    string query = "INSERT INTO carrito (usuario_id) OUTPUT INSERTED.id VALUES (null)";

                    SqlCommand consulta = new SqlCommand(query, connection);
                    
                    carrito.Id = Convert.ToUInt32(consulta.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                created = false;
                Debug.WriteLine("CADCarrito operation has failed.Error: {0}", ex.Message);
            }
            return created;
        }

        public bool Update(ENCarrito carrito, uint producto, uint cantidad)
        {
            bool updated = true;
            try
            {
                using (SqlConnection connection = new SqlConnection(constring))
                {
                    connection.Open();

                    string query = $"select id, cantidad from productos_carritos where producto_id = {(long)producto} and carrito_id = {(long)carrito.Id}";

                    SqlCommand consulta = new SqlCommand(query, connection);

                    SqlDataReader reader = consulta.ExecuteReader();

                    if (reader.Read())
                    {
                        if (cantidad == 0)
                        {
                            query = $"delete from productos_carritos where id = {Convert.ToInt64(reader["id"])}";
                        }
                        else
                        {
                            query = $"update productos_carritos set cantidad = {(long)cantidad} where id = {Convert.ToInt64(reader["id"])}";
                        }
                    }
                    else
                    {
                        query = $"insert into productos_carritos (producto_id, carrito_id, cantidad) values ({(long)producto}, {(long)carrito.Id}, {(long)cantidad})";
                    }
                    reader.Close();
                    consulta = new SqlCommand(query, connection);
                    if (consulta.ExecuteNonQuery() == 0)
                        updated = false;
                }
            }
            catch (Exception ex)
            {
                updated = false;
                Debug.WriteLine("CADCarrito operation has failed.Error: {0}", ex.Message);
            }
            return updated;
        }

        public bool Delete(ENCarrito carrito)
        {
            bool done = true;
            try
            {
                using (SqlConnection connection = new SqlConnection(constring))
                {
                    connection.Open();

                    string query = $"delete from carrito where id = {carrito.Id}";

                    SqlCommand consulta = new SqlCommand(query, connection);

                    consulta = new SqlCommand(query, connection);
                    if (consulta.ExecuteNonQuery() == 0)
                        done = false;
                }
            }
            catch (Exception ex)
            {
                done = false;
                Debug.WriteLine("CADCarrito operation has failed.Error: {0}", ex.Message);
            }
            return done;
        }

        public bool Clear(ENCarrito carrito)
        {
            bool done = true;
            try
            {
                using (SqlConnection connection = new SqlConnection(constring))
                {
                    connection.Open();

                    string query = $"delete from productos_carritos where carrito_id = {carrito.Id}";

                    SqlCommand consulta = new SqlCommand(query, connection);

                    consulta = new SqlCommand(query, connection);
                    if (consulta.ExecuteNonQuery() == 0)
                        done = false;
                }
            }
            catch (Exception ex)
            {
                done = false;
                Debug.WriteLine("CADCarrito operation has failed.Error: {0}", ex.Message);
            }
            return done;
        }

        public bool Read(ENCarrito carrito)
        {
            bool done = true;

            try
            {
                using (SqlConnection connection = new SqlConnection(constring))
                {
                    connection.Open();

                    carrito.Productos.Clear();

                    string query = $"select * from productos_carritos where carrito_id = {carrito.Id}";

                    SqlCommand consulta = new SqlCommand(query, connection);

                    SqlDataReader reader = consulta.ExecuteReader();

                    while (reader.Read())
                    {

                        uint cantidad = Convert.ToUInt32(reader["cantidad"]);

                        carrito.Productos.Add(Convert.ToUInt32(reader["producto_id"]), cantidad);
                    }
                }
            }
            catch (Exception ex)
            {
                done = false;
                Debug.WriteLine("CADCarrito operation has failed.Error: {0}", ex.Message);
            }
            return done;
        }

        static public ENCarrito Read(uint id)
        {
            ENCarrito carrito = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(constring))
                {
                    connection.Open();

                    string query = $"select id from carrito where usuario_id = {id}";

                    SqlCommand consulta = new SqlCommand(query, connection);

                    SqlDataReader reader = consulta.ExecuteReader();

                    if (reader.Read())
                    {
                        carrito = new ENCarrito()
                        {
                            Id = Convert.ToUInt32(reader["id"])
                        };
                        carrito.Read();
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("CADCarrito operation has failed.Error: {0}", ex.Message);
            }

            return carrito;
        }

        public bool AddOwner(ENCarrito carrito, uint id)
        {
            bool added = true;
            try
            {
                using (SqlConnection connection = new SqlConnection(constring))
                {
                    connection.Open();

                    string query = $"update carrito set usuario_id = {id} where id = {carrito.Id}";

                    SqlCommand consulta = new SqlCommand(query, connection);

                    if (consulta.ExecuteNonQuery() == 0)
                        added = false;
                }
            }
            catch (Exception ex)
            {
                added = false;
                Debug.WriteLine("CADCarrito operation has failed.Error: {0}", ex.Message);
            }
            return added;
        }

    }
}