Public Class efa_VendedoresMetas
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _id_VendedorMeta As Integer
    Private _FechaIngreso As Date
    Private _IdVendedor As Integer
    Private _Moneda As String
    Private _Año As Integer
    Private _Mes As String
    Private _TC As Decimal
    Private _MontoMeta As Decimal
    Private _Uc As String
    Private _Um As String

#End Region

#Region "Constructor"
    Public Sub dfaVendedoresMetas()
        IdEmpresa = 0
        id_VendedorMeta = 0
        FechaIngreso = Date.Now
        IdVendedor = 0
        Moneda = String.Empty
        Mes = String.Empty
        TC = 0.00
        MontoMeta = 0.00
        Uc = String.Empty
        Um = String.Empty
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
    Public Property id_VendedorMeta As Integer
        Get
            Return _id_VendedorMeta
        End Get
        Set(value As Integer)
            _id_VendedorMeta = value
        End Set
    End Property

    Public Property FechaIngreso As Date
        Get
            Return _FechaIngreso
        End Get
        Set(value As Date)
            _FechaIngreso = value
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

    Public Property Moneda As String
        Get
            Return _Moneda
        End Get
        Set(value As String)
            _Moneda = value
        End Set
    End Property

    Public Property Año As Integer
        Get
            Return _Año
        End Get
        Set(value As Integer)
            _Año = value
        End Set
    End Property

    Public Property Mes As String
        Get
            Return _Mes
        End Get
        Set(value As String)
            _Mes = value
        End Set
    End Property

    Public Property MontoMeta As Decimal
        Get
            Return _MontoMeta
        End Get
        Set(value As Decimal)
            _MontoMeta = value
        End Set
    End Property

    Public Property TC As Decimal
        Get
            Return _TC
        End Get
        Set(value As Decimal)
            _TC = value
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
#End Region
End Class
