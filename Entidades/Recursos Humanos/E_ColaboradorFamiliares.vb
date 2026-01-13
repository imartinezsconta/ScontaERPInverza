Public Class E_ColaboradorFamiliares
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdEmpleado As Integer
    Private _Id As Integer
    Private _NombreFamiliar As String
    Private _Sexo As String
    Private _Parentesco As String
    Private _FechaNacimiento As Date
    Private _EstaVivo As Boolean
    Private _EsBeneficiario As Boolean
    Private _AvisarEmergencia As Boolean
    Private _LugarTrabajo As String
    Private _DireccionTrabajo As String
    Private _DireccionDomiciliar As String
    Private _Telefono As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub D_ColaboradorFamiliares()
        IdEmpresa = 0
        _IdEmpleado = 0
        _Id = 0
        _NombreFamiliar = String.Empty
        _Sexo = String.Empty
        _Parentesco = String.Empty
        _FechaNacimiento = Now
        _EstaVivo = False
        _EsBeneficiario = False
        _AvisarEmergencia = False
        _LugarTrabajo = String.Empty
        _DireccionTrabajo = String.Empty
        _DireccionDomiciliar = String.Empty
        _Telefono = String.Empty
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
    Public Property NombreFamiliar() As String
        Get
            Return _NombreFamiliar
        End Get
        Set(ByVal value As String)
            _NombreFamiliar = value
        End Set
    End Property
    Public Property Sexo() As String
        Get
            Return _Sexo
        End Get
        Set(ByVal value As String)
            _Sexo = value
        End Set
    End Property
    Public Property Parentesco() As String
        Get
            Return _Parentesco
        End Get
        Set(ByVal value As String)
            _Parentesco = value
        End Set
    End Property
    Public Property FechaNacimiento() As Date
        Get
            Return _FechaNacimiento
        End Get
        Set(ByVal value As Date)
            _FechaNacimiento = value
        End Set
    End Property
    Public Property EstaVivo() As Boolean
        Get
            Return _EstaVivo
        End Get
        Set(ByVal value As Boolean)
            _EstaVivo = value
        End Set
    End Property
    Public Property EsBeneficiario() As Boolean
        Get
            Return _EsBeneficiario
        End Get
        Set(ByVal value As Boolean)
            _EsBeneficiario = value
        End Set
    End Property
    Public Property AvisarEmergencia() As Boolean
        Get
            Return _AvisarEmergencia
        End Get
        Set(ByVal value As Boolean)
            _AvisarEmergencia = value
        End Set
    End Property
    Public Property LugarTrabajo() As String
        Get
            Return _LugarTrabajo
        End Get
        Set(ByVal value As String)
            _LugarTrabajo = value
        End Set
    End Property
    Public Property DireccionTrabajo() As String
        Get
            Return _DireccionTrabajo
        End Get
        Set(ByVal value As String)
            _DireccionTrabajo = value
        End Set
    End Property
    Public Property DireccionDomiciliar() As String
        Get
            Return _DireccionDomiciliar
        End Get
        Set(ByVal value As String)
            _DireccionDomiciliar = value
        End Set
    End Property
    Public Property Telefono() As String
        Get
            Return _Telefono
        End Get
        Set(ByVal value As String)
            _Telefono = value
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
