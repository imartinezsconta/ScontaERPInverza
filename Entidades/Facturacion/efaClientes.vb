Public Class efaClientes
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdCliente As Integer
    Private _RUCCedula As String
    Private _RazonSocial As String
    Private _IdDescuento As Integer
    Private _Contacto As String
    Private _Correo As String
    Private _Direccion As String
    Private _Telefono As String
    Private _Celular As String
    Private _CuentaContable As String
    Private _IdDepartamento As Integer
    Private _IdMunicipio As Integer
    Private _DiasCredito As Integer
    Private _IdClienteOrigen As String
    Private _IdNivelAcademico As Integer
    Private _IdGrado As Integer
    Private _IdLimiteCredito As Integer
    Private _IdZonaGeografica As Integer
    Private _uc As String
    Private _um As String
    Private _Activo As Boolean
    Private _IdVendedor As Integer
#End Region

#Region "Constructor"
    Public Sub dClientesRentas()
        IdEmpresa = 0
        _IdCliente = 0
        _RUCCedula = String.Empty
        _RazonSocial = String.Empty
        IdDescuento = 0
        _Contacto = String.Empty
        _Correo = String.Empty
        _Direccion = String.Empty
        _Telefono = String.Empty
        _Celular = String.Empty
        _CuentaContable = String.Empty
        IdDepartamento = 0
        IdMunicipio = 0
        DiasCredito = 0
        IdClienteOrigen = String.Empty
        IdNivelAcademico = 0
        IdGrado = 0
        IdLimiteCredito = 0
        IdZonaGeografica = 0
        _uc = String.Empty
        _um = String.Empty
        Activo = False
        IdVendedor = 0
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property CuentaContable As String
        Get
            Return _CuentaContable
        End Get
        Set(ByVal value As String)
            _CuentaContable = value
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
    Public Property IdCliente As Integer
        Get
            Return _IdCliente
        End Get
        Set(ByVal value As Integer)
            _IdCliente = value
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
    Public Property RUCCedula As String
        Get
            Return _RUCCedula
        End Get
        Set(ByVal value As String)
            _RUCCedula = value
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
        Set(value As Integer)
            _IdEmpresa = value
        End Set
    End Property

    Public Property IdDescuento As Integer
        Get
            Return _IdDescuento
        End Get
        Set(value As Integer)
            _IdDescuento = value
        End Set
    End Property

    Public Property IdDepartamento As Integer
        Get
            Return _IdDepartamento
        End Get
        Set(value As Integer)
            _IdDepartamento = value
        End Set
    End Property

    Public Property IdMunicipio As Integer
        Get
            Return _IdMunicipio
        End Get
        Set(value As Integer)
            _IdMunicipio = value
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

    Public Property IdClienteOrigen As String
        Get
            Return _IdClienteOrigen
        End Get
        Set(value As String)
            _IdClienteOrigen = value
        End Set
    End Property

    Public Property IdNivelAcademico As Integer
        Get
            Return _IdNivelAcademico
        End Get
        Set(value As Integer)
            _IdNivelAcademico = value
        End Set
    End Property

    Public Property IdLimiteCredito As Integer
        Get
            Return _IdLimiteCredito
        End Get
        Set(value As Integer)
            _IdLimiteCredito = value
        End Set
    End Property

    Public Property IdZonaGeografica As Integer
        Get
            Return _IdZonaGeografica
        End Get
        Set(value As Integer)
            _IdZonaGeografica = value
        End Set
    End Property

    Public Property IdGrado As Integer
        Get
            Return _IdGrado
        End Get
        Set(value As Integer)
            _IdGrado = value
        End Set
    End Property

    Public Property Activo As Boolean
        Get
            Return _Activo
        End Get
        Set(value As Boolean)
            _Activo = value
        End Set
    End Property

    Public Property IdVendedor As Integer
        Get
            Return _IdVendedor
        End Get
        Set(value As Integer)
            _IdVendedor = value
        End Set
    End Property
#End Region
End Class
