Public Class eafAsignacionDetalle
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdAsignacion As Integer
    Private _Etiqueta As String
    Private _Estado As String
    Private _FechaInicioAsignacion As String
    Private _FechaFinAsignacion As String
    Private _uc As String
#End Region

#Region "Constructor"
    Public Sub dAsignacion()
        _IdEmpresa = 0
        _IdAsignacion = 0
        _Etiqueta = String.Empty
        _Estado = String.Empty
        _FechaInicioAsignacion = String.Empty
        _FechaFinAsignacion = String.Empty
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
    Public Property Etiqueta() As String
        Get
            Return _Etiqueta
        End Get
        Set(ByVal value As String)
            _Etiqueta = value
        End Set
    End Property
    Public Property Estado() As String
        Get
            Return _Estado
        End Get
        Set(ByVal value As String)
            _Estado = value
        End Set
    End Property
    Public Property FechaInicioAsignacion() As String
        Get
            Return _FechaInicioAsignacion
        End Get
        Set(ByVal value As String)
            _FechaInicioAsignacion = value
        End Set
    End Property
    Public Property FechaFinAsignacion() As String
        Get
            Return _FechaFinAsignacion
        End Get
        Set(ByVal value As String)
            _FechaFinAsignacion = value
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