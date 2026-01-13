Public Class eTrasladoDetalleAF
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdTraslado As Integer
    Private _Etiqueta As String
    Private _IdEmpleadoOrigen As Integer
    Private _Estado As String
    Private _Observacion As String
    Private _uc As String
#End Region

#Region "Constructor"
    Public Sub dAsignacion()
        _IdEmpresa = 0
        _IdTraslado = 0
        _Etiqueta = String.Empty
        _IdEmpleadoOrigen = 0
        _Estado = String.Empty
        _Observacion = String.Empty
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
    Public Property IdTraslado() As Integer
        Get
            Return _IdTraslado
        End Get
        Set(ByVal value As Integer)
            _IdTraslado = value
        End Set
    End Property
    Public Property IdEmpleadoOrigen() As Integer
        Get
            Return _IdEmpleadoOrigen
        End Get
        Set(ByVal value As Integer)
            _IdEmpleadoOrigen = value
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
    Public Property Observacion() As String
        Get
            Return _Observacion
        End Get
        Set(ByVal value As String)
            _Observacion = value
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
