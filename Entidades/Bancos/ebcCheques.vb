Public Class ebcCheques
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdArchivo As Integer
    Private _IdModulo As Integer
    Private _IdBanco As Integer
    Private _IdCuenta As Integer
    Private _NoCuenta As String
    Private _Archivo As String
    Private _Papel As String
    Private _Orientacion As String
    Private _Letra As String
    Private _Voucher As Boolean
    Private _Uc As String
    Private _Um As String
#End Region

#Region "Constructor"
    Public Sub dfaPlantillaClientes()
        IdEmpresa = 0
        IdArchivo = 0
        IdModulo = 0
        IdBanco = 0
        IdCuenta = 0
        NoCuenta = String.Empty
        Archivo = String.Empty
        Papel = String.Empty
        Orientacion = String.Empty
        Letra = String.Empty
        Voucher = False
        Uc = String.Empty
        Um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdArchivo As Integer
        Get
            Return _IdArchivo
        End Get
        Set(value As Integer)
            _IdArchivo = value
        End Set
    End Property

    Public Property IdModulo As Integer
        Get
            Return _IdModulo
        End Get
        Set(value As Integer)
            _IdModulo = value
        End Set
    End Property

    Public Property Archivo As String
        Get
            Return _Archivo
        End Get
        Set(value As String)
            _Archivo = value
        End Set
    End Property

    Public Property Papel As String
        Get
            Return _Papel
        End Get
        Set(value As String)
            _Papel = value
        End Set
    End Property

    Public Property Orientacion As String
        Get
            Return _Orientacion
        End Get
        Set(value As String)
            _Orientacion = value
        End Set
    End Property

    Public Property Letra As String
        Get
            Return _Letra
        End Get
        Set(value As String)
            _Letra = value
        End Set
    End Property

    Public Property Voucher As Boolean
        Get
            Return _Voucher
        End Get
        Set(value As Boolean)
            _Voucher = value
        End Set
    End Property

    Public Property Uc As String
        Get
            Return _Uc
        End Get
        Set(value As String)
            _Uc = value
        End Set
    End Property

    Public Property Um As String
        Get
            Return _Um
        End Get
        Set(value As String)
            _Um = value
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

    Public Property IdBanco As Integer
        Get
            Return _IdBanco
        End Get
        Set(value As Integer)
            _IdBanco = value
        End Set
    End Property

    Public Property IdCuenta As Integer
        Get
            Return _IdCuenta
        End Get
        Set(value As Integer)
            _IdCuenta = value
        End Set
    End Property

    Public Property NoCuenta As String
        Get
            Return _NoCuenta
        End Get
        Set(value As String)
            _NoCuenta = value
        End Set
    End Property
#End Region
End Class
