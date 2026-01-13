Public Class e_cTasaCambio
#Region "Atributos"
    Private _Fecha As String
    Private _ValorOficial As Double
    Private _ValorCompra As Double
    Private _ValorVenta As Double
    Private _TasaPromedio As Double
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub c_cTasaCambio()
        _Fecha = String.Empty
        _ValorOficial = 0
        _ValorCompra = 0
        _ValorVenta = 0
        _TasaPromedio = 0
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property Fecha() As String
        Get
            Return _Fecha
        End Get
        Set(ByVal value As String)
            _Fecha = value
        End Set
    End Property
    Public Property TasaPromedio As Double
        Get
            Return _TasaPromedio
        End Get
        Set(ByVal value As Double)
            _TasaPromedio = value
        End Set
    End Property
    Public Property ValorOficial() As Double
        Get
            Return _ValorOficial
        End Get
        Set(ByVal value As Double)
            _ValorOficial = value
        End Set
    End Property
    Public Property ValorCompra() As Double
        Get
            Return _ValorCompra
        End Get
        Set(ByVal value As Double)
            _ValorCompra = value
        End Set
    End Property
    Public Property ValorVenta() As Double
        Get
            Return _ValorVenta
        End Get
        Set(ByVal value As Double)
            _ValorVenta = value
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
#End Region
End Class
