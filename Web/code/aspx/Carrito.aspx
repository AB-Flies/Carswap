<%@ Page Title="Carrito" Language="C#" MasterPageFile="~/code/master/Menu.Master" AutoEventWireup="true" CodeBehind="Carrito.aspx.cs" Inherits="Web.Carrito" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="canonical" href="https://getbootstrap.com/docs/5.3/examples/checkout/">
    <style> 
        .container {
            max-width: 960px;
        }  
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <svg xmlns="http://www.w3.org/2000/svg" class="d-none">
        <symbol id="check2" viewBox="0 0 16 16">
            <path d="M13.854 3.646a.5.5 0 0 1 0 .708l-7 7a.5.5 0 0 1-.708 0l-3.5-3.5a.5.5 0 1 1 .708-.708L6.5 10.293l6.646-6.647a.5.5 0 0 1 .708 0z"/>
        </symbol>
        <symbol id="circle-half" viewBox="0 0 16 16">
            <path d="M8 15A7 7 0 1 0 8 1v14zm0 1A8 8 0 1 1 8 0 a8 8 0 0 1 0 16z"/>
        </symbol>
        <symbol id="moon-stars-fill" viewBox="0 0 16 16">
            <path d="M6 .278a.768.768 0 0 1 .08.858 7.208 7.208 0 0 0-.878 3.46c0 4.021 3.278 7.277 7.318 7.277.527 0 1.04-.055 1.533-.16a.787.787 0 0 1 .81.316.733.733 0 0 1-.031.893A8.349 8.349 0 0 1 8.344 16C3.734 16 0 12.286 0 7.71 0 4.266 2.114 1.312 5.124.06A.752.752 0 0 1 6 .278z"/>
        </symbol>
        <symbol id="sun-fill" viewBox="0 0 16 16">
            <path d="M8 12a4 4 0 1 0 0-8 4 4 0 0 0 0 8zM8 0 a.5.5 0 0 1 .5.5v2a.5.5 0 0 1-1 0v-2A.5.5 0 0 1 8 0zm0 13 a.5.5 0 0 1 .5.5v2a.5.5 0 0 1-1 0v-2A.5.5 0 0 1 8 13zm8-5 a.5.5 0 0 1-.5.5h-2a.5.5 0 0 1 0-1h2a.5.5 0 0 1 .5.5zM3 8 a.5.5 0 0 1-.5.5h-2a.5.5 0 0 1 0-1h2A.5.5 0 0 1 3 8zm10.657-5.657 a.5.5 0 0 1 0 .707l-1.414 1.415a.5.5 0 1 1-.707-.708l1.414-1.414a.5.5 0 0 1 .707 0zm-9.193 9.193 a.5.5 0 0 1 0 .707L3.05 13.657a.5.5 0 0 1-.707-.707l1.414-1.414a.5.5 0 0 1 .707 0zm9.193 2.121 a.5.5 0 0 1-.707 0l-1.414-1.414a.5.5 0 0 1 .707-.707l1.414 1.414a.5.5 0 0 1 0 .707zM4.464 4.465 a.5.5 0 0 1-.707 0L2.343 3.05a.5.5 0 1 1 .707-.707l1.414 1.414a.5.5 0 0 1 0 .708z"/>
        </symbol>
    </svg>
    <div class="container" style="margin-top: 100px">
        <main>
            <div class="row g-5">
                <div class="col-md-5 col-lg-4 order-md-last">
                    <h4 class="d-flex justify-content-between align-items-center mb-3">
                        <span class="text-primary">Tu Carrito</span>
                        <span class="badge bg-primary rounded-pill"><%# TotalItems() %></span>
                    </h4>
                    <ul class="list-group mb-3">
                        <asp:Repeater ID="rptCarrito" runat="server">
                            <ItemTemplate>
    <li class="list-group-item d-flex justify-content-between lh-sm">
        <div>
            <h6 class="my-0"><%# Eval("NombreProducto") %></h6>
            <small class="text-muted"><%# Eval("PrecioProducto", "{0:N2}") %>€</small>
        </div>
        <span class="text-muted">x<%# Eval("CantidadProducto") %></span>
        <!-- Botón para quitar un producto del carrito -->
        <asp:LinkButton ID="LinkButton1" runat="server" CommandName="Decrease" 
    CommandArgument='<%# Eval("ProductoId") %>' OnCommand="RemoveProduct_Command"
    CssClass="btn btn-outline-danger btn-sm" Text="Quitar" ToolTip="Quitar producto"></asp:LinkButton>
</ItemTemplate>
                        </asp:Repeater>
                    </ul>
                    <li class="list-group-item d-flex justify-content-between">
                        
                        <span>Total (Euros)</span>
                        <strong><%# TotalPrice() %>€</strong>
    
                    </li>
                </div>
                <div class="col-md-7 col-lg-8">
                    <h4 class="mb-3">Dirección de Envio</h4>
                    <div class="row g-3">
                        <div class="col-sm-6">
                            <label for="firstName" class="form-label">Nombre</label>
                            <asp:TextBox ID="firstName" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-sm-6">
                            <label for="lastName" class="form-label">Apellidos</label>
                            <asp:TextBox ID="lastName" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-12">
                            <label for="Usuario" class="form-label">Teléfono</label>
                            <div class="input-group mb-3">
                                <asp:LinkButton runat="server" ID="PrefijoInternacional" CssClass="btn btn-outline-secondary dropdown-toggle" type="button" data-bs-toggle="dropdown" aria-expanded="false">+34</asp:LinkButton>
                                <ul class="dropdown-menu scroll">
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+20" class="dropdown-item"><image src="../../assets/images/flags/Egypt.png" class="flag"></image><span>+20</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+27" class="dropdown-item"><image src="../../assets/images/flags/South-Africa.png" class="flag"></image><span>+27</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+32" class="dropdown-item"><image src="../../assets/images/flags/Belgium.png" class="flag"></image><span>+32</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+33" class="dropdown-item"><image src="../../assets/images/flags/France.png" class="flag"></image><span>+33</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+34" class="dropdown-item"><image src="../../assets/images/flags/Spain.png" class="flag"></image><span>+34</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+39" class="dropdown-item"><image src="../../assets/images/flags/Italy.png" class="flag"></image><span>+39</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+41" class="dropdown-item"><image src="../../assets/images/flags/Switzerland.png" class="flag"></image><span>+41</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+43" class="dropdown-item"><image src="../../assets/images/flags/Austria.png" class="flag"></image><span>+43</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+44" class="dropdown-item"><image src="../../assets/images/flags/United-Kingdom.png" class="flag"></image><span>+44</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+48" class="dropdown-item"><image src="../../assets/images/flags/Poland.png" class="flag"></image><span>+48</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+49" class="dropdown-item"><image src="../../assets/images/flags/Germany.png" class="flag"></image><span>+49</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+51" class="dropdown-item"><image src="../../assets/images/flags/Peru.png" class="flag"></image><span>+51</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+52" class="dropdown-item"><image src="../../assets/images/flags/Mexico.png" class="flag"></image><span>+52</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+53" class="dropdown-item"><image src="../../assets/images/flags/Cuba.png" class="flag"></image><span>+53</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+54" class="dropdown-item"><image src="../../assets/images/flags/Argentina.png" class="flag"></image><span>+54</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+55" class="dropdown-item"><image src="../../assets/images/flags/Brazil.png" class="flag"></image><span>+55</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+56" class="dropdown-item"><image src="../../assets/images/flags/Chile.png" class="flag"></image><span>+56</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+57" class="dropdown-item"><image src="../../assets/images/flags/Colombia.png" class="flag"></image><span>+57</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+58" class="dropdown-item"><image src="../../assets/images/flags/Venezuela.png" class="flag"></image><span>+58</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+62" class="dropdown-item"><image src="../../assets/images/flags/Indonesia.png" class="flag"></image><span>+62</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+81" class="dropdown-item"><image src="../../assets/images/flags/Japan.png" class="flag"></image><span>+81</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+84" class="dropdown-item"><image src="../../assets/images/flags/Vietnam.png" class="flag"></image><span>+84</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+86" class="dropdown-item"><image src="../../assets/images/flags/China.png" class="flag"></image><span>+86</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+91" class="dropdown-item"><image src="../../assets/images/flags/India.png" class="flag"></image><span>+91</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+226" class="dropdown-item"><image src="../../assets/images/flags/Romania.png" class="flag"></image><span>+226</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+351" class="dropdown-item"><image src="../../assets/images/flags/Portugal.png" class="flag"></image><span>+351</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+352" class="dropdown-item"><image src="../../assets/images/flags/Luxembourg.png" class="flag"></image><span>+352</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+357" class="dropdown-item"><image src="../../assets/images/flags/Cyprus.png" class="flag"></image><span>+357</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+370" class="dropdown-item"><image src="../../assets/images/flags/Lithuania.png" class="flag"></image><span>+370</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+372" class="dropdown-item"><image src="../../assets/images/flags/Estonia.png" class="flag"></image><span>+372</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+377" class="dropdown-item"><image src="../../assets/images/flags/Monaco.png" class="flag"></image><span>+377</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+378" class="dropdown-item"><image src="../../assets/images/flags/San-Marino.png" class="flag"></image><span>+378</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+379" class="dropdown-item"><image src="../../assets/images/flags/Vatican-City.png" class="flag"></image><span>+379</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+380" class="dropdown-item"><image src="../../assets/images/flags/Ukraine.png" class="flag"></image><span>+380</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+421" class="dropdown-item"><image src="../../assets/images/flags/Slovakia.png" class="flag"></image><span>+421</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+502" class="dropdown-item"><image src="../../assets/images/flags/Guatemala.png" class="flag"></image><span>+502</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+503" class="dropdown-item"><image src="../../assets/images/flags/El-Salvador.png" class="flag"></image><span>+503</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+504" class="dropdown-item"><image src="../../assets/images/flags/Honduras.png" class="flag"></image><span>+504</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+505" class="dropdown-item"><image src="../../assets/images/flags/Nicaragua.png" class="flag"></image><span>+505</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+506" class="dropdown-item"><image src="../../assets/images/flags/Costa-Rica.png" class="flag"></image><span>+506</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+507" class="dropdown-item"><image src="../../assets/images/flags/Panama.png" class="flag"></image><span>+507</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+591" class="dropdown-item"><image src="../../assets/images/flags/Bolivia.png" class="flag"></image><span>+591</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+593" class="dropdown-item"><image src="../../assets/images/flags/Ecuador.png" class="flag"></image><span>+593</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+595" class="dropdown-item"><image src="../../assets/images/flags/Paraguay.png" class="flag"></image><span>+595</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+598" class="dropdown-item"><image src="../../assets/images/flags/Uruguay.png" class="flag"></image><span>+598</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+965" class="dropdown-item"><image src="../../assets/images/flags/Kuwait.png" class="flag"></image><span>+965</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+966" class="dropdown-item"><image src="../../assets/images/flags/Saudi-Arabia.png" class="flag"></image><span>+966</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+968" class="dropdown-item"><image src="../../assets/images/flags/Oman.png" class="flag"></image><span>+968</span></asp:LinkButton></li>
                                    <li><asp:LinkButton runat="server" OnClick="SelectPrefix" CommandArgument="+971" class="dropdown-item"><image src="../../assets/images/flags/United-Arab-Emirates.png" class="flag"></image><span>+971</span></asp:LinkButton></li> 
                                </ul>
                            <asp:TextBox ID="Usuario" runat="server" CssClass="form-control" placeholder="+34 "></asp:TextBox>
                        </div>
                        <div class="col-12">
                            <label for="email" class="form-label">Email </label>
                            <asp:TextBox ID="email" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-12">
                            <label for="address" class="form-label">Dirección</label>
                            <asp:TextBox ID="address" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-12">
                            <label for="address2" class="form-label">Segunda residencia <span class="text-body-secondary">(opcional)</span></label>
                            <input type="text" class="form-control" id="address2" placeholder="Apartamento">
                        </div>
                        <div class="col-md-5">
                            <label for="Comunidades" class="form-label">Comunidad autónoma</label>
                            <select class="form-select" id="Comunidades">
                                <option value="">Elegir...</option>
                                <option>Andalucía</option>
                                <option>Aragón</option>
                                <option>Principado de Asturias</option>
                                <option>Illes Balears</option>
                                <option>Canarias</option>
                                <option>Cantabria</option>
                                <option>Castilla y León</option>
                                <option>Castilla-La Mancha</option>
                                <option>Cataluña</option>
                                <option>Comunitat Valenciana</option>
                                <option>Extremadura</option>
                                <option>Galicia</option>
                                <option>Comunidad de Madrid</option>
                                <option>Región de Murcia</option>
                                <option>Comunidad Foral de Navarra</option>
                                <option>País Vasco</option>
                                <option>La Rioja</option>
                                <option>Ciudad Autónoma de Ceuta</option>
                                <option>Ciudad Autónoma de Melilla</option>
                            </select>
                            <div class="invalid-feedback">
                                Selecciona una comunidad válida.
                            </div>
                        </div>
                        <div class="col-12">
                            <label for="cp" class="form-label">Código postal</label>
                            <asp:TextBox ID="cp" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                  
                    <hr class="my-4">
                    <h4 class="mb-3">Método de pago</h4>
                    <div class="my-3">
                        <div class="form-check">
                            <input id="credit" name="paymentMethod" type="radio" class="form-check-input" checked runat="server" />
                            <label class="form-check-label" for="credit">Tarjeta de crédito</label>
                        </div>
                        <div class="form-check">
                            <input id="debit" name="paymentMethod" type="radio" class="form-check-input" runat="server" />
                            <label class="form-check-label" for="debit">Tarjeta de débito</label>
                        </div>
                    </div>
                    <div class="row gy-3">
                        <div class="col-md-6">
                            <label for="cc-name" class="form-label">Nombre que pone en la tarjeta</label>
                            <asp:TextBox ID="txtCardName" runat="server" CssClass="form-control" />
                            <div class="invalid-feedback">Se requiere del nombre que pone en la tarjeta</div>
                        </div>
                        <div class="col-md-6">
                            <label for="cc-number" class="form-label">Número de tarjeta</label>
                            <asp:TextBox ID="txtCardNumber" runat="server" CssClass="form-control" />
                            <div class="invalid-feedback">Se requiere el número de tarjeta</div>
                        </div>
                        <div class="col-md-4">
                            <label for="cc-expiration" class="form-label">Fecha de expiración</label>
                            <asp:TextBox ID="txtExpirationDate" runat="server" CssClass="form-control" />
                            <small class="text-body-secondary">MM/AA</small>
                            <div class="invalid-feedback">Se requiere de la fecha de expiración</div>
                        </div>
                        <div class="col-md-4">
                            <label for="cc-cvv" class="form-label">CVV</label>
                            <asp:TextBox ID="txtCVV" runat="server" CssClass="form-control" />
                            <div class="invalid-feedback">Se requiere del código secreto</div>
                        </div>
                    </div>
                    <hr class="my-4">
                    <asp:Button ID="btnSubmit" runat="server" Text="Realizar Compra" OnClick="Submit_Click" CssClass="btn btn-primary" />
                    <asp:Label ID="lblErrorMessage" runat="server" CssClass="text-danger"></asp:Label>
                </div>
            </div>
            <div class="toast-container position-fixed bottom-0 end-0 p-3">
        <div id="error-correo" class="toast" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="toast-header" style="color: rgb(220, 57, 45)">
                <i class="fa-solid fa-exclamation"></i>
                <strong class="me-auto" style="margin-left: 20px">Error</strong>
                <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
            <div class="toast-body">
                ¡No se ha podido realizar el pedido. Revisa los datos!
            </div>
        </div>
        <div id="error-carrito" class="toast" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="toast-header" style="color: rgb(220, 57, 45)">
                <i class="fa-solid fa-exclamation"></i>
                <strong class="me-auto" style="margin-left: 20px">Error</strong>
                <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
            <div class="toast-body">
                ¡No se ha podido realizar el pedido. No hay productos en el carrito!
            </div>
        </div>
        <div id="correo-enviado" class="toast" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="toast-header" style="color: #75b798">
                <i class="fa-solid fa-check"></i>
                <strong class="me-auto" style="margin-left: 20px">Operación realizada correctamente</strong>
                <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
            <div class="toast-body">
                ¡Pedido creado con éxito!
            </div>
        </div>
    </div>
        </main>
    </div>
</asp:Content>
