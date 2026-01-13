Public Class emseTipoCuentaContable
#Region "Atributos"
    Private _IdTipoCuenta As Integer
    Private _Descripcion As String
    Private _SF As Boolean
    Private _ER As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub demseTipoCuentaContable()
        IdTipoCuenta = 0
        Descripcion = String.Empty
        SF = False
        ER = False
        Uc = String.Empty
        Um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdTipoCuenta As Integer
        Get
            Return _IdTipoCuenta
        End Get
        Set(value As Integer)
            _IdTipoCuenta = value
        End Set
    End Property

    Public Property Descripcion As String
        Get
            Return _Descripcion
        End Get
        Set(value As String)
            _Descripcion = value
        End Set
    End Property

    Public Property SF As Boolean
        Get
            Return _SF
        End Get
        Set(value As Boolean)
            _SF = value
        End Set
    End Property

    Public Property ER As Boolean
        Get
            Return _ER
        End Get
        Set(value As Boolean)
            _ER = value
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
#End Region

End Class
