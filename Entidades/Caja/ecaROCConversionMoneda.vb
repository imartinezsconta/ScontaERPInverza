Public Class ecaROCConversionMoneda
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdConversion As Integer
    Private _IdROC As Integer
    Private _ROC As String
    Private _IdCajaOrigen As Integer
    Private _IdCajaDestino As Integer
    Private _MonedaOrigen As String
    Private _MonedaDestino As String
    Private _Fecha As String
    Private _IdCliente As Integer
    Private _Concepto As String
    Private _TCOficial As Double
    Private _TCParalelo As Double
    Private _MontoOrigenC As Double
    Private _MontoDestinoC As Double
    Private _MontoOrigenD As Double
    Private _MontoDestinoD As Double
    Private _Aplicada As Boolean
    Private _Contabilizada As Boolean
    Private _IdAsientoContable As String
    Private _IdArqueo As Integer
    Private _Arqueado As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dcaROCConversionMoneda()
        IdEmpresa = 0
        IdConversion = 0
        IdROC = 0
        ROC = String.Empty
        IdCajaOrigen = 0
        IdCajaDestino = 0
        MonedaOrigen = String.Empty
        MonedaDestino = String.Empty
        Fecha = String.Empty
        IdCliente = 0
        Concepto = String.Empty
        TCOficial = 0
        TCParalelo = 0
        MontoOrigenC = 0
        MontoDestinoC = 0
        MontoOrigenD = 0
        MontoDestinoD = 0
        Aplicada = False
        Contabilizada = False
        IdAsientoContable = String.Empty
        IdArqueo = 0
        Arqueado = False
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

    Public Property IdConversion As Integer
        Get
            Return _IdConversion
        End Get
        Set(value As Integer)
            _IdConversion = value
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

    Public Property IdCajaOrigen As Integer
        Get
            Return _IdCajaOrigen
        End Get
        Set(value As Integer)
            _IdCajaOrigen = value
        End Set
    End Property

    Public Property IdCajaDestino As Integer
        Get
            Return _IdCajaDestino
        End Get
        Set(value As Integer)
            _IdCajaDestino = value
        End Set
    End Property

    Public Property MonedaOrigen As String
        Get
            Return _MonedaOrigen
        End Get
        Set(value As String)
            _MonedaOrigen = value
        End Set
    End Property

    Public Property MonedaDestino As String
        Get
            Return _MonedaDestino
        End Get
        Set(value As String)
            _MonedaDestino = value
        End Set
    End Property

    Public Property TCOficial As Double
        Get
            Return _TCOficial
        End Get
        Set(value As Double)
            _TCOficial = value
        End Set
    End Property

    Public Property TCParalelo As Double
        Get
            Return _TCParalelo
        End Get
        Set(value As Double)
            _TCParalelo = value
        End Set
    End Property

    Public Property MontoOrigenC As Double
        Get
            Return _MontoOrigenC
        End Get
        Set(value As Double)
            _MontoOrigenC = value
        End Set
    End Property

    Public Property MontoDestinoC As Double
        Get
            Return _MontoDestinoC
        End Get
        Set(value As Double)
            _MontoDestinoC = value
        End Set
    End Property

    Public Property MontoOrigenD As Double
        Get
            Return _MontoOrigenD
        End Get
        Set(value As Double)
            _MontoOrigenD = value
        End Set
    End Property

    Public Property MontoDestinoD As Double
        Get
            Return _MontoDestinoD
        End Get
        Set(value As Double)
            _MontoDestinoD = value
        End Set
    End Property

    Public Property Aplicada As Boolean
        Get
            Return _Aplicada
        End Get
        Set(value As Boolean)
            _Aplicada = value
        End Set
    End Property

    Public Property Contabilizada As Boolean
        Get
            Return _Contabilizada
        End Get
        Set(value As Boolean)
            _Contabilizada = value
        End Set
    End Property

    Public Property IdAsientoContable As String
        Get
            Return _IdAsientoContable
        End Get
        Set(value As String)
            _IdAsientoContable = value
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

    Public Property IdArqueo As Integer
        Get
            Return _IdArqueo
        End Get
        Set(value As Integer)
            _IdArqueo = value
        End Set
    End Property

    Public Property Arqueado As Boolean
        Get
            Return _Arqueado
        End Get
        Set(value As Boolean)
            _Arqueado = value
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
#End Region

End Class
