using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    public class ENReseña
    {
        private uint id;
        private string contenido;
        private ENUsuario autor;
        private float calificacion;
        private DateTime fechaCreacion;

        public uint Id
        {
            get { return id; }
            set { id = value; }
        }

        public string Contenido
        {
            get { return contenido; }
            set { contenido = value; }
        }

        public ENUsuario Autor
        {
            get { return autor; }
            set { autor = value; }
        }

        public float Calificacion
        {
            get { return calificacion; }
            set {
                if (value < 0 || value > 5)
                    throw new ArgumentException("ERROR: calificación debe estar entre 0 y 5");
                calificacion = value; 
            }
        }

        public DateTime FechaCreacion { get => fechaCreacion; set => fechaCreacion = value; }

        public ENReseña()
        {
            Id = 0;
            Contenido = "";
            Autor = null;
            Calificacion = 1;
            FechaCreacion = new DateTime();
        }

        public ENReseña(ENReseña reseña)
        {
            this.Id = reseña.Id;
            this.Contenido = reseña.Contenido;
            this.Autor = reseña.Autor;
            this.Calificacion = reseña.Calificacion;
            this.FechaCreacion = reseña.FechaCreacion;
        }

        public ENReseña(uint id, string contenido, ENUsuario autor, float calificacion)
        {
            Id = id;
            Contenido = contenido;
            Autor = autor;
            Calificacion = calificacion;
        }

        public bool Create(uint producto)
        {
            CADReseña cadReseña = new CADReseña();
            return cadReseña.Create(this, producto);
        }

        public bool Read()
        {
            CADReseña cadReseña = new CADReseña();
            return cadReseña.Read(this);
        }


        public bool Update()
        {
            CADReseña cadReseña = new CADReseña();
            return cadReseña.Update(this);
        }

        public bool Delete()
        {
            CADReseña cadReseña = new CADReseña();
            return cadReseña.Delete(this); 
        }

        static public List<ENReseña> ReadAll(uint producto)
        {
            return CADReseña.ReadAll(producto);
        }
    }
}