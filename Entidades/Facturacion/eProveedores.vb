Public Class eProveedores
#Region "Atributos"
    Private _IdProveedor As Integer
    Private _idEmpresa As Integer
    Private _RUC As String
    Private _RazonSocial As String
    Private _GranContribuyente As Boolean
    Private _PagoRetenciones As String
    Private _Contacto As String
    Private _Correo As String
    Private _Direccion As String
    Private _Telefono As String
    Private _Celular As String
    Private _CCCredito As String
    Private _DiasCredito As Integer
    Private _CuandoRetener As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dProveedores()
        _idEmpresa = 0
        _IdProveedor = 0
        _RUC = String.Empty
        _RazonSocial = String.Empty
        GranContribuyente = False
        PagoRetenciones = String.Empty
        _Contacto = String.Empty
        _Correo = String.Empty
        _Direccion = String.Empty
        _Telefono = String.Empty
        _Celular = String.Empty
        _CCCredito = String.Empty
        _DiasCredito =
        CuandoRetener = String.Empty
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property CCCredito As String
        Get
            Return _CCCredito
        End Get
        Set(ByVal value As String)
            _CCCredito = value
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

    Public Property IdProveedor As Integer
        Get
            Return _IdProveedor
        End Get
        Set(ByVal value As Integer)
            _IdProveedor = value
        End Set
    End Property

    Public Property RUC As String
        Get
            Return _RUC
        End Get
        Set(ByVal value As String)
            _RUC = value
        End Set
    End Property

    Public Property RazonSocial As String
        Get
            Return _RazonSocial
        End Get
        Set(ByVal value As String)
            _RazonSocial = value
        End Set
    End Property

    Public Property Contacto As String
        Get
            Return _Contacto
        End Get
        Set(ByVal value As String)
            _Contacto = value
        End Set
    End Property

    Public Property Correo As String
        Get
            Return _Correo
        End Get
        Set(ByVal value As String)
            _Correo = value
        End Set
    End Property

    Public Property Direccion As String
        Get
            Return _Direccion
        End Get
        Set(ByVal value As String)
            _Direccion = value
        End Set
    End Property

    Public Property Telefono As String
        Get
            Return _Telefono
        End Get
        Set(ByVal value As String)
            _Telefono = value
        End Set
    End Property

    Public Property Celular As String
        Get
            Return _Celular
        End Get
        Set(ByVal value As String)
            _Celular = value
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
            Return _idEmpresa
        End Get
        Set(ByVal value As Integer)
            _idEmpresa = value
        End Set
    End Property

    Public Property GranContribuyente As Boolean
        Get
            Return _GranContribuyente
        End Get
        Set(value As Boolean)
            _GranContribuyente = value
        End Set
    End Property

    Public Property PagoRetenciones As String
        Get
            Return _PagoRetenciones
        End Get
        Set(value As String)
            _PagoRetenciones = value
        End Set
    End Property

    Public Property CuandoRetener As String
        Get
            Return _CuandoRetener
        End Get
        Set(value As String)
            _CuandoRetener = value
        End Set
    End Property
#End Region
End Class
