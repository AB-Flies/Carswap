<%@ Page Title="" Language="C#" MasterPageFile="~/code/master/Menu.Master" AutoEventWireup="true" CodeBehind="Citas.aspx.cs" Inherits="Web.code.aspx.Citas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/flatpickr/dist/flatpickr.min.css">
    <link rel="canonical" href="https://getbootstrap.com/docs/5.3/examples/checkout/">
    <link rel="stylesheet" type="text/css" href="https://npmcdn.com/flatpickr/dist/themes/dark.css">
    <style >
        .list-group-item:first-child {
            border-radius: inherit;
        }

    #list-item {
border-bottom-left-radius: unset;
border-bottom-right-radius: unset
}
    </style>

    <script>
        function placeholders(obj) {

            Object.keys(obj).forEach((key) => {
                let element = document.getElementById('ContentPlaceHolder1_' + key)
                if (key == 'Datepicker')
                    document.getElementById('datepickerDiv').children[1].placeholder = obj[key]
                else
                    element.placeholder = obj[key];
            })
        }
    </script>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    
            
    <svg xmlns="http://www.w3.org/2000/svg" class="d-none">
      <symbol id="check2" viewBox="0 0 16 16">
        <path d="M13.854 3.646a.5.5 0 0 1 0 .708l-7 7a.5.5 0 0 1-.708 0l-3.5-3.5a.5.5 0 1 1 .708-.708L6.5 10.293l6.646-6.647a.5.5 0 0 1 .708 0z"></path>
      </symbol>
      <symbol id="circle-half" viewBox="0 0 16 16">
        <path d="M8 15A7 7 0 1 0 8 1v14zm0 1A8 8 0 1 1 8 0a8 8 0 0 1 0 16z"></path>
      </symbol>
      <symbol id="moon-stars-fill" viewBox="0 0 16 16">
        <path d="M6 .278a.768.768 0 0 1 .08.858 7.208 7.208 0 0 0-.878 3.46c0 4.021 3.278 7.277 7.318 7.277.527 0 1.04-.055 1.533-.16a.787.787 0 0 1 .81.316.733.733 0 0 1-.031.893A8.349 8.349 0 0 1 8.344 16C3.734 16 0 12.286 0 7.71 0 4.266 2.114 1.312 5.124.06A.752.752 0 0 1 6 .278z"></path>
        <path d="M10.794 3.148a.217.217 0 0 1 .412 0l.387 1.162c.173.518.579.924 1.097 1.097l1.162.387a.217.217 0 0 1 0 .412l-1.162.387a1.734 1.734 0 0 0-1.097 1.097l-.387 1.162a.217.217 0 0 1-.412 0l-.387-1.162A1.734 1.734 0 0 0 9.31 6.593l-1.162-.387a.217.217 0 0 1 0-.412l1.162-.387a1.734 1.734 0 0 0 1.097-1.097l.387-1.162zM13.863.099a.145.145 0 0 1 .274 0l.258.774c.115.346.386.617.732.732l.774.258a.145.145 0 0 1 0 .274l-.774.258a1.156 1.156 0 0 0-.732.732l-.258.774a.145.145 0 0 1-.274 0l-.258-.774a1.156 1.156 0 0 0-.732-.732l-.774-.258a.145.145 0 0 1 0-.274l.774-.258c.346-.115.617-.386.732-.732L13.863.1z"></path>
      </symbol>
      <symbol id="sun-fill" viewBox="0 0 16 16">
        <path d="M8 12a4 4 0 1 0 0-8 4 4 0 0 0 0 8zM8 0a.5.5 0 0 1 .5.5v2a.5.5 0 0 1-1 0v-2A.5.5 0 0 1 8 0zm0 13a.5.5 0 0 1 .5.5v2a.5.5 0 0 1-1 0v-2A.5.5 0 0 1 8 13zm8-5a.5.5 0 0 1-.5.5h-2a.5.5 0 0 1 0-1h2a.5.5 0 0 1 .5.5zM3 8a.5.5 0 0 1-.5.5h-2a.5.5 0 0 1 0-1h2A.5.5 0 0 1 3 8zm10.657-5.657a.5.5 0 0 1 0 .707l-1.414 1.415a.5.5 0 1 1-.707-.708l1.414-1.414a.5.5 0 0 1 .707 0zm-9.193 9.193a.5.5 0 0 1 0 .707L3.05 13.657a.5.5 0 0 1-.707-.707l1.414-1.414a.5.5 0 0 1 .707 0zm9.193 2.121a.5.5 0 0 1-.707 0l-1.414-1.414a.5.5 0 0 1 .707-.707l1.414 1.414a.5.5 0 0 1 0 .707zM4.464 4.465a.5.5 0 0 1-.707 0L2.343 3.05a.5.5 0 1 1 .707-.707l1.414 1.414a.5.5 0 0 1 0 .708z"></path>
      </symbol>
    </svg>

    
<div class="container" style="margin-top: 100px">
  <main>
    <div class="row g-5" style="
    justify-content: center;
">
      
      <div class="col-md-7 col-lg-8">
        <h1 class="mb-3">Añade una nueva cita</h1>
          <div class="row g-3">

              <hr class="my-2">

            <div class="col-12">
              <h4 class="mb-3">Selecciona una fecha</h4>

                <asp:TextBox runat="server" type="text" placeholder="dd/mm/aaaa" theme="dark" class="form-control" ID="Datepicker" aria-label="Reserva un día" />
               <div class="invalid-feedback" style="width: 90%; position: absolute; top: 35px">
                            Selecciona una fecha para añadir la cita
                        </div>              
  

              
            </div>
              <h4 class="mb-3">Selecciona un motivo</h4>

<div class="btn-group" role="group" aria-label="Basic radio toggle button group">
  <input  type="radio" class="btn-check" name="btnradio" id="consulta" value="Consulta" autocomplete="off" >
  <label class="btn btn-outline-primary" for="consulta">Consulta</label>

  <input type="radio" class="btn-check" name="btnradio" id="reparacion" value="Reparacion" autocomplete="off" >
  <label class="btn btn-outline-primary" for="reparacion">Reparación</label>

  <input  type="radio" class="btn-check" name="btnradio" id="recoger" value="RecogidaPedido" autocomplete="off" >
  <label class="btn btn-outline-primary" for="recoger">Recoger pedido</label>

    <input type="radio" class="btn-check" name="btnradio" id="otros" value="Otros" autocomplete="off" >
    <label class="btn btn-outline-primary" for="otros">Otros</label>
</div>
             
            <div class="col-12">
                <h4 class="mb-3">Selecciona una localizacion</h4>
             
             

                <ul class="list-group">
  <li class="list-group-item" id="list-item">
    <input runat="server" class="form-check-input me-1" type="radio" name="listGroupRadio" value="Madrid" id="madrid" >
    <label class="form-check-label" for="madrid">Madrid, Gran Vía</label>
  </li>
  <li class="list-group-item">
    <input runat="server" class="form-check-input me-1" type="radio" name="listGroupRadio" value="Barcelona" id="barcelona">
    <label class="form-check-label" for="barcelona">Barcelona, Paseo de Gracia</label>
  </li>
  <li class="list-group-item">
    <input runat="server" class="form-check-input me-1" type="radio" name="listGroupRadio" value="Valencia" id="valencia">
    <label class="form-check-label" for="valencia">Valencia, Puerto</label>
  </li>
</ul>
            </div>

           
            
          </div>

          <hr class="my-4">

          

          <div class="form-check">
             <asp:Button ID="btnAddCita" runat="server" CssClass="w-100 btn btn-primary btn-lg" OnClick="btnAddCita_Click" Text="Añadir cita" />

             
            
          </div>

          <hr class="my-4">

          <h1 class="mb-4">Tus citas</h1>
       
          <div style="
    justify-content: center;
    display: flex;
">

              <asp:Label ID="lblNoLogIn" runat="server" CssClass="alert alert-info" Visible="false" Text="Todavía no has iniciado sesión."></asp:Label>
          <asp:Label ID="lblNoCitas" runat="server" CssClass="alert alert-info" Visible="false" Text="Todavía no has reservado ninguna cita."></asp:Label>

          </div>
          
          

          <asp:Repeater ID="CitasRepeater" runat="server">
    <ItemTemplate>

        <div class="list-group">
  <a class="list-group-item list-group-item-action mb-2" aria-current="true">
    <div class="d-flex w-100 justify-content-between">
      <h5 class="mb-1"><%# Eval("Motivo") %></h5>
      <small><%# Eval("Fecha", "{0:dd/MM/yyyy}") %></small>
    </div>
    <p class="mb-1"><%# Eval("Ubicacion") %></p>
    
  </a>


     
    </ItemTemplate>
</asp:Repeater>

     

          <div class="my-3">
            

          
      </div>
    </div>
  </main>
</div>
<script src="https://cdn.jsdelivr.net/npm/flatpickr"></script>
                <script>
let date = new Date();
date.setMonth(date.getMonth() + 1)
flatpickr("#ContentPlaceHolder1_Datepicker", {
            dateFormat: "j/m/Y",
            altInput: true,
            altFormat: "j/m/Y",
            allowInput: false,
            maxDate: date,
            minDate:new Date(),
            
            
            position: 'auto right'
        });

                </script>   
    

</asp:Content>
