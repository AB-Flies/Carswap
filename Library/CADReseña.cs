using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    class CADReseña
    {
        private static string constring = ConfigurationManager.ConnectionStrings["database"].ToString();

        public CADReseña() { }

        public bool Create(ENReseña resena, uint producto)
        {
            bool created = true;

            try
            {
                using (SqlConnection connection = new SqlConnection(constring))
                {
                    connection.Open();

                    string query = "insert into resena (contenido, calificacion, fecha, producto_id, usuario_id) values (@contenido, @calificacion, @fecha, @producto_id, @usuario_id)";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@contenido", resena.Contenido);
                    command.Parameters.AddWithValue("@calificacion", resena.Calificacion);
                    command.Parameters.AddWithValue("@fecha", resena.FechaCreacion.ToString("dd/MM/yyyy"));
                    command.Parameters.AddWithValue("@producto_id", (long)producto);
                    command.Parameters.AddWithValue("@usuario_id", (long)resena.Autor.Id);

                    if (command.ExecuteNonQuery() == 0)
                        created = false;
                }
            }
            catch (Exception ex)
            {
                created = false;
            }

            return created;
        }

        public bool Read(ENReseña resena)
        {
            bool read = true;

            try
            {
                using (SqlConnection connection = new SqlConnection(constring))
                {
                    connection.Open();

                    string query = "select * from resena where id = @id";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@id", (long)resena.Id);

                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        resena.Contenido = reader["contenido"].ToString();
                        resena.Calificacion = float.Parse(reader["calificacion"].ToString());
                        // resena.FechaCreacion = DateTime.Parse(reader["fecha"].ToString());
                        resena.FechaCreacion = DateTime.ParseExact(reader["fecha"].ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                        resena.Autor = new ENUsuario()
                        {
                            Id = Convert.ToUInt32(reader["usuario_id"])
                        };
                        if (!resena.Autor.ReadNombre())
                            read = false;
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

        static public List<ENReseña> ReadAll(uint producto)
        {
            List<ENReseña> lst = new List<ENReseña>();

            try
            {
                using (SqlConnection conn = new SqlConnection(constring))
                {
                    conn.Open();

                    string query = $"select id from resena where producto_id = {(long)producto}";

                    SqlCommand command = new SqlCommand(query, conn);

                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        ENReseña resena = new ENReseña()
                        {
                            Id = Convert.ToUInt32(reader["id"])
                        };

                        if (resena.Read())
                            lst.Add(resena);
                        else
                            throw new Exception($"No se ha leído correctamente la resena con el id {resena.Id}");
                    }
                }
            }
            catch (Exception ex)
            {
                lst = new List<ENReseña>();
            }

            return lst;
        }

        public bool Update(ENReseña resena)
        {
            bool updated = true;

            try
            {
                using (SqlConnection conn = new SqlConnection(constring))
                {
                    conn.Open();

                    string query = $"update resena set contenido = '{resena.Contenido}', calificacion = {resena.Calificacion} where id = {resena.Id}";

                    SqlCommand command = new SqlCommand(query, conn);

                    if (command.ExecuteNonQuery() == 0)
                        updated = false;
                }
            }
            catch (Exception ex)
            {
                updated = false;
            }

            return updated;
        }

        public bool Delete(ENReseña resena)
        {
            bool deleted = true;

            try
            {
                using (SqlConnection conn = new SqlConnection(constring))
                {
                    conn.Open();

                    string query = $"delete from resena where id = {resena.Id}";

                    SqlCommand consulta = new SqlCommand(query, conn);
                    if (consulta.ExecuteNonQuery() == 0)
                        deleted = false;
                }
            }
            catch (Exception ex)
            {
                deleted = false;
            }

            return deleted;
        }
    }
}