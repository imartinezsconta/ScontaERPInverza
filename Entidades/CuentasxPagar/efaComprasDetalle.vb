Public Class efaComprasDetalle
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdCompra As String
    Private _NoFactura As String
    Private _Linea As Integer
    Private _CuentaContable As String
    Private _NombreCuenta As String
    Private _IdCentroCosto As Integer
    Private _Documento As String
    Private _DebeCordobas As Double
    Private _DebeDolares As Double
    Private _HaberCordobas As Double
    Private _HaberDolares As Double
    Private _uc As String
    Private _um As String
    Private _IdTipoPoliza As Integer
    Private _NumeroPoliza As String
    Private _IdRetencion As Integer
    Private _RUC As String
    Private _RazonSocial As String
    Private _Factura As String
    Private _SubTotal As Double
    Private _FechaEmision As Date
#End Region

#Region "Constructor"
    Public Sub dfaComprasDetalle()
        IdEmpresa = 0
        IdCompra = String.Empty
        NoFactura = String.Empty
        Linea = 0
        CuentaContable = String.Empty
        NumeroPoliza = String.Empty
        NombreCuenta = String.Empty
        IdCentroCosto = 0
        IdTipoPoliza = 0
        Documento = String.Empty
        DebeCordobas = 0
        DebeDolares = 0
        HaberCordobas = 0
        HaberDolares = 0
        Uc = String.Empty
        Um = String.Empty
        IdRetencion = 0
        RUC = String.Empty
        RazonSocial = String.Empty
        Factura = String.Empty
        SubTotal = 0.00
        FechaEmision = Now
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

    Public Property NumeroPoliza As String
        Get
            Return _NumeroPoliza
        End Get
        Set(value As String)
            _NumeroPoliza = value
        End Set
    End Property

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

    Public Property Linea As Integer
        Get
            Return _Linea
        End Get
        Set(value As Integer)
            _Linea = value
        End Set
    End Property

    Public Property IdTipoPoliza As Integer
        Get
            Return _IdTipoPoliza
        End Get
        Set(value As Integer)
            _IdTipoPoliza = value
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

    Public Property NombreCuenta As String
        Get
            Return _NombreCuenta
        End Get
        Set(value As String)
            _NombreCuenta = value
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

    Public Property DebeCordobas As Double
        Get
            Return _DebeCordobas
        End Get
        Set(value As Double)
            _DebeCordobas = value
        End Set
    End Property

    Public Property DebeDolares As Double
        Get
            Return _DebeDolares
        End Get
        Set(value As Double)
            _DebeDolares = value
        End Set
    End Property

    Public Property HaberCordobas As Double
        Get
            Return _HaberCordobas
        End Get
        Set(value As Double)
            _HaberCordobas = value
        End Set
    End Property

    Public Property HaberDolares As Double
        Get
            Return _HaberDolares
        End Get
        Set(value As Double)
            _HaberDolares = value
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

    Public Property Documento As String
        Get
            Return _Documento
        End Get
        Set(value As String)
            _Documento = value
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

    Public Property RUC As String
        Get
            Return _RUC
        End Get
        Set(value As String)
            _RUC = value
        End Set
    End Property

    Public Property RazonSocial As String
        Get
            Return _RazonSocial
        End Get
        Set(value As String)
            _RazonSocial = value
        End Set
    End Property

    Public Property Factura As String
        Get
            Return _Factura
        End Get
        Set(value As String)
            _Factura = value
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

    Public Property FechaEmision As Date
        Get
            Return _FechaEmision
        End Get
        Set(value As Date)
            _FechaEmision = value
        End Set
    End Property
#End Region
End Class
