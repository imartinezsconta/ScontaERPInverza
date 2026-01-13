Public Class eDocumentos
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdBanco As Integer
    Private _IdCuenta As Integer
    Private _IdDocumento As String
    Private _NoCuenta As String
    Private _IdBancoD As Integer
    Private _IdCuentaD As Integer
    Private _NoCuentaD As String
    Private _Fecha As String
    Private _IdTipoMovimiento As Integer
    Private _Banco As String
    Private _NoDocumento As String
    Private _IdFactura As Integer
    Private _Transaccion As Boolean
    Private _Beneficiario As String
    Private _IdProveedor As String
    Private _Concepto As String
    Private _MontoC As Double
    Private _MontoU As Double
    Private _TC As Double
    Private _TCP As Double
    Private _MontoLetras As String
    Private _Contabilizado As Boolean
    Private _AsientoContable As String
    Private _Conciliado As Boolean
    Private _FechaConciliacion As String
    Private _Anulado As Boolean
    Private _FechaAnulacion As String
    Private _Comentario As String
    Private _Moneda As String
    Private _Encargado As String
    Private _IdEncargado As Integer
    Private _CajaChica As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dEntradas()
        IdEmpresa = 0
        IdBanco = 0
        IdCuenta = 0
        IdDocumento = String.Empty
        NoCuenta = String.Empty
        _IdBancoD = 0
        _IdCuentaD = 0
        _NoCuentaD = String.Empty
        Fecha = String.Empty
        IdTipoMovimiento = 0
        Banco = String.Empty
        NoDocumento = String.Empty
        IdFactura = 0
        Transaccion = False
        Beneficiario = String.Empty
        IdProveedor = String.Empty
        Concepto = String.Empty
        MontoC = 0
        MontoU = 0
        TC = 0
        TCP = 0
        MontoLetras = String.Empty
        Contabilizado = False
        AsientoContable = String.Empty
        Conciliado = False
        FechaConciliacion = String.Empty
        Anulado = False
        FechaAnulacion = String.Empty
        Comentario = String.Empty
        Moneda = String.Empty
        Encargado = String.Empty
        _IdEncargado = 0
        CajaChica = False
        Uc = String.Empty
        Um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdEmpresa As Integer
        Get
            Return _IdEmpresa
        End Get
        Set(value As Integer)
            _IdEmpresa = value
        End Set
    End Property

    Public Property IdBanco As Integer
        Get
            Return _IdBanco
        End Get
        Set(value As Integer)
            _IdBanco = value
        End Set
    End Property

    Public Property IdCuenta As Integer
        Get
            Return _IdCuenta
        End Get
        Set(value As Integer)
            _IdCuenta = value
        End Set
    End Property

    Public Property IdDocumento As String
        Get
            Return _IdDocumento
        End Get
        Set(value As String)
            _IdDocumento = value
        End Set
    End Property

    Public Property NoCuenta As String
        Get
            Return _NoCuenta
        End Get
        Set(value As String)
            _NoCuenta = value
        End Set
    End Property

    Public Property Fecha As String
        Get
            Return _Fecha
        End Get
        Set(value As String)
            _Fecha = value
        End Set
    End Property

    Public Property IdTipoMovimiento As Integer
        Get
            Return _IdTipoMovimiento
        End Get
        Set(value As Integer)
            _IdTipoMovimiento = value
        End Set
    End Property

    Public Property Banco As String
        Get
            Return _Banco
        End Get
        Set(value As String)
            _Banco = value
        End Set
    End Property

    Public Property NoDocumento As String
        Get
            Return _NoDocumento
        End Get
        Set(value As String)
            _NoDocumento = value
        End Set
    End Property

    Public Property Transaccion As Boolean
        Get
            Return _Transaccion
        End Get
        Set(value As Boolean)
            _Transaccion = value
        End Set
    End Property

    Public Property Concepto As String
        Get
            Return _Concepto
        End Get
        Set(value As String)
            _Concepto = value
        End Set
    End Property

    Public Property MontoC As Double
        Get
            Return _MontoC
        End Get
        Set(value As Double)
            _MontoC = value
        End Set
    End Property

    Public Property MontoU As Double
        Get
            Return _MontoU
        End Get
        Set(value As Double)
            _MontoU = value
        End Set
    End Property

    Public Property TC As Double
        Get
            Return _TC
        End Get
        Set(value As Double)
            _TC = value
        End Set
    End Property

    Public Property MontoLetras As String
        Get
            Return _MontoLetras
        End Get
        Set(value As String)
            _MontoLetras = value
        End Set
    End Property

    Public Property Contabilizado As Boolean
        Get
            Return _Contabilizado
        End Get
        Set(value As Boolean)
            _Contabilizado = value
        End Set
    End Property

    Public Property AsientoContable As String
        Get
            Return _AsientoContable
        End Get
        Set(value As String)
            _AsientoContable = value
        End Set
    End Property

    Public Property Conciliado As Boolean
        Get
            Return _Conciliado
        End Get
        Set(value As Boolean)
            _Conciliado = value
        End Set
    End Property

    Public Property FechaConciliacion As String
        Get
            Return _FechaConciliacion
        End Get
        Set(value As String)
            _FechaConciliacion = value
        End Set
    End Property

    Public Property Anulado As Boolean
        Get
            Return _Anulado
        End Get
        Set(value As Boolean)
            _Anulado = value
        End Set
    End Property

    Public Property FechaAnulacion As String
        Get
            Return _FechaAnulacion
        End Get
        Set(value As String)
            _FechaAnulacion = value
        End Set
    End Property

    Public Property Comentario As String
        Get
            Return _Comentario
        End Get
        Set(value As String)
            _Comentario = value
        End Set
    End Property

    Public Property Uc As String
        Get
            Return _uc
        End Get
        Set(value As String)
            _uc = value
        End Set
    End Property

    Public Property Um As String
        Get
            Return _um
        End Get
        Set(value As String)
            _um = value
        End Set
    End Property

    Public Property IdFactura As Integer
        Get
            Return _IdFactura
        End Get
        Set(value As Integer)
            _IdFactura = value
        End Set
    End Property

    Public Property Moneda As String
        Get
            Return _Moneda
        End Get
        Set(value As String)
            _Moneda = value
        End Set
    End Property

    Public Property TCP As Double
        Get
            Return _TCP
        End Get
        Set(value As Double)
            _TCP = value
        End Set
    End Property

    Public Property IdBancoD As Integer
        Get
            Return _IdBancoD
        End Get
        Set(value As Integer)
            _IdBancoD = value
        End Set
    End Property

    Public Property IdCuentaD As Integer
        Get
            Return _IdCuentaD
        End Get
        Set(value As Integer)
            _IdCuentaD = value
        End Set
    End Property

    Public Property NoCuentaD As String
        Get
            Return _NoCuentaD
        End Get
        Set(value As String)
            _NoCuentaD = value
        End Set
    End Property

    Public Property Beneficiario As String
        Get
            Return _Beneficiario
        End Get
        Set(value As String)
            _Beneficiario = value
        End Set
    End Property

    Public Property IdProveedor As String
        Get
            Return _IdProveedor
        End Get
        Set(value As String)
            _IdProveedor = value
        End Set
    End Property

    Public Property IdEncargado As Integer
        Get
            Return _IdEncargado
        End Get
        Set(value As Integer)
            _IdEncargado = value
        End Set
    End Property

    Public Property CajaChica As Boolean
        Get
            Return _CajaChica
        End Get
        Set(value As Boolean)
            _CajaChica = value
        End Set
    End Property

    Public Property Encargado As String
        Get
            Return _Encargado
        End Get
        Set(value As String)
            _Encargado = value
        End Set
    End Property

#End Region
End Class
