Public Class eHojadeTrabajoIR
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdHojaTrabajo As String
    Private _Linea As Integer
    Private _Id As String
    Private _CantidadSolicitada As Double
    Private _Costo As Double
    Private _CantidadAprobada As Double
    Private _Cerrada As Boolean
    Private _Anulada As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dHojadeTrabajoIR()
        _IdEmpresa = 0
        _IdHojaTrabajo = String.Empty
        _Linea = 0
        _Id = String.Empty
        _CantidadSolicitada = 0
        _CantidadAprobada = 0
        _Costo = 0
        _Cerrada = False
        _Anulada = False
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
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
    Public Property Id As String
        Get
            Return _Id
        End Get
        Set(ByVal value As String)
            _Id = value
        End Set
    End Property
    Public Property CantidadSolicitada As Double
        Get
            Return _CantidadSolicitada
        End Get
        Set(ByVal value As Double)
            _CantidadSolicitada = value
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
    Public Property CantidadAprobada As Double
        Get
            Return _CantidadAprobada
        End Get
        Set(ByVal value As Double)
            _CantidadAprobada = value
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
