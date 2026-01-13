Public Class efaClasificacionClientes
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdClasificacion As Integer
    Private _Rubro As String
    Private _Activo As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dClasificacionClientes()
        IdEmpresa = 0
        IdClasificacion = 0
        Rubro = String.Empty
        Activo = False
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

    Public Property IdClasificacion As Integer
        Get
            Return _IdClasificacion
        End Get
        Set(value As Integer)
            _IdClasificacion = value
        End Set
    End Property

    Public Property Rubro As String
        Get
            Return _Rubro
        End Get
        Set(value As String)
            _Rubro = value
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
#End Region

End Class
