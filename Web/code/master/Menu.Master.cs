using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Diagnostics;
using Library;
using System.Web.UI.HtmlControls;
using System.Windows.Documents;
using System.Text.RegularExpressions;
using System.Net.Mail;
using System.Net;

namespace Web
{
    public partial class MenuMaster : System.Web.UI.MasterPage
    {

        private Dictionary<string, int> SubItems = new Dictionary<string, int>
        {
            {"Productos", 0 },
            {"Seguros", 1}
        };

        protected void Page_Load(object sender, EventArgs e)
        {
            string item = Request.Path.Remove(0, 11);
            item = item.Substring(0, item.LastIndexOf('.'));
            Menu menu = (Menu)FindControl("Menu");
            if (item == "Productos" || item == "Seguros")
                menu.FindItem("Tienda").ChildItems[SubItems[item]].Selected = true;
            else if (item == "Metricas" || item == "Cover")
                menu.FindItem(item).Selected = true;

            if (Session["usuario"] != null)
            {
                Button button = FindControl("ShowLogIn") as Button;
                button.Style["display"] = "none";

                ENUsuario usuario = new ENUsuario()
                {
                    Id = Convert.ToUInt32(Session["usuario"])
                };
                if (usuario.Read() && usuario.Imagen(Server.MapPath("~/assets/images/usuarios/")) != null)
                {
                    Image image = FindControl("profile_picture") as Image;
                    string imgUrl = usuario.Imagen(Server.MapPath("~/assets/images/usuarios/"));

                    if (imgUrl == null)
                        image.ImageUrl = "~/assets/images/placeholder.png";
                    else
                        image.ImageUrl = GetRelativePath(Server.MapPath("~/code/master/"), imgUrl);
                }

            }
            else
            {
                Panel panel = FindControl("logged_menu") as Panel;
                panel.Style["display"] = "none";
            }
        }

        public static string GetRelativePath(string basePath, string absolutePath)
        {
            Uri baseUri = new Uri(basePath);
            Uri absoluteUri = new Uri(absolutePath);
            Uri relativeUri = baseUri.MakeRelativeUri(absoluteUri);

            return Uri.UnescapeDataString(relativeUri.ToString()).Replace('/', '\\');
        }

        protected void Menu_Onload(object sender, EventArgs e)
        {
            if (Session["usuario"] == null)
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "HideMetricas", ";document.getElementsByClassName('level1')[0].children[2].style.display = 'none';", true);
            else
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "HideMetricas", ";document.getElementsByClassName('level1')[0].children[2].style.display = 'initial';", true);
        }

        protected void RefreshCantidad(object sender, EventArgs e)
        {
            ENCarrito carrito = new ENCarrito()
            {
                Id = Request.Cookies["carrito"] == null ?
                     0 :
                     Convert.ToUInt32(Request.Cookies["carrito"].Value)
            };

            uint? usuario;
            if (Session["usuario"] != null)
            {
                usuario = Convert.ToUInt32(Session["usuario"]);
            }
            else
            {
                usuario = null;
            }

            if (usuario != null)
            {
                ENUsuario temp = new ENUsuario
                {
                    Id = (uint)usuario
                };
                temp.Read();
                HttpCookie userCookie = new HttpCookie("carrito", temp.Carrito.Id.ToString())
                {
                    Expires = DateTime.Now.AddMonths(1)
                };
                Response.Cookies.Add(userCookie);
                carrito = temp.Carrito;
            }
            else if (Request.Cookies["carrito"] == null || !ENCarrito.CheckOwner(carrito.Id, usuario) || !carrito.Read())
            {
                ENCarrito temp = new ENCarrito();
                temp.Create();
                HttpCookie userCookie = new HttpCookie("carrito", temp.Id.ToString())
                {
                    Expires = DateTime.Now.AddMonths(1)
                };
                Response.Cookies.Add(userCookie);
            }

            Label label = sender as Label;

            label.Text = carrito.Productos.Count.ToString();
        }

        protected void GoToCart(object sender, EventArgs e)
        {
            Response.Redirect("../aspx/Carrito.aspx");
        }

        protected void RecuperarContraseña(object sender, EventArgs e)
        {
            string email = ((TextBox)FindControl("recover_email")).Text;
            string contraseña;
            uint id;

            if (!Regex.IsMatch(email, @"^[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+$"))
            {
                Mark("recover_email", "invalid", "Introduzca un correo válido");
                return;
            }

            if (!ENUsuario.GetId(email, out id))
            {
                Mark("recover_email", "invalid", "No existe una cuenta con este correo");
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "Modal", $";myModal.show();", true);
                Session["mail"] = true;
            }
        }

        protected void CrearCuenta(object sender, EventArgs e)
        {
            string email = ((TextBox)FindControl("register_email")).Text;
            string contraseña = ((TextBox)FindControl("register_password")).Text;
            string otraContraseña = ((TextBox)FindControl("register_repeat")).Text;
            uint id;


            if (!Regex.IsMatch(email, @"^[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+$"))
            {
                Mark(new string[,] {
                    { "register_email", "invalid", "Introduzca un correo válido"},
                    { "register_password", "unMark", ""},
                    { "register_repeat", "unMark", "" }
                });
            }
            else if (ENUsuario.GetId(email, out id))
            {
                Mark(new string[,] {
                    { "register_email", "invalid", "Ya existe una cuenta con este correo"},
                    { "register_password", "unMark", ""},
                    { "register_repeat", "unMark", "" }
                });
            }
            else if (contraseña.Length < 4 || contraseña.Length > 16)
            {
                Mark(new string[,] {
                    { "register_email", "valid", ""},
                    { "register_password", "invalid", "Debe tener entre 4 y 16 caracteres"},
                    { "register_repeat", "unMark", "" }
                });
            }
            else if (contraseña != otraContraseña)
            {
                Mark(new string[,]
                {
                    { "register_email", "valid", "" },
                    { "register_password", "valid", "" },
                    { "register_repeat", "invalid", "Las contraseñas deben coincidir" }
                });
            }
            else
            {
                ENUsuario usuario = new ENUsuario()
                {
                    CorreoElectronico = email,
                    Contraseña = contraseña
                };

                ENCarrito carrito = null;
                if (Request.Cookies["carrito"] != null)
                {
                    carrito = new ENCarrito()
                    {
                        Id = Convert.ToUInt32(Request.Cookies["carrito"].Value)
                    };
                }

                if (usuario.Create(carrito))
                    Mark(new string[,]
                    {
                        { "register_email", "valid", "" },
                        { "register_password", "valid", "" },
                        { "register_repeat", "valid", "Cuenta creada correctamente" }
                    });
                else
                    Mark(new string[,]
                    {
                        { "register_email", "valid", "" },
                        { "register_password", "valid", "" },
                        { "register_repeat", "invalid", "No se ha podido crear la cuenta" }
                    });
            }
        }

        protected void IniciarSesion(object sender, EventArgs e)
        {
            string email = ((TextBox)FindControl("log_in_email")).Text;
            string contraseña = ((TextBox)FindControl("log_in_password")).Text;
            uint id;
            string bbddContraseña;

            if (!Regex.IsMatch(email, @"^[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+$"))
            {
                Mark("log_in_email", "invalid", "Introduzca un correo válido");
            }
            else if (!ENUsuario.GetId(email, out id))
            {
                Mark(new string[,] {
                    { "log_in_email", "invalid", "No existe una cuenta con este correo" },
                    { "log_in_password", "unMark", "" }
                });
            }
            else if (contraseña.Length < 4 || contraseña.Length > 16)
            {
                Mark(new string[,] {
                    { "log_in_email", "valid", "" },
                    { "log_in_password", "invalid", "Debe tener entre 4 y 16 caracteres" }
                });
            }
            else if (!ENUsuario.GetContraseña(id, out bbddContraseña) || contraseña != bbddContraseña)
            {
                Mark(new string[,] {
                    { "log_in_email", "valid", "" },
                    { "log_in_password", "invalid", "La contraseña no es correcta" }
                });
            }
            else
            {
                Mark(new string[,] {
                    { "log_in_email", "valid", "" },
                    { "log_in_password", "valid", "" }
                });
                Session["usuario"] = id;


                if (Request.Cookies["carrito"] != null)
                {
                    ENCarrito carrito = new ENCarrito()
                    {
                        Id = Convert.ToUInt32(Request.Cookies["carrito"].Value)
                    };

                    ENUsuario usuario = new ENUsuario()
                    {
                        Id = id
                    };

                    if (!usuario.Read() || !carrito.Read())
                        throw new Exception("Esto no debería suceder");

                    if (usuario.Carrito.Id != carrito.Id)
                        usuario.Carrito.Combine(carrito);

                    HttpCookie cookie = new HttpCookie("carrito", usuario.Carrito.Id.ToString());
                    cookie.Expires = DateTime.Now.AddMonths(1);

                    Response.Cookies.Add(cookie);
                }


                string url = Request.RawUrl;
                /*foreach (string key in Request.QueryString)
                {
                    url += $"{key}={Request.QueryString[key]}";
                }*/
                Response.Redirect(url);
                // iniciar sesión
            }
        }

        private void Mark(string id, string func, string text = "")
        {
            ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "CallInvalidFunction", $";{func}('{id}', '{text}');", true);
        }

        private void Mark(string[,] args)
        {
            string script = "";
            for (int i = 0; i < args.GetLength(0); i++)
            {
                string id = args[i, 0];
                string func = args[i, 1];
                string text = args[i, 2];
                script += $"{func}('{id}', '{text}');";
            }
            ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "CallFunction", $";{script};", true);
        }

        protected void Mail(object sender, EventArgs args)
        {
            if (Session["mail"] != null && !(bool)Session["mail"])
                return;
            Session["mail"] = true;

            string correo = recover_email.Text;
            if (!ENUsuario.GetContraseña(correo, out string contraseña))
            {
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "error-correo", ";toast('error-correo');myModal.hide();", true);
                return;
            }

            //return true;
            SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 587);
            MailMessage message = new MailMessage();
            try
            {
                MailAddress fromAddress = new MailAddress("carswap77@gmail.com", "Carswap");

                MailAddress toAddress = new MailAddress(correo);

                message.From = fromAddress;
                message.To.Add(toAddress);
                message.Subject = "Recuperar contraseña";
                message.Body = $"La contraseña para tu cuenta es: '{contraseña}'";
                smtpClient.EnableSsl = true;
                smtpClient.Credentials = new System.Net.NetworkCredential("carswap77@gmail.com", "ejdp hppb jwxg aacy");

                smtpClient.Send(message);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", $";toast('error-correo');myModal.hide();", true);
            }
            ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", $";toast('correo-enviado');myModal.hide();", true);
        }

        protected void CerrarSesion(object sender, EventArgs args)
        {
            Session.Remove("usuario");
            Response.Redirect(Request.RawUrl);
        }
    }
}