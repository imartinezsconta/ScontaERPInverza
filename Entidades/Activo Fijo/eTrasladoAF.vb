Public Class eTrasladoAF
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdTraslado As Integer
    Private _IdEmpleado As Integer
    Private _Fecha As String
    Private _Descripcion As String
    Private _TipoAsignacion As String
    Private _Aplicado As Boolean
    Private _uc As String
#End Region

#Region "Constructor"
    Public Sub dTraslado()
        _IdEmpresa = 0
        _IdTraslado = 0
        _IdEmpleado = 0
        _Fecha = String.Empty
        _Descripcion = String.Empty
        _TipoAsignacion = String.Empty
        _Aplicado = False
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
    Public Property IdTraslado() As Integer
        Get
            Return _IdTraslado
        End Get
        Set(ByVal value As Integer)
            _IdTraslado = value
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
    Public Property Fecha() As String
        Get
            Return _Fecha
        End Get
        Set(ByVal value As String)
            _Fecha = value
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
    Public Property TipoAsignacion() As String
        Get
            Return _TipoAsignacion
        End Get
        Set(ByVal value As String)
            _TipoAsignacion = value
        End Set
    End Property

    Public Property Aplicado() As Boolean
        Get
            Return _Aplicado
        End Get
        Set(ByVal value As Boolean)
            _Aplicado = value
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

#End Region
End Class
