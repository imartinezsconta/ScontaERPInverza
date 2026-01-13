Public Class e_cAsientoDetalle
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdAsiento As String
    Private _Id As Integer
    Private _Cuenta As String
    Private _IdCentroCosto As Integer
    Private _Documento As String
    Private _RUC As String
    Private _RazonSocial As String
    Private _Factura As String
    Private _SubTotalFactura As Double
    Private _FechaEmision As String
    Private _IdRetencion As Integer
    Private _DebeCOR As Double
    Private _HaberCOR As Double
    Private _DebeUSD As Double
    Private _HaberUSD As Double
    Private _Aplicado As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub c_cAsientoDetalle()
        _IdEmpresa = 0
        _IdAsiento = String.Empty
        _Id = 0
        _Cuenta = String.Empty
        IdCentroCosto = 0
        _Documento = String.Empty
        RUC = String.Empty
        RazonSocial = String.Empty
        Factura = String.Empty
        SubTotalFactura = 0
        FechaEmision = String.Empty
        IdRetencion = 0
        _DebeCOR = 0
        _HaberCOR = 0
        _DebeUSD = 0
        _HaberUSD = 0
        _Aplicado = False
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdEmpresa() As Integer
        Get
            Return _IdEmpresa
        End Get
        Set(ByVal value As Integer)
            _IdEmpresa = value
        End Set
    End Property
    Public Property IdAsiento() As String
        Get
            Return _IdAsiento
        End Get
        Set(ByVal value As String)
            _IdAsiento = value
        End Set
    End Property
    Public Property Id As Integer
        Get
            Return _Id
        End Get
        Set(ByVal value As Integer)
            _Id = value
        End Set
    End Property
    Public Property Cuenta() As String
        Get
            Return _Cuenta
        End Get
        Set(ByVal value As String)
            _Cuenta = value
        End Set
    End Property
    Public Property Documento() As String
        Get
            Return _Documento
        End Get
        Set(ByVal value As String)
            _Documento = value
        End Set
    End Property
    Public Property DebeCOR() As Double
        Get
            Return _DebeCOR
        End Get
        Set(ByVal value As Double)
            _DebeCOR = value
        End Set
    End Property
    Public Property HaberCOR() As Double
        Get
            Return _HaberCOR
        End Get
        Set(ByVal value As Double)
            _HaberCOR = value
        End Set
    End Property
    Public Property DebeUSD() As Double
        Get
            Return _DebeUSD
        End Get
        Set(ByVal value As Double)
            _DebeUSD = value
        End Set
    End Property
    Public Property HaberUSD() As Double
        Get
            Return _HaberUSD
        End Get
        Set(ByVal value As Double)
            _HaberUSD = value
        End Set
    End Property
    Public Property Aplicado() As Boolean
        Get
            Return _Aplicado
        End Get
        Set(ByVal value As Boolean)
            _Aplicado = value
        End Set
    End Property
    Public Property Uc() As String
        Get
            Return _uc
        End Get
        Set(ByVal value As String)
            _uc = value
        End Set
    End Property
    Public Property Um() As String
        Get
            Return _um
        End Get
        Set(ByVal value As String)
            _um = value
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

    Public Property SubTotalFactura As Double
        Get
            Return _SubTotalFactura
        End Get
        Set(value As Double)
            _SubTotalFactura = value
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

    Public Property IdCentroCosto As Integer
        Get
            Return _IdCentroCosto
        End Get
        Set(value As Integer)
            _IdCentroCosto = value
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
#End Region
End Class
