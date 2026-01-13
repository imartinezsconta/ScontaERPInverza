Public Class eCatTipoGastosPoliza
#Region "Atributos"
    Private _id_empresa As Integer
    Private _Id As Integer
    Private _Descripcion As String
    Private _Activo As Boolean
    Private _TipoGasto As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Encapsulamiento"


    Public Property id_empresa As Integer
        Get
            Return _id_empresa
        End Get
        Set(value As Integer)
            _id_empresa = value
        End Set
    End Property


    Public Property Id As Integer
        Get
            Return _Id
        End Get
        Set(value As Integer)
            _Id = value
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

    Public Property Activo As Boolean
        Get
            Return _Activo
        End Get
        Set(value As Boolean)
            _Activo = value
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

    Public Property TipoGasto As String
        Get
            Return _TipoGasto
        End Get
        Set(value As String)
            _TipoGasto = value
        End Set
    End Property
#End Region

#Region "Constructor"
    Public Sub dLiquidacionPoliza()
        Id = 0
        id_empresa = 0
        Descripcion = String.Empty
        Activo = False
        TipoGasto = String.Empty
        Uc = String.Empty
        Um = String.Empty
    End Sub
#End Region


End Class
