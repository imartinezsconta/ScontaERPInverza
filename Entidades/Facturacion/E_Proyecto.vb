Public Class E_Proyecto
#Region "Atributos"
    Private _IdProyecto As Integer
    Private _Descripcion As String
    Private _Supervisor As String
    Private _Ubicacion As String
    Private _Activo As Boolean
    Private _uc As String
    Private _um As String

#End Region
#Region "Constructor"
    Public Sub D_Proyectos()
        _IdProyecto = 0
        _Descripcion = String.Empty
        _Descripcion = String.Empty
        _Supervisor = String.Empty
        _Ubicacion = String.Empty
        _Activo = False
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region
#Region "Encapsulamiento"
    Public Property IdProyecto() As Integer
        Get
            Return _IdProyecto
        End Get
        Set(ByVal value As Integer)
            _IdProyecto = value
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
    Public Property Supervisor() As String
        Get
            Return _Supervisor
        End Get
        Set(ByVal value As String)
            _Supervisor = value
        End Set
    End Property
    Public Property Ubicacion() As String
        Get
            Return _Ubicacion
        End Get
        Set(ByVal value As String)
            _Ubicacion = value
        End Set
    End Property
    Public Property Activo() As Boolean
        Get
            Return _Activo
        End Get
        Set(ByVal value As Boolean)
            _Activo = value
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
    Public Property um() As String
        Get
            Return _um
        End Get
        Set(ByVal value As String)
            _um = value
        End Set
    End Property
#End Region
End Class
