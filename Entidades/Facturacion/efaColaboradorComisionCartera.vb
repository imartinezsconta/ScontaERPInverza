Public Class efaColaboradorComisionCartera
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdParametro As Integer
    Private _IdEmpleado As Integer
    Private _TipoCartera As String
    Private _Porcentaje As Double
    Private _Activo As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Private Sub dfaColaboradorComisionCartera()
        IdEmpresa = 0
        IdEmpleado = 0
        IdParametro = 0
        TipoCartera = String.Empty
        Porcentaje = 0.00
        Activo = False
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

    Public Property IdParametro As Integer
        Get
            Return _IdParametro
        End Get
        Set(value As Integer)
            _IdParametro = value
        End Set
    End Property

    Public Property IdEmpleado As Integer
        Get
            Return _IdEmpleado
        End Get
        Set(value As Integer)
            _IdEmpleado = value
        End Set
    End Property

    Public Property TipoCartera As String
        Get
            Return _TipoCartera
        End Get
        Set(value As String)
            _TipoCartera = value
        End Set
    End Property

    Public Property Porcentaje As Double
        Get
            Return _Porcentaje
        End Get
        Set(value As Double)
            _Porcentaje = value
        End Set
    End Property

    Public Property Activo As Boolean
        Get
            Return _Activo
        End Get
        Set(value As Boolean)
            _Activo = value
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
