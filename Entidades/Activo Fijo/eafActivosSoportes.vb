Public Class eafActivosSoportes
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdLoteActivo As Integer
    Private _IdLoteDetalle As Integer
    Private _Etiqueta As String
    Private _IdSoporte As Integer
    Private _Fecha As String
    Private _TipoDocumento As String
    Private _Descripcion As String
    Private _TipoCambio As Double
    Private _ValorCordobas As Double
    Private _ValorDolares As Double
    Private _Imagen As Byte()
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dafActivosSoportes()
        _IdEmpresa = 0
        IdLoteActivo = 0
        IdLoteDetalle = 0
        _Etiqueta = String.Empty
        _IdSoporte = 0
        Fecha = String.Empty
        _TipoDocumento = String.Empty
        _Descripcion = String.Empty
        TipoCambio = 0
        ValorCordobas = 0
        ValorDolares = 0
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

    Public Property IdLoteActivo As Integer
        Get
            Return _IdLoteActivo
        End Get
        Set(value As Integer)
            _IdLoteActivo = value
        End Set
    End Property

    Public Property IdLoteDetalle As Integer
        Get
            Return _IdLoteDetalle
        End Get
        Set(value As Integer)
            _IdLoteDetalle = value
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

    Public Property TipoCambio As Double
        Get
            Return _TipoCambio
        End Get
        Set(value As Double)
            _TipoCambio = value
        End Set
    End Property

    Public Property ValorCordobas As Double
        Get
            Return _ValorCordobas
        End Get
        Set(value As Double)
            _ValorCordobas = value
        End Set
    End Property

    Public Property ValorDolares As Double
        Get
            Return _ValorDolares
        End Get
        Set(value As Double)
            _ValorDolares = value
        End Set
    End Property

#End Region
End Class
