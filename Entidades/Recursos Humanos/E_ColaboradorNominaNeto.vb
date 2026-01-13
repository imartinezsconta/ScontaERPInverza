Public Class E_ColaboradorNominaNeto
#Region "Atributos"
    Private _Comprobante As Integer
    Private _IdEmpleado As String
    Private _IdNomina As Integer
    Private _Numero As Integer
    Private _DiasTrabajados As Double
    Private _SalarioMensual As Double
    Private _TotalDevengado As Double
    Private _TotalDeducido As Double
    Private _NetoaPagar As Double
    Private _IdBanco As Integer
    Private _Cuenta As String
    Private _IdDepartamento As Integer
    Private _IdPuesto As Integer
    Private _Calculado As Boolean
    Private _Aprobado As Boolean
    Private _Indemnizacion As Double
    Private _Vacaciones As Double
    Private _Aguinaldo As Double
    Private _PorHoras As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub D_ColaboradorNominaNeto()
        _Comprobante = 0
        _IdEmpleado = String.Empty
        _IdNomina = 0
        _Numero = 0
        _DiasTrabajados = 0
        _SalarioMensual = 0
        _TotalDevengado = 0
        _TotalDeducido = 0
        _NetoaPagar = 0
        _IdBanco = 0
        _Cuenta = String.Empty
        _IdDepartamento = 0
        _IdPuesto = 0
        _Calculado = False
        _Aprobado = False
        _Indemnizacion = 0
        _Vacaciones = 0
        _Aguinaldo = 0
        _PorHoras = False
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property Comprobante() As Integer
        Get
            Return _Comprobante
        End Get
        Set(ByVal value As Integer)
            _Comprobante = value
        End Set
    End Property
    Public Property IdEmpleado() As String
        Get
            Return _IdEmpleado
        End Get
        Set(ByVal value As String)
            _IdEmpleado = value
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
    Public Property Numero() As Integer
        Get
            Return _Numero
        End Get
        Set(ByVal value As Integer)
            _Numero = value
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
    Public Property SalarioMensual() As Double
        Get
            Return _SalarioMensual
        End Get
        Set(ByVal value As Double)
            _SalarioMensual = value
        End Set
    End Property
    Public Property TotalDevengado() As Double
        Get
            Return _TotalDevengado
        End Get
        Set(ByVal value As Double)
            _TotalDevengado = value
        End Set
    End Property
    Public Property TotalDeducido() As Double
        Get
            Return _TotalDeducido
        End Get
        Set(ByVal value As Double)
            _TotalDeducido = value
        End Set
    End Property
    Public Property NetoaPagar() As Double
        Get
            Return _NetoaPagar
        End Get
        Set(ByVal value As Double)
            _NetoaPagar = value
        End Set
    End Property
    Public Property IdBanco() As Integer
        Get
            Return _IdBanco
        End Get
        Set(ByVal value As Integer)
            _IdBanco = value
        End Set
    End Property
    Public Property Cuenta() As String
        Get
            Return _Cuenta
        End Get
        Set(ByVal value As String)
            _Cuenta = value
        End Set
    End Property
    Public Property IdDepartamento() As Integer
        Get
            Return _IdDepartamento
        End Get
        Set(ByVal value As Integer)
            _IdDepartamento = value
        End Set
    End Property
    Public Property IdPuesto() As Integer
        Get
            Return _IdPuesto
        End Get
        Set(ByVal value As Integer)
            _IdPuesto = value
        End Set
    End Property
    Public Property Calculado() As Boolean
        Get
            Return _Calculado
        End Get
        Set(ByVal value As Boolean)
            _Calculado = value
        End Set
    End Property
    Public Property Aprobado() As Boolean
        Get
            Return _Aprobado
        End Get
        Set(ByVal value As Boolean)
            _Aprobado = value
        End Set
    End Property
    Public Property Indemnizacion() As Double
        Get
            Return _Indemnizacion
        End Get
        Set(ByVal value As Double)
            _Indemnizacion = value
        End Set
    End Property
    Public Property Vacaciones() As Double
        Get
            Return _Vacaciones
        End Get
        Set(ByVal value As Double)
            _Vacaciones = value
        End Set
    End Property
    Public Property Aguinaldo() As Double
        Get
            Return _Aguinaldo
        End Get
        Set(ByVal value As Double)
            _Aguinaldo = value
        End Set
    End Property
    Public Property PorHoras() As Boolean
        Get
            Return _PorHoras
        End Get
        Set(ByVal value As Boolean)
            _PorHoras = value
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
