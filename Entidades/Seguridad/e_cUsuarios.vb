Public Class e_cUsuarios
#Region "Atributos"
    Private _IdUsuario As Integer
    Private _NombreCompleto As String
    Private _Login As String
    Private _Password As String
    Private _Activo As Boolean
    Private _CrearCombos As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub c_cUsuarios()
        _IdUsuario = 0
        _NombreCompleto = String.Empty
        _Login = String.Empty
        _Password = String.Empty
        _Activo = False
        CrearCombos = False
        Uc = String.Empty
        Um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdUsuario() As Integer
        Get
            Return _IdUsuario
        End Get
        Set(ByVal value As Integer)
            _IdUsuario = value
        End Set
    End Property
    Public Property NombreCompleto() As String
        Get
            Return _NombreCompleto
        End Get
        Set(ByVal value As String)
            _NombreCompleto = value
        End Set
    End Property
    Public Property Login() As String
        Get
            Return _Login
        End Get
        Set(ByVal value As String)
            _Login = value
        End Set
    End Property
    Public Property Password() As String
        Get
            Return _Password
        End Get
        Set(ByVal value As String)
            _Password = value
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

    Public Property CrearCombos As Boolean
        Get
            Return _CrearCombos
        End Get
        Set(value As Boolean)
            _CrearCombos = value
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
#End Region


End Class
