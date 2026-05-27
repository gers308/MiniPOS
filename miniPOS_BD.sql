-- Crear base de datos
CREATE DATABASE miniPOS;
GO
-- Usar base de datos
USE miniPOS;
GO

-- 1. CATEGORÍAS  
CREATE TABLE Categorias (
CategoriaID INT IDENTITY(1,1) PRIMARY KEY,-- ID automático y llave primaria de la tabla
Nombre NVARCHAR(50) NOT NULL,-- NOT NULL obliga a que siempre tenga un nombre
Descripcion NVARCHAR(200)  -- Al no tener NOT NULL, puede quedar vacío (NULL)
);
GO 

-- 2. CLIENTES  
CREATE TABLE Clientes (
ClienteID INT IDENTITY(1,1) PRIMARY KEY,-- ID automático y llave primaria de la tabla
NombreCompleto NVARCHAR(50) NOT NULL,-- Obligatorio por: (NOT NULL) y con soporte para tildes o eñes
DUI VARCHAR(10) NULL,-- Puede ser NULL (opcional) para el "Publico General"
Telefono VARCHAR(9),-- Usualmente 8 dígitos más el guion (ej: 7777-7777)
Email NVARCHAR(50),
CONSTRAINT CK_Formato_Tel CHECK (Telefono LIKE '[0-9][0-9][0-9][0-9]-[0-9][0-9][0-9][0-9]'),
CONSTRAINT CK_Formato_DUI CHECK (DUI LIKE '[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]-[0-9]')
);
GO

-- Campo para procesar ventas sin registrar clientes
CREATE UNIQUE INDEX UQ_DUI_NoNulo-- Regla de unicidad llamada UQ_DUI_NoNulo
ON Clientes(DUI)-- En columna DUI de la tabla Clientes
WHERE DUI IS NOT NULL;-- Solo aplica la regla si el DUI tiene datos, permitiendo múltiples clientes sin DUI (Publico General)
GO

-- 3. PRODUCTOS
CREATE TABLE Productos (
ProductoID INT IDENTITY(1,1) PRIMARY KEY,-- ID automático y llave primaria de la tabla
Codigo NVARCHAR(50) UNIQUE NOT NULL,-- Código único, no se puede repetir
Nombre NVARCHAR(150) NOT NULL,-- Nombre del producto, campo obligatorio
PrecioCompra DECIMAL(18, 2) NOT NULL,-- Necesario para calcular utilidades
PrecioVenta DECIMAL(18, 2) NOT NULL,-- Precio al cliente, para el cobro en factura
Stock INT DEFAULT 0,-- Cantidad en bodega; inicia en 0
CategoriaID INT,-- Relación con la tabla Categorías
CONSTRAINT CHK_Stock_NoNegativo CHECK (Stock >= 0),-- impide que el stock baje de cero
CONSTRAINT FK_Producto_Categoria FOREIGN KEY (CategoriaID) REFERENCES Categorias(CategoriaID) -- Vincula el producto a una categoría existente
);
GO

-- 4. VENTAS (Cabecera de factura)
CREATE TABLE Ventas (
VentaID INT IDENTITY(1,1) PRIMARY KEY,--ID automático y llave primaria de la tabla
Fecha DATETIME2 NOT NULL DEFAULT SYSDATETIME(), --Fecha y hora exacta; se pone sola al guardar
ClienteID INT NOT NULL, --ID del cliente (se usa el de "Público General" por defecto)
Subtotal DECIMAL(18,2) NOT NULL,  -- Suma de productos sin impuestos
Impuesto  DECIMAL(18,2) NOT NULL,  -- IVA
Descuento DECIMAL(18,2) DEFAULT 0, -- Monto a restar
Total     DECIMAL(18,2) NOT NULL,  -- Monto final (Subtotal + Impuesto - Descuento)
CONSTRAINT FK_Ventas_Cliente FOREIGN KEY (ClienteID) REFERENCES Clientes(ClienteID) -- Vincula a la venta pertenezca a un cliente
);
GO

-- 5. DETALLE DE VENTAS (Los productos de cada factura)
CREATE TABLE DetalleVentas (
DetalleID INT IDENTITY(1,1) PRIMARY KEY,-- ID único por cada renglón de la factura
VentaID INT NOT NULL,-- ID de la factura a la que pertenece este producto
ProductoID INT NOT NULL,-- ID del producto que se está vendiendo
Cantidad INT NOT NULL,-- Cuántas unidades se lleva el cliente
PrecioUnitario DECIMAL(18,2) NOT NULL,-- Precio congelado al momento de la venta (evita cambios históricos)
SubtotalLinea  DECIMAL(18,2) NOT NULL,-- Resultado de Cantidad x PrecioUnitario
CONSTRAINT FK_Detalle_Venta FOREIGN KEY (VentaID) REFERENCES Ventas(VentaID) ON DELETE CASCADE,-- Si se borra la factura, se borra este detalle
CONSTRAINT FK_Detalle_Producto FOREIGN KEY (ProductoID) REFERENCES Productos(ProductoID)-- Evita vender productos que no existen en el catálogo
);
GO

-- 6. TABLA DE USUARIOS
CREATE TABLE Usuarios (
    UsuarioID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) UNIQUE NOT NULL,
    Password NVARCHAR(100) NOT NULL,
    NombreCompleto NVARCHAR(150) NOT NULL,
    Rol NVARCHAR(20) NOT NULL, -- 'Administrador' o 'Cajero'
    CONSTRAINT CK_Usuarios_Rol CHECK (Rol IN ('Administrador', 'Cajero'))
);
GO

-- DATOS INICIALES DE USUARIOS
INSERT INTO Usuarios (Username, Password, NombreCompleto, Rol) 
VALUES ('admin', 'admin123', 'Administrador del Sistema', 'Administrador');

INSERT INTO Usuarios (Username, Password, NombreCompleto, Rol) 
VALUES ('cajero', 'caja123', 'Cajero de Turno', 'Cajero');
GO

-- DATOS INICIALES MÍNIMOS
INSERT INTO Clientes (NombreCompleto, DUI) VALUES ('PÚBLICO GENERAL', '00000000-0');
INSERT INTO Categorias (Nombre) VALUES ('Sin Categoría');

--select * from Usuarios

select * from Productos

--DELETE FROM Productos WHERE ProductoID = 1;
