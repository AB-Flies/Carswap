using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Library;

namespace Web
{
    public partial class Metricas : System.Web.UI.Page
    {
        // Las inicializamos al principio para no tener que estar conectando con la base de datos cada vez que se cambia de gráfico
        private Dictionary<int, int> selected = new Dictionary<int, int>();
        private List<ENProducto> productos = ENProducto.ReadAll(true);


        protected void Page_Load(object sender, EventArgs e)
        {
            //if (Session["usuario"] == null)
            //  Response.Redirect("~/code/aspx/Cover.aspx");

            Page page = sender as Page;
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 0; j <= 4; j++)
                {
                    if ((page.FindControl($"_{i}{j}") as LinkButton).CssClass.Contains("active"))
                    {
                        selected[i] = j;
                        break;
                    }
                }
            }

            Label label = page.FindControl("period") as Label;
            label.Text = (page.FindControl($"_4{selected[4]}") as LinkButton).Text;

            if (!IsPostBack)
                Render();
        }

        protected void Refresh(object sender, EventArgs e)
        {
            LinkButton button = sender as LinkButton;
            int group = Convert.ToInt32(button.ID[1]) - Convert.ToInt32('0');
            int option = Convert.ToInt32(button.ID[2]) - Convert.ToInt32('0');

            selected[group] = option;

            if (selected[2] == 0 && selected[1] != 2)
            {
                LinkButton element = button.Parent.FindControl("_32") as LinkButton;
                element.CssClass = element.CssClass.Replace(" disabled", "");
            }
            else
            {
                LinkButton element = button.Parent.FindControl("_32") as LinkButton;
                if (!element.CssClass.Contains("disabled"))
                    element.CssClass += " disabled";
                if (element.CssClass.Contains("active"))
                {
                    (button.Parent.FindControl("_30") as LinkButton).CssClass += " active";
                    element.CssClass = element.CssClass.Replace(" active", "");
                    selected[3] = 0;
                }
            }

            LinkButton control;
            int i = 0;

            do
            {
                control = button.Parent.FindControl($"_{group}{i}") as LinkButton;
                i++;
                if (control != null)
                {
                    control.CssClass = control.CssClass.Replace(" active", "");
                }
            } while (control != null);

            button.CssClass += " active";



            if (selected[1] == 2)
            {
                (this.Page.FindControl("_44") as LinkButton).CssClass += " disabled";
                if (selected[4] == 4)
                {
                    selected[4] = 0;
                    (this.Page.FindControl("period") as Label).Text = " Esta semana";
                }
            }
            else
            {
                if (group == 4)
                {
                    Label label = button.Parent.FindControl("period") as Label;
                    label.Text = button.Text;
                }

              (this.Page.FindControl("_44") as LinkButton).CssClass = (this.Page.FindControl("_44") as LinkButton).CssClass.Replace(" disabled", "");
            }

            if (selected[1] == 0 && selected[2] == 0 && selected[3] != 2)
            {
                (this.Page.FindControl("_5") as HtmlButton).Attributes["class"] = (this.Page.FindControl("_5") as HtmlButton).Attributes["class"].Replace(" disabled", "");

                if (group == 5)
                {
                    Label label = button.Parent.FindControl("type") as Label;
                    label.Text = button.Text;
                }
            }
            else
            {
                (this.Page.FindControl("_5") as HtmlButton).Attributes["class"] += " disabled";
            }

            if (selected[3] != 2)
            {
                Periodo.Attributes["class"] = Periodo.Attributes["class"].Replace(" disabled", "");
            } else
            {
                if (!Periodo.Attributes["class"].Contains(" disabled"))
                    Periodo.Attributes["class"] += " disabled";
            }

            Render();
        }

        private void Render()
        {
            List<ENPedido> pedidos;
            List<ENSeguro> seguros;
            List<ENRenting> rentings;
            string chart = (selected[1] == 0 ?
                                    "pie" :
                                    (selected[1] == 1 ?
                                        "bar" :
                                        "line"));

            string data;

            switch (selected[2])
            {
                case 0:
                    if (selected[3] == 2)
                    {
                        data = SumarizeCalificacion();
                        break;
                    }

                    pedidos = ENPedido.ReadAllOneOnly().Where(e => e.FechaCompra >= StartDate()).ToList();
                    Func<ENPedido, double> value = GetFunc<ENPedido>();
                    Func<ENPedido, string> type = GetTypeFunc<ENPedido>();
                    data = Sumarize(pedidos, type, value);
                    break;
                case 1:
                    seguros = ENSeguro.ReadAll().Where(e => e.FechaContratacion >= StartDate()).ToList();
                    Func<ENSeguro, double> value1 = GetFunc<ENSeguro>();
                    Func<ENSeguro, string> type1 = GetTypeFunc<ENSeguro>();
                    data = Sumarize(seguros, type1, value1);
                    break;
                case 2:
                    rentings = ENRenting.ReadAll().Where(e => e.FechaInicio >= StartDate()).ToList();
                    Func<ENRenting, double> value2 = GetFunc<ENRenting>();
                    Func<ENRenting, string> type2 = GetTypeFunc<ENRenting>();
                    data = Sumarize(rentings, type2, value2);
                    break;
                default:
                    pedidos = ENPedido.ReadAllOneOnly().Where(e => e.FechaCompra >= StartDate()).ToList();
                    seguros = ENSeguro.ReadAll().Where(e => e.FechaContratacion >= StartDate()).ToList();
                    rentings = ENRenting.ReadAll().Where(e => e.FechaInicio >= StartDate()).ToList();

                    Dictionary<string, double> dic = new Dictionary<string, double>();

                    pedidos.ForEach(e => dic[GetTypeFunc<ENPedido>()(e)] += GetFunc<ENPedido>()(e));
                    seguros.ForEach(e => dic[GetTypeFunc<ENSeguro>()(e)] += GetFunc<ENSeguro>()(e));
                    rentings.ForEach(e => dic[GetTypeFunc<ENRenting>()(e)] += GetFunc<ENRenting>()(e));

                    string values = string.Join(", ", dic.Values.Select(v => v.ToString("0.00", CultureInfo.InvariantCulture)));
                    string keys = string.Join(", ", dic.Keys.Select(e => $"'{e}'"));

                    data = $"[{values}], [{keys}]";
                    break;
            }



            ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "canvas", $"{chart}({data}, ' {GetLabel()}')", true);
            //ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "canvas", "line([30, 15, 50, 32, 56, 31], ['Red', 'Blue', 'Yellow', 'Green', 'Purple', 'Orange'], ' % sobre beneficios')", true);
        }

        private string Sumarize<T>(List<T> list, Func<T, string> type, Func<T, double> value)
        {
            Dictionary<string, double> dic = new Dictionary<string, double>();

            if (selected[1] == 2)
                Initialize(dic);

            if (list is List<ENProducto> && selected[1] == 0)
                InitializeReseñas(dic);

            list.ForEach(e =>
            {
                if (!dic.ContainsKey(type(e)))
                    dic[type(e)] = 0;
                dic[type(e)] += value(e);
            });

            string keys, values;

            if (selected[1] == 1)
            {
                List<KeyValuePair<string, double>> temp = dic.OrderByDescending(kv => kv.Value)
                                                        .Take(10)
                                                        .ToList();

                values = string.Join(", ", temp.Select(e => e.Value.ToString("0.00", CultureInfo.InvariantCulture)));
                keys = string.Join(", ", temp.Select(e => $"'{e.Key}'"));
            }
            else
            {
                values = string.Join(", ", dic.Values.Select(e => e.ToString("0.00", CultureInfo.InvariantCulture)));
                keys = string.Join(", ", dic.Keys.Select(e => $"'{e}'"));
            }



            return $"[{values}], [{keys}]";
        }

        Func<T, double> GetFunc<T>()
        {
            if (typeof(T) == typeof(ENRenting))
                return (Func<T, double>)(object)(selected[3] == 0 ?
                                                    new Func<ENRenting, double>(GetCantidad) :
                                                    new Func<ENRenting, double>(GetPrecio));
            if (typeof(T) == typeof(ENPedido))
                return (Func<T, double>)(object)(selected[3] == 0 ?
                                                    new Func<ENPedido, double>(GetCantidad) :
                                                    new Func<ENPedido, double>(GetPrecio));
            if (typeof(T) == typeof(ENSeguro))
                return (Func<T, double>)(object)(selected[3] == 0 ?
                                                    new Func<ENSeguro, double>(GetCantidad) :
                                                    new Func<ENSeguro, double>(GetPrecio));

            throw new ArgumentException("Tipo no soportado");
        }

        Func<T, string> GetTypeFunc<T>()
        {
            if (typeof(T) == typeof(ENRenting))
                return (Func<T, string>)(object)(selected[1] == 0 ?
                                                    new Func<ENRenting, string>(GetType) :
                                                    (selected[1] == 1 ?
                                                        new Func<ENRenting, string>(GetName) :
                                                        new Func<ENRenting, string>(e => FormatDate(AdjustDate(GetDate(e))))));
            if (typeof(T) == typeof(ENPedido))
                return (Func<T, string>)(object)(selected[1] == 0 ?
                                                    new Func<ENPedido, string>(GetType) :
                                                    (selected[1] == 1 ?
                                                        new Func<ENPedido, string>(GetName) :
                                                        new Func<ENPedido, string>(e => FormatDate(AdjustDate(GetDate(e))))));
            if (typeof(T) == typeof(ENSeguro))
                return (Func<T, string>)(object)(selected[1] == 0 ?
                                                    new Func<ENSeguro, string>(GetType) :
                                                    (selected[1] == 1 ?
                                                        new Func<ENSeguro, string>(GetName) :
                                                        new Func<ENSeguro, string>(e => FormatDate(AdjustDate(GetDate(e))))));

            throw new ArgumentException("Tipo no soportado");
        }

        double GetCantidad(ENPedido pedido) { return pedido.Productos.First().Value; }
        double GetCantidad(ENSeguro seguro) { return 1; }
        double GetCantidad(ENRenting renting) { return 1; }

        double GetPrecio(ENPedido pedido) { return productos[(int)pedido.Productos.First().Key - 1].Precio; }
        double GetPrecio(ENSeguro seguro) { return seguro.Precio * seguro.Producto.Precio; }
        double GetPrecio(ENRenting renting) { return renting.Precio * renting.Producto.Precio; }

        string GetType(ENPedido pedido)
        {
            if (selected[2] == 3)
                return "Pedido";
            return selected[5] == 0 ?
                      productos[(int)pedido.Productos.First().Key - 1].Marca.Marca :
                      productos[(int)pedido.Productos.First().Key - 1].Tipo.Tipo;
        }
        string GetType(ENSeguro seguro)
        {
            return selected[2] == 3 ?
                "Seguro" :
                seguro.TipoSeguro.ToString();
        }
        string GetType(ENRenting renting)
        {
            return selected[2] == 3 ?
                "Renting" :
                renting.Duracion.ToString();
        }

        string GetName(ENPedido pedido) { return productos[(int)pedido.Productos.First().Key - 1].Nombre; }
        string GetName(ENSeguro seguro) { return seguro.Producto.Nombre; }
        string GetName(ENRenting renting) { return renting.Producto.Nombre; }

        DateTime GetDate(ENPedido pedido) { return pedido.FechaCompra; }
        DateTime GetDate(ENSeguro seguro) { return seguro.FechaContratacion; }
        DateTime GetDate(ENRenting renting) { return renting.FechaInicio; }

        DateTime AdjustDate(DateTime date)
        {
            if (selected[4] != 2)
                return date;

            while (date.ToString("dddd") != "lunes")
                date = date.AddDays(1);
            return date;
        }

        string GetLabel()
        {
            if (selected[3] == 0)
                return "Unidades vendidas";
            if (selected[3] == 1)
                return "Dinero generado";
            return "Calificación media";
        }

        private string FormatDate(DateTime date)
        {
            switch ((int)selected[4])
            {
                case 0:
                    return CapitalizeFirstLetter(date.ToString("dddd"));
                case 1:
                    return date.ToString("dd 'de' MMMM");
                case 2:
                    return date.ToString("dd 'de' MMMM");
                default:
                    return CapitalizeFirstLetter(date.ToString("MMMM"));
            }
        }

        private void Initialize(Dictionary<string, double> dic)
        {
            DateTime date;
            Func<DateTime, DateTime> step;

            switch ((int)selected[4])
            {
                case 0:
                    step = e => e.AddDays(1);
                    break;

                case 1:
                    step = e => e.AddDays(1);
                    break;

                case 2:
                    step = e => e.AddDays(7);
                    break;

                default:
                    step = e => e.AddMonths(1);
                    break;
            }

            date = StartDate();
            while (date <= DateTime.Today)
            {
                dic.Add(FormatDate(date), 0);
                date = step(date);
            }
        }

        private void InitializeReseñas(Dictionary<string, double> dic)
        {
            for (int i = 0; i < 5; i++)
                dic.Add($"{i},00 - {i},99", 0);
        }

        private string CapitalizeFirstLetter(string str)
        {
            return str.Substring(0, 1).ToUpper() + str.Substring(1);
        }

        private DateTime StartDate()
        {
            switch (selected[4])
            {
                case 0:
                    return DateTime.Today.AddDays(-6);
                case 1:
                    return DateTime.Today.AddMonths(-1).AddDays(1);
                case 2:
                    DateTime date = DateTime.Today.AddMonths(-6);

                    while (date.ToString("dddd") != "lunes")
                        date = date.AddDays(1);

                    return date;
                case 3:
                    return DateTime.Today.AddYears(-1).AddMonths(1);
                default:
                    return DateTime.MinValue;
            }
        }

        private string SumarizeCalificacion()
        {
            double value(ENProducto e) => Math.Min(4.99, e.Reseñas.Select(f => f.Calificacion)
                                                                  .Aggregate(0f, (acc, current) =>
                                                                                    acc + (current / e.Reseñas.Count)));

            string type(ENProducto e) => selected[1] == 0 ? 
                                            $"{Math.Floor(value(e)):N2} - {(Math.Floor(value(e)) + (double)0.99):N2}" :
                                            e.Nombre;

            double v = value(productos[0]);
            List<float> l = productos[0].Reseñas.Select(f => f.Calificacion).ToList();

            return Sumarize<ENProducto>(productos, type, value);
        }
    }
}