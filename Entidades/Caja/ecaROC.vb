Public Class ecaROC
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdROC As Integer
    Private _ROC As String
    Private _IdCliente As Integer
    Private _ClienteContado As String
    Private _IdCaja As Integer
    Private _Fecha As String
    Private _IdFormaPago As Integer
    Private _IdTipoPago As Integer
    Private _Concepto As String
    Private _Descripcion As String
    Private _TasaCambio As Double
    Private _TasaCambioParalelo As Double
    Private _MontoC As Double
    Private _MontoD As Double
    Private _Moneda As String
    Private _MonedaPago As String
    Private _TipoROC As String
    Private _AplicadoBanco As Boolean
    Private _IdDocumento As String
    Private _IdPuntoVenta As Integer
    Private _Anulado As Boolean
    Private _Contabilizado As Boolean
    Private _AsientoContable As String
    Private _IdCentroCosto As Integer
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dcaROC()
        IdEmpresa = 0
        IdROC = 0
        ROC = String.Empty
        IdCliente = 0
        ClienteContado = String.Empty
        IdCaja = 0
        Fecha = String.Empty
        IdFormaPago = 0
        _IdTipoPago = 0
        Concepto = String.Empty
        Descripcion = String.Empty
        TasaCambio = 0
        TasaCambioParalelo = 0
        MontoC = 0
        MontoD = 0
        Moneda = String.Empty
        MonedaPago = String.Empty
        TipoROC = String.Empty
        AplicadoBanco = False
        IdDocumento = String.Empty
        IdPuntoVenta = 0
        Anulado = False
        Contabilizado = False
        AsientoContable = String.Empty
        IdCentroCosto = 0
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

    Public Property IdROC As Integer
        Get
            Return _IdROC
        End Get
        Set(value As Integer)
            _IdROC = value
        End Set
    End Property

    Public Property ROC As String
        Get
            Return _ROC
        End Get
        Set(value As String)
            _ROC = value
        End Set
    End Property

    Public Property IdCliente As Integer
        Get
            Return _IdCliente
        End Get
        Set(value As Integer)
            _IdCliente = value
        End Set
    End Property

    Public Property Fecha As String
        Get
            Return _Fecha
        End Get
        Set(value As String)
            _Fecha = value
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

    Public Property Concepto As String
        Get
            Return _Concepto
        End Get
        Set(value As String)
            _Concepto = value
        End Set
    End Property

    Public Property TasaCambio As Double
        Get
            Return _TasaCambio
        End Get
        Set(value As Double)
            _TasaCambio = value
        End Set
    End Property

    Public Property TasaCambioParalelo As Double
        Get
            Return _TasaCambioParalelo
        End Get
        Set(value As Double)
            _TasaCambioParalelo = value
        End Set
    End Property

    Public Property MontoC As Double
        Get
            Return _MontoC
        End Get
        Set(value As Double)
            _MontoC = value
        End Set
    End Property

    Public Property MontoD As Double
        Get
            Return _MontoD
        End Get
        Set(value As Double)
            _MontoD = value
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

    Public Property TipoROC As String
        Get
            Return _TipoROC
        End Get
        Set(value As String)
            _TipoROC = value
        End Set
    End Property

    Public Property AplicadoBanco As Boolean
        Get
            Return _AplicadoBanco
        End Get
        Set(value As Boolean)
            _AplicadoBanco = value
        End Set
    End Property

    Public Property IdDocumento As String
        Get
            Return _IdDocumento
        End Get
        Set(value As String)
            _IdDocumento = value
        End Set
    End Property

    Public Property Anulado As Boolean
        Get
            Return _Anulado
        End Get
        Set(value As Boolean)
            _Anulado = value
        End Set
    End Property

    Public Property Contabilizado As Boolean
        Get
            Return _Contabilizado
        End Get
        Set(value As Boolean)
            _Contabilizado = value
        End Set
    End Property

    Public Property AsientoContable As String
        Get
            Return _AsientoContable
        End Get
        Set(value As String)
            _AsientoContable = value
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

    Public Property MonedaPago As String
        Get
            Return _MonedaPago
        End Get
        Set(value As String)
            _MonedaPago = value
        End Set
    End Property

    Public Property IdCaja As Integer
        Get
            Return _IdCaja
        End Get
        Set(value As Integer)
            _IdCaja = value
        End Set
    End Property

    Public Property IdTipoPago As Integer
        Get
            Return _IdTipoPago
        End Get
        Set(value As Integer)
            _IdTipoPago = value
        End Set
    End Property

    Public Property ClienteContado As String
        Get
            Return _ClienteContado
        End Get
        Set(value As String)
            _ClienteContado = value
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

    Public Property IdPuntoVenta As Integer
        Get
            Return _IdPuntoVenta
        End Get
        Set(value As Integer)
            _IdPuntoVenta = value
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
