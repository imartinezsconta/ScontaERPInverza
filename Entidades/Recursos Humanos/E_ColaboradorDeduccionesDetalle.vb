Public Class E_ColaboradorDeduccionesDetalle
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdEmpleado As Integer
    Private _IdIngreso As Integer
    Private _Id As Integer
    Private _Linea As Integer
    Private _NombreCompleto As String
    Private _Cantidad As Double
    Private _Valor As Double
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dColaboradorIngresosDetalle()
        IdEmpresa = 0
        IdEmpleado = 0
        IdIngreso = 0
        Id = 0
        Linea = 0
        NombreCompleto = String.Empty
        Cantidad = 0
        _Valor = 0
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

    Public Property IdEmpleado As Integer
        Get
            Return _IdEmpleado
        End Get
        Set(value As Integer)
            _IdEmpleado = value
        End Set
    End Property

    Public Property IdIngreso As Integer
        Get
            Return _IdIngreso
        End Get
        Set(value As Integer)
            _IdIngreso = value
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

    Public Property Linea As Integer
        Get
            Return _Linea
        End Get
        Set(value As Integer)
            _Linea = value
        End Set
    End Property

    Public Property NombreCompleto As String
        Get
            Return _NombreCompleto
        End Get
        Set(value As String)
            _NombreCompleto = value
        End Set
    End Property

    Public Property Valor As Double
        Get
            Return _Valor
        End Get
        Set(value As Double)
            _Valor = value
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

    Public Property Cantidad As Double
        Get
            Return _Cantidad
        End Get
        Set(value As Double)
            _Cantidad = value
        End Set
    End Property
#End Region
End Class
