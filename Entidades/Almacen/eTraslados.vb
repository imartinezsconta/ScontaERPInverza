Public Class eTraslados
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdTraslado As String
    Private _Fecha As String
    Private _Descripcion As String
    Private _IdBodegaOrigen As Integer
    Private _ResponsableBodegaOrigen As String
    Private _IdBodegaDestino As Integer
    Private _ResponsableBodegaDestino As String
    Private _Aplicado As Boolean
    Private _Anulado As Boolean
    Private _AnuladoPor As String
    Private _FechaAnulacion As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dTraslados()
        _IdEmpresa = 0
        _IdTraslado = String.Empty
        _Fecha = String.Empty
        _Descripcion = String.Empty
        _IdBodegaOrigen = 0
        _ResponsableBodegaOrigen = String.Empty
        _IdBodegaDestino = 0
        _ResponsableBodegaDestino = String.Empty
        _Aplicado = False
        _Anulado = False
        _AnuladoPor = String.Empty
        _FechaAnulacion = String.Empty
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property Anulado As Boolean
        Get
            Return _Anulado
        End Get
        Set(ByVal value As Boolean)
            _Anulado = value
        End Set
    End Property
    Public Property AnuladoPor As String
        Get
            Return _AnuladoPor
        End Get
        Set(ByVal value As String)
            _AnuladoPor = value
        End Set
    End Property
    Public Property Aplicado As Boolean
        Get
            Return _Aplicado
        End Get
        Set(ByVal value As Boolean)
            _Aplicado = value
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
    Public Property IdBodegaDestino As Integer
        Get
            Return _IdBodegaDestino
        End Get
        Set(ByVal value As Integer)
            _IdBodegaDestino = value
        End Set
    End Property
    Public Property IdBodegaOrigen As Integer
        Get
            Return _IdBodegaOrigen
        End Get
        Set(ByVal value As Integer)
            _IdBodegaOrigen = value
        End Set
    End Property
    Public Property IdTraslado As String
        Get
            Return _IdTraslado
        End Get
        Set(ByVal value As String)
            _IdTraslado = value
        End Set
    End Property
    Public Property ResponsableBodegaDestino As String
        Get
            Return _ResponsableBodegaDestino
        End Get
        Set(ByVal value As String)
            _ResponsableBodegaDestino = value
        End Set
    End Property
    Public Property ResponsableBodegaOrigen As String
        Get
            Return _ResponsableBodegaOrigen
        End Get
        Set(ByVal value As String)
            _ResponsableBodegaOrigen = value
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
