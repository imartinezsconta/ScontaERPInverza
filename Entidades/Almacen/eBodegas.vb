Public Class eBodegas
#Region "Atributos"
    Private _IdBodega As Integer
    Private _IdEmpresa As Integer
    Private _Descripcion As String
    Private _Responsable As String
    Private _Ubicacion As String
    Private _Activa As Boolean
    Private _BodegaPrincipal As Boolean
    Private _BodegaRegalias As Boolean
    Private _BodegaVenta As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dBodegas()
        _IdBodega = 0
        IdEmpresa = 0
        _Descripcion = String.Empty
        _Responsable = String.Empty
        _Ubicacion = String.Empty
        _Activa = False
        BodegaPrincipal = False
        BodegaRegalias = False
        BodegaVenta = False
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property Activa As Boolean
        Get
            Return _Activa
        End Get
        Set(ByVal value As Boolean)
            _Activa = value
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
    Public Property IdEmpresa As Integer
        Get
            Return _IdEmpresa
        End Get
        Set(ByVal value As Integer)
            _IdEmpresa = value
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
    Public Property Responsable As String
        Get
            Return _Responsable
        End Get
        Set(ByVal value As String)
            _Responsable = value
        End Set
    End Property
    Public Property Ubicacion As String
        Get
            Return _Ubicacion
        End Get
        Set(ByVal value As String)
            _Ubicacion = value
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

    Public Property BodegaPrincipal As Boolean
        Get
            Return _BodegaPrincipal
        End Get
        Set(value As Boolean)
            _BodegaPrincipal = value
        End Set
    End Property

    Public Property BodegaRegalias As Boolean
        Get
            Return _BodegaRegalias
        End Get
        Set(value As Boolean)
            _BodegaRegalias = value
        End Set
    End Property

    Public Property BodegaVenta As Boolean
        Get
            Return _BodegaVenta
        End Get
        Set(value As Boolean)
            _BodegaVenta = value
        End Set
    End Property
#End Region
End Class
