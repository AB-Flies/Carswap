using System.Collections.Generic;

namespace Library
{
    public class ENTipoProducto
    {
        private string _tipo;

        public string Tipo
        {
            get
            {
                return _tipo;
            }
            set
            {
                _tipo = value;
            }
        }

        public ENTipoProducto()
        {
            Tipo = "";
        }

        public ENTipoProducto(string tipo)
        {
            this.Tipo = tipo;
        }

        public ENTipoProducto(ENTipoProducto other)
        {
            this.Tipo = other.Tipo;
        }

        public bool Create()
        {
            CADTipoProducto aux = new CADTipoProducto();
            return aux.Create(this);
        }
        public bool Delete()
        {
            CADTipoProducto aux = new CADTipoProducto();
            return aux.Delete(this);
        }
        static public List<ENTipoProducto> ReadAll()
        {
            CADTipoProducto cad = new CADTipoProducto();
            return cad.ReadAll();
        }
    }
}