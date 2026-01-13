Imports Entidades
Imports System.Data.SqlClient

Public Class dcaPlantillaROCElementos : Inherits dConectarBD
    Public Sub spcaPlantillaROCElementos(objePRE As ecaPlantillaROCElementos)
        dConectarBD()

        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spcaPlantillaROCElementos", .Connection = Conexion}

        Try
            cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objePRE.IdEmpresa
            cm.Parameters.Add("@IdArchivo", SqlDbType.Int).Value = objePRE.IdArchivo
            cm.Parameters.Add("@IdSeccion", SqlDbType.Int).Value = objePRE.IdSeccion
            cm.Parameters.Add("@IdElemento", SqlDbType.Int).Value = objePRE.IdElemento
            cm.Parameters.Add("@Seccion", SqlDbType.VarChar).Value = objePRE.Seccion
            cm.Parameters.Add("@Nombre", SqlDbType.VarChar).Value = objePRE.Nombre
            cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objePRE.Descripcion
            cm.Parameters.Add("@Ancho", SqlDbType.Float).Value = objePRE.Ancho
            cm.Parameters.Add("@PosicionX", SqlDbType.Float).Value = objePRE.PosicionX
            cm.Parameters.Add("@PosicionY", SqlDbType.Float).Value = objePRE.PosicionY
            cm.Parameters.Add("@Letra", SqlDbType.Float).Value = objePRE.Letra
            cm.Parameters.Add("@Visible", SqlDbType.Bit).Value = objePRE.Visible
            cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objePRE.Activo
            cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objePRE.Uc
            cm.Parameters.Add("@Alto", SqlDbType.Float).Value = objePRE.Alto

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
