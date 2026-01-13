Public Class ecaROCRetenciones
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdROC As Integer
    Private _ROC As String
    Private _IdRetencion As Integer
    Private _IdFactura As String
    Private _IdPago As Integer
    Private _Moneda As String
    Private _MontoC As Double
    Private _MontoD As Double
    Private _Referencia As String
    Private _TasaCambio As Double
    Private _TasaCambioParalelo As Double
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub caROCRetenciones()
        IdEmpresa = 0
        IdROC = 0
        ROC = String.Empty
        IdRetencion = 0
        IdFactura = String.Empty
        IdPago = 0
        Moneda = String.Empty
        MontoC = 0
        MontoD = 0
        Referencia = String.Empty
        TasaCambio = 0
        TasaCambioParalelo = 0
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

    Public Property IdRetencion As Integer
        Get
            Return _IdRetencion
        End Get
        Set(value As Integer)
            _IdRetencion = value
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

    Public Property Referencia As String
        Get
            Return _Referencia
        End Get
        Set(value As String)
            _Referencia = value
        End Set
    End Property

    Public Property IdFactura As String
        Get
            Return _IdFactura
        End Get
        Set(value As String)
            _IdFactura = value
        End Set
    End Property

    Public Property IdPago As Integer
        Get
            Return _IdPago
        End Get
        Set(value As Integer)
            _IdPago = value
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
#End Region
End Class
