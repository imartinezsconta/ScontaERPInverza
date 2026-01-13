Public Class efaFacturasDetalle
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdFactura As String
    Private _IdEquipoProducto As String
    Private _NombreProducto As String
    Private _Indice As Integer
    Private _UnidadMedida As String
    Private _IdCentroCosto As Integer
    Private _Cantidad As Double
    Private _PrecioUnitario As Double
    Private _DescuentoPorcentaje As Double
    Private _DescuentoValor As Double
    Private _Excento As Boolean
    Private _PrecioUnitarioUSD As Double
    Private _DescuentoValorUSD As Double
    Private _Anulada As Boolean
    Private _Regalia As Boolean
    Private _IdBodega As Integer
    Private _IdCombo As String
    Private _Combo As Boolean
    Private _ComboDinamico As Boolean
    Private _Imprimible As Boolean
    Private _uc As String
#End Region

#Region "Constructor"
    Public Sub dFacturasDetalle()
        IdEmpresa = 0
        _IdFactura = String.Empty
        IdEquipoProducto = String.Empty
        NombreProducto = String.Empty
        _Indice = 0
        _UnidadMedida = String.Empty
        IdCentroCosto = 0
        Cantidad = 0
        _PrecioUnitario = 0
        DescuentoPorcentaje = 0
        _DescuentoValor = 0
        _Excento = False
        _PrecioUnitarioUSD = 0
        _DescuentoValorUSD = 0
        _Anulada = False
        Regalia = False
        IdBodega = 0
        IdCombo = String.Empty
        Combo = False
        ComboDinamico = False
        Imprimible = False
        _uc = String.Empty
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
    Public Property DescuentoValor As Double
        Get
            Return _DescuentoValor
        End Get
        Set(ByVal value As Double)
            _DescuentoValor = value
        End Set
    End Property
    Public Property Excento As Boolean
        Get
            Return _Excento
        End Get
        Set(ByVal value As Boolean)
            _Excento = value
        End Set
    End Property
    Public Property IdFactura As String
        Get
            Return _IdFactura
        End Get
        Set(ByVal value As String)
            _IdFactura = value
        End Set
    End Property
    Public Property Indice As Integer
        Get
            Return _Indice
        End Get
        Set(ByVal value As Integer)
            _Indice = value
        End Set
    End Property
    Public Property PrecioUnitario As Double
        Get
            Return _PrecioUnitario
        End Get
        Set(ByVal value As Double)
            _PrecioUnitario = value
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
    Public Property UnidadMedida As String
        Get
            Return _UnidadMedida
        End Get
        Set(ByVal value As String)
            _UnidadMedida = value
        End Set
    End Property

    Public Property PrecioUnitarioUSD As Double
        Get
            Return _PrecioUnitarioUSD
        End Get
        Set(value As Double)
            _PrecioUnitarioUSD = value
        End Set
    End Property

    Public Property DescuentoValorUSD As Double
        Get
            Return _DescuentoValorUSD
        End Get
        Set(value As Double)
            _DescuentoValorUSD = value
        End Set
    End Property

    Public Property IdEmpresa As Integer
        Get
            Return _IdEmpresa
        End Get
        Set(value As Integer)
            _IdEmpresa = value
        End Set
    End Property

    Public Property IdEquipoProducto As String
        Get
            Return _IdEquipoProducto
        End Get
        Set(value As String)
            _IdEquipoProducto = value
        End Set
    End Property

    Public Property Cantidad As Double
        Get
            Return _Cantidad
        End Get
        Set(value As Double)
            _Cantidad = value
        End Set
    End Property

    Public Property DescuentoPorcentaje As Double
        Get
            Return _DescuentoPorcentaje
        End Get
        Set(value As Double)
            _DescuentoPorcentaje = value
        End Set
    End Property

    Public Property Regalia As Boolean
        Get
            Return _Regalia
        End Get
        Set(value As Boolean)
            _Regalia = value
        End Set
    End Property

    Public Property IdBodega As Integer
        Get
            Return _IdBodega
        End Get
        Set(value As Integer)
            _IdBodega = value
        End Set
    End Property

    Public Property IdCombo As String
        Get
            Return _IdCombo
        End Get
        Set(value As String)
            _IdCombo = value
        End Set
    End Property

    Public Property Combo As Boolean
        Get
            Return _Combo
        End Get
        Set(value As Boolean)
            _Combo = value
        End Set
    End Property

    Public Property Imprimible As Boolean
        Get
            Return _Imprimible
        End Get
        Set(value As Boolean)
            _Imprimible = value
        End Set
    End Property

    Public Property NombreProducto As String
        Get
            Return _NombreProducto
        End Get
        Set(value As String)
            _NombreProducto = value
        End Set
    End Property

    Public Property ComboDinamico As Boolean
        Get
            Return _ComboDinamico
        End Get
        Set(value As Boolean)
            _ComboDinamico = value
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
