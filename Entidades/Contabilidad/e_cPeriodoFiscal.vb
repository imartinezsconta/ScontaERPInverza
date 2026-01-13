Public Class e_cPeriodoFiscal
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _Año As Integer
    Private _Mes As Integer
    Private _ComprobantesAplicados As Integer
    Private _Cerrado As Boolean
    Private _Declarado As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub c_cPeriodoFiscal()
        _IdEmpresa = 0
        _Año = 0
        _Mes = 0
        _ComprobantesAplicados = 0
        _Cerrado = False
        _Declarado = False
        _uc = String.Empty
        _um = String.Empty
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
    Public Property Año() As Integer
        Get
            Return _Año
        End Get
        Set(ByVal value As Integer)
            _Año = value
        End Set
    End Property
    Public Property Mes() As Integer
        Get
            Return _Mes
        End Get
        Set(ByVal value As Integer)
            _Mes = value
        End Set
    End Property
    Public Property ComprobantesAplicados() As Integer
        Get
            Return _ComprobantesAplicados
        End Get
        Set(ByVal value As Integer)
            _ComprobantesAplicados = value
        End Set
    End Property
    Public Property Cerrado() As Boolean
        Get
            Return _Cerrado
        End Get
        Set(ByVal value As Boolean)
            _Cerrado = value
        End Set
    End Property
    Public Property Declarado() As Boolean
        Get
            Return _Declarado
        End Get
        Set(ByVal value As Boolean)
            _Declarado = value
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
#End Region
End Class
