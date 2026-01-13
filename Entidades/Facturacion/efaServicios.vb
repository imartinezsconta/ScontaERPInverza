Public Class efaServicios
#Region "Atributos"
    Private _IdServicio As String
    Private _IdServicioPadre As String
    Private _Nivel As Integer
    Private _Descripcion As String
    Private _UnidadMedida As String
    Private _Aplicaciones As String
    Private _Imagen As Byte()
    Private _Activo As Boolean
    Private _Transaccional As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dEquiposProductos()
        _IdServicio = String.Empty
        _IdServicioPadre = String.Empty
        _Nivel = 0
        _Descripcion = String.Empty
        _UnidadMedida = String.Empty
        _Aplicaciones = String.Empty
        _Imagen = Nothing
        _Activo = False
        Transaccional = False
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property Activo As Boolean
        Get
            Return _Activo
        End Get
        Set(ByVal value As Boolean)
            _Activo = value
        End Set
    End Property
    Public Property IdServicioPadre As String
        Get
            Return _IdServicioPadre
        End Get
        Set(ByVal value As String)
            _IdServicioPadre = value
        End Set
    End Property
    Public Property IdServicio As String
        Get
            Return _IdServicio
        End Get
        Set(ByVal value As String)
            _IdServicio = value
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
    Public Property Nivel As Integer
        Get
            Return _Nivel
        End Get
        Set(ByVal value As Integer)
            _Nivel = value
        End Set
    End Property
    Public Property Aplicaciones As String
        Get
            Return _Aplicaciones
        End Get
        Set(ByVal value As String)
            _Aplicaciones = value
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
    Public Property UnidadMedida As String
        Get
            Return _UnidadMedida
        End Get
        Set(ByVal value As String)
            _UnidadMedida = value
        End Set
    End Property

    Public Property Transaccional As Boolean
        Get
            Return _Transaccional
        End Get
        Set(value As Boolean)
            _Transaccional = value
        End Set
    End Property
#End Region

End Class
