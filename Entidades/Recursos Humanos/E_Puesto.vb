Public Class E_Puesto
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdPuesto As Integer
    Private _Descripcion As String
    Private _Activo As Boolean
    Private _JefeInmediato As String
    Private _DescripcionGeneral As String
    Private _Requisitos As String
    Private _SalarioActual As Double
    Private _SalarioDiario As Double
    Private _Bonificacion As Double
    Private _AjustexDia As Double
    Private _HBxDia As Double
    Private _IdIngreso As Double
    Private _Viatico As Boolean
    Private _ValorViatico As Double
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub D_Puesto()
        IdEmpresa = 0
        _IdPuesto = 0
        _Descripcion = String.Empty
        _Activo = False
        _JefeInmediato = String.Empty
        _DescripcionGeneral = String.Empty
        _Requisitos = String.Empty
        _SalarioActual = 0
        _SalarioDiario = 0
        _Bonificacion = 0
        _AjustexDia = 0
        _HBxDia = 0
        IdIngreso = 0
        Viatico = False
        ValorViatico = 0
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property AjustexDia As Double
        Get
            Return _AjustexDia
        End Get
        Set(ByVal value As Double)
            _AjustexDia = value
        End Set
    End Property
    Public Property Bonificacion As Double
        Get
            Return _Bonificacion
        End Get
        Set(ByVal value As Double)
            _Bonificacion = value
        End Set
    End Property
    Public Property HBxDia As Double
        Get
            Return _HBxDia
        End Get
        Set(ByVal value As Double)
            _HBxDia = value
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
    Public Property Descripcion() As String
        Get
            Return _Descripcion
        End Get
        Set(ByVal value As String)
            _Descripcion = value
        End Set
    End Property
    Public Property Activo() As Boolean
        Get
            Return _Activo
        End Get
        Set(ByVal value As Boolean)
            _Activo = value
        End Set
    End Property
    Public Property JefeInmediato() As String
        Get
            Return _JefeInmediato
        End Get
        Set(ByVal value As String)
            _JefeInmediato = value
        End Set
    End Property
    Public Property DescripcionGeneral() As String
        Get
            Return _DescripcionGeneral
        End Get
        Set(ByVal value As String)
            _DescripcionGeneral = value
        End Set
    End Property
    Public Property Requisitos() As String
        Get
            Return _Requisitos
        End Get
        Set(ByVal value As String)
            _Requisitos = value
        End Set
    End Property
    Public Property SalarioActual() As Double
        Get
            Return _SalarioActual
        End Get
        Set(ByVal value As Double)
            _SalarioActual = value
        End Set
    End Property
    Public Property SalarioDiario As Double
        Get
            Return _SalarioDiario
        End Get
        Set(ByVal value As Double)
            _SalarioDiario = value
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

    Public Property Viatico As Boolean
        Get
            Return _Viatico
        End Get
        Set(value As Boolean)
            _Viatico = value
        End Set
    End Property

    Public Property ValorViatico As Double
        Get
            Return _ValorViatico
        End Get
        Set(value As Double)
            _ValorViatico = value
        End Set
    End Property

    Public Property IdIngreso As Double
        Get
            Return _IdIngreso
        End Get
        Set(value As Double)
            _IdIngreso = value
        End Set
    End Property
#End Region
End Class
