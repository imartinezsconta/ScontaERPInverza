Public Class efaFacturas
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdFactura As String
    Private _NoFactura As String
    Private _IdVendedor As Integer
    Private _Descripcion As String
    Private _Fecha As String
    Private _Credito As Boolean
    Private _DiasCredito As Integer
    Private _FechaVencimiento As String
    Private _IdCliente As Integer
    Private _ClienteContado As String
    Private _IdBodega As Integer
    Private _SubTotal As Double
    Private _Descuento As Double
    Private _IVA As Double
    Private _TotalFactura As Double
    Private _SubTotalUSD As Double
    Private _DescuentoUSD As Double
    Private _IVAUSD As Double
    Private _TotalFacturaUSD As Double
    Private _Aplicada As Boolean
    Private _Contabilizada As Boolean
    Private _IdAsientoContable As String
    Private _Anulada As Boolean
    Private _AnuladaPor As String
    Private _FechaAnulacion As String
    Private _FechaPago As String
    Private _Pagada As Boolean
    Private _TipoCambio As Double
    Private _TipoFactura As String
    Private _Moneda As String
    Private _Exportacion As Boolean
    Private _Gravado As Boolean
    Private _Excento As Boolean
    Private _Exonerado As Boolean
    Private _IdDescuento As Integer
    Private _DescuentoGlobal As Double
    Private _uc As String
#End Region

#Region "Constructor"
    Public Sub dFacturas()
        _IdEmpresa = 0
        _IdFactura = String.Empty
        _NoFactura = String.Empty
        IdVendedor = 0
        _Descripcion = String.Empty
        _Fecha = String.Empty
        _Credito = False
        _DiasCredito = 0
        _FechaVencimiento = String.Empty
        _IdCliente = 0
        ClienteContado = String.Empty
        _IdBodega = 0
        _SubTotal = 0
        _Descuento = 0
        _IVA = 0
        _TotalFactura = 0
        _SubTotalUSD = 0
        _DescuentoUSD = 0
        _IVAUSD = 0
        _TotalFacturaUSD = 0
        _Aplicada = False
        _Contabilizada = False
        _IdAsientoContable = String.Empty
        _Anulada = False
        _AnuladaPor = String.Empty
        _FechaAnulacion = String.Empty
        _FechaPago = String.Empty
        _Pagada = False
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
    Public Property Aplicada As Boolean
        Get
            Return _Aplicada
        End Get
        Set(ByVal value As Boolean)
            _Aplicada = value
        End Set
    End Property
    Public Property Contabilizada As Boolean
        Get
            Return _Contabilizada
        End Get
        Set(ByVal value As Boolean)
            _Contabilizada = value
        End Set
    End Property
    Public Property Credito As Boolean
        Get
            Return _Credito
        End Get
        Set(ByVal value As Boolean)
            _Credito = value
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
    Public Property DiasCredito As Integer
        Get
            Return _DiasCredito
        End Get
        Set(ByVal value As Integer)
            _DiasCredito = value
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
    Public Property IdAsientoContable As String
        Get
            Return _IdAsientoContable
        End Get
        Set(ByVal value As String)
            _IdAsientoContable = value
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
    Public Property IdFactura As String
        Get
            Return _IdFactura
        End Get
        Set(ByVal value As String)
            _IdFactura = value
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
    Public Property TotalFactura As Double
        Get
            Return _TotalFactura
        End Get
        Set(ByVal value As Double)
            _TotalFactura = value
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

    Public Property NoFactura As String
        Get
            Return _NoFactura
        End Get
        Set(value As String)
            _NoFactura = value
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

    Public Property TotalFacturaUSD As Double
        Get
            Return _TotalFacturaUSD
        End Get
        Set(value As Double)
            _TotalFacturaUSD = value
        End Set
    End Property

    Public Property FechaPago As String
        Get
            Return _FechaPago
        End Get
        Set(value As String)
            _FechaPago = value
        End Set
    End Property

    Public Property Pagada As Boolean
        Get
            Return _Pagada
        End Get
        Set(value As Boolean)
            _Pagada = value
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

    Public Property DescuentoGlobal As Double
        Get
            Return _DescuentoGlobal
        End Get
        Set(value As Double)
            _DescuentoGlobal = value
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
#End Region
End Class
