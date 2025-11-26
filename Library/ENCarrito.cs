using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    public class ENCarrito
    {
        private uint _id;
        private Dictionary<uint, uint> _productos;
        
        public Dictionary<uint, uint> Productos
        {
            get
            {
                return _productos;
            }
            set
            {
                _productos = value;
            }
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

        public ENCarrito()
        {
            _id = 0;
            _productos = new Dictionary<uint, uint>();
        }

        public ENCarrito(ENCarrito other) 
        {
            this.Id = other.Id;
            this.Productos = other.Productos;
        }

        public bool Create(uint id)
        {
            CADCarrito cad = new CADCarrito();
            return cad.Create(this, id);
        }

        public bool Create()
        {
            CADCarrito cad = new CADCarrito();
            return cad.Create(this);
        }

        public bool Read()
        {
            CADCarrito cad = new CADCarrito();
            return cad.Read(this);
        }


        public bool Update()
        {
            ENCarrito carrito = new ENCarrito() { Id = this.Id };
            carrito.Read();
            foreach (KeyValuePair<uint, uint> pair in carrito.Productos)
            {
                if (!this.Productos.ContainsKey(pair.Key))
                {
                    this.Productos.Add(pair.Key, 0);
                }
            }

            foreach (KeyValuePair<uint, uint> pair in this.Productos)
            {
                if (!this.Update(pair.Key, pair.Value))
                    return false;
            }
            return true;
        }

        public bool Update(uint producto, uint cantidad)
        {
            CADCarrito cad = new CADCarrito();
            return cad.Update(this, producto, cantidad);
        }

        public bool Delete()
        {
            CADCarrito cad = new CADCarrito();
            return cad.Delete(this);
        }

        static public ENCarrito Read(uint id)
        {
            return CADCarrito.Read(id);
        }

        public bool AddOwner(uint id)
        {
            CADCarrito cad = new CADCarrito();
            return cad.AddOwner(this, id);
        }

        public static bool CheckOwner(uint id, uint? owner)
        {
            CADCarrito cad = new CADCarrito();
            return cad.CheckOwner(id, owner);
        }

        public bool Combine(ENCarrito other)
        {
            foreach (KeyValuePair<uint, uint> pair in other.Productos)
            {
                if (this.Productos.ContainsKey(pair.Key))
                {
                    this.Update(pair.Key, pair.Value + this.Productos[pair.Key]);
                } else
                {
                    this.Update(pair.Key, pair.Value);
                }
            }

            if (!other.Delete())
                return false;
            return true;
        }
        public static bool GetId(uint owner, out uint id)
        {
            CADCarrito cad = new CADCarrito();
            return cad.GetId(owner, out id);
        }
        public void Clear()
        {
            this.Productos.Clear();
            CADCarrito cad = new CADCarrito();
            cad.Clear(this);
        }

    }

}
