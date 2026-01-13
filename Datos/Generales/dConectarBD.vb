Imports System.Data.SqlClient
Imports Entidades

Public Class dConectarBD
    Implements IDisposable
    Public Conexion As SqlConnection
    Public Servidor As String
    Public UsuarioBD As String
    Public PasswordBD As String
    Public BD As String
    Dim objeCon As New eConexionBD
    Dim objdCon As New dConexionBD

    Public Sub Dispose() Implements IDisposable.Dispose
        If Conexion IsNot Nothing Then
            Conexion.Dispose()
            Conexion = Nothing
        End If
    End Sub

    Public Sub dConectarBD()
        'ConfigurarPlataformaAcceso()
        objdCon.ConfigurarPlataformaBD(objeCon)
        'Conexion = New SqlConnection("Data Source=QWE\SQLS2K12;Initial Catalog=CentinelaInverza;Integrated Security=False;Persist Security Info=True;User ID=sa;Password=a123456.;Connection Timeout=5000")
        'Conexion = New SqlConnection("Data Source=IJMR;Initial Catalog=CentinelaInverza;Integrated Security=False;Persist Security Info=True;User ID=sa;Password=123")
        'Conexion = New SqlConnection("Data Source=CLN-00080500;Initial Catalog=CentinelaInverza;Integrated Security=False;Persist Security Info=True;User ID=sa;Password=a123456.")
        Conexion = New SqlConnection(String.Format("Data Source='{0}';Max Pool Size=10024;Pooling=true;Initial Catalog='{1}';Integrated Security=False;Persist Security Info=True;User ID='{2}';Password='{3}'", objeCon.ServidorBD, objeCon.BD, objeCon.UsuarioBD, objeCon.PasswordBD))
        'Conexion = New SqlConnection("Data Source=Servidor;Initial Catalog=Demo;Integrated Security=False;Persist Security Info=True;User ID=sa;Connect Timeout=1000;Password=Server.2014")
    End Sub

    Public Function AbrirConexion() As Boolean
        Try
            If Conexion.State = ConnectionState.Broken Or Conexion.State = ConnectionState.Closed Then
                Conexion.Open()
                AbrirConexion = True
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
            AbrirConexion = False
        End Try
    End Function

    Public Sub CerrarConexion()
        Try
            If Conexion.State = ConnectionState.Open Then
                Conexion.Close()
            End If
        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try
    End Sub

    Public Sub ConfigurarPlataformaAcceso()
        BD = "CentinelaInverza"
        UsuarioBD = "sa"
        Select Case My.Computer.Name
            Case "CLN-00080500"
                Servidor = My.Computer.Name
                PasswordBD = "a123456."
            Case "IJMR"
                PasswordBD = "123"
                Servidor = My.Computer.Name
            Case Else
                PasswordBD = "a123456."
                Servidor = "QWE\SQLS2K12"
        End Select
    End Sub

End Class
