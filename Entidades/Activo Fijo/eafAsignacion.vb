Public Class eafAsignacion
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdAsignacion As Integer
    Private _IdEmpleado As Integer
    Private _Fecha As String
    Private _Descripcion As String
    Private _TipoAsignacion As String
    Private _uc As String
#End Region

#Region "Constructor"
    Public Sub dAsignacion()
        _IdEmpresa = 0
        _IdAsignacion = 0
        _IdEmpleado = 0
        _Fecha = String.Empty
        _Descripcion = String.Empty
        _TipoAsignacion = String.Empty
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
    Public Property IdAsignacion() As Integer
        Get
            Return _IdAsignacion
        End Get
        Set(ByVal value As Integer)
            _IdAsignacion = value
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