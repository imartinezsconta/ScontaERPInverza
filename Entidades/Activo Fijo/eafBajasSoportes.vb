Public Class eafBajasSoportes
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _Etiqueta As String
    Private _IdSoporte As Integer
    Private _TipoDocumento As String
    Private _Descripcion As String
    Private _Imagen As Byte()
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub c_cCatalogoContable()
        _IdEmpresa = 0
        _Etiqueta = String.Empty
        _IdSoporte = 0
        _TipoDocumento = String.Empty
        _Descripcion = String.Empty
        _Imagen = Nothing
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdEmpresa() As Integer
        Get
            Return _IdEmpresa
        End Get
        Set(ByVal value As Integer)
            _IdEmpresa = value
        End Set
    End Property

    Public Property IdSoporte() As Integer
        Get
            Return _IdSoporte
        End Get
        Set(ByVal value As Integer)
            _IdSoporte = value
        End Set
    End Property
    Public Property TipoDocumento() As String
        Get
            Return _TipoDocumento
        End Get
        Set(ByVal value As String)
            _TipoDocumento = value
        End Set
    End Property

    Public Property Descripcion() As String
        Get
            Return _Descripcion
        End Get
        Set(ByVal value As String)
            _Descripcion = value
        End Set
    End Property

    Public Property Imagen As Byte()
        Get
            Return _Imagen
        End Get
        Set(ByVal value As Byte())
            _Imagen = value
        End Set
    End Property

    Public Property uc() As String
        Get
            Return _uc
        End Get
        Set(ByVal value As String)
            _uc = value
        End Set
    End Property

    Public Property um() As String
        Get
            Return _um
        End Get
        Set(ByVal value As String)
            _um = value
        End Set
    End Property

    Public Property Etiqueta As String
        Get
            Return _Etiqueta
        End Get
        Set(value As String)
            _Etiqueta = value
        End Set
    End Property

#End Region
End Class
