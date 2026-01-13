Public Class E_ColaboradorDeducciones
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdDeduccion As Integer
    Private _Id As Integer
    Private _Fecha As String
    Private _Descripcion As String
    Private _Aplicado As Boolean
    Private _Anulado As Boolean
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dColaboradorIngresos()
        IdEmpresa = 0
        _IdDeduccion = 0
        Id = 0
        Fecha = String.Empty
        Descripcion = String.Empty
        Aplicado = False
        Anulado = False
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

    Public Property IdDeduccion As Integer
        Get
            Return _IdDeduccion
        End Get
        Set(value As Integer)
            _IdDeduccion = value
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

    Public Property Fecha As String
        Get
            Return _Fecha
        End Get
        Set(value As String)
            _Fecha = value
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

    Public Property Aplicado As Boolean
        Get
            Return _Aplicado
        End Get
        Set(value As Boolean)
            _Aplicado = value
        End Set
    End Property

    Public Property Anulado As Boolean
        Get
            Return _Anulado
        End Get
        Set(value As Boolean)
            _Anulado = value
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
