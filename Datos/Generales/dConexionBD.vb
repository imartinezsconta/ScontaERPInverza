Imports Entidades

Public Class dConexionBD
    Public Sub ConfigurarPlataformaBD(ByRef eCon As eConexionBD)

        eCon.BD = "SCONTA"
        'eCon.BD = "SCONTAINVERZA"
        'eCon.BD = "CentinelaME"
        'eCon.BD = "CentinelaMEDesa"
        'eCon.BD = "CentinelaMEDesaDos"
        eCon.UsuarioBD = "sa"
        'eCon.UsuarioBD = "celcsaadmin"
        Select Case UCase(My.Computer.Name)
            Case "SCONTA01"
                'eCon.ServidorBD = "CELCSA"
                'eCon.PasswordBD = "celcsa%123"
                'eCon.PasswordBD = "Temporal%123"
                'eCon.ServidorBD = "SRVEDISSA"
                'eCon.PasswordBD = "Millenium%123"
                'eCon.ServidorBD = "BDMILLENIUM"
                'eCon.PasswordBD = "123"
                'eCon.ServidorBD = My.Computer.Name
                'eCon.PasswordBD = "Sebaco%123"
                'eCon.ServidorBD = "FERRETERIA-SOL"
                'eCon.ServidorBD = "LAPTOP-K4M76UUM"
                'eCon.PasswordBD = "Inverporsa%123"
                eCon.ServidorBD = "qwe"
                eCon.PasswordBD = "a123456."
            Case "ALSKMAL"
                eCon.ServidorBD = "qwe"
                eCon.PasswordBD = "a123456."
            Case Else
                eCon.ServidorBD = "192.168.1.254"
                eCon.PasswordBD = "a123456."
        End Select
    End Sub
End Class
