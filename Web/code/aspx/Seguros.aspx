<%@ Page Title="" Language="C#" MasterPageFile="~/code/master/Menu.Master" AutoEventWireup="true" CodeBehind="Seguros.aspx.cs" Inherits="Web.Seguros" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="canonical" href="https://getbootstrap.com/docs/5.3/examples/pricing/">
    <link href="~/code/css/seguros.css" rel="stylesheet">
    <style>
        .custom-popover {
            --bs-popover-max-width: 200px;
            --bs-popover-border-color: var(--bd-violet-bg);
            --bs-popover-header-bg: var(--bd-violet-bg);
            --bs-popover-header-color: var(--bs-white);
            --bs-popover-body-padding-x: 1rem;
            --bs-popover-body-padding-y: .5rem;
            --bs-popover-max-width: 400px;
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
    <svg xmlns="http://www.w3.org/2000/svg" class="d-none">
        <symbol id="check" viewBox="0 0 16 16">
            <title>Check</title>
            <path d="M13.854 3.646a.5.5 0 0 1 0 .708l-7 7a.5.5 0 0 1-.708 0l-3.5-3.5a.5.5 0 1 1 .708-.708L6.5 10.293l6.646-6.647a.5.5 0 0 1 .708 0z" />
        </symbol>
    </svg>

    <div class="container py-3" style="position: sticky; margin-top: 100px;">
        <header>
            <div class="pricing-header p-3 pb-md-4 mx-auto text-center">
                <h1 class="display-4 fw-normal text-body-emphasis">Seguros</h1>
                <p class="fs-5 text-body-secondary">
                    No dejes que imprevistos arruinen tu día. Con nuestra protección, tu coche
            estará seguro en todo momento, permitiéndote disfrutar cada viaje con confianza y tranquilidad.
                </p>
                <small style="color: var(--bs-secondary-color)">*El precio del seguro se calcula sobre el precio de compra del vehículo</small>
            </div>
        </header>

        <main>

            <div class="row row-cols-1 row-cols-md-3 mb-3 text-center">
                <div class="col">
                    <div class="card mb-4 rounded-3 shadow-sm">
                        <div class="card-header py-3">
                            <h4 class="my-0 fw-normal">Básico</h4>
                        </div>
                        <div class="card-body">
                            <h1 class="card-title pricing-card-title">10% anual<small class="text-body-secondary fw-light"></small>
                            </h1>
                            <ul class="list-unstyled mt-3 mb-4">
                                <li>Responsabilidad Civil </li>
                                <li>Asistencia en Carretera durante las 24 horas</li>
                                <li>Cobertura de Accidentes del Conductor</li>
                            </ul>
                            <asp:Button OnClick="Modal" type="button" class="w-100 btn btn-lg btn-primary" runat="server" id="Contratar1" Text="Contratar"></asp:Button>
                            <asp:Button type="button" class="w-100 btn btn-lg btn-outline-primary"
                                data-bs-toggle="popover" data-bs-placement="right"
                                data-bs-custom-class="custom-popover"
                                data-bs-title="Por favor selecciona un producto"
                                data-bs-trigger="hover"
                                data-bs-content="Para contratar un seguro, ve a la sección de productos, elige el producto que quieres asegurar y haz clic en 'Contratar seguro'. Luego, serás redirigido a esta página para completar el proceso."
                                runat="server" ID="Popover1" Text="Contratar">
                                 
                            </asp:Button>
                        </div>
                    </div>
                </div>

                <div class="col">
                    <div class="card mb-4 rounded-3 shadow-sm">
                        <div class="card-header py-3">
                            <h4 class="my-0 fw-normal">Estándar</h4>
                        </div>
                        <div class="card-body">
                            <h1 class="card-title pricing-card-title">20% anual<small class="text-body-secondary fw-light"></small>
                            </h1>
                            <ul class="list-unstyled mt-3 mb-4">
                                <li>Cobertura de Daños a Lunas</li>
                                <li>Cobertura de Colisión</li>
                                <li>Protección contra Robo e Incendio</li>
                                <li><small>*Este seguro contiene las características del seguro básico</small></li>
                            </ul>
                            <asp:Button OnClick="Modal" type="button" class="w-100 btn btn-lg btn-primary" runat="server" id="Contratar2" Text="Contratar"></asp:Button>
                            <asp:Button type="button" class="w-100 btn btn-lg btn-outline-primary"
                                data-bs-toggle="popover" data-bs-placement="right"
                                data-bs-custom-class="custom-popover"
                                data-bs-title="Por favor selecciona un producto"
                                data-bs-trigger="hover"
                                data-bs-content="Para contratar un seguro, ve a la sección de productos, elige el producto que quieres asegurar y haz clic en 'Contratar seguro'. Luego, serás redirigido a esta página para completar el proceso."
                                runat="server" ID="Popover2" Text="Contratar">
                                </asp:Button>
                        </div>
                    </div>
                </div>

                <div class="col">
                    <div class="card mb-4 rounded-3 shadow-sm">
                        <div class="card-header py-3">
                            <h4 class="my-0 fw-normal">Todo riesgo</h4>
                        </div>
                        <div class="card-body">
                            <h1 class="card-title pricing-card-title">40% anual<small class="text-body-secondary fw-light"></small>
                            </h1>
                            <ul class="list-unstyled mt-3 mb-4">
                                <li>Cobertura Total de Daños Propios</li>
                                <li>Daños por Actos Vandalismo</li>
                                <li>Vehículo de Sustitución</li>
                                <li><small>*Este seguro contiene las características del seguro estándar</small></li>
                            </ul>
                            <asp:Button OnClick="Modal" type="button" class="w-100 btn btn-lg btn-primary" runat="server" id="Contratar3" Text="Contratar"></asp:Button>
                            <asp:Button type="button" class="w-100 btn btn-lg btn-outline-primary"
                                data-bs-toggle="popover" data-bs-placement="left"
                                data-bs-custom-class="custom-popover"
                                data-bs-title="Por favor selecciona un producto"
                                data-bs-trigger="hover"
                                data-bs-content="Para contratar un seguro, ve a la sección de productos, elige el producto que quieres asegurar y haz clic en 'Contratar seguro'. Luego, serás redirigido a esta página para completar el proceso."
                                runat="server" ID="Popover3" Text="Contratar" /> 
                        </div>
                    </div>
                </div>


            </div>
            <h2 class="display-6 text-center mb-4">Tabla comparativa de seguros</h2>

            <div class="table-responsive">
                <table class="table text-center">
                    <thead>
                        <tr>
                            <th style="width: 31%;"></th>
                            <th style="width: 23%;">Básico</th>
                            <th style="width: 23%;">Estándar</th>
                            <th style="width: 23%;">Todo riesgo</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr>
                            <th scope="row" class="text-start">Precio</th>
                            <td>10% anual</td>
                            <td>20% anual</td>
                            <td>40% anual</td>
                        </tr>
                        <tr>
                            <th scope="row" class="text-start">Responsabilidad Civil</th>
                            <td>
                                <svg class="bi" width="24" height="24">
                                    <use xlink:href="#check" />
                                </svg></td>
                            <td>
                                <svg class="bi" width="24" height="24">
                                    <use xlink:href="#check" />
                                </svg></td>
                            <td>
                                <svg class="bi" width="24" height="24">
                                    <use xlink:href="#check" />
                                </svg></td>
                        </tr>
                    </tbody>

                    <tbody>
                        <tr>
                            <th scope="row" class="text-start">Asistencia carretera 24 horas</th>
                            <td>
                                <svg class="bi" width="24" height="24">
                                    <use xlink:href="#check" />
                                </svg></td>
                            <td>
                                <svg class="bi" width="24" height="24">
                                    <use xlink:href="#check" />
                                </svg></td>
                            <td>
                                <svg class="bi" width="24" height="24">
                                    <use xlink:href="#check" />
                                </svg></td>
                        </tr>
                        <tr>
                            <th scope="row" class="text-start">Cobertura de Accidentes del Conductor</th>
                            <td>
                                <svg class="bi" width="24" height="24">
                                    <use xlink:href="#check" />
                                </svg></td>
                            <td>
                                <svg class="bi" width="24" height="24">
                                    <use xlink:href="#check" />
                                </svg></td>
                            <td>
                                <svg class="bi" width="24" height="24">
                                    <use xlink:href="#check" />
                                </svg></td>
                        </tr>
                        <tr>
                            <th scope="row" class="text-start">Cobertura de Daños a Lunas</th>
                            <td></td>
                            <td>
                                <svg class="bi" width="24" height="24">
                                    <use xlink:href="#check" />
                                </svg></td>
                            <td>
                                <svg class="bi" width="24" height="24">
                                    <use xlink:href="#check" />
                                </svg></td>
                        </tr>
                        <tr>
                            <th scope="row" class="text-start">Cobertura de Colisión</th>
                            <td></td>
                            <td>
                                <svg class="bi" width="24" height="24">
                                    <use xlink:href="#check" />
                                </svg></td>
                            <td>
                                <svg class="bi" width="24" height="24">
                                    <use xlink:href="#check" />
                                </svg></td>
                        </tr>
                        <tr>
                            <th scope="row" class="text-start">Protección contra Robo e Incendio</th>
                            <td></td>
                            <td>
                                <svg class="bi" width="24" height="24">
                                    <use xlink:href="#check" />
                                </svg></td>
                            <td>
                                <svg class="bi" width="24" height="24">
                                    <use xlink:href="#check" />
                                </svg></td>
                        </tr>
                        <tr>
                            <th scope="row" class="text-start">Cobertura Total de Daños Propios</th>
                            <td></td>
                            <td></td>
                            <td>
                                <svg class="bi" width="24" height="24">
                                    <use xlink:href="#check" />
                                </svg></td>
                        </tr>
                        <tr>
                            <th scope="row" class="text-start">Daños por Actos de Vandalismo</th>
                            <td></td>
                            <td></td>
                            <td>
                                <svg class="bi" width="24" height="24">
                                    <use xlink:href="#check" />
                                </svg></td>
                        </tr>
                        <tr>
                            <th scope="row" class="text-start">Vehículo de Sustitución</th>
                            <td></td>
                            <td></td>
                            <td>
                                <svg class="bi" width="24" height="24">
                                    <use xlink:href="#check" />
                                </svg></td>
                        </tr>

                    </tbody>
                </table>


            </div>
        </main>
    </div>

    <div class="modal fade" id="modal" tabindex="-1" aria-labelledby="exampleModalLabel" aria-hidden="true">
        <asp:UpdatePanel runat="server" class="modal-dialog">
            <ContentTemplate>
                <div class="modal-content">
                    <div class="modal-header">
                        <h1 class="modal-title fs-5" id="exampleModalLabel">New message</h1>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body">
                        <div style="display: flex; flex-direction: row; gap: 20px; justify-content: space-evenly">
                            <div class="mb-3">
                                <label for="exampleDropdownFormEmail2" class="form-label">Nombre en la tarjeta</label>
                                <asp:TextBox runat="server" ID="Nombre" type="text" CssClass="form-control" autocomplete="off" />
                                <asp:Panel runat="server" ID="NombreFeedback" CssClass="invalid-feedback"></asp:Panel>
                            </div>
                            <div class="mb-3">
                                <label for="exampleDropdownFormEmail2" class="form-label">Número de tarjeta</label>
                                <asp:TextBox runat="server" ID="Numero" type="text" CssClass="form-control" autocomplete="off" />
                                <asp:Panel runat="server" ID="NumeroFeedback" CssClass="invalid-feedback"></asp:Panel>
                            </div>
                        </div>
                        <div style="display: flex; flex-direction: row; gap: 20px; justify-content: space-evenly">
                            <div class="mb-3">
                                <label for="exampleDropdownFormEmail2" class="form-label">Fecha de expiración</label>
                                <div style="display: flex; flex-direction: row; gap: 10px; align-items: center;">
                                    <asp:DropDownList ID="Month" CssClass="form-select" runat="server" Style="width: 4.5rem">
                                    </asp:DropDownList>
                                    <span style="font-size: 1.25rem">/ </span>
                                    <asp:DropDownList ID="Year" CssClass="form-select" runat="server" Style="width: 5.5rem">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="mb-3">
                                <label for="exampleDropdownFormEmail2" class="form-label input-number">CVV</label>
                                <asp:TextBox runat="server" ID="CVV" type="number" CssClass="form-control" autocomplete="off" />
                                <asp:Panel runat="server" ID="CVVFeedback" CssClass="invalid-feedback"></asp:Panel>
                            </div>
                        </div>

                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                        <asp:Button type="submit" class="btn btn-primary" Text="Contratar" OnClick="Contratar" runat="server" />

                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>

    <div class="toast-container position-fixed bottom-0 end-0 p-3">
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
    </div>

    <script>
        const modal = new bootstrap.Modal('#modal', {
            keyboard: false
        })

        const popoverTriggerList = document.querySelectorAll('[data-bs-toggle="popover"]')
        const popoverList = [...popoverTriggerList].map(popoverTriggerEl => new bootstrap.Popover(popoverTriggerEl))
    </script>
</asp:Content>
