using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    public class ENReserva
    {
        public enum EstadoEnum
        {
            Completada, Pendiente, Cancelada
        }

        private ENProducto producto;
        private EstadoEnum estado;
        private uint id;
        /// <summary>
        /// Fecha en que se realizó la reserva
        /// </summary>
        private DateTime fecha;

        public DateTime Fecha { get => fecha; set => fecha = value; }
        public EstadoEnum Estado { get => estado; set => estado = value; }
        public ENProducto Producto { get => producto; set => producto = value; }
        public uint Id { get => id; set => id = value; }

        public ENReserva()
        {
            Id = 0;
            Fecha = new DateTime();
            Estado = EstadoEnum.Pendiente;
            Producto = null;
        }

        public bool Create(uint usuario)
        {
            return true;
        }
    }
}
