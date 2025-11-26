using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Library;

namespace Web.code.aspx
{
    public partial class Datos : System.Web.UI.Page
    {
        private ENUsuario usuario;
        string commandInQueue;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["usuario"] == null)
                Response.Redirect("~/code/aspx/Cover.aspx");


            usuario = new ENUsuario()
            {
                Id = Convert.ToUInt32(Session["usuario"])
            };

            if (!usuario.Read())
            {
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", "toast('error-load');", true);
                usuario = null;
                return;
            }

            if (!IsPostBack)
            {
                if (usuario.Telefono == "")
                    Select("+34");
                else
                    Select(usuario.Telefono.Substring(0, usuario.Telefono.IndexOf(' ')));
                Session["editing"] = false;
            }

            string imagen = usuario.Imagen(Server.MapPath("~/assets/images/usuarios"));
            if (imagen != null)
            {
                FotoDiv.Style["background-image"] = $"url(../../assets/images/usuarios/{Path.GetFileName(imagen)})";
            }

            string command =
                    ";placeholders({" +
                        $"{Nombre.ID}: '{usuario.Nombre}'," +
                        $"{Apellidos.ID}: '{usuario.Apellidos}'," +
                        $"{Telefono.ID}: '{usuario.Telefono.Substring(usuario.Telefono.IndexOf(' ') + 1)}'," +
                        $"{Correo.ID}: '{usuario.CorreoElectronico}'," +
                        $"{Direccion.ID}: '{usuario.Direccion}'," +
                        $"{CP.ID}: '{(usuario.CodigoPostal == 0 ? "" : usuario.CodigoPostal.ToString("D5"))}'," +
                        $"{Datepicker.ID}: '{(usuario.FechaNacimiento == new DateTime() ? "" : usuario.FechaNacimiento.ToString("dd/MM/yyyy"))}'" +
                        "});" + 
                        $"ref('{(usuario.Telefono == "" ? "+34" : usuario.Telefono.Substring(0, usuario.Telefono.IndexOf(' ')))}');";

            if (!IsPostBack)
            {
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "placeholders", command, true);
                commandInQueue = "";
            }
            else
                commandInQueue = command;
        }

        protected void CambiarImagen(object sender, EventArgs e)
        {
            FotoInput.CssClass = FotoInput.CssClass.Replace(" is-valid", "").Replace(" is-invalid", "");
            List<string> extensionesValidas = new List<string>
            {
                ".png", ".jpg", ".jpeg"
            };
            if (!FotoInput.HasFile)
            {
                InvalidFeedbackFoto.Controls.Clear();
                InvalidFeedbackFoto.Controls.Add(new LiteralControl("No se ha introducido ningún archivo"));
                FotoInput.CssClass += " is-invalid";
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", commandInQueue, true);
            }
            else if (!extensionesValidas.Contains(Path.GetExtension(FotoInput.FileName)))
            {
                InvalidFeedbackFoto.Controls.Clear();
                InvalidFeedbackFoto.Controls.Add(new LiteralControl("Se permiten las siguientes extensiones: .jpg, .jpeg y .png"));
                FotoInput.CssClass += " is-invalid";
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", commandInQueue, true);
            }
            else if (Session["last-image"] == null || (string)Session["last-image"] != FotoInput.FileName)
            {
                string absolutePath = Server.MapPath("~/assets/images/usuarios/");
                string fileName = usuario.Id + Path.GetExtension(FotoInput.FileName);

                string filePath = Path.Combine(absolutePath, fileName);
                FotoInput.SaveAs(filePath);


                FotoInput.CssClass += " is-valid";
                FotoDiv.Style["background-image"] = $"url(../../assets/images/usuarios/{fileName})";
                Session["last-image"] = FotoInput.FileName;
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", commandInQueue + ";toast('imagen-guardada');", true);
            } else
            {
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", commandInQueue, true);

            }
        }

        protected void Editar(object sender, EventArgs args)
        {
            ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "edit", "edit();" + commandInQueue, true);
            Session["editing"] = true;
        }

        protected void Select(object sender, EventArgs args)
        {
            PrefijoInternacional.Text = (sender as LinkButton).ID.Replace('_', '+');
            Session["lastPrefix"] = PrefijoInternacional.Text;
            PrefijoInternacional.CssClass = PrefijoInternacional.CssClass.Replace(" disabled", "");
            Telefono.Attributes.Remove("disabled");

            editar.Style["transform"] = "translateY(-50px)";
            editar.Style["opacity"] = "0";
            editar.Style["pointer-events"] = "none";

            guardar.Style["opacity"] = "1";
            cancelar.Style["opacity"] = "1";
            guardar.Style["transform"] = "translateY(-48px)";
            cancelar.Style["transform"] = "translateY(-48px)";
            guardar.Style["pointer-events"] = "auto";
            cancelar.Style["pointer-events"] = "auto";

            Telefono.Attributes["placeholder"] = usuario.Telefono.Substring(usuario.Telefono.IndexOf(' ') + 1);
        }

        private void Select(string str)
        {
            PrefijoInternacional.Text = str;
            Session["lastPrefix"] = PrefijoInternacional.Text;
        }

        protected void Guardar(object sender, EventArgs args)
        {
            if (!(bool)Session["editing"]) return;

            bool incorrect = false;

            Validate(ref incorrect, Nombre, e => e.Length <= 50);
            Validate(ref incorrect, Apellidos, e => e.Length <= 50);
            Validate(ref incorrect, Telefono, e => Regex.IsMatch(e.Replace(" ", ""), "[0-9]{9}"));
            Validate(ref incorrect, Correo, e => Regex.IsMatch(e, "[a-zA-Z0-9._%+-]@[a-zA-Z0-9.-].[a-zA-Z]{2,}"));
            Validate(ref incorrect, Direccion, e => true);
            // Solo se tiene en cuenta el formato español para los códigos postales
            Validate(ref incorrect, CP, e => Regex.IsMatch(e, "[0-9]{5}"));
            Validate(ref incorrect, Datepicker, e => Regex.IsMatch(e, "[0-9]{2}/[0-9]{2}/[0-9]{5}") && DateTime.Now.AddYears(-18) >= GetDate(e));

            if (incorrect)
            {
                return;
            }

            ChangeIfNotEmpty("Nombre", Nombre.Text, e => e);
            ChangeIfNotEmpty("Apellidos", Apellidos.Text, e => e);
            ChangeIfNotEmpty("CorreoElectronico", Correo.Text, e => e);
            usuario.Telefono = usuario.Telefono.Replace(usuario.Telefono.Substring(0, usuario.Telefono.IndexOf(' ')), PrefijoInternacional.Text);
            ChangeIfNotEmpty("Telefono", Telefono.Text, e => PrefijoInternacional.Text + " " + e.Replace(" ", ""));
            ChangeIfNotEmpty("Direccion", Direccion.Text, e => e);
            ChangeIfNotEmpty("CodigoPostal", CP.Text, e => uint.Parse(e));
            ChangeIfNotEmpty("FechaNacimiento", Datepicker.Text, e => GetDate(e));

            /*ENUsuario usuario = new ENUsuario()
            {
                Nombre = Nombre.Text,
                Apellidos = Apellidos.Text,
                Telefono = PrefijoInternacional.InnerText + " " + Telefono.Text.Replace(" ", ""),
                CorreoElectronico = Correo.Text,
                Direccion = Direccion.Text,
                CodigoPostal = uint.Parse(CP.Text),
                FechaNacimiento = GetDate(Datepicker.Text)
            };*/

            if (!usuario.Update())
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", commandInQueue + ";edit();toast('error-guardado');", true);
            else
            {
                Select(usuario.Telefono.Substring(0, usuario.Telefono.IndexOf(' ')));

                usuario.Read();
                string command = ";endEdit();" +
                    $"ref('{usuario.Telefono.Substring(0, usuario.Telefono.IndexOf(' '))}');" +
                    "toast('datos-guardados');" +
                    "placeholders({" +
                        $"{Nombre.ID}: '{usuario.Nombre}'," +
                        $"{Apellidos.ID}: '{usuario.Apellidos}'," +
                        $"{Telefono.ID}: '{usuario.Telefono.Substring(usuario.Telefono.IndexOf(' ') + 1)}'," +
                        $"{Correo.ID}: '{usuario.CorreoElectronico}'," +
                        $"{Direccion.ID}: '{usuario.Direccion}'," +
                        $"{CP.ID}: '{(usuario.CodigoPostal == 0 ? "" : usuario.CodigoPostal.ToString("D5"))}'," +
                        $"{Datepicker.ID}: '{(usuario.FechaNacimiento == new DateTime() ? "" : usuario.FechaNacimiento.ToString("dd/MM/yyyy"))}'" +
                    "});";
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", command, true);
            }

            Session["editing"] = false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <param name="incorrect"></param>
        /// <param name="CssClass"></param>
        /// <param name="func"> Should return true if text is incorrect </param>
        private void Validate(ref bool incorrect, TextBox tb, Func<string, bool> func)
        {
            if (tb.Text == "")
            {
                tb.CssClass = tb.CssClass.Replace(" is-valid", "").Replace(" is-invalid", "");
            }
            else if (!func(tb.Text))
            {
                tb.CssClass = tb.CssClass.Replace(" is-valid", "") + " is-invalid";
                incorrect = true;
            }
            else
            {
                tb.CssClass = tb.CssClass.Replace(" is-invalid", "") + " is-valid";
            }
        }

        private DateTime GetDate(string str)
        {
            string[] strs = str.Split('/');
            return new DateTime(int.Parse(strs[2]), int.Parse(strs[1]), int.Parse(strs[0]));
        }

        private void ChangeIfNotEmpty<T>(string propertyName, string txt, Func<string, T> func)
        {
            if (txt != "")
            {
                var setter = usuario.GetType().GetProperty(propertyName).GetSetMethod();
                setter.Invoke(usuario, new object[] { func(txt) });
            }
        }

        protected void EliminarCuenta(object sender, EventArgs e)
        {
            string imagen = usuario.Imagen(Server.MapPath("~/assets/images/usuarios"));
            if (imagen != null)
                File.Delete(imagen);
            if (!usuario.Delete())
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "toast", commandInQueue + "toast('error-borrado');", true);
            else
                Response.Redirect("~/code/aspx/Cover.aspx");
        }
    }
}