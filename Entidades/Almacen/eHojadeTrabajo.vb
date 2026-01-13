Public Class eHojadeTrabajo
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdHojaTrabajo As String
    Private _Id As String
    Private _Fecha As String
    Private _Diagnostico As String
    Private _ElaboradaPor As String
    Private _Aprobada As Boolean
    Private _AprobadaPor As String
    Private _FechaAprobacion As String
    Private _Cerrada As Boolean
    Private _FechaCierre As String
    Private _Anulada As Boolean
    Private _Referencia As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dHojadeTrabajo()
        _IdEmpresa = 0
        _IdHojaTrabajo = String.Empty
        _Id = String.Empty
        _Fecha = String.Empty
        _Diagnostico = String.Empty
        _ElaboradaPor = String.Empty
        _Aprobada = False
        _AprobadaPor = String.Empty
        _FechaAprobacion = String.Empty
        _Cerrada = False
        _FechaCierre = String.Empty
        _Anulada = False
        _Referencia = String.Empty
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdHojaTrabajo As String
        Get
            Return _IdHojaTrabajo
        End Get
        Set(ByVal value As String)
            _IdHojaTrabajo = value
        End Set
    End Property
    Public Property Id As String
        Get
            Return _Id
        End Get
        Set(ByVal value As String)
            _Id = value
        End Set
    End Property
    Public Property Fecha As String
        Get
            Return _Fecha
        End Get
        Set(ByVal value As String)
            _Fecha = value
        End Set
    End Property
    Public Property Diagnostico As String
        Get
            Return _Diagnostico
        End Get
        Set(ByVal value As String)
            _Diagnostico = value
        End Set
    End Property
    Public Property ElaboradaPor As String
        Get
            Return _ElaboradaPor
        End Get
        Set(ByVal value As String)
            _ElaboradaPor = value
        End Set
    End Property
    Public Property Aprobada As Boolean
        Get
            Return _Aprobada
        End Get
        Set(ByVal value As Boolean)
            _Aprobada = value
        End Set
    End Property
    Public Property AprobadaPor As String
        Get
            Return _AprobadaPor
        End Get
        Set(ByVal value As String)
            _AprobadaPor = value
        End Set
    End Property
    Public Property FechaAprobacion As String
        Get
            Return _FechaAprobacion
        End Get
        Set(ByVal value As String)
            _FechaAprobacion = value
        End Set
    End Property
    Public Property Cerrada As Boolean
        Get
            Return _Cerrada
        End Get
        Set(ByVal value As Boolean)
            _Cerrada = value
        End Set
    End Property
    Public Property FechaCierre As String
        Get
            Return _FechaCierre
        End Get
        Set(ByVal value As String)
            _FechaCierre = value
        End Set
    End Property
    Public Property Anulada As Boolean
        Get
            Return _Anulada
        End Get
        Set(ByVal value As Boolean)
            _Anulada = value
        End Set
    End Property
    Public Property Referencia As String
        Get
            Return _Referencia
        End Get
        Set(ByVal value As String)
            _Referencia = value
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

    Public Property IdEmpresa As Integer
        Get
            Return _IdEmpresa
        End Get
        Set(ByVal value As Integer)
            _IdEmpresa = value
        End Set
    End Property
#End Region

End Class
