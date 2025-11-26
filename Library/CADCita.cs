using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;

namespace Library
{
    class CADCita
    {
        private static string connectionString = ConfigurationManager.ConnectionStrings["Database"].ToString();

        public bool Create(ENCita cita, uint usuario)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO Citas (fecha, ubicacion, motivo, usuario_id) VALUES (@Fecha, @Ubicacion, @Motivo, @Usuario)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Fecha", cita.Fecha);
                        cmd.Parameters.AddWithValue("@Ubicacion", cita.Ubicacion); ;
                        cmd.Parameters.AddWithValue("@Motivo", cita.Motivo);
                        cmd.Parameters.AddWithValue("@Usuario", usuario);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("No se pudo crear la cita: " + ex.Message);
                return false;
            }
        }

        public bool Read(ENCita cita)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM Citas WHERE id = @Id";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", cita.Id);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                cita.Fecha = reader.GetDateTime(reader.GetOrdinal("fecha"));
                                cita.Ubicacion = reader.GetString(reader.GetOrdinal("ubicacion"));
                                cita.Motivo = (ENCita.MotivoEnum)reader["motivo"];
                               
                                
                            }
                            else
                            {
                                return false; // No se encontró la cita
                            }
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("No se pudo mostrar la cita: " + ex.Message);
                return false;
            }
        }

        public bool Update(ENCita cita)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE Citas SET fecha = @Fecha, ubicacion = @Ubicacion, motivo = @Motivo, usuario = @Usuario WHERE id = @Id";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Fecha", cita.Fecha);
                        cmd.Parameters.AddWithValue("@Ubicacion", cita.Ubicacion);
                        cmd.Parameters.AddWithValue("@Motivo", cita.Motivo.ToString());
        
                        cmd.Parameters.AddWithValue("@id", cita.Id);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("No se pudo actualizar la cita: " + ex.Message);
                return false;
            }
        }

        public bool Delete(ENCita cita)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM Citas WHERE id = @Id";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", cita.Id);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("No se pudo eliminar la cita: " + ex.Message);
                return false;
            }
        }

        public List<ENCita> ReadAll()
        {
            List<ENCita> citas = new List<ENCita>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM cita";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ENCita cita = new ENCita()
                                {
                                    Id = Convert.ToUInt32(reader["id"]),
                                    Fecha = reader.GetDateTime(reader.GetOrdinal("fecha")),
                                    Ubicacion = reader.GetString(reader.GetOrdinal("ubicacion")),
                                    Motivo = (ENCita.MotivoEnum)reader["motivo"],
                                    // Asumiendo que ENCita tiene un constructor que acepta id

                                };
                                citas.Add(cita);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("No se pudo leer las citas: " + ex.Message);
            }
            return citas;
        }

        public static List<ENCita> ReadAll(uint usuario)
        {
            List<ENCita> citas = new List<ENCita>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = $"SELECT * FROM cita WHERE usuario_id = {(long)usuario} ORDER BY CONVERT(DATETIME, fecha, 103) DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ENCita cita = new ENCita()
                                {
                                    Id = Convert.ToUInt32(reader["id"]),
                                    Fecha = DateTime.ParseExact(reader["fecha"].ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture),
                                    Ubicacion = reader["ubicacion"].ToString(),
                                    Motivo = (ENCita.MotivoEnum)Enum.Parse(typeof(ENCita.MotivoEnum), reader["motivo"].ToString())
                                };
                                citas.Add(cita);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("No se pudo leer las citas: " + ex.Message);
            }
            return citas;
        }

    }
}
