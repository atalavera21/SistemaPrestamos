

-- =============================================
-- TABLA: Clientes
-- =============================================
CREATE TABLE Clientes (
    Id              INT IDENTITY(1,1) PRIMARY KEY,
    Dni             VARCHAR(20)     NOT NULL UNIQUE,
    Nombre          VARCHAR(100)    NOT NULL,
    Apellido        VARCHAR(100)    NOT NULL,
    Telefono        VARCHAR(20)     NOT NULL,
    Direccion       VARCHAR(255)    NOT NULL,
    FechaRegistro   DATETIME        NOT NULL DEFAULT GETDATE(),
    Activo          BIT             NOT NULL DEFAULT 1
);

-- =============================================
-- TABLA: Prestamos
-- =============================================
CREATE TABLE Prestamos (
    Id                  INT IDENTITY(1,1) PRIMARY KEY,
    ClienteId           INT             NOT NULL,
    Monto               DECIMAL(18,2)   NOT NULL,
    TasaInteresMensual  DECIMAL(5,4)    NOT NULL,   -- ej: 0.0500 = 5%
    PlazoMeses          INT             NOT NULL,
    FechaSolicitud      DATETIME        NOT NULL DEFAULT GETDATE(),
    FechaDesembolso     DATETIME        NULL,
    Estado              TINYINT         NOT NULL DEFAULT 1,
    -- 1=Solicitado, 2=Aprobado, 3=Desembolsado, 4=AlDia, 5=Moroso, 6=Cancelado
    Observaciones       VARCHAR(500)    NULL,

    CONSTRAINT FK_Prestamos_Clientes FOREIGN KEY (ClienteId)
        REFERENCES Clientes(Id)
);

-- =============================================
-- TABLA: Cuotas
-- =============================================
CREATE TABLE Cuotas (
    Id              INT IDENTITY(1,1) PRIMARY KEY,
    PrestamoId      INT             NOT NULL,
    NumeroCuota     INT             NOT NULL,
    FechaVencimiento DATETIME       NOT NULL,
    MontoCapital    DECIMAL(18,2)   NOT NULL,
    MontoInteres    DECIMAL(18,2)   NOT NULL,
    MontoTotal      DECIMAL(18,2)   NOT NULL,
    Estado          TINYINT         NOT NULL DEFAULT 1,
    -- 1=Pendiente, 2=Pagada, 3=Vencida, 4=PagadaParcial

    CONSTRAINT FK_Cuotas_Prestamos FOREIGN KEY (PrestamoId)
        REFERENCES Prestamos(Id)
);

-- =============================================
-- TABLA: Pagos
-- =============================================
CREATE TABLE Pagos (
    Id              INT IDENTITY(1,1) PRIMARY KEY,
    CuotaId         INT             NOT NULL,
    FechaPago       DATETIME        NOT NULL DEFAULT GETDATE(),
    MontoPagado     DECIMAL(18,2)   NOT NULL,
    MetodoPago      VARCHAR(50)     NOT NULL,   -- Efectivo, Transferencia, Yape, etc.
    Observaciones   VARCHAR(500)    NULL,

    CONSTRAINT FK_Pagos_Cuotas FOREIGN KEY (CuotaId)
        REFERENCES Cuotas(Id)
);

-- =============================================
-- TABLA: Fondo
-- (Una sola fila, es el capital disponible)
-- =============================================
CREATE TABLE Fondo (
    Id                  INT IDENTITY(1,1) PRIMARY KEY,
    SaldoDisponible     DECIMAL(18,2)   NOT NULL,
    TotalDesembolsado   DECIMAL(18,2)   NOT NULL DEFAULT 0,
    TotalRecuperado     DECIMAL(18,2)   NOT NULL DEFAULT 0,
    UltimaActualizacion DATETIME        NOT NULL DEFAULT GETDATE()
);

-- Insertar el fondo inicial (dato en duro por ahora)
INSERT INTO Fondo (SaldoDisponible, TotalDesembolsado, TotalRecuperado)
VALUES (50000.00, 0.00, 0.00);

-- =============================================
-- ÍNDICES útiles para queries frecuentes
-- =============================================
CREATE INDEX IX_Prestamos_ClienteId ON Prestamos(ClienteId);
CREATE INDEX IX_Prestamos_Estado    ON Prestamos(Estado);
CREATE INDEX IX_Cuotas_PrestamoId   ON Cuotas(PrestamoId);
CREATE INDEX IX_Cuotas_Estado       ON Cuotas(Estado);
CREATE INDEX IX_Pagos_CuotaId       ON Pagos(CuotaId);
CREATE INDEX IX_Clientes_Dni        ON Clientes(Dni);



/*
    select * from Clientes
    select * from Prestamos
    select * from Cuotas
    select * from Pagos
    select * from Fondo 
*/
