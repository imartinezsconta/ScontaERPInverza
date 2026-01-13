Imports Entidades
Imports System.Data.SqlClient

Public Class dOpciones : Inherits dConectarBD
    
    Public Sub spOpciones(objeOpciones As cOpciones)
        dConectarBD()

        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spOpciones", .Connection = Conexion}

        If objeOpciones.IdOpcion = 0 Then
            cm.Parameters.Add("@IdOpcion", SqlDbType.Int).Value = objeOpciones.IdOpcion
            cm.Parameters("@IdOpcion").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdOpcion").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdOpcion", SqlDbType.Int).Value = objeOpciones.IdOpcion
        End If
        cm.Parameters.Add("@IdModulo", SqlDbType.Int).Value = objeOpciones.IdModulo
        cm.Parameters.Add("@Nombre", SqlDbType.VarChar).Value = objeOpciones.Nombre
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeOpciones.Descripcion
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objeOpciones.Activo
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeOpciones.Uc

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeOpciones.IdOpcion = IIf(IsDBNull(cm.Parameters("@IdOpcion").Value), 0, cm.Parameters("@IdOpcion").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
