## Índice

1. [Descripción](#descripción)
2. [Parte pública](#parte-pública)
3. [Listado en Pública](#listado-en-pública)
4. [Parte privada](#parte-privada)
5. [Listado en Privada](#listado-en-privada)
6. [Posibles mejoras](#posibles-mejoras)
7. [Diagrama de clases](#diagrama-de-clases)

# 1. Descripción
Este proyecto se implementará una aplicación web centrada en la compraventa de vehículos y servicios relacionados. En concreto, se comerciará 
con coches y motos de diversas gamas y marcas. Desde la web se permitirá navegar por nuestro catálogo, así como comprar/reservar nuestros productos.
Por otra parte, también ofrecemos la posibilidad de contratar seguros y servicios de renting para nuestros vehículos. Por último, desde la 
página web también se puede pedir cita para acudir a nuestros centros físicos.
# 2. Parte pública
* **Navegar por el catálogo**: Se podrán ver nuestro catálogo tanto de coches/motos como de planes de seguro o renting. Para hacer la navegación 
                               más cómoda se podrá filtrar el catálogo por distintas categorías.
* **Reseñas**: En cada producto habrá una sección de comentarios donde la gente podrá dejar su opinión.
* **Iniciar sesión/Registrarse**: Como es evidente, desde la parte pública se podrá acceder al menú de inicio de sesión/registro.
* **Añadir productos al carrito**: Se podrán añadir productos al carrito de compra.
# 3. Listado EN Pública
* Producto
* Marca
* TipoProducto
* Reseña
* Carrito
# 4. Parte privada
Se podrá acceder a las mismas funcionalidades de la parte pública y a las siguientes:
* **Pedir cita**: Se podrán ver nuestros centros físicos y pedir cita en uno de ellos por distintos motivos, entre los cuales entran: recibir atención personal, probar nuestros vehículos, negociar financiación...
* **Editar perfil**: Se podrá consultar y editar los datos personales del perfil que haya iniciado sesión.
* **Métricas**: Se podrá acceder a un menú con diversas métricas sobre el desempeño de nuestros productos.
* **Pedidos**: Se podrá acceder a la lista de pedidos realizados y servicios contratados desde la creación de la cuenta.
* **Compra**: Se podrá realizar la compra de los productos en el carrito de la compra y realizar reservas sobre los productos que no tengamos en stock. De igual manera, se podrá contratar cualquiera de nuestros servicios.
* **Escribir reseñas**: Se podrá escribir reseñas, además de verlas como en la parte pública.
# 5. Listado EN Privada
* Cita
* Pedido
* Seguro
* Renting
* Usuario
* Reserva
# 6. Posibles mejoras
* **Integración de Google Maps**: Se podrá consultar donde están nuestros centros físicos desde la interfaz gráfica de Google Maps cuando se pretenda pedir cita en alguno de ellos.
* **Integración de Google Calendar**: Al pedir una cita o realizar una reserva, se dará la opción de añadir un recordatorio en el calendario personal.
* **Reseñas**: Como hemos comentado anteriormente, se podrán escribir y observar reseñas de otras personas.
* **Redes sociales**: Añadiremos el enlace a nuestras redes sociales en la página.
# 7. Diagrama de clases
(Antiguo) Se encuentra en la carpeta raíz con el nombre "Diagrama de clases.pdf"
El acualizado se encuentra en el proyecto Library bajo el nombre "Diagrama de clases."
# 8. Mejoras realizadas
* **Uso de librerías para prefijos**: [gosquared](https://www.gosquared.com/resources/flag-icons/), un icon set con las banderas de la mayoría de países soberanos y 
                                      [Twilio](https://www.twilio.com/docs/verify/default-phone-verification-languages#twilio-docs-content-area) de donde hemos cogido la lista de prefijos para países. 
                                      Los elementos `<li>` donde se muestran los prefijos/banderas se han generado programáticamente
* **Uso de librería para estilizar datepicker**: se ha usado la librería de javascript [flatpickr](https://flatpickr.js.org/) para estilizar los datepickers
* **Uso de librería para generar gráficos**: se ha usado la librería de javascript [chartjs](https://www.chartjs.org/docs/latest/) para generar los gráficos de la página de métricas
# 9. Instrucciones para poner en marcha el proyecto
1. Crear una base de datos `Database.mdf` en la carpeta `App_Data`
2. Ejecutar el script `Insertar_BD.sql` que se encuentra en la carpeta `App_Data`. Optativamente se puede ejecutar `Create_BD.sql` para observar como quedaría la página vacía, sin productos ni ningún dato.
3. Establecer el proyecto `Web` como proyecto de inicio y el archivo `Cover.aspx` ubicado en la carpeta `code/aspx/` como página de inicio
4. ¡Disfrutar de la página!
# 10. Estructura de carpetas
1. **App_Data**: carpeta generada por visual studio donde se aloja la base de datos y los scripts para crearla
2. **assets**: aquí se hallan las imágenes y los archivos de bootstrap de los que hacemos uso en la página web
3. **code**: carpeta que contiene todos los archivos de código organizados por extensión
# 11. Tareas realizadas

| Miembro       | Tareas                                                                                                                                 |
|----------------------|---------------------------------------------------------------------------------------------------------------------------------------------|
| Carlos Rodrigo     | Interfaz de Metricas.aspx, CADReseña y CADProducto                                                                                   |
| Joan | Interfaz de Seguros.aspx, scripts create e insertar para crear la base de datos e insertar datos, CADRenting y CADPedido                                                                             |
| Jorge | Interfaz y codebehind de Carrito.aspx, CADTipoProducto y CADMarca, apoyo solucionando bugs en otras partes del proyecto                                                           |
| Alberto | Interfaz y codebehind de Citas.aspx, Menu.Master y Cover.aspx, CADSeguro y CADCita                                                          |
| Aarón      | Interfaz y codebehind de Datos.aspx, Historial.aspx, Producto.aspx y Productos.aspx, apoyo en el codebehind de Menu.Master, codebehind de Metricas.aspx, CADCarrito y CADUsuario, coordinación del proyecto, apoyo solucionando bugs en otras partes del proyecto               |

# 12. Extra
Se ha añadido un proyecto que se ha usado para generar valores aleatorios en cantidades grandes para la base de datos