Public Class emseFirmas
#Region "Atributos"
    Private _IdEmpresa As Integer
    Private _IdFirma As Integer
    Private _IdModulo As Integer
    Private _ElaboradoPor As String
    Private _ElaboradoCargo As String
    Private _RevisadoPor As String
    Private _RevisadoCargo As String
    Private _AutorizadoPor As String
    Private _AutorizadoCargo As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dmseFirmas()
        IdEmpresa = 0
        IdFirma = 0
        IdModulo = 0
        ElaboradoPor = String.Empty
        ElaboradoCargo = String.Empty
        RevisadoPor = String.Empty
        RevisadoCargo = String.Empty
        AutorizadoPor = String.Empty
        AutorizadoCargo = String.Empty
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

    Public Property IdFirma As Integer
        Get
            Return _IdFirma
        End Get
        Set(value As Integer)
            _IdFirma = value
        End Set
    End Property

    Public Property IdModulo As Integer
        Get
            Return _IdModulo
        End Get
        Set(value As Integer)
            _IdModulo = value
        End Set
    End Property

    Public Property ElaboradoPor As String
        Get
            Return _ElaboradoPor
        End Get
        Set(value As String)
            _ElaboradoPor = value
        End Set
    End Property

    Public Property ElaboradoCargo As String
        Get
            Return _ElaboradoCargo
        End Get
        Set(value As String)
            _ElaboradoCargo = value
        End Set
    End Property

    Public Property RevisadoPor As String
        Get
            Return _RevisadoPor
        End Get
        Set(value As String)
            _RevisadoPor = value
        End Set
    End Property

    Public Property RevisadoCargo As String
        Get
            Return _RevisadoCargo
        End Get
        Set(value As String)
            _RevisadoCargo = value
        End Set
    End Property

    Public Property AutorizadoPor As String
        Get
            Return _AutorizadoPor
        End Get
        Set(value As String)
            _AutorizadoPor = value
        End Set
    End Property

    Public Property AutorizadoCargo As String
        Get
            Return _AutorizadoCargo
        End Get
        Set(value As String)
            _AutorizadoCargo = value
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
