Public Class eTrasladosDetalle
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdTraslado As String
    Private _Id As String
    Private _CodigoAlterno As String
    Private _UnidadMedida As String
    Private _Cantidad As Double
    Private _IdCentroCosto As Integer
    Private _Costo As Double
    Private _IdBodegaOrigen As Integer
    Private _IdBodegaDestino As Integer
    Private _Aplicado As Boolean
    Private _Anulada As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dTrasladosDetalle()
        _IdEmpresa = 0
        _IdTraslado = String.Empty
        _Id = String.Empty
        CodigoAlterno = String.Empty
        _UnidadMedida = String.Empty
        _Cantidad = 0
        IdCentroCosto = 0
        _Costo = 0
        _IdBodegaOrigen = 0
        _IdBodegaDestino = 0
        _Aplicado = False
        _Anulada = False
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
    Public Property Aplicado As Boolean
        Get
            Return _Aplicado
        End Get
        Set(ByVal value As Boolean)
            _Aplicado = value
        End Set
    End Property
    Public Property Cantidad As Double
        Get
            Return _Cantidad
        End Get
        Set(ByVal value As Double)
            _Cantidad = value
        End Set
    End Property
    Public Property Costo As Double
        Get
            Return _Costo
        End Get
        Set(ByVal value As Double)
            _Costo = value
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
    Public Property UnidadMedida As String
        Get
            Return _UnidadMedida
        End Get
        Set(ByVal value As String)
            _UnidadMedida = value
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

    Public Property CodigoAlterno As String
        Get
            Return _CodigoAlterno
        End Get
        Set(value As String)
            _CodigoAlterno = value
        End Set
    End Property

    Public Property IdCentroCosto As Integer
        Get
            Return _IdCentroCosto
        End Get
        Set(value As Integer)
            _IdCentroCosto = value
        End Set
    End Property
#End Region
End Class
