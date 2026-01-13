Public Class ebcChequesSeccion
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdArchivo As Integer
    Private _IdBanco As Integer
    Private _IdCuenta As Integer
    Private _IdSeccion As Integer
    Private _Nombre As String
    Private _Alto As Double
    Private _Activo As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dfaPlantillaSecionClientes()
        IdEmpresa = 0
        IdArchivo = 0
        IdBanco = 0
        IdCuenta = 0
        IdSeccion = 0
        Nombre = String.Empty
        Alto = 0
        Activo = False
        Uc = String.Empty
        Um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdArchivo As Integer
        Get
            Return _IdArchivo
        End Get
        Set(value As Integer)
            _IdArchivo = value
        End Set
    End Property

    Public Property IdSeccion As Integer
        Get
            Return _IdSeccion
        End Get
        Set(value As Integer)
            _IdSeccion = value
        End Set
    End Property

    Public Property Nombre As String
        Get
            Return _Nombre
        End Get
        Set(value As String)
            _Nombre = value
        End Set
    End Property

    Public Property Alto As Double
        Get
            Return _Alto
        End Get
        Set(value As Double)
            _Alto = value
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

    Public Property IdEmpresa As Integer
        Get
            Return _IdEmpresa
        End Get
        Set(value As Integer)
            _IdEmpresa = value
        End Set
    End Property

    Public Property IdBanco As Integer
        Get
            Return _IdBanco
        End Get
        Set(value As Integer)
            _IdBanco = value
        End Set
    End Property

    Public Property IdCuenta As Integer
        Get
            Return _IdCuenta
        End Get
        Set(value As Integer)
            _IdCuenta = value
        End Set
    End Property
#End Region

End Class
