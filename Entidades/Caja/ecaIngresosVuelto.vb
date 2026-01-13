Public Class ecaIngresosVuelto
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdIngreso As Integer
    Private _Id As Integer
    Private _Moneda As String
    Private _Denominacion As Double
    Private _Cantidad As Integer
    Private _VueltoCordobas As Double
    Private _VueltoDolares As Double
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dcaIngresosVuelto()
        IdEmpresa = 0
        IdIngreso = 0
        Id = 0
        Moneda = String.Empty
        Denominacion = 0
        Cantidad = 0
        VueltoCordobas = 0
        VueltoDolares = 0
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

    Public Property Id As Integer
        Get
            Return _Id
        End Get
        Set(value As Integer)
            _Id = value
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

    Public Property Denominacion As Double
        Get
            Return _Denominacion
        End Get
        Set(value As Double)
            _Denominacion = value
        End Set
    End Property

    Public Property Cantidad As Integer
        Get
            Return _Cantidad
        End Get
        Set(value As Integer)
            _Cantidad = value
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
