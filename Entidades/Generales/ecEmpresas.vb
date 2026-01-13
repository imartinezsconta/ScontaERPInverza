Public Class ecEmpresas
#Region "Atributos"
    Private _IdCliente As Integer
    Private _IdEmpresa As Integer
    Private _IdClasificacion As Integer
    Private _RUC As String
    Private _Cedula As String
    Private _RazonSocial As String
    Private _Direccion As String
    Private _Telefono As String
    Private _GerenteGeneral As String
    Private _FactorIR As Double
    Private _Logo As Byte()
    Private _ImpresionVoucher As Boolean
    Private _AutorizacionDGI As String
    Private _NivelAF As Integer
    Private _uc As String
    Private _um As String
    Private _UtilizaCC As Boolean
    Private _Servicios As Boolean
    Private _AltoLogo As Double
    Private _AnchoLogo As Double
    Private _RegistraVehiculos As Boolean
    Private _CostoAdministrativo As Double
    Private _MargenUtilidad As Double
    Private _NombreCheque As String
#End Region

#Region "Constructor"
    Public Sub c_cEmpresas()
        IdCliente = 0
        _IdEmpresa = 0
        _IdClasificacion = 0
        _RUC = String.Empty
        _Cedula = String.Empty
        _RazonSocial = String.Empty
        _Direccion = String.Empty
        _Telefono = String.Empty
        _GerenteGeneral = String.Empty
        _FactorIR = 0
        _Logo = Nothing
        ImpresionVoucher = False
        AutorizacionDGI = String.Empty
        NivelAF = 0
        _uc = String.Empty
        _um = String.Empty
        UtilizaCC = False
        Servicios = False
        AltoLogo = 0
        AnchoLogo = 0
        RegistraVehiculos = False
        CostoAdministrativo = 0
        MargenUtilidad = 0
        NombreCheque = String.Empty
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
    Public Property IdClasificacion() As Integer
        Get
            Return _IdClasificacion
        End Get
        Set(ByVal value As Integer)
            _IdClasificacion = value
        End Set
    End Property
    Public Property RUC() As String
        Get
            Return _RUC
        End Get
        Set(ByVal value As String)
            _RUC = value
        End Set
    End Property
    Public Property Cedula() As String
        Get
            Return _Cedula
        End Get
        Set(ByVal value As String)
            _Cedula = value
        End Set
    End Property
    Public Property RazonSocial() As String
        Get
            Return _RazonSocial
        End Get
        Set(ByVal value As String)
            _RazonSocial = value
        End Set
    End Property
    Public Property Direccion() As String
        Get
            Return _Direccion
        End Get
        Set(ByVal value As String)
            _Direccion = value
        End Set
    End Property
    Public Property Telefono() As String
        Get
            Return _Telefono
        End Get
        Set(ByVal value As String)
            _Telefono = value
        End Set
    End Property
    Public Property GerenteGeneral() As String
        Get
            Return _GerenteGeneral
        End Get
        Set(ByVal value As String)
            _GerenteGeneral = value
        End Set
    End Property
    Public Property FactorIR() As Double
        Get
            Return _FactorIR
        End Get
        Set(ByVal value As Double)
            _FactorIR = value
        End Set
    End Property
    Public Property Logo() As Byte()
        Get
            Return _Logo
        End Get
        Set(ByVal value As Byte())
            _Logo = value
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

    Public Property IdCliente As Integer
        Get
            Return _IdCliente
        End Get
        Set(value As Integer)
            _IdCliente = value
        End Set
    End Property

    Public Property ImpresionVoucher As Boolean
        Get
            Return _ImpresionVoucher
        End Get
        Set(value As Boolean)
            _ImpresionVoucher = value
        End Set
    End Property

    Public Property AutorizacionDGI As String
        Get
            Return _AutorizacionDGI
        End Get
        Set(value As String)
            _AutorizacionDGI = value
        End Set
    End Property

    Public Property NivelAF As Integer
        Get
            Return _NivelAF
        End Get
        Set(value As Integer)
            _NivelAF = value
        End Set
    End Property

    Public Property UtilizaCC As Boolean
        Get
            Return _UtilizaCC
        End Get
        Set(value As Boolean)
            _UtilizaCC = value
        End Set
    End Property

    Public Property Servicios As Boolean
        Get
            Return _Servicios
        End Get
        Set(value As Boolean)
            _Servicios = value
        End Set
    End Property

    Public Property AnchoLogo As Double
        Get
            Return _AnchoLogo
        End Get
        Set(value As Double)
            _AnchoLogo = value
        End Set
    End Property

    Public Property AltoLogo As Double
        Get
            Return _AltoLogo
        End Get
        Set(value As Double)
            _AltoLogo = value
        End Set
    End Property

    Public Property RegistraVehiculos As Boolean
        Get
            Return _RegistraVehiculos
        End Get
        Set(value As Boolean)
            _RegistraVehiculos = value
        End Set
    End Property

    Public Property CostoAdministrativo As Double
        Get
            Return _CostoAdministrativo
        End Get
        Set(value As Double)
            _CostoAdministrativo = value
        End Set
    End Property

    Public Property MargenUtilidad As Double
        Get
            Return _MargenUtilidad
        End Get
        Set(value As Double)
            _MargenUtilidad = value
        End Set
    End Property

    Public Property NombreCheque As String
        Get
            Return _NombreCheque
        End Get
        Set(value As String)
            _NombreCheque = value
        End Set
    End Property
#End Region
End Class
