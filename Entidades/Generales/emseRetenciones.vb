Public Class emseRetenciones
#Region "Atributos"
    Private _IdRetencion As Integer
    Private _CodigoDGI As Integer
    Private _Descripcion As String
    Private _Porcentaje As Double
    Private _MontoMinimo As Double
    Private _CuentaContable As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dmseRetenciones()
        IdRetencion = 0
        CodigoDGI = 0
        Descripcion = String.Empty
        Porcentaje = 0
        MontoMinimo = 0
        CuentaContable = String.Empty
        _uc = String.Empty
        um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdRetencion As Integer
        Get
            Return _IdRetencion
        End Get
        Set(value As Integer)
            _IdRetencion = value
        End Set
    End Property

    Public Property CodigoDGI As Integer
        Get
            Return _CodigoDGI
        End Get
        Set(value As Integer)
            _CodigoDGI = value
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

    Public Property CuentaContable As String
        Get
            Return _CuentaContable
        End Get
        Set(value As String)
            _CuentaContable = value
        End Set
    End Property

    Public Property uc As String
        Get
            Return _uc
        End Get
        Set(value As String)
            _uc = value
        End Set
    End Property

    Public Property um As String
        Get
            Return _um
        End Get
        Set(value As String)
            _um = value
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

    Public Property MontoMinimo As Double
        Get
            Return _MontoMinimo
        End Get
        Set(value As Double)
            _MontoMinimo = value
        End Set
    End Property
#End Region

End Class
