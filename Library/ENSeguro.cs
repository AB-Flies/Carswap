using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    public class ENSeguro
    {
        private uint _id;
        private _tipoSeguroEnum _tipoSeguro;
        private DateTime _fechaContratacion;
        private float _precio;
        private ENProducto _producto;

        public enum _tipoSeguroEnum
        {
            Basico,
            Estandar,
            TodoRiesgo
        }
        public ENProducto Producto
        {
            get { return _producto; }
            set { _producto = value; }
        }
        public uint Id
        {
            get
            {
                return _id;
            }
            set
            {
                _id = value;
            }
        }
        public float Precio
        {
            get
            {
                return _precio;
            }
            set
            {
                _precio = value;
            }
        }
        public _tipoSeguroEnum TipoSeguro
        {
            get
            {
                return _tipoSeguro;
            }
            set
            {
                _tipoSeguro = value;
            }
        }

        public DateTime FechaContratacion
        {
            get
            {
                return _fechaContratacion;
            }
            set
            {
                _fechaContratacion = value;
            }
        }


        public ENSeguro()
        {
            Id = 0;
            Precio = 0.0f;
            FechaContratacion = DateTime.MinValue;

            TipoSeguro = 0;
        }

        public ENSeguro(int id, float precio, DateTime fechaContratacion, ENProducto producto, _tipoSeguroEnum tipoSeguro)
        {
            Id = (uint)id;
            Precio = precio;
            FechaContratacion = fechaContratacion;

            TipoSeguro = tipoSeguro;
        }

        public bool Create(uint usuario)
        {
            CADSeguro cadSeguro = new CADSeguro();
            return cadSeguro.Create(this, usuario);
        }

        public bool Read()
        {
            CADSeguro cadSeguro = new CADSeguro();
            return cadSeguro.Read(this);
        }

        public bool Update()
        {
            CADSeguro cadSeguro = new CADSeguro();
            return cadSeguro.Update(this);
        }

        public bool Delete()
        {
            CADSeguro cadSeguro = new CADSeguro();
            return cadSeguro.Delete(this);
        }

        static public List<ENSeguro> ReadAll()
        {
            CADSeguro cadSeguro = new CADSeguro();
            return cadSeguro.ReadAll();
        }

        static public List<ENSeguro> ReadAll(uint usuario)
        {
            CADSeguro cadSeguro = new CADSeguro();
            return cadSeguro.ReadAll(usuario);
        }
    }
}
