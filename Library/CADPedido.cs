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
    class CADPedido
    {
        private static string constring = ConfigurationManager.ConnectionStrings["database"].ToString();

        public bool Create(ENPedido pedido)
        {
            using (SqlConnection connection = new SqlConnection(constring))
            {
                string query = "INSERT INTO pedido (ubicacion, fechaCompra, fechaRecogida) VALUES (@Ubicacion, @FechaCompra, @FechaRecogida);";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Ubicacion", pedido.Ubicacion);
                command.Parameters.AddWithValue("@FechaCompra", pedido.FechaCompra.ToString("dd/MM/yyyy"));
                command.Parameters.AddWithValue("@FechaRecogida", pedido.FechaRecogida.ToString("dd/MM/yyyy"));

                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool Read(ENPedido pedido)
        {
            bool read = true;
            try
            {
                using (SqlConnection connection = new SqlConnection(constring))
                {
                    string query = "SELECT * FROM pedido WHERE id = @Id;";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Id", pedido.Id);

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        pedido.Ubicacion = reader["ubicacion"].ToString();
                        pedido.FechaCompra = DateTime.ParseExact(reader["fechaCompra"].ToString(), "dd/MM/yyyy", null);
                        if (reader["fechaRecogida"] is DBNull)
                            pedido.FechaRecogida = DateTime.MinValue;
                        else
                            pedido.FechaRecogida = DateTime.ParseExact(reader["fechaRecogida"].ToString(), "dd/MM/yyyy", null);
                    }
                    else
                    {
                        read = false;
                    }
                }
            }
            catch (Exception ex)
            {
                read = false;
            }

            return read;
        }

        public static List<ENPedido> ReadAll()
        {
            List<ENPedido> pedidos = new List<ENPedido>();

            using (SqlConnection connection = new SqlConnection(constring))
            {
                string query = @"SELECT pedido.id, ubicacion, fechaCompra, fechaRecogida, cantidad, producto_id 
                                FROM pedido 
                                JOIN productos_pedidos 
                                ON pedido.id = productos_pedidos.pedido_id";
                SqlCommand command = new SqlCommand(query, connection);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                ENPedido pedido = new ENPedido() { Id = 0 };


                while (reader.Read())
                {
                    if (Convert.ToUInt32(reader["id"]) != pedido.Id)
                    {
                        pedidos.Add(pedido);

                        pedido = new ENPedido();
                        pedido.Id = Convert.ToUInt32(reader["id"]);
                        pedido.Ubicacion = reader["ubicacion"].ToString();
                        pedido.FechaCompra = DateTime.ParseExact(reader["fechaCompra"].ToString(), "dd/MM/yyyy", null);
                        if (reader["fechaRecogida"] is DBNull)
                            pedido.FechaRecogida = DateTime.MinValue;
                        else
                            pedido.FechaRecogida = DateTime.ParseExact(reader["fechaRecogida"].ToString(), "dd/MM/yyyy", null);
                    }
                    uint producto = Convert.ToUInt32(reader["producto_id"]);
                    pedido.Productos[producto] = Convert.ToUInt32(reader["cantidad"]);
                }
                pedidos.Add(pedido);
            }

            return pedidos;
        }

        public static List<ENPedido> ReadAll(uint usuario)
        {
            List<ENPedido> pedidos = new List<ENPedido>();

            using (SqlConnection connection = new SqlConnection(constring))
            {
                string query = $@"SELECT pedido.id, ubicacion, fechaCompra, fechaRecogida, cantidad, producto_id 
                                FROM pedido 
                                JOIN productos_pedidos 
                                ON pedido.id = productos_pedidos.pedido_id
                                WHERE pedido.usuario_id = {(long)usuario}";
                SqlCommand command = new SqlCommand(query, connection);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                ENPedido pedido = new ENPedido() { Id = 0 };


                while (reader.Read())
                {
                    if (Convert.ToUInt32(reader["id"]) != pedido.Id)
                    {
                        pedidos.Add(pedido);

                        pedido = new ENPedido();
                        pedido.Id = Convert.ToUInt32(reader["id"]);
                        pedido.Ubicacion = reader["ubicacion"].ToString();
                        pedido.FechaCompra = DateTime.ParseExact(reader["fechaCompra"].ToString(), "dd/MM/yyyy", null);
                        if (reader["fechaRecogida"] is DBNull)
                            pedido.FechaRecogida = DateTime.MinValue;
                        else
                            pedido.FechaRecogida = DateTime.ParseExact(reader["fechaRecogida"].ToString(), "dd/MM/yyyy", null);
                    }
                    uint producto = Convert.ToUInt32(reader["producto_id"]);
                    pedido.Productos[producto] = Convert.ToUInt32(reader["cantidad"]);
                }
                pedidos.Add(pedido);
            }

            return pedidos;
        }

        public static List<ENPedido> ReadAllOneOnly()
        {
            List<ENPedido> pedidos = new List<ENPedido>();

            using (SqlConnection connection = new SqlConnection(constring))
            {
                string query = @"SELECT pedido.id, ubicacion, fechaCompra, fechaRecogida, cantidad, producto_id 
                                FROM pedido 
                                JOIN productos_pedidos 
                                ON pedido.id = productos_pedidos.pedido_id";
                SqlCommand command = new SqlCommand(query, connection);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();


                while (reader.Read())
                {
                    ENPedido pedido = new ENPedido();
                    pedido.Id = Convert.ToUInt32(reader["id"]);
                    pedido.Ubicacion = reader["ubicacion"].ToString();
                    pedido.FechaCompra = DateTime.ParseExact(reader["fechaCompra"].ToString(), "dd/MM/yyyy", null);
                    if (reader["fechaRecogida"] is DBNull)
                        pedido.FechaRecogida = DateTime.MinValue;
                    else
                        pedido.FechaRecogida = DateTime.ParseExact(reader["fechaRecogida"].ToString(), "dd/MM/yyyy", null);

                    uint producto = Convert.ToUInt32(reader["producto_id"]);
                    pedido.Productos[producto] = Convert.ToUInt32(reader["cantidad"]);
                    pedidos.Add(pedido);
                }
            }

            return pedidos;
        }

        public bool Update(ENPedido pedido)
        {
            using (SqlConnection connection = new SqlConnection(constring))
            {
                string query = "UPDATE pedido SET ubicacion = @Ubicacion, fechaCompra = @FechaCompra, fechaRecogida = @FechaRecogida WHERE id = @Id;";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Ubicacion", pedido.Ubicacion);
                command.Parameters.AddWithValue("@FechaCompra", pedido.FechaCompra.ToString("dd/MM/yyyy"));
                command.Parameters.AddWithValue("@FechaRecogida", pedido.FechaRecogida.ToString("dd/MM/yyyy"));
                command.Parameters.AddWithValue("@Id", pedido.Id);

                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool Delete(ENPedido pedido)
        {
            using (SqlConnection connection = new SqlConnection(constring))
            {
                string query = "DELETE FROM pedido WHERE id = @Id;";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", pedido.Id);

                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }
    }
}

