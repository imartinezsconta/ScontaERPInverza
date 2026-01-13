Public Class eSolicitudes
#Region "Atributos"
    Private _IdSolicitud As String
    Private _Fecha As String
    Private _Descripcion As String
    Private _IdBodega As Integer
    Private _IdProyecto As Integer
    Private _SolicitadaPor As String
    Private _Aprobada As Boolean
    Private _AprobadaPor As String
    Private _FechaAprobacion As String
    Private _Despachada As Boolean
    Private _Anulada As Boolean
    Private _AnuladaPor As String
    Private _FechaAnulacion As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dSolicitudes()
        _IdSolicitud = String.Empty
        _Fecha = String.Empty
        _Descripcion = String.Empty
        _IdBodega = 0
        _IdProyecto = 0
        _SolicitadaPor = String.Empty
        _Aprobada = False
        _AprobadaPor = String.Empty
        _FechaAprobacion = String.Empty
        _Despachada = False
        _Anulada = False
        _AnuladaPor = String.Empty
        _FechaAnulacion = String.Empty
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property Anulada As Boolean
        Get
            Return _Anulada
        End Get
        Set(ByVal value As Boolean)
            _Anulada = value
        End Set
    End Property
    Public Property AnuladaPor As String
        Get
            Return _AnuladaPor
        End Get
        Set(ByVal value As String)
            _AnuladaPor = value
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
    Public Property Descripcion As String
        Get
            Return _Descripcion
        End Get
        Set(ByVal value As String)
            _Descripcion = value
        End Set
    End Property
    Public Property Despachada As Boolean
        Get
            Return _Despachada
        End Get
        Set(ByVal value As Boolean)
            _Despachada = value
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
    Public Property FechaAnulacion As String
        Get
            Return _FechaAnulacion
        End Get
        Set(ByVal value As String)
            _FechaAnulacion = value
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
    Public Property IdBodega As Integer
        Get
            Return _IdBodega
        End Get
        Set(ByVal value As Integer)
            _IdBodega = value
        End Set
    End Property
    Public Property IdProyecto As Integer
        Get
            Return _IdProyecto
        End Get
        Set(ByVal value As Integer)
            _IdProyecto = value
        End Set
    End Property
    Public Property IdSolicitud As String
        Get
            Return _IdSolicitud
        End Get
        Set(ByVal value As String)
            _IdSolicitud = value
        End Set
    End Property
    Public Property SolicitadaPor As String
        Get
            Return _SolicitadaPor
        End Get
        Set(ByVal value As String)
            _SolicitadaPor = value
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
#End Region
End Class
