Public Class ecaFormasPago
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdFormaPago As Integer
    Private _Descripcion As String
    Private _CCImpuesto As String
    Private _PorcentajeImp As Double
    Private _CCComision As String
    Private _PorcentajeCom As Double
    Private _CCAjuste As String
    Private _CCEgreso As String
    Private _Moneda As String
    Private _PagoParcial As Boolean
    Private _Tarjeta As Boolean
    Private _EgresoCaja As Boolean
    Private _Cambio As Boolean
    Private _Efectivo As Boolean
    Private _Diferencial As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dcaFormasPago()
        IdEmpresa = 0
        IdFormaPago = 0
        Descripcion = String.Empty
        CCImpuesto = String.Empty
        PorcentajeImp = 0
        CCComision = String.Empty
        PorcentajeCom = 0
        CCAjuste = String.Empty
        CCEgreso = String.Empty
        Moneda = String.Empty
        PagoParcial = False
        Tarjeta = False
        EgresoCaja = False
        Cambio = False
        Efectivo = False
        Diferencial = False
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

    Public Property IdFormaPago As Integer
        Get
            Return _IdFormaPago
        End Get
        Set(value As Integer)
            _IdFormaPago = value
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

    Public Property CCImpuesto As String
        Get
            Return _CCImpuesto
        End Get
        Set(value As String)
            _CCImpuesto = value
        End Set
    End Property

    Public Property PorcentajeImp As Double
        Get
            Return _PorcentajeImp
        End Get
        Set(value As Double)
            _PorcentajeImp = value
        End Set
    End Property

    Public Property CCComision As String
        Get
            Return _CCComision
        End Get
        Set(value As String)
            _CCComision = value
        End Set
    End Property

    Public Property PorcentajeCom As Double
        Get
            Return _PorcentajeCom
        End Get
        Set(value As Double)
            _PorcentajeCom = value
        End Set
    End Property

    Public Property CCAjuste As String
        Get
            Return _CCAjuste
        End Get
        Set(value As String)
            _CCAjuste = value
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

    Public Property Moneda As String
        Get
            Return _Moneda
        End Get
        Set(value As String)
            _Moneda = value
        End Set
    End Property

    Public Property PagoParcial As Boolean
        Get
            Return _PagoParcial
        End Get
        Set(value As Boolean)
            _PagoParcial = value
        End Set
    End Property

    Public Property Tarjeta As Boolean
        Get
            Return _Tarjeta
        End Get
        Set(value As Boolean)
            _Tarjeta = value
        End Set
    End Property

    Public Property EgresoCaja As Boolean
        Get
            Return _EgresoCaja
        End Get
        Set(value As Boolean)
            _EgresoCaja = value
        End Set
    End Property

    Public Property CCEgreso As String
        Get
            Return _CCEgreso
        End Get
        Set(value As String)
            _CCEgreso = value
        End Set
    End Property

    Public Property Cambio As Boolean
        Get
            Return _Cambio
        End Get
        Set(value As Boolean)
            _Cambio = value
        End Set
    End Property

    Public Property Efectivo As Boolean
        Get
            Return _Efectivo
        End Get
        Set(value As Boolean)
            _Efectivo = value
        End Set
    End Property

    Public Property Diferencial As Boolean
        Get
            Return _Diferencial
        End Get
        Set(value As Boolean)
            _Diferencial = value
        End Set
    End Property
#End Region
End Class
