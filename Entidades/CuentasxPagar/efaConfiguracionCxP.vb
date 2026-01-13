Public Class efaConfiguracionCxP
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _Id As Integer
    Private _Descripcion As String
    Private _Cuenta As String
    Private _Afectacion As String
    Private _Activa As Boolean
    Private _Utilidad As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub defaConfiguracionCxP()
        IdEmpresa = 0
        Id = 0
        Descripcion = String.Empty
        Cuenta = String.Empty
        Afectacion = String.Empty
        Activa = False
        Utilidad = False
        Uc = String.Empty
        Um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdEmpresa As Integer
        Get
            Return _IdEmpresa
        End Get
        Set(value As Integer)
            _IdEmpresa = value
        End Set
    End Property

    Public Property Id As Integer
        Get
            Return _Id
        End Get
        Set(value As Integer)
            _Id = value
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

    Public Property Cuenta As String
        Get
            Return _Cuenta
        End Get
        Set(value As String)
            _Cuenta = value
        End Set
    End Property

    Public Property Afectacion As String
        Get
            Return _Afectacion
        End Get
        Set(value As String)
            _Afectacion = value
        End Set
    End Property

    Public Property Activa As Boolean
        Get
            Return _Activa
        End Get
        Set(value As Boolean)
            _Activa = value
        End Set
    End Property

    Public Property Utilidad As Boolean
        Get
            Return _Utilidad
        End Get
        Set(value As Boolean)
            _Utilidad = value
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
