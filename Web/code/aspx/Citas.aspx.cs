using System;
using Library;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Web.code.aspx
{
    public partial class Citas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUserAppointments();
                this.DataBind();
            }
        }

        private void LoadUserAppointments()
        {
            if (Session["usuario"] != null)
            {
                uint userId = Convert.ToUInt32(Session["usuario"]);
                List<ENCita> citas = ENCita.ReadAll(userId);


                if (citas != null)
                {
                    CitasRepeater.DataSource = citas;
                    CitasRepeater.DataBind();
                }
                else
                {

                    lblNoCitas.Visible = true;
                }
            }
            else
            {

                lblNoLogIn.Visible = true;
                Response.Redirect("~/code/aspx/Cover.aspx");


            }
        }

        protected void btnAddCita_Click(object sender, EventArgs e)
        {
            if (Session["usuario"] != null)
            {
                ENCita nuevaCita = new ENCita() { Id = Convert.ToUInt32(Session["usuario"]) };
                nuevaCita.Fecha = DateTime.Parse(Datepicker.Text);
                nuevaCita.Ubicacion = GetSelectedUbicacion();
                //nuevaCita.Id = Convert.ToUInt32(Session["usuario_id"]);


                nuevaCita.Motivo = (ENCita.MotivoEnum)Enum.Parse(typeof(ENCita.MotivoEnum), GetSelectedMotivo());


                if (nuevaCita.Create(Convert.ToUInt32(Session["usuario"])))
                {
                    lblNoCitas.Visible = false;
                    LoadUserAppointments();
                }
            }

        }

        private string GetSelectedUbicacion()
        {
            // Chequea cada radio button para ver cuál está seleccionado
            if (madrid.Attributes["checked"] != null)
                return madrid.Attributes["value"];
            else if (barcelona.Attributes["checked"] != null)
                return barcelona.Attributes["value"];
            else if (valencia.Attributes["checked"] != null)
                return valencia.Attributes["value"];
            return ""; // Devuelve un string vacío si ninguno está seleccionado
        }

        private string GetSelectedMotivo()
        {
            return Request.Form["btnradio"];
        }

    }
}