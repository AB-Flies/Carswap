using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Library;

namespace Web
{
    public partial class Producto : System.Web.UI.Page
    {
        private ENProducto producto = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            for (int i = 1; i <= 12; i++)
            {
                Month1.Items.Add(new ListItem()
                {
                    Text = i.ToString("D2"),
                    Value = i.ToString()
                });
                Month2.Items.Add(new ListItem()
                {
                    Text = i.ToString("D2"),
                    Value = i.ToString()
                });
            }

            int year = DateTime.Now.Year;
            for (int i = 0; i <= 10; i++)
            {
                Year1.Items.Add(new ListItem()
                {
                    Text = (year + i).ToString(),
                    Value = (year + i).ToString()
                });
                Year2.Items.Add(new ListItem()
                {
                    Text = (year + i).ToString(),
                    Value = (year + i).ToString()
                });
            }

            if (Request.QueryString["id"] == null)
            {
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", "show('page-load')", true);
                producto = new ENProducto();
                return;
            }

            producto = new ENProducto()
            {
                Id = Convert.ToUInt32(Request.QueryString["id"] ?? "")
            };

            if (!producto.Read())
            {
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", "show('page-load')", true);
                return;
            }

            if (producto.Stock != 0)
            {
                correctLabel.Attributes["class"] += " correct-label";
                ReservarButton.Attributes["class"] += " disabled";
                ReservarLabel.Text = "Podrás reservar cuando no quede stock";
            }
            else if (Session["usuario"] == null)
            {
                correctLabel.Attributes["class"] += " correct-label";
                ReservarButton.Attributes["class"] += " disabled";
                ReservarLabel.Text = "Podrás reservar cuando inicies sesión";
            }
            else
            {
                SmallReservar.Style["display"] = "none";
            }

            if (producto.RentStock == 0)
            {
                RentingButton.Attributes["class"] += " disabled";
                CorrectLabelRenting.Attributes["class"] += " correct-label";
                RentingLabel.Text = "No hay stock suficiente";
            }
            else if (Session["usuario"] == null)
            {
                RentingButton.Attributes["class"] += " disabled";
                CorrectLabelRenting.Attributes["class"] += " correct-label";
                RentingLabel.Text = "Podrás contratar un renting cuando inicies sesión";
            }
            else
            {
                SmallRenting.Style["display"] = "none";
                Mensual.InnerText = (producto.Precio * .08).ToString("N2") + "€";
                Trimestral.InnerText = (producto.Precio * .2).ToString("N2") + "€";
                Semestral.InnerText = (producto.Precio * .35).ToString("N2") + "€";
                Anual.InnerText = (producto.Precio * .6).ToString("N2") + "€";

            }


            if (Session["usuario"] != null)
            {
                ENUsuario usuario = new ENUsuario()
                {
                    Id = Convert.ToUInt32(Session["usuario"])
                };

                string url = usuario.Imagen(Server.MapPath("~/assets/images/usuarios/"));

                if (url != null)
                    image.ImageUrl = MenuMaster.GetRelativePath(Server.MapPath("~/code/aspx/"), url);
            }


            string imgUrl = producto.Imagen(Server.MapPath("~/assets/images/productos/"));
            if (imgUrl != null)
                ImageControl.ImageUrl = MenuMaster.GetRelativePath(Server.MapPath("~/code/aspx/"), imgUrl);
        }

        protected void Reservar(object sender, EventArgs e)
        {
            int correct = 0;

            if (ReservarNombre.Text == "")
            {
                ReservarNombreFeedback.Controls.Add(new HtmlGenericControl("span") { InnerText = "Este campo no puede estar vacío" });
                ReservarNombre.CssClass = ReservarNombre.CssClass.Replace(" is-valid", "") + " is-invalid";
            }
            else
            {
                ReservarNombre.CssClass = ReservarNombre.CssClass.Replace(" is-invalid", "") + " is-valid";
                correct++;
            }

            if (ReservarNumero.Text == "")
            {
                ReservarNumeroFeedback.Controls.Add(new HtmlGenericControl("span") { InnerText = "Este campo no puede estar vacío" });
                ReservarNumero.CssClass = ReservarNombre.CssClass.Replace(" is-valid", "") + " is-invalid";
            }
            else if (!ValidarTarjetaCredito(ReservarNumero.Text))
            {
                ReservarNumeroFeedback.Controls.Add(new HtmlGenericControl("span") { InnerText = "Formato de tarjeta no válido" });
                ReservarNumero.CssClass = ReservarNombre.CssClass.Replace(" is-valid", "") + " is-invalid";
            }
            else
            {
                ReservarNumero.CssClass = ReservarNombre.CssClass.Replace(" is-invalid", "") + " is-valid";
                correct++;
            }

            if (ReservarCVV.Text == "")
            {
                ReservarCVVFeedback.Controls.Add(new HtmlGenericControl("span") { InnerText = "Este campo no puede estar vacío" });
                ReservarCVV.CssClass += " is-invalid";
            }
            else if (!ValidarCVV(ReservarCVV.Text))
            {
                ReservarCVVFeedback.Controls.Add(new HtmlGenericControl("span") { InnerText = "Formato de CVV no válido" });
                ReservarCVV.CssClass = ReservarNombre.CssClass.Replace(" is-valid", "") + " is-invalid";
            }
            else
            {
                ReservarCVV.CssClass = ReservarNombre.CssClass.Replace(" is-invalid", "") + " is-valid";
                correct++;
            }

            if (correct == 3)
            {
                ENReserva reserva = new ENReserva()
                {
                    Estado = ENReserva.EstadoEnum.Pendiente,
                    Fecha = DateTime.Today,
                    Producto = producto
                };

                if (reserva.Create(Convert.ToUInt32(Session["usuario"])))
                    ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", $"toast('success', '¡Se ha creado tu reserva!')", true);
                else
                    ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", $"toast('error', '¡No se ha podido crear tu reserva!')", true);
            }
        }

        protected void ContratarRenting(object sender, EventArgs e)
        {
            int correct = 0;

            if (RentingNombre.Text == "")
            {
                RentingNombreFeedback.Controls.Add(new HtmlGenericControl("span") { InnerText = "Este campo no puede estar vacío" });
                RentingNombre.CssClass = RentingNombre.CssClass.Replace(" is-valid", "") + " is-invalid";
            }
            else
            {
                RentingNombre.CssClass = RentingNombre.CssClass.Replace(" is-invalid", "") + " is-valid";
                correct++;
            }

            if (RentingNumero.Text == "")
            {
                RentingNumeroFeedback.Controls.Add(new HtmlGenericControl("span") { InnerText = "Este campo no puede estar vacío" });
                RentingNumero.CssClass = RentingNombre.CssClass.Replace(" is-valid", "") + " is-invalid";
            }
            else if (!ValidarTarjetaCredito(RentingNumero.Text))
            {
                RentingNumeroFeedback.Controls.Add(new HtmlGenericControl("span") { InnerText = "Formato de tarjeta no válido" });
                RentingNumero.CssClass = RentingNombre.CssClass.Replace(" is-valid", "") + " is-invalid";
            }
            else
            {
                RentingNumero.CssClass = RentingNombre.CssClass.Replace(" is-invalid", "") + " is-valid";
                correct++;
            }

            if (RentingCVV.Text == "")
            {
                RentingCVVFeedback.Controls.Add(new HtmlGenericControl("span") { InnerText = "Este campo no puede estar vacío" });
                RentingCVV.CssClass += " is-invalid";
            }
            else if (!ValidarCVV(RentingCVV.Text))
            {
                RentingCVVFeedback.Controls.Add(new HtmlGenericControl("span") { InnerText = "Formato de CVV no válido" });
                RentingCVV.CssClass = RentingNombre.CssClass.Replace(" is-valid", "") + " is-invalid";
            }
            else
            {
                RentingCVV.CssClass = RentingNombre.CssClass.Replace(" is-invalid", "") + " is-valid";
                correct++;
            }

            if (correct == 3)
            {
                ENRenting renting = new ENRenting()
                {
                    FechaInicio = DateTime.Today,
                    Producto = producto
                };

                if (MensualInput.Attributes["checked"] != null)
                {
                    renting.Precio = 0.8f;
                    renting.Duracion = ENRenting.DuracionRenting.Mensual;
                }
                else if (TrimestralInput.Attributes["checked"] != null)
                {
                    renting.Precio = 0.2f;
                    renting.Duracion = ENRenting.DuracionRenting.Trimestral;
                }
                else if (SemestralInput.Attributes["checked"] != null)
                {
                    renting.Precio = 0.35f;
                    renting.Duracion = ENRenting.DuracionRenting.Semestral;
                }
                else
                {
                    renting.Precio = 0.6f;
                    renting.Duracion = ENRenting.DuracionRenting.Anual;
                }

                if (renting.Create(Convert.ToUInt32(Session["usuario"])))
                {
                    producto.RentStock--;
                    producto.Update();
                    ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", $"toast('success', '¡Se ha realizado la operación!')", true);
                }
                else
                    ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", $"toast('error', '¡No se ha podido realizar la operación!')", true);
            }
        }

        public static bool ValidarTarjetaCredito(string numero)
        {
            string pattern = @"^(?:4[0-9]{12}(?:[0-9]{3})?" +   // Visa
                             @"|5[1-5][0-9]{14}" +              // MasterCard
                             @"|3[47][0-9]{13}" +               // American Express
                             @"|6(?:011|5[0-9]{2})[0-9]{12}" +  // Discover
                             @"|(?:2131|1800|35\d{3})\d{11}" +  // JCB
                             @"|62[0-9]{14,17})$";              // China UnionPay (generalmente 16-19 dígitos)

            return Regex.IsMatch(numero, pattern);
        }

        public static bool ValidarCVV(string cvv)
        {
            string pattern = @"^\d{3,4}$";
            return Regex.IsMatch(cvv, pattern);
        }


        protected void LoadInfo(object sender, EventArgs e)
        {
            Panel panel = sender as Panel;
            HtmlGenericControl nombre = panel.FindControl("nombre") as HtmlGenericControl;
            HtmlGenericControl stock = panel.FindControl("stock") as HtmlGenericControl;
            HtmlGenericControl precio = panel.FindControl("precio") as HtmlGenericControl;
            HtmlGenericControl rentStock = panel.FindControl("rentStock") as HtmlGenericControl;

            nombre.InnerText = $"{producto.Marca.Marca} {producto.Nombre}";
            stock.InnerText = producto.Stock.ToString() + " en stock para venta";
            rentStock.InnerText = "(" + producto.RentStock.ToString() + " disponibles para renting)";
            precio.InnerText = producto.Precio.ToString("N2");

            if (producto.Stock == 0)
                stock.Style["color"] = "rgb(220, 57, 45)";
        }

        protected void AñadirCarrito(object sender, EventArgs e)
        {
            TextBox input = inputQuantity;
            uint cantidad;


            if (!uint.TryParse(input.Text, out cantidad) || cantidad <= 0)
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", "show('not-a-number')", true);
            else
            {
                if (cantidad > producto.Stock)
                {
                    ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", $"toast('not-enough-stock', '¡No hay stock suficiente!')", true);
                    return;
                }

                ENCarrito carrito = new ENCarrito()
                {
                    Id = Convert.ToUInt32(Request.Cookies["carrito"].Value)
                };

                if (!carrito.Read())
                {
                    ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", "show('unexpected')", true);
                    return;
                }

                string command = "";
                uint tot;
                if (carrito.Productos.ContainsKey(producto.Id))
                    tot = carrito.Productos[producto.Id] + cantidad;
                else
                    tot = cantidad;
                
                if (tot > producto.Stock)
                {
                    cantidad = producto.Stock - carrito.Productos[producto.Id];
                    if (cantidad == 0)
                    {
                        ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", $"toast('not-enough-stock', '¡Ya tienes {carrito.Productos[producto.Id]} unidad(es) de {producto.Marca.Marca} {producto.Nombre} en el carrito, no se ha añadido ninguna más!')", true);
                        return;
                    }
                    if (cantidad == 1)
                        command = $"toast('not-enough-stock', '¡Ya tenías {carrito.Productos[producto.Id]} unidad(es) de {producto.Marca.Marca} {producto.Nombre} en el carrito, solo se ha añadido {cantidad} unidad!')";
                    else
                        command = $"toast('not-enough-stock', '¡Ya tenías {carrito.Productos[producto.Id]} unidad(es) de {producto.Marca.Marca} {producto.Nombre} en el carrito, solo se han añadido {cantidad} unidades!')";
                }

                if (cantidad == 1)
                    ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", $";toast('added', '¡Se ha añadido {cantidad} unidad de {producto.Marca.Marca} {producto.Nombre} al carrito!');" + command, true);
                else
                    ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", $";toast('added', '¡Se han añadido {cantidad} unidades de {producto.Marca.Marca} {producto.Nombre} al carrito!');" + command, true);
                if (!carrito.Update(producto.Id, tot))
                    throw new Exception("Something went wrong");
                Label label = ((MenuMaster)Master).FindControl("carrito_cantidad") as Label;
                label.Text = carrito.Productos.Count.ToString();
            }
        }

        protected void LoadReseñas(object sender, EventArgs e)
        {
            Panel panel = sender as Panel;

            Button button;


            if (Session["usuario"] == null)
            {
                button = panel.FindControl("postComment") as Button;
                button.CssClass += " disabled";
                HtmlGenericControl small = panel.FindControl("feedback") as HtmlGenericControl;
                small.Style["display"] = "initial";
            }

            Render(panel.Controls, producto.Reseñas, (p1, p2) => p2.FechaCreacion.CompareTo(p1.FechaCreacion));
        }
        protected void Reordenar(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "select", $"select('{((LinkButton)sender).ID}')", true);

            List<ENReseña> reseñas = producto.Reseñas;

            LinkButton link = sender as LinkButton;
            Comparison<ENReseña> comparison;

            if (link.ID == "Positivas")
                comparison = (p1, p2) => p2.Calificacion.CompareTo(p1.Calificacion);
            else if (link.ID == "Negativas")
                comparison = (p1, p2) => p1.Calificacion.CompareTo(p2.Calificacion);
            else if (link.ID == "Viejos")
                comparison = (p1, p2) => p1.FechaCreacion.CompareTo(p2.FechaCreacion);
            else
                comparison = (p1, p2) => p2.FechaCreacion.CompareTo(p1.FechaCreacion);

            Panel panel = ((LinkButton)sender).Parent.Parent.Parent.FindControl("reseñas") as Panel;
            Render(panel.Controls, reseñas, comparison);
        }

        protected void Render(ControlCollection controlCollection, List<ENReseña> reseñas, Comparison<ENReseña> comparison)
        {
            controlCollection.Clear();
            reseñas.Sort(comparison);

            foreach (ENReseña reseña in reseñas)
            {
                controlCollection.Add(RenderReseña(reseña));
                controlCollection.Add(new HtmlGenericControl("hr"));
            }

            controlCollection.RemoveAt(controlCollection.Count - 1);
        }

        private Panel RenderReseña(ENReseña reseña)
        {
            Panel container = new Panel();
            Panel body = new Panel();
            Panel insideBody = new Panel();
            Panel info = new Panel();
            Panel stars = new Panel();
            Panel spanPanel = new Panel();
            Label label = new Label();
            Label name = new Label();
            Image image = new Image();
            HtmlGenericControl p = new HtmlGenericControl("p");

            container.CssClass = "bg-dark p-2";
            body.CssClass = "d-flex flex-row user-info";
            insideBody.CssClass = "d-flex flex-column justify-content-start ml-2";
            stars.CssClass = "d-flex justify-content-center small text-warning mb-2";
            spanPanel.CssClass = "mt-2";
            name.CssClass = "d-block font-weight-bold name";
            label.CssClass = "date text-white-50";
            image.CssClass = "rounded-circle";

            if (reseña.Autor != null && reseña.Autor.Imagen(Server.MapPath("~/assets/images/usuarios/")) != null)
            {
                image.ImageUrl = MenuMaster.GetRelativePath(Server.MapPath("~/code/code/"), reseña.Autor.Imagen(Server.MapPath("~/assets/images/usuarios/")));
            }
            else
            {
                image.ImageUrl = "../../assets/images/placeholder-profile-picture.png";
            }

            info.Style["display"] = "flex";
            info.Style["width"] = "350px";
            info.Style["justify-content"] = "space-between";

            name.Text = (reseña.Autor == null || reseña.Autor.Nombre == "") ?
                            "(Sin nombre)" :
                            reseña.Autor.Nombre + " " + reseña.Autor.Apellidos;

            label.Text = GetRelativeDate(reseña.FechaCreacion);

            p.Attributes["class"] = "comment-text";
            p.InnerText = reseña.Contenido;

            for (int i = 1; i <= 5; i++)
            {
                Panel temp = new Panel();
                temp.CssClass = (i <= reseña.Calificacion) ?
                                    "bi-star-fill" :
                                    (i - reseña.Calificacion <= 0.5f) ?
                                        "bi-star-half" :
                                        "bi-star";
                stars.Controls.Add(temp);
            }

            info.Controls.Add(name);
            info.Controls.Add(stars);
            insideBody.Controls.Add(info);
            insideBody.Controls.Add(label);
            body.Controls.Add(image);
            body.Controls.Add(insideBody);
            spanPanel.Controls.Add(p);
            container.Controls.Add(body);
            container.Controls.Add(spanPanel);

            return container;
        }

        protected void LoadDescripcion(object sender, EventArgs e)
        {
            Panel panel = sender as Panel;
            HtmlGenericControl descripcion = panel.FindControl("descripcion") as HtmlGenericControl;

            descripcion.InnerText = producto.Descripcion;
        }

        protected void ContratarSeguro(object sender, EventArgs e)
        {
            NameValueCollection query = HttpUtility.ParseQueryString(string.Empty);
            query.Add("producto", producto.Id.ToString());
            UriBuilder uriBuilder = new UriBuilder(Request.Url.AbsoluteUri.Replace("Producto", "Seguros"))
            {
                Query = query.ToString()
            };
            Response.Redirect(uriBuilder.ToString(), false);
        }

        private string GetRelativeDate(DateTime date)
        {
            int days = (int)Math.Floor(DateTime.Today.Subtract(date).TotalDays);


            if (DateTime.Today.AddYears(-1) >= date)
            {
                DateTime temp = date;
                int c = -1;
                while (temp <= DateTime.Today)
                {
                    temp = temp.AddYears(1);
                    c++;
                }

                return c == 1 ? "hace 1 año" : $"hace {c} años";
            }

            if (DateTime.Today.AddMonths(-1) >= date)
            {
                DateTime temp = date;
                int c = -1;
                while (temp <= DateTime.Today)
                {
                    temp = temp.AddMonths(1);
                    c++;
                }

                return c == 1 ? "hace 1 mes" : $"hace {c} meses";
            }

            if (DateTime.Today.AddDays(-1) >= date)
            {
                DateTime temp = date;
                int c = -1;
                while (temp <= DateTime.Today)
                {
                    temp = temp.AddDays(1);
                    c++;
                }

                return c == 1 ? "hace 1 día" : $"hace {c} días";
            }

            return "hoy";
        }

        protected void Publicar(object sender, EventArgs args)
        {
            if (!Regex.IsMatch(Calificacion.Text, "[0-9,.]"))
            {
                Calificacion.CssClass += " is-invalid";
                return;
            }

            float cal = float.Parse(Calificacion.Text.Replace(",", "."), CultureInfo.InvariantCulture);
            if (cal < 0 || cal > 5)
            {
                Calificacion.CssClass += " is-invalid";
                return;
            }

            Calificacion.CssClass = Calificacion.CssClass.Replace(" is-invalid", "");
            ENUsuario usuario = new ENUsuario()
            {
                Id = Convert.ToUInt32(Session["usuario"])
            };
            if (!usuario.Read())
            {
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", "show('unexpected-error')", true);
                return;
            }

            ENReseña reseña = new ENReseña()
            {
                Autor = usuario,
                Contenido = Contenido.InnerText,
                FechaCreacion = DateTime.Today,
                Calificacion = cal
            };

            if (!reseña.Create(producto.Id))
            {
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", "show('unexpected-error')", true);
                return;
            }

            ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", "show('reseña-publicada')", true);

            Comparison<ENReseña> comparison;

            if (Positivas.CssClass.Contains("selected"))
                comparison = (p1, p2) => p2.Calificacion.CompareTo(p1.Calificacion);
            else if (Negativas.CssClass.Contains("selected"))
                comparison = (p1, p2) => p1.Calificacion.CompareTo(p2.Calificacion);
            else if (Viejos.CssClass.Contains("selected"))
                comparison = (p1, p2) => p1.FechaCreacion.CompareTo(p2.FechaCreacion);
            else
                comparison = (p1, p2) => p2.FechaCreacion.CompareTo(p1.FechaCreacion);

            producto.Read();
            Render(reseñas.Controls, producto.Reseñas, comparison);
        }
    }
}
