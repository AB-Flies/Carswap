<%@ Page Title="" Language="C#" MasterPageFile="~/code/master/Menu.Master" AutoEventWireup="true" CodeBehind="f.aspx.cs" Inherits="Web.code.aspx.Historial" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .card {
            margin-top: 20px
        }

        .badge.text-bg-secondary {
            margin-right: 5px
        }

        .head {
            display: flex;
            flex-direction: row;
            justify-content: space-between;
            align-items: start
        }

        .image-container {
            display: flex;
            align-content: center;
            flex-wrap: wrap
        }

        #ContentPlaceHolder1_PaginationMenu ul, #ContentPlaceHolder1_PaginationMenu, 
        #ContentPlaceHolder1_PaginationMenuStart ul, #ContentPlaceHolder1_PaginationMenuStart{
            float: none !important;
        }

        #ContentPlaceHolder1_PaginationMenu a.level1,
        #ContentPlaceHolder1_PaginationMenuStart a.level1 {
            border-style: solid !important;
        }

        .level1 li {
            padding: 0 !important;
        }

        #ContentPlaceHolder1_PaginationMenu a,
        #ContentPlaceHolder1_PaginationMenuStart a {
            border-radius: 0;
        }

        #ContentPlaceHolder1_PaginationMenuStart {
            margin-top: 30px;
        }

        ul.level1.page-item li:last-child a {
            border-radius: 0 0.375rem 0.375rem 0 !important;
        }

        ul.level1.page-item li:first-child a {
            border-radius: 0.375rem 0 0 0.375rem !important;
        }

        .selected {
            border-color: #0d6efd !important;
            background: #0d6efd !important;
        }

        .form-select {
            margin-top: 5px
        }

        small.text-body-secondary {
            font-size: 1rem
        }

        #ContentPlaceHolder1_Container {
            transition: 0.5s;
            animation-fill-mode: forwards;
            animation-duration: 0.5s;
        }

        .aspNetDisabled {
            user-select: none;
            background: none !important;
            color: grey !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container" style="margin-top: 150px; position: relative">
        <div class="container" style="display: flex; flex-direction: row; justify-content: space-between">
            <div style="width: 48%">
                <small class="text-body-secondary">Tipo de compra </small>
                <asp:DropDownList ID="TipoCompra" runat="server" CssClass="form-select" arial-label="Default select example">
                    <asp:ListItem Selected="True" Text="-- Todos --"></asp:ListItem>
                    <asp:ListItem Text="Producto"></asp:ListItem>
                    <asp:ListItem Text="Seguro"></asp:ListItem>
                    <asp:ListItem Text="Renting"></asp:ListItem>
                </asp:DropDownList>
            </div>
            <div style="width: 48%">
                <small class="text-body-secondary">Mostrar por página </small>
                <asp:DropDownList ID="CantidadPorPagina" runat="server" CssClass="form-select" arial-label="Default select example">
                    <asp:ListItem Value="5" Selected="True" Text="5"></asp:ListItem>
                    <asp:ListItem Value="10" Text="10"></asp:ListItem>
                    <asp:ListItem Value="25" Text="25"></asp:ListItem>
                    <asp:ListItem Value="50" Text="50"></asp:ListItem>
                </asp:DropDownList>
            </div>
        </div>

        <div class="container" style="display: flex; flex-direction: row; justify-content: space-between; margin-top: 20px">
            <div style="width: 30%">
                <small class="text-body-secondary">Filtrar por marca</small>
                <asp:DropDownList ID="Marca" runat="server" CssClass="form-select" aria-label="Default select example">
                    <asp:ListItem Selected="True" Text="-- Todas --"></asp:ListItem>
                </asp:DropDownList>
            </div>

            <div style="width: 30%">
                <small class="text-body-secondary">Filtrar por tipo de producto</small>
                <asp:DropDownList ID="TipoProducto" runat="server" CssClass="form-select" aria-label="Default select example">
                    <asp:ListItem Selected="True" Text="-- Todos --"></asp:ListItem>
                </asp:DropDownList>
            </div>

            <div style="width: 30%">
                <small class="text-body-secondary">Filtrar por estado</small>
                <asp:DropDownList ID="Estado" runat="server" CssClass="form-select" aria-label="Default select example">
                    <asp:ListItem Selected="True" Text="-- Todos --"></asp:ListItem>
                    <asp:ListItem Text="Por recoger/En curso"></asp:ListItem>
                    <asp:ListItem Text="Recogido/Expirado"></asp:ListItem>
                </asp:DropDownList>
            </div>

        </div>

        <asp:UpdatePanel runat="server" style="margin-top: 30px; width: 100%; justify-content: center; display: flex">
            <ContentTemplate>
                <asp:Button runat="server" OnClick="Refresh" CssClass="btn btn-primary" Text="Aplicar" />
            </ContentTemplate>
        </asp:UpdatePanel>

        <asp:UpdatePanel runat="server">
            <ContentTemplate>
                <asp:Menu runat="server" ID="PaginationMenuStart" StaticSelectedStyle-CssClass="active" OnMenuItemClick="CambiarPagina">
                    <LevelSubMenuStyles>
                        <asp:SubMenuStyle CssClass="pagination justify-content-center" />
                    </LevelSubMenuStyles>

                    <StaticMenuStyle CssClass="page-item" />
                    <LevelMenuItemStyles>
                        <asp:MenuItemStyle CssClass="page-link" />
                    </LevelMenuItemStyles>
                </asp:Menu>
            </ContentTemplate>
        </asp:UpdatePanel>

        <asp:UpdatePanel ID="Container" runat="server" Style="margin-top: 50px">
            <ContentTemplate>
            </ContentTemplate>
        </asp:UpdatePanel>

        <asp:UpdatePanel runat="server">
            <ContentTemplate>
                <asp:Menu runat="server" ID="PaginationMenu" StaticSelectedStyle-CssClass="active" OnMenuItemClick="CambiarPagina">
                    <LevelSubMenuStyles>
                        <asp:SubMenuStyle CssClass="pagination justify-content-center" />
                    </LevelSubMenuStyles>

                    <StaticMenuStyle CssClass="page-item" />
                    <LevelMenuItemStyles>
                        <asp:MenuItemStyle CssClass="page-link" />
                    </LevelMenuItemStyles>
                </asp:Menu>
            </ContentTemplate>
        </asp:UpdatePanel>

    </div>

    <div class="toast-container position-fixed bottom-0 end-0 p-3">
        <div id="toast" class="toast" role="alert" aria-live="assertive" aria-atomic="true">
            <div class="toast-header" style="color: #75b798">
                <i class="fa-solid fa-check"></i>
                <strong class="me-auto" style="margin-left: 20px">Operación realizada correctamente</strong>
                <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
            <div class="toast-body" id="added_text">
                ¡Se han filtrado las compras! 
            </div>
        </div>
    </div>

    <script>
        function show() {
            const toastLiveExample = document.getElementById('toast')
            const toastBootstrap = bootstrap.Toast.getOrCreateInstance(toastLiveExample)
            console.log(toastLiveExample, toastBootstrap)
            toastBootstrap.show();
        }
    </script>
</asp:Content>
