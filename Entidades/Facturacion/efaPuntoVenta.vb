Public Class efaPuntoVenta
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdPuntoVenta As Integer
    Private _Responsable As String
    Private _Ubicacion As String
    Private _SerieFactura As String
    Private _Separador As String
    Private _Longitud As Integer
    Private _UltimaFactura As String
    Private _SerieROC As String
    Private _SeparadorROC As String
    Private _LongitudROC As Integer
    Private _UltimoROC As String
    Private _ItemsxFactura As Integer
    Private _SerieNC As String
    Private _SeparadorNC As String
    Private _LongitudNC As Integer
    Private _UltimaNC As String
    Private _SerieND As String
    Private _SeparadorND As String
    Private _LongitudND As Integer
    Private _UltimaND As String
    Private _Activo As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub ecdPuntoVenta()
        IdEmpresa = 0
        IdPuntoVenta = 0
        Responsable = String.Empty
        Ubicacion = String.Empty
        SerieFactura = String.Empty
        Separador = String.Empty
        Longitud = 0
        UltimaFactura = String.Empty
        SerieROC = String.Empty
        SeparadorROC = String.Empty
        LongitudROC = 0
        UltimoROC = String.Empty
        ItemsxFactura = 0
        SerieNC = String.Empty
        SeparadorNC = String.Empty
        LongitudNC = 0
        UltimaND = String.Empty
        SerieND = String.Empty
        SeparadorND = String.Empty
        LongitudND = 0
        UltimaNC = String.Empty
        Activo = False
        Uc = String.Empty
        Um = String.Empty
    End Sub
#End Region

#Region "Encapuslamiento"
    Public Property IdEmpresa As Integer
        Get
            Return _IdEmpresa
        End Get
        Set(value As Integer)
            _IdEmpresa = value
        End Set
    End Property

    Public Property IdPuntoVenta As Integer
        Get
            Return _IdPuntoVenta
        End Get
        Set(value As Integer)
            _IdPuntoVenta = value
        End Set
    End Property

    Public Property Responsable As String
        Get
            Return _Responsable
        End Get
        Set(value As String)
            _Responsable = value
        End Set
    End Property

    Public Property Ubicacion As String
        Get
            Return _Ubicacion
        End Get
        Set(value As String)
            _Ubicacion = value
        End Set
    End Property

    Public Property UltimaFactura As String
        Get
            Return _UltimaFactura
        End Get
        Set(value As String)
            _UltimaFactura = value
        End Set
    End Property

    Public Property SerieFactura As String
        Get
            Return _SerieFactura
        End Get
        Set(value As String)
            _SerieFactura = value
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

    Public Property Separador As String
        Get
            Return _Separador
        End Get
        Set(value As String)
            _Separador = value
        End Set
    End Property

    Public Property Longitud As Integer
        Get
            Return _Longitud
        End Get
        Set(value As Integer)
            _Longitud = value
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

    Public Property SerieROC As String
        Get
            Return _SerieROC
        End Get
        Set(value As String)
            _SerieROC = value
        End Set
    End Property

    Public Property SeparadorROC As String
        Get
            Return _SeparadorROC
        End Get
        Set(value As String)
            _SeparadorROC = value
        End Set
    End Property

    Public Property LongitudROC As Integer
        Get
            Return _LongitudROC
        End Get
        Set(value As Integer)
            _LongitudROC = value
        End Set
    End Property

    Public Property UltimoROC As String
        Get
            Return _UltimoROC
        End Get
        Set(value As String)
            _UltimoROC = value
        End Set
    End Property

    Public Property ItemsxFactura As Integer
        Get
            Return _ItemsxFactura
        End Get
        Set(value As Integer)
            _ItemsxFactura = value
        End Set
    End Property

    Public Property SerieNC As String
        Get
            Return _SerieNC
        End Get
        Set(value As String)
            _SerieNC = value
        End Set
    End Property

    Public Property SeparadorNC As String
        Get
            Return _SeparadorNC
        End Get
        Set(value As String)
            _SeparadorNC = value
        End Set
    End Property

    Public Property LongitudNC As Integer
        Get
            Return _LongitudNC
        End Get
        Set(value As Integer)
            _LongitudNC = value
        End Set
    End Property

    Public Property UltimaNC As String
        Get
            Return _UltimaNC
        End Get
        Set(value As String)
            _UltimaNC = value
        End Set
    End Property

    Public Property SerieND As String
        Get
            Return _SerieND
        End Get
        Set(value As String)
            _SerieND = value
        End Set
    End Property

    Public Property SeparadorND As String
        Get
            Return _SeparadorND
        End Get
        Set(value As String)
            _SeparadorND = value
        End Set
    End Property

    Public Property LongitudND As Integer
        Get
            Return _LongitudND
        End Get
        Set(value As Integer)
            _LongitudND = value
        End Set
    End Property

    Public Property UltimaND As String
        Get
            Return _UltimaND
        End Get
        Set(value As String)
            _UltimaND = value
        End Set
    End Property
#End Region

End Class
