Public Class eSalidasDetalle
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdSalida As String
    Private _Contador As Integer
    Private _Id As String
    Private _CodigoAlterno As String
    Private _UnidadMedida As String
    Private _Cantidad As Double
    Private _IdCentroCosto As Integer
    Private _Costo As Double
    Private _IdBodega As Integer
    Private _Aplicada As Boolean
    Private _Anulada As Boolean
    Private _Codigo As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dSalidasDetalle()
        _IdEmpresa = 0
        _IdSalida = String.Empty
        _Contador = 0
        _Id = String.Empty
        CodigoAlterno = String.Empty
        _UnidadMedida = String.Empty
        _Cantidad = 0
        IdCentroCosto = 0
        _Costo = 0
        _IdBodega = 0
        _Aplicada = False
        _Anulada = False
        _Codigo = String.Empty
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property Anulada As Boolean
        Get
            Return _Anulada
        End Get
        Set(ByVal value As Boolean)
            _Anulada = value
        End Set
    End Property
    Public Property Aplicada As Boolean
        Get
            Return _Aplicada
        End Get
        Set(ByVal value As Boolean)
            _Aplicada = value
        End Set
    End Property
    Public Property Cantidad As Double
        Get
            Return _Cantidad
        End Get
        Set(ByVal value As Double)
            _Cantidad = value
        End Set
    End Property
    Public Property Codigo As String
        Get
            Return _Codigo
        End Get
        Set(ByVal value As String)
            _Codigo = value
        End Set
    End Property
    Public Property Contador As Integer
        Get
            Return _Contador
        End Get
        Set(ByVal value As Integer)
            _Contador = value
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
    Public Property Id As String
        Get
            Return _Id
        End Get
        Set(ByVal value As String)
            _Id = value
        End Set
    End Property
    Public Property IdBodega As Integer
        Get
            Return _IdBodega
        End Get
        Set(ByVal value As Integer)
            _IdBodega = value
        End Set
    End Property
    Public Property IdSalida As String
        Get
            Return _IdSalida
        End Get
        Set(ByVal value As String)
            _IdSalida = value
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
    Public Property UnidadMedida As String
        Get
            Return _UnidadMedida
        End Get
        Set(ByVal value As String)
            _UnidadMedida = value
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

    Public Property CodigoAlterno As String
        Get
            Return _CodigoAlterno
        End Get
        Set(value As String)
            _CodigoAlterno = value
        End Set
    End Property

    Public Property IdCentroCosto As Integer
        Get
            Return _IdCentroCosto
        End Get
        Set(value As Integer)
            _IdCentroCosto = value
        End Set
    End Property
#End Region

End Class
