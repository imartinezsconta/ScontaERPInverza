Public Class eDispositivos
#Region "Atributos"
    Private _IdDispositivo As String
    Private _Descripcion As String
    Private _Observaciones As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dDispostivos()
        _IdDispositivo = String.Empty
        _Descripcion = String.Empty
        _Observaciones = String.Empty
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
    Public Property Descripcion As String
        Get
            Return _Descripcion
        End Get
        Set(ByVal value As String)
            _Descripcion = value
        End Set
    End Property
    Public Property Observaciones As String
        Get
            Return _Observaciones
        End Get
        Set(ByVal value As String)
            _Observaciones = value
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
