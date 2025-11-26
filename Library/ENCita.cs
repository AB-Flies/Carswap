using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    public class ENCita
    {
        private uint id;
        private DateTime fecha;
        private string ubicacion;
        private MotivoEnum motivo;
   
   

        public uint Id
        {
            get { return id; }
            set { id = value; }
        }

        public DateTime Fecha
        {
            get { return fecha; }
            set { fecha = value; }
        }

        public string Ubicacion
        {
            get { return ubicacion; }
            set { ubicacion = value; }
        }

        public MotivoEnum Motivo
        {
            get { return motivo; }
            set { motivo = value; }
        }

        public enum MotivoEnum
        {
            Consulta,
            Reparacion,
            RecogidaPedido,
            Otros
        }


        public ENCita()
        {
            Id = 0;
            Fecha = DateTime.MinValue;
            ubicacion = "";
            Motivo = MotivoEnum.Consulta;
        }

        public ENCita(uint id, ENUsuario usuario, DateTime fecha, string ubicacion, MotivoEnum motivo)
        {
            Id = id;
            Fecha = fecha;
            this.ubicacion = ubicacion;
            Motivo = motivo;
        }

        public bool Create(uint usuario)
        {
            CADCita cadCitas = new CADCita();
            return cadCitas.Create(this,usuario);
        }

        public bool Read()
        {
            CADCita cadCitas = new CADCita();
            return cadCitas.Read(this);
        }
        public bool Update()
        {
            CADCita cadCitas = new CADCita();
            return cadCitas.Update(this);
        }

        public bool Delete()
        {
            CADCita cadCitas = new CADCita();
            return cadCitas.Delete(this);
        }

        static public List<ENCita> ReadAll(uint usuario)
        {
            return CADCita.ReadAll(usuario);
        }

    }
}
