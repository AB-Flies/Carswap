<%@ Page Title="" Language="C#" MasterPageFile="~/code/master/Menu.Master" AutoEventWireup="true" CodeBehind="Datos.aspx.cs" Inherits="Web.code.aspx.Datos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /* Chrome, Safari, Edge, Opera */
        input::-webkit-outer-spin-button,
        input::-webkit-inner-spin-button {
            -webkit-appearance: none;
            margin: 0;
        }

        /* Firefox */
        input[type=number] {
            -moz-appearance: textfield;
        }

        .imagen {
            width: 300px;
            height: 300px;
            border-radius: 50%;
            background-image: url(../../assets/images/placeholder.png);
            background-repeat: no-repeat;
            background-size: cover;
            background-position: center center;
        }

        .col-md-7 {
            margin-bottom: 20px
        }


        .flag {
            width: 24px;
            height: 24px;
            margin-right: 5px
        }

        .scroll {
            max-height: 300px;
            overflow-y: scroll;
        }

        .transition {
            transition: 0.5s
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
    <link href="../css/datepicker.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/flatpickr/dist/flatpickr.min.css">
    <link rel="stylesheet" type="text/css" href="https://npmcdn.com/flatpickr/dist/themes/dark.css">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div runat="server" class="container" style="display: flex; flex-direction: row; margin-top: 125px">
        <div class="col-md-5" style="height: 510px; display: flex; justify-content: space-evenly; flex-wrap: nowrap; align-content: center; flex-direction: column">
            <div style="display: flex; justify-content: center;">
                <asp:Panel runat="server" ID="FotoDiv" class="imagen"></asp:Panel>

            </div>

            <asp:UpdatePanel runat="server" style="width: 100%; align-content: center; flex-wrap: wrap; display: flex; flex-direction: column">
                <ContentTemplate>

                <small class="text-body-secondary">&nbsp;Cambiar foto de perfil: </small>
                <asp:FileUpload ID="FotoInput" runat="server" type="file" CssClass="form-control" Style="width: 90%; margin-top: 5px; margin-bottom: 0" />
                <asp:Panel runat="server" ID="InvalidFeedbackFoto" CssClass="invalid-feedback" Style="width: 90%"></asp:Panel>
                <asp:Button ID="Aceptar" runat="server" OnClick="CambiarImagen" CssClass="btn btn-secondary" Style="margin-top: 10px; width: 90%" Text="Aceptar" />
                </ContentTemplate>
                <Triggers>
                    <asp:PostBackTrigger ControlID="Aceptar" />
                </Triggers>
            </asp:UpdatePanel>
        </div>
        <div class="col-md-7" style="justify-content: center; display: flex">
            <div style="height: 100%; width: 90%">
                <div style="display: flex; flex-direction: row">
                    <small class="text-body-secondary" style="width: 34%">&nbsp;Nombre</small>
                    <small class="text-body-secondary">Apellidos</small>
                </div>
                <div class="input-group">
                    <asp:TextBox ID="Nombre" runat="server" type="text" autocomplete="given-name" aria-label="Nombre" CssClass="form-control disablable" disabled Style="width: 33%" />
                    <asp:TextBox ID="Apellidos" Style="border-radius: 0 0.375rem 0.375rem 0; width: 67%" runat="server" type="text" autocomplete="family-name" aria-label="Apellidos" CssClass="form-control disablable" disabled />
                    <div class="invalid-feedback" style="width: 90%; position: absolute; top: 35px">
                        Cada campo puede tener un máximo de 50 caracteres
                    </div>
                </div>

                <small class="text-body-secondary" style="display: flex; padding-top: 30px">&nbsp;Teléfono</small>
                <asp:UpdatePanel runat="server" class="input-group mb-3">
                    <ContentTemplate>

                        <asp:LinkButton runat="server" ID="PrefijoInternacional" CssClass="btn btn-outline-secondary dropdown-toggle disabled" Style="z-index: 1" type="button" data-bs-toggle="dropdown" aria-expanded="false"></asp:LinkButton>
                        <ul class="dropdown-menu scroll">
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_20" class="dropdown-item">
<image src="../../assets/images/flags/Egypt.png" class="flag"></image>
<span>+20</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_27" class="dropdown-item">
<image src="../../assets/images/flags/South-Africa.png" class="flag"></image>
<span>+27</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_32" class="dropdown-item">
<image src="../../assets/images/flags/Belgium.png" class="flag"></image>
<span>+32</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_33" class="dropdown-item">
<image src="../../assets/images/flags/France.png" class="flag"></image>
<span>+33</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_34" class="dropdown-item">
<image src="../../assets/images/flags/Spain.png" class="flag"></image>
<span>+34</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_39" class="dropdown-item">
<image src="../../assets/images/flags/Italy.png" class="flag"></image>
<span>+39</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_41" class="dropdown-item">
<image src="../../assets/images/flags/Switzerland.png" class="flag"></image>
<span>+41</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_43" class="dropdown-item">
<image src="../../assets/images/flags/Austria.png" class="flag"></image>
<span>+43</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_44" class="dropdown-item">
<image src="../../assets/images/flags/United-Kingdom.png" class="flag"></image>
<span>+44</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_48" class="dropdown-item">
<image src="../../assets/images/flags/Poland.png" class="flag"></image>
<span>+48</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_49" class="dropdown-item">
<image src="../../assets/images/flags/Germany.png" class="flag"></image>
<span>+49</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_51" class="dropdown-item">
<image src="../../assets/images/flags/Peru.png" class="flag"></image>
<span>+51</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_52" class="dropdown-item">
<image src="../../assets/images/flags/Mexico.png" class="flag"></image>
<span>+52</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_53" class="dropdown-item">
<image src="../../assets/images/flags/Cuba.png" class="flag"></image>
<span>+53</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_54" class="dropdown-item">
<image src="../../assets/images/flags/Argentina.png" class="flag"></image>
<span>+54</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_55" class="dropdown-item">
<image src="../../assets/images/flags/Brazil.png" class="flag"></image>
<span>+55</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_56" class="dropdown-item">
<image src="../../assets/images/flags/Chile.png" class="flag"></image>
<span>+56</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_57" class="dropdown-item">
<image src="../../assets/images/flags/Colombia.png" class="flag"></image>
<span>+57</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_58" class="dropdown-item">
<image src="../../assets/images/flags/Venezuela.png" class="flag"></image>
<span>+58</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_62" class="dropdown-item">
<image src="../../assets/images/flags/Indonesia.png" class="flag"></image>
<span>+62</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_81" class="dropdown-item">
<image src="../../assets/images/flags/Japan.png" class="flag"></image>
<span>+81</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_84" class="dropdown-item">
<image src="../../assets/images/flags/Vietnam.png" class="flag"></image>
<span>+84</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_86" class="dropdown-item">
<image src="../../assets/images/flags/China.png" class="flag"></image>
<span>+86</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_91" class="dropdown-item">
<image src="../../assets/images/flags/India.png" class="flag"></image>
<span>+91</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_226" class="dropdown-item">
<image src="../../assets/images/flags/Romania.png" class="flag"></image>
<span>+226</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_351" class="dropdown-item">
<image src="../../assets/images/flags/Portugal.png" class="flag"></image>
<span>+351</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_352" class="dropdown-item">
<image src="../../assets/images/flags/Luxembourg.png" class="flag"></image>
<span>+352</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_357" class="dropdown-item">
<image src="../../assets/images/flags/Cyprus.png" class="flag"></image>
<span>+357</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_370" class="dropdown-item">
<image src="../../assets/images/flags/Lithuania.png" class="flag"></image>
<span>+370</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_372" class="dropdown-item">
<image src="../../assets/images/flags/Estonia.png" class="flag"></image>
<span>+372</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_377" class="dropdown-item">
<image src="../../assets/images/flags/Monaco.png" class="flag"></image>
<span>+377</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_378" class="dropdown-item">
<image src="../../assets/images/flags/San-Marino.png" class="flag"></image>
<span>+378</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_379" class="dropdown-item">
<image src="../../assets/images/flags/Vatican-City.png" class="flag"></image>
<span>+379</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_380" class="dropdown-item">
<image src="../../assets/images/flags/Ukraine.png" class="flag"></image>
<span>+380</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_421" class="dropdown-item">
<image src="../../assets/images/flags/Slovakia.png" class="flag"></image>
<span>+421</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_502" class="dropdown-item">
<image src="../../assets/images/flags/Guatemala.png" class="flag"></image>
<span>+502</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_503" class="dropdown-item">
<image src="../../assets/images/flags/El-Salvador.png" class="flag"></image>
<span>+503</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_504" class="dropdown-item">
<image src="../../assets/images/flags/Honduras.png" class="flag"></image>
<span>+504</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_505" class="dropdown-item">
<image src="../../assets/images/flags/Nicaragua.png" class="flag"></image>
<span>+505</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_506" class="dropdown-item">
<image src="../../assets/images/flags/Costa-Rica.png" class="flag"></image>
<span>+506</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_507" class="dropdown-item">
<image src="../../assets/images/flags/Panama.png" class="flag"></image>
<span>+507</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_591" class="dropdown-item">
<image src="../../assets/images/flags/Bolivia.png" class="flag"></image>
<span>+591</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_593" class="dropdown-item">
<image src="../../assets/images/flags/Ecuador.png" class="flag"></image>
<span>+593</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_595" class="dropdown-item">
<image src="../../assets/images/flags/Paraguay.png" class="flag"></image>
<span>+595</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_598" class="dropdown-item">
<image src="../../assets/images/flags/Uruguay.png" class="flag"></image>
<span>+598</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_965" class="dropdown-item">
<image src="../../assets/images/flags/Kuwait.png" class="flag"></image>
<span>+965</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_966" class="dropdown-item">
<image src="../../assets/images/flags/Saudi-Arabia.png" class="flag"></image>
<span>+966</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_968" class="dropdown-item">
<image src="../../assets/images/flags/Oman.png" class="flag"></image>
<span>+968</span></asp:LinkButton></li>
                            <li>
                                <asp:LinkButton runat="server" OnClick="Select" ID="_971" class="dropdown-item">
<image src="../../assets/images/flags/United-Arab-Emirates.png" class="flag"></image>
<span>+971</span></asp:LinkButton></li>


                        </ul>
                        <asp:TextBox ID="Telefono" runat="server" type="tel" autocomplete="tel" CssClass="form-control disablable" disabled aria-label="Número de teléfono" Style="margin-bottom: 0; border-radius: 0 0.375rem 0.375rem 0" />
                        <div class="invalid-feedback" style="width: 90%; position: absolute; top: 35px">
                            Formato incorrecto: se permiten espacios y exactamente 9 números
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>

                <small class="text-body-secondary" style="display: flex; padding-top: 10px">&nbsp;Correo</small>
                <div style="position: relative">
                    <asp:TextBox ID="Correo" runat="server" autocomplete="email" type="text" CssClass="form-control disablable" disabled aria-label="Correo electrónico" />
                    <div class="invalid-feedback" style="width: 90%; position: absolute; top: 35px">
                        Correo inválido
                    </div>
                </div>

                <div style="display: flex; justify-content: space-between">
                    <div style="width: 70%;">
                        <small class="text-body-secondary" style="display: flex; padding-top: 30px">&nbsp;Dirección</small>
                        <div style="position: relative">
                            <asp:TextBox ID="Direccion" runat="server" autocomplete="street-address" type="text" CssClass="form-control disablable" disabled aria-label="Dirección" />

                        </div>
                    </div>

                    <div style="width: 25%;">
                        <small class="text-body-secondary" style="display: flex; padding-top: 30px">&nbsp;CP</small>
                        <div style="position: relative">
                            <asp:TextBox ID="CP" autocomplete="postal-code" runat="server" type="number" CssClass="form-control disablable" disabled aria-label="Código postal" />
                            <div class="invalid-feedback" style="width: 90%; position: absolute; top: 35px">
                                Debe ser 5 números sin espacios (formato español)
                            </div>
                        </div>
                    </div>
                </div>

                <div>
                    <small class="text-body-secondary" style="display: flex; padding-top: 30px">&nbsp;Fecha de nacimiento</small>
                    <div style="position: relative" id="datepickerDiv">
                        <asp:TextBox runat="server" type="text" theme="dark" class="form-control disablable" ID="Datepicker" aria-label="Fecha de nacimiento" disabled />
                        <div class="invalid-feedback" style="width: 90%; position: absolute; top: 35px">
                            Fecha incorrecta: debe estar en formato dd/mm/yyyy y ser de hace 18 años o más
                        </div>
                    </div>
                </div>

                <div style="margin-top: 30px; display: flex; justify-content: space-between">
                    <div style="width: 45%; height: 125px" id="btn_div">
                        <hr />
                        <asp:UpdatePanel runat="server" style="gap: 10px; display: flex; flex-direction: column">
                            <ContentTemplate>
                                <asp:LinkButton runat="server" ID="editar" OnClick="Editar" class="btn btn-outline-secondary transition" Style="width: 100%" Text="Editar <i class='fa-solid fa-pencil'></i>" />
                                <asp:LinkButton runat="server" OnClick="Guardar" ID="guardar" class="btn btn-outline-secondary transition" Style="pointer-events: none; width: 100%; transform: translateY(50px); opacity: 0" Text="Guardar <i class='fa-solid fa-floppy-disk'></i>" />
                                <asp:LinkButton runat="server" id="cancelar" href="javascript: endEdit()" class="btn btn-outline-danger transition" style="pointer-events: none; width: 100%; transform: translateY(50px); opacity: 0">Cancelar <i class="fa-solid fa-xmark"></i></asp:LinkButton>
                            </ContentTemplate>
                        </asp:UpdatePanel>

                    </div>

                    <div style="width: 45%">
                        <hr style="color: #dc3545">
                        <button type="button" class="btn btn-outline-danger" data-bs-toggle="modal" style="width: 100%" data-bs-target="#staticBackdrop">
                            Eliminar cuenta
                        </button>
                    </div>
                </div>
            </div>
        </div>

        <div class="modal fade" id="staticBackdrop" data-bs-backdrop="static" data-bs-keyboard="false" tabindex="-1" aria-labelledby="staticBackdropLabel" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h1 class="modal-title fs-5" id="staticBackdropLabel">¿Estás seguro de que deseas eliminar tu cuenta?</h1>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">No, gracias</button>
                        <asp:Button type="button" class="btn btn-primary" OnClick="EliminarCuenta" runat="server" Text="Sí, elimina la cuenta" />
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="toast-container position-fixed bottom-0 end-0 p-3">
        <div id="error-load" class="toast" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="toast-header" style="color: rgb(220, 57, 45)">
                <i class="fa-solid fa-exclamation"></i>
                <strong class="me-auto" style="margin-left: 20px">Error</strong>
                <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
            <div class="toast-body">
                ¡Parece que ha habido un error al cargar la página!
            </div>
        </div>
        <div id="imagen-guardada" class="toast" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="toast-header" style="color: #75b798">
                <i class="fa-solid fa-check"></i>
                <strong class="me-auto" style="margin-left: 20px">Operación realizada correctamente</strong>
                <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
            <div class="toast-body" id="added_text">
                ¡Se ha guardado la imagen!
            </div>
        </div>
        <div id="error-guardado" class="toast" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="toast-header" style="color: rgb(220, 57, 45)">
                <i class="fa-solid fa-exclamation"></i>
                <strong class="me-auto" style="margin-left: 20px">Error</strong>
                <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
            <div class="toast-body">
                ¡Parece que ha habido un error al actualizar los datos!
            </div>
        </div>
        <div id="error-borrado" class="toast" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="toast-header" style="color: rgb(220, 57, 45)">
                <i class="fa-solid fa-exclamation"></i>
                <strong class="me-auto" style="margin-left: 20px">Error</strong>
                <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
            <div class="toast-body">
                ¡Parece que ha habido un error al borrar tu cuenta!
            </div>
        </div>
        <div id="datos-guardados" class="toast" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="toast-header" style="color: #75b798">
                <i class="fa-solid fa-check"></i>
                <strong class="me-auto" style="margin-left: 20px">Operación realizada correctamente</strong>
                <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
            <div class="toast-body">
                ¡Se han actualizado tus datos!
            </div>
        </div>
    </div>

    <script src="https://cdn.jsdelivr.net/npm/flatpickr"></script>
    <script>
        flatpickr("#ContentPlaceHolder1_Datepicker", {
            dateFormat: "j/m/Y",
            altInput: true,
            altFormat: "j/m/Y",
            allowInput: false,
            maxDate: new Date().setFullYear(new Date().getFullYear() - 18),
            position: 'auto right'
        });



        function edit() {
            const editar = document.getElementById("ContentPlaceHolder1_editar");
            const guardar = document.getElementById("ContentPlaceHolder1_guardar");
            const cancelar = document.getElementById("ContentPlaceHolder1_cancelar");

            let forms = document.getElementsByClassName('disablable')
            let but = document.getElementById('ContentPlaceHolder1_PrefijoInternacional')
            for (let form of forms)
                form.disabled = false;
            but.classList.remove('disabled')

            editar.style.transform = 'translateY(-50px)';
            editar.style.opacity = '0';
            editar.style.pointerEvents = 'none';

            guardar.style.opacity = '1';
            cancelar.style.opacity = '1';
            guardar.style.transform = 'translateY(-48px)';
            cancelar.style.transform = 'translateY(-48px)';
            guardar.style.pointerEvents = 'auto'
            cancelar.style.pointerEvents = 'auto'
        }

        let txt

        function ref(str) {
            txt = str
        }

        function endEdit() {
            const editar = document.getElementById("ContentPlaceHolder1_editar");
            const guardar = document.getElementById("ContentPlaceHolder1_guardar");
            const cancelar = document.getElementById("ContentPlaceHolder1_cancelar");


            let forms = document.getElementsByClassName('disablable')
            let but = document.getElementById('ContentPlaceHolder1_PrefijoInternacional')
            
            for (let form of forms) {
                form.value = '';
                form.disabled = true;
                form.classList.remove('is-valid')
                form.classList.remove('is-invalid')
            }
            but.classList.add('disabled')

            editar.style.transform = 'translateY(0)';
            editar.style.opacity = '1';
            editar.style.pointerEvents = 'auto'

            but.innerText = txt

            guardar.style.opacity = '0';
            cancelar.style.opacity = '0';
            guardar.style.transform = 'translateY(50px)';
            cancelar.style.transform = 'translateY(50px)';
            guardar.style.pointerEvents = 'none'
            cancelar.style.pointerEvents = 'none'
        }
    </script>

</asp:Content>
