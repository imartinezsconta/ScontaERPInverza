Public Class efaZonaGeografica
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdZonaGeografica As Integer
    Private _ZonaGeografica As String
    Private _Descripcion As String
    Private _Activo As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dfaZonaGeografica()
        IdEmpresa = 0
        IdZonaGeografica = 0
        ZonaGeografica = String.Empty
        Descripcion = String.Empty
        _Activo = False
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

    Public Property IdZonaGeografica As Integer
        Get
            Return _IdZonaGeografica
        End Get
        Set(value As Integer)
            _IdZonaGeografica = value
        End Set
    End Property

    Public Property ZonaGeografica As String
        Get
            Return _ZonaGeografica
        End Get
        Set(value As String)
            _ZonaGeografica = value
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

    Public Property Activo As Boolean
        Get
            Return _Activo
        End Get
        Set(ByVal value As Boolean)
            _Activo = value
        End Set
    End Property
#End Region
End Class
