Public Class eEntradasDetalle
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdEntrada As String
    Private _Id As String
    Private _Linea As Integer
    Private _UnidadMedida As String
    Private _CodigoAlterno As String
    Private _Cantidad As Double
    Private _IdCentroCosto As Integer
    Private _SubTotalDetalle As Double
    Private _Costo As Double
    Private _DescuentoPor As Double
    Private _DescuentoValor As Double
    Private _ExcentoIVA As Double
    Private _TotalEntrada As Double
    Private _SubTotalDetalleD As Double
    Private _CostoD As Double
    Private _DescuentoValorD As Double
    Private _TotalEntradaD As Double
    Private _TasaCambio As Double
    Private _IdBodega As Integer
    Private _IdSalida As String
    Private _Aplicada As Boolean
    Private _Anulada As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dEntradasDetalle()
        _IdEmpresa = 0
        _IdEntrada = String.Empty
        _Id = String.Empty
        _Linea = 0
        _UnidadMedida = String.Empty
        _CodigoAlterno = String.Empty
        _Cantidad = 0
        IdCentroCosto = 0
        SubTotalDetalle = 0
        _Costo = 0
        _DescuentoPor = 0
        _DescuentoValor = 0
        _ExcentoIVA = 0
        _TotalEntrada = 0
        SubTotalDetalleD = 0
        CostoD = 0
        DescuentoValorD = 0
        TotalEntradaD = 0
        TasaCambio = 0
        _IdBodega = 0
        _IdSalida = String.Empty
        _Aplicada = False
        _Anulada = False
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property CodigoAlterno As String
        Get
            Return _CodigoAlterno
        End Get
        Set(ByVal value As String)
            _CodigoAlterno = value
        End Set
    End Property
    Public Property DescuentoPor As Double
        Get
            Return _DescuentoPor
        End Get
        Set(ByVal value As Double)
            _DescuentoPor = value
        End Set
    End Property
    Public Property DescuentoValor As Double
        Get
            Return _DescuentoValor
        End Get
        Set(ByVal value As Double)
            _DescuentoValor = value
        End Set
    End Property
    Public Property ExcentoIVA As Double
        Get
            Return _ExcentoIVA
        End Get
        Set(ByVal value As Double)
            _ExcentoIVA = value
        End Set
    End Property
    Public Property IdEntrada As String
        Get
            Return _IdEntrada
        End Get
        Set(ByVal value As String)
            _IdEntrada = value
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
    Public Property IdBodega As Integer
        Get
            Return _IdBodega
        End Get
        Set(ByVal value As Integer)
            _IdBodega = value
        End Set
    End Property
    Public Property Aplicada As Boolean
        Get
            Return _Aplicada
        End Get
        Set(ByVal value As Boolean)
            _Aplicada = value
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
    Public Property IdSalida As String
        Get
            Return _IdSalida
        End Get
        Set(ByVal value As String)
            _IdSalida = value
        End Set
    End Property
    Public Property Linea As Integer
        Get
            Return _Linea
        End Get
        Set(ByVal value As Integer)
            _Linea = value
        End Set
    End Property
    Public Property TotalEntrada As Double
        Get
            Return _TotalEntrada
        End Get
        Set(ByVal value As Double)
            _TotalEntrada = value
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

    Public Property CostoD As Double
        Get
            Return _CostoD
        End Get
        Set(value As Double)
            _CostoD = value
        End Set
    End Property

    Public Property DescuentoValorD As Double
        Get
            Return _DescuentoValorD
        End Get
        Set(value As Double)
            _DescuentoValorD = value
        End Set
    End Property

    Public Property TotalEntradaD As Double
        Get
            Return _TotalEntradaD
        End Get
        Set(value As Double)
            _TotalEntradaD = value
        End Set
    End Property

    Public Property TasaCambio As Double
        Get
            Return _TasaCambio
        End Get
        Set(value As Double)
            _TasaCambio = value
        End Set
    End Property

    Public Property SubTotalDetalle As Double
        Get
            Return _SubTotalDetalle
        End Get
        Set(value As Double)
            _SubTotalDetalle = value
        End Set
    End Property

    Public Property SubTotalDetalleD As Double
        Get
            Return _SubTotalDetalleD
        End Get
        Set(value As Double)
            _SubTotalDetalleD = value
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
