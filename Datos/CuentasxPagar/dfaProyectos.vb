Imports System.Data.SqlClient
Imports Entidades

Public Class dfaProyectos : Inherits dConectarBD
    Public Sub dfaProyectos()
    End Sub

    Public Sub spfaProyectos(objefaProyectos As efaProyectos)
        dConectarBD()

        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaProyectos", .Connection = Conexion}
        cm.Parameters.Add("@IdCliente", SqlDbType.Int).Value = objefaProyectos.IdCliente
        If objefaProyectos.IdProyecto = 0 Then
            cm.Parameters.Add("@IdProyecto", SqlDbType.Int).Value = objefaProyectos.IdProyecto
            cm.Parameters("@IdProyecto").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdProyecto").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdProyecto", SqlDbType.Int).Value = objefaProyectos.IdProyecto
        End If
        cm.Parameters.Add("@NombreProyecto", SqlDbType.VarChar).Value = objefaProyectos.NombreProyecto
        cm.Parameters.Add("@NoOrden", SqlDbType.VarChar).Value = objefaProyectos.NoOrden
        cm.Parameters.Add("@Dolares", SqlDbType.Bit).Value = objefaProyectos.Dolares
        cm.Parameters.Add("@MontoCordobas", SqlDbType.Money).Value = objefaProyectos.MontoCordobas
        cm.Parameters.Add("@MontoDolares", SqlDbType.Money).Value = objefaProyectos.MontoDolares
        cm.Parameters.Add("@ManoObraCordobas", SqlDbType.Money).Value = objefaProyectos.ManoObraCordobas
        cm.Parameters.Add("@MaterialesCordobas", SqlDbType.Money).Value = objefaProyectos.MaterialesCordobas
        cm.Parameters.Add("@ManoObraDolares", SqlDbType.Money).Value = objefaProyectos.ManoObraDolares
        cm.Parameters.Add("@MaterialesDolares", SqlDbType.Money).Value = objefaProyectos.MaterialesDolares
        cm.Parameters.Add("@Supervisor", SqlDbType.VarChar).Value = objefaProyectos.Supervisor
        cm.Parameters.Add("@Ubicacion", SqlDbType.VarChar).Value = objefaProyectos.Ubicacion
        cm.Parameters.Add("@CCIVA", SqlDbType.VarChar).Value = objefaProyectos.CCIVA
        cm.Parameters.Add("@CCProyecto", SqlDbType.VarChar).Value = objefaProyectos.CCProyecto
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objefaProyectos.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objefaProyectos.Um

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objefaProyectos.IdProyecto = IIf(IsDBNull(cm.Parameters("@IdProyecto").Value), 0, cm.Parameters("@IdProyecto").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try

    End Sub
End Class
