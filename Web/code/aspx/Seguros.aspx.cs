using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Diagnostics;
using Library;
using System.Web.UI.HtmlControls;
using System.Text.RegularExpressions;

namespace Web
{
    public partial class Seguros : System.Web.UI.Page
    {
        ENProducto producto = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            for (int i = 1; i <= 12; i++)
            {
                Month.Items.Add(new ListItem()
                {
                    Text = i.ToString("D2"),
                    Value = i.ToString()
                });
            }

            int year = DateTime.Now.Year;
            for (int i = 0; i <= 10; i++)
            {
                Year.Items.Add(new ListItem()
                {
                    Text = (year + i).ToString(),
                    Value = (year + i).ToString()
                });
            }

            if (Session["usuario"] == null)
            {
                Contratar1.Attributes["style"] = "display: none";
                Contratar2.Attributes["style"] = "display: none";
                Contratar3.Attributes["style"] = "display: none";
                Popover1.Attributes["data-bs-content"] = "Inicia sesión para poder contratar un seguro";
                Popover1.Attributes["data-bs-title"] = "Inicia sesión";
                Popover2.Attributes["data-bs-content"] = "Inicia sesión para poder contratar un seguro";
                Popover2.Attributes["data-bs-title"] = "Inicia sesión";
                Popover3.Attributes["data-bs-content"] = "Inicia sesión para poder contratar un seguro";
                Popover3.Attributes["data-bs-title"] = "Inicia sesión";
                return;
            }

            Popover1.Attributes["data-bs-title"] = "Por favor selecciona un producto";
            Popover1.Attributes["data-bs-content"] = "Para contratar un seguro, ve a la sección de productos, elige el producto que quieres asegurar y haz clic en 'Contratar seguro'. Luego, serás redirigido a esta página para completar el proceso.";
            Popover2.Attributes["data-bs-title"] = "Por favor selecciona un producto";
            Popover2.Attributes["data-bs-content"] = "Para contratar un seguro, ve a la sección de productos, elige el producto que quieres asegurar y haz clic en 'Contratar seguro'. Luego, serás redirigido a esta página para completar el proceso.";
            Popover3.Attributes["data-bs-title"] = "Por favor selecciona un producto";
            Popover3.Attributes["data-bs-content"] = "Para contratar un seguro, ve a la sección de productos, elige el producto que quieres asegurar y haz clic en 'Contratar seguro'. Luego, serás redirigido a esta página para completar el proceso.";

            if (Request.QueryString["producto"] == null)
            {
                Contratar1.Attributes["style"] = "display: none";
                Contratar2.Attributes["style"] = "display: none";
                Contratar3.Attributes["style"] = "display: none";
                return;
            }

            producto = new ENProducto()
            {
                Id = Convert.ToUInt32(Request.QueryString["producto"])
            };

            if (!producto.Read())
            {
                Contratar1.Attributes["style"] = "display: none";
                Contratar2.Attributes["style"] = "display: none";
                Contratar3.Attributes["style"] = "display: none";
                return;
            }

            Popover1.Attributes["style"] = "display: none";
            Popover2.Attributes["style"] = "display: none";
            Popover3.Attributes["style"] = "display: none";
        }

        protected void Modal(object sender, EventArgs e)
        {
            ENSeguro._tipoSeguroEnum tipo;
            float precio;

            Button button = sender as Button;
            switch (button.ID.Last())
            {
                case '1':
                    tipo = ENSeguro._tipoSeguroEnum.Basico;
                    precio = 0.1f;
                    break;
                case '2':
                    tipo = ENSeguro._tipoSeguroEnum.Estandar;
                    precio = 0.2f;
                    break;
                default:
                    tipo = ENSeguro._tipoSeguroEnum.TodoRiesgo;
                    precio = 0.4f;
                    break;
            }

            ViewState["precio"] = precio.ToString();
            ViewState["tipo"] = tipo.ToString();

            ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "modal", ";modal.show();", true);
        }

        protected void Contratar(object sender, EventArgs args)
        {
            int correct = 0;

            if (Nombre.Text == "")
            {
                NombreFeedback.Controls.Add(new HtmlGenericControl("span") { InnerText = "Este campo no puede estar vacío" });
                Nombre.CssClass = Nombre.CssClass.Replace(" is-valid", "") + " is-invalid";
            }
            else
            {
                Nombre.CssClass = Nombre.CssClass.Replace(" is-invalid", "") + " is-valid";
                correct++;
            }

            if (Numero.Text == "")
            {
                NumeroFeedback.Controls.Add(new HtmlGenericControl("span") { InnerText = "Este campo no puede estar vacío" });
                Numero.CssClass = Nombre.CssClass.Replace(" is-valid", "") + " is-invalid";
            }
            else if (!ValidarTarjetaCredito(Numero.Text))
            {
                NumeroFeedback.Controls.Add(new HtmlGenericControl("span") { InnerText = "Formato de tarjeta no válido" });
                Numero.CssClass = Nombre.CssClass.Replace(" is-valid", "") + " is-invalid";
            }
            else
            {
                Numero.CssClass = Nombre.CssClass.Replace(" is-invalid", "") + " is-valid";
                correct++;
            }

            if (CVV.Text == "")
            {
                CVVFeedback.Controls.Add(new HtmlGenericControl("span") { InnerText = "Este campo no puede estar vacío" });
                CVV.CssClass += " is-invalid";
            }
            else if (!ValidarCVV(CVV.Text))
            {
                CVVFeedback.Controls.Add(new HtmlGenericControl("span") { InnerText = "Formato de CVV no válido" });
                CVV.CssClass = Nombre.CssClass.Replace(" is-valid", "") + " is-invalid";
            }
            else
            {
                CVV.CssClass = Nombre.CssClass.Replace(" is-invalid", "") + " is-valid";
                correct++;
            }

            if (correct == 3)
            {
                ENSeguro seguro = new ENSeguro()
                {
                    FechaContratacion = DateTime.Today,
                    Precio = float.Parse(ViewState["precio"].ToString()),
                    TipoSeguro = (ENSeguro._tipoSeguroEnum)Enum.Parse(typeof(ENSeguro._tipoSeguroEnum), ViewState["tipo"].ToString(), true),
                    Producto = producto
                };

                if (seguro.Create(Convert.ToUInt32(Session["usuario"])))
                    ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", $"toast('success', '¡Se ha realizado la operación!')", true);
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

    }
}