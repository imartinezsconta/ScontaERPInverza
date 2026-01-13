Public Class eDispositivosDetalle
#Region "Atributos"
    Private _IdDispositivo As String
    Private _Id As String
    Private _Cantidad As Double
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dDispositivosDetalle()
        _IdDispositivo = String.Empty
        _Id = String.Empty
        _Cantidad = 0
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdDispositivo As String
        Get
            Return _IdDispositivo
        End Get
        Set(ByVal value As String)
            _IdDispositivo = value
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
    Public Property Cantidad As Double
        Get
            Return _Cantidad
        End Get
        Set(ByVal value As Double)
            _Cantidad = value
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
#End Region

End Class
