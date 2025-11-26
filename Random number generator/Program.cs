using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Random_number_generator
{
    class Program
    {
        static Random random = new Random();
        static List<string> ubicaciones = new List<string>
        {
            "Calle Mayor, 1, Madrid",
            "Calle Gran Via, 2, Barcelona",
            "Avenida de la Constitución, 5, Sevilla",
            "Carrer de Balmes, 150, Barcelona",
            "Calle Gran Vía, 80, Madrid",
            "Calle Colón, 50, Valencia",
            "Rúa do Vilar, 30, A Coruña",
            "Calle Mayor, 45, Alicante"
        };

        static private DateTime RandomDay()
        {
            DateTime start = DateTime.Today.AddYears(-1);
            return start.AddDays(random.Next(365));
        }

        struct Pedido
        {
            public uint usuario;
            public string ubicacion;
            public DateTime fecha;
            public int duracion;

            private string GetFinalFecha()
            {
                if (fecha.AddDays(duracion) > DateTime.Today)
                    return null;
                return fecha.AddDays(duracion).ToString("dd/MM/yyyy");
            }
            public string ToString(char end)
            {
                return $@"({usuario}, '{ubicacion}', '{fecha:dd/MM/yyyy}', {(GetFinalFecha() != null ? $"'{GetFinalFecha()}'" : "null")}){end}";
            }
        }

        struct PedidoProducto
        {
            public int producto, pedido, cantidad;

            public string ToString(char end)
            {
                return $@"({producto},{pedido},{cantidad}){end}";
            }
        }

        struct ProductoCarrito
        {
            public int producto, carrito, cantidad;

            public string ToString(char end)
            {
                return $@"({producto},{carrito},{cantidad}){end}";
            }
        }

        struct Seguro
        {
            public int tipo, precio, producto, usuario;
            public DateTime fecha;

            public string GetTipo()
            {
                if (tipo == 1)
                    return "Basico";
                if (tipo == 2)
                    return "Estandar";
                return "TodoRiesgo";
            }

            public string ToString(char end)
            {
                return $@"('{GetTipo()}',0.{precio},{producto},'{fecha:dd/MM/yyyy}',{usuario}){end}";
            }
        }

        struct Renting
        {
            public int duracion, producto, usuario;
            public DateTime fecha;

            public string GetDuracion()
            {
                if (duracion == 1)
                    return "Mensual";
                if (duracion == 2)
                    return "Trimestral";
                if (duracion == 3)
                    return "Semestral";
                return "Anual";
            }

            public string GetPrecio()
            {
                switch (duracion)
                {
                    case 1:
                        return ".08";
                    case 2:
                        return ".2";
                    case 3:
                        return ".35";
                    default:
                        return ".6";

                }
            }

            //.08, .2, .35, .6
            public string ToString(char end)
            {
                return $@"('{fecha:dd/MM/yyyy}',{GetPrecio()},'{GetDuracion()}',{producto},{usuario}){end}";
            }
        }

        struct Reseña
        {
            public int calificacion, usuario, producto;
            public DateTime fecha;

            string GetCalificacion()
            {
                switch (calificacion)
                {
                    case 0:
                        return "'Muy mala calidad, no recomendable.', 0.0";
                    case 1:
                        return "'Producto deficiente, necesita mejoras.', 0.5";
                    case 2:
                        return "'Malo, no cumple con las expectativas.', 1.0";
                    case 3:
                        return "'Insatisfactorio, se esperaban mejores resultados.', 1.5";
                    case 4:
                        return "'Regular, podría ser mucho mejor.', 2.0";
                    case 5:
                        return "'Aceptable, pero hay opciones mejores.', 2.5";
                    case 6:
                        return "'Decente, cumple con lo básico.', 3.0";
                    case 7:
                        return "'Buen producto, satisfactorio en general.', 3.5";
                    case 8:
                        return "'Producto de buena calidad, recomendable.', 4.0";
                    case 9:
                        return "'Muy buen producto, superó las expectativas.', 4.5";
                    case 10:
                        return "'Excelente coche, muy recomendable.', 5.0";
                    default:
                        return "'Calificación no válida, por favor verifica.', 0.0";
                }
            }

            public string ToString(char end)
            {
                return $@"({GetCalificacion()},{producto},{usuario},'{fecha:dd/MM/yyyy}'){end}";
            }
        }

        struct Cita
        {
            //fecha, ubicacion, motivo, usuario_id
            public DateTime fecha;
            public int motivo, usuario, ubicacion;

            public string GetUbicacion()
            {
                switch (ubicacion)
                {
                    case 1:
                        return "Madrid, Gran Vía";
                    case 2:
                        return "Barcelona, Paseo de Gracia";
                    case 3:
                        return "Valencia, Puerto";
                    default:
                        return "Ciudad no válida";
                }
            }

            public string GetMotivo()
            {
                switch (motivo)
                {
                    case 1:
                        return "Consulta";
                    case 2:
                        return "Reparacion";
                    case 3:
                        return "RecogidaPedido";
                    case 4:
                        return "Otros";
                    default:
                        return "Tipo de servicio no válido";
                }

            }

            public new string ToString()
            {
                return $"('{fecha:dd/MM/yyyy}','{GetUbicacion()}', '{GetMotivo()}', {usuario}),";
            }
        }

        struct Reserva
        {
            //fecha, ubicacion, motivo, usuario_id
            public DateTime fecha;
            public int producto, usuario, estado;

            public string GetEstado()
            {
                switch (estado)
                {
                    case 1:
                        return "Completada";
                    case 2:
                        return "Pendiente";
                    case 3:
                        return "Cancelada";
                    default:
                        return "Estado no válido";
                }


            }

            public new string ToString()
            {
                return $"({producto}, {usuario}, '{fecha:dd/MM/yyyy}', '{GetEstado()}'),";
            }
        }

        static private void WriteFile(List<string> lines)
        {
            string directoryPath = @"C:\Users\Aarón\source\repos\pruebas\pruebas\";
            string filePath = Path.Combine(directoryPath, "salida.txt");

            // Verifica que la carpeta existe, si no, la crea
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            // Usa StreamWriter para crear y escribir en el fichero
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                int i = 0;
                foreach (string line in lines)
                {
                    if (i == 1000)
                    {
                        i = 0;
                        writer.Write('\n');
                    }
                    writer.Write(line);
                    i++;
                }
                writer.Write('\n');
            }

            Console.WriteLine($"Fichero creado y escrito en: {filePath}");
        }

        static void Pedidos(List<string> lines)
        {
            Random random = new Random();

            for (int i = 0; i < 1000; i++)
            {
                char end = i == 999 ? ';' : ',';

                Pedido pedido = new Pedido()
                {
                    usuario = (uint)random.Next(1, 17),
                    duracion = random.Next(7, 30),
                    fecha = RandomDay(),
                };
                int index = (int)pedido.usuario / 2;

                index = Math.Min(Math.Max(1, index + random.Next(-1, 2)), 8) - 1;

                pedido.ubicacion = ubicaciones[index];

                lines.Add(pedido.ToString(end));
            }
        }

        static void PedidosProductos(List<string> lines)
        {
            for (int i = 1; i <= 1000; i++)
            {
                int cantidad = random.Next(1, 5);
                for (int j = 0; j < cantidad; j++)
                {
                    PedidoProducto pp = new PedidoProducto();
                    pp.cantidad = random.Next(1, 5);
                    pp.producto = random.Next(1, 26);
                    pp.pedido = i;

                    char end;
                    if (i == 1000 && j == cantidad - 1)
                        end = ';';
                    else
                        end = ',';
                    lines.Add(pp.ToString(end));
                }
            }
        }

        static void ProductosCarritos(List<string> lines)
        {
            for (int i = 1; i <= 16; i++)
            {
                int cantidad = random.Next(1, 6);
                for (int j = 0; j < cantidad; j++)
                {
                    ProductoCarrito pp = new ProductoCarrito();
                    pp.cantidad = random.Next(1, 5);
                    pp.producto = random.Next(1, 26);
                    pp.carrito = i;

                    char end;
                    if (i == 16 && j == cantidad - 1)
                        end = ';';
                    else
                        end = ',';
                    lines.Add(pp.ToString(end));
                }
            }
        }

        static void Seguros(List<string> lines)
        {
            for (int i = 1; i <= 2000; i++)
            {
                Seguro seguro = new Seguro();
                seguro.tipo = random.Next(3) + 1;
                seguro.producto = random.Next(1, 26);
                seguro.precio = seguro.tipo == 3 ? 4 : seguro.tipo;
                seguro.fecha = RandomDay();
                seguro.usuario = random.Next(16) + 1;

                char end;
                if (i == 2000)
                    end = ';';
                else
                    end = ',';
                lines.Add(seguro.ToString(end));
            }
        }

        static void Rentings(List<string> lines)
        {
            for (int i = 1; i <= 3000; i++)
            {
                Renting renting = new Renting();

                renting.duracion = random.Next(4) + 1;
                renting.fecha = RandomDay();
                renting.producto = random.Next(25) + 1;
                renting.usuario = random.Next(16) + 1;

                char end;
                if (i == 3000)
                    end = ';';
                else
                    end = ',';
                lines.Add(renting.ToString(end));
            }
        }

        static void Reseñas(List<string> lines)
        {
            for (int i = 1; i <= 25; i++)
            {
                for (int j = 1; j <= 16; j++)
                {
                    Reseña reseña = new Reseña();

                    reseña.calificacion = random.Next(11);
                    reseña.producto = i;
                    reseña.usuario = j;
                    reseña.fecha = RandomDay();

                    char end = ',';
                    lines.Add(reseña.ToString(end));
                }
            }
        }

        static void Citas(List<string> lines)
        {
            for (int i = 1; i <= 1000; i++)
            {
                Cita cita = new Cita()
                {
                    fecha = RandomDay(),
                    motivo = random.Next(4) + 1,
                    ubicacion = random.Next(3) + 1,
                    usuario = random.Next(16) + 1,
                };

                lines.Add(cita.ToString());
            }
        }

        static void Reservas(List<string> lines)
        {
            for (int i = 1; i <= 1500; i++)
            {
                Reserva reserva = new Reserva()
                {
                    estado = random.Next(3) + 1,
                    fecha = RandomDay(),
                    producto = random.Next(25) + 1,
                    usuario = random.Next(16) + 1
                };

                lines.Add(reserva.ToString());
            }
        }

        static void Main(string[] args)
        {
            List<string> lines = new List<string>();

            Seguros(lines);

            WriteFile(lines);
            Console.ReadLine();
        }
    }
}
