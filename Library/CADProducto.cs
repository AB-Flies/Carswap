using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    class CADProducto
    {
        private static string constring = ConfigurationManager.ConnectionStrings["database"].ToString();

        public CADProducto() { }

        public bool Create(ENProducto prod)
        {
            bool created = true;

            try
            {
                using (SqlConnection connection = new SqlConnection(constring))
                {
                    connection.Open();

                    string query = $"select nombre from marca where nombre = '{prod.Marca.Marca}'";
                    SqlCommand command = new SqlCommand(query, connection);
                    if (command.ExecuteNonQuery() == 0)
                        command.CommandText = $"insert into marca (nombre) values ('{prod.Marca.Marca}')";

                    command.CommandText = $"select nombre from tipoProducto where nombre = '{prod.Tipo.Tipo}'";
                    if (command.ExecuteNonQuery() == 0)
                        command.CommandText = $"insert into tipoProducto (nombre) values ('{prod.Tipo.Tipo}')";


                    command.CommandText = @"INSERT INTO producto (stock, rentStock, nombre, descripcion, descripcionCorta, tipoProducto, marca, precio)
                                                VALUES (@stock, @rentStock, @nombre, @descripcion, @descripcionCorta, @tipoProducto, @marca, @precio)";

                    command.Parameters.AddWithValue("@stock", (long)prod.Stock);
                    command.Parameters.AddWithValue("@rentStock", (long)prod.RentStock);
                    command.Parameters.AddWithValue("@nombre", prod.Nombre);
                    command.Parameters.AddWithValue("@descripcion", prod.Descripcion);
                    command.Parameters.AddWithValue("@descripcionCorta", prod.DescripcionCorta);
                    command.Parameters.AddWithValue("@tipoProducto", prod.Tipo.Tipo);
                    command.Parameters.AddWithValue("@marca", prod.Marca.Marca);
                    command.Parameters.AddWithValue("@precio", prod.Precio);


                    if (command.ExecuteNonQuery() == 0)
                        created = false;

                    foreach (ENReseña reseña in prod.Reseñas)
                    {
                        if (!reseña.Create(prod.Id))
                            throw new Exception("No se ha podido crear la reseña con el id " + reseña.Id);
                    }
                }
            }
            catch (Exception ex)
            {
                created = false;
            }

            return created;
        }


        public bool Read(ENProducto prod, bool readReseñas)
        {
            bool read = true;

            try
            {
                using (SqlConnection connection = new SqlConnection(constring))
                {
                    connection.Open();

                    string query = $"select * from producto where id = @id";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@id", (long)prod.Id);

                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        prod.Stock = Convert.ToUInt32(reader["stock"]);
                        prod.RentStock = Convert.ToUInt32(reader["rentStock"]);
                        prod.Nombre = reader["nombre"].ToString();
                        prod.Descripcion = reader["descripcion"].ToString();
                        prod.DescripcionCorta = reader["descripcionCorta"].ToString();
                        prod.Tipo = new ENTipoProducto()
                        {
                            Tipo = reader["tipoProducto"].ToString()
                        };
                        prod.Marca = new ENMarca()
                        {
                            Marca = reader["marca"].ToString()
                        };
                        prod.Precio = float.Parse(reader["precio"].ToString());

                        if (readReseñas)
                            prod.Reseñas = ENReseña.ReadAll(prod.Id);
                    }
                    else
                        read = false;
                }
            }
            catch (Exception ex)
            {
                read = false;
            }

            return read;
        }

        public bool Update(ENProducto prod)
        {
            bool updated = true;

            try
            {
                using (SqlConnection connection = new SqlConnection(constring))
                {
                    connection.Open();

                    string query = $@"UPDATE producto 
                                        SET  
                                            stock = {prod.Stock},
                                            rentStock = {prod.RentStock},
                                            nombre = '{prod.Nombre}',
                                            descripcion = '{prod.Descripcion}',
                                            descripcionCorta = '{prod.DescripcionCorta}',
                                            tipoProducto = '{prod.Tipo.Tipo}',
                                            marca = '{prod.Marca.Marca}',
                                            precio = {prod.Precio}
                                        WHERE id = {prod.Id}";

                    SqlCommand command = new SqlCommand(query, connection);

                    if (command.ExecuteNonQuery() == 0)
                        updated = false;

                    List<ENReseña> lst = ENReseña.ReadAll(prod.Id);
                    foreach (ENReseña reseña in lst)
                    {
                        if (!reseña.Delete())
                            throw new Exception("No se ha podido eliminar la reseña con id " + reseña.Id);
                    }
                    foreach (ENReseña reseña in prod.Reseñas)
                    {
                        if (!reseña.Create(prod.Id))
                            throw new Exception("No se ha podido crear la reseña con id " + reseña.Id);
                    }
                }
            }
            catch (Exception ex)
            {
                updated = false;
            }

            return updated;
        }

        public bool Delete(ENProducto producto)
        {
            bool deleted = true;

            try
            {
                using (SqlConnection connection = new SqlConnection(constring))
                {
                    connection.Open();

                    string sql = @"DELETE FROM producto WHERE Id = @Id";

                    SqlCommand command = new SqlCommand(sql, connection);
                    command.Parameters.AddWithValue("@Id", (long)producto.Id);

                    if (command.ExecuteNonQuery() == 0)
                    {
                        deleted = false;
                    }
                }
            }
            catch (Exception ex)
            {
                deleted = false;
            }

            return deleted;
        }


        static public List<ENProducto> ReadAll()
        {
            List<ENProducto> lst = new List<ENProducto>();

            try
            {
                using (SqlConnection conn = new SqlConnection(constring))
                {
                    conn.Open();

                    string query = $"select * from producto";

                    SqlCommand command = new SqlCommand(query, conn);

                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        ENProducto prod = new ENProducto()
                        {
                            Id = Convert.ToUInt32(reader["id"])
                        };

                        prod.Stock = Convert.ToUInt32(reader["stock"]);
                        prod.RentStock = Convert.ToUInt32(reader["rentStock"]);
                        prod.Nombre = reader["nombre"].ToString();
                        prod.Tipo = new ENTipoProducto()
                        {
                            Tipo = reader["tipoProducto"].ToString()
                        };
                        prod.Marca = new ENMarca()
                        {
                            Marca = reader["marca"].ToString()
                        };
                        prod.Precio = float.Parse(reader["precio"].ToString());

                        lst.Add(prod);
                    }
                }
            }
            catch (Exception ex)
            {
                lst = new List<ENProducto>();
            }

            return lst;
        }

        static public List<ENProducto> ReadAllConCalificaciones()
        {
            List<ENProducto> lst = new List<ENProducto>();

            try
            {
                using (SqlConnection conn = new SqlConnection(constring))
                {
                    conn.Open();

                    string query = $@"SELECT producto.id, stock, rentStock, nombre, tipoProducto, marca, precio, calificacion 
                                      FROM producto 
                                      JOIN resena 
                                      ON resena.producto_id = producto.id";

                    SqlCommand command = new SqlCommand(query, conn);

                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        ENProducto prod = new ENProducto()
                        {
                            Id = Convert.ToUInt32(reader["id"])
                        };

                        if (lst.Count == 0 || lst.Last().Id != prod.Id)
                        {
                            prod.Stock = Convert.ToUInt32(reader["stock"]);
                            prod.RentStock = Convert.ToUInt32(reader["rentStock"]);
                            prod.Nombre = reader["nombre"].ToString();
                            prod.Tipo = new ENTipoProducto()
                            {
                                Tipo = reader["tipoProducto"].ToString()
                            };
                            prod.Marca = new ENMarca()
                            {
                                Marca = reader["marca"].ToString()
                            };
                            prod.Precio = float.Parse(reader["precio"].ToString());

                            lst.Add(prod);
                        }


                        ENReseña reseña = new ENReseña()
                        {
                            Calificacion = float.Parse(reader["calificacion"].ToString())
                        };

                        lst.Last().Reseñas.Add(reseña);
                    }
                }
            }
            catch (Exception ex)
            {
                lst = new List<ENProducto>();
            }

            return lst;
        }
    }
}
