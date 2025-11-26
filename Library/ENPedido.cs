using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    public class ENPedido
    {
        private uint id;
        private string ubicacion;
        private Dictionary<uint, uint> productos;
        private DateTime fechaCompra, fechaRecogida;
        public uint Id { get { return id; } set { id = value; } }

        public string Ubicacion { get { return ubicacion; } set { ubicacion = value; } }
        public Dictionary<uint, uint> Productos { get { return productos; } set { productos = value; } }
        public DateTime FechaCompra { get { return fechaCompra; } set { fechaCompra = value; } }
        public DateTime FechaRecogida { get { return fechaRecogida; } set { fechaRecogida = value; } }

        public ENPedido()
        {
            id = 0;
            ubicacion = "";
            productos = new Dictionary<uint, uint>();
            fechaCompra = DateTime.MinValue;
            fechaCompra= DateTime.MinValue;
        }
        public ENPedido(ENPedido pedidoOriginal)
        {
            id = pedidoOriginal.id;
            ubicacion = pedidoOriginal.ubicacion;
            productos = new Dictionary<uint, uint>(pedidoOriginal.productos);
            fechaCompra = pedidoOriginal.fechaCompra;
            fechaRecogida = pedidoOriginal.fechaRecogida;
        }
        public bool Create()
        {
            CADPedido aux = new CADPedido();
            return aux.Create(this); 
        }

        public bool Update()
        {
            CADPedido aux = new CADPedido();
            return aux.Update(this);
        }

        public bool Delete()
        {
            CADPedido aux = new CADPedido();
            return aux.Delete(this);
        }

        public bool Read()
        {
            CADPedido aux = new CADPedido();
            return aux.Read(this);
        }

        public static List<ENPedido> ReadAll()
        {
            return CADPedido.ReadAll();
        }

        public static List<ENPedido> ReadAll(uint usuario)
        {
            return CADPedido.ReadAll(usuario);
        }

        /// <summary>
        /// Devuelve una lista de todos los pedidos, cada pedido conteniendo un solo producto diferente
        /// </summary>
        /// <returns></returns>
        public static List<ENPedido> ReadAllOneOnly()
        {
            return CADPedido.ReadAllOneOnly();
        }
    }
}
