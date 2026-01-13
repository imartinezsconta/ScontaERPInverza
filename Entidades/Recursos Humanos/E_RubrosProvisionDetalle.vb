Public Class E_RubrosProvisionDetalle
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdProvision As Integer
    Private _IdIngreso As Integer
    Private _Proporcion As Double
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dRubrosProvisionDetalle()
        IdEmpresa = 0
        IdProvision = 0
        IdIngreso = 0
        Proporcion = 0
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

    Public Property IdProvision As Integer
        Get
            Return _IdProvision
        End Get
        Set(value As Integer)
            _IdProvision = value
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

    Public Property Proporcion As Double
        Get
            Return _Proporcion
        End Get
        Set(value As Double)
            _Proporcion = value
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
