Public Class E_Ingresos
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdIngreso As Integer
    Private _Descripcion As String
    Private _Activo As Boolean
    Private _SujetoINSS As Boolean
    Private _SujetoIR As Boolean
    Private _SujetoAguinaldo As Boolean
    Private _AP As Boolean
    Private _Proporcion As Double
    Private _RestaDiasTrabajados As Boolean
    Private _Clasificacion As String
    Private _ExcluirSalarioProm As Boolean
    Private _AcumulaVacaciones As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub D_Ingresos()
        IdEmpresa = 0
        _IdIngreso = 0
        _Descripcion = String.Empty
        _Activo = False
        _SujetoINSS = False
        _SujetoIR = False
        SujetoAguinaldo = False
        _AP = False
        _Proporcion = 0
        _RestaDiasTrabajados = False
        Clasificacion = String.Empty
        ExcluirSalarioProm = False
        AcumulaVacaciones = False
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdIngreso() As Integer
        Get
            Return _IdIngreso
        End Get
        Set(ByVal value As Integer)
            _IdIngreso = value
        End Set
    End Property
    Public Property Descripcion() As String
        Get
            Return _Descripcion
        End Get
        Set(ByVal value As String)
            _Descripcion = value
        End Set
    End Property
    Public Property Activo() As Boolean
        Get
            Return _Activo
        End Get
        Set(ByVal value As Boolean)
            _Activo = value
        End Set
    End Property
    Public Property SujetoINSS() As Boolean
        Get
            Return _SujetoINSS
        End Get
        Set(ByVal value As Boolean)
            _SujetoINSS = value
        End Set
    End Property
    Public Property SujetoIR() As Boolean
        Get
            Return _SujetoIR
        End Get
        Set(ByVal value As Boolean)
            _SujetoIR = value
        End Set
    End Property
    Public Property AP() As Boolean
        Get
            Return _AP
        End Get
        Set(ByVal value As Boolean)
            _AP = value
        End Set
    End Property
    Public Property Proporcion() As Double
        Get
            Return _Proporcion
        End Get
        Set(ByVal value As Double)
            _Proporcion = value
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
    Public Property RestaDiasTrabajados() As Boolean
        Get
            Return _RestaDiasTrabajados
        End Get
        Set(ByVal value As Boolean)
            _RestaDiasTrabajados = value
        End Set
    End Property

    Public Property SujetoAguinaldo As Boolean
        Get
            Return _SujetoAguinaldo
        End Get
        Set(value As Boolean)
            _SujetoAguinaldo = value
        End Set
    End Property

    Public Property Clasificacion As String
        Get
            Return _Clasificacion
        End Get
        Set(value As String)
            _Clasificacion = value
        End Set
    End Property

    Public Property ExcluirSalarioProm As Boolean
        Get
            Return _ExcluirSalarioProm
        End Get
        Set(value As Boolean)
            _ExcluirSalarioProm = value
        End Set
    End Property

    Public Property AcumulaVacaciones As Boolean
        Get
            Return _AcumulaVacaciones
        End Get
        Set(value As Boolean)
            _AcumulaVacaciones = value
        End Set
    End Property
#End Region
End Class
