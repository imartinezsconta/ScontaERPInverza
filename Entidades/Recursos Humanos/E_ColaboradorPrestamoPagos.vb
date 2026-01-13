Public Class E_ColaboradorPrestamoPagos
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdPrestamo As Integer
    Private _Id As Integer
    Private _FechaPago As Date
    Private _Comprobante As Integer
    Private _MontoPagado As Double
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub D_ColaboradorPrestamoPagos()
        IdEmpresa = 0
        _IdPrestamo = 0
        _Id = 0
        _FechaPago = Now
        _Comprobante = 0
        _MontoPagado = 0
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdPrestamo() As Integer
        Get
            Return _IdPrestamo
        End Get
        Set(ByVal value As Integer)
            _IdPrestamo = value
        End Set
    End Property
    Public Property Id() As Integer
        Get
            Return _Id
        End Get
        Set(ByVal value As Integer)
            _Id = value
        End Set
    End Property
    Public Property FechaPago() As Date
        Get
            Return _FechaPago
        End Get
        Set(ByVal value As Date)
            _FechaPago = value
        End Set
    End Property
    Public Property Comprobante() As Integer
        Get
            Return _Comprobante
        End Get
        Set(ByVal value As Integer)
            _Comprobante = value
        End Set
    End Property
    Public Property MontoPagado() As Double
        Get
            Return _MontoPagado
        End Get
        Set(ByVal value As Double)
            _MontoPagado = value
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

    Public Property IdEmpresa As Integer
        Get
            Return _IdEmpresa
        End Get
        Set(value As Integer)
            _IdEmpresa = value
        End Set
    End Property
#End Region
End Class
