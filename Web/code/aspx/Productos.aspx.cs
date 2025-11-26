using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Diagnostics;
using Library;
using System.Collections.Specialized;

namespace Web
{
    public partial class Productos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            List<ENMarca> marcas = ENMarca.ReadAll();
            List<ENTipoProducto> tipos = ENTipoProducto.ReadAll();

            foreach (ENMarca marca in marcas)
            {
                Marca.Items.Add(new ListItem() { Text = marca.Marca });
            }

            foreach (ENTipoProducto tipo in tipos)
            {
                Tipo.Items.Add(new ListItem() { Text = tipo.Tipo });
            }
        }

        protected void ReadProducts(object sender, EventArgs args)
        {
            Func<ENProducto, bool> func1, func2, func3;
            func1 = func2 = func3 = e => true;
            List<ENProducto> productos = ENProducto.ReadAll(false);

            if (Request.QueryString["tipo"] != null)
            {
                foreach (ListItem item in Tipo.Items)
                    if (item.Text == Request.QueryString["tipo"])
                        item.Selected = true;

                if (Tipo.SelectedIndex != 0)
                    func1 = e => e.Tipo.Tipo == Request.QueryString["tipo"];
            }
            
             if (Request.QueryString["marca"] != null)
            {
                foreach (ListItem item in Marca.Items)
                    if (item.Text == Request.QueryString["marca"])
                        item.Selected = true;

                if (Marca.SelectedIndex != 0)
                    func2 = e => e.Marca.Marca == Request.QueryString["marca"];
            }

            if (Request.QueryString["cb"] != null)
            {
                CheckBox.Checked = true;
                func3 = e => e.Stock > 0;
            }

            productos = productos.Where(e => func1(e) && func2(e) && func3(e)).ToList();
            Render(Container.Controls, productos);
        }

        protected void Filtrar(object sender, EventArgs args)
        {
            NameValueCollection query = HttpUtility.ParseQueryString(string.Empty);
            UriBuilder uriBuilder = new UriBuilder(Request.Url);


            if (Tipo.SelectedIndex != 0)
                query["tipo"] = Tipo.SelectedItem.Text;

            if (Marca.SelectedIndex != 0)
                query["marca"] = Marca.SelectedItem.Text;

            if (CheckBox.Checked)
                query["cb"] = "1";
                

            uriBuilder.Query = query.ToString();
            Response.Redirect(uriBuilder.ToString(), false);
        }

        private void Render(ControlCollection controlCollection, List<ENProducto> productos)
        {
            controlCollection.Clear();
            foreach (ENProducto producto in productos)
            {
                if (Session[producto.Id.ToString()] == null)
                    Session[producto.Id.ToString()] = 0;
                controlCollection.Add(ProductPanel(producto));
            }
        }

        private Panel ProductPanel(ENProducto producto)
        {
            uint id = producto.Id;
            List<string> nombres = new List<string>
            {
                "col", "card", "image-container", "body", "lower-body"
            };
            Dictionary<string, Panel> panels = new Dictionary<string, Panel>();
            Button view = new Button(), addToCart = new Button(), plus = new Button(), minus = new Button(), quantity = new Button();
            LiteralControl header = new LiteralControl(string.Format("<h5 style=\"text-align: center\">{0}€</h5>", producto.Precio.ToString("N2")));
            LiteralControl headerNombre = new LiteralControl(string.Format("<h4 style=\"text-align: center; margin-top: 17.5px\">{1} {0}</h4>", producto.Nombre, producto.Marca.Marca));
            LiteralControl p = new LiteralControl(string.Format("<p class=\"card-text\">{0}</p>", producto.DescripcionCorta));
            LiteralControl small = (producto.Stock == 0 ?
                new LiteralControl(string.Format("<small class=\"text-body-secondary no-stock\" > {0} in stock </small>", producto.Stock)) :
                new LiteralControl(string.Format("<small class=\"text-body-secondary\"> {0} in stock </small>", producto.Stock)));
            ImageButton image = new ImageButton();
            UpdatePanel btnGroup = new UpdatePanel();
            UpdatePanel updatePanel = new UpdatePanel();

            foreach (string nombre in nombres)
                panels.Add(nombre, new Panel());


            panels["col"].CssClass = "col";
            panels["card"].CssClass = "card shadow-sm";
            panels["image-container"].CssClass = "image-container";
            panels["body"].CssClass = "card-body";
            panels["lower-body"].CssClass = "d-flex justify-content-between align-items-center";
            btnGroup.Attributes["class"] = "btn-group";
            view.CssClass = "btn btn-sm btn-outline-secondary";
            addToCart.CssClass = "btn btn-sm btn-outline-primary";
            plus.CssClass = "btn btn-sm btn-outline-success";
            minus.CssClass = "btn btn-sm btn-outline-danger";
            quantity.CssClass = "btn btn-sm btn-outline-secondary";
            btnGroup.Attributes["style"] = "flex-direction: column; ";

            view.Text = "View";
            addToCart.Text = "Añadir al carrito";
            plus.Text = "+";
            minus.Text = "-";
            quantity.Text = Session[id.ToString()].ToString();

            quantity.ID = id.ToString() + "_quantity";
            updatePanel.ID = id.ToString();
            view.ID = id.ToString() + "_view";
            image.ID = id.ToString() + "_image";
            addToCart.ID = id.ToString() + "_cart";

            view.Style["border-radius"] = "10px 10px 0 0";
            plus.Style["border-radius"] = minus.Style["border-radius"] = quantity.Style["border-radius"] = "0";
            plus.Style["width"] = minus.Style["width"] = "25%";
            plus.Style["border-width"] = "0 1px 0 1px";
            plus.Style["border-bottom-color"] = "#0d6efd";
            plus.Style["border-top-color"] = "#6c757d";
            quantity.Style["width"] = "50%";
            quantity.Style["pointer-events"] = "none";
            quantity.Style["border-width"] = "0";
            minus.Style["border-bottom-color"] = "#0d6efd";
            minus.Style["border-top-color"] = "#6c757d";
            minus.Style["border-width"] = "0 1px 0 1px";
            addToCart.Style["border-radius"] = "0 0 10px 10px";
            panels["lower-body"].Style["flex-direction"] = "column";
            panels["lower-body"].Style["gap"] = "20px";
            btnGroup.Attributes["style"] += "width: 80%";

            plus.Click += Plus_Click;
            minus.Click += Minus_Click;
            addToCart.Click += AddToCart_Click;

            view.PostBackUrl = $"~/code/aspx/Producto.aspx?id={id}";
            image.PostBackUrl = $"~/code/aspx/Producto.aspx?id={id}";

            string imgUrl = producto.Imagen(Server.MapPath("~/assets/images/productos/"));
            if (imgUrl == null)
                image.ImageUrl = "~/assets/images/placeholder.png";
            else
                image.ImageUrl = MenuMaster.GetRelativePath(Server.MapPath("~/code/aspx/"), imgUrl);

            panels["image-container"].Controls.Add(image);
            panels["card"].Controls.Add(headerNombre);
            panels["card"].Controls.Add(panels["image-container"]);
            panels["body"].Controls.Add(header);
            panels["body"].Controls.Add(p);
            updatePanel.ContentTemplateContainer.Controls.Add(minus);
            updatePanel.ContentTemplateContainer.Controls.Add(quantity);
            updatePanel.ContentTemplateContainer.Controls.Add(plus);
            btnGroup.ContentTemplateContainer.Controls.Add(view);
            btnGroup.ContentTemplateContainer.Controls.Add(updatePanel);
            btnGroup.ContentTemplateContainer.Controls.Add(addToCart);
            panels["lower-body"].Controls.Add(btnGroup);
            panels["lower-body"].Controls.Add(small);
            panels["body"].Controls.Add(panels["lower-body"]);
            panels["card"].Controls.Add(panels["body"]);
            panels["col"].Controls.Add(panels["card"]);

            return panels["col"];
        }

        private void AddToCart_Click(object sender, EventArgs e)
        {
            ENCarrito carrito = new ENCarrito()
            {
                Id = Convert.ToUInt32(Request.Cookies["carrito"].Value)
            };

            if (!carrito.Read())
                throw new Exception("El carrito con el id " + carrito.Id + " no existe");

            uint cantidad = uint.Parse((Container.FindControl((sender as Button).ID.Replace("cart", "quantity")) as Button).Text);
            if (cantidad == 0)
                return;
            uint id = uint.Parse((sender as Button).ID.Replace("_cart", ""));
            ENProducto prod = new ENProducto()
            {
                Id = id
            };

            if (!prod.Read())
                throw new Exception("El producto con el id " + prod.Id + " no existe");

            if (!carrito.Productos.ContainsKey(id))
                carrito.Productos[id] = 0;

            string command = "";

            if (carrito.Productos[id] + cantidad > prod.Stock)
            {
                cantidad = prod.Stock - carrito.Productos[id];
                if (cantidad == 0)
                {
                    ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", $"toast('already-in-cart', '¡Ya tienes {carrito.Productos[id]} unidad(es) de {prod.Nombre} en el carrito, no se ha añadido ninguna más!')", true);
                    return;
                }
                if (cantidad == 1)
                    command = $"toast('already-in-cart', '¡Ya tenías {carrito.Productos[id]} unidad(es) de {prod.Nombre} en el carrito, solo se ha añadido {cantidad} unidad!')";
                else
                    command = $"toast('already-in-cart', '¡Ya tenías {carrito.Productos[id]} unidad(es) de {prod.Nombre} en el carrito, solo se han añadido {cantidad} unidades!')";
            }

            if (cantidad == 1)
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", $";toast('added-to-cart', '¡Se ha añadido {cantidad} unidad de {prod.Nombre} al carrito!');" + command, true);
            else
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", $";toast('added-to-cart', '¡Se han añadido {cantidad} unidades de {prod.Nombre} al carrito!');" + command, true);
            if (!carrito.Update(id, cantidad + carrito.Productos[id]))
                throw new Exception("Something went wrong");
            Label label = ((MenuMaster)Master).FindControl("carrito_cantidad") as Label;
            label.Text = carrito.Productos.Count.ToString();
        }

        private void Minus_Click(object sender, EventArgs e)
        {
            Control control = (Control)((Button)sender).Parent;
            string id = control.Parent.ID;
            Button button = (Button)control.Controls[1];

            if ((int)Session[id] == 0)
            {
                id = "ContentPlaceHolder1_" + id + "_quantity";
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "Tremble", "Tremble(\'" + id + "\')", true);
            }
            else
            {
                Session[id] = (int)Session[id] - 1;
                button.Text = ((int)Session[id]).ToString();
            }
        }
        private void Plus_Click(object sender, EventArgs e)
        {
            Control control = (Control)((Button)sender).Parent;
            string id = control.Parent.ID;
            Button button = (Button)control.Controls[1];
            
            ENProducto producto = new ENProducto()
            {
                Id = uint.Parse(id)
            };
            producto.Read(false);


            if ((int)Session[id] == producto.Stock)
            {
                id = "ContentPlaceHolder1_" + id + "_quantity";
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "Tremble(\'" + id + "\')", true);
            }
            else
            {
                Session[id] = (int)Session[id] + 1;
                button.Text = ((int)Session[id]).ToString();
            }
        }
    }
}