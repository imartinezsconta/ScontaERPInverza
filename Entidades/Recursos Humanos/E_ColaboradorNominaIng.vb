Public Class E_ColaboradorNominaIng
#Region "Atributos"
    Private _Comprobante As Integer
    Private _IdIngreso As Integer
    Private _Total As Double
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub D_ColaboradorNominaIng()
        _Comprobante = 0
        _IdIngreso = 0
        _Total = 0
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property Comprobante() As Integer
        Get
            Return _Comprobante
        End Get
        Set(ByVal value As Integer)
            _Comprobante = value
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
    Public Property Total() As Double
        Get
            Return _Total
        End Get
        Set(ByVal value As Double)
            _Total = value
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
