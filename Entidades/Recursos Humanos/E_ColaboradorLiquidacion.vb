Public Class E_ColaboradorLiquidacion

    Private _IdLiquidacion As Integer
    Private _IdEmpresa As Integer
    Private _IdColaborador As Integer
    Private _IdPlanilla As Integer
    Private _IdNomina As Integer
    Private _Fecha As String
    Private _FechaSalida As String
    Private _DiasVacaciones As Double
    Private _OtrasDeducciones As Double
    Private _Observaciones As String
    Private _Liquidacion As Double
    Private _SinIndemnizacion As Boolean
    Private _VM As Boolean
    Private _MotivoRetiro As String
    Private _uc As String
    Private _um As String

    Public Sub E_ColaboradorLiquidacion()
        IdLiquidacion = 0
        IdEmpresa = 0
        IdColaborador = 0
        IdPlanilla = 0
        IdNomina = 0
        Fecha = String.Empty
        FechaSalida = String.Empty
        DiasVacaciones = 0
        OtrasDeducciones = 0
        Observaciones = String.Empty
        Liquidacion = 0
        SinIndemnizacion = False
        VM = False
        MotivoRetiro = String.Empty
        Uc = String.Empty
        Um = String.Empty
    End Sub

    Public Property IdEmpresa As Integer
        Get
            Return _IdEmpresa
        End Get
        Set(value As Integer)
            _IdEmpresa = value
        End Set
    End Property

    Public Property IdColaborador As Integer
        Get
            Return _IdColaborador
        End Get
        Set(value As Integer)
            _IdColaborador = value
        End Set
    End Property

    Public Property IdPlanilla As Integer
        Get
            Return _IdPlanilla
        End Get
        Set(value As Integer)
            _IdPlanilla = value
        End Set
    End Property

    Public Property IdNomina As Integer
        Get
            Return _IdNomina
        End Get
        Set(value As Integer)
            _IdNomina = value
        End Set
    End Property

    Public Property Fecha As String
        Get
            Return _Fecha
        End Get
        Set(value As String)
            _Fecha = value
        End Set
    End Property

    Public Property FechaSalida As String
        Get
            Return _FechaSalida
        End Get
        Set(value As String)
            _FechaSalida = value
        End Set
    End Property

    Public Property OtrasDeducciones As Double
        Get
            Return _OtrasDeducciones
        End Get
        Set(value As Double)
            _OtrasDeducciones = value
        End Set
    End Property

    Public Property Observaciones As String
        Get
            Return _Observaciones
        End Get
        Set(value As String)
            _Observaciones = value
        End Set
    End Property

    Public Property Liquidacion As Double
        Get
            Return _Liquidacion
        End Get
        Set(value As Double)
            _Liquidacion = value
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

    Public Property IdLiquidacion As Integer
        Get
            Return _IdLiquidacion
        End Get
        Set(value As Integer)
            _IdLiquidacion = value
        End Set
    End Property

    Public Property DiasVacaciones As Double
        Get
            Return _DiasVacaciones
        End Get
        Set(value As Double)
            _DiasVacaciones = value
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

    Public Property VM As Boolean
        Get
            Return _VM
        End Get
        Set(value As Boolean)
            _VM = value
        End Set
    End Property

    Public Property MotivoRetiro As String
        Get
            Return _MotivoRetiro
        End Get
        Set(value As String)
            _MotivoRetiro = value
        End Set
    End Property
End Class
