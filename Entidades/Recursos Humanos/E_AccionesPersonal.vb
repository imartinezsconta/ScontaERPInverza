Public Class E_AccionesPersonal
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdAP As Integer
    Private _IdEmpleado As Integer
    Private _Aplicada As Boolean
    Private _IdTA As Integer
    Private _SolicitadoPor As String
    Private _AprobadoPor As String
    Private _FechaAprobado As DateTime
    Private _FechaAccion As DateTime
    Private _IdContrato As Integer
    Private _IdTipoAusencia As Integer
    Private _Cantidad As Double
    Private _Monto As Double
    Private _Comentarios As String
    Private _SalarioAnterior As Double
    Private _NuevoSalario As Double
    Private _IdCargoActual As Integer
    Private _IdNuevoCargo As Integer
    Private _IdIngreso As Integer
    Private _IdDeduccion As Integer
    Private _AplicaLiquidacion As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub L_AccionesPersonal()
        _IdEmpresa = 0
        IdAP = 0
        IdEmpleado = 0
        Aplicada = False
        IdTA = 0
        SolicitadoPor = String.Empty
        AprobadoPor = String.Empty
        FechaAccion = Now
        FechaAccion = Now
        _IdContrato = 0
        IdTipoAusencia = 0
        Cantidad = 0
        _Monto = 0
        Comentarios = String.Empty
        _SalarioAnterior = 0
        _NuevoSalario = 0
        _IdCargoActual = 0
        _IdNuevoCargo = 0
        _IdIngreso = 0
        _IdDeduccion = 0
        AplicaLiquidacion = False
        Uc = String.Empty
        Um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdContrato() As Integer
        Get
            Return _IdContrato
        End Get
        Set(ByVal value As Integer)
            _IdContrato = value
        End Set
    End Property
    Public Property Monto() As Double
        Get
            Return _Monto
        End Get
        Set(ByVal value As Double)
            _Monto = value
        End Set
    End Property
    Public Property SalarioAnterior() As Double
        Get
            Return _SalarioAnterior
        End Get
        Set(ByVal value As Double)
            _SalarioAnterior = value
        End Set
    End Property
    Public Property NuevoSalario() As Double
        Get
            Return _NuevoSalario
        End Get
        Set(ByVal value As Double)
            _NuevoSalario = value
        End Set
    End Property
    Public Property IdCargoActual() As Integer
        Get
            Return _IdCargoActual
        End Get
        Set(ByVal value As Integer)
            _IdCargoActual = value
        End Set
    End Property
    Public Property IdNuevoCargo() As Integer
        Get
            Return _IdNuevoCargo
        End Get
        Set(ByVal value As Integer)
            _IdNuevoCargo = value
        End Set
    End Property
    Public Property IdIngreso() As Integer
        Get
            Return _IdIngreso
        End Get
        Set(ByVal value As Integer)
            _IdIngreso = value
        End Set
    End Property
    Public Property IdDeduccion() As Integer
        Get
            Return _IdDeduccion
        End Get
        Set(ByVal value As Integer)
            _IdDeduccion = value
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

    Public Property IdAP As Integer
        Get
            Return _IdAP
        End Get
        Set(value As Integer)
            _IdAP = value
        End Set
    End Property

    Public Property IdEmpleado As Integer
        Get
            Return _IdEmpleado
        End Get
        Set(value As Integer)
            _IdEmpleado = value
        End Set
    End Property

    Public Property Aplicada As Boolean
        Get
            Return _Aplicada
        End Get
        Set(value As Boolean)
            _Aplicada = value
        End Set
    End Property

    Public Property IdTA As Integer
        Get
            Return _IdTA
        End Get
        Set(value As Integer)
            _IdTA = value
        End Set
    End Property

    Public Property SolicitadoPor As String
        Get
            Return _SolicitadoPor
        End Get
        Set(value As String)
            _SolicitadoPor = value
        End Set
    End Property

    Public Property AprobadoPor As String
        Get
            Return _AprobadoPor
        End Get
        Set(value As String)
            _AprobadoPor = value
        End Set
    End Property

    Public Property FechaAprobado As Date
        Get
            Return _FechaAprobado
        End Get
        Set(value As Date)
            _FechaAprobado = value
        End Set
    End Property

    Public Property FechaAccion As Date
        Get
            Return _FechaAccion
        End Get
        Set(value As Date)
            _FechaAccion = value
        End Set
    End Property

    Public Property IdTipoAusencia As Integer
        Get
            Return _IdTipoAusencia
        End Get
        Set(value As Integer)
            _IdTipoAusencia = value
        End Set
    End Property

    Public Property Cantidad As Double
        Get
            Return _Cantidad
        End Get
        Set(value As Double)
            _Cantidad = value
        End Set
    End Property

    Public Property Comentarios As String
        Get
            Return _Comentarios
        End Get
        Set(value As String)
            _Comentarios = value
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

    Public Property AplicaLiquidacion As Boolean
        Get
            Return _AplicaLiquidacion
        End Get
        Set(value As Boolean)
            _AplicaLiquidacion = value
        End Set
    End Property
#End Region
End Class
