Public Class E_Liquidacion
#Region "Atributos"
    Private _Id As Integer
    Private _IdEmpleado As String
    Private _IdNomina As Integer
    Private _Fecha As Date
    Private _NombreCompleto As String
    Private _IdPuesto As Integer
    Private _NombrePuesto As String
    Private _FechaIngreso As Date
    Private _FechaSalida As Date
    Private _Motivo As String
    Private _SalarioMensual As Double
    Private _DiasPeriodo As Double
    Private _TiempoLaborado As Double
    Private _DiasIndemnizacion As Double
    Private _Indemnizacion As Double
    Private _CantidadVacaciones As Double
    Private _Vacaciones As Double
    Private _Aguinaldo As Double
    Private _ValorAguinaldo As Double
    Private _TotalIngresos As Double
    Private _TotalEgresos As Double
    Private _NetoaPagar As Double
    Private _Firma1 As String
    Private _Firma2 As String
    Private _SinIndemnizacion As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub D_Liquidacion()
        _Id = 0
        _IdEmpleado = String.Empty
        _IdNomina = 0
        _Fecha = Now
        _NombreCompleto = String.Empty
        _IdPuesto = 0
        _NombrePuesto = String.Empty
        _FechaIngreso = Now
        _FechaSalida = Now
        _Motivo = String.Empty
        _SalarioMensual = 0
        _DiasPeriodo = 0
        _TiempoLaborado = 0
        _DiasIndemnizacion = 0
        _Indemnizacion = 0
        _CantidadVacaciones = 0
        _Vacaciones = 0
        _Aguinaldo = 0
        _ValorAguinaldo = 0
        _TotalIngresos = 0
        _TotalEgresos = 0
        _NetoaPagar = 0
        _Firma1 = String.Empty
        _Firma2 = String.Empty
        SinIndemnizacion = False
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property Id() As Integer
        Get
            Return _Id
        End Get
        Set(ByVal value As Integer)
            _Id = value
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
    Public Property Fecha() As Date
        Get
            Return _Fecha
        End Get
        Set(ByVal value As Date)
            _Fecha = value
        End Set
    End Property
    Public Property NombreCompleto() As String
        Get
            Return _NombreCompleto
        End Get
        Set(ByVal value As String)
            _NombreCompleto = value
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
    Public Property NombrePuesto() As String
        Get
            Return _NombrePuesto
        End Get
        Set(ByVal value As String)
            _NombrePuesto = value
        End Set
    End Property
    Public Property FechaIngreso() As Date
        Get
            Return _FechaIngreso
        End Get
        Set(ByVal value As Date)
            _FechaIngreso = value
        End Set
    End Property
    Public Property FechaSalida() As Date
        Get
            Return _FechaSalida
        End Get
        Set(ByVal value As Date)
            _FechaSalida = value
        End Set
    End Property
    Public Property Motivo() As String
        Get
            Return _Motivo
        End Get
        Set(ByVal value As String)
            _Motivo = value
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
    Public Property DiasPeriodo() As Double
        Get
            Return _DiasPeriodo
        End Get
        Set(ByVal value As Double)
            _DiasPeriodo = value
        End Set
    End Property
    Public Property TiempoLaborado() As Double
        Get
            Return _TiempoLaborado
        End Get
        Set(ByVal value As Double)
            _TiempoLaborado = value
        End Set
    End Property
    Public Property DiasIndemnizacion() As Double
        Get
            Return _DiasIndemnizacion
        End Get
        Set(ByVal value As Double)
            _DiasIndemnizacion = value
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
    Public Property CantidadVacaciones() As Double
        Get
            Return _CantidadVacaciones
        End Get
        Set(ByVal value As Double)
            _CantidadVacaciones = value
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
    Public Property ValorAguinaldo() As Double
        Get
            Return _ValorAguinaldo
        End Get
        Set(ByVal value As Double)
            _ValorAguinaldo = value
        End Set
    End Property
    Public Property TotalIngresos() As Double
        Get
            Return _TotalIngresos
        End Get
        Set(ByVal value As Double)
            _TotalIngresos = value
        End Set
    End Property
    Public Property TotalEgresos() As Double
        Get
            Return _TotalEgresos
        End Get
        Set(ByVal value As Double)
            _TotalEgresos = value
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
    Public Property Firma1() As String
        Get
            Return _Firma1
        End Get
        Set(ByVal value As String)
            _Firma1 = value
        End Set
    End Property
    Public Property Firma2() As String
        Get
            Return _Firma2
        End Get
        Set(ByVal value As String)
            _Firma2 = value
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

    Public Property SinIndemnizacion As Boolean
        Get
            Return _SinIndemnizacion
        End Get
        Set(value As Boolean)
            _SinIndemnizacion = value
        End Set
    End Property
#End Region
End Class
