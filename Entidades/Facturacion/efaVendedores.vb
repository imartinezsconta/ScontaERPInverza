Public Class efaVendedores
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdVendedor As Integer
    Private _IdEmpleado As Integer
    Private _IdPuntoVenta As Integer
    Private _Cedula As String
    Private _NombreCompleto As String
    Private _Correo As String
    Private _Direccion As String
    Private _Telefono As String
    Private _Celular As String
    Private _VendedorporDefecto As Boolean
    Private _ComisionGeneral As Boolean
    Private _ComisionxRecuperacion As Boolean
    Private _Activo As Boolean
    Private _CxP As String
    Private _uc As String
    Private _um As String
    Private _TipoVendedor As String
    Private _IdZonaGeografica As Integer
    Private _Login As String
    Private _IdBodega As Integer
    Private _Local As Boolean
#End Region

#Region "Constructor"
    Public Sub dfaVendedores()
        IdEmpresa = 0
        IdVendedor = 0
        IdEmpleado = 0
        IdPuntoVenta = 0
        IdZonaGeografica = 0
        Cedula = String.Empty
        NombreCompleto = String.Empty
        Correo = String.Empty
        Direccion = String.Empty
        Telefono = String.Empty
        Celular = String.Empty
        VendedorporDefecto = False
        ComisionGeneral = False
        ComisionxRecuperacion = False
        Activo = False
        CxP = String.Empty
        Uc = String.Empty
        Um = String.Empty
        TipoVendedor = String.Empty
        Login = String.Empty
        IdBodega = 0
        Local = False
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

    Public Property IdVendedor As Integer
        Get
            Return _IdVendedor
        End Get
        Set(value As Integer)
            _IdVendedor = value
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

    Public Property Cedula As String
        Get
            Return _Cedula
        End Get
        Set(value As String)
            _Cedula = value
        End Set
    End Property

    Public Property NombreCompleto As String
        Get
            Return _NombreCompleto
        End Get
        Set(value As String)
            _NombreCompleto = value
        End Set
    End Property

    Public Property Correo As String
        Get
            Return _Correo
        End Get
        Set(value As String)
            _Correo = value
        End Set
    End Property

    Public Property Direccion As String
        Get
            Return _Direccion
        End Get
        Set(value As String)
            _Direccion = value
        End Set
    End Property

    Public Property Telefono As String
        Get
            Return _Telefono
        End Get
        Set(value As String)
            _Telefono = value
        End Set
    End Property

    Public Property Celular As String
        Get
            Return _Celular
        End Get
        Set(value As String)
            _Celular = value
        End Set
    End Property

    Public Property CxP As String
        Get
            Return _CxP
        End Get
        Set(value As String)
            _CxP = value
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

    Public Property IdEmpleado As Integer
        Get
            Return _IdEmpleado
        End Get
        Set(value As Integer)
            _IdEmpleado = value
        End Set
    End Property

    Public Property IdPuntoVenta As Integer
        Get
            Return _IdPuntoVenta
        End Get
        Set(value As Integer)
            _IdPuntoVenta = value
        End Set
    End Property

    Public Property VendedorporDefecto As Boolean
        Get
            Return _VendedorporDefecto
        End Get
        Set(value As Boolean)
            _VendedorporDefecto = value
        End Set
    End Property

    Public Property ComisionGeneral As Boolean
        Get
            Return _ComisionGeneral
        End Get
        Set(value As Boolean)
            _ComisionGeneral = value
        End Set
    End Property

    Public Property ComisionxRecuperacion As Boolean
        Get
            Return _ComisionxRecuperacion
        End Get
        Set(value As Boolean)
            _ComisionxRecuperacion = value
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

    Public Property TipoVendedor As String
        Get
            Return _TipoVendedor
        End Get
        Set(value As String)
            _TipoVendedor = value
        End Set
    End Property

    Public Property Login As String
        Get
            Return _Login
        End Get
        Set(value As String)
            _Login = value
        End Set
    End Property

    Public Property IdBodega As Integer
        Get
            Return _IdBodega
        End Get
        Set(value As Integer)
            _IdBodega = value
        End Set
    End Property

    Public Property Local As Boolean
        Get
            Return _Local
        End Get
        Set(value As Boolean)
            _Local = value
        End Set
    End Property
#End Region
End Class
