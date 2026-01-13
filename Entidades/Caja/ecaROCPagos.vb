Public Class ecaROCPagos
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdSalidaCaja As Integer
    Private _IdROC As Integer
    Private _IdCaja As Integer
    Private _ROC As String
    Private _IdDocumento As String
    Private _IdAsiento As String
    Private _IdBanco As Integer
    Private _IdCuenta As Integer
    Private _NoCuenta As String
    Private _IdFormaPago As Integer
    Private _Fecha As String
    Private _Referencia As String
    Private _Beneficiario As String
    Private _Moneda As String
    Private _MontoC As Double
    Private _MontoD As Double
    Private _TasaCambio As Double
    Private _TasaCambioParalelo As Double
    Private _Comision As Double
    Private _Impuesto As Double
    Private _Ajuste As Double
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub caROCPagos()
        IdEmpresa = 0
        IdSalidaCaja = 0
        IdROC = 0
        IdCaja = 0
        ROC = String.Empty
        IdDocumento = String.Empty
        IdAsiento = String.Empty
        IdBanco = 0
        IdCuenta = 0
        NoCuenta = String.Empty
        _IdFormaPago = 0
        Fecha = String.Empty
        Referencia = String.Empty
        Beneficiario = String.Empty
        Moneda = String.Empty
        MontoC = 0
        MontoD = 0
        TasaCambio = 0
        TasaCambioParalelo = 0
        Comision = 0
        Impuesto = 0
        Ajuste = 0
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

    Public Property IdFormaPago As Integer
        Get
            Return _IdFormaPago
        End Get
        Set(value As Integer)
            _IdFormaPago = value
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

    Public Property IdSalidaCaja As Integer
        Get
            Return _IdSalidaCaja
        End Get
        Set(value As Integer)
            _IdSalidaCaja = value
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

    Public Property NoCuenta As String
        Get
            Return _NoCuenta
        End Get
        Set(value As String)
            _NoCuenta = value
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

    Public Property Beneficiario As String
        Get
            Return _Beneficiario
        End Get
        Set(value As String)
            _Beneficiario = value
        End Set
    End Property

    Public Property Comision As Double
        Get
            Return _Comision
        End Get
        Set(value As Double)
            _Comision = value
        End Set
    End Property

    Public Property Impuesto As Double
        Get
            Return _Impuesto
        End Get
        Set(value As Double)
            _Impuesto = value
        End Set
    End Property

    Public Property Ajuste As Double
        Get
            Return _Ajuste
        End Get
        Set(value As Double)
            _Ajuste = value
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

    Public Property IdDocumento As String
        Get
            Return _IdDocumento
        End Get
        Set(value As String)
            _IdDocumento = value
        End Set
    End Property

    Public Property IdAsiento As String
        Get
            Return _IdAsiento
        End Get
        Set(value As String)
            _IdAsiento = value
        End Set
    End Property
#End Region
End Class
