Public Class eFacturas
#Region "Atributos"
    Private _IdFactura As String
    Private _Fecha As String
    Private _IdCliente As Integer
    Private _SubTotal As Double
    Private _Descuento As Double
    Private _IVA As Double
    Private _TotalFactura As Double
    Private _Credito As Boolean
    Private _DiasCredito As Integer
    Private _Aplicada As Boolean
    Private _Contabilizada As Boolean
    Private _IdAsientoContable As String
    Private _Anulada As Boolean
    Private _AnuladaPor As String
    Private _FechaAnulacion As String
    Private _IdBodega As Integer
    Private _Transporte As Boolean
    Private _Entregada As Boolean
    Private _FechaEntrega As String
    Private _DireccionEntrega As String
    Private _uc As String
#End Region

#Region "Constructor"
    Public Sub dFacturas()
        _IdFactura = String.Empty
        _Fecha = String.Empty
        _IdCliente = 0
        _SubTotal = 0
        _Descuento = 0
        _IVA = 0
        _TotalFactura = 0
        _Credito = False
        _DiasCredito = 0
        _Aplicada = False
        _Contabilizada = False
        _IdAsientoContable = String.Empty
        _Anulada = False
        _AnuladaPor = String.Empty
        _FechaAnulacion = String.Empty
        _IdBodega = 0
        _Transporte = False
        _Entregada = False
        _FechaEntrega = String.Empty
        _DireccionEntrega = String.Empty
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
    Public Property DireccionEntrega As String
        Get
            Return _DireccionEntrega
        End Get
        Set(ByVal value As String)
            _DireccionEntrega = value
        End Set
    End Property
    Public Property Entregada As Boolean
        Get
            Return _Entregada
        End Get
        Set(ByVal value As Boolean)
            _Entregada = value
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
    Public Property FechaEntrega As String
        Get
            Return _FechaEntrega
        End Get
        Set(ByVal value As String)
            _FechaEntrega = value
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
    Public Property Transporte As Boolean
        Get
            Return _Transporte
        End Get
        Set(ByVal value As Boolean)
            _Transporte = value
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
#End Region
End Class
