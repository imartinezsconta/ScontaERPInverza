Public Class efaCatalogoSoporteClientes
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdSoporteCliente As String
    Private _NombreSoporte As String
    Private _Activo As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dfaCatalogoSoporteClientes()
        IdEmpresa = 0
        IdSoporteCliente = 0
        NombreSoporte = String.Empty
        Activo = False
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

    Public Property IdSoporteCliente As String
        Get
            Return _IdSoporteCliente
        End Get
        Set(value As String)
            _IdSoporteCliente = value
        End Set
    End Property

    Public Property NombreSoporte As String
        Get
            Return _NombreSoporte
        End Get
        Set(value As String)
            _NombreSoporte = value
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
#End Region

End Class
