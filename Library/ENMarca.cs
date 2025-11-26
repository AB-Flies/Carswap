using System.Collections.Generic;

namespace Library
{
    public class ENMarca
    {
        private string _marca;

        public string Marca
        {
            get
            {
                return _marca;
            }
            set
            {
                _marca = value;
            }
        }

        public ENMarca()
        {
            _marca = "";
        }

        public ENMarca(ENMarca other) {
            this.Marca = other.Marca;
        }
        public bool Create()
        {
            CADMarca aux = new CADMarca();
            return aux.Create(this);
        }
        public bool Delete()
        {
            CADMarca aux = new CADMarca();
            return aux.Delete(this);
        }
        static public List<ENMarca> ReadAll()
        {
            CADMarca cad = new CADMarca();

            return cad.ReadAll();
        }
    }
}