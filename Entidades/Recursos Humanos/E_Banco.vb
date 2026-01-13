Public Class E_Banco
#Region "Atributos"
    Private _IdBanco As Integer
    Private _NombreBanco As String
    Private _CuentaaDebitar As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub L_Banco()
        _IdBanco = 0
        _NombreBanco = String.Empty
        _CuentaaDebitar = String.Empty
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdBanco()
        Get
            Return _IdBanco
        End Get
        Set(ByVal value)
            _IdBanco = value
        End Set
    End Property

    Public Property NombreBanco()
        Get
            Return _NombreBanco
        End Get
        Set(ByVal value)
            _NombreBanco = value
        End Set
    End Property

    Public Property CuentaaDebitar()
        Get
            Return _CuentaaDebitar
        End Get
        Set(ByVal value)
            _CuentaaDebitar = value
        End Set
    End Property

    Public Property uc()
        Get
            Return _uc
        End Get
        Set(ByVal value)
            _uc = value
        End Set
    End Property

    Public Property um()
        Get
            Return _um
        End Get
        Set(ByVal value)
            _um = value
        End Set
    End Property
#End Region
End Class
