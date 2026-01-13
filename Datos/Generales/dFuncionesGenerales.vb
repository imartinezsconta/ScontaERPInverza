Imports System.Data
Imports System.Data.SqlClient

Public Class dFuncionesGenerales : Inherits dConectarBD
    Public Sub dFuncionesGenerales()
    End Sub

    Public Function EjecutarSP(ByVal Q As String) As DataSet
        Dim cmd As New SqlCommand
        Dim ds As New DataSet
        Dim da As New SqlDataAdapter

        Try
            dConectarBD()
            AbrirConexion()
            cmd.CommandType = CommandType.Text
            cmd.CommandText = Q
            cmd.Connection = Conexion
            da.SelectCommand = cmd
            da.Fill(ds)
            Return ds
        Catch ex As Exception
            MsgBox(ex.Message)
            Return ds
        Finally
            CerrarConexion()
            cmd.Dispose()
        End Try
    End Function

    Public Function EjecutarComando(ByVal Q As String) As Integer
        Dim cmd As New SqlCommand

        Try
            dConectarBD()
            AbrirConexion()
            cmd.CommandType = CommandType.Text
            cmd.CommandTimeout = 2500
            cmd.CommandText = Q
            cmd.Connection = Conexion
            Return cmd.ExecuteNonQuery
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            CerrarConexion()
            cmd.Dispose()
        End Try
    End Function

    Public Function Consultas(ByVal Q As String, ByVal Tabla As String) As DataSet
        Dim cmd As New SqlCommand
        Dim ds As New DataSet
        Dim da As New SqlDataAdapter

        Try
            dConectarBD()
            AbrirConexion()
            cmd.CommandTimeout = 10200
            cmd.CommandType = CommandType.Text
            cmd.CommandText = Q
            cmd.Connection = Conexion
            da.SelectCommand = cmd
            da.Fill(ds, Tabla.ToString)
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            CerrarConexion()
            cmd.Dispose()
        End Try
        Return ds
    End Function

    Public Sub ConsultaEspecial(ByRef ds As DataSet, ByVal Q As String, ByVal Tabla As String)
        Dim cmd As New SqlCommand
        'Dim ds As New DataSet
        Dim da As New SqlDataAdapter

        Try
            dConectarBD()
            AbrirConexion()
            cmd.CommandTimeout = 10200
            cmd.CommandType = CommandType.Text
            cmd.CommandText = Q
            cmd.Connection = Conexion
            da.SelectCommand = cmd
            da.Fill(ds, Tabla)
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            CerrarConexion()
            cmd.Dispose()
        End Try
        'Return ds
    End Sub

    Public Function ListarDatos(ByVal spNombre As String) As DataSet
        Dim cm As New SqlCommand
        Dim ds As New DataSet
        Dim da As New SqlDataAdapter

        dConectarBD()
        cm.CommandType = CommandType.StoredProcedure
        cm.CommandText = spNombre
        cm.Connection = Conexion

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
        Return ds
    End Function

    Public Function BuscarTC(ByVal Fecha As String) As Double
        Dim cmd As New SqlCommand
        Dim ds As New DataSet
        Dim da As New SqlDataAdapter

        Try
            dConectarBD()
            AbrirConexion()
            cmd.CommandType = CommandType.Text
            cmd.CommandText = String.Format("Set DATEFORMAT YMD; Select ValorOficial From cTasaCambio Where Fecha = '{0}';", Fecha)
            cmd.Connection = Conexion
            da.SelectCommand = cmd
            da.Fill(ds)
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            CerrarConexion()
            cmd.Dispose()
        End Try
        If ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item(0)
        Else
            Return 0
        End If
    End Function

    Public Function BuscarTP(ByVal Fecha As String) As Double
        Dim cmd As New SqlCommand
        Dim ds As New DataSet
        Dim da As New SqlDataAdapter

        Try
            dConectarBD()
            AbrirConexion()
            cmd.CommandType = CommandType.Text
            cmd.CommandText = String.Format("Set DATEFORMAT YMD; Select TasaPromedio From cTasaCambio Where Fecha = '{0}';", Fecha)
            cmd.Connection = Conexion
            da.SelectCommand = cmd
            da.Fill(ds)
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            CerrarConexion()
            cmd.Dispose()
        End Try
        If ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item(0)
        Else
            Return 0
        End If
    End Function
End Class
