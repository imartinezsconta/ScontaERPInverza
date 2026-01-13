Public Class eEntradas
#Region "Atributos"
    Private _IdEntrada As String
    Private _IdEmpresa As Integer
    Private _Fecha As String
    Private _NumeroReferencia As String
    Private _OrdenCompra As String
    Private _FechaFactura As String
    Private _RecibidoPor As String
    Private _IdBodega As Integer
    Private _Descripcion As String
    Private _IdProveedor As String
    Private _IdProyecto As Integer
    Private _IdCliente As Integer
    Private _SubTotal As Double
    Private _Descuento As Double
    Private _IVA As Double
    Private _TotalEntrada As Double
    Private _TasaCambio As Double
    Private _SubTotalD As Double
    Private _DescuentoD As Double
    Private _IVAD As Double
    Private _TotalEntradaD As Double
    Private _ContactoCompra As String
    Private _TipoEntrada As String
    Private _Credito As Boolean
    Private _DiasCredito As Integer
    Private _Aplicada As Boolean
    Private _Contabilizada As Boolean
    Private _IdAsientoContable As String
    Private _Anulada As Boolean
    Private _AnuladaPor As String
    Private _FechaAnulacion As String
    Private _uc As String
    Private _DescuentoGeneral As Boolean
    Private _DescuentoGeneralValor As Double
    Private _Moneda As String
    Private _RetencionIR As Integer
    Private _RetencionAL As Integer
    Private _CuentaContable As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dEntradas()
        _IdEmpresa = 0
        _IdEntrada = String.Empty
        _Fecha = String.Empty
        _NumeroReferencia = String.Empty
        _OrdenCompra = String.Empty
        _FechaFactura = String.Empty
        _RecibidoPor = String.Empty
        _IdBodega = 0
        _Descripcion = String.Empty
        _IdProveedor = String.Empty
        _IdProyecto = 0
        _IdCliente = 0
        _SubTotal = 0
        _Descuento = 0
        _IVA = 0
        _TotalEntrada = 0
        TasaCambio = 0
        SubTotalD = 0
        DescuentoD = 0
        IVAD = 0
        TotalEntradaD = 0
        _ContactoCompra = String.Empty
        _TipoEntrada = String.Empty
        _Credito = False
        _DiasCredito = 0
        _Aplicada = False
        _Contabilizada = False
        _IdAsientoContable = String.Empty
        _Anulada = False
        _AnuladaPor = String.Empty
        _FechaAnulacion = String.Empty
        _uc = String.Empty
        _DescuentoGeneral = False
        _DescuentoGeneralValor = 0
        Moneda = String.Empty
        RetencionAL = 0
        RetencionIR = 0
        CuentaContable = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property Contabilizada As Boolean
        Get
            Return _Contabilizada
        End Get
        Set(ByVal value As Boolean)
            _Contabilizada = value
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
    Public Property DescuentoGeneral As Boolean
        Get
            Return _DescuentoGeneral
        End Get
        Set(ByVal value As Boolean)
            _DescuentoGeneral = value
        End Set
    End Property
    Public Property DescuentoGeneralValor As Double
        Get
            Return _DescuentoGeneralValor
        End Get
        Set(ByVal value As Double)
            _DescuentoGeneralValor = value
        End Set
    End Property
    Public Property FechaFactura As String
        Get
            Return _FechaFactura
        End Get
        Set(ByVal value As String)
            _FechaFactura = value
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
    Public Property IdBodega As Integer
        Get
            Return _IdBodega
        End Get
        Set(ByVal value As Integer)
            _IdBodega = value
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
    Public Property IdEntrada As String
        Get
            Return _IdEntrada
        End Get
        Set(ByVal value As String)
            _IdEntrada = value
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
    Public Property IdProyecto As Integer
        Get
            Return _IdProyecto
        End Get
        Set(ByVal value As Integer)
            _IdProyecto = value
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
    Public Property NumeroReferencia As String
        Get
            Return _NumeroReferencia
        End Get
        Set(ByVal value As String)
            _NumeroReferencia = value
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
    Public Property IdProveedor As String
        Get
            Return _IdProveedor
        End Get
        Set(ByVal value As String)
            _IdProveedor = value
        End Set
    End Property
    Public Property ContactoCompra As String
        Get
            Return _ContactoCompra
        End Get
        Set(ByVal value As String)
            _ContactoCompra = value
        End Set
    End Property
    Public Property OrdenCompra As String
        Get
            Return _OrdenCompra
        End Get
        Set(ByVal value As String)
            _OrdenCompra = value
        End Set
    End Property
    Public Property RecibidoPor As String
        Get
            Return _RecibidoPor
        End Get
        Set(ByVal value As String)
            _RecibidoPor = value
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
    Public Property TipoEntrada As String
        Get
            Return _TipoEntrada
        End Get
        Set(ByVal value As String)
            _TipoEntrada = value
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
    Public Property DiasCredito As Integer
        Get
            Return _DiasCredito
        End Get
        Set(ByVal value As Integer)
            _DiasCredito = value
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
    Public Property AnuladaPor As String
        Get
            Return _AnuladaPor
        End Get
        Set(ByVal value As String)
            _AnuladaPor = value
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

    Public Property IdEmpresa As Integer
        Get
            Return _IdEmpresa
        End Get
        Set(ByVal value As Integer)
            _IdEmpresa = value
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

    Public Property SubTotalD As Double
        Get
            Return _SubTotalD
        End Get
        Set(value As Double)
            _SubTotalD = value
        End Set
    End Property

    Public Property DescuentoD As Double
        Get
            Return _DescuentoD
        End Get
        Set(value As Double)
            _DescuentoD = value
        End Set
    End Property

    Public Property IVAD As Double
        Get
            Return _IVAD
        End Get
        Set(value As Double)
            _IVAD = value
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

    Public Property Moneda As String
        Get
            Return _Moneda
        End Get
        Set(value As String)
            _Moneda = value
        End Set
    End Property

    Public Property RetencionIR As Integer
        Get
            Return _RetencionIR
        End Get
        Set(value As Integer)
            _RetencionIR = value
        End Set
    End Property

    Public Property RetencionAL As Integer
        Get
            Return _RetencionAL
        End Get
        Set(value As Integer)
            _RetencionAL = value
        End Set
    End Property

    Public Property CuentaContable As String
        Get
            Return _CuentaContable
        End Get
        Set(value As String)
            _CuentaContable = value
        End Set
    End Property
#End Region

End Class
