Public Class efaProyectos
#Region "Atributos"
    Private _IdProyecto As Integer
    Private _Descripcion As String
    Private _Supervisor As String
    Private _Ubicacion As String
    Private _CCIVA As String
    Private _CCProyecto As String
    Private _Activo As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub cfaProyectos()
        IdProyecto = 0
        Descripcion = String.Empty
        Supervisor = String.Empty
        Ubicacion = String.Empty
        CCIVA = String.Empty
        CCProyecto = String.Empty
        Activo = False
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

    Public Property Descripcion As String
        Get
            Return _Descripcion
        End Get
        Set(value As String)
            _Descripcion = value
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

    Public Property Activo As Boolean
        Get
            Return _Activo
        End Get
        Set(value As Boolean)
            _Activo = value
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
#End Region
End Class
