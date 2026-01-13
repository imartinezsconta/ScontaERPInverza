Public Class ecaArqueoDocumentosCordobas
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdArqueo As Integer
    Private _IdCaja As Integer
    Private _Documento As String
    Private _ROC As String
    Private _IdFormaPago As Integer
    Private _Fecha As String
    Private _Monto As Double
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dcaArqueoDocumentosCordobas()
        IdEmpresa = 0
        IdArqueo = 0
        IdCaja = 0
        Documento = String.Empty
        ROC = String.Empty
        IdFormaPago = 0
        Fecha = String.Empty
        Monto = 0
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

    Public Property IdArqueo As Integer
        Get
            Return _IdArqueo
        End Get
        Set(value As Integer)
            _IdArqueo = value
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

    Public Property Documento As String
        Get
            Return _Documento
        End Get
        Set(value As String)
            _Documento = value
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

    Public Property Fecha As String
        Get
            Return _Fecha
        End Get
        Set(value As String)
            _Fecha = value
        End Set
    End Property

    Public Property Monto As Double
        Get
            Return _Monto
        End Get
        Set(value As Double)
            _Monto = value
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

    Public Property ROC As String
        Get
            Return _ROC
        End Get
        Set(value As String)
            _ROC = value
        End Set
    End Property
#End Region

End Class
