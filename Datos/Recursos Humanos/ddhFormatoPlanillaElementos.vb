
Imports Entidades
Imports System.Data.SqlClient

Public Class ddhFormatoPlanillaElementos : Inherits dConectarBD
    Public Sub spdhFormatoPlanillaElementos(objedhFPE As edhFormatoPlanillaElementos)
        dConectarBD()

        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spdhFormatoPlanillaElementos", .Connection = Conexion}

        Try
            cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objedhFPE.IdEmpresa
            cm.Parameters.Add("@IdArchivo", SqlDbType.Int).Value = objedhFPE.IdArchivo
            cm.Parameters.Add("@IdSeccion", SqlDbType.Int).Value = objedhFPE.IdSeccion
            cm.Parameters.Add("@IdElemento", SqlDbType.Int).Value = objedhFPE.IdElemento
            cm.Parameters.Add("@Seccion", SqlDbType.VarChar).Value = objedhFPE.Seccion
            cm.Parameters.Add("@Nombre", SqlDbType.VarChar).Value = objedhFPE.Nombre
            cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objedhFPE.Descripcion
            cm.Parameters.Add("@Ancho", SqlDbType.Float).Value = objedhFPE.Ancho
            cm.Parameters.Add("@PosicionX", SqlDbType.Float).Value = objedhFPE.PosicionX
            cm.Parameters.Add("@PosicionY", SqlDbType.Float).Value = objedhFPE.PosicionY
            cm.Parameters.Add("@Letra", SqlDbType.Float).Value = objedhFPE.Letra
            cm.Parameters.Add("@Visible", SqlDbType.Bit).Value = objedhFPE.Visible
            cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objedhFPE.Activo
            cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objedhFPE.Uc
            cm.Parameters.Add("@Orden", SqlDbType.Int).Value = objedhFPE.Orden
            cm.Parameters.Add("@Alto", SqlDbType.Float).Value = objedhFPE.Alto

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
