Public Class e_cConfigurarCatalogoContable

#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _Separador As String
    Private _Nivel1 As Integer
    Private _Nivel2 As Integer
    Private _Nivel3 As Integer
    Private _Nivel4 As Integer
    Private _Nivel5 As Integer
    Private _Nivel6 As Integer
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dConfigurarCatalogo()
        IdEmpresa = 0
        Separador = String.Empty
        Nivel1 = 0
        Nivel2 = 0
        Nivel3 = 0
        Nivel4 = 0
        Nivel5 = 0
        Nivel6 = 0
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

    Public Property Separador As String
        Get
            Return _Separador
        End Get
        Set(value As String)
            _Separador = value
        End Set
    End Property

    Public Property Nivel1 As Integer
        Get
            Return _Nivel1
        End Get
        Set(value As Integer)
            _Nivel1 = value
        End Set
    End Property

    Public Property Nivel2 As Integer
        Get
            Return _Nivel2
        End Get
        Set(value As Integer)
            _Nivel2 = value
        End Set
    End Property

    Public Property Nivel3 As Integer
        Get
            Return _Nivel3
        End Get
        Set(value As Integer)
            _Nivel3 = value
        End Set
    End Property

    Public Property Nivel4 As Integer
        Get
            Return _Nivel4
        End Get
        Set(value As Integer)
            _Nivel4 = value
        End Set
    End Property

    Public Property Nivel5 As Integer
        Get
            Return _Nivel5
        End Get
        Set(value As Integer)
            _Nivel5 = value
        End Set
    End Property

    Public Property Nivel6 As Integer
        Get
            Return _Nivel6
        End Get
        Set(value As Integer)
            _Nivel6 = value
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
