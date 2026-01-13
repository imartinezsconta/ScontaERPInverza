Public Class eafBajas
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _Etiqueta As String
    Private _IdEmpleado As Integer
    Private _TipoBaja As String
    Private _Descripcion As String
    Private _Fecha As String
    Private _IdEmpleadoAprueba As Integer
    Private _ValorBaja As Double
    Private _OtrasCCxCobrar As String
    Private _ValorLibros As Double
    Private _uc As String
#End Region

#Region "Constructor"
    Public Sub c_cCatalogoContable()
        _IdEmpresa = 0
        Etiqueta = String.Empty
        _IdEmpleado = 0
        _TipoBaja = String.Empty
        _Descripcion = String.Empty
        _Fecha = String.Empty
        _IdEmpleadoAprueba = 0
        _ValorBaja = 0
        OtrasCCxCobrar = String.Empty
        ValorLibros = 0
        _uc = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdEmpresa() As Integer
        Get
            Return _IdEmpresa
        End Get
        Set(ByVal value As Integer)
            _IdEmpresa = value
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

    Public Property TipoBaja() As String
        Get
            Return _TipoBaja
        End Get
        Set(ByVal value As String)
            _TipoBaja = value
        End Set
    End Property

    Public Property Descripcion() As String
        Get
            Return _Descripcion
        End Get
        Set(ByVal value As String)
            _Descripcion = value
        End Set
    End Property

    Public Property Fecha() As String
        Get
            Return _Fecha
        End Get
        Set(ByVal value As String)
            _Fecha = value
        End Set
    End Property

    Public Property IdEmpleadoAprueba() As Integer
        Get
            Return _IdEmpleadoAprueba
        End Get
        Set(ByVal value As Integer)
            _IdEmpleadoAprueba = value
        End Set
    End Property

    Public Property ValorBaja() As Double
        Get
            Return _ValorBaja
        End Get
        Set(ByVal value As Double)
            _ValorBaja = value
        End Set
    End Property

    Public Property uc() As String
        Get
            Return _uc
        End Get
        Set(ByVal value As String)
            _uc = value
        End Set
    End Property

    Public Property Etiqueta As String
        Get
            Return _Etiqueta
        End Get
        Set(value As String)
            _Etiqueta = value
        End Set
    End Property

    Public Property OtrasCCxCobrar As String
        Get
            Return _OtrasCCxCobrar
        End Get
        Set(value As String)
            _OtrasCCxCobrar = value
        End Set
    End Property

    Public Property ValorLibros As Double
        Get
            Return _ValorLibros
        End Get
        Set(value As Double)
            _ValorLibros = value
        End Set
    End Property

#End Region
End Class
