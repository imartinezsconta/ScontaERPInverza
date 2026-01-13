Public Class E_NominasINSS
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdNominaINSS As Integer
    Private _Descripcion As String
    Private _Activa As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub D_NominasINSS()
        IdEmpresa = 0
        IdNominaINSS = 0
        Descripcion = String.Empty
        Activa = False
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

    Public Property IdNominaINSS As Integer
        Get
            Return _IdNominaINSS
        End Get
        Set(value As Integer)
            _IdNominaINSS = value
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

    Public Property Activa As Boolean
        Get
            Return _Activa
        End Get
        Set(value As Boolean)
            _Activa = value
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
