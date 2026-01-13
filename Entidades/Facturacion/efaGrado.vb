Public Class efaGrado
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdGrado As Integer
    Private _Descripcion As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dfaGrado()
        IdEmpresa = 0
        IdGrado = 0
        Descripcion = String.Empty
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

    Public Property IdGrado As Integer
        Get
            Return _IdGrado
        End Get
        Set(value As Integer)
            _IdGrado = value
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
