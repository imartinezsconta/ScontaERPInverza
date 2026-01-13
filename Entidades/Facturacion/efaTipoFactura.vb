Public Class efaTipoFactura
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdTipoFactura As String
    Private _Descripcion As String
    Private _IdArchivoPlantilla As Integer
    Private _AplicaDescuento As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dfaTipoFactura()
        IdEmpresa = 0
        IdTipoFactura = String.Empty
        Descripcion = String.Empty
        IdArchivoPlantilla = 0
        AplicaDescuento = False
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

    Public Property IdTipoFactura As String
        Get
            Return _IdTipoFactura
        End Get
        Set(value As String)
            _IdTipoFactura = value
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

    Public Property IdArchivoPlantilla As Integer
        Get
            Return _IdArchivoPlantilla
        End Get
        Set(value As Integer)
            _IdArchivoPlantilla = value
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

    Public Property AplicaDescuento As Boolean
        Get
            Return _AplicaDescuento
        End Get
        Set(value As Boolean)
            _AplicaDescuento = value
        End Set
    End Property
#End Region

End Class
