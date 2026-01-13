Public Class eConexionBD
#Region "Atributos"
    Private _ServidorBD As String
    Private _BD As String
    Private _UsuarioBD As String
    Private _PasswordBD As String
#End Region

#Region "Constructor"
    Public Sub deConexionBD()
        ServidorBD = String.Empty
        BD = String.Empty
        UsuarioBD = String.Empty
        PasswordBD = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property ServidorBD As String
        Get
            Return _ServidorBD
        End Get
        Set(value As String)
            _ServidorBD = value
        End Set
    End Property

    Public Property BD As String
        Get
            Return _BD
        End Get
        Set(value As String)
            _BD = value
        End Set
    End Property

    Public Property UsuarioBD As String
        Get
            Return _UsuarioBD
        End Get
        Set(value As String)
            _UsuarioBD = value
        End Set
    End Property

    Public Property PasswordBD As String
        Get
            Return _PasswordBD
        End Get
        Set(value As String)
            _PasswordBD = value
        End Set
    End Property
#End Region
End Class
