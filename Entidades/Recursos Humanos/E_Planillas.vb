Public Class E_Planillas
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdNomina As Integer
    Private _IdPlanilla As Integer
    Private _NombreNomina As String
    Private _FechaInicio As Date
    Private _FechaFin As Date
    Private _TipoCambio As Double
    Private _DiasAPagar As Integer
    Private _CtaContablePago As String
    Private _Contabilizada As Boolean
    Private _AsientoContable As String
    Private _Concepto As String
    Private _Aprobada As Boolean
    Private _AprobadaPor As String
    Private _FechaAprobacion As Date
    Private _uc As String
    Private _um As String
    Private _FechaInicial As String
    Private _FechaFinal As String
    Private _FechaPago As String
    Private _TipoNomina As String
    Private _DiasNomina As Integer
#End Region

#Region "Constructor"
    Public Sub D_NominaHistorico()
        IdEmpresa = 0
        _IdNomina = 0
        _IdPlanilla = 0
        _NombreNomina = String.Empty
        _FechaInicio = Now
        _FechaFin = Now
        _TipoCambio = 0
        _DiasAPagar = 0
        _CtaContablePago = String.Empty
        _Contabilizada = False
        _AsientoContable = String.Empty
        _Concepto = String.Empty
        _Aprobada = False
        _AprobadaPor = String.Empty
        _FechaAprobacion = Now
        _uc = String.Empty
        _um = String.Empty
        FechaInicial = Now
        _FechaFin = Now
        FechaPago = Now
        TipoNomina = String.Empty
        DiasNomina = 0
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdNomina() As Integer
        Get
            Return _IdNomina
        End Get
        Set(ByVal value As Integer)
            _IdNomina = value
        End Set
    End Property
    Public Property IdPlanilla() As Integer
        Get
            Return _IdPlanilla
        End Get
        Set(ByVal value As Integer)
            _IdPlanilla = value
        End Set
    End Property
    Public Property NombreNomina() As String
        Get
            Return _NombreNomina
        End Get
        Set(ByVal value As String)
            _NombreNomina = value
        End Set
    End Property
    Public Property FechaInicio() As Date
        Get
            Return _FechaInicio
        End Get
        Set(ByVal value As Date)
            _FechaInicio = value
        End Set
    End Property
    Public Property FechaFin() As Date
        Get
            Return _FechaFin
        End Get
        Set(ByVal value As Date)
            _FechaFin = value
        End Set
    End Property
    Public Property TipoCambio() As Double
        Get
            Return _TipoCambio
        End Get
        Set(ByVal value As Double)
            _TipoCambio = value
        End Set
    End Property
    Public Property DiasAPagar() As Integer
        Get
            Return _DiasAPagar
        End Get
        Set(ByVal value As Integer)
            _DiasAPagar = value
        End Set
    End Property
    Public Property CtaContablePago() As String
        Get
            Return _CtaContablePago
        End Get
        Set(ByVal value As String)
            _CtaContablePago = value
        End Set
    End Property
    Public Property Contabilizada() As Boolean
        Get
            Return _Contabilizada
        End Get
        Set(ByVal value As Boolean)
            _Contabilizada = value
        End Set
    End Property
    Public Property AsientoContable() As String
        Get
            Return _AsientoContable
        End Get
        Set(ByVal value As String)
            _AsientoContable = value
        End Set
    End Property
    Public Property Concepto() As String
        Get
            Return _Concepto
        End Get
        Set(ByVal value As String)
            _Concepto = value
        End Set
    End Property
    Public Property Aprobada() As Boolean
        Get
            Return _Aprobada
        End Get
        Set(ByVal value As Boolean)
            _Aprobada = value
        End Set
    End Property
    Public Property AprobadaPor() As String
        Get
            Return _AprobadaPor
        End Get
        Set(ByVal value As String)
            _AprobadaPor = value
        End Set
    End Property
    Public Property FechaAprobacion() As Date
        Get
            Return _FechaAprobacion
        End Get
        Set(ByVal value As Date)
            _FechaAprobacion = value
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

    Public Property FechaInicial As String
        Get
            Return _FechaInicial
        End Get
        Set(value As String)
            _FechaInicial = value
        End Set
    End Property

    Public Property FechaFinal As String
        Get
            Return _FechaFinal
        End Get
        Set(value As String)
            _FechaFinal = value
        End Set
    End Property

    Public Property FechaPago As String
        Get
            Return _FechaPago
        End Get
        Set(value As String)
            _FechaPago = value
        End Set
    End Property

    Public Property TipoNomina As String
        Get
            Return _TipoNomina
        End Get
        Set(value As String)
            _TipoNomina = value
        End Set
    End Property

    Public Property DiasNomina As Integer
        Get
            Return _DiasNomina
        End Get
        Set(value As Integer)
            _DiasNomina = value
        End Set
    End Property
#End Region
End Class
