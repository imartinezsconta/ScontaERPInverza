Public Class eCatalogoMarcas
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdMarca As Integer
    Private _Marca As String
    Private _Distribuidor As String
    Private _Activa As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dCatalogoMarcas()
        IdEmpresa = 0
        IdMarca = 0
        Marca = String.Empty
        Distribuidor = String.Empty
        Activa = False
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

    Public Property IdMarca As Integer
        Get
            Return _IdMarca
        End Get
        Set(value As Integer)
            _IdMarca = value
        End Set
    End Property

    Public Property Marca As String
        Get
            Return _Marca
        End Get
        Set(value As String)
            _Marca = value
        End Set
    End Property

    Public Property Distribuidor As String
        Get
            Return _Distribuidor
        End Get
        Set(value As String)
            _Distribuidor = value
        End Set
    End Property

    Public Property Activa As Boolean
        Get
            Return _Activa
        End Get
        Set(value As Boolean)
            _Activa = value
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
#End Region

End Class
