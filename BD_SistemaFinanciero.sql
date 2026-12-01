
CREATE DATABASE BDSistemaFinanciero
GO

USE BDSistemaFinanciero
GO

-- =============================================
-- TABLA: Usuarios
-- =============================================
CREATE TABLE Usuarios (
    UsuarioId               INT IDENTITY(1,1),
    UsuarioNombre           VARCHAR(50)         NOT NULL,
    UsuarioEmail            VARCHAR(100)        NOT NULL,
    UsuarioContrasena       VARCHAR(255)        NOT NULL,
    UsuarioRol              VARCHAR(20)         CONSTRAINT UsuariosRolDF DEFAULT 'Analista',
    UsuarioEstaActivo       BIT                 CONSTRAINT UsuariosEstaActivoDF DEFAULT 1,
    UsuarioFechaCreacion    DATETIME            CONSTRAINT UsuariosFechaCreacionDF DEFAULT GETDATE(),

    CONSTRAINT UsuariosPK PRIMARY KEY (UsuarioId),
    CONSTRAINT UsuariosNombreUQ UNIQUE (UsuarioNombre),
    CONSTRAINT UsuariosEmailUQ UNIQUE (UsuarioEmail),
    CONSTRAINT UsuariosRolCK CHECK (UsuarioRol IN ('Analista', 'Admin'))
)
GO


-- =============================================
-- TABLA: Clientes
-- =============================================
CREATE TABLE Clientes (
    ClienteId                   INT IDENTITY(1,1),
    ClienteTipoDocumento        VARCHAR(20)         NOT NULL,
    ClienteNumeroDocumento      VARCHAR(20)         NOT NULL,
    ClienteNombres              VARCHAR(100)        NOT NULL,
    ClienteApellidos            VARCHAR(100)        NOT NULL,
    ClienteFechaNacimiento      DATE                NOT NULL,
    ClienteEstadoCivil          VARCHAR(20)         NOT NULL,
    ClienteDireccion            VARCHAR(255)        NOT NULL,
    ClienteTelefono             VARCHAR(15)         NOT NULL,
    ClienteCorreo               VARCHAR(100)        NOT NULL,
    ClienteCondicionLaboral     VARCHAR(50)         NOT NULL,
    ClienteNivelIngresos        DECIMAL(12, 2)      CONSTRAINT ClientesNivelIngresosDF DEFAULT 0,
    ClienteDatosConyuge         VARCHAR(255)        NULL,
    ClienteReferencias          VARCHAR(500)        NULL,
    ClienteObservaciones        VARCHAR(500)        NULL,
    ClienteEstaActivo           BIT                 CONSTRAINT ClientesEstaActivoDF DEFAULT 1,
    ClienteFechaRegistro        DATETIME            CONSTRAINT ClientesFechaRegistroDF DEFAULT GETDATE(),
    ClienteFechaModificacion    DATETIME            NULL,
    ClienteUsuarioModificacion  INT                 NULL,

    CONSTRAINT ClientesPK PRIMARY KEY (ClienteId),
    CONSTRAINT ClientesNumeroDocumentoUQ UNIQUE (ClienteNumeroDocumento),
    CONSTRAINT ClientesUsuariosFK FOREIGN KEY (ClienteUsuarioModificacion)
        REFERENCES Usuarios(UsuarioId),
    CONSTRAINT ClientesTipoDocumentoCK CHECK (ClienteTipoDocumento IN ('DNI', 'Pasaporte', 'CarnetExtranjeria')),
    CONSTRAINT ClientesNivelIngresosCK CHECK (ClienteNivelIngresos >= 0)
)
GO

CREATE INDEX ClienteNumeroDocumentoIDXa ON Clientes (ClienteNumeroDocumento)
GO


-- =============================================
-- TABLA: Prestamos
-- =============================================
CREATE TABLE Prestamos (
    PrestamoId                  INT IDENTITY(1,1),
    PrestamoClienteId           INT                 NOT NULL,
    PrestamoTipo                INT                 CONSTRAINT PrestamosTipoDF DEFAULT 1,
    PrestamoMonto               DECIMAL(12, 2)      NOT NULL,
    PrestamoPlazoMeses          INT                 NOT NULL,
    PrestamoTea                 DECIMAL(9, 6)       NOT NULL,
    PrestamoModalidadPago       INT                 CONSTRAINT PrestamosModalidadPagoDF DEFAULT 1,
    PrestamoFechaDesembolso     DATE                NOT NULL,
    PrestamoMoneda              INT                 CONSTRAINT PrestamosMonedaDF DEFAULT 1,
    PrestamoSaldoPendiente      DECIMAL(12, 2)      CONSTRAINT PrestamosSaldoPendienteDF DEFAULT 0,
    PrestamoGarantia            VARCHAR(200)        NULL,
    PrestamoObservaciones       VARCHAR(500)        NULL,
    PrestamoDestinoCredito      VARCHAR(500)        NULL,
    PrestamoEstado              INT                 CONSTRAINT PrestamosEstadoDF DEFAULT 1,
    PrestamoFechaRegistro       DATETIME            CONSTRAINT PrestamosFechaRegistroDF DEFAULT GETDATE(),

    CONSTRAINT PrestamosPK PRIMARY KEY (PrestamoId),
    CONSTRAINT PrestamosClientesFK FOREIGN KEY (PrestamoClienteId)
        REFERENCES Clientes(ClienteId) ON DELETE CASCADE,
    CONSTRAINT PrestamosTipoCK CHECK (PrestamoTipo IN (1, 2, 3, 4)),
    CONSTRAINT PrestamosModalidadPagoCK CHECK (PrestamoModalidadPago IN (1)),
    CONSTRAINT PrestamosMonedaCK CHECK (PrestamoMoneda IN (1, 2)),
    CONSTRAINT PrestamosEstadoCK CHECK (PrestamoEstado IN (1, 2, 3, 4)),
    CONSTRAINT PrestamosMontoCK CHECK (PrestamoMonto > 0),
    CONSTRAINT PrestamosPlazoMesesCK CHECK (PrestamoPlazoMeses > 0),
    CONSTRAINT PrestamosTeaCK CHECK (PrestamoTea > 0 AND PrestamoTea < 1)
)
GO

CREATE INDEX PrestamoClienteIdIDXa ON Prestamos (PrestamoClienteId)
GO

CREATE INDEX PrestamoEstadoIDXa ON Prestamos (PrestamoEstado)
GO


-- =============================================
-- TABLA: CuotasPrestamo
-- =============================================
CREATE TABLE CuotasPrestamo (
    CuotaPrestamoId                 INT IDENTITY(1,1),
    CuotaPrestamoPrestamoId         INT                 NOT NULL,
    CuotaPrestamoNumero             INT                 NOT NULL,
    CuotaPrestamoFechaVencimiento   DATE                NOT NULL,
    CuotaPrestamoSaldoAnterior      DECIMAL(12, 2)      CONSTRAINT CuotasPrestamoSaldoAnteriorDF DEFAULT 0,
    CuotaPrestamoInteres            DECIMAL(12, 2)      CONSTRAINT CuotasPrestamoInteresDF DEFAULT 0,
    CuotaPrestamoAmortizacion       DECIMAL(12, 2)      CONSTRAINT CuotasPrestamoAmortizacionDF DEFAULT 0,
    CuotaPrestamoCuota              DECIMAL(12, 2)      CONSTRAINT CuotasPrestamoCuotaDF DEFAULT 0,
    CuotaPrestamoSaldoPendiente     DECIMAL(12, 2)      CONSTRAINT CuotasPrestamoSaldoPendienteDF DEFAULT 0,

    CONSTRAINT CuotasPrestamoPK PRIMARY KEY (CuotaPrestamoId),
    CONSTRAINT CuotasPrestamoPrestamosFK FOREIGN KEY (CuotaPrestamoPrestamoId)
        REFERENCES Prestamos(PrestamoId) ON DELETE CASCADE,
    CONSTRAINT CuotasPrestamoNumeroCK CHECK (CuotaPrestamoNumero > 0),
    CONSTRAINT CuotasPrestamoSaldoAnteriorCK CHECK (CuotaPrestamoSaldoAnterior >= 0),
    CONSTRAINT CuotasPrestamoInteresCK CHECK (CuotaPrestamoInteres >= 0),
    CONSTRAINT CuotasPrestamoAmortizacionCK CHECK (CuotaPrestamoAmortizacion >= 0),
    CONSTRAINT CuotasPrestamoCuotaCK CHECK (CuotaPrestamoCuota > 0),
    CONSTRAINT CuotasPrestamoSaldoPendienteCK CHECK (CuotaPrestamoSaldoPendiente >= 0)
)
GO

CREATE INDEX CuotaPrestamoPrestamoIdIDXa ON CuotasPrestamo (CuotaPrestamoPrestamoId)
GO

CREATE INDEX CuotaPrestamoFechaVencimientoIDXa ON CuotasPrestamo (CuotaPrestamoFechaVencimiento)
GO

CREATE UNIQUE INDEX CuotasPrestamoPrestamoNumeroUQ
    ON CuotasPrestamo (CuotaPrestamoPrestamoId, CuotaPrestamoNumero)
GO



-- =============================================
-- PROCEDIMIENTOS ALMACENADOS - MÓDULO CLIENTES
-- =============================================

/************************************************
Lista todos los clientes activos del sistema.
************************************************/
CREATE OR ALTER PROCEDURE spClientesListar
AS
BEGIN
    SET NOCOUNT ON

    SELECT
        c.ClienteId,
        c.ClienteTipoDocumento,
        c.ClienteNumeroDocumento,
        c.ClienteNombres,
        c.ClienteApellidos,
        c.ClienteFechaNacimiento,
        DATEDIFF(YEAR, c.ClienteFechaNacimiento, GETDATE())
            - CASE
                WHEN DATEADD(YEAR, DATEDIFF(YEAR, c.ClienteFechaNacimiento, GETDATE()), c.ClienteFechaNacimiento) > GETDATE()
                THEN 1 ELSE 0
              END AS ClienteEdad,
        c.ClienteEstadoCivil,
        c.ClienteDireccion,
        c.ClienteTelefono,
        c.ClienteCorreo,
        c.ClienteCondicionLaboral,
        c.ClienteNivelIngresos,
        c.ClienteDatosConyuge,
        c.ClienteReferencias,
        c.ClienteObservaciones,
        c.ClienteEstaActivo,
        c.ClienteFechaRegistro,
        c.ClienteFechaModificacion,
        c.ClienteUsuarioModificacion
    FROM Clientes AS c
    WHERE c.ClienteEstaActivo = 1

    SET NOCOUNT OFF
END
GO


/************************************************
Registra un nuevo cliente en el sistema.
************************************************/
CREATE OR ALTER PROCEDURE spClientesGuardar
    @ClienteTipoDocumento      VARCHAR(20),
    @ClienteNumeroDocumento    VARCHAR(20),
    @ClienteNombres            VARCHAR(100),
    @ClienteApellidos          VARCHAR(100),
    @ClienteFechaNacimiento    DATE,
    @ClienteEstadoCivil        VARCHAR(20),
    @ClienteDireccion          VARCHAR(255),
    @ClienteTelefono           VARCHAR(15),
    @ClienteCorreo             VARCHAR(100),
    @ClienteCondicionLaboral   VARCHAR(50),
    @ClienteNivelIngresos      DECIMAL(12, 2)  = 0,
    @ClienteDatosConyuge       VARCHAR(255),
    @ClienteReferencias        VARCHAR(500),
    @ClienteObservaciones      VARCHAR(500),
    @ClienteId                 INT             OUTPUT
AS
BEGIN
    SET NOCOUNT ON
    SET XACT_ABORT ON

    BEGIN TRY
        BEGIN TRANSACTION

        IF @ClienteTipoDocumento NOT IN ('DNI', 'Pasaporte', 'CarnetExtranjeria')
        BEGIN
            RAISERROR('Tipo de documento no válido. Debe ser DNI, Pasaporte o CarnetExtranjeria', 16, 1)
            RETURN
        END

        IF @ClienteNombres IS NULL OR @ClienteNombres = '' OR
           @ClienteApellidos IS NULL OR @ClienteApellidos = '' OR
           @ClienteFechaNacimiento IS NULL OR
           @ClienteEstadoCivil IS NULL OR @ClienteEstadoCivil = '' OR
           @ClienteDireccion IS NULL OR @ClienteDireccion = '' OR
           @ClienteTelefono IS NULL OR @ClienteTelefono = '' OR
           @ClienteCorreo IS NULL OR @ClienteCorreo = '' OR
           @ClienteCondicionLaboral IS NULL OR @ClienteCondicionLaboral = '' OR
           @ClienteNivelIngresos <= 0
        BEGIN
            RAISERROR('Todos los campos obligatorios deben estar completos', 16, 1)
            RETURN
        END

        IF EXISTS (SELECT 1 FROM Clientes WHERE ClienteNumeroDocumento = @ClienteNumeroDocumento)
        BEGIN
            RAISERROR('Ya existe un cliente con ese número de documento', 16, 1)
            RETURN
        END

        INSERT INTO Clientes (
            ClienteTipoDocumento, ClienteNumeroDocumento, ClienteNombres, ClienteApellidos,
            ClienteFechaNacimiento, ClienteEstadoCivil, ClienteDireccion, ClienteTelefono,
            ClienteCorreo, ClienteCondicionLaboral, ClienteNivelIngresos,
            ClienteDatosConyuge, ClienteReferencias, ClienteObservaciones,
            ClienteEstaActivo, ClienteFechaRegistro
        )
        VALUES (
            @ClienteTipoDocumento, @ClienteNumeroDocumento, @ClienteNombres, @ClienteApellidos,
            @ClienteFechaNacimiento, @ClienteEstadoCivil, @ClienteDireccion, @ClienteTelefono,
            @ClienteCorreo, @ClienteCondicionLaboral, @ClienteNivelIngresos,
            @ClienteDatosConyuge, @ClienteReferencias, @ClienteObservaciones,
            1, GETDATE()
        )

        SET @ClienteId = SCOPE_IDENTITY()

        COMMIT TRANSACTION
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION

        DECLARE @vErrorMessage NVARCHAR(4000) = ERROR_MESSAGE()
        RAISERROR('Error al registrar cliente - %s', 16, 1, @vErrorMessage)
    END CATCH

    SET NOCOUNT OFF
END
GO


/************************************************
Validar si un número de documento ya existe en el sistema.
************************************************/
CREATE OR ALTER PROCEDURE spClientesValidarDocumento
    @ClienteNumeroDocumento VARCHAR(20),
    @ClienteIdExcluir       INT         = NULL,
    @Existe                 BIT         OUTPUT
AS
BEGIN
    SET NOCOUNT ON

    IF @ClienteIdExcluir IS NULL
    BEGIN
        IF EXISTS (SELECT 1 FROM Clientes WHERE ClienteNumeroDocumento = @ClienteNumeroDocumento)
            SET @Existe = 1
        ELSE
            SET @Existe = 0
    END
    ELSE
    BEGIN
        IF EXISTS (SELECT 1 FROM Clientes
                   WHERE ClienteNumeroDocumento = @ClienteNumeroDocumento
                     AND ClienteId != @ClienteIdExcluir)
            SET @Existe = 1
        ELSE
            SET @Existe = 0
    END

    SET NOCOUNT OFF
END
GO


/************************************************
Modificar los datos de un cliente existente.
************************************************/
CREATE OR ALTER PROCEDURE spClientesModificar
    @ClienteId                   INT,
    @ClienteTipoDocumento        VARCHAR(20),
    @ClienteNumeroDocumento      VARCHAR(20),
    @ClienteNombres              VARCHAR(100),
    @ClienteApellidos            VARCHAR(100),
    @ClienteFechaNacimiento      DATE,
    @ClienteEstadoCivil          VARCHAR(20),
    @ClienteDireccion            VARCHAR(255),
    @ClienteTelefono             VARCHAR(15),
    @ClienteCorreo               VARCHAR(100),
    @ClienteCondicionLaboral     VARCHAR(50),
    @ClienteNivelIngresos        DECIMAL(12, 2)  = 0,
    @ClienteDatosConyuge         VARCHAR(255),
    @ClienteReferencias          VARCHAR(500),
    @ClienteObservaciones        VARCHAR(500),
    @ClienteUsuarioModificacion  INT
AS
BEGIN
    SET NOCOUNT ON
    SET XACT_ABORT ON

    BEGIN TRY
        BEGIN TRANSACTION

        IF NOT EXISTS (SELECT 1 FROM Clientes WHERE ClienteId = @ClienteId)
        BEGIN
            RAISERROR('El cliente no existe en el sistema', 16, 1)
            RETURN
        END

        IF @ClienteNombres IS NULL OR @ClienteNombres = '' OR
           @ClienteApellidos IS NULL OR @ClienteApellidos = '' OR
           @ClienteFechaNacimiento IS NULL OR
           @ClienteEstadoCivil IS NULL OR @ClienteEstadoCivil = '' OR
           @ClienteDireccion IS NULL OR @ClienteDireccion = '' OR
           @ClienteTelefono IS NULL OR @ClienteTelefono = '' OR
           @ClienteCorreo IS NULL OR @ClienteCorreo = '' OR
           @ClienteCondicionLaboral IS NULL OR @ClienteCondicionLaboral = '' OR
           @ClienteNivelIngresos <= 0
        BEGIN
            RAISERROR('Todos los campos obligatorios deben estar completos', 16, 1)
            RETURN
        END

        IF EXISTS (SELECT 1 FROM Clientes
                   WHERE ClienteNumeroDocumento = @ClienteNumeroDocumento
                     AND ClienteId != @ClienteId)
        BEGIN
            RAISERROR('Ya existe otro cliente con ese número de documento', 16, 1)
            RETURN
        END

        UPDATE Clientes SET
            ClienteTipoDocumento        = @ClienteTipoDocumento,
            ClienteNumeroDocumento      = @ClienteNumeroDocumento,
            ClienteNombres              = @ClienteNombres,
            ClienteApellidos            = @ClienteApellidos,
            ClienteFechaNacimiento      = @ClienteFechaNacimiento,
            ClienteEstadoCivil          = @ClienteEstadoCivil,
            ClienteDireccion            = @ClienteDireccion,
            ClienteTelefono             = @ClienteTelefono,
            ClienteCorreo               = @ClienteCorreo,
            ClienteCondicionLaboral     = @ClienteCondicionLaboral,
            ClienteNivelIngresos        = @ClienteNivelIngresos,
            ClienteDatosConyuge         = @ClienteDatosConyuge,
            ClienteReferencias          = @ClienteReferencias,
            ClienteObservaciones        = @ClienteObservaciones,
            ClienteFechaModificacion    = GETDATE(),
            ClienteUsuarioModificacion  = @ClienteUsuarioModificacion
        WHERE ClienteId = @ClienteId

        COMMIT TRANSACTION
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION

        DECLARE @vErrorMessage NVARCHAR(4000) = ERROR_MESSAGE()
        RAISERROR('Error al modificar cliente - %s', 16, 1, @vErrorMessage)
    END CATCH

    SET NOCOUNT OFF
END
GO


/************************************************
Obtiener un cliente por su ID.
************************************************/
CREATE OR ALTER PROCEDURE spClientesConsultar
    @ClienteId INT
AS
BEGIN
    SET NOCOUNT ON

    SELECT
        c.ClienteId,
        c.ClienteTipoDocumento,
        c.ClienteNumeroDocumento,
        c.ClienteNombres,
        c.ClienteApellidos,
        c.ClienteFechaNacimiento,
        c.ClienteEstadoCivil,
        c.ClienteDireccion,
        c.ClienteTelefono,
        c.ClienteCorreo,
        c.ClienteCondicionLaboral,
        c.ClienteNivelIngresos,
        c.ClienteDatosConyuge,
        c.ClienteReferencias,
        c.ClienteObservaciones,
        c.ClienteEstaActivo,
        c.ClienteFechaRegistro,
        c.ClienteFechaModificacion,
        c.ClienteUsuarioModificacion
    FROM Clientes AS c
    WHERE c.ClienteId = @ClienteId

    SET NOCOUNT OFF
END
GO


/************************************************
Obtiene un cliente por su número de documento.
************************************************/
CREATE OR ALTER PROCEDURE spClientesConsultarPorDocumento
    @ClienteNumeroDocumento VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON

    SELECT
        c.ClienteId,
        c.ClienteTipoDocumento,
        c.ClienteNumeroDocumento,
        c.ClienteNombres,
        c.ClienteApellidos,
        c.ClienteFechaNacimiento,
        c.ClienteEstadoCivil,
        c.ClienteDireccion,
        c.ClienteTelefono,
        c.ClienteCorreo,
        c.ClienteCondicionLaboral,
        c.ClienteNivelIngresos,
        c.ClienteDatosConyuge,
        c.ClienteReferencias,
        c.ClienteObservaciones,
        c.ClienteEstaActivo,
        c.ClienteFechaRegistro,
        c.ClienteFechaModificacion,
        c.ClienteUsuarioModificacion
    FROM Clientes AS c
    WHERE c.ClienteNumeroDocumento = @ClienteNumeroDocumento

    SET NOCOUNT OFF
END
GO


/************************************************
Verifica si un cliente tiene préstamos activos.
************************************************/
CREATE OR ALTER PROCEDURE spClientesTienePrestamosActivos
    @ClienteId      INT,
    @TienePrestamos BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON

    IF EXISTS (
        SELECT 1 FROM Prestamos
        WHERE PrestamoClienteId = @ClienteId
          AND PrestamoEstado = 1
    )
        SET @TienePrestamos = 1
    ELSE
        SET @TienePrestamos = 0

    SET NOCOUNT OFF
END
GO


/************************************************
Desactiva lógicamente un cliente del sistema.
************************************************/
CREATE OR ALTER PROCEDURE spClientesDesactivar
    @ClienteId                   INT,
    @ClienteUsuarioModificacion  INT,
    @Exito                       BIT OUTPUT,
    @Mensaje                     VARCHAR(255) OUTPUT
AS
BEGIN
    SET NOCOUNT ON
    SET XACT_ABORT ON

    BEGIN TRY
        BEGIN TRANSACTION

        IF NOT EXISTS (SELECT 1 FROM Clientes WHERE ClienteId = @ClienteId)
        BEGIN
            SET @Exito = 0
            SET @Mensaje = 'Cliente no encontrado'
            RETURN
        END

        IF EXISTS (
            SELECT 1 FROM Prestamos
            WHERE PrestamoClienteId = @ClienteId
              AND PrestamoEstado = 1
        )
        BEGIN
            SET @Exito = 0
            SET @Mensaje = 'No se puede desactivar: el cliente tiene préstamos activos'
            RETURN
        END

        UPDATE Clientes SET
            ClienteEstaActivo = 0,
            ClienteFechaModificacion = GETDATE(),
            ClienteUsuarioModificacion = @ClienteUsuarioModificacion
        WHERE ClienteId = @ClienteId

        SET @Exito = 1
        SET @Mensaje = 'Cliente desactivado correctamente'

        COMMIT TRANSACTION
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION

        SET @Exito = 0
        SET @Mensaje = 'Error al desactivar cliente: ' + ERROR_MESSAGE()
    END CATCH

    SET NOCOUNT OFF
END
GO


-- =============================================
-- PROCEDIMIENTOS ALMACENADOS - MÓDULO PRÉSTAMOS
-- =============================================

/************************************************
Registra un nuevo préstamo financiero aplicando las reglas de negocio.
************************************************/
CREATE OR ALTER PROCEDURE spPrestamosGuardar
    @PrestamoClienteId          INT,
    @PrestamoTipo               INT             = 1,
    @PrestamoMonto              DECIMAL(12, 2)  = 0,
    @PrestamoPlazoMeses         INT             = 0,
    @PrestamoTea                DECIMAL(9, 6)   = 0,
    @PrestamoModalidadPago      INT             = 1,
    @PrestamoFechaDesembolso    DATE,
    @PrestamoMoneda             INT             = 1,
    @PrestamoGarantia           VARCHAR(200),
    @PrestamoObservaciones      VARCHAR(500),
    @PrestamoDestinoCredito     VARCHAR(500),
    @PrestamoId                 INT             OUTPUT
AS
BEGIN
    SET NOCOUNT ON
    SET XACT_ABORT ON

    BEGIN TRY
        BEGIN TRANSACTION

        IF NOT EXISTS (SELECT 1 FROM Clientes
                       WHERE ClienteId = @PrestamoClienteId
                         AND ClienteEstaActivo = 1)
        BEGIN
            RAISERROR('El cliente no existe o no está activo', 16, 1)
            RETURN
        END

        IF EXISTS (SELECT 1 FROM Prestamos
                   WHERE PrestamoClienteId = @PrestamoClienteId
                     AND PrestamoEstado IN (3, 4))
        BEGIN
            RAISERROR('El cliente tiene préstamos en morosidad o incumplimiento', 16, 1)
            RETURN
        END

        IF @PrestamoMonto <= 0 OR @PrestamoPlazoMeses <= 0
           OR @PrestamoTea <= 0 OR @PrestamoFechaDesembolso IS NULL
        BEGIN
            RAISERROR('Todos los campos obligatorios deben estar completos', 16, 1)
            RETURN
        END

        DECLARE @vMontoMin DECIMAL(12,2) = 500
        DECLARE @vMontoMax DECIMAL(12,2) = 500000
        IF @PrestamoMonto < @vMontoMin OR @PrestamoMonto > @vMontoMax
        BEGIN
            RAISERROR('El monto está fuera de los límites permitidos', 16, 1)
            RETURN
        END

        IF @PrestamoTipo = 1 AND (@PrestamoPlazoMeses NOT BETWEEN 6 AND 60
                                   OR @PrestamoTea NOT BETWEEN 0.10 AND 0.80)
        BEGIN
            RAISERROR('Plazo o TEA inválidos para préstamo personal', 16, 1)
            RETURN
        END
        IF @PrestamoTipo = 2 AND (@PrestamoPlazoMeses NOT BETWEEN 12 AND 72
                                   OR @PrestamoTea NOT BETWEEN 0.08 AND 0.60)
        BEGIN
            RAISERROR('Plazo o TEA inválidos para préstamo vehicular', 16, 1)
            RETURN
        END
        IF @PrestamoTipo = 3 AND (@PrestamoPlazoMeses NOT BETWEEN 60 AND 240
                                   OR @PrestamoTea NOT BETWEEN 0.06 AND 0.30)
        BEGIN
            RAISERROR('Plazo o TEA inválidos para préstamo hipotecario', 16, 1)
            RETURN
        END
                IF @PrestamoTipo = 4 AND (@PrestamoPlazoMeses NOT BETWEEN 3 AND 48
                                   OR @PrestamoTea < 0.15 OR @PrestamoTea >= 1.00)
        BEGIN
            RAISERROR('Plazo o TEA inválidos para microempresa', 16, 1)
            RETURN
        END

        INSERT INTO Prestamos (
            PrestamoClienteId, PrestamoTipo, PrestamoMonto, PrestamoPlazoMeses,
            PrestamoTea, PrestamoModalidadPago, PrestamoFechaDesembolso, PrestamoMoneda,
            PrestamoSaldoPendiente, PrestamoGarantia, PrestamoObservaciones,
            PrestamoDestinoCredito, PrestamoEstado, PrestamoFechaRegistro
        )
        VALUES (
            @PrestamoClienteId, @PrestamoTipo, @PrestamoMonto, @PrestamoPlazoMeses,
            @PrestamoTea, @PrestamoModalidadPago, @PrestamoFechaDesembolso, @PrestamoMoneda,
            @PrestamoMonto, @PrestamoGarantia, @PrestamoObservaciones,
            @PrestamoDestinoCredito, 1, GETDATE()
        )

        SET @PrestamoId = SCOPE_IDENTITY()

        COMMIT TRANSACTION
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION

        DECLARE @vErrorMessage NVARCHAR(4000) = ERROR_MESSAGE()
        RAISERROR('Error al registrar préstamo - %s', 16, 1, @vErrorMessage)
    END CATCH

    SET NOCOUNT OFF
END
GO


/************************************************
Consulta un préstamo por su ID.
************************************************/
CREATE OR ALTER PROCEDURE spPrestamosConsultar
    @PrestamoId INT
AS
BEGIN
    SET NOCOUNT ON

    SELECT
        p.PrestamoId,
        p.PrestamoClienteId,
        p.PrestamoTipo,
        p.PrestamoMonto,
        p.PrestamoPlazoMeses,
        p.PrestamoTea,
        p.PrestamoModalidadPago,
        p.PrestamoFechaDesembolso,
        p.PrestamoMoneda,
        p.PrestamoSaldoPendiente,
        p.PrestamoGarantia,
        p.PrestamoObservaciones,
        p.PrestamoDestinoCredito,
        p.PrestamoEstado,
        p.PrestamoFechaRegistro
    FROM Prestamos AS p
    WHERE p.PrestamoId = @PrestamoId

    SET NOCOUNT OFF
END
GO


/************************************************
Consulta los préstamos de un cliente.
************************************************/
CREATE OR ALTER PROCEDURE spPrestamosConsultarPorCliente
    @PrestamoClienteId INT
AS
BEGIN
    SET NOCOUNT ON

    SELECT
        p.PrestamoId,
        p.PrestamoClienteId,
        p.PrestamoTipo,
        p.PrestamoMonto,
        p.PrestamoPlazoMeses,
        p.PrestamoTea,
        p.PrestamoModalidadPago,
        p.PrestamoFechaDesembolso,
        p.PrestamoMoneda,
        p.PrestamoSaldoPendiente,
        p.PrestamoGarantia,
        p.PrestamoObservaciones,
        p.PrestamoDestinoCredito,
        p.PrestamoEstado,
        p.PrestamoFechaRegistro
    FROM Prestamos AS p
    WHERE p.PrestamoClienteId = @PrestamoClienteId

    SET NOCOUNT OFF
END
GO


/************************************************
Verifica si un cliente tiene préstamos en morosidad o incumplimiento.
************************************************/
CREATE OR ALTER PROCEDURE spPrestamosClienteTieneMorosos
    @PrestamoClienteId  INT,
    @TieneMorosos       BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON

    IF EXISTS (
        SELECT 1 FROM Prestamos
        WHERE PrestamoClienteId = @PrestamoClienteId
          AND PrestamoEstado IN (3, 4)
    )
        SET @TieneMorosos = 1
    ELSE
        SET @TieneMorosos = 0

    SET NOCOUNT OFF
END
GO


-- =============================================
-- PROCEDIMIENTOS ALMACENADOS - MÓDULO CRONOGRAMA
-- =============================================

/************************************************
Guarda una cuota del cronograma de pagos.
************************************************/
CREATE OR ALTER PROCEDURE spCronogramasGuardar
    @CuotaPrestamoPrestamoId        INT,
    @CuotaPrestamoNumero            INT             = 0,
    @CuotaPrestamoFechaVencimiento  DATE,
    @CuotaPrestamoSaldoAnterior     DECIMAL(12, 2)  = 0,
    @CuotaPrestamoInteres           DECIMAL(12, 2)  = 0,
    @CuotaPrestamoAmortizacion      DECIMAL(12, 2)  = 0,
    @CuotaPrestamoCuota             DECIMAL(12, 2)  = 0,
    @CuotaPrestamoSaldoPendiente    DECIMAL(12, 2)  = 0
AS
BEGIN
    SET NOCOUNT ON
    SET XACT_ABORT ON

    BEGIN TRY
        BEGIN TRANSACTION

        IF NOT EXISTS (SELECT 1 FROM Prestamos
                       WHERE PrestamoId = @CuotaPrestamoPrestamoId
                         AND PrestamoEstado = 1)
        BEGIN
            RAISERROR('El préstamo no existe o no está vigente', 16, 1)
            RETURN
        END

        INSERT INTO CuotasPrestamo (
            CuotaPrestamoPrestamoId, CuotaPrestamoNumero, CuotaPrestamoFechaVencimiento,
            CuotaPrestamoSaldoAnterior, CuotaPrestamoInteres, CuotaPrestamoAmortizacion,
            CuotaPrestamoCuota, CuotaPrestamoSaldoPendiente
        )
        VALUES (
            @CuotaPrestamoPrestamoId, @CuotaPrestamoNumero, @CuotaPrestamoFechaVencimiento,
            @CuotaPrestamoSaldoAnterior, @CuotaPrestamoInteres, @CuotaPrestamoAmortizacion,
            @CuotaPrestamoCuota, @CuotaPrestamoSaldoPendiente
        )

        COMMIT TRANSACTION
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION

        DECLARE @vErrorMessage NVARCHAR(4000) = ERROR_MESSAGE()
        RAISERROR('Error al guardar cuota - %s', 16, 1, @vErrorMessage)
    END CATCH

    SET NOCOUNT OFF
END
GO


/************************************************
Elimina las cuotas existentes de un préstamo antes de regenerar el cronograma.
************************************************/
CREATE OR ALTER PROCEDURE spCronogramasEliminarPorPrestamo
    @CuotaPrestamoPrestamoId INT
AS
BEGIN
    SET NOCOUNT ON
    SET XACT_ABORT ON

    DELETE FROM CuotasPrestamo
    WHERE CuotaPrestamoPrestamoId = @CuotaPrestamoPrestamoId

    SET NOCOUNT OFF
END
GO


/************************************************
Consulta el cronograma de pagos de un préstamo.
************************************************/
CREATE OR ALTER PROCEDURE spCronogramasConsultarPorPrestamo
    @CuotaPrestamoPrestamoId INT
AS
BEGIN
    SET NOCOUNT ON

    SELECT
        cp.CuotaPrestamoId,
        cp.CuotaPrestamoPrestamoId,
        cp.CuotaPrestamoNumero,
        cp.CuotaPrestamoFechaVencimiento,
        cp.CuotaPrestamoSaldoAnterior,
        cp.CuotaPrestamoInteres,
        cp.CuotaPrestamoAmortizacion,
        cp.CuotaPrestamoCuota,
        cp.CuotaPrestamoSaldoPendiente
    FROM CuotasPrestamo AS cp
    WHERE cp.CuotaPrestamoPrestamoId = @CuotaPrestamoPrestamoId

    SET NOCOUNT OFF
END
GO


-- =============================================
-- DATOS DE PRUEBA
-- =============================================

INSERT INTO Usuarios (UsuarioNombre, UsuarioEmail, UsuarioContrasena, UsuarioRol)
VALUES
    ('admin',     'admin@financiero.com',     'admin123',    'Admin'),
    ('analista1', 'analista1@financiero.com', 'analista123', 'Analista'),
    ('analista2', 'analista2@financiero.com', 'analista123', 'Analista')
GO

SELECT * FROM Usuarios
GO

SELECT * FROM Clientes
GO

SELECT * FROM Prestamos
GO

SELECT * FROM CuotasPrestamo
GO



USE BDSistemaFinanciero
GO

-- Insertar 20 clientes de prueba
INSERT INTO Clientes (
    ClienteTipoDocumento, 
    ClienteNumeroDocumento, 
    ClienteNombres, 
    ClienteApellidos, 
    ClienteFechaNacimiento, 
    ClienteEstadoCivil, 
    ClienteDireccion, 
    ClienteTelefono, 
    ClienteCorreo, 
    ClienteCondicionLaboral, 
    ClienteNivelIngresos
)
VALUES 
('DNI', '10000001', 'Juan Carlos', 'Pérez Gómez', '1985-05-15', 'Casado', 'Av. Arequipa 1234, Lima', '987654321', 'juan.perez@email.com', 'Dependiente', 3500.00),
('DNI', '10000002', 'María Elena', 'Rodríguez Silva', '1990-08-22', 'Soltera', 'Calle Las Flores 456, Miraflores', '912345678', 'maria.rodriguez@email.com', 'Dependiente', 4200.50),
('DNI', '10000003', 'Carlos Alberto', 'López Mendoza', '1982-11-10', 'Divorciado', 'Jr. Puno 789, Cercado de Lima', '998877665', 'carlos.lopez@email.com', 'Independiente', 6000.00),
('DNI', '10000004', 'Ana Lucía', 'Torres Vásquez', '1995-02-14', 'Soltera', 'Av. Brasil 234, Jesús María', '955443322', 'ana.torres@email.com', 'Dependiente', 2800.00),
('DNI', '10000005', 'Luis Fernando', 'García Ramos', '1978-07-30', 'Casado', 'Calle Los Pinos 567, San Isidro', '944332211', 'luis.garcia@email.com', 'Independiente', 8500.00),
('DNI', '10000006', 'Carmen Rosa', 'Fernández Castro', '1988-12-05', 'Casada', 'Av. La Marina 890, San Miguel', '933221100', 'carmen.fernandez@email.com', 'Dependiente', 3100.00),
('Pasaporte', 'A1234567', 'Jorge Luis', 'Borges Acevedo', '1975-03-18', 'Viudo', 'Jr. de la Unión 111, Lima', '922110099', 'jorge.borges@email.com', 'Independiente', 12000.00),
('DNI', '10000008', 'Rosa María', 'Chávez Quispe', '1992-09-25', 'Soltera', 'Av. Universitaria 2345, Los Olivos', '911009988', 'rosa.chavez@email.com', 'Dependiente', 2500.00),
('DNI', '10000009', 'Miguel Ángel', 'Sánchez Flores', '1980-01-12', 'Casado', 'Calle Real 456, Callao', '900998877', 'miguel.sanchez@email.com', 'Dependiente', 4800.00),
('CarnetExtranjeria', 'CE987654', 'Sofía', 'Martínez López', '1998-06-08', 'Soltera', 'Av. Javier Prado 123, San Borja', '999888777', 'sofia.martinez@email.com', 'Dependiente', 5500.00),
('DNI', '10000011', 'Pedro Pablo', 'Ramírez Díaz', '1983-04-20', 'Casado', 'Jr. Huallaga 789, Lima', '988777666', 'pedro.ramirez@email.com', 'Independiente', 7000.00),
('DNI', '10000012', 'Lucía', 'Herrera Rojas', '1991-10-15', 'Soltera', 'Av. Aviación 321, Surco', '977666555', 'lucia.herrera@email.com', 'Dependiente', 3900.00),
('DNI', '10000013', 'Javier', 'Ortega Medina', '1979-08-03', 'Divorciado', 'Calle Cantuarias 654, Miraflores', '966555444', 'javier.ortega@email.com', 'Dependiente', 6500.00),
('DNI', '10000014', 'Patricia', 'Vargas León', '1987-11-28', 'Casada', 'Av. Colonial 987, Callao', '955444333', 'patricia.vargas@email.com', 'Independiente', 4100.00),
('DNI', '10000015', 'Diego', 'Castro Paredes', '1994-03-02', 'Soltero', 'Jr. Lampa 159, Lima', '944333222', 'diego.castro@email.com', 'Dependiente', 3200.00),
('DNI', '10000016', 'Valeria', 'Ríos Campos', '1996-07-19', 'Soltera', 'Av. Benavides 753, Surco', '933222111', 'valeria.rios@email.com', 'Dependiente', 3600.00),
('DNI', '10000017', 'Andrés', 'Guzmán Salazar', '1981-05-09', 'Casado', 'Calle Schell 852, Miraflores', '922111000', 'andres.guzman@email.com', 'Independiente', 9500.00),
('DNI', '10000018', 'Gabriela', 'Morales Rivas', '1989-12-25', 'Soltera', 'Av. Grau 456, Barranco', '911000999', 'gabriela.morales@email.com', 'Dependiente', 4700.00),
('DNI', '10000019', 'Fernando', 'Aguilar Peña', '1977-02-11', 'Casado', 'Jr. Azángaro 369, Lima', '900999888', 'fernando.aguilar@email.com', 'Independiente', 11000.00),
('DNI', '10000020', 'Daniela', 'Ponce Alvarado', '1993-09-14', 'Soltera', 'Av. San Felipe 258, Jesús María', '999888111', 'daniela.ponce@email.com', 'Dependiente', 3000.00);
GO

-- Verificar la inserción
SELECT * FROM Clientes;
GO

select * from Prestamos
