Public Class E_ColaboradorMes
#Region "Atributos"
    Private _IdEmpleado As String
    Private _Mes As String
    Private _DevengadoMes As Double
    Private _Salario As Double
    Private _DiasTrabajados As Double
    Private _INSSLaboral As Double
    Private _INSSPatronal As Double
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub D_ColaboradorMes()
        _IdEmpleado = String.Empty
        _Mes = String.Empty
        _DevengadoMes = 0
        _Salario = 0
        _DiasTrabajados = 0
        _INSSLaboral = 0
        _INSSPatronal = 0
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
    Public Property Mes() As String
        Get
            Return _Mes
        End Get
        Set(ByVal value As String)
            _Mes = value
        End Set
    End Property
    Public Property DevengadoMes() As Double
        Get
            Return _DevengadoMes
        End Get
        Set(ByVal value As Double)
            _DevengadoMes = value
        End Set
    End Property
    Public Property Salario() As Double
        Get
            Return _Salario
        End Get
        Set(ByVal value As Double)
            _Salario = value
        End Set
    End Property
    Public Property DiasTrabajados() As Double
        Get
            Return _DiasTrabajados
        End Get
        Set(ByVal value As Double)
            _DiasTrabajados = value
        End Set
    End Property
    Public Property INSSLaboral() As Double
        Get
            Return _INSSLaboral
        End Get
        Set(ByVal value As Double)
            _INSSLaboral = value
        End Set
    End Property
    Public Property INSSPatronal() As Double
        Get
            Return _INSSPatronal
        End Get
        Set(ByVal value As Double)
            _INSSPatronal = value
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
