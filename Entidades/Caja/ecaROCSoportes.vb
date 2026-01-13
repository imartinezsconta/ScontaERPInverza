Public Class ecaROCSoportes
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdROC As Integer
    Private _ROC As String
    Private _IdSoporte As Integer
    Private _Descripcion As String
    Private _NombreArchivo As String
    Private _ImagenSoporte As Byte()
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dcaROCSoportes()
        IdEmpresa = 0
        IdROC = 0
        ROC = String.Empty
        IdSoporte = 0
        Descripcion = String.Empty
        NombreArchivo = String.Empty
        ImagenSoporte = Nothing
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

    Public Property IdSoporte As Integer
        Get
            Return _IdSoporte
        End Get
        Set(value As Integer)
            _IdSoporte = value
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

    Public Property NombreArchivo As String
        Get
            Return _NombreArchivo
        End Get
        Set(value As String)
            _NombreArchivo = value
        End Set
    End Property

    Public Property ImagenSoporte As Byte()
        Get
            Return _ImagenSoporte
        End Get
        Set(value As Byte())
            _ImagenSoporte = value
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
