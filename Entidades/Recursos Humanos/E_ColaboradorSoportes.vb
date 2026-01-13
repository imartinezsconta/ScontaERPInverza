Public Class E_ColaboradorSoportes

#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdEmpleado As Integer
    Private _IdSoporte As Integer
    Private _Descripcion As String
    Private _NombreArchivo As String
    Private _ImagenSoporte As Byte()
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dColaboradorSoportes()
        _IdEmpresa = 0
        _IdEmpleado = 0
        _IdSoporte = 0
        _Descripcion = String.Empty
        _NombreArchivo = String.Empty
        _ImagenSoporte = Nothing
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdEmpresa As Integer
        Get
            Return _IdEmpresa
        End Get
        Set(ByVal value As Integer)
            _IdEmpresa = value
        End Set
    End Property
    Public Property IdEmpleado As Integer
        Get
            Return _IdEmpleado
        End Get
        Set(ByVal value As Integer)
            _IdEmpleado = value
        End Set
    End Property
    Public Property IdSoporte As Integer
        Get
            Return _IdSoporte
        End Get
        Set(ByVal value As Integer)
            _IdSoporte = value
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
    Public Property NombreArchivo As String
        Get
            Return _NombreArchivo
        End Get
        Set(ByVal value As String)
            _NombreArchivo = value
        End Set
    End Property
    Public Property ImagenSoporte As Byte()
        Get
            Return _ImagenSoporte
        End Get
        Set(ByVal value As Byte())
            _ImagenSoporte = value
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
