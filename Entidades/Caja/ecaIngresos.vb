Public Class ecaIngresos
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdIngreso As Integer
    Private _Fecha As String
    Private _IdTipoIngreso As Integer
    Private _Documento As String
    Private _Concepto As String
    Private _IdCliente As Integer
    Private _IngresoCordobas As Double
    Private _IngresoDolares As Double
    Private _ValorIngreso As Double
    Private _VueltoCordobas As Double
    Private _VueltoDolares As Double
    Private _TasaCambio As Double
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dcaIngresos()
        IdEmpresa = 0
        IdIngreso = 0
        Fecha = String.Empty
        _IdTipoIngreso = 0
        Documento = String.Empty
        Concepto = String.Empty
        IdCliente = 0
        IngresoCordobas = 0
        IngresoDolares = 0
        ValorIngreso = 0
        VueltoCordobas = 0
        VueltoDolares = 0
        TasaCambio = 0
        Uc = String.Empty
        Um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdIngreso As Integer
        Get
            Return _IdIngreso
        End Get
        Set(value As Integer)
            _IdIngreso = value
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

    Public Property IdTipoIngreso As Integer
        Get
            Return _IdTipoIngreso
        End Get
        Set(value As Integer)
            _IdTipoIngreso = value
        End Set
    End Property

    Public Property Documento As String
        Get
            Return _Documento
        End Get
        Set(value As String)
            _Documento = value
        End Set
    End Property

    Public Property Concepto As String
        Get
            Return _Concepto
        End Get
        Set(value As String)
            _Concepto = value
        End Set
    End Property

    Public Property IngresoCordobas As Double
        Get
            Return _IngresoCordobas
        End Get
        Set(value As Double)
            _IngresoCordobas = value
        End Set
    End Property

    Public Property IngresoDolares As Double
        Get
            Return _IngresoDolares
        End Get
        Set(value As Double)
            _IngresoDolares = value
        End Set
    End Property

    Public Property ValorIngreso As Double
        Get
            Return _ValorIngreso
        End Get
        Set(value As Double)
            _ValorIngreso = value
        End Set
    End Property

    Public Property VueltoCordobas As Double
        Get
            Return _VueltoCordobas
        End Get
        Set(value As Double)
            _VueltoCordobas = value
        End Set
    End Property

    Public Property VueltoDolares As Double
        Get
            Return _VueltoDolares
        End Get
        Set(value As Double)
            _VueltoDolares = value
        End Set
    End Property

    Public Property TasaCambio As Double
        Get
            Return _TasaCambio
        End Get
        Set(value As Double)
            _TasaCambio = value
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

    Public Property IdCliente As Integer
        Get
            Return _IdCliente
        End Get
        Set(value As Integer)
            _IdCliente = value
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
#End Region
End Class
