Public Class eFamilias
#Region "Atributos"
    Private _IdFamilia As String
    Private _Descripcion As String
    Private _CtaContable As String
    Private _uc As String
    Private _um As String
#End Region

#Region "Constructor"
    Public Sub dFamilias()
        _IdFamilia = String.Empty
        _Descripcion = String.Empty
        _CtaContable = String.Empty
        _uc = String.Empty
        _um = String.Empty
    End Sub
#End Region

#Region "Encapsulamiento"
    Public Property IdFamilia As String
        Get
            Return _IdFamilia
        End Get
        Set(ByVal value As String)
            _IdFamilia = value
        End Set
    End Property
    Public Property Descripcion As String
        Get
            Return _Descripcion
        End Get
        Set(ByVal value As String)
            _Descripcion = value
        End Set
    End Property
    Public Property CtaContable As String
        Get
            Return _CtaContable
        End Get
        Set(ByVal value As String)
            _CtaContable = value
        End Set
    End Property
    Public Property Uc As String
        Get
            Return _uc
        End Get
        Set(ByVal value As String)
            _uc = value
        End Set
    End Property
    Public Property Um As String
        Get
            Return _um
        End Get
        Set(ByVal value As String)
            _um = value
        End Set
    End Property
#End Region

End Class
