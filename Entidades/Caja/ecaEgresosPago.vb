Public Class ecaEgresosPago
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdEgreso As Integer
    Private _IdCaja As Integer
    Private _IdFormaPago As Integer
    Private _Fecha As String
    Private _Concepto As String
    Private _Moneda As String
    Private _ValorCordobas As Double
    Private _ValorDolares As Double
    Private _TasaCambio As Double
    Private _TasaCambioParalela As Double
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dcaEgresosPago()
        IdEmpresa = 0
        IdEgreso = 0
        IdCaja = 0
        IdFormaPago = 0
        Fecha = String.Empty
        Concepto = String.Empty
        Moneda = String.Empty
        ValorCordobas = 0
        ValorDolares = 0
        TasaCambio = 0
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

    Public Property IdEgreso As Integer
        Get
            Return _IdEgreso
        End Get
        Set(value As Integer)
            _IdEgreso = value
        End Set
    End Property

    Public Property IdCaja As Integer
        Get
            Return _IdCaja
        End Get
        Set(value As Integer)
            _IdCaja = value
        End Set
    End Property

    Public Property IdFormaPago As Integer
        Get
            Return _IdFormaPago
        End Get
        Set(value As Integer)
            _IdFormaPago = value
        End Set
    End Property

    Public Property Moneda As String
        Get
            Return _Moneda
        End Get
        Set(value As String)
            _Moneda = value
        End Set
    End Property

    Public Property ValorCordobas As Double
        Get
            Return _ValorCordobas
        End Get
        Set(value As Double)
            _ValorCordobas = value
        End Set
    End Property

    Public Property ValorDolares As Double
        Get
            Return _ValorDolares
        End Get
        Set(value As Double)
            _ValorDolares = value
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

    Public Property TasaCambioParalela As Double
        Get
            Return _TasaCambioParalela
        End Get
        Set(value As Double)
            _TasaCambioParalela = value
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

    Public Property Fecha As String
        Get
            Return _Fecha
        End Get
        Set(value As String)
            _Fecha = value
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
#End Region
End Class
