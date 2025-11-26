--Insertamos datos en la base de datos
-- Eliminar tablas si existen

DROP TABLE IF EXISTS renting;
DROP TABLE IF EXISTS seguro;
DROP TABLE IF EXISTS productos_carritos;
DROP TABLE IF EXISTS productos_pedidos;
DROP TABLE IF EXISTS pedido;

DROP TABLE IF EXISTS carrito;
DROP TABLE IF EXISTS resena;
DROP TABLE IF EXISTS cita;
DROP TABLE IF EXISTS reserva;
DROP TABLE IF EXISTS usuario;

DROP TABLE IF EXISTS producto;

DROP TABLE IF EXISTS tipoProducto;
DROP TABLE IF EXISTS marca;


-- Crear tabla usuario
CREATE TABLE usuario (
    id BIGINT IDENTITY PRIMARY KEY,
    codigoPostal BIGINT,
    nombre VARCHAR(50),
    apellidos VARCHAR(50),
    contraseña varchar(16),
    correoElectronico VARCHAR(50) UNIQUE,
    telefono VARCHAR(15),
    direccion TEXT,
    fechaNacimiento varchar(10),
    CONSTRAINT Unsigned_Usuario_Id CHECK (id >= 0),
    CONSTRAINT Unsigned_CodigoPostal CHECK (codigoPostal >= 0)
);

-- Crear tabla carrito
CREATE TABLE carrito (
    id BIGINT IDENTITY PRIMARY KEY,
    usuario_id BIGINT,
    FOREIGN KEY (usuario_id) REFERENCES usuario(id) ON DELETE CASCADE,
    CONSTRAINT Unsigned_Carrito_id CHECK (id >= 0),
    CONSTRAINT Unsigned_Carrito_Usuario_id CHECK (usuario_id >= 0)
);

-- Crear tabla tipoProducto
CREATE TABLE tipoProducto (
    nombre VARCHAR(50) PRIMARY KEY
);

-- Crear tabla marca
CREATE TABLE marca (
    nombre VARCHAR(50) PRIMARY KEY
);

-- Crear tabla producto
CREATE TABLE producto (
    id BIGINT IDENTITY PRIMARY KEY,
    stock BIGINT,
    rentStock BIGINT,
    nombre VARCHAR(100),
    descripcion TEXT,
    precio FLOAT,
    descripcionCorta TEXT,
    tipoProducto VARCHAR(50),
    marca VARCHAR(50),
    FOREIGN KEY (tipoProducto) REFERENCES tipoProducto(nombre) ON DELETE CASCADE,
    FOREIGN KEY (marca) REFERENCES marca(nombre) ON DELETE CASCADE,
    CONSTRAINT Unsigned_Producto_Id CHECK (id >= 0),
    CONSTRAINT Unsigned_Producto_Stock CHECK (stock >= 0),
    CONSTRAINT Unsigned_Producto_RentStock CHECK (rentStock >= 0),
    CONSTRAINT Positive_Producto_Precio CHECK (precio >= 0)
);

-- Crear tabla pedido
CREATE TABLE pedido (
    id BIGINT IDENTITY PRIMARY KEY,
    usuario_id BIGINT,
    ubicacion TEXT,
    fechaCompra VARCHAR(10),
    fechaRecogida VARCHAR(10),
    FOREIGN KEY (usuario_id) REFERENCES usuario(id) ON DELETE CASCADE,
    CONSTRAINT Unsigned_Pedido_Id CHECK (id >= 0),
    CONSTRAINT Unsigned_Pedido_Usuario_id CHECK (usuario_id >= 0)
);

-- Crear tabla productos_pedidos para relación muchos a muchos entre producto y pedido
CREATE TABLE productos_pedidos (
    id BIGINT IDENTITY PRIMARY KEY,
    producto_id BIGINT,
    pedido_id BIGINT,
    cantidad BIGINT,
    FOREIGN KEY (producto_id) REFERENCES producto(id) ON DELETE CASCADE,
    FOREIGN KEY (pedido_id) REFERENCES pedido(id) ON DELETE CASCADE,
    CONSTRAINT Unsigned_Productos_pedidos_Id CHECK (id >= 0),
    CONSTRAINT Unsigned_Productos_pedidos_Producto_Id CHECK (producto_id >= 0),
    CONSTRAINT Unsigned_Productos_pedidos_Pedido_Id CHECK (pedido_id >= 0),
    CONSTRAINT Unsigned_Productos_pedidos_Cantidad CHECK (cantidad >= 0)
);

-- Crear tabla productos_carritos para relación muchos a muchos entre producto y carrito
CREATE TABLE productos_carritos (
    id BIGINT IDENTITY PRIMARY KEY,
    producto_id BIGINT,
    carrito_id BIGINT,
    cantidad BIGINT,
    CONSTRAINT FK_Productos_carritos_producto_id FOREIGN KEY (producto_id) REFERENCES producto(id) ON DELETE CASCADE,
     CONSTRAINT FK_Productos_carritos_carrito_id FOREIGN KEY (carrito_id) REFERENCES carrito(id) ON DELETE CASCADE,
    CONSTRAINT Unsigned_Productos_carritos_Id CHECK (id >= 0),
    CONSTRAINT Unsigned_Productos_carritos_Producto_Id CHECK (producto_id >= 0),
    CONSTRAINT Unsigned_Productos_carritos_Carrito_Id CHECK (carrito_id >= 0),
    CONSTRAINT Unsigned_Productos_carritos_Cantidad CHECK (cantidad >= 0)
);

-- Crear tabla seguro
CREATE TABLE seguro (
    code BIGINT IDENTITY PRIMARY KEY,
    tipo VARCHAR(10),
    precio FLOAT,
    producto_id BIGINT,
    usuario_id BIGINT,
    fechaInicio varchar(10),
    FOREIGN KEY (producto_id) REFERENCES producto(id),
    FOREIGN KEY (usuario_id) REFERENCES usuario(id) ON DELETE CASCADE,
    CONSTRAINT Unsigned_Seguro_Code CHECK (code >= 0),
    CONSTRAINT Unsigned_Seguro_Producto_Id CHECK (producto_id >= 0)
);


-- Crear tabla renting con enum DuracionRenting
CREATE TABLE renting (
    id BIGINT IDENTITY PRIMARY KEY,
    fechaInicio VARCHAR(10),
    precio FLOAT,
    duracion VARCHAR(50),
    producto_id BIGINT,
    usuario_id BIGINT,
    FOREIGN KEY (producto_id) REFERENCES producto(id) ON DELETE CASCADE,
    FOREIGN KEY (usuario_id) REFERENCES usuario(id) ON DELETE CASCADE,
    CONSTRAINT Unsigned_Renting_Id CHECK (id >= 0),
    CONSTRAINT Unsigned_Renting_Producto_Id CHECK (producto_id >= 0),
    CONSTRAINT Unsigned_Renting_Usuario_Id CHECK (usuario_id >= 0),
    CONSTRAINT Valid_Duracion CHECK (duracion IN ('Mensual', 'Trimestral', 'Semestral', 'Anual'))
);

-- Crear tabla resena
CREATE TABLE resena (
    id BIGINT IDENTITY PRIMARY KEY,
    contenido TEXT,
    calificacion FLOAT,
    usuario_id BIGINT,
    producto_id BIGINT,
    fecha varchar(10),
    FOREIGN KEY (producto_id) REFERENCES producto(id) ON DELETE CASCADE,
    FOREIGN KEY (usuario_id) REFERENCES usuario(id),
    CONSTRAINT Unsigned_Resena_Id CHECK (id >= 0),
    CONSTRAINT Unsigned_Resena_Producto_Id CHECK (producto_id >= 0),
    CONSTRAINT Resena_Calificacion CHECK (calificacion >= 0 and calificacion <= 5)
);

-- Crear tabla cita con enum MotivoEnum
CREATE TABLE cita (
    id BIGINT IDENTITY PRIMARY KEY,
    fecha VARCHAR(10),
    ubicacion TEXT,
    motivo VARCHAR(50),
    usuario_id BIGINT,
    FOREIGN KEY (usuario_id) REFERENCES usuario(id) ON DELETE CASCADE,
    CONSTRAINT Unsigned_Cita_Id CHECK (id >= 0),
    CONSTRAINT Unsigned_Cita_Usuario_Id CHECK (usuario_id >= 0),
    CONSTRAINT Valid_Motivo CHECK (motivo IN ('Consulta', 'Reparacion', 'RecogidaPedido', 'Otros'))
);

CREATE TABLE reserva (
    id BIGINT IDENTITY PRIMARY KEY,
    producto_id BIGINT,
    usuario_id BIGINT,
    fecha VARCHAR(10),
    estado VARCHAR(10),
    CONSTRAINT FK_Reserva_Producto FOREIGN KEY (producto_id) REFERENCES producto(id) ON DELETE CASCADE,
    CONSTRAINT FK_Reserva_Usuario FOREIGN KEY (usuario_id) REFERENCES usuario(id) ON DELETE CASCADE,
    CONSTRAINT Unsigned_Reserva_Producto_Id CHECK (producto_id >= 0),
    CONSTRAINT Unsigned_Reserva_Usuario_Id CHECK (usuario_id >= 0),
);