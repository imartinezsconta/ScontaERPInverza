Public Class eConciliacion
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdBanco As Integer
    Private _IdCuenta As Integer
    Private _IdConciliacion As Integer
    Private _NoCuenta As String
    Private _Fecha As String
    Private _Periodo As Integer
    Private _TC As Double
    Private _SaldoInicial As Double
    Private _Ingresos As Double
    Private _Egresos As Double
    Private _IngresosFlotantes As Double
    Private _EgresosFlotantes As Double
    Private _SaldoFinal As Double
    Private _SaldoInicialD As Double
    Private _IngresosD As Double
    Private _EgresosD As Double
    Private _IngresosFlotantesD As Double
    Private _EgresosFlotantesD As Double
    Private _SaldoFinalD As Double
    Private _DiferencialCambiario As Double
    Private _SaldoBanco As Double
    Private _SaldoBancoD As Double
    Private _Finalizada As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dbcConciliacion()
        IdEmpresa = 0
        IdBanco = 0
        IdCuenta = 0
        IdConciliacion = 0
        NoCuenta = String.Empty
        Fecha = String.Empty
        Periodo = 0
        TC = 0
        SaldoInicial = 0
        Ingresos = 0
        Egresos = 0
        IngresosFlotantes = 0
        EgresosFlotantes = 0
        SaldoFinal = 0
        SaldoInicialD = 0
        IngresosD = 0
        EgresosD = 0
        IngresosFlotantesD = 0
        EgresosFlotantesD = 0
        SaldoFinalD = 0
        DiferencialCambiario = 0
        SaldoBanco = 0
        SaldoBancoD = 0
        Finalizada = False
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

    Public Property NoCuenta As String
        Get
            Return _NoCuenta
        End Get
        Set(value As String)
            _NoCuenta = value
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

    Public Property Periodo As Integer
        Get
            Return _Periodo
        End Get
        Set(value As Integer)
            _Periodo = value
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

    Public Property SaldoInicial As Double
        Get
            Return _SaldoInicial
        End Get
        Set(value As Double)
            _SaldoInicial = value
        End Set
    End Property

    Public Property Ingresos As Double
        Get
            Return _Ingresos
        End Get
        Set(value As Double)
            _Ingresos = value
        End Set
    End Property

    Public Property Egresos As Double
        Get
            Return _Egresos
        End Get
        Set(value As Double)
            _Egresos = value
        End Set
    End Property

    Public Property IngresosFlotantes As Double
        Get
            Return _IngresosFlotantes
        End Get
        Set(value As Double)
            _IngresosFlotantes = value
        End Set
    End Property

    Public Property EgresosFlotantes As Double
        Get
            Return _EgresosFlotantes
        End Get
        Set(value As Double)
            _EgresosFlotantes = value
        End Set
    End Property

    Public Property SaldoFinal As Double
        Get
            Return _SaldoFinal
        End Get
        Set(value As Double)
            _SaldoFinal = value
        End Set
    End Property

    Public Property SaldoInicialD As Double
        Get
            Return _SaldoInicialD
        End Get
        Set(value As Double)
            _SaldoInicialD = value
        End Set
    End Property

    Public Property IngresosD As Double
        Get
            Return _IngresosD
        End Get
        Set(value As Double)
            _IngresosD = value
        End Set
    End Property

    Public Property EgresosD As Double
        Get
            Return _EgresosD
        End Get
        Set(value As Double)
            _EgresosD = value
        End Set
    End Property

    Public Property IngresosFlotantesD As Double
        Get
            Return _IngresosFlotantesD
        End Get
        Set(value As Double)
            _IngresosFlotantesD = value
        End Set
    End Property

    Public Property EgresosFlotantesD As Double
        Get
            Return _EgresosFlotantesD
        End Get
        Set(value As Double)
            _EgresosFlotantesD = value
        End Set
    End Property

    Public Property SaldoFinalD As Double
        Get
            Return _SaldoFinalD
        End Get
        Set(value As Double)
            _SaldoFinalD = value
        End Set
    End Property

    Public Property DiferencialCambiario As Double
        Get
            Return _DiferencialCambiario
        End Get
        Set(value As Double)
            _DiferencialCambiario = value
        End Set
    End Property

    Public Property SaldoBanco As Double
        Get
            Return _SaldoBanco
        End Get
        Set(value As Double)
            _SaldoBanco = value
        End Set
    End Property

    Public Property SaldoBancoD As Double
        Get
            Return _SaldoBancoD
        End Get
        Set(value As Double)
            _SaldoBancoD = value
        End Set
    End Property

    Public Property Finalizada As Boolean
        Get
            Return _Finalizada
        End Get
        Set(value As Boolean)
            _Finalizada = value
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
#End Region

End Class
