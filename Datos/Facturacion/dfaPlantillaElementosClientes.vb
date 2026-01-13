Imports Entidades
Imports System.Data.SqlClient

Public Class dfaPlantillaElementosClientes : Inherits dConectarBD
    Public Sub spfaPlantillaElementosClientes(objePEC As efaPlantillaElementosClientes)
        dConectarBD()

        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaPlantillaElementosClientes", .Connection = Conexion}

        Try
            cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objePEC.IdEmpresa
            cm.Parameters.Add("@IdArchivo", SqlDbType.Int).Value = objePEC.IdArchivo
            cm.Parameters.Add("@IdSeccion", SqlDbType.Int).Value = objePEC.IdSeccion
            cm.Parameters.Add("@IdElemento", SqlDbType.Int).Value = objePEC.IdElemento
            cm.Parameters.Add("@Seccion", SqlDbType.VarChar).Value = objePEC.Seccion
            cm.Parameters.Add("@Nombre", SqlDbType.VarChar).Value = objePEC.Nombre
            cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objePEC.Descripcion
            cm.Parameters.Add("@Ancho", SqlDbType.Float).Value = objePEC.Ancho
            cm.Parameters.Add("@PosicionX", SqlDbType.Float).Value = objePEC.PosicionX
            cm.Parameters.Add("@PosicionY", SqlDbType.Float).Value = objePEC.PosicionY
            cm.Parameters.Add("@Letra", SqlDbType.Float).Value = objePEC.Letra
            cm.Parameters.Add("@Visible", SqlDbType.Bit).Value = objePEC.Visible
            cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objePEC.Activo
            cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objePEC.Uc
            cm.Parameters.Add("@Alto", SqlDbType.Float).Value = objePEC.Alto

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
