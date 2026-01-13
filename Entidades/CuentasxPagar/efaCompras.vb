Public Class efaCompras
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdCompra As String
    Private _NoFactura As String
    Private _TipoCompra As String
    Private _Fecha As String
    Private _FechaEmision As String
    Private _Credito As Boolean
    Private _DiasCredito As Integer
    Private _FechaVencimiento As String
    Private _IdProveedor As String
    Private _IdProyecto As Integer
    Private _Descripcion As String
    Private _TasaCambio As Double
    Private _SubTotal As Double
    Private _SubTotalDolares As Double
    Private _IVA As Double
    Private _IVADolares As Double
    Private _IdRetencion As Integer
    Private _IR As Double
    Private _IRDolares As Double
    Private _RetencionAlcaldia As Double
    Private _RetencionAlcaldiaDolares As Double
    Private _ValorCordobas As Double
    Private _ValorCordobasPagados As Double
    Private _ValorDolares As Double
    Private _ValorDolaresPagados As Double
    Private _Moneda As String
    Private _Renglon As Integer
    Private _IdCentroCosto As Integer
    Private _uc As String
    Private _um As String
    Private _Poliza As Boolean
    Private _IdEncargado As Integer

#End Region

#Region "Constructor"
    Public Sub dCompras()
        IdEmpresa = 0
        IdCompra = String.Empty
        NoFactura = String.Empty
        TipoCompra = String.Empty
        Fecha = String.Empty
        FechaEmision = String.Empty
        Credito = False
        DiasCredito = 0
        FechaVencimiento = String.Empty
        IdProveedor = String.Empty
        TasaCambio = 0
        SubTotal = 0
        SubTotalDolares = 0
        IVA = 0
        IVADolares = 0
        IdRetencion = 0
        IR = 0
        IdCentroCosto = 0
        IRDolares = 0
        RetencionAlcaldia = 0
        RetencionAlcaldiaDolares = 0
        ValorCordobas = 0
        ValorCordobasPagados = 0
        ValorDolares = 0
        ValorDolaresPagados = 0
        Moneda = String.Empty
        Renglon = 0
        Uc = String.Empty
        Um = String.Empty
        Poliza = False
        IdEncargado = 0

    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdCompra As String
        Get
            Return _IdCompra
        End Get
        Set(value As String)
            _IdCompra = value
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

    Public Property TipoCompra As String
        Get
            Return _TipoCompra
        End Get
        Set(value As String)
            _TipoCompra = value
        End Set
    End Property

    Public Property Fecha As String
        Get
            Return _Fecha
        End Get
        Set(value As String)
            _Fecha = value
        End Set
    End Property

    Public Property Credito As Boolean
        Get
            Return _Credito
        End Get
        Set(value As Boolean)
            _Credito = value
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

    Public Property DiasCredito As Integer
        Get
            Return _DiasCredito
        End Get
        Set(value As Integer)
            _DiasCredito = value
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

    Public Property IdProveedor As String
        Get
            Return _IdProveedor
        End Get
        Set(value As String)
            _IdProveedor = value
        End Set
    End Property

    Public Property IdProyecto As Integer
        Get
            Return _IdProyecto
        End Get
        Set(value As Integer)
            _IdProyecto = value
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

    Public Property TasaCambio As Double
        Get
            Return _TasaCambio
        End Get
        Set(value As Double)
            _TasaCambio = value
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

    Public Property ValorCordobasPagados As Double
        Get
            Return _ValorCordobasPagados
        End Get
        Set(value As Double)
            _ValorCordobasPagados = value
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

    Public Property ValorDolaresPagados As Double
        Get
            Return _ValorDolaresPagados
        End Get
        Set(value As Double)
            _ValorDolaresPagados = value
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

    Public Property SubTotal As Double
        Get
            Return _SubTotal
        End Get
        Set(value As Double)
            _SubTotal = value
        End Set
    End Property

    Public Property SubTotalDolares As Double
        Get
            Return _SubTotalDolares
        End Get
        Set(value As Double)
            _SubTotalDolares = value
        End Set
    End Property

    Public Property IVA As Double
        Get
            Return _IVA
        End Get
        Set(value As Double)
            _IVA = value
        End Set
    End Property

    Public Property IVADolares As Double
        Get
            Return _IVADolares
        End Get
        Set(value As Double)
            _IVADolares = value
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

    Public Property IR As Double
        Get
            Return _IR
        End Get
        Set(value As Double)
            _IR = value
        End Set
    End Property

    Public Property IRDolares As Double
        Get
            Return _IRDolares
        End Get
        Set(value As Double)
            _IRDolares = value
        End Set
    End Property

    Public Property IdRetencion As Integer
        Get
            Return _IdRetencion
        End Get
        Set(value As Integer)
            _IdRetencion = value
        End Set
    End Property

    Public Property RetencionAlcaldia As Double
        Get
            Return _RetencionAlcaldia
        End Get
        Set(value As Double)
            _RetencionAlcaldia = value
        End Set
    End Property

    Public Property RetencionAlcaldiaDolares As Double
        Get
            Return _RetencionAlcaldiaDolares
        End Get
        Set(value As Double)
            _RetencionAlcaldiaDolares = value
        End Set
    End Property

    Public Property FechaEmision As String
        Get
            Return _FechaEmision
        End Get
        Set(value As String)
            _FechaEmision = value
        End Set
    End Property

    Public Property Renglon As Integer
        Get
            Return _Renglon
        End Get
        Set(value As Integer)
            _Renglon = value
        End Set
    End Property

    Public Property Poliza As Boolean
        Get
            Return _Poliza
        End Get
        Set(value As Boolean)
            _Poliza = value
        End Set
    End Property

    Public Property IdEncargado As Integer
        Get
            Return _IdEncargado
        End Get
        Set(value As Integer)
            _IdEncargado = value
        End Set
    End Property

#End Region

End Class
