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
    class CADUsuario
    {
        private static string constring = ConfigurationManager.ConnectionStrings["database"].ToString();
        public CADUsuario() { }

        public bool Create(ENUsuario usuario, ENCarrito carrito)
        {
            bool cambiado = true;
            string query = "select * from usuario";

            DataSet ds = new DataSet();
            DataTable table = null;
            DataRow row;

            SqlConnection conn = new SqlConnection(constring);
            SqlDataAdapter adapter = null;
            SqlCommandBuilder cbuilder = null;

            try
            {
                adapter = new SqlDataAdapter(query, conn);
                adapter.Fill(ds, "usuario");

                table = ds.Tables["usuario"];

                row = table.NewRow();
                row["correoElectronico"] = usuario.CorreoElectronico;
                row["contraseña"] = usuario.Contraseña;
                row["codigoPostal"] = usuario.CodigoPostal;
                row["direccion"] = usuario.Direccion;
                row["nombre"] = usuario.Nombre;
                row["apellidos"] = usuario.Apellidos;
                row["fechaNacimiento"] = usuario.FechaNacimiento.ToString("dd/MM/yyyy");
                row["telefono"] = usuario.Telefono;

                table.Rows.Add(row);

                cbuilder = new SqlCommandBuilder(adapter);
                if (adapter.Update(ds, "usuario") == 0)
                    cambiado = false;
                else
                {
                    adapter = new SqlDataAdapter($"select id from usuario where correoElectronico = '{usuario.CorreoElectronico}'", conn);
                    adapter.Fill(ds, "newId");
                    carrito.AddOwner(Convert.ToUInt32(ds.Tables["newId"].Rows[0][0]));
                } 
            }
            catch (Exception ex)
            {
                cambiado = false;
                Debug.WriteLine(ex.Message);
            }
            finally
            {
                conn.Close();
                adapter?.Dispose();
                ds?.Dispose();
                table?.Dispose();
                cbuilder?.Dispose();
            }

            /*Iter(usuario.Rentings, "Create", usuario.Id);
            Iter(usuario.Seguros, "Create", usuario.Id);
            Iter(usuario.Pedidos, "Create", usuario.Id);
            Iter(usuario.Citas, "Create", usuario.Id);*/

            if (carrito == null)
                usuario.Carrito.Create(usuario.Id);
            else
            {
                usuario.Carrito = carrito;
                carrito.AddOwner(usuario.Id);
            }

            return cambiado;
        }

        public bool Update(ENUsuario usuario)
        {
            bool cambiado = true;
            string query = $"select * from usuario where id = {usuario.Id}";

            DataSet ds = new DataSet();
            DataRow row;

            SqlConnection conn = new SqlConnection(constring);
            SqlDataAdapter adapter = null;
            SqlCommandBuilder cbuilder = null;

            try
            {
                adapter = new SqlDataAdapter(query, conn);
                adapter.Fill(ds, "usuario");

                if (ds.Tables["usuario"].Rows.Count == 0)
                    throw new Exception("La fila con el identificador " + usuario.Id + " no existe en la tabla usuario");

                row = ds.Tables["usuario"].Rows[0];
                row["correoElectronico"] = usuario.CorreoElectronico;
                row["contraseña"] = usuario.Contraseña;
                row["codigoPostal"] = usuario.CodigoPostal;
                row["direccion"] = usuario.Direccion;
                row["nombre"] = usuario.Nombre;
                row["apellidos"] = usuario.Apellidos;
                row["fechaNacimiento"] = usuario.FechaNacimiento.ToString("dd/MM/yyyy");
                row["telefono"] = usuario.Telefono;

                cbuilder = new SqlCommandBuilder(adapter);
                if (adapter.Update(ds, "usuario") == 0)
                    cambiado = false;
            }
            catch (Exception ex)
            {
                cambiado = false;
                Debug.WriteLine(ex.Message);
            }
            finally
            {
                conn.Close();
                adapter?.Dispose();
                ds?.Dispose();
                cbuilder?.Dispose();
            }

            ENUsuario prev = new ENUsuario();
            prev.Id = usuario.Id;
            prev.Read();

            /*updateIter(usuario.Rentings, prev.Rentings, usuario.Id);
            updateIter(usuario.Pedidos, prev.Pedidos, usuario.Id);
            updateIter(usuario.Seguros, prev.Seguros, usuario.Id);
            updateIter(usuario.Citas, prev.Citas, usuario.Id);*/

            if (usuario.Carrito.Read())
                usuario.Carrito.Update();
            else
                usuario.Carrito.Create(usuario.Id);

            return cambiado;
        }

        private void updateIter<T>(List<T> newList, List<T> prevList, uint userId)
        {
            if (newList.Count == 0 && prevList.Count == 0)
                return;

            Type type;
            if (newList.Count == 0)
                type = prevList.First().GetType();
            else
                type = newList.First().GetType();

            PropertyInfo idProp = type.GetProperty("Id");
            MethodInfo UpdateMethod = type.GetMethod("Update");
            MethodInfo DeleteMethod = type.GetMethod("Delete");
            MethodInfo CreateMethod = type.GetMethod("Create", new Type[] { typeof(uint) });

            if (idProp == null || UpdateMethod == null || DeleteMethod == null || CreateMethod == null)
                throw new ArgumentException("El tipo " + type.ToString() + " no es válido");

            foreach (T renting in newList)
            {
                if (prevList.Exists(prevRenting => idProp.GetValue(prevRenting) == idProp.GetValue(renting)))
                {
                    prevList.RemoveAll(prevRenting => idProp.GetValue(prevRenting) == idProp.GetValue(renting));
                    UpdateMethod.Invoke(renting, null);
                }
                else
                    CreateMethod.Invoke(renting, new object[] { userId });
            }

            foreach (T renting in prevList)
            {
                DeleteMethod.Invoke(renting, null);
            }
        }

        public bool Delete(ENUsuario usuario) {
            bool borrado = true;
            string query = $"select * from usuario where id = {usuario.Id}";

            DataSet ds = new DataSet();
            DataRow row;

            SqlConnection conn = new SqlConnection(constring);
            SqlDataAdapter adapter = null;
            SqlCommandBuilder cbuilder = null;

            try
            {
                adapter = new SqlDataAdapter(query, conn);
                adapter.Fill(ds, "usuario");

                if (ds.Tables["usuario"].Rows.Count == 0)
                    throw new Exception("La fila con el identificador " + usuario.Id + " no existe en la tabla usuario");

                row = ds.Tables["usuario"].Rows[0];
                row.Delete();

                cbuilder = new SqlCommandBuilder(adapter);
                if (adapter.Update(ds, "usuario") == 0)
                    borrado = false;
            }
            catch (Exception ex)
            {
                borrado = false;
                Debug.WriteLine(ex.Message);
            }
            finally
            {
                conn.Close();
                adapter?.Dispose();
                ds?.Dispose();
                cbuilder?.Dispose();
            }

            return borrado;
        }

        public bool Read(ENUsuario usuario)
        {
            bool leido = true;
            string query = $"select * from usuario where id = {usuario.Id}";

            DataSet ds = new DataSet();
            DataRow row;

            SqlConnection conn = new SqlConnection(constring);
            SqlDataAdapter adapter = null;

            try
            {
                adapter = new SqlDataAdapter(query, conn);
                adapter.Fill(ds, "usuario");

                if (ds.Tables["usuario"].Rows.Count == 0)
                    throw new Exception("La fila con el identificador " + usuario.Id + " no existe en la tabla usuario");

                row = ds.Tables["usuario"].Rows[0];
                usuario.CorreoElectronico = (string)row["correoElectronico"];
                usuario.Contraseña = (string)row["contraseña"];
                usuario.CodigoPostal = Convert.ToUInt32(row["codigoPostal"]);
                usuario.Direccion = (string)row["direccion"];
                usuario.Nombre = (string)row["nombre"];
                usuario.Apellidos = (string)row["apellidos"];
                usuario.FechaNacimiento = DateTime.ParseExact((string)row["fechaNacimiento"], "dd/MM/yyyy", null);
                usuario.Telefono = (string)row["telefono"];
            }
            catch (Exception ex)
            {
                leido = false;
                Debug.WriteLine(ex.Message);
            }
            finally
            {
                conn.Close();
                ds?.Dispose();
                adapter?.Dispose();
            }

             usuario.Rentings = ENRenting.ReadAll(usuario.Id);
             usuario.Seguros = ENSeguro.ReadAll(usuario.Id);
             usuario.Pedidos = ENPedido.ReadAll(usuario.Id);
             usuario.Citas = ENCita.ReadAll(usuario.Id);

            uint id;
            if (!ENCarrito.GetId(usuario.Id, out id))
                throw new Exception("Esto no debería pasar");
            usuario.Carrito.Id = id;
            if (!usuario.Carrito.Read())
                throw new Exception("Esto no debería pasar");

            return leido;
        }

        public bool ReadNombre(ENUsuario usuario)
        {
            bool leido = true;
            string query = $"select nombre, apellidos from usuario where id = {usuario.Id}";

            DataSet ds = new DataSet();
            DataRow row;

            SqlConnection conn = new SqlConnection(constring);
            SqlDataAdapter adapter = null;

            try
            {
                adapter = new SqlDataAdapter(query, conn);
                adapter.Fill(ds, "usuario");

                if (ds.Tables["usuario"].Rows.Count == 0)
                    throw new Exception("La fila con el identificador " + usuario.Id + " no existe en la tabla usuario");

                row = ds.Tables["usuario"].Rows[0];
                usuario.Nombre = (string)row["nombre"];
                usuario.Apellidos = (string)row["apellidos"];
            }
            catch (Exception ex)
            {
                leido = false;
                Debug.WriteLine(ex.Message);
            }
            finally
            {
                conn.Close();
                ds?.Dispose();
                adapter?.Dispose();
            }

            return leido;
        }

        static public bool GetId(string email, out uint id)
        {
            string query = $"select id from usuario where correoElectronico = '{email}'";
            bool leido = true;
            id = 0;

            DataSet ds = new DataSet();

            SqlConnection conn = new SqlConnection(constring);
            SqlDataAdapter adapter = null;

            try
            {
                adapter = new SqlDataAdapter(query, conn);
                adapter.Fill(ds, "usuario");

                if (ds.Tables["usuario"].Rows.Count == 0)
                    leido = false;
                else
                    id = Convert.ToUInt32(ds.Tables["usuario"].Rows[0]["id"]);
            }
            catch (Exception ex)
            {
                leido = false;
                Debug.WriteLine(ex.Message);
            }
            finally
            {
                conn.Close();
                ds?.Dispose();
                adapter?.Dispose();
            }

            return leido;
        }

        static public bool GetContraseña(uint id, out string contraseña)
        {
            string query = $"select contraseña from usuario where id = {id}";
            bool leido = true;
            contraseña = "";

            DataSet ds = new DataSet();

            SqlConnection conn = new SqlConnection(constring);
            SqlDataAdapter adapter = null;

            try
            {
                adapter = new SqlDataAdapter(query, conn);
                adapter.Fill(ds, "usuario");

                if (ds.Tables["usuario"].Rows.Count == 0)
                    leido = false;
                else
                    contraseña = Convert.ToString(ds.Tables["usuario"].Rows[0]["contraseña"]);
            }
            catch (Exception ex)
            {
                leido = false;
                Debug.WriteLine(ex.Message);
            }
            finally
            {
                conn.Close();
                ds?.Dispose();
                adapter?.Dispose();
            }

            return leido;
        }
        
        static public bool GetContraseña(string email, out string contraseña)
        {
            string query = $"select contraseña from usuario where correoElectronico = '{email}'";
            bool leido = true;
            contraseña = "";

            DataSet ds = new DataSet();

            SqlConnection conn = new SqlConnection(constring);
            SqlDataAdapter adapter = null;

            try
            {
                adapter = new SqlDataAdapter(query, conn);
                adapter.Fill(ds, "usuario");

                if (ds.Tables["usuario"].Rows.Count == 0)
                    leido = false;
                else
                    contraseña = Convert.ToString(ds.Tables["usuario"].Rows[0]["contraseña"]);
            }
            catch (Exception ex)
            {
                leido = false;
                Debug.WriteLine(ex.Message);
            }
            finally
            {
                conn.Close();
                ds?.Dispose();
                adapter?.Dispose();
            }

            return leido;
        }

        /// <summary>
        /// Aplica el método pasado como argumento a cada uno de los elementos de la lista con los argumentos pasados como parámetro
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <param name="methodName"></param>
        /// <param name="args"></param>
        private void Iter<T> (List<T> list, string methodName, params object[] args) 
        {
            if (list.Count == 0) return;

            Type elementType = list.First().GetType();

            Type[] argTypes = new Type[args.Length];
            for (int i = 0; i < args.Length; i++)
            {
                argTypes[i] = args[i].GetType();
            }
            
            MethodInfo method = elementType.GetMethod(methodName, argTypes);

            if (method == null) return; 
            
            foreach (T element in list)
            {
                method.Invoke(element, args);
            }
        }
    }
}
