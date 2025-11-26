<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeBehind="Metricas.aspx.cs" Inherits="Web.Metricas" %>

<!DOCTYPE html>
<html lang="es" data-bs-theme="dark">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <script src="../../assets/js/color-modes.js"></script>

    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <meta name="description" content="">
    <meta name="author" content="Aarón Blasco">

    <title>Métricas</title>

    <link rel="canonical" href="https://getbootstrap.com/docs/5.3/examples/dashboard/">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.2.1/css/all.min.css" integrity="sha512-MV7K8+y+gLIBoVD59lQIYicR65iaqukzvf/nwasF0nqhPay5w/9lJmVM2hMDcnK1OnMGCdVK+iQrJ7lzPJQd1w==" crossorigin="anonymous" referrerpolicy="no-referrer" />

    <link href="../css/metricas.css" rel="stylesheet" />
    <link rel="canonical" href="https://getbootstrap.com/docs/5.3/examples/dashboard/">

    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.2.1/css/all.min.css" integrity="sha512-MV7K8+y+gLIBoVD59lQIYicR65iaqukzvf/nwasF0nqhPay5w/9lJmVM2hMDcnK1OnMGCdVK+iQrJ7lzPJQd1w==" crossorigin="anonymous" referrerpolicy="no-referrer" />


    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/@docsearch/css@3">

    <link href="../../assets/dist/css/bootstrap.min.css" rel="stylesheet" />

    <style>
        .max-height {
            max-height: 70vh;
            width: auto !important;
            min-height: 200px;
            height: 100%
        }

        .margin-bottom {
            margin-bottom: 20px;
        }

        .bd-placeholder-img {
            font-size: 1.125rem;
            text-anchor: middle;
            -webkit-user-select: none;
            -moz-user-select: none;
            user-select: none;
        }

        @media (min-width: 768px) {
            .bd-placeholder-img-lg {
                font-size: 3.5rem;
            }
        }

        .b-example-divider {
            width: 100%;
            height: 3rem;
            background-color: rgba(0, 0, 0, .1);
            border: solid rgba(0, 0, 0, .15);
            border-width: 1px 0;
            box-shadow: inset 0 .5em 1.5em rgba(0, 0, 0, .1), inset 0 .125em .5em rgba(0, 0, 0, .15);
        }

        .b-example-vr {
            flex-shrink: 0;
            width: 1.5rem;
            height: 100vh;
        }

        .bi {
            vertical-align: -.125em;
            fill: currentColor;
        }

        .nav-scroller {
            position: relative;
            z-index: 2;
            height: 2.75rem;
            overflow-y: hidden;
        }

            .nav-scroller .nav {
                display: flex;
                flex-wrap: nowrap;
                padding-bottom: 1rem;
                margin-top: -1px;
                overflow-x: auto;
                text-align: center;
                white-space: nowrap;
                -webkit-overflow-scrolling: touch;
            }

        .btn-bd-primary {
            --bd-violet-bg: #712cf9;
            --bd-violet-rgb: 112.520718, 44.062154, 249.437846;
            --bs-btn-font-weight: 600;
            --bs-btn-color: var(--bs-white);
            --bs-btn-bg: var(--bd-violet-bg);
            --bs-btn-border-color: var(--bd-violet-bg);
            --bs-btn-hover-color: var(--bs-white);
            --bs-btn-hover-bg: #6528e0;
            --bs-btn-hover-border-color: #6528e0;
            --bs-btn-focus-shadow-rgb: var(--bd-violet-rgb);
            --bs-btn-active-color: var(--bs-btn-hover-color);
            --bs-btn-active-bg: #5a23c8;
            --bs-btn-active-border-color: #5a23c8;
        }

        .bd-mode-toggle {
            z-index: 1500;
        }

            .bd-mode-toggle .dropdown-menu .active .bi {
                display: block !important;
            }

        footer {
            top: 90px
        }

        .z-index {
            position: relative !important;
            top: 85px
        }

        .active span {
            text-decoration: underline;
            text-underline-offset: 5px;
            text-decoration-thickness: 2px;
        }

        .nav-link:hover {
            color: #2470dc
        }

        .no-background {
            background: none !important;
        }

            .no-background:hover {
                background: var(--bs-dropdown-link-active-bg) !important;
            }
    </style>


    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.10.5/font/bootstrap-icons.min.css" rel="stylesheet">
    <link href="../css/metricas.css" rel="stylesheet" />
</head>
<body>
    <form runat="server">
        <asp:ScriptManager runat="server"></asp:ScriptManager>
        <header class="navbar sticky-top bg-dark flex-md-nowrap p-0 shadow" data-bs-theme="dark">
            <a class="navbar-brand col-md-3 col-lg-2 me-0 px-3 fs-6 text-white">CARSWAP</a>
        </header>

        <div>

            <div class="container-fluid">
                <div class="row">
                    <div class="sidebar border border-right col-md-3 col-lg-2 p-0 bg-body-tertiary">
                        <div class="offcanvas-md offcanvas-end bg-body-tertiary" tabindex="-1" id="sidebarMenu" aria-labelledby="sidebarMenuLabel">
                            <div class="offcanvas-header">
                                <h5 class="offcanvas-title" id="sidebarMenuLabel">Company name</h5>
                                <button type="button" class="btn-close" data-bs-dismiss="offcanvas" data-bs-target="#sidebarMenu" aria-label="Close"></button>
                            </div>
                            <div class="offcanvas-body d-md-flex flex-column p-0 pt-lg-3 overflow-y-auto">


                                <asp:UpdatePanel runat="server">
                                    <ContentTemplate>
                                        <h6 class="sidebar-heading d-flex justify-content-between align-items-center px-3 mt-4 mb-1 text-body-secondary text-uppercase">
                                            <span>Tipos de gráfico</span>
                                        </h6>
                                        <ul class="nav flex-column mb-auto">
                                            <li class="nav-item">
                                                <asp:LinkButton runat="server"
                                                    CssClass="group-1 nav-link d-flex align-items-center gap-2 active" OnClick="Refresh" ID="_10"
                                                    Text="<i class='fa-solid fa-chart-pie'></i> <span>Pie charts</span>"></asp:LinkButton>
                                            </li>
                                            <li class="nav-item">
                                                <asp:LinkButton runat="server"
                                                    CssClass="group-1 nav-link d-flex align-items-center gap-2" OnClick="Refresh" ID="_11"
                                                    Text="<i class='fa-solid fa-chart-simple'></i> <span>Bar charts</span>"></asp:LinkButton>
                                            </li>
                                            <li class="nav-item">
                                                <asp:LinkButton runat="server"
                                                    CssClass="group-1 nav-link d-flex align-items-center gap-2" OnClick="Refresh" ID="_12"
                                                    Text="<i class='fa-solid fa-chart-line'></i> <span>Line charts</span>"></asp:LinkButton>
                                            </li>
                                        </ul>

                                        <hr class="my-3">

                                        <h6 class="sidebar-heading d-flex justify-content-between align-items-center px-3 mt-4 mb-1 text-body-secondary text-uppercase">
                                            <span>Sobre</span>
                                        </h6>
                                        <ul class="nav flex-column mb-auto">
                                            <li class="nav-item">
                                                <asp:LinkButton runat="server"
                                                    CssClass="group-2 nav-link d-flex align-items-center gap-2 active" OnClick="Refresh" ID="_20"
                                                    Text="<span> Productos </span>"></asp:LinkButton>
                                            </li>
                                            <li class="nav-item">
                                                <asp:LinkButton runat="server"
                                                    CssClass="group-2 nav-link d-flex align-items-center gap-2" OnClick="Refresh" ID="_21"
                                                    Text="<span> Seguros </span>"></asp:LinkButton>
                                            </li>
                                            <li class="nav-item">
                                                <asp:LinkButton runat="server"
                                                    CssClass="group-2 nav-link d-flex align-items-center gap-2" OnClick="Refresh" ID="_22"
                                                    Text="<span> Rentings </span>"></asp:LinkButton>
                                            </li>
                                            <li class="nav-item">
                                                <asp:LinkButton runat="server"
                                                    CssClass="group-2 nav-link d-flex align-items-center gap-2" OnClick="Refresh" ID="_23"
                                                    Text="<span> Los tres </span>"></asp:LinkButton>
                                            </li>
                                        </ul>

                                        <hr class="my-3" />

                                        <h6 class="sidebar-heading d-flex justify-content-between align-items-center px-3 mt-4 mb-1 text-body-secondary text-uppercase">
                                            <span>En función de </span>
                                        </h6>
                                        <ul class="nav flex-column mb-auto">
                                            <li class="nav-item">
                                                <asp:LinkButton runat="server"
                                                    CssClass="group-3 nav-link d-flex align-items-center gap-2 active" OnClick="Refresh" ID="_30"
                                                    Text="<span> Cantidad </span>"></asp:LinkButton>
                                            </li>
                                            <li class="nav-item">
                                                <asp:LinkButton runat="server"
                                                    CssClass="group-3 nav-link d-flex align-items-center gap-2" OnClick="Refresh" ID="_31"
                                                    Text="<span> Facturación </span>"></asp:LinkButton>
                                            </li>
                                            <li class="nav-item">
                                                <asp:LinkButton runat="server"
                                                    CssClass="group-3 nav-link d-flex align-items-center gap-2" OnClick="Refresh" ID="_32"
                                                    Text="<span> Calificación </span>"></asp:LinkButton>
                                            </li>
                                        </ul>


                                    </ContentTemplate>
                                </asp:UpdatePanel>

                                <hr class="my-3" />
                                <ul class="nav flex-column mb-auto">
                                    <li class="nav-item">
                                        <asp:HyperLink runat="server" NavigateUrl="~/code/aspx/Cover.aspx" CssClass="margin-bottom nav-link d-flex align-items-center gap-2">
                                            <i class="fa-solid fa-caret-left"></i>
                                            <span> Volver </span> 
                                        </asp:HyperLink>
                                    </li>
                                </ul>
                            </div>
                        </div>
                    </div>

                    <main class="col-md-9 ms-sm-auto col-lg-10 px-md-4">
                        <div class="d-flex justify-content-between flex-wrap flex-md-nowrap align-items-center pt-3 pb-2 mb-3 border-bottom">
                            <h1 class="h2">Métricas</h1>

                            <div style="display: flex; flex-direction: row;">
                                <asp:UpdatePanel runat="server" class="dropdown">
                                    <ContentTemplate>
                                        <button runat="server" style="margin-right: 20px" class="btn btn-sm btn-outline-secondary dropdown-toggle d-flex align-items-center gap-1" type="button" data-bs-toggle="dropdown" aria-expanded="false" ID="_5">
                                            <asp:Label runat="server" Text="Marca" ID="type"></asp:Label>
                                        </button>
                                        <ul class="dropdown-menu">
                                            <li>
                                                <asp:LinkButton runat="server" CssClass="dropdown-item no-background active" OnClick="Refresh" ID="_50" Text="Marca"></asp:LinkButton></li>
                                            <li>
                                                <asp:LinkButton runat="server" CssClass="dropdown-item no-background" OnClick="Refresh" ID="_51" Text="Tipo de producto"></asp:LinkButton></li>
                                        </ul>
                                    </ContentTemplate>
                                </asp:UpdatePanel>

                                <asp:UpdatePanel runat="server" class="dropdown">
                                    <ContentTemplate>
                                        <button runat="server" id="Periodo" class="btn btn-sm btn-outline-secondary dropdown-toggle d-flex align-items-center gap-1" type="button" data-bs-toggle="dropdown" aria-expanded="false">
                                            <i class="fa-regular fa-calendar-days"></i>
                                            <asp:Label runat="server" Text="Esta semana" ID="period"></asp:Label>
                                        </button>
                                        <ul class="dropdown-menu">
                                            <li>
                                                <asp:LinkButton runat="server" CssClass="dropdown-item no-background active" OnClick="Refresh" ID="_40" Text="Esta semana"></asp:LinkButton></li>
                                            <li>
                                                <asp:LinkButton runat="server" CssClass="dropdown-item no-background" OnClick="Refresh" ID="_41" Text="Este mes"></asp:LinkButton></li>
                                            <li>
                                                <asp:LinkButton runat="server" CssClass="dropdown-item no-background" OnClick="Refresh" ID="_42" Text="Este semestre"></asp:LinkButton></li>
                                            <li>
                                                <asp:LinkButton runat="server" CssClass="dropdown-item no-background" OnClick="Refresh" ID="_43" Text="Este año"></asp:LinkButton></li>
                                            <li>
                                                <asp:LinkButton runat="server" CssClass="dropdown-item no-background" OnClick="Refresh" ID="_44" Text="Todas"></asp:LinkButton></li>
                                        </ul>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>

                        <canvas class="my-4 w-100 max-height" id="canvas" width="900" height="380"></canvas>

                    </main>
                </div>
            </div>

            <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>
            <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
            <script src="../js/metricas.js"></script>

        </div>

    </form>
    <script>
        function select(group, index) {
            let elements = document.getElementsByClassName(group)
            for (let element of elements)
                element.classList.remove('active')

            elements[index - 1].classList.add('active')
        }
    </script>
</body>
</html>
