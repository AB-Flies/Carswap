<%@ Page Title="Productos" Language="C#" MasterPageFile="~/code/master/Menu.Master" AutoEventWireup="true" CodeBehind="Productos.aspx.cs" Inherits="Web.Productos" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <link href="../css/productos.css" rel="stylesheet">

    <style>
        .checkbox input {
            position: relative;
            left: -10px;
        }
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <svg xmlns="http://www.w3.org/2000/svg" class="d-none">
      <symbol id="check2" viewBox="0 0 16 16">
        <path d="M13.854 3.646a.5.5 0 0 1 0 .708l-7 7a.5.5 0 0 1-.708 0l-3.5-3.5a.5.5 0 1 1 .708-.708L6.5 10.293l6.646-6.647a.5.5 0 0 1 .708 0z"/>
      </symbol>
      <symbol id="circle-half" viewBox="0 0 16 16">
        <path d="M8 15A7 7 0 1 0 8 1v14zm0 1A8 8 0 1 1 8 0a8 8 0 0 1 0 16z"/>
      </symbol>
      <symbol id="moon-stars-fill" viewBox="0 0 16 16">
        <path d="M6 .278a.768.768 0 0 1 .08.858 7.208 7.208 0 0 0-.878 3.46c0 4.021 3.278 7.277 7.318 7.277.527 0 1.04-.055 1.533-.16a.787.787 0 0 1 .81.316.733.733 0 0 1-.031.893A8.349 8.349 0 0 1 8.344 16C3.734 16 0 12.286 0 7.71 0 4.266 2.114 1.312 5.124.06A.752.752 0 0 1 6 .278z"/>
        <path d="M10.794 3.148a.217.217 0 0 1 .412 0l.387 1.162c.173.518.579.924 1.097 1.097l1.162.387a.217.217 0 0 1 0 .412l-1.162.387a1.734 1.734 0 0 0-1.097 1.097l-.387 1.162a.217.217 0 0 1-.412 0l-.387-1.162A1.734 1.734 0 0 0 9.31 6.593l-1.162-.387a.217.217 0 0 1 0-.412l1.162-.387a1.734 1.734 0 0 0 1.097-1.097l.387-1.162zM13.863.099a.145.145 0 0 1 .274 0l.258.774c.115.346.386.617.732.732l.774.258a.145.145 0 0 1 0 .274l-.774.258a1.156 1.156 0 0 0-.732.732l-.258.774a.145.145 0 0 1-.274 0l-.258-.774a1.156 1.156 0 0 0-.732-.732l-.774-.258a.145.145 0 0 1 0-.274l.774-.258c.346-.115.617-.386.732-.732L13.863.1z"/>
      </symbol>
      <symbol id="sun-fill" viewBox="0 0 16 16">
        <path d="M8 12a4 4 0 1 0 0-8 4 4 0 0 0 0 8zM8 0a.5.5 0 0 1 .5.5v2a.5.5 0 0 1-1 0v-2A.5.5 0 0 1 8 0zm0 13a.5.5 0 0 1 .5.5v2a.5.5 0 0 1-1 0v-2A.5.5 0 0 1 8 13zm8-5a.5.5 0 0 1-.5.5h-2a.5.5 0 0 1 0-1h2a.5.5 0 0 1 .5.5zM3 8a.5.5 0 0 1-.5.5h-2a.5.5 0 0 1 0-1h2A.5.5 0 0 1 3 8zm10.657-5.657a.5.5 0 0 1 0 .707l-1.414 1.415a.5.5 0 1 1-.707-.708l1.414-1.414a.5.5 0 0 1 .707 0zm-9.193 9.193a.5.5 0 0 1 0 .707L3.05 13.657a.5.5 0 0 1-.707-.707l1.414-1.414a.5.5 0 0 1 .707 0zm9.193 2.121a.5.5 0 0 1-.707 0l-1.414-1.414a.5.5 0 0 1 .707-.707l1.414 1.414a.5.5 0 0 1 0 .707zM4.464 4.465a.5.5 0 0 1-.707 0L2.343 3.05a.5.5 0 1 1 .707-.707l1.414 1.414a.5.5 0 0 1 0 .708z"/>
      </symbol>
    </svg>

<main data-bs-theme="dark">
    <div id="myCarousel" class="carousel slide mb-6" data-bs-ride="carousel">
    <div class="carousel-indicators">
      <button type="button" data-bs-target="#myCarousel" data-bs-slide-to="0" class="active" aria-current="true" aria-label="Slide 1"></button>
      <button type="button" data-bs-target="#myCarousel" data-bs-slide-to="1" aria-label="Slide 2"></button>
      <button type="button" data-bs-target="#myCarousel" data-bs-slide-to="2" aria-label="Slide 3"></button>
    </div>
    <div class="carousel-inner">
      <div class="carousel-item active" id="item1">
        <div class="container">
          <div class="carousel-caption text-start">
            <h1>Coches al mejor precio</h1>
            <p class="opacity-75">Compra tu coche nuevo con las precios del mercado</p>
            <p><a class="btn btn-lg btn-primary" href="#album">Compra ya</a></p>
          </div>
        </div>
      </div>
      <div class="carousel-item" id="item2">
        <div class="container">
          <div class="carousel-caption">
            <h1>Nosotros te cuidamos</h1>
            <p>Contrata nuestros seguros y despreocúpate de cualquier daño material</p>
            <p><asp:LinkButton runat="server" PostBackUrl="~/code/aspx/Seguros.aspx" class="btn btn-lg btn-primary">Ver más</asp:LinkButton></p>
          </div>
        </div>
      </div>
      <div class="carousel-item" id="item3">
        <div class="container">
          <div class="carousel-caption text-end">
            <h1>¿No necesitas siempre el coche?</h1>
            <p> No hace falta que compres uno, contrata nuestro servicio de renting para cualquier producto de la tienda</p>
            <p><a class="btn btn-lg btn-primary" href="#album">Ver productos</a></p>
          </div>
        </div>
      </div>
    </div>
    <button class="carousel-control-prev" type="button" data-bs-target="#myCarousel" data-bs-slide="prev">
      <span class="carousel-control-prev-icon" aria-hidden="true"></span>
      <span class="visually-hidden">Previous</span>
    </button>
    <button class="carousel-control-next" type="button" data-bs-target="#myCarousel" data-bs-slide="next">
      <span class="carousel-control-next-icon" aria-hidden="true"></span>
      <span class="visually-hidden">Next</span>
    </button>
  </div>

  <div class="album py-5 bg-body-tertiary" id="album">
    <div class="container">

      <asp:Panel ID="Container" runat="server" OnLoad="ReadProducts" class="row row-cols-1 row-cols-sm-2 row-cols-md-3 g-3" data-masonry ='{"percentPosition": true }'>
      </asp:Panel>
    </div>
  </div>

</main>

	<div class="dropdown" style="position:fixed; top: 100px; right: 25px;">
                  <button class="btn btn-secondary" 
                      style="background:rgb(28, 30, 31) !important; border-radius: 50%; width: 50px; height: 50px"
                      type="button" data-bs-toggle="dropdown" data-bs-auto-close="outside" aria-expanded="false">
                    <i class="fa-solid fa-filter fa-xl"></i>
                    </button>
              
              <ul class="dropdown-menu text-small" style="padding-right: 10px; padding-left: 10px">
                <li style="width: 220px">
                    <asp:DropDownList ID="Tipo" runat="server" CssClass="dropdown-item">
                        <asp:ListItem Text="--Tipo de producto--"></asp:ListItem>
                    </asp:DropDownList>
                </li>
                <li>
                    <asp:DropDownList ID="Marca" runat="server" CssClass="dropdown-item">
                        <asp:ListItem Text="--Marca--"></asp:ListItem>
                    </asp:DropDownList>
                </li>
                <li>
                    <asp:CheckBox ID="CheckBox" runat="server" CssClass="dropdown-item checkbox" Text="Solo productos en stock" />
                </li>
                <li>
                  <hr class="dropdown-divider">
                </li>
                <li><asp:Button runat="server" class="dropdown-item" Text="Aplicar" OnClick="Filtrar"></asp:Button></li>
              </ul>
            </div>

    <div class="toast-container position-fixed bottom-0 end-0 p-3">
        <div id="already-in-cart" class="toast" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="toast-header" style="color: rgb(220, 57, 45)">
                <i class="fa-solid fa-exclamation"></i>
                <strong class="me-auto" style="margin-left: 20px">Error</strong>
                <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
            <div id="already-in-cart-body" class="toast-body">
                ¡Ya tenías unidades de x producto en el carrito, solo se han añadido y unidades!
            </div>
        </div>
        <div id="added-to-cart" class="toast" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="toast-header" style="color: #75b798">
                <i class="fa-solid fa-check"></i>
                <strong class="me-auto" style="margin-left: 20px">Operación realizada correctamente</strong>
                <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
            <div class="toast-body" id="added-to-cart-body">
                ¡Se han añadido x unidades de y al carrito!
            </div>
        </div>
    </div>


<script async src="https://cdn.jsdelivr.net/npm/masonry-layout@4.2.2/dist/masonry.pkgd.min.js" integrity="sha384-GNFwBvfVxBkLMJpYMOABq3c+d3KnQxudP/mGPkzpZSTYykLBNsZEnG2D9G/X/+7D" crossorigin="anonymous"></script></body>
<script type="text/javascript" language="javascript">
    function Tremble(f) {
        let button = document.getElementById(f)
        if (button.classList.contains('trembling'))
            button.classList.remove('trembling');
        button.classList.add('trembling')
    }
</script>
</asp:Content>
