Public Class cRoles
#Region "Atributos"
    Private _IdRol As Integer
    Private _Descripcion As String
    Private _Activo As Boolean
    Private _PermisosAdmin As Boolean
    Private _Vercosto As Boolean
    Private _ModificarPV As Boolean
    Private _ModificaDesc As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dRoles()
        _IdRol = 0
        _Descripcion = String.Empty
        _Activo = False
        PermisosAdmin = False
        _uc = String.Empty
        _um = String.Empty
        Vercosto = False
        ModificarPV = False
        ModificaDesc = False
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property Activo As Boolean
        Get
            Return _Activo
        End Get
        Set(ByVal value As Boolean)
            _Activo = value
        End Set
    End Property
    Public Property Descripcion As String
        Get
            Return _Descripcion
        End Get
        Set(ByVal value As String)
            _Descripcion = value
        End Set
    End Property
    Public Property IdRol As Integer
        Get
            Return _IdRol
        End Get
        Set(ByVal value As Integer)
            _IdRol = value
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

    Public Property PermisosAdmin As Boolean
        Get
            Return _PermisosAdmin
        End Get
        Set(value As Boolean)
            _PermisosAdmin = value
        End Set
    End Property

    Public Property Vercosto As Boolean
        Get
            Return _Vercosto
        End Get
        Set(value As Boolean)
            _Vercosto = value
        End Set
    End Property

    Public Property ModificarPV As Boolean
        Get
            Return _ModificarPV
        End Get
        Set(value As Boolean)
            _ModificarPV = value
        End Set
    End Property

    Public Property ModificaDesc As Boolean
        Get
            Return _ModificaDesc
        End Get
        Set(value As Boolean)
            _ModificaDesc = value
        End Set
    End Property
#End Region

End Class
