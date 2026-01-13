Public Class E_RubrosProvision
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdProvision As Integer
    Private _Nombre As String
    Private _CCGasto As String
    Private _CCPagar As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dRubrosProvision()
        IdEmpresa = 0
        IdProvision = 0
        Nombre = String.Empty
        CCGasto = String.Empty
        CCPagar = String.Empty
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

    Public Property Nombre As String
        Get
            Return _Nombre
        End Get
        Set(value As String)
            _Nombre = value
        End Set
    End Property

    Public Property CCGasto As String
        Get
            Return _CCGasto
        End Get
        Set(value As String)
            _CCGasto = value
        End Set
    End Property

    Public Property CCPagar As String
        Get
            Return _CCPagar
        End Get
        Set(value As String)
            _CCPagar = value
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
