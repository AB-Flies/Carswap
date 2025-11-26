using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    public class ENRenting
    {
        /*
         * Atributos de un renting:
         * -ID
         * -Precio
         * -Producto
         * -Fecha inicio
         * -Temporalidad
         * -Comprador
         * 
         */

        private uint id;
        private float precio;
        private ENProducto producto;
        private DuracionRenting duracion;
        private DateTime fechaInicio;

        public uint Id
        {
            get { return id; }
            set { id = value; }
        }

        public float Precio
        {
            get { return precio; }
            set { precio = value; }
        }

        public ENProducto Producto
        {
            get { return producto; }
            set { producto = value; }
        }

        public DuracionRenting Duracion
        {
            get { return duracion; }
            set { duracion = value; }
        }

        public DateTime FechaInicio
        {
            get { return fechaInicio; }
            set { fechaInicio = value; }
        }

        public enum DuracionRenting
        {
            Mensual,
            Trimestral,
            Semestral,
            Anual
        }

        public ENRenting()
        {
            Id = 0;
            Precio = 0.0f;
            Duracion = 0;//Por defecto se establece mensual
            Producto = null;
            FechaInicio = DateTime.MinValue;

        }


        public ENRenting(uint id, float precio, ENProducto producto, ENUsuario comprador, DuracionRenting duracion, DateTime fechaInicio)
        {
            Id = id;
            Precio = precio;
            Producto = producto;
            Duracion = duracion;
            FechaInicio = fechaInicio;
        }

        public bool Create(uint usuarioId)
        {
            CADRenting cadRenting = new CADRenting();
            return cadRenting.Create(this, usuarioId);
        }

        public bool Read()
        {
            CADRenting cadRenting = new CADRenting();
            return cadRenting.Read(this);
        }


        public bool Update()
        {
            CADRenting cadRenting = new CADRenting();
            return cadRenting.Update(this);
        }

        public bool Delete()
        {
            CADRenting cadRenting = new CADRenting();
            return cadRenting.Delete(this); // Suponiendo que la clase CADRenting tenga un método Delete que reciba el ID del renting a eliminar
        }


        public static List<ENRenting> ReadAll()
        {
            return CADRenting.ReadAll();
        }

        public static List<ENRenting> ReadAll(uint usuario)
        {
            return CADRenting.ReadAll(usuario);
        }
    }
}
