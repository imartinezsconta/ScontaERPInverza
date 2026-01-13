Public Class eHojadeTrabajoMO
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdHojaTrabajo As String
    Private _Linea As Integer
    Private _ManodeObra As String
    Private _Externa As Boolean
    Private _IdEmpleado As String
    Private _NombreCompleto As String
    Private _SalarioxHoras As Double
    Private _Horas As Double
    Private _Costo As Double
    Private _Observaciones As String
    Private _ProveedorMO As String
    Private _Aprobada As Boolean
    Private _Cerrada As Boolean
    Private _Anulada As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dHojadeTrabajoMO()
        _IdEmpresa = 0
        _IdHojaTrabajo = String.Empty
        _Linea = 0
        _ManodeObra = String.Empty
        _IdEmpleado = String.Empty
        _NombreCompleto = String.Empty
        _SalarioxHoras = 0
        _Horas = 0
        _Costo = 0
        _Observaciones = String.Empty
        _Externa = False
        _ProveedorMO = String.Empty
        _Aprobada = False
        _Cerrada = False
        _Anulada = False
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property Aprobada As Boolean
        Get
            Return _Aprobada
        End Get
        Set(ByVal value As Boolean)
            _Aprobada = value
        End Set
    End Property
    Public Property Horas As Double
        Get
            Return _Horas
        End Get
        Set(ByVal value As Double)
            _Horas = value
        End Set
    End Property
    Public Property IdEmpleado As String
        Get
            Return _IdEmpleado
        End Get
        Set(ByVal value As String)
            _IdEmpleado = value
        End Set
    End Property
    Public Property IdHojaTrabajo As String
        Get
            Return _IdHojaTrabajo
        End Get
        Set(ByVal value As String)
            _IdHojaTrabajo = value
        End Set
    End Property
    Public Property Linea As Integer
        Get
            Return _Linea
        End Get
        Set(ByVal value As Integer)
            _Linea = value
        End Set
    End Property
    Public Property ManodeObra As String
        Get
            Return _ManodeObra
        End Get
        Set(ByVal value As String)
            _ManodeObra = value
        End Set
    End Property
    Public Property Costo As Double
        Get
            Return _Costo
        End Get
        Set(ByVal value As Double)
            _Costo = value
        End Set
    End Property
    Public Property NombreCompleto As String
        Get
            Return _NombreCompleto
        End Get
        Set(ByVal value As String)
            _NombreCompleto = value
        End Set
    End Property
    Public Property Observaciones As String
        Get
            Return _Observaciones
        End Get
        Set(ByVal value As String)
            _Observaciones = value
        End Set
    End Property
    Public Property Externa As Boolean
        Get
            Return _Externa
        End Get
        Set(ByVal value As Boolean)
            _Externa = value
        End Set
    End Property
    Public Property ProveedorMO As String
        Get
            Return _ProveedorMO
        End Get
        Set(ByVal value As String)
            _ProveedorMO = value
        End Set
    End Property
    Public Property Cerrada As Boolean
        Get
            Return _Cerrada
        End Get
        Set(ByVal value As Boolean)
            _Cerrada = value
        End Set
    End Property
    Public Property Anulada As Boolean
        Get
            Return _Anulada
        End Get
        Set(ByVal value As Boolean)
            _Anulada = value
        End Set
    End Property
    Public Property SalarioxHoras As Double
        Get
            Return _SalarioxHoras
        End Get
        Set(ByVal value As Double)
            _SalarioxHoras = value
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

    Public Property IdEmpresa As Integer
        Get
            Return _IdEmpresa
        End Get
        Set(ByVal value As Integer)
            _IdEmpresa = value
        End Set
    End Property
#End Region

End Class
