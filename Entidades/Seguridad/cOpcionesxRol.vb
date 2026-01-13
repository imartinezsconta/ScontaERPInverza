Public Class cOpcionesxRol
#Region "Atributos"
    Private _IdRol As Integer
    Private _IdOpcion As Integer
    Private _IdModulo As Integer
    Private _Activo As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dOpcionesxRol()
        _IdRol = 0
        _IdOpcion = 0
        _IdModulo = 0
        _Activo = False
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property Activo As Boolean
        Get
            Return _Activo
        End Get
        Set(ByVal value As Boolean)
            _Activo = value
        End Set
    End Property
    Public Property IdModulo As Integer
        Get
            Return _IdModulo
        End Get
        Set(ByVal value As Integer)
            _IdModulo = value
        End Set
    End Property
    Public Property IdOpcion As Integer
        Get
            Return _IdOpcion
        End Get
        Set(ByVal value As Integer)
            _IdOpcion = value
        End Set
    End Property
    Public Property IdRol As Integer
        Get
            Return _IdRol
        End Get
        Set(ByVal value As Integer)
            _IdRol = value
        End Set
    End Property
    Public Property Uc As String
        Get
            Return _uc
        End Get
        Set(ByVal value As String)
            _uc = value
        End Set
    End Property
    Public Property Um As String
        Get
            Return _um
        End Get
        Set(ByVal value As String)
            _um = value
        End Set
    End Property
#End Region

End Class
