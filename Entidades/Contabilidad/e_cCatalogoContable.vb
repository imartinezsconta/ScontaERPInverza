Public Class e_cCatalogoContable
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _Cuenta As String
    Private _CuentaPadre As String
    Private _Nivel As Integer
    Private _Descripcion As String
    Private _Naturaleza As String
    Private _Transaccional As Boolean
    Private _Activa As Boolean
    Private _Dolarizada As Boolean
    Private _BG As Boolean
    Private _ER As Boolean
    Private _IdTipoCuenta As Integer
    Private _TipoConversion As String
    Private _uc As String
    Private _um As String
    Private _Regulada As Boolean
    Private _RenglonDA As Integer
#End Region

#Region "Constructor"
    Public Sub c_cCatalogoContable()
        _IdEmpresa = 0
        _Cuenta = String.Empty
        _CuentaPadre = String.Empty
        _Nivel = 0
        _Descripcion = String.Empty
        _Naturaleza = String.Empty
        _Transaccional = False
        _Activa = False
        _Dolarizada = False
        _BG = False
        _ER = False
        IdTipoCuenta = 0
        TipoConversion = String.Empty
        _uc = String.Empty
        _um = String.Empty
        Regulada = False
        RenglonDA = 0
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
    Public Property Cuenta() As String
        Get
            Return _Cuenta
        End Get
        Set(ByVal value As String)
            _Cuenta = value
        End Set
    End Property
    Public Property CuentaPadre() As String
        Get
            Return _CuentaPadre
        End Get
        Set(ByVal value As String)
            _CuentaPadre = value
        End Set
    End Property
    Public Property Nivel() As Integer
        Get
            Return _Nivel
        End Get
        Set(ByVal value As Integer)
            _Nivel = value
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
    Public Property Naturaleza() As String
        Get
            Return _Naturaleza
        End Get
        Set(ByVal value As String)
            _Naturaleza = value
        End Set
    End Property
    Public Property Transaccional() As Boolean
        Get
            Return _Transaccional
        End Get
        Set(ByVal value As Boolean)
            _Transaccional = value
        End Set
    End Property
    Public Property Activa() As Boolean
        Get
            Return _Activa
        End Get
        Set(ByVal value As Boolean)
            _Activa = value
        End Set
    End Property
    Public Property Dolarizada() As Boolean
        Get
            Return _Dolarizada
        End Get
        Set(ByVal value As Boolean)
            _Dolarizada = value
        End Set
    End Property
    Public Property BG As Boolean
        Get
            Return _BG
        End Get
        Set(ByVal value As Boolean)
            _BG = value
        End Set
    End Property
    Public Property ER As Boolean
        Get
            Return _ER
        End Get
        Set(ByVal value As Boolean)
            _ER = value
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

    Public Property Regulada As Boolean
        Get
            Return _Regulada
        End Get
        Set(value As Boolean)
            _Regulada = value
        End Set
    End Property

    Public Property IdTipoCuenta As Integer
        Get
            Return _IdTipoCuenta
        End Get
        Set(value As Integer)
            _IdTipoCuenta = value
        End Set
    End Property

    Public Property TipoConversion As String
        Get
            Return _TipoConversion
        End Get
        Set(value As String)
            _TipoConversion = value
        End Set
    End Property

    Public Property RenglonDA As Integer
        Get
            Return _RenglonDA
        End Get
        Set(value As Integer)
            _RenglonDA = value
        End Set
    End Property
#End Region
End Class
