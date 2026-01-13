Public Class emseReportes
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdModulo As Integer
    Private _IdReporte As Integer
    Private _Codigo As String
    Private _Descripcion As String
    Private _Activo As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dmseReportes()
        IdEmpresa = 0
        IdModulo = 0
        IdReporte = 0
        Codigo = String.Empty
        Descripcion = String.Empty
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

    Public Property IdModulo As Integer
        Get
            Return _IdModulo
        End Get
        Set(value As Integer)
            _IdModulo = value
        End Set
    End Property

    Public Property IdReporte As Integer
        Get
            Return _IdReporte
        End Get
        Set(value As Integer)
            _IdReporte = value
        End Set
    End Property

    Public Property Codigo As String
        Get
            Return _Codigo
        End Get
        Set(value As String)
            _Codigo = value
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
