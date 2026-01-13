Imports System.Data.SqlClient
Imports Entidades

Public Class dmseTipoNovedad : Inherits dConectarBD

    Public Sub spmseTipoNovedad(objeTN As emseTipoNovedad)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spmseTipoNovedad", .Connection = Conexion}

        If objeTN.TipoNovedad = 0 Then
            cm.Parameters.Add("@TipoNovedad", SqlDbType.Int).Value = objeTN.TipoNovedad
            cm.Parameters("@TipoNovedad").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@TipoNovedad").Size = 50
            cm.Parameters("@TipoNovedad").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@TipoNovedad", SqlDbType.VarChar).Value = objeTN.TipoNovedad
        End If

        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeTN.Descripcion
        cm.Parameters.Add("@Activa", SqlDbType.Bit).Value = objeTN.Activa
        cm.Parameters.Add("@Alta", SqlDbType.Bit).Value = objeTN.Alta
        cm.Parameters.Add("@Baja", SqlDbType.Bit).Value = objeTN.Baja
        cm.Parameters.Add("@Normal", SqlDbType.Bit).Value = objeTN.Normal
        cm.Parameters.Add("@Salida", SqlDbType.Bit).Value = objeTN.Salida
        cm.Parameters.Add("@Subsidio", SqlDbType.Bit).Value = objeTN.Subsidio
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeTN.Uc

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeTN.TipoNovedad = IIf(IsDBNull(cm.Parameters("@TipoNovedad").Value), 0, cm.Parameters("@TipoNovedad").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub
End Class
