Imports Entidades
Imports System.Data.SqlClient

Public Class dmsePlantillaElementos : Inherits dConectarBD

    Public Sub spmsePlantillaElementos(objePE As emsePlantillaElementos)
        dConectarBD()

        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spmsePlantillaElementos", .Connection = Conexion}

        Try
            cm.Parameters.Add("@IdArchivo", SqlDbType.Int).Value = objePE.IdArchivo
            cm.Parameters.Add("@IdSeccion", SqlDbType.Int).Value = objePE.IdSeccion
            cm.Parameters.Add("@IdElemento", SqlDbType.Int).Value = objePE.IdElemento
            cm.Parameters.Add("@Seccion", SqlDbType.VarChar).Value = objePE.Seccion
            cm.Parameters.Add("@Nombre", SqlDbType.VarChar).Value = objePE.Nombre
            cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objePE.Descripcion
            cm.Parameters.Add("@Ancho", SqlDbType.Float).Value = objePE.Ancho
            cm.Parameters.Add("@PosicionX", SqlDbType.Float).Value = objePE.PosicionX
            cm.Parameters.Add("@PosicionY", SqlDbType.Float).Value = objePE.PosicionY
            cm.Parameters.Add("@Visible", SqlDbType.Bit).Value = objePE.Visible
            cm.Parameters.Add("@Activo", SqlDbType.VarChar).Value = objePE.Activo
            cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objePE.Uc
            cm.Parameters.Add("@Alto", SqlDbType.Float).Value = objePE.Alto

            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

End Class
