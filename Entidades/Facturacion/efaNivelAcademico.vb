Public Class efaNivelAcademico
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdNivelAcademico As Integer
    Private _Descripcion As String
    Private _CCCxC As String
    Private _CCDescuentos As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dfaNivelAcademico()
        IdEmpresa = 0
        IdNivelAcademico = 0
        Descripcion = String.Empty
        CCCxC = String.Empty
        CCDescuentos = String.Empty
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

    Public Property IdNivelAcademico As Integer
        Get
            Return _IdNivelAcademico
        End Get
        Set(value As Integer)
            _IdNivelAcademico = value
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

    Public Property CCCxC As String
        Get
            Return _CCCxC
        End Get
        Set(value As String)
            _CCCxC = value
        End Set
    End Property

    Public Property CCDescuentos As String
        Get
            Return _CCDescuentos
        End Get
        Set(value As String)
            _CCDescuentos = value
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
