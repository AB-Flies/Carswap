using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Library;

namespace Web.code.aspx
{
    public partial class Historial : System.Web.UI.Page
    {
        private List<ENRenting> rentings = null; //ENRenting.ReadAll();
        private List<ENSeguro> seguros = null; //ENSeguro.ReadAll();
        private List<ENPedido> pedidos = null; //ENPedido.ReadAll();
        private List<ENMarca> marcas = ENMarca.ReadAll();
        private List<ENTipoProducto> tipos = ENTipoProducto.ReadAll();
        private List<object> list;
        uint paginas;

        protected void Page_Load(object sender, EventArgs args)
        {
            if (Session["usuario"] == null)
                Response.Redirect("~/code/aspx/Cover.aspx");

            ENUsuario usuario = new ENUsuario()
            {
                Id = Convert.ToUInt32(Session["usuario"])
            };

            usuario.Read();
            rentings = usuario.Rentings;
            seguros = usuario.Seguros;
            pedidos = usuario.Pedidos;

            list = new List<object>();

            if (!IsPostBack)
            {
                ViewState["lastIndex"] = 1;
                Refresh(null, null);
            }

            foreach (ENMarca marca in marcas)
            {
                Marca.Items.Add(new ListItem() { Text = marca.Marca });
            }

            foreach (ENTipoProducto tipo in tipos)
            {
                TipoProducto.Items.Add(new ListItem() { Text = tipo.Tipo });
            }
        }

        protected void CambiarPagina(object sender, MenuEventArgs args)
        {
            int i;
            for (i = 0; i < (sender as Menu).Items.Count; i++)
                if ((sender as Menu).Items[i].Selected)
                    break;

            if (i == 0)
                i = Math.Max((int)ViewState["lastIndex"] - 1, 1);

            if (i == PaginationMenu.Items.Count - 1)
                i = Math.Min((int)ViewState["lastIndex"] + 1, PaginationMenu.Items.Count - 2);

            int.TryParse((sender as Menu).Items[i].Text, out int pagina);

            PaginationMenu.Items[i].Selected = true;
            PaginationMenuStart.Items[i].Selected = true;

            if (i == 1)
            {
                PaginationMenu.Items[0].Enabled = false;
                PaginationMenuStart.Items[0].Enabled = false;
            }
            else
            {
                PaginationMenu.Items[0].Enabled = true;
                PaginationMenuStart.Items[0].Enabled = true;
            }

            if (i == PaginationMenu.Items.Count - 2)
            {
                PaginationMenu.Items[PaginationMenu.Items.Count - 1].Enabled = false;
                PaginationMenuStart.Items[PaginationMenu.Items.Count - 1].Enabled = false;
            }
            else
            {
                PaginationMenu.Items[PaginationMenu.Items.Count - 1].Enabled = true;
                PaginationMenuStart.Items[PaginationMenu.Items.Count - 1].Enabled = true;
            }

            RefreshList(
                (int)ViewState["tipoCompra"],
                (int)ViewState["cantidadPorPagina"],
                (int)ViewState["marca"],
                (int)ViewState["tipoProducto"],
                (int)ViewState["estado"]);

            int? current = null;
            if (args.Item.Value == "«")
                current = (int)ViewState["lastIndex"] - 1;
            if (args.Item.Value == "»")
                current = (int)ViewState["lastIndex"] + 1;
            RenderMenu(current ?? int.Parse(args.Item.Value));
            RenderList();
        }

        protected void RenderMenu(int current)
        {
            int range = 3;

            ViewState["lastIndex"] = current;

            paginas = Math.Max(1, (uint)Math.Ceiling(list.Count / float.Parse(CantidadPorPagina.SelectedValue)));

            PaginationMenu.Items.Clear();
            PaginationMenu.Items.Add(new MenuItem("«"));
            PaginationMenuStart.Items.Clear();
            PaginationMenuStart.Items.Add(new MenuItem("«"));

            if (current == 1)
            {
                PaginationMenu.Items.Add(new MenuItem(1.ToString()) { Selected = true });
                PaginationMenuStart.Items.Add(new MenuItem(1.ToString()) { Selected = true });
            }
            else
            {
                PaginationMenu.Items.Add(new MenuItem(1.ToString()));
                PaginationMenuStart.Items.Add(new MenuItem(1.ToString()));
            }

            if (current - range > 2)
            {
                PaginationMenu.Items.Add(new MenuItem() { Text = "...", Enabled = false });
                PaginationMenuStart.Items.Add(new MenuItem() { Text = "...", Enabled = false });
            }


            for (int i = Math.Max(2, current - range); i <= Math.Min(paginas - 1, current + range); i++)
            {
                if (i == current)
                {
                    PaginationMenu.Items.Add(new MenuItem(i.ToString()) { Selected = true });
                    PaginationMenuStart.Items.Add(new MenuItem(i.ToString()) { Selected = true });
                }
                else
                {

                    PaginationMenu.Items.Add(new MenuItem(i.ToString()));
                    PaginationMenuStart.Items.Add(new MenuItem(i.ToString()));
                }
            }

            if (current + range < paginas)
            {
                PaginationMenu.Items.Add(new MenuItem() { Text = "...", Enabled = false });
                PaginationMenuStart.Items.Add(new MenuItem() { Text = "...", Enabled = false });
            }



            if (current != 1 && current == paginas)
            {
                PaginationMenu.Items.Add(new MenuItem(paginas.ToString()) { Selected = true });
                PaginationMenuStart.Items.Add(new MenuItem(paginas.ToString()) { Selected = true });
            }
            else if (current != 1)
            {
                PaginationMenu.Items.Add(new MenuItem(paginas.ToString()));
                PaginationMenuStart.Items.Add(new MenuItem(paginas.ToString()));
            }

            PaginationMenu.Items.Add(new MenuItem("»"));
            PaginationMenuStart.Items.Add(new MenuItem("»"));




            if (current == 1)
            {
                PaginationMenu.Items[0].Enabled = false;
                PaginationMenuStart.Items[0].Enabled = false;
            }

            if (current == paginas)
            {
                PaginationMenu.Items[(int)paginas + 1].Enabled = false;
                PaginationMenuStart.Items[(int)paginas + 1].Enabled = false;
            }
        }

        protected void Refresh(object sender, EventArgs args)
        {
            RefreshList();

            RenderMenu(1);

            RenderList();
            if (IsPostBack)
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", "show();", true);
        }

        private void RefreshList(int? tipoCompraNullable = null, int? cantidadPorPaginaNullable = null, int? marcaNullable = null, int? tipoProductoNullable = null, int? estadoNullable = null)
        {
            int tipoCompra = tipoCompraNullable ?? TipoCompra.SelectedIndex;
            int cantidadPorPagina = cantidadPorPaginaNullable ?? CantidadPorPagina.SelectedIndex;
            int marca = marcaNullable ?? Marca.SelectedIndex;
            int tipoProducto = tipoProductoNullable ?? TipoProducto.SelectedIndex;
            int estado = estadoNullable ?? Estado.SelectedIndex;

            ViewState["tipoCompra"] = tipoCompra;
            ViewState["cantidadPorPagina"] = cantidadPorPagina;
            ViewState["marca"] = marca;
            ViewState["tipoProducto"] = tipoProducto;
            ViewState["estado"] = estado;

            list.Clear();
            Func<object, bool> filterMarca, filterTipo, filterFecha;

            filterMarca = marca == 0 ?
                                new Func<object, bool>(e => true) :
                                e => GetProducto(e).Marca?.Marca == Marca.Items[marca].Value;
            filterTipo = (tipoProducto == 0) ?
                                new Func<object, bool>(e => true) :
                                e => GetProducto(e).Tipo?.Tipo == TipoProducto.Items[tipoProducto].Value;
            switch (estado)
            {
                case 1:
                    filterFecha = e => GetFecha(e) == null || GetFecha(e) >= DateTime.Today;
                    break;
                case 2:
                    filterFecha = e => GetFecha(e) != null && GetFecha(e) < DateTime.Today;
                    break;
                default:
                    filterFecha = e => true;
                    break;
            }

            switch (tipoCompra)
            {
                case 0:
                case 1:
                    list.AddRange(pedidos.Where(filterMarca)
                                         .Where(filterTipo)
                                         .Where(filterFecha));

                    if (tipoCompra == 0)
                        goto case 2;
                    break;
                case 2:
                    list.AddRange(seguros.Where(filterMarca)
                                         .Where(filterTipo)
                                         .Where(filterFecha));

                    if (tipoCompra == 0)
                        goto case 3;
                    break;
                case 3:
                    list.AddRange(rentings.Where(filterMarca)
                                          .Where(filterTipo)
                                          .Where(filterFecha));
                    break;
            }


            list.Sort((x, y) => GetFecha(y).CompareTo(GetFecha(x)));

        }

        private void RenderList()
        {
            Container.ContentTemplateContainer.Controls.Clear();

            for (int i = (Convert.ToInt32(PaginationMenu.SelectedValue) - 1) * Convert.ToInt32(CantidadPorPagina.SelectedValue);
                 i < list.Count && i < Convert.ToInt32(PaginationMenu.SelectedValue) * Convert.ToInt32(CantidadPorPagina.SelectedValue);
                 i++)
            {
                object obj = list[i];

                if (obj is ENPedido)
                {
                    ENPedido pedido = obj as ENPedido;

                    pedido.Productos.ToList().ForEach(e =>
                    {
                        ENProducto prod = new ENProducto()
                        {
                            Id = e.Key
                        };
                        if (!prod.Read())
                        {
                            throw new Exception("No existe el producto con el id " + e.Key);
                        }

                        Container.ContentTemplateContainer.Controls.Add(GenerateCard(prod, e.Value, pedido.FechaCompra, pedido.FechaRecogida));
                    });
                }
                else
                {
                    Container.ContentTemplateContainer.Controls.Add(GenerateCard(obj));
                }
            }
        }

        private Panel GenerateCard(object obj, uint? _cantidad = null, DateTime? fechaPago = null, DateTime? fechaLlegada = null)
        {
            uint cantidad = _cantidad ?? 1;
            string label1 = (obj is ENProducto ? "Pedido" : "Contratado");
            string label2 = (obj is ENProducto ? "Recogido" : "Expira el");

            ENProducto prod = GetProducto(obj);
            float factor = 1;
            string extraBadge = "";
            string tipo = "Producto";
            string color = "primary";
            string status = fechaLlegada >= DateTime.Today ? "Por entregar" : "Entregado";

            switch (obj)
            {
                case ENRenting renting:
                    cantidad = 1;
                    color = "success";
                    tipo = "Renting";
                    fechaPago = renting.FechaInicio;
                    fechaLlegada = GetFecha(renting.FechaInicio, renting.Duracion);
                    factor = renting.Precio;
                    status = fechaLlegada >= DateTime.Today ? "En curso" : "Expirado";
                    extraBadge = renting.Duracion.ToString();
                    break;

                case ENSeguro seguro:
                    tipo = "Seguro";
                    color = "danger";
                    cantidad = 1;
                    fechaPago = seguro.FechaContratacion;
                    fechaLlegada = seguro.FechaContratacion.AddYears(1);
                    factor = seguro.Precio;
                    status = fechaLlegada >= DateTime.Today ? "En curso" : "Expirado";
                    extraBadge = seguro.TipoSeguro.ToString();
                    break;
            }

            string segundaFecha = fechaLlegada?.ToString("dd/MM/yyyy") ?? "Error: no se ha proporcionado fecha";

            string[] nombres = new string[]
            {
                "card", "row", "image", "bodyCol", "body", "head", "aux", "badges"
            };
            Dictionary<string, Panel> panels = new Dictionary<string, Panel>();
            Image image = new Image();
            HtmlGenericControl header = new HtmlGenericControl("h5");
            Label tipoBadge = new Label();
            List<Label> badges = new List<Label>
            {
                new Label(), new Label(), new Label()
            };
            HtmlGenericControl descripcion = new HtmlGenericControl("p");
            HtmlGenericControl fechas = new HtmlGenericControl("p");

            foreach (string nombre in nombres)
                panels[nombre] = new Panel();

            panels["card"].CssClass = $"card border-{color} mb-3";
            panels["row"].CssClass = "row g-0";
            panels["image"].CssClass = "col-md-2 image-container";
            panels["bodyCol"].CssClass = "col-md-10";
            panels["body"].CssClass = "card-body";
            panels["head"].CssClass = "head";
            image.CssClass = "img-fluid rounded-start";
            header.Attributes["class"] = "card-title";
            tipoBadge.Attributes["class"] = "badge text-bg-" + color;
            fechas.Attributes["class"] = descripcion.Attributes["class"] = "card-text";

            if (extraBadge != "")
                badges.Add(new Label());
            foreach (Label label in badges)
            {
                label.CssClass = "badge rounded-pill text-bg-secondary";
            }

            string imgUrl = prod.Imagen(Server.MapPath("~/assets/images/productos/"));
            if (imgUrl != null)
                image.ImageUrl = MenuMaster.GetRelativePath(Server.MapPath("~/code/aspx/"), imgUrl);
            header.InnerHtml = $"{prod.Nombre} &nbsp;<span class=\"text-body-secondary\">x{cantidad}</span> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; ({(factor * prod.Precio * cantidad):N2}€)";
            tipoBadge.Text = tipo;
            panels["badges"].Style["display"] = "flex";
            panels["badges"].Style["flex-direction"] = "row";
            badges[0].Text = prod.Tipo?.Tipo ?? "Sin tipo";
            badges[1].Text = prod.Marca?.Marca ?? "Sin marca";
            badges[2].Text = status;
            if (extraBadge != "")
                badges[3].Text = extraBadge;
            descripcion.InnerText = prod.DescripcionCorta;
            fechas.InnerHtml = $"<small class=\"text-body-secondary\">{label1}: {fechaPago?.ToString("dd/MM/yyyy") ?? "Error: no se ha proporcionado fecha"}</small>" +
                               $"<br />" +
                               $"<small class=\"text-body-secondary\">{label2}: {segundaFecha} </small>";

            panels["image"].Controls.Add(image);
            panels["aux"].Controls.Add(tipoBadge);
            panels["head"].Controls.Add(header);
            panels["head"].Controls.Add(panels["aux"]);
            badges.ForEach(e => panels["badges"].Controls.Add(e));
            panels["body"].Controls.Add(panels["head"]);
            panels["body"].Controls.Add(panels["badges"]);
            panels["body"].Controls.Add(descripcion);
            panels["body"].Controls.Add(fechas);
            panels["bodyCol"].Controls.Add(panels["body"]);
            panels["row"].Controls.Add(panels["image"]);
            panels["row"].Controls.Add(panels["bodyCol"]);
            panels["card"].Controls.Add(panels["row"]);

            return panels["card"];
        }

        private DateTime GetFecha(object obj)
        {
            switch (obj)
            {
                case ENRenting renting:
                    DateTime date = renting.FechaInicio;
                    if (renting.Duracion == ENRenting.DuracionRenting.Mensual)
                        return date.AddMonths(1);
                    if (renting.Duracion == ENRenting.DuracionRenting.Trimestral)
                        return date.AddMonths(3);
                    if (renting.Duracion == ENRenting.DuracionRenting.Semestral)
                        return date.AddMonths(6);
                    return date.AddYears(1);
                case ENSeguro seguro:
                    return seguro.FechaContratacion.AddYears(1);
                case ENPedido pedido:
                    return pedido.FechaRecogida;
            }

            return new DateTime();
        }

        private DateTime GetFecha(DateTime date, ENRenting.DuracionRenting duracion)
        {
            switch (duracion)
            {
                case ENRenting.DuracionRenting.Mensual:
                    return date.AddMonths(1);
                case ENRenting.DuracionRenting.Trimestral:
                    return date.AddMonths(3);
                case ENRenting.DuracionRenting.Semestral:
                    return date.AddMonths(6);
                default:
                    return date.AddYears(1);
            }
        }

        private ENProducto GetProducto(object obj)
        {
            switch (obj)
            {
                case ENRenting renting:
                    return renting.Producto;
                case ENSeguro seguro:
                    return seguro.Producto;
                case ENProducto prod:
                    return prod;
            }

            return new ENProducto();
        }
    }
}