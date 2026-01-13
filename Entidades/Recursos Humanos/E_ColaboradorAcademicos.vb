Public Class E_ColaboradorAcademicos
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdEmpleado As Integer
    Private _Id As Integer
    Private _Capacitacion As String
    Private _Fecha As Date
    Private _Titulo As String
    Private _Institucion As String
    Private _Instructor As String
    Private _Comentarios As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Private Sub L_ColaboradorAcademicos()
        _IdEmpleado = 0
        _IdEmpleado = 0
        _Id = 0
        _Capacitacion = String.Empty
        _Fecha = Now
        _Titulo = String.Empty
        _Institucion = String.Empty
        _Instructor = String.Empty
        _Comentarios = String.Empty
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"

    Public Property IdEmpleado() As Integer
        Get
            Return _IdEmpleado
        End Get
        Set(ByVal value As Integer)
            _IdEmpleado = value
        End Set
    End Property
    Public Property Id() As Integer
        Get
            Return _Id
        End Get
        Set(ByVal value As Integer)
            _Id = value
        End Set
    End Property
    Public Property Capacitacion() As String
        Get
            Return _Capacitacion
        End Get
        Set(ByVal value As String)
            _Capacitacion = value
        End Set
    End Property
    Public Property Fecha() As Date
        Get
            Return _Fecha
        End Get
        Set(ByVal value As Date)
            _Fecha = value
        End Set
    End Property
    Public Property Titulo() As String
        Get
            Return _Titulo
        End Get
        Set(ByVal value As String)
            _Titulo = value
        End Set
    End Property
    Public Property Institucion() As String
        Get
            Return _Institucion
        End Get
        Set(ByVal value As String)
            _Institucion = value
        End Set
    End Property
    Public Property Instructor() As String
        Get
            Return _Instructor
        End Get
        Set(ByVal value As String)
            _Instructor = value
        End Set
    End Property
    Public Property Comentarios() As String
        Get
            Return _Comentarios
        End Get
        Set(ByVal value As String)
            _Comentarios = value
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
