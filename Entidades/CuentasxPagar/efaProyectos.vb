Public Class efaProyectos
#Region "Atributos"
    Private _IdCliente As Integer
    Private _IdProyecto As Integer
    Private _NombreProyecto As String
    Private _NoOrden As String
    Private _Dolares As Boolean
    Private _MontoCordobas As Double
    Private _MontoDolares As Double
    Private _ManoObraCordobas As Double
    Private _MaterialesCordobas As Double
    Private _ManoObraDolares As Double
    Private _MaterialesDolares As Double
    Private _Supervisor As String
    Private _Ubicacion As String
    Private _Pagado As Boolean
    Private _FechaPago As String
    Private _CCIVA As String
    Private _CCProyecto As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub cfaProyectos()
        IdCliente = 0
        IdProyecto = 0
        _NombreProyecto = String.Empty
        NoOrden = String.Empty
        Dolares = False
        MontoCordobas = 0
        MontoDolares = 0
        ManoObraCordobas = 0
        MaterialesCordobas = 0
        ManoObraDolares = 0
        MaterialesDolares = 0
        Pagado = False
        FechaPago = String.Empty
        Supervisor = String.Empty
        Ubicacion = String.Empty
        CCIVA = String.Empty
        CCProyecto = String.Empty
        Uc = String.Empty
        Um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdProyecto As Integer
        Get
            Return _IdProyecto
        End Get
        Set(value As Integer)
            _IdProyecto = value
        End Set
    End Property

    Public Property NombreProyecto As String
        Get
            Return _NombreProyecto
        End Get
        Set(value As String)
            _NombreProyecto = value
        End Set
    End Property

    Public Property Supervisor As String
        Get
            Return _Supervisor
        End Get
        Set(value As String)
            _Supervisor = value
        End Set
    End Property

    Public Property Ubicacion As String
        Get
            Return _Ubicacion
        End Get
        Set(value As String)
            _Ubicacion = value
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

    Public Property CCIVA As String
        Get
            Return _CCIVA
        End Get
        Set(value As String)
            _CCIVA = value
        End Set
    End Property

    Public Property CCProyecto As String
        Get
            Return _CCProyecto
        End Get
        Set(value As String)
            _CCProyecto = value
        End Set
    End Property

    Public Property IdCliente As Integer
        Get
            Return _IdCliente
        End Get
        Set(value As Integer)
            _IdCliente = value
        End Set
    End Property

    Public Property NoOrden As String
        Get
            Return _NoOrden
        End Get
        Set(value As String)
            _NoOrden = value
        End Set
    End Property

    Public Property Dolares As Boolean
        Get
            Return _Dolares
        End Get
        Set(value As Boolean)
            _Dolares = value
        End Set
    End Property

    Public Property MontoCordobas As Double
        Get
            Return _MontoCordobas
        End Get
        Set(value As Double)
            _MontoCordobas = value
        End Set
    End Property

    Public Property MontoDolares As Double
        Get
            Return _MontoDolares
        End Get
        Set(value As Double)
            _MontoDolares = value
        End Set
    End Property

    Public Property ManoObraCordobas As Double
        Get
            Return _ManoObraCordobas
        End Get
        Set(value As Double)
            _ManoObraCordobas = value
        End Set
    End Property

    Public Property MaterialesCordobas As Double
        Get
            Return _MaterialesCordobas
        End Get
        Set(value As Double)
            _MaterialesCordobas = value
        End Set
    End Property

    Public Property ManoObraDolares As Double
        Get
            Return _ManoObraDolares
        End Get
        Set(value As Double)
            _ManoObraDolares = value
        End Set
    End Property

    Public Property MaterialesDolares As Double
        Get
            Return _MaterialesDolares
        End Get
        Set(value As Double)
            _MaterialesDolares = value
        End Set
    End Property

    Public Property Pagado As Boolean
        Get
            Return _Pagado
        End Get
        Set(value As Boolean)
            _Pagado = value
        End Set
    End Property

    Public Property FechaPago As String
        Get
            Return _FechaPago
        End Get
        Set(value As String)
            _FechaPago = value
        End Set
    End Property
#End Region
End Class
