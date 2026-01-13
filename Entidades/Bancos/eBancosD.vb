Public Class eBancosD
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdBanco As Integer
    Private _IdCuenta As Integer
    Private _NoCuenta As String
    Private _NombreCuenta As String
    Private _CuentaContable As String
    Private _ME As Boolean
    Private _Fecha As Date
    Private _SaldoInicial As Double
    Private _Activa As Boolean
    Private _uc As String
    Private _um As String
    Private _Nocheque As Integer
    Private _Logo As Byte()
    Private _VisualizaCotizacion As Boolean
    Private _IdCentroCosto As Integer
#End Region

#Region "Constructor"
    Public Sub dBAncos()
        _IdEmpresa = 0
        _IdBanco = 0
        _IdCuenta = 0
        _NoCuenta = String.Empty
        _NombreCuenta = String.Empty
        _CuentaContable = String.Empty
        _ME = False
        Fecha = Now
        _SaldoInicial = 0
        _Nocheque = 0
        Logo = Nothing
        _Activa = False
        _uc = String.Empty
        _um = String.Empty
        VisualizaCotizacion = False
        IdCentroCosto = 0
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdBanco As Integer
        Get
            Return _IdBanco
        End Get
        Set(ByVal value As Integer)
            _IdBanco = value
        End Set
    End Property
    Public Property NombreCuenta As String
        Get
            Return _NombreCuenta
        End Get
        Set(ByVal value As String)
            _NombreCuenta = value
        End Set
    End Property
    Public Property NoCuenta As String
        Get
            Return _NoCuenta
        End Get
        Set(ByVal value As String)
            _NoCuenta = value
        End Set
    End Property
    Public Property CuentaContable As String
        Get
            Return _CuentaContable
        End Get
        Set(ByVal value As String)
            _CuentaContable = value
        End Set
    End Property
    Public Property MonedaE As Boolean
        Get
            Return _ME
        End Get
        Set(ByVal value As Boolean)
            _ME = value
        End Set
    End Property
    Public Property SaldoInicial As Double
        Get
            Return _SaldoInicial
        End Get
        Set(ByVal value As Double)
            _SaldoInicial = value
        End Set
    End Property
    Public Property NoCheque As Integer
        Get
            Return _Nocheque
        End Get
        Set(ByVal value As Integer)
            _Nocheque = value
        End Set
    End Property
    Public Property Activa As Boolean
        Get
            Return _Activa
        End Get
        Set(ByVal value As Boolean)
            _Activa = value
        End Set
    End Property
    Public Property Uc As String
        Get
            Return _uc
        End Get
        Set(ByVal value As String)
            _uc = value
        End Set
    End Property
    Public Property Um As String
        Get
            Return _um
        End Get
        Set(ByVal value As String)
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

    Public Property IdCuenta As Integer
        Get
            Return _IdCuenta
        End Get
        Set(value As Integer)
            _IdCuenta = value
        End Set
    End Property

    Public Property Fecha As Date
        Get
            Return _Fecha
        End Get
        Set(value As Date)
            _Fecha = value
        End Set
    End Property

    Public Property Logo As Byte()
        Get
            Return _Logo
        End Get
        Set(value As Byte())
            _Logo = value
        End Set
    End Property

    Public Property VisualizaCotizacion As Boolean
        Get
            Return _VisualizaCotizacion
        End Get
        Set(value As Boolean)
            _VisualizaCotizacion = value
        End Set
    End Property

    Public Property IdCentroCosto As Integer
        Get
            Return _IdCentroCosto
        End Get
        Set(value As Integer)
            _IdCentroCosto = value
        End Set
    End Property
#End Region
End Class
