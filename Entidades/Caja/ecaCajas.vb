Public Class ecaCajas

#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdCaja As Integer
    Private _FechaApertura As Date
    Private _IdEmpleado As Integer
    Private _TCVenta As Double
    Private _TCCompra As Double
    Private _Usuario As String
    Private _Moneda As String
    Private _TipoCaja As String
    Private _CuentaContable As String
    Private _IdPuntoVenta As Integer
    Private _SICordobas As Double
    Private _SIDolares As Double
    Private _INCordobas As Double
    Private _INDolares As Double
    Private _SACordobas As Double
    Private _SADolares As Double
    Private _FechaCierre As Date
    Private _DICordobas As Double
    Private _DIDolares As Double
    Private _SRCordobas As Double
    Private _SRDolares As Double
    Private _Cerrada As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dcaCajas()
        IdEmpresa = 0
        IdCaja = 0
        FechaApertura = Now
        IdEmpleado = 0
        _TCVenta = 0
        TCCompra = 0
        Usuario = String.Empty
        Moneda = String.Empty
        TipoCaja = String.Empty
        CuentaContable = String.Empty
        IdPuntoVenta = 0
        SICordobas = 0
        SIDolares = 0
        INCordobas = 0
        INDolares = 0
        SACordobas = 0
        SADolares = 0
        FechaCierre = Now
        DICordobas = 0
        DIDolares = 0
        SRCordobas = 0
        SRDolares = 0
        Cerrada = False
        Uc = String.Empty
        Um = String.Empty
    End Sub

#End Region

#Region "Encapsulamiento"
    Public Property IdCaja As Integer
        Get
            Return _IdCaja
        End Get
        Set(value As Integer)
            _IdCaja = value
        End Set
    End Property

    Public Property FechaApertura As Date
        Get
            Return _FechaApertura
        End Get
        Set(value As Date)
            _FechaApertura = value
        End Set
    End Property

    Public Property Usuario As String
        Get
            Return _Usuario
        End Get
        Set(value As String)
            _Usuario = value
        End Set
    End Property

    Public Property SICordobas As Double
        Get
            Return _SICordobas
        End Get
        Set(value As Double)
            _SICordobas = value
        End Set
    End Property

    Public Property SIDolares As Double
        Get
            Return _SIDolares
        End Get
        Set(value As Double)
            _SIDolares = value
        End Set
    End Property

    Public Property INCordobas As Double
        Get
            Return _INCordobas
        End Get
        Set(value As Double)
            _INCordobas = value
        End Set
    End Property

    Public Property INDolares As Double
        Get
            Return _INDolares
        End Get
        Set(value As Double)
            _INDolares = value
        End Set
    End Property

    Public Property SACordobas As Double
        Get
            Return _SACordobas
        End Get
        Set(value As Double)
            _SACordobas = value
        End Set
    End Property

    Public Property SADolares As Double
        Get
            Return _SADolares
        End Get
        Set(value As Double)
            _SADolares = value
        End Set
    End Property

    Public Property FechaCierre As Date
        Get
            Return _FechaCierre
        End Get
        Set(value As Date)
            _FechaCierre = value
        End Set
    End Property

    Public Property DICordobas As Double
        Get
            Return _DICordobas
        End Get
        Set(value As Double)
            _DICordobas = value
        End Set
    End Property

    Public Property DIDolares As Double
        Get
            Return _DIDolares
        End Get
        Set(value As Double)
            _DIDolares = value
        End Set
    End Property

    Public Property SRCordobas As Double
        Get
            Return _SRCordobas
        End Get
        Set(value As Double)
            _SRCordobas = value
        End Set
    End Property

    Public Property SRDolares As Double
        Get
            Return _SRDolares
        End Get
        Set(value As Double)
            _SRDolares = value
        End Set
    End Property

    Public Property Cerrada As Boolean
        Get
            Return _Cerrada
        End Get
        Set(value As Boolean)
            _Cerrada = value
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

    Public Property IdEmpresa As Integer
        Get
            Return _IdEmpresa
        End Get
        Set(value As Integer)
            _IdEmpresa = value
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

    Public Property TipoCaja As String
        Get
            Return _TipoCaja
        End Get
        Set(value As String)
            _TipoCaja = value
        End Set
    End Property

    Public Property IdPuntoVenta As Integer
        Get
            Return _IdPuntoVenta
        End Get
        Set(value As Integer)
            _IdPuntoVenta = value
        End Set
    End Property

    Public Property CuentaContable As String
        Get
            Return _CuentaContable
        End Get
        Set(value As String)
            _CuentaContable = value
        End Set
    End Property

    Public Property TCVenta As Double
        Get
            Return _TCVenta
        End Get
        Set(value As Double)
            _TCVenta = value
        End Set
    End Property

    Public Property IdEmpleado As Integer
        Get
            Return _IdEmpleado
        End Get
        Set(value As Integer)
            _IdEmpleado = value
        End Set
    End Property

    Public Property TCCompra As Double
        Get
            Return _TCCompra
        End Get
        Set(value As Double)
            _TCCompra = value
        End Set
    End Property

#End Region

End Class
