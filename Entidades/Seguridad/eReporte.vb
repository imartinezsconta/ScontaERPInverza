Public Class eReporte
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdReporte As Integer
    Private _Modulo As Integer
    Private _IdBanco As Integer
    Private _Archivo As String
    Private _Nombre As String
    Private _Activo As Boolean
    Private _TipoPapel As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dReporte()
        IdEmpresa = 0
        IdReporte = 0
        Modulo = 0
        IdBanco = 0
        Archivo = String.Empty
        Nombre = String.Empty
        Activo = False
        TipoPapel = String.Empty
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

    Public Property IdReporte As Integer
        Get
            Return _IdReporte
        End Get
        Set(value As Integer)
            _IdReporte = value
        End Set
    End Property

    Public Property Modulo As Integer
        Get
            Return _Modulo
        End Get
        Set(value As Integer)
            _Modulo = value
        End Set
    End Property

    Public Property IdBanco As Integer
        Get
            Return _IdBanco
        End Get
        Set(value As Integer)
            _IdBanco = value
        End Set
    End Property

    Public Property Archivo As String
        Get
            Return _Archivo
        End Get
        Set(value As String)
            _Archivo = value
        End Set
    End Property

    Public Property Nombre As String
        Get
            Return _Nombre
        End Get
        Set(value As String)
            _Nombre = value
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

    Public Property TipoPapel As String
        Get
            Return _TipoPapel
        End Get
        Set(value As String)
            _TipoPapel = value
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
