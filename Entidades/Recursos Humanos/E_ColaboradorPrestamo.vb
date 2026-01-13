Public Class E_ColaboradorPrestamo
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdPrestamo As Integer
    Private _IdDeduccion As Integer
    Private _IdEmpleado As Integer
    Private _CCEmpleado As String
    Private _Clasificacion As String
    Private _IdTipoPrestamo As Integer
    Private _TipoCuota As String
    Private _FechaPrestamo As Date
    Private _MontoPrestamo As Double
    Private _CantidadCuotas As Integer
    Private _Cuotas As Double
    Private _MontoCuotas As Double
    Private _Pagado As Boolean
    Private _Moneda As String
    Private _Comentarios As String
    Private _IdBanco As Integer
    Private _IdCuenta As Integer
    Private _NoCuenta As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub D_ColaboradorPrestamo()
        _IdEmpleado = 0
        _IdPrestamo = 0
        _IdDeduccion = 0
        _IdEmpleado = 0
        CCEmpleado = String.Empty
        _Clasificacion = String.Empty
        IdTipoPrestamo = 0
        TipoCuota = String.Empty
        _FechaPrestamo = Now
        _MontoPrestamo = 0
        CantidadCuotas = 0
        _Cuotas = 0
        _MontoCuotas = 0
        _Pagado = False
        _Moneda = String.Empty
        _Comentarios = String.Empty
        IdBanco = 0
        IdCuenta = 0
        NoCuenta = String.Empty
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdPrestamo() As Integer
        Get
            Return _IdPrestamo
        End Get
        Set(ByVal value As Integer)
            _IdPrestamo = value
        End Set
    End Property
    Public Property IdDeduccion() As Integer
        Get
            Return _IdDeduccion
        End Get
        Set(ByVal value As Integer)
            _IdDeduccion = value
        End Set
    End Property
    Public Property IdEmpleado() As Integer
        Get
            Return _IdEmpleado
        End Get
        Set(ByVal value As Integer)
            _IdEmpleado = value
        End Set
    End Property
    Public Property Clasificacion() As String
        Get
            Return _Clasificacion
        End Get
        Set(ByVal value As String)
            _Clasificacion = value
        End Set
    End Property
    Public Property FechaPrestamo() As Date
        Get
            Return _FechaPrestamo
        End Get
        Set(ByVal value As Date)
            _FechaPrestamo = value
        End Set
    End Property
    Public Property MontoPrestamo() As Double
        Get
            Return _MontoPrestamo
        End Get
        Set(ByVal value As Double)
            _MontoPrestamo = value
        End Set
    End Property
    Public Property Cuotas() As Double
        Get
            Return _Cuotas
        End Get
        Set(ByVal value As Double)
            _Cuotas = value
        End Set
    End Property
    Public Property MontoCuotas() As Double
        Get
            Return _MontoCuotas
        End Get
        Set(ByVal value As Double)
            _MontoCuotas = value
        End Set
    End Property
    Public Property Pagado() As Boolean
        Get
            Return _Pagado
        End Get
        Set(ByVal value As Boolean)
            _Pagado = value
        End Set
    End Property
    Public Property Moneda() As String
        Get
            Return _Moneda
        End Get
        Set(ByVal value As String)
            _Moneda = value
        End Set
    End Property
    Public Property Comentarios() As String
        Get
            Return _Comentarios
        End Get
        Set(ByVal value As String)
            _Comentarios = value
        End Set
    End Property
    Public Property Uc() As String
        Get
            Return _uc
        End Get
        Set(ByVal value As String)
            _uc = value
        End Set
    End Property
    Public Property Um() As String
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

    Public Property IdTipoPrestamo As Integer
        Get
            Return _IdTipoPrestamo
        End Get
        Set(value As Integer)
            _IdTipoPrestamo = value
        End Set
    End Property

    Public Property TipoCuota As String
        Get
            Return _TipoCuota
        End Get
        Set(value As String)
            _TipoCuota = value
        End Set
    End Property

    Public Property CantidadCuotas As Integer
        Get
            Return _CantidadCuotas
        End Get
        Set(value As Integer)
            _CantidadCuotas = value
        End Set
    End Property

    Public Property CCEmpleado As String
        Get
            Return _CCEmpleado
        End Get
        Set(value As String)
            _CCEmpleado = value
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

    Public Property NoCuenta As String
        Get
            Return _NoCuenta
        End Get
        Set(value As String)
            _NoCuenta = value
        End Set
    End Property
#End Region
End Class
