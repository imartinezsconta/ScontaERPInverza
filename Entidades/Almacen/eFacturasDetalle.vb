Public Class eFacturasDetalle
#Region "Atributos"
    Private _IdFactura As String
    Private _Id As String
    Private _Indice As Integer
    Private _IdBodega As Integer
    Private _UnidadMedida As String
    Private _Cantidad As Double
    Private _PrecioVenta As Double
    Private _Descuento As Double
    Private _Excento As Boolean
    Private _Anulada As Boolean
    Private _IdCombo As String
    Private _Combo As Boolean
    Private _Imprimible As Boolean
    Private _uc As String
#End Region

#Region "Constructor"
    Public Sub dFacturasDetalle()
        IdFactura = String.Empty
        _Id = String.Empty
        _Indice = 0
        _IdBodega = 0
        _UnidadMedida = String.Empty
        _Cantidad = 0
        _PrecioVenta = 0
        _Descuento = 0
        _Excento = False
        _Anulada = False
        IdCombo = String.Empty
        Combo = False
        Imprimible = False
        _uc = String.Empty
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
    Public Property Cantidad As Double
        Get
            Return _Cantidad
        End Get
        Set(ByVal value As Double)
            _Cantidad = value
        End Set
    End Property
    Public Property Descuento As Double
        Get
            Return _Descuento
        End Get
        Set(ByVal value As Double)
            _Descuento = value
        End Set
    End Property
    Public Property Excento As Boolean
        Get
            Return _Excento
        End Get
        Set(ByVal value As Boolean)
            _Excento = value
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
    Public Property IdFactura As String
        Get
            Return _IdFactura
        End Get
        Set(ByVal value As String)
            _IdFactura = value
        End Set
    End Property
    Public Property Indice As Integer
        Get
            Return _Indice
        End Get
        Set(ByVal value As Integer)
            _Indice = value
        End Set
    End Property
    Public Property PrecioVenta As Double
        Get
            Return _PrecioVenta
        End Get
        Set(ByVal value As Double)
            _PrecioVenta = value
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
    Public Property UnidadMedida As String
        Get
            Return _UnidadMedida
        End Get
        Set(ByVal value As String)
            _UnidadMedida = value
        End Set
    End Property

    Public Property IdCombo As String
        Get
            Return _IdCombo
        End Get
        Set(value As String)
            _IdCombo = value
        End Set
    End Property

    Public Property Combo As Boolean
        Get
            Return _Combo
        End Get
        Set(value As Boolean)
            _Combo = value
        End Set
    End Property

    Public Property Imprimible As Boolean
        Get
            Return _Imprimible
        End Get
        Set(value As Boolean)
            _Imprimible = value
        End Set
    End Property
#End Region
End Class
