<%@ Page Title="" Language="C#" MasterPageFile="~/code/master/Menu.Master" AutoEventWireup="true" CodeBehind="Producto.aspx.cs" Inherits="Web.Producto" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="icon" type="image/x-icon" href="assets/favicon.ico" />
    <!-- Bootstrap icons-->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.5.0/font/bootstrap-icons.css" rel="stylesheet" />
    <!-- Core theme CSS (includes Bootstrap)-->

    <style>
        .date {
            font-size: 11px
        }



        .comment-text {
            font-size: 16px
        }

        .fs-12 {
            font-size: 12px
        }

        .shadow-none {
            box-shadow: none
        }

        .name {
            color: #007bff
        }

        .cursor:hover {
            color: blue
        }

        .cursor {
            cursor: pointer
        }

        .rounded-circle {
            margin-right: 20px;
            --size: 45px;
            width: var(--size) !important;
            height: var(--size) !important;
        }

        .vote {
            text-decoration: none;
            font-size: 40px;
            color: white;
        }

            .vote:hover {
                color: unset;
            }

        .sort-link {
            text-decoration: none;
            color: white;
            transition: 0.2s;
            font-weight: 600;
        }

            .sort-link:hover,
            .sort-link.selected {
                color: rgb(220, 57, 45) !important;
            }

            .sort-link.sort-link.selected {
                text-decoration: underline;
                text-underline-offset: 0.4em;
                text-decoration-thickness: 0.2em;
            }

        .col-md-6 {
            width: 100%;
            max-width: 960px;
        }

        .accordion-button {
            z-index: 0 !important;
        }

        .vote {
            width: 36px;
            display: inline-block;
        }

        #ContentPlaceHolder1_inputQuantity {
            max-width: 4rem;
        }


        .lead {
            font-size: 1.05rem;
            margin-top: 10px;
        }

        .correct-label {
            bottom: -10px
        }

        .input-date::-webkit-inner-spin-button,
        .input-date::-webkit-calendar-picker-indicator {
            display: none;
            -webkit-appearance: none;
        }

        input::-webkit-outer-spin-button,
        input::-webkit-inner-spin-button {
            -webkit-appearance: none;
            margin: 0;
        }

        /* Firefox */
        input[type=number] {
            -moz-appearance: textfield;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="py-5">
        <div class="container px-4 px-lg-5 my-5">
            <div class="row gx-4 gx-lg-5 align-items-center" style="flex-direction: column;">
                <div class="col-md-6" style="justify-content: center; display: flex;">
                    <asp:Image runat="server" ID="ImageControl"
                        class="card-img-top mb-5 mb-md-0" Style="width: auto; height: 500px;"
                        ImageUrl="../../assets/images/placeholder.png" alt="Imagen del producto" />
                </div>
                <asp:Panel runat="server" OnLoad="LoadInfo" CssClass="col-md-6">
                    <h1 class="display-5 fw-bolder" runat="server" id="nombre">Hola</h1>
                    <div class="fs-5 mb-5" style="margin-bottom: 2rem !important">

                        <span><span id="precio" runat="server">0.00</span>€</span>
                        <br />
                        <small id="stock" runat="server"></small>
                        <small class="text-body-secondary" id="rentStock" runat="server"></small>
                    </div>
                    <asp:Panel runat="server" CssClass="d-flex" Style="margin-bottom: 30px; margin-top: 40px;">
                        <asp:UpdatePanel runat="server">
                            <ContentTemplate>
                                <asp:LinkButton runat="server" OnClick="AñadirCarrito"
                                    class="btn btn-primary flex-shrink-0" type="button"
                                    Text="<i class='bi-cart-fill me-1'></i> Añadir al carrito" />
                            </ContentTemplate>
                        </asp:UpdatePanel>

                        <div style="margin-left: 20px; position: relative">
                            <small class="text-body-secondary" style="position: absolute; top: -25px">Cantidad: </small>
                            <asp:TextBox runat="server" CssClass="form-control text-center me-3" ID="inputQuantity" />
                        </div>
                    </asp:Panel>
                    <div class="d-flex" style="margin-bottom: 30px; flex-direction: row; align-items: center; justify-content: start; gap: 40px">
                        <asp:Button runat="server" OnClick="ContratarSeguro" CssClass="btn btn-outline-light" Text="Contratar seguro" />

                        <div runat="server" id="CorrectLabelRenting" class="dropdown" style="display: flex; flex-direction: column">
                            <div style="display: flex; justify-content: center; width: 100%">
                                <button runat="server" id="RentingButton" class="btn btn-outline-light flex-shrink-0" type="button"
                                    data-bs-toggle="dropdown" aria-expanded="false" data-bs-auto-close="outside">
                                    Contratar renting &nbsp;&nbsp;
                                    <i class='fa-solid fa-caret-down'></i>
                                </button>

                                <asp:UpdatePanel runat="server" class="dropdown-menu p-4" style="width: max-content">
                                    <ContentTemplate>
                                    <div style="display: flex; flex-direction: row; gap: 20px">
                                        <div class="mb-3">
                                            <label for="exampleDropdownFormEmail2" class="form-label">Nombre en la tarjeta</label>
                                            <asp:TextBox runat="server" ID="RentingNombre" type="text" CssClass="form-control" autocomplete="off" />
                                            <asp:Panel runat="server" ID="RentingNombreFeedback" CssClass="invalid-feedback"></asp:Panel>
                                        </div>
                                        <div class="mb-3">
                                            <label for="exampleDropdownFormEmail2" class="form-label">Número de tarjeta</label>
                                            <asp:TextBox runat="server" ID="RentingNumero" type="text" CssClass="form-control" autocomplete="off" />
                                            <asp:Panel runat="server" ID="RentingNumeroFeedback" CssClass="invalid-feedback"></asp:Panel>
                                        </div>
                                    </div>
                                    <div style="display: flex; flex-direction: row; gap: 20px; justify-content: space-between">
                                        <div class="mb-3">
                                            <label for="exampleDropdownFormEmail2" class="form-label">Fecha de expiración</label>
                                            <div style="display: flex; flex-direction: row; gap: 10px; align-items: center">
                                                <asp:DropDownList ID="Month2" CssClass="form-select" runat="server" Style="width: 5rem">
                                                </asp:DropDownList>
                                                <span style="font-size: 1.25rem">/ </span>
                                                <asp:DropDownList ID="Year2" CssClass="form-select" runat="server">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="mb-3">
                                            <label for="exampleDropdownFormEmail2" class="form-label input-number">CVV</label>
                                            <asp:TextBox runat="server" ID="RentingCVV" type="number" CssClass="form-control" autocomplete="off" />
                                            <asp:Panel runat="server" ID="RentingCVVFeedback" CssClass="invalid-feedback"></asp:Panel>
                                        </div>
                                    </div>

                                    <ul class="list-group" style="margin-bottom: 20px">
                                        <li class="list-group-item">
                                            <input class="form-check-input me-1" type="radio" name="listGroupRadio" value="" checked runat="server" id="MensualInput">
                                            <label class="form-check-label" for="firstRadio">1 mes</label>
                                            <span style="right: 20px; position: absolute; font-weight: 700" id="Mensual" runat="server"></span>
                                        </li>
                                        <li class="list-group-item">
                                            <input class="form-check-input me-1" type="radio" name="listGroupRadio" value="" runat="server" id="TrimestralInput">
                                            <label class="form-check-label" for="firstRadio">3 meses</label>
                                            <span style="right: 20px; position: absolute; font-weight: 700" runat="server" id="Trimestral"></span>
                                        </li>
                                        <li class="list-group-item">
                                            <input class="form-check-input me-1" type="radio" name="listGroupRadio" value="" runat="server" id="SemestralInput">
                                            <label class="form-check-label" for="secondRadio">6 meses</label>
                                            <span style="right: 20px; position: absolute; font-weight: 700" runat="server" id="Semestral"></span>
                                        </li>
                                        <li class="list-group-item">
                                            <input class="form-check-input me-1" type="radio" name="listGroupRadio" value="" runat="server" id="AnualInput">
                                            <label class="form-check-label" for="thirdRadio">1 año</label>
                                            <span style="right: 20px; position: absolute; font-weight: 700" runat="server" id="Anual"></span>
                                        </li>
                                    </ul>
                                    
                                    <asp:Button type="submit" class="btn btn-primary" OnClick="ContratarRenting" Text="Contratar renting" runat="server" />

                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <small runat="server" id="SmallRenting" style="margin-top: 5px; color: rgba(255, 255, 255, 0.5)">
                                <asp:Label ID="RentingLabel" runat="server" Text="Podrás reservar cuando no quede stock"></asp:Label>
                            </small>
                        </div>

                        <div runat="server" id="correctLabel" class="dropdown" style="display: flex; flex-direction: column">
                            <div style="display: flex; justify-content: center; width: 100%">
                                <button runat="server" id="ReservarButton" class="btn btn-outline-light flex-shrink-0" type="button"
                                    data-bs-toggle="dropdown" aria-expanded="false" data-bs-auto-close="outside">
                                    Reservar &nbsp;
                                    <i class='fa-solid fa-caret-down'></i>
                                </button>

                                <asp:UpdatePanel runat="server" class="dropdown-menu p-4" style="width: max-content">
                                    <ContentTemplate>

                                        <div style="display: flex; flex-direction: row; gap: 20px">
                                            <div class="mb-3">
                                                <label for="exampleDropdownFormEmail2" class="form-label">Nombre en la tarjeta</label>
                                                <asp:TextBox runat="server" ID="ReservarNombre" type="text" CssClass="form-control" autocomplete="off" />
                                                <asp:Panel runat="server" ID="ReservarNombreFeedback" CssClass="invalid-feedback"></asp:Panel>
                                            </div>
                                            <div class="mb-3">
                                                <label for="exampleDropdownFormEmail2" class="form-label">Número de tarjeta</label>
                                                <asp:TextBox runat="server" ID="ReservarNumero" type="text" CssClass="form-control" autocomplete="off" />
                                                <asp:Panel runat="server" ID="ReservarNumeroFeedback" CssClass="invalid-feedback"></asp:Panel>
                                            </div>
                                        </div>
                                        <div style="display: flex; flex-direction: row; gap: 20px; justify-content: space-between">
                                            <div class="mb-3">
                                                <label for="exampleDropdownFormEmail2" class="form-label">Fecha de expiración</label>
                                                <div style="display: flex; flex-direction: row; gap: 10px; align-items: center;">
                                                    <asp:DropDownList ID="Month1" CssClass="form-select" runat="server" Style="width: 4.5rem">
                                                    </asp:DropDownList>
                                                    <span style="font-size: 1.25rem">/ </span>
                                                    <asp:DropDownList ID="Year1" CssClass="form-select" runat="server" Style="width: 5.5rem">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="mb-3">
                                                <label for="exampleDropdownFormEmail2" class="form-label input-number">CVV</label>
                                                <asp:TextBox runat="server" ID="ReservarCVV" type="number" CssClass="form-control" autocomplete="off" />
                                                <asp:Panel runat="server" ID="ReservarCVVFeedback" CssClass="invalid-feedback"></asp:Panel>
                                            </div>
                                        </div>

                                        <asp:Button type="submit" class="btn btn-primary" OnClick="Reservar" Text="Reservar" runat="server" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        <small runat="server" id="SmallReservar" style="margin-top: 5px; color: rgba(255, 255, 255, 0.5)">
                            <asp:Label ID="ReservarLabel" runat="server" Text="Podrás reservar cuando no quede stock"></asp:Label>
                        </small>
                        </div>
                    </div>
            </div>
            <div class="accordion accordion-flush" id="accordionFlushExample">
                <div class="accordion-item">
                    <h2 class="accordion-header">
                        <button class="accordion-button" type="button" data-bs-toggle="collapse"
                            data-bs-target="#flush-collapseOne" aria-expanded="true"
                            aria-controls="flush-collapseOne">
                            Descripción
                        </button>
                    </h2>
                    <div id="flush-collapseOne" class="accordion-collapse collapse show"
                        data-bs-parent="#accordionFlushExample">
                        <asp:Panel OnLoad="LoadDescripcion" runat="server">
                            <p class="lead" runat="server" id="descripcion">
                                Lorem ipsum dolor sit amet consectetur adipisicing elit. Praesentium at
                                        dolorem
                                        quidem modi. Nam sequi consequatur obcaecati excepturi alias magni, accusamus eius
                                        blanditiis
                                        delectus ipsam minima ea iste laborum vero?
                            </p>
                        </asp:Panel>
                    </div>
                </div>
                <div class="accordion-item">
                    <h2 class="accordion-header">
                        <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse"
                            data-bs-target="#flush-collapseTwo" aria-expanded="false"
                            aria-controls="flush-collapseTwo">
                            Comentarios
                        </button>
                    </h2>
                    <div id="flush-collapseTwo" class="accordion-collapse collapse"
                        data-bs-parent="#accordionFlushExample">
                        <div class="container mt-5">
                            <div class="d-flex justify-content-center row">

                                <div class="col-md-8" style="width: 100%;">
                                    <div class="d-flex flex-column comment-section">

                                        <div class="bg-dark p-2">
                                            <div class="d-flex flex-row align-items-start">
                                                <asp:Image runat="server" ID="image" CssClass="rounded-circle" ImageUrl="../../assets/images/placeholder-profile-picture.png"
                                                    Width="40" />
                                                <div style="display:flex; flex-direction:column; width: 100%; gap:10px">
                                                    <textarea runat="server" id="Contenido" class="form-control ml-1 shadow-none textarea"></textarea>
                                                    <asp:TextBox placeholder="Calificacion (de 0 a 5 y se permiten decimales)" type="text" runat="server" ID="Calificacion" CssClass="form-control"></asp:TextBox>
                                                    <div runat="server" class="invalid-feedback"> Por favor introduce un número entre 0 y 5 </div>
                                                </div>
                                            </div>
                                            <asp:UpdatePanel runat="server" class="mt-2 text-right">
                                                <ContentTemplate>
                                                    <asp:Button runat="server" ID="postComment"
                                                        CssClass="btn btn-primary btn-sm shadow-none" OnClick="Publicar"
                                                        Style="margin-left: 65px;" Text="Publicar comentario"></asp:Button>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                            <small runat="server" id="feedback" style="margin-left: 65px; color: rgba(255, 255, 255, 0.5); display: none">Tienes que estar registrado para poder publicar comentarios </small>
                                        </div>

                                        <div class=""
                                            style="display: flex; width: 100%; justify-content: end; margin-top: 50px; margin-bottom: 10px;">
                                            <asp:UpdatePanel runat="server" style="display: flex; justify-content: space-around; width: 600px;">
                                                <ContentTemplate>
                                                    <asp:LinkButton runat="server" ID="Nuevos" OnClick="Reordenar" CssClass="sort-link selected">Más nuevas </asp:LinkButton>
                                                    <asp:LinkButton runat="server" ID="Viejos" OnClick="Reordenar" CssClass="sort-link">Más viejas </asp:LinkButton>
                                                    <asp:LinkButton runat="server" ID="Positivas" OnClick="Reordenar" CssClass="sort-link">Más positivas </asp:LinkButton>
                                                    <asp:LinkButton runat="server" ID="Negativas" OnClick="Reordenar" CssClass="sort-link">Más negativas </asp:LinkButton>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>

                                        <asp:UpdatePanel runat="server">
                                            <ContentTemplate>
                                                <asp:Panel runat="server" ID="reseñas" OnLoad="LoadReseñas"></asp:Panel>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            </asp:Panel>
            </div>
        </div>
    </section>

    <div class="toast-container position-fixed bottom-0 end-0 p-3">
        <div id="page-load" class="toast" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="toast-header" style="color: rgb(220, 57, 45)">
                <i class="fa-solid fa-exclamation"></i>
                <strong class="me-auto" style="margin-left: 20px">Error</strong>
                <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
            <div class="toast-body">
                ¡Parece que ha habido un error al cargar la página!
            </div>
        </div>
        <div id="unexpected" class="toast" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="toast-header" style="color: rgb(220, 57, 45)">
                <i class="fa-solid fa-exclamation"></i>
                <strong class="me-auto" style="margin-left: 20px">Error</strong>
                <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
            <div class="toast-body">
                ¡Parece que ha ocurrido un error inesperado!
            </div>
        </div>
        <div id="not-a-number" class="toast" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="toast-header" style="color: rgb(220, 57, 45)">
                <i class="fa-solid fa-exclamation"></i>
                <strong class="me-auto" style="margin-left: 20px">Error</strong>
                <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
            <div class="toast-body">
                ¡Por favor, introduce un número mayor que cero!
            </div>
        </div>
        <div id="not-enough-stock" class="toast" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="toast-header" style="color: rgb(220, 57, 45)">
                <i class="fa-solid fa-exclamation"></i>
                <strong class="me-auto" style="margin-left: 20px">Error</strong>
                <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
            <div class="toast-body" id="not-enough-stock-body">
                ¡No hay stock suficiente!
            </div>
        </div>
        <div id="added" class="toast" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="toast-header" style="color: #75b798">
                <i class="fa-solid fa-check"></i>
                <strong class="me-auto" style="margin-left: 20px">Operación realizada correctamente</strong>
                <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
            <div class="toast-body" id="added-body">
                ¡Se han añadido correctamente x unidades de y!
            </div>
        </div>
        <div id="error" class="toast" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="toast-header" style="color: rgb(220, 57, 45)">
                <i class="fa-solid fa-exclamation"></i>
                <strong class="me-auto" style="margin-left: 20px">Error</strong>
                <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
            <div class="toast-body" id="error-body">
                ¡No hay stock suficiente!
            </div>
        </div>
        <div id="success" class="toast" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="toast-header" style="color: #75b798">
                <i class="fa-solid fa-check"></i>
                <strong class="me-auto" style="margin-left: 20px">Operación realizada correctamente</strong>
                <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
            <div class="toast-body" id="success-body">
                ¡Se han añadido correctamente x unidades de y!
            </div>
        </div>
        <div id="unexpected-error" class="toast" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="toast-header" style="color: rgb(220, 57, 45)">
                <i class="fa-solid fa-exclamation"></i>
                <strong class="me-auto" style="margin-left: 20px">Error</strong>
                <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
            <div class="toast-body">
                ¡Ha ocurrido un error al publicar tu reseña!
            </div>
        </div>
        <div id="reseña-publicada" class="toast" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="toast-header" style="color: #75b798">
                <i class="fa-solid fa-check"></i>
                <strong class="me-auto" style="margin-left: 20px">Operación realizada correctamente</strong>
                <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
            <div class="toast-body">
                ¡Se ha publicado correctamente tu reseña!
            </div>
        </div>
    </div>

    <script> 
        let year = new Date().getFullYear();
        document.querySelector('.input-date').setAttribute("min", year + "-01-01");
        document.querySelector('.input-date').setAttribute("max", year + "-12-31");

        const addedText = document.getElementById('toast-body')

        function show(id, text = "") {
            const toastLiveExample = document.getElementById(id)
            const toastBootstrap = bootstrap.Toast.getOrCreateInstance(toastLiveExample)
            toastBootstrap.show();

            if (text != "") {
                addedText.innerText = text;
            }
        }

        function select(id) {
            let positivas = document.getElementById('ContentPlaceHolder1_' + 'Positivas')
            let negativas = document.getElementById('ContentPlaceHolder1_' + 'Negativas')
            let nuevos = document.getElementById('ContentPlaceHolder1_' + 'Nuevos')
            let viejos = document.getElementById('ContentPlaceHolder1_' + 'Viejos')

            if (positivas.classList.contains('selected'))
                positivas.classList.remove('selected')

            if (negativas.classList.contains('selected'))
                negativas.classList.remove('selected')

            if (nuevos.classList.contains('selected'))
                nuevos.classList.remove('selected')

            if (viejos.classList.contains('selected'))
                viejos.classList.remove('selected')

            let element = document.getElementById('ContentPlaceHolder1_' + id)
            element.classList.add('selected')
        }
    </script>
</asp:Content>
