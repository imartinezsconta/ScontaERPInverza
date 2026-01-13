Public Class efaFacturasDetalleFormaPago
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _Linea As Integer
    Private _IdFactura As String
    Private _NoFactura As String
    Private _IdCliente As Integer
    Private _IdCaja As Integer
    Private _IdFormaPago As Integer
    Private _Descripcion As String
    Private _TarjetaHabiente As String
    Private _NoTarjeta As String
    Private _Vencimiento As String
    Private _Referencia As String
    Private _ValorCordobas As Double
    Private _ValorDolares As Double
    Private _TCOficial As Double
    Private _TCCompra As Double
    Private _TCVenta As Double
    Private _MonedaOrigen As String
    Private _Moneda As String
    Private _Arqueada As Boolean
    Private _IdArqueo As Integer
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dcaROCDetalleFormaPago()
        IdEmpresa = 0
        Linea = 0
        IdFactura = String.Empty
        NoFactura = String.Empty
        IdCliente = 0
        IdCaja = 0
        IdFormaPago = 0
        Descripcion = String.Empty
        TarjetaHabiente = String.Empty
        NoTarjeta = String.Empty
        Vencimiento = String.Empty
        Referencia = String.Empty
        ValorCordobas = 0
        ValorDolares = 0
        TCOficial = 0
        TCVenta = 0
        _TCCompra = 0
        MonedaOrigen = String.Empty
        Moneda = String.Empty
        Arqueada = False
        IdArqueo = 0
        Uc = String.Empty
        Um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdEmpresa As Integer
        Get
            Return _IdEmpresa
        End Get
        Set(value As Integer)
            _IdEmpresa = value
        End Set
    End Property

    Public Property IdCliente As Integer
        Get
            Return _IdCliente
        End Get
        Set(value As Integer)
            _IdCliente = value
        End Set
    End Property

    Public Property IdCaja As Integer
        Get
            Return _IdCaja
        End Get
        Set(value As Integer)
            _IdCaja = value
        End Set
    End Property

    Public Property IdFormaPago As Integer
        Get
            Return _IdFormaPago
        End Get
        Set(value As Integer)
            _IdFormaPago = value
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

    Public Property ValorCordobas As Double
        Get
            Return _ValorCordobas
        End Get
        Set(value As Double)
            _ValorCordobas = value
        End Set
    End Property

    Public Property ValorDolares As Double
        Get
            Return _ValorDolares
        End Get
        Set(value As Double)
            _ValorDolares = value
        End Set
    End Property

    Public Property TCOficial As Double
        Get
            Return _TCOficial
        End Get
        Set(value As Double)
            _TCOficial = value
        End Set
    End Property

    Public Property TCCompra As Double
        Get
            Return _TCCompra
        End Get
        Set(value As Double)
            _TCCompra = value
        End Set
    End Property

    Public Property Uc As String
        Get
            Return _uc
        End Get
        Set(value As String)
            _uc = value
        End Set
    End Property

    Public Property Um As String
        Get
            Return _um
        End Get
        Set(value As String)
            _um = value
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

    Public Property Arqueada As Boolean
        Get
            Return _Arqueada
        End Get
        Set(value As Boolean)
            _Arqueada = value
        End Set
    End Property

    Public Property IdArqueo As Integer
        Get
            Return _IdArqueo
        End Get
        Set(value As Integer)
            _IdArqueo = value
        End Set
    End Property

    Public Property TarjetaHabiente As String
        Get
            Return _TarjetaHabiente
        End Get
        Set(value As String)
            _TarjetaHabiente = value
        End Set
    End Property

    Public Property NoTarjeta As String
        Get
            Return _NoTarjeta
        End Get
        Set(value As String)
            _NoTarjeta = value
        End Set
    End Property

    Public Property Vencimiento As String
        Get
            Return _Vencimiento
        End Get
        Set(value As String)
            _Vencimiento = value
        End Set
    End Property

    Public Property Referencia As String
        Get
            Return _Referencia
        End Get
        Set(value As String)
            _Referencia = value
        End Set
    End Property

    Public Property Linea As Integer
        Get
            Return _Linea
        End Get
        Set(value As Integer)
            _Linea = value
        End Set
    End Property

    Public Property TCVenta As Double
        Get
            Return _TCVenta
        End Get
        Set(value As Double)
            _TCVenta = value
        End Set
    End Property

    Public Property MonedaOrigen As String
        Get
            Return _MonedaOrigen
        End Get
        Set(value As String)
            _MonedaOrigen = value
        End Set
    End Property

    Public Property IdFactura As String
        Get
            Return _IdFactura
        End Get
        Set(value As String)
            _IdFactura = value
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
#End Region
End Class
