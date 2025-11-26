using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    public class ENUsuario
    {
        private uint id, codigoPostal;
        private string nombre, apellidos, direccion, correoElectronico, telefono, contraseña;
        private List<ENPedido> pedidos;
        private List<ENCita> citas;
        private List<ENSeguro> seguros;
        private List<ENRenting> rentings;
        private List<ENReserva> reservas;
        private ENCarrito carrito;
        private DateTime fechaNacimiento;

        public uint Id { get { return id; } set { id = value; } }
        public uint CodigoPostal { get { return codigoPostal; } set { codigoPostal = value; } }

        public string Nombre { get { return nombre; } set { nombre = value; } }
        public string Apellidos { get { return apellidos; } set { apellidos = value; } }
        public string Direccion { get { return direccion; } set { direccion = value; } }
        public string CorreoElectronico { get { return correoElectronico; } set { correoElectronico = value; } }
        public string Telefono { get { return telefono; } set { telefono = value; } }
        public ENCarrito Carrito { get { return carrito; } set { carrito = value; } }

        public List<ENPedido> Pedidos { get { return pedidos; } set { pedidos = value; } }
        public List<ENCita> Citas { get { return citas; } set { citas = value; } }
        public List<ENSeguro> Seguros { get { return seguros; } set { seguros = value; } }
        public List<ENRenting> Rentings { get { return rentings; } set { rentings = value; } }
        public List<ENReserva> Reservas { get { return reservas; } set { reservas = value; } }
        public DateTime FechaNacimiento { get => fechaNacimiento; set => fechaNacimiento = value; }
        public string Contraseña { get => contraseña; set => contraseña = value; }

        public ENUsuario()
        {
            id = 0;
            codigoPostal = 0;
            nombre = "";
            apellidos = "";
            direccion = "";
            correoElectronico = "";
            telefono = "";
            contraseña = "";
            pedidos = new List<ENPedido>();
            citas = new List<ENCita>();
            seguros = new List<ENSeguro>();
            rentings = new List<ENRenting>();
            reservas = new List<ENReserva>();
            carrito = new ENCarrito();
            fechaNacimiento = new DateTime();
        }

        public ENUsuario(ENUsuario usuarioOriginal)
        {
            id = usuarioOriginal.id;
            codigoPostal = usuarioOriginal.codigoPostal;
            nombre = usuarioOriginal.nombre;
            apellidos = usuarioOriginal.apellidos;
            direccion = usuarioOriginal.direccion;
            correoElectronico = usuarioOriginal.correoElectronico;
            telefono = usuarioOriginal.telefono;
            pedidos = new List<ENPedido>(usuarioOriginal.pedidos);
            citas = new List<ENCita>(usuarioOriginal.citas);
            seguros = new List<ENSeguro>(usuarioOriginal.seguros);
            rentings = new List<ENRenting>(usuarioOriginal.rentings);
            reservas = new List<ENReserva>(usuarioOriginal.reservas);
            carrito = new ENCarrito(usuarioOriginal.carrito);
            fechaNacimiento = new DateTime(usuarioOriginal.FechaNacimiento.Ticks);
            contraseña = usuarioOriginal.contraseña;
        }

        public bool Create(ENCarrito carrito = null)
        {
            CADUsuario aux = new CADUsuario();
            return aux.Create(this, carrito);
        }

        public bool Update()
        {
            CADUsuario aux = new CADUsuario();
            return aux.Update(this);
        }

        public bool Delete()
        {
            CADUsuario aux = new CADUsuario();
            return aux.Delete(this);
        }

        public bool Read()
        {
            CADUsuario aux = new CADUsuario();
            return aux.Read(this);
        }

        public bool ReadNombre()
        {
            CADUsuario aux = new CADUsuario();
            return aux.ReadNombre(this);
        }

        static public bool GetId(string email, out uint id)
        {
            return CADUsuario.GetId(email, out id);
        }

        static public bool GetContraseña(uint id, out string contraseña)
        {
            return CADUsuario.GetContraseña(id, out contraseña);
        }
        static public bool GetContraseña(string email, out string contraseña)
        {
            return CADUsuario.GetContraseña(email, out contraseña);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path">La ruta absoluta a la carpeta usuarios, el valor debería ser <code>Server.MapPath("~/assets/images/usuarios/")</code></param>
        /// <returns></returns>
        public string Imagen(string path)
        {
            string[] extensiones = { "jpg", "png", "jpeg" };
            foreach (string extension in extensiones)
            {
                if (File.Exists($"{path}/{Id}.{extension}"))
                    return $"{path}/{Id}.{extension}";
            }
            return null;
        }
    }
}
