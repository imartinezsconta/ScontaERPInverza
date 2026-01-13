Public Class E_Nomina
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdNomina As Integer
    Private _Activa As Boolean
    Private _Descripcion As String
    Private _TipoNomina As String
    Private _NoPatronal As String
    Private _SalarioMinimo As Double
    Private _PlanillasGeneradas As Integer
    Private _MesActual As String
    Private _FechaInicial As DateTime
    Private _FechaFinal As DateTime
    Private _Dias As Integer
    Private _FechaPago As DateTime
    Private _EstadoNomina As String
    Private _Elabora As String
    Private _Revisa As String
    Private _Autoriza As String
    Private _Beneficiario As String
    Private _CuentaContablePago As String
    Private _CuentaContableLiq As String
    Private _Banco As String
    Private _CuentaBanco As String
    Private _ContactoBanco As String
    Private _uc As String
    Private _um As String
    Private _CuentaContablePagoAguinaldo As String
#End Region

#Region "Constructor"
    Public Sub D_Nomina()
        IdEmpresa = 0
        _IdNomina = 0
        _Activa = False
        _Descripcion = String.Empty
        _TipoNomina = String.Empty
        _NoPatronal = String.Empty
        _SalarioMinimo = 0
        _PlanillasGeneradas = 0
        _MesActual = String.Empty
        _FechaInicial = Now
        _FechaFinal = Now
        _Dias = 0
        _FechaPago = Now
        _EstadoNomina = String.Empty
        Elabora = String.Empty
        Revisa = String.Empty
        Autoriza = String.Empty
        Beneficiario = String.Empty
        _CuentaContablePago = String.Empty
        CuentaContableLiq = String.Empty
        CuentaContablePagoAguinaldo = String.Empty
        Banco = String.Empty
        _CuentaBanco = String.Empty
        ContactoBanco = String.Empty
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property FechaFinal As DateTime
        Get
            Return _FechaFinal
        End Get
        Set(ByVal value As DateTime)
            _FechaFinal = value
        End Set
    End Property
    Public Property FechaInicial As DateTime
        Get
            Return _FechaInicial
        End Get
        Set(ByVal value As DateTime)
            _FechaInicial = value
        End Set
    End Property
    Public Property Dias As Integer
        Get
            Return _Dias
        End Get
        Set(ByVal value As Integer)
            _Dias = value
        End Set
    End Property
    Public Property FechaPago As DateTime
        Get
            Return _FechaPago
        End Get
        Set(ByVal value As DateTime)
            _FechaPago = value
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
    Public Property Activa() As Boolean
        Get
            Return _Activa
        End Get
        Set(ByVal value As Boolean)
            _Activa = value
        End Set
    End Property
    Public Property Descripcion() As String
        Get
            Return _Descripcion
        End Get
        Set(ByVal value As String)
            _Descripcion = value
        End Set
    End Property
    Public Property TipoNomina() As String
        Get
            Return _TipoNomina
        End Get
        Set(ByVal value As String)
            _TipoNomina = value
        End Set
    End Property
    Public Property NoPatronal() As String
        Get
            Return _NoPatronal
        End Get
        Set(ByVal value As String)
            _NoPatronal = value
        End Set
    End Property
    Public Property SalarioMinimo() As Double
        Get
            Return _SalarioMinimo
        End Get
        Set(ByVal value As Double)
            _SalarioMinimo = value
        End Set
    End Property
    Public Property PlanillasGeneradas() As Integer
        Get
            Return _PlanillasGeneradas
        End Get
        Set(ByVal value As Integer)
            _PlanillasGeneradas = value
        End Set
    End Property
    Public Property MesActual() As String
        Get
            Return _MesActual
        End Get
        Set(ByVal value As String)
            _MesActual = value
        End Set
    End Property
    Public Property EstadoNomina() As String
        Get
            Return _EstadoNomina
        End Get
        Set(ByVal value As String)
            _EstadoNomina = value
        End Set
    End Property
    Public Property CuentaContablePago() As String
        Get
            Return _CuentaContablePago
        End Get
        Set(ByVal value As String)
            _CuentaContablePago = value
        End Set
    End Property
    Public Property CuentaBanco() As String
        Get
            Return _CuentaBanco
        End Get
        Set(ByVal value As String)
            _CuentaBanco = value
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

    Public Property Elabora As String
        Get
            Return _Elabora
        End Get
        Set(value As String)
            _Elabora = value
        End Set
    End Property

    Public Property Revisa As String
        Get
            Return _Revisa
        End Get
        Set(value As String)
            _Revisa = value
        End Set
    End Property

    Public Property Autoriza As String
        Get
            Return _Autoriza
        End Get
        Set(value As String)
            _Autoriza = value
        End Set
    End Property

    Public Property Banco As String
        Get
            Return _Banco
        End Get
        Set(value As String)
            _Banco = value
        End Set
    End Property

    Public Property ContactoBanco As String
        Get
            Return _ContactoBanco
        End Get
        Set(value As String)
            _ContactoBanco = value
        End Set
    End Property

    Public Property CuentaContableLiq As String
        Get
            Return _CuentaContableLiq
        End Get
        Set(value As String)
            _CuentaContableLiq = value
        End Set
    End Property

    Public Property Beneficiario As String
        Get
            Return _Beneficiario
        End Get
        Set(value As String)
            _Beneficiario = value
        End Set
    End Property

    Public Property CuentaContablePagoAguinaldo As String
        Get
            Return _CuentaContablePagoAguinaldo
        End Get
        Set(value As String)
            _CuentaContablePagoAguinaldo = value
        End Set
    End Property
#End Region
End Class
