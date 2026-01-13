Public Class ebcChequesElementos
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdArchivo As Integer
    Private _IdBanco As Integer
    Private _IdCuenta As Integer
    Private _IdSeccion As Integer
    Private _IdElemento As Integer
    Private _Seccion As String
    Private _Nombre As String
    Private _Descripcion As String
    Private _Ancho As Double
    Private _Alto As Double
    Private _PosicionX As Double
    Private _PosicionY As Double
    Private _Letra As Double
    Private _Visible As Boolean
    Private _Activo As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dfaPlantillaElementosClientes()
        IdEmpresa = 0
        IdArchivo = 0
        IdBanco = 0
        IdCuenta = 0
        IdSeccion = 0
        IdElemento = 0
        Seccion = String.Empty
        Nombre = String.Empty
        Descripcion = String.Empty
        Ancho = 0
        Alto = 0
        PosicionX = 0
        PosicionY = 0
        Letra = 0
        Visible = False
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

    Public Property IdElemento As Integer
        Get
            Return _IdElemento
        End Get
        Set(value As Integer)
            _IdElemento = value
        End Set
    End Property

    Public Property Seccion As String
        Get
            Return _Seccion
        End Get
        Set(value As String)
            _Seccion = value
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

    Public Property Descripcion As String
        Get
            Return _Descripcion
        End Get
        Set(value As String)
            _Descripcion = value
        End Set
    End Property

    Public Property PosicionX As Double
        Get
            Return _PosicionX
        End Get
        Set(value As Double)
            _PosicionX = value
        End Set
    End Property

    Public Property PosicionY As Double
        Get
            Return _PosicionY
        End Get
        Set(value As Double)
            _PosicionY = value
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

    Public Property Visible As Boolean
        Get
            Return _Visible
        End Get
        Set(value As Boolean)
            _Visible = value
        End Set
    End Property

    Public Property Ancho As Double
        Get
            Return _Ancho
        End Get
        Set(value As Double)
            _Ancho = value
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

    Public Property Letra As Double
        Get
            Return _Letra
        End Get
        Set(value As Double)
            _Letra = value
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

    Public Property Alto As Double
        Get
            Return _Alto
        End Get
        Set(value As Double)
            _Alto = value
        End Set
    End Property
#End Region
End Class
