Public Class efaCotizacion
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdCotizacion As String
    Private _IdVendedor As Integer
    Private _Descripcion As String
    Private _Fecha As String
    Private _Validez As Integer
    Private _FechaVencimiento As String
    Private _IdCliente As Integer
    Private _ClienteContado As String
    Private _IdBodega As Integer
    Private _SubTotal As Double
    Private _Descuento As Double
    Private _IVA As Double
    Private _TotalCotizacion As Double
    Private _SubTotalUSD As Double
    Private _DescuentoUSD As Double
    Private _IVAUSD As Double
    Private _TotalCotizacionUSD As Double
    Private _Anulada As Boolean
    Private _AnuladaPor As String
    Private _FechaAnulacion As String
    Private _TipoCambio As Double
    Private _TipoFactura As String
    Private _Moneda As String
    Private _Exportacion As Boolean
    Private _Gravado As Boolean
    Private _Excento As Boolean
    Private _Exonerado As Boolean
    Private _uc As String
    Private _IdDescuento As Integer
    Private _DescuentoGlobal As Double
#End Region

#Region "Constructor"
    Public Sub dFacturas()
        _IdEmpresa = 0
        _IdCotizacion = String.Empty
        IdVendedor = 0
        _Descripcion = String.Empty
        _Fecha = String.Empty
        _Validez = 0
        _FechaVencimiento = String.Empty
        _IdCliente = 0
        ClienteContado = String.Empty
        _IdBodega = 0
        _SubTotal = 0
        _Descuento = 0
        _IVA = 0
        _TotalCotizacion = 0
        _SubTotalUSD = 0
        _DescuentoUSD = 0
        _IVAUSD = 0
        _TotalCotizacionUSD = 0
        _Anulada = False
        _AnuladaPor = String.Empty
        _FechaAnulacion = String.Empty
        _TipoCambio = 0
        _TipoFactura = String.Empty
        _Moneda = String.Empty
        Exportacion = False
        Gravado = False
        Excento = False
        Exonerado = False
        _uc = String.Empty
        IdDescuento = 0
        DescuentoGlobal = 0.00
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
    Public Property Descuento As Double
        Get
            Return _Descuento
        End Get
        Set(ByVal value As Double)
            _Descuento = value
        End Set
    End Property
    Public Property Validez As Integer
        Get
            Return _Validez
        End Get
        Set(ByVal value As Integer)
            _Validez = value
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
    Public Property IdCliente As Integer
        Get
            Return _IdCliente
        End Get
        Set(ByVal value As Integer)
            _IdCliente = value
        End Set
    End Property
    Public Property IdCotizacion As String
        Get
            Return _IdCotizacion
        End Get
        Set(ByVal value As String)
            _IdCotizacion = value
        End Set
    End Property
    Public Property IVA As Double
        Get
            Return _IVA
        End Get
        Set(ByVal value As Double)
            _IVA = value
        End Set
    End Property
    Public Property SubTotal As Double
        Get
            Return _SubTotal
        End Get
        Set(ByVal value As Double)
            _SubTotal = value
        End Set
    End Property
    Public Property TotalCotizacion As Double
        Get
            Return _TotalCotizacion
        End Get
        Set(ByVal value As Double)
            _TotalCotizacion = value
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

    Public Property Descripcion As String
        Get
            Return _Descripcion
        End Get
        Set(value As String)
            _Descripcion = value
        End Set
    End Property

    Public Property FechaVencimiento As String
        Get
            Return _FechaVencimiento
        End Get
        Set(value As String)
            _FechaVencimiento = value
        End Set
    End Property

    Public Property SubTotalUSD As Double
        Get
            Return _SubTotalUSD
        End Get
        Set(value As Double)
            _SubTotalUSD = value
        End Set
    End Property

    Public Property DescuentoUSD As Double
        Get
            Return _DescuentoUSD
        End Get
        Set(value As Double)
            _DescuentoUSD = value
        End Set
    End Property

    Public Property IVAUSD As Double
        Get
            Return _IVAUSD
        End Get
        Set(value As Double)
            _IVAUSD = value
        End Set
    End Property

    Public Property TotalCotizacionUSD As Double
        Get
            Return _TotalCotizacionUSD
        End Get
        Set(value As Double)
            _TotalCotizacionUSD = value
        End Set
    End Property

    Public Property TipoCambio As Double
        Get
            Return _TipoCambio
        End Get
        Set(value As Double)
            _TipoCambio = value
        End Set
    End Property

    Public Property TipoFactura As String
        Get
            Return _TipoFactura
        End Get
        Set(value As String)
            _TipoFactura = value
        End Set
    End Property

    Public Property Moneda As String
        Get
            Return _Moneda
        End Get
        Set(value As String)
            _Moneda = value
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

    Public Property IdEmpresa As Integer
        Get
            Return _IdEmpresa
        End Get
        Set(value As Integer)
            _IdEmpresa = value
        End Set
    End Property

    Public Property IdVendedor As Integer
        Get
            Return _IdVendedor
        End Get
        Set(value As Integer)
            _IdVendedor = value
        End Set
    End Property

    Public Property Exportacion As Boolean
        Get
            Return _Exportacion
        End Get
        Set(value As Boolean)
            _Exportacion = value
        End Set
    End Property

    Public Property Gravado As Boolean
        Get
            Return _Gravado
        End Get
        Set(value As Boolean)
            _Gravado = value
        End Set
    End Property

    Public Property Excento As Boolean
        Get
            Return _Excento
        End Get
        Set(value As Boolean)
            _Excento = value
        End Set
    End Property

    Public Property Exonerado As Boolean
        Get
            Return _Exonerado
        End Get
        Set(value As Boolean)
            _Exonerado = value
        End Set
    End Property

    Public Property ClienteContado As String
        Get
            Return _ClienteContado
        End Get
        Set(value As String)
            _ClienteContado = value
        End Set
    End Property

    Public Property IdDescuento As Integer
        Get
            Return _IdDescuento
        End Get
        Set(value As Integer)
            _IdDescuento = value
        End Set
    End Property

    Public Property DescuentoGlobal As Double
        Get
            Return _DescuentoGlobal
        End Get
        Set(value As Double)
            _DescuentoGlobal = value
        End Set
    End Property
#End Region
End Class
