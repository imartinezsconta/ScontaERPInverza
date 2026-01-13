Public Class E_ValoresIR
#Region "Atributos"
    Private _Categoria As String
    Private _SalarioDesde As Double
    Private _SalarioHasta As Double
    Private _MontoFijo As Double
    Private _Porcentaje As Double
    Private _SobreExcesoDe As Double
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub D_ValoresIR()
        _Categoria = String.Empty
        _SalarioDesde = 0
        _SalarioHasta = 0
        _MontoFijo = 0
        _Porcentaje = 0
        _SobreExcesoDe = 0
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property Categoria() As String
        Get
            Return _Categoria
        End Get
        Set(ByVal value As String)
            _Categoria = value
        End Set
    End Property
    Public Property SalarioDesde() As Double
        Get
            Return _SalarioDesde
        End Get
        Set(ByVal value As Double)
            _SalarioDesde = value
        End Set
    End Property
    Public Property SalarioHasta() As Double
        Get
            Return _SalarioHasta
        End Get
        Set(ByVal value As Double)
            _SalarioHasta = value
        End Set
    End Property
    Public Property MontoFijo() As Double
        Get
            Return _MontoFijo
        End Get
        Set(ByVal value As Double)
            _MontoFijo = value
        End Set
    End Property
    Public Property Porcentaje() As Double
        Get
            Return _Porcentaje
        End Get
        Set(ByVal value As Double)
            _Porcentaje = value
        End Set
    End Property
    Public Property SobreExcesoDe() As Double
        Get
            Return _SobreExcesoDe
        End Get
        Set(ByVal value As Double)
            _SobreExcesoDe = value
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
#End Region
End Class
