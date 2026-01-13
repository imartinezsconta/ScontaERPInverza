Public Class E_ColaboradorAFiscal
#Region "Atributos"
    Private _IdEmpleado As String
    Private _AñoFiscal As Integer
    Private _DevengadoAcumulado As Double
    Private _IRAcumulado As Double
    Private _FechaInicial As Date
    Private _FechaFinal As Date
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub L_ColaboradorAFiscal()
        _IdEmpleado = String.Empty
        _AñoFiscal = 0
        _DevengadoAcumulado = 0
        _IRAcumulado = 0
        _FechaInicial = Now
        _FechaFinal = Now
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"

    Public Property IdEmpleado() As String
        Get
            Return _IdEmpleado
        End Get
        Set(ByVal value As String)
            _IdEmpleado = value
        End Set
    End Property
    Public Property AñoFiscal() As Integer
        Get
            Return _AñoFiscal
        End Get
        Set(ByVal value As Integer)
            _AñoFiscal = value
        End Set
    End Property
    Public Property DevengadoAcumulado() As Double
        Get
            Return _DevengadoAcumulado
        End Get
        Set(ByVal value As Double)
            _DevengadoAcumulado = value
        End Set
    End Property
    Public Property IRAcumulado() As Double
        Get
            Return _IRAcumulado
        End Get
        Set(ByVal value As Double)
            _IRAcumulado = value
        End Set
    End Property
    Public Property FechaInicial() As Date
        Get
            Return _FechaInicial
        End Get
        Set(ByVal value As Date)
            _FechaInicial = value
        End Set
    End Property
    Public Property FechaFinal() As Date
        Get
            Return _FechaFinal
        End Get
        Set(ByVal value As Date)
            _FechaFinal = value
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
