Public Class E_ColaboradorAguinaldo
#Region "Atributos"
    Private _IdEmpleado As String
    Private _Año As String
    Private _IdNomina As Integer
    Private _DiasaPagar As Double
    Private _SalarioMes As Double
    Private _SalarioDiario As Double
    Private _Embargo As Double
    Private _Adelanto As Double
    Private _Neto As Double
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub L_ColaboradorAguinaldo()
        _IdEmpleado = String.Empty
        _Año = String.Empty
        _IdNomina = 0
        _DiasaPagar = 0
        _SalarioMes = 0
        _SalarioDiario = 0
        _Embargo = 0
        _Adelanto = 0
        _Neto = 0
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

    Public Property Año() As String
        Get
            Return _Año
        End Get
        Set(ByVal value As String)
            _Año = value
        End Set
    End Property
    Public Property IdNomina() As Integer
        Get
            Return _IdNomina
        End Get
        Set(ByVal value As Integer)
            _IdNomina = value
        End Set
    End Property
    Public Property DiasaPagar() As Double
        Get
            Return _DiasaPagar
        End Get
        Set(ByVal value As Double)
            _DiasaPagar = value
        End Set
    End Property
    Public Property SalarioMes() As Double
        Get
            Return _SalarioMes
        End Get
        Set(ByVal value As Double)
            _SalarioMes = value
        End Set
    End Property
    Public Property SalarioDiario() As Double
        Get
            Return _SalarioDiario
        End Get
        Set(ByVal value As Double)
            _SalarioDiario = value
        End Set
    End Property
    Public Property Embargo() As Double
        Get
            Return _Embargo
        End Get
        Set(ByVal value As Double)
            _Embargo = value
        End Set
    End Property
    Public Property Adelanto() As Double
        Get
            Return _Adelanto
        End Get
        Set(ByVal value As Double)
            _Adelanto = value
        End Set
    End Property
    Public Property Neto() As Double
        Get
            Return _Neto
        End Get
        Set(ByVal value As Double)
            _Neto = value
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
