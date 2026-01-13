Public Class emseTipoNovedad
#Region "Atributos"
    Private _TipoNovedad As String
    Private _Descripcion As String
    Private _Activa As Boolean
    Private _Alta As Boolean
    Private _Baja As Boolean
    Private _Normal As Boolean
    Private _Salida As Boolean
    Private _Subsidio As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dmseTipoNovedad()
        TipoNovedad = String.Empty
        Descripcion = String.Empty
        Activa = False
        Alta = False
        Baja = False
        Normal = False
        Salida = False
        Subsidio = False
        Uc = String.Empty
        Um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property TipoNovedad As String
        Get
            Return _TipoNovedad
        End Get
        Set(value As String)
            _TipoNovedad = value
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

    Public Property Alta As Boolean
        Get
            Return _Alta
        End Get
        Set(value As Boolean)
            _Alta = value
        End Set
    End Property

    Public Property Baja As Boolean
        Get
            Return _Baja
        End Get
        Set(value As Boolean)
            _Baja = value
        End Set
    End Property

    Public Property Normal As Boolean
        Get
            Return _Normal
        End Get
        Set(value As Boolean)
            _Normal = value
        End Set
    End Property

    Public Property Salida As Boolean
        Get
            Return _Salida
        End Get
        Set(value As Boolean)
            _Salida = value
        End Set
    End Property

    Public Property Subsidio As Boolean
        Get
            Return _Subsidio
        End Get
        Set(value As Boolean)
            _Subsidio = value
        End Set
    End Property
#End Region
End Class
