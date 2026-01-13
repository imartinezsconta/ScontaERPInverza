Public Class efaComisionAuxiliar
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdAuxiliar As Integer
    Private _IdComision As Integer
    Private _PorcentajeInicial As Decimal
    Private _PorcentajeFinal As Decimal
    Private _PorcentajeComisionVehiculo As Decimal
    Private _Contado As Double
    Private _CreditoCorriente As Double
    Private _De1a30dias As Double
    Private _De31a60dias As Double
    Private _De61amasdias As Double
    Private _PorcentajeCxR As Decimal
    Private _Uc As String
    Private _Um As String
#End Region

#Region "Constructor"
    Public Sub dfaComisionAuxiliar()
        IdEmpresa = 0
        IdAuxiliar = 0
        IdComision = 0
        PorcentajeInicial = 0.00
        PorcentajeFinal = 0.00
        PorcentajeComisionVehiculo = 0.00
        Contado = 0.00
        CreditoCorriente = 0.00
        De1a30dias = 0.00
        De31a60dias = 0.00
        De61amasdias = 0.00
        PorcentajeCxR = 0.00
        PorcentajeCxR = 0.00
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
    Public Property IdAuxiliar As Integer
        Get
            Return _IdAuxiliar
        End Get
        Set(value As Integer)
            _IdAuxiliar = value
        End Set
    End Property

    Public Property IdComision As Integer
        Get
            Return _IdComision
        End Get
        Set(value As Integer)
            _IdComision = value
        End Set
    End Property

    Public Property PorcentajeInicial As Decimal
        Get
            Return _PorcentajeInicial
        End Get
        Set(value As Decimal)
            _PorcentajeInicial = value
        End Set
    End Property

    Public Property PorcentajeFinal As Decimal
        Get
            Return _PorcentajeFinal
        End Get
        Set(value As Decimal)
            _PorcentajeFinal = value
        End Set
    End Property

    Public Property PorcentajeComisionVehiculo As Decimal
        Get
            Return _PorcentajeComisionVehiculo
        End Get
        Set(value As Decimal)
            _PorcentajeComisionVehiculo = value
        End Set
    End Property

    Public Property PorcentajeCxR As Decimal
        Get
            Return _PorcentajeCxR
        End Get
        Set(value As Decimal)
            _PorcentajeCxR = value
        End Set
    End Property

    Public Property Uc As String
        Get
            Return _Uc
        End Get
        Set(value As String)
            _Uc = value
        End Set
    End Property

    Public Property Um As String
        Get
            Return _Um
        End Get
        Set(value As String)
            _Um = value
        End Set
    End Property

    Public Property Contado As Double
        Get
            Return _Contado
        End Get
        Set(value As Double)
            _Contado = value
        End Set
    End Property

    Public Property CreditoCorriente As Double
        Get
            Return _CreditoCorriente
        End Get
        Set(value As Double)
            _CreditoCorriente = value
        End Set
    End Property

    Public Property De1a30dias As Double
        Get
            Return _De1a30dias
        End Get
        Set(value As Double)
            _De1a30dias = value
        End Set
    End Property

    Public Property De31a60dias As Double
        Get
            Return _De31a60dias
        End Get
        Set(value As Double)
            _De31a60dias = value
        End Set
    End Property

    Public Property De61amasdias As Double
        Get
            Return _De61amasdias
        End Get
        Set(value As Double)
            _De61amasdias = value
        End Set
    End Property
#End Region
End Class
