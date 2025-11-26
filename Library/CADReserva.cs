using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    class CADReserva
    {
        private static string constring = ConfigurationManager.ConnectionStrings["database"].ToString();

        public CADReserva() { }

        public bool Create(ENReserva reserva, uint usuario)
        {
            bool cambiado = true;
            string query = "select * from reserva";

            DataSet ds = new DataSet();
            DataTable table = null;
            DataRow row;

            SqlConnection conn = new SqlConnection(constring);
            SqlDataAdapter adapter = null;
            SqlCommandBuilder cbuilder = null;

            try
            {
                adapter = new SqlDataAdapter(query, conn);
                adapter.Fill(ds, "reserva");

                table = ds.Tables["reserva"];

                row = table.NewRow();
                row["usuario_id"] = usuario;
                row["producto_id"] = reserva?.Producto.Id;
                row["fecha"] = reserva.Fecha.ToString("dd/MM/yyyy");
                row["estado"] = reserva.Estado.ToString();

                table.Rows.Add(row);

                cbuilder = new SqlCommandBuilder(adapter);
                if (adapter.Update(ds, "usuario") == 0)
                    cambiado = false;
            }
            catch (Exception ex)
            {
                cambiado = false;
            }
            finally
            {
                conn.Close();
                adapter?.Dispose();
                ds?.Dispose();
                table?.Dispose();
                cbuilder?.Dispose();
            }

            return cambiado;
        }

        public bool Update(ENReserva reserva)
        {
            bool cambiado = true;
            string query = $"select * from reserva where id = {reserva.Id}";

            DataSet ds = new DataSet();
            DataRow row;

            SqlConnection conn = new SqlConnection(constring);
            SqlDataAdapter adapter = null;
            SqlCommandBuilder cbuilder = null;

            try
            {
                adapter = new SqlDataAdapter(query, conn);
                adapter.Fill(ds, "reserva");

                row = ds.Tables["reserva"].Rows[0];

                row["producto_id"] = reserva?.Producto.Id;
                row["fecha"] = reserva.Fecha.ToString("dd/MM/yyyy");
                row["estado"] = reserva.Estado.ToString();

                cbuilder = new SqlCommandBuilder(adapter);
                if (adapter.Update(ds, "usuario") == 0)
                    cambiado = false;
            }
            catch (Exception ex)
            {
                cambiado = false;
            }
            finally
            {
                conn.Close();
                adapter?.Dispose();
                ds?.Dispose();
                cbuilder?.Dispose();
            }

            return cambiado;
        }

        public bool Delete(ENReserva reserva)
        {
            bool cambiado = true;
            string query = $"select * from reserva where id = {reserva.Id}";

            DataSet ds = new DataSet();
            DataRow row;

            SqlConnection conn = new SqlConnection(constring);
            SqlDataAdapter adapter = null;
            SqlCommandBuilder cbuilder = null;

            try
            {
                adapter = new SqlDataAdapter(query, conn);
                adapter.Fill(ds, "reserva");

                row = ds.Tables["reserva"].Rows[0];
                row.Delete();

                cbuilder = new SqlCommandBuilder(adapter);
                if (adapter.Update(ds, "usuario") == 0)
                    cambiado = false;
            }
            catch (Exception ex)
            {
                cambiado = false;
            }
            finally
            {
                conn.Close();
                adapter?.Dispose();
                ds?.Dispose();
                cbuilder?.Dispose();
            }

            return cambiado;
        }

        public bool Read(ENReserva reserva)
        {
            bool leido = true;
            string query = $"select * from reserva where id = {reserva.Id}";

            DataSet ds = new DataSet();
            DataRow row;

            SqlConnection conn = new SqlConnection(constring);
            SqlDataAdapter adapter = null;

            try
            {
                adapter = new SqlDataAdapter(query, conn);
                adapter.Fill(ds, "reserva");

                row = ds.Tables["reserva"].Rows[0];

                reserva.Producto = new ENProducto()
                {
                    Id = Convert.ToUInt32(row["producto_id"])
                };
                reserva.Fecha = DateTime.ParseExact((string)row["fecha"], "dd/MM/yyyy", CultureInfo.InvariantCulture);
                reserva.Estado = (ENReserva.EstadoEnum)Enum.Parse(typeof(ENReserva.EstadoEnum), (string)row["estado"]);
            }
            catch (Exception ex)
            {
                leido = false;
            }
            finally
            {
                conn.Close();
                adapter?.Dispose();
                ds?.Dispose();
            }

            return leido;
        }
    }
}
