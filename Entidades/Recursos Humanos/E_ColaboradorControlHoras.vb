Public Class E_ColaboradorControlHoras
#Region "Atributos"
    Private _IdEmpleado As String
    Private _Fecha As Date
    Private _IdProyecto As Integer
    Private _SalarioxDia As Double
    Private _SalarioxHora As Double
    Private _Dias As Double
    Private _TotalHorasExt As Double
    Private _Observaciones As String
    Private _Pagado As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub D_ColaboradorControlHoras()
        _IdEmpleado = String.Empty
        _Fecha = Now
        _IdProyecto = 0
        _SalarioxDia = 0
        _SalarioxHora = 0
        _Dias = 0
        _TotalHorasExt = 0
        _Observaciones = String.Empty
        _Pagado = False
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
    Public Property Fecha() As Date
        Get
            Return _Fecha
        End Get
        Set(ByVal value As Date)
            _Fecha = value
        End Set
    End Property
    Public Property IdProyecto As Integer
        Get
            Return _IdProyecto
        End Get
        Set(ByVal value As Integer)
            _IdProyecto = value
        End Set
    End Property
    Public Property SalarioxDia As Double
        Get
            Return _SalarioxDia
        End Get
        Set(ByVal value As Double)
            _SalarioxDia = value
        End Set
    End Property
    Public Property SalarioxHora As Double
        Get
            Return _SalarioxHora
        End Get
        Set(ByVal value As Double)
            _SalarioxHora = value
        End Set
    End Property
    Public Property Dias As Double
        Get
            Return _Dias
        End Get
        Set(ByVal value As Double)
            _Dias = value
        End Set
    End Property
    Public Property TotalHorasExt() As Double
        Get
            Return _TotalHorasExt
        End Get
        Set(ByVal value As Double)
            _TotalHorasExt = value
        End Set
    End Property
    Public Property Observaciones() As String
        Get
            Return _Observaciones
        End Get
        Set(ByVal value As String)
            _Observaciones = value
        End Set
    End Property
    Public Property Pagado() As Boolean
        Get
            Return _Pagado
        End Get
        Set(ByVal value As Boolean)
            _Pagado = value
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
