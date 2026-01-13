Public Class eActivoFijo
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdLoteActivo As Integer
    Private _Descripcion As String
    Private _FechaCompra As String
    Private _NumFactura As String
    Private _NumCheque As String
    Private _IdProveedor As Integer
    Private _FechaIngreso As String
    Private _Moneda As String
    Private _TasaCambio As Double
    Private _SubTotalCordoba As Double
    Private _IVACordoba As Double
    Private _TotalCordoba As Double
    Private _SubTotalUSD As Double
    Private _IVAUSD As Double
    Private _TotalUSD As Double
    Private _CargaInicial As Boolean
    Private _uc As String
#End Region

#Region "Constructor"
    Public Sub dActivoFijo()
        _IdEmpresa = 0
        _IdLoteActivo = 0
        _Descripcion = String.Empty
        _FechaCompra = String.Empty
        _NumFactura = String.Empty
        _NumCheque = String.Empty
        _IdProveedor = 0
        _FechaIngreso = String.Empty
        _Moneda = String.Empty
        _TasaCambio = 0
        _SubTotalCordoba = 0
        _IVACordoba = 0
        _TotalCordoba = 0
        _SubTotalUSD = 0
        _IVAUSD = 0
        _TotalUSD = 0
        CargaInicial = False
        _uc = String.Empty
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

    Public Property IdLoteActivo() As Integer
        Get
            Return _IdLoteActivo
        End Get
        Set(ByVal value As Integer)
            _IdLoteActivo = value
        End Set
    End Property

    Public Property Descripcion() As String
        Get
            Return _Descripcion
        End Get
        Set(ByVal value As String)
            _Descripcion = value
        End Set
    End Property
    Public Property FechaCompra() As String
        Get
            Return _FechaCompra
        End Get
        Set(ByVal value As String)
            _FechaCompra = value
        End Set
    End Property
    Public Property NumFactura() As String
        Get
            Return _NumFactura
        End Get
        Set(ByVal value As String)
            _NumFactura = value
        End Set
    End Property
    Public Property NumCheque() As String
        Get
            Return _NumCheque
        End Get
        Set(ByVal value As String)
            _NumCheque = value
        End Set
    End Property
    Public Property IdProveedor() As Integer
        Get
            Return _IdProveedor
        End Get
        Set(ByVal value As Integer)
            _IdProveedor = value
        End Set
    End Property
    Public Property FechaIngreso() As String
        Get
            Return _FechaIngreso
        End Get
        Set(ByVal value As String)
            _FechaIngreso = value
        End Set
    End Property
    Public Property Moneda() As String
        Get
            Return _Moneda
        End Get
        Set(ByVal value As String)
            _Moneda = value
        End Set
    End Property
    Public Property TasaCambio() As Double
        Get
            Return _TasaCambio
        End Get
        Set(ByVal value As Double)
            _TasaCambio = value
        End Set
    End Property
    Public Property SubTotalCordoba() As Double
        Get
            Return _SubTotalCordoba
        End Get
        Set(ByVal value As Double)
            _SubTotalCordoba = value
        End Set
    End Property
    Public Property IVACordoba() As Double
        Get
            Return _IVACordoba
        End Get
        Set(ByVal value As Double)
            _IVACordoba = value
        End Set
    End Property
    Public Property TotalCordoba() As Double
        Get
            Return _TotalCordoba
        End Get
        Set(ByVal value As Double)
            _TotalCordoba = value
        End Set
    End Property
    Public Property SubTotalUSD() As Double
        Get
            Return _SubTotalUSD
        End Get
        Set(ByVal value As Double)
            _SubTotalUSD = value
        End Set
    End Property
    Public Property IVAUSD() As Double
        Get
            Return _IVAUSD
        End Get
        Set(ByVal value As Double)
            _IVAUSD = value
        End Set
    End Property
    Public Property TotalUSD() As Double
        Get
            Return _TotalUSD
        End Get
        Set(ByVal value As Double)
            _TotalUSD = value
        End Set
    End Property
    Public Property uc() As String
        Get
            Return _uc
        End Get
        Set(ByVal value As String)
            _uc = value
        End Set
    End Property

    Public Property CargaInicial As Boolean
        Get
            Return _CargaInicial
        End Get
        Set(value As Boolean)
            _CargaInicial = value
        End Set
    End Property

#End Region
End Class