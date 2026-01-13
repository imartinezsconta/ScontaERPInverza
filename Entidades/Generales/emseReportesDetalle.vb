Public Class emseReportesDetalle
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdModulo As Integer
    Private _IdReporte As Integer
    Private _IdControl As Integer
    Private _Nombre As String
    Private _PosX As Double
    Private _PosY As Double
    Private _Visible As Boolean
    Private _Longitud As Double
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dmseReportesDetalle()
        IdEmpresa = 0
        IdModulo = 0
        IdReporte = 0
        IdControl = 0
        Nombre = String.Empty
        PosX = 0
        PosY = 0
        Longitud = 0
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

    Public Property IdControl As Integer
        Get
            Return _IdControl
        End Get
        Set(value As Integer)
            _IdControl = value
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

    Public Property PosX As Double
        Get
            Return _PosX
        End Get
        Set(value As Double)
            _PosX = value
        End Set
    End Property

    Public Property PosY As Double
        Get
            Return _PosY
        End Get
        Set(value As Double)
            _PosY = value
        End Set
    End Property

    Public Property Visible As Boolean
        Get
            Return _Visible
        End Get
        Set(value As Boolean)
            _Visible = value
        End Set
    End Property

    Public Property Longitud As Double
        Get
            Return _Longitud
        End Get
        Set(value As Double)
            _Longitud = value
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
