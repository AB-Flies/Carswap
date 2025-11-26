using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    public class ENProducto
    {
        private uint _id;
        private uint _stock, _rentStock;
        private string _nombre;
        private string _descripcion;
        private string _descripcionCorta;
        private List<ENReseña> _reseñas;
        private ENTipoProducto _tipo;
        private ENMarca _marca;
        private float _precio;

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

        public uint Stock
        {
            get
            {
                return _stock;
            }
            set
            {
                _stock = value;
            }
        }

        public string Nombre
        {
            get
            {
                return _nombre;
            }
            set
            {
                _nombre = value;
            }
        }

        public string Descripcion
        {
            get
            {
                return _descripcion;
            }
            set
            {
                _descripcion = value;
            }
        }

        public List<ENReseña> Reseñas
        {
            get
            {
                return _reseñas;
            }
            set
            {
                _reseñas = value;
            }
        }

        public ENTipoProducto Tipo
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

        public ENMarca Marca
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

        public float Precio { get => _precio; set => _precio = value; }
        public uint RentStock { get => _rentStock; set => _rentStock = value; }
        public string DescripcionCorta { get => _descripcionCorta; set => _descripcionCorta = value; }

        public ENProducto()
        {
            _id = 0;
            _stock = 0;
            _precio = 1;
            _rentStock = 0;
            _nombre = "";
            _descripcion = "";
            _descripcionCorta = "";
            _tipo = null;
            _reseñas = new List<ENReseña>();
            _marca = null;
        }

        public ENProducto(ENProducto other) : this()
        {
            if (other == null) return;
            this.Id = other.Id;
            this.Stock = other.Stock;
            this.Nombre = other.Nombre;
            this.Precio = other.Precio;
            this.RentStock = other.RentStock;
            this.Descripcion = other.Descripcion;
            this.Tipo = other.Tipo;
            this.DescripcionCorta = other.DescripcionCorta;
            this.Reseñas = other.Reseñas;
            this.Marca = other.Marca;
        }

        public bool Create()
        {
            CADProducto cad = new CADProducto();
            return cad.Create(this);
        }

        public bool Read(bool readReseñas = true)
        {
            CADProducto cad = new CADProducto();
            return cad.Read(this, readReseñas);
        }

        public bool Update()
        {
            CADProducto cad = new CADProducto();
            return cad.Update(this);
        }

        public bool Delete()
        {
            CADProducto cad = new CADProducto();
            return cad.Delete(this);
        }

        static public List<ENProducto> ReadAll(bool readReseñas = true)
        {
            if (readReseñas)
                return CADProducto.ReadAllConCalificaciones();
            return CADProducto.ReadAll();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path">La ruta absoluta a la carpeta usuarios, el valor debería ser <code>Server.MapPath("~/assets/images/productos/")</code></param>
        /// <returns></returns>
        public string Imagen(string path)
        {
            string[] extensiones = { "jpg", "png", "jpeg" };
            foreach (string extension in extensiones)
            {
                if (File.Exists($"{path}{Id}.{extension}"))
                    return $"{path}{Id}.{extension}";
            }
            return null;
        }
    }
}
