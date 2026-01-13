Public Class efaDescuentos
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdDescuento As Integer
    Private _Descripcion As String
    Private _Porcentaje As Double
    Private _Activo As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dfaDescuentos()
        _IdEmpresa = 0
        IdDescuento = 0
        Descripcion = String.Empty
        Porcentaje = 0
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

    Public Property IdDescuento As Integer
        Get
            Return _IdDescuento
        End Get
        Set(value As Integer)
            _IdDescuento = value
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

    Public Property Porcentaje As Double
        Get
            Return _Porcentaje
        End Get
        Set(value As Double)
            _Porcentaje = value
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
