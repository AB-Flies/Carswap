using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using Library; // Asegúrate de que el namespace es correcto para ENCarrito y ENProducto
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;

namespace Web
{
    public partial class Carrito : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {   
                LoadCarritoProducts();
                ENCarrito carrito = GetCurrentCarrito();
                //rptCarrito.DataBind();
                this.DataBind();

            }
            
        }

        protected void Submit_Click(object sender, EventArgs e)
        {
            bool isValid = true;
            
            if (TotalItems() == 0)
            {
                // Mostrar un mensaje de error y salir del método
                ScriptManager.RegisterStartupScript(this, GetType(), "showErrorToast", "new bootstrap.Toast(document.getElementById('error-carrito')).show();", true);
                return; // Salir del método para no procesar nada más
            }
            // Validaciones para los datos del formulario de envío
            if (!Regex.IsMatch(firstName.Text, @"^[a-zA-ZñÑáéíóúÁÉÍÓÚ\s]+$") || string.IsNullOrWhiteSpace(firstName.Text))
            {
                isValid = false;
            }

            if (!Regex.IsMatch(lastName.Text, @"^[a-zA-ZñÑáéíóúÁÉÍÓÚ\s]+$") || string.IsNullOrWhiteSpace(lastName.Text))
            {
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(Usuario.Text))
            {
                isValid = false;
            }

            if (!Regex.IsMatch(email.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$") || string.IsNullOrWhiteSpace(email.Text))
            {
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(address.Text))
            {
                isValid = false;
            }
            
            if (!Regex.IsMatch(cp.Text, @"^\d{5}$"))
            {
                isValid = false;
            }

            // Validaciones para la información de pago
            if (string.IsNullOrWhiteSpace(txtCardName.Text))
            {
                isValid = false;
            }
            if (!IsValidCardNumber(txtCardNumber.Text))
            {
                isValid = false;
            }

            if (!IsValidExpirationDate(txtExpirationDate.Text))
            {
                isValid = false;
            }

            if (!IsValidCVV(txtCVV.Text))
            {
                isValid = false;
            }

            // Si todas las validaciones son correctas, procesar el pedido
            if (isValid)
            {
                ENCarrito carrito = GetCurrentCarrito();
                if (carrito != null)
                {
                    ENPedido pedido = new ENPedido();
                    if (pedido.Create())
                    {
                        foreach (var item in carrito.Productos)
                        {
                            ENProducto producto = new ENProducto { Id = item.Key };
                            if (producto.Read())
                            {
                                producto.Stock -= item.Value; // Disminuir el stock
                                producto.Update(); // Actualizar el producto en la base de datos
                            }
                        }
                        //lblErrorMessage.Text = "Pedido creado con éxito.";
                        //lblErrorMessage.CssClass = "text-success"; // Bootstrap class para poner el texto en verde
                        ScriptManager.RegisterStartupScript(this, GetType(), "showSuccessToast", "new bootstrap.Toast(document.getElementById('correo-enviado')).show();", true);
                        carrito.Clear(); // Limpia el carrito
                        this.DataBind(); // Actualiza los datos en la página
                    }
                    else
                    {
                        //lblErrorMessage.Text = "No se ha podido realizar el pedido. Revisa los datos.";
                        //lblErrorMessage.CssClass = "text-danger"; // Bootstrap class para poner el texto en rojo
                        ScriptManager.RegisterStartupScript(this, GetType(), "showErrorToast", "new bootstrap.Toast(document.getElementById('error-correo')).show();", true);
                    }
                }
            }
            else
            {
                //lblErrorMessage.Text = "No se ha podido realizar el pedido. Revisa los datos.";
                //lblErrorMessage.CssClass = "text-danger"; // Bootstrap class para poner el texto en rojo
                ScriptManager.RegisterStartupScript(this, GetType(), "showErrorToast", "new bootstrap.Toast(document.getElementById('error-correo')).show();", true);

            }
        }

        private bool IsValidCardNumber(string cardNumber)
        {
            return Regex.IsMatch(cardNumber, "^[0-9]{16}$"); // Simplificado, considera un patrón más complejo
        }

        private bool IsValidExpirationDate(string expirationDate)
        {
            return Regex.IsMatch(expirationDate, "^(0[1-9]|1[0-2])\\/([0-9]{2})$");
        }

        private bool IsValidCVV(string cvv)
        {
            return Regex.IsMatch(cvv, "^[0-9]{3,4}$");
        }

        private void LoadCarritoProducts()
        {
            ENCarrito carrito = GetCurrentCarrito();
            if (carrito == null)
            {
                System.Diagnostics.Debug.WriteLine("Carrito es null");
            }

            else
            {
                var productos = ConvertToProductList(carrito.Productos);
                rptCarrito.DataSource = productos;
                rptCarrito.DataBind();
                System.Diagnostics.Debug.WriteLine("Productos en el carrito: " + productos.Count);
            }
            
        }

        private List<ProductViewModel> ConvertToProductList(Dictionary<uint, uint> productos)
        {
            List<ProductViewModel> productList = new List<ProductViewModel>();
            foreach (var item in productos)
            {
                ENProducto producto = new ENProducto { Id = item.Key };
                if (producto.Read(false))
                {
                    productList.Add(new ProductViewModel
                    {
                        ProductoId = item.Key,
                        NombreProducto = producto.Marca.Marca +" "+ producto.Nombre,
                        CantidadProducto = item.Value,
                        PrecioProducto = (float)producto.Precio * item.Value
                    });
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("Producto no encontrado: " + item.Key);
                }
            }
            return productList;
        }

        private ENCarrito GetCurrentCarrito()
        {
            if (Session["usuario"] != null)
            {
                uint usuarioId = (uint)Session["usuario"];
                ENCarrito carrito = ENCarrito.Read(usuarioId);

                
                
                return carrito; // Asegura que este método devuelva el carrito correcto
            }
            else
            {
                HttpCookie carritoCookie = Request.Cookies["carrito"];
                if (carritoCookie != null)
                {
                    uint carritoId = uint.Parse(carritoCookie.Value);
                    return ENCarrito.Read(carritoId);
                }
                else
                {
                    return null; // o crear un carrito nuevo si es necesario
                }
            }
        }

        public int TotalItems()
        {
            ENCarrito carrito = GetCurrentCarrito();
            return carrito != null ? carrito.Productos.Count : 0;
        }

        public string TotalPrice()
        {
            float total = 0;
            ENCarrito carrito = GetCurrentCarrito();
            if (carrito != null)
            {
                foreach (var item in carrito.Productos)
                {
                    ENProducto producto = new ENProducto { Id = item.Key };
                    if (producto.Read(false))
                    {
                        total += (float)producto.Precio * item.Value;
                    }
                }
            }
            return total.ToString("N2");
        }

        protected void RemoveProduct_Command(object sender, CommandEventArgs e)
        {
            uint productId = Convert.ToUInt32(e.CommandArgument);
            ENCarrito carrito = GetCurrentCarrito();

            if (carrito != null && carrito.Productos.ContainsKey(productId))
            {
                // Disminuir la cantidad o eliminar si es necesario
                if (carrito.Productos[productId] > 1)
                {
                    carrito.Productos[productId]--;
                }
                else
                {
                    carrito.Productos.Remove(productId);
                }

                // Actualizar la base de datos
                if (carrito.Update(productId, carrito.Productos.ContainsKey(productId) ? carrito.Productos[productId] : 0))
                {
                    LoadCarritoProducts(); // Recarga los productos del carrito para reflejar los cambios
                    this.DataBind();
                    lblErrorMessage.Text = "Producto actualizado.";
                    lblErrorMessage.CssClass = "text-success";
                }
                else
                {
                    lblErrorMessage.Text = "Error al actualizar el producto.";
                    lblErrorMessage.CssClass = "text-danger";
                }
            }
        }
        protected void SelectPrefix(object sender, EventArgs e)
        {
            LinkButton btn = (LinkButton)sender;
            string selectedPrefix = btn.CommandArgument;
            PrefijoInternacional.Text = selectedPrefix;
            Usuario.Text = selectedPrefix + " " + Usuario.Text.Split(' ')[1]; // Mantenemos solo la parte del número de teléfono
        }


    }

    public class ProductViewModel
    {
        public uint ProductoId { get; set; }
        public string NombreProducto { get; set; }
        public uint CantidadProducto { get; set; }
        public float PrecioProducto { get; set; }
    }
}
