Public Class eConciliacionDetalle
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdBanco As Integer
    Private _IdCuenta As Integer
    Private _IdConciliacion As Integer
    Private _Linea As Integer
    Private _IdDocumento As String
    Private _IdTipoDocumento As String
    Private _Transaccion As Boolean
    Private _Beneficiario As String
    Private _Fecha As Date
    Private _MontoC As Double
    Private _MontoD As Double
    Private _TC As Double
    Private _Conciliado As Boolean
    Private _Banco As Boolean
    Private _Local As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dbcConciliacionDetalle()
        IdEmpresa = 0
        IdBanco = 0
        IdCuenta = 0
        IdConciliacion = 0
        Linea = 0
        IdDocumento = String.Empty
        IdTipoDocumento = 0
        Transaccion = False
        Beneficiario = String.Empty
        Fecha = Now
        MontoC = 0
        MontoD = 0
        TC = 0
        Conciliado = False
        Banco = False
        Local = False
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

    Public Property IdConciliacion As Integer
        Get
            Return _IdConciliacion
        End Get
        Set(value As Integer)
            _IdConciliacion = value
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

    Public Property IdDocumento As String
        Get
            Return _IdDocumento
        End Get
        Set(value As String)
            _IdDocumento = value
        End Set
    End Property

    Public Property IdTipoDocumento As String
        Get
            Return _IdTipoDocumento
        End Get
        Set(value As String)
            _IdTipoDocumento = value
        End Set
    End Property

    Public Property Transaccion As Boolean
        Get
            Return _Transaccion
        End Get
        Set(value As Boolean)
            _Transaccion = value
        End Set
    End Property

    Public Property Beneficiario As String
        Get
            Return _Beneficiario
        End Get
        Set(value As String)
            _Beneficiario = value
        End Set
    End Property

    Public Property Fecha As Date
        Get
            Return _Fecha
        End Get
        Set(value As Date)
            _Fecha = value
        End Set
    End Property

    Public Property MontoC As Double
        Get
            Return _MontoC
        End Get
        Set(value As Double)
            _MontoC = value
        End Set
    End Property

    Public Property MontoD As Double
        Get
            Return _MontoD
        End Get
        Set(value As Double)
            _MontoD = value
        End Set
    End Property

    Public Property TC As Double
        Get
            Return _TC
        End Get
        Set(value As Double)
            _TC = value
        End Set
    End Property

    Public Property Conciliado As Boolean
        Get
            Return _Conciliado
        End Get
        Set(value As Boolean)
            _Conciliado = value
        End Set
    End Property

    Public Property Banco As Boolean
        Get
            Return _Banco
        End Get
        Set(value As Boolean)
            _Banco = value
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

    Public Property Um As String
        Get
            Return _um
        End Get
        Set(value As String)
            _um = value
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
#End Region
End Class
