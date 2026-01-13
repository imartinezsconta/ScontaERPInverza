Imports Entidades
Imports System.Data.SqlClient

Public Class dbcChequesElementos : Inherits dConectarBD
    Public Sub spbcChequesElementos(objeCE As ebcChequesElementos)
        dConectarBD()

        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spbcChequesElementos", .Connection = Conexion}

        Try
            cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeCE.IdEmpresa
            cm.Parameters.Add("@IdArchivo", SqlDbType.Int).Value = objeCE.IdArchivo
            cm.Parameters.Add("@IdBanco", SqlDbType.Int).Value = objeCE.IdBanco
            cm.Parameters.Add("@IdCuenta", SqlDbType.Int).Value = objeCE.IdCuenta
            cm.Parameters.Add("@IdSeccion", SqlDbType.Int).Value = objeCE.IdSeccion
            cm.Parameters.Add("@IdElemento", SqlDbType.Int).Value = objeCE.IdElemento
            cm.Parameters.Add("@Seccion", SqlDbType.VarChar).Value = objeCE.Seccion
            cm.Parameters.Add("@Nombre", SqlDbType.VarChar).Value = objeCE.Nombre
            cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeCE.Descripcion
            cm.Parameters.Add("@Ancho", SqlDbType.Float).Value = objeCE.Ancho
            cm.Parameters.Add("@PosicionX", SqlDbType.Float).Value = objeCE.PosicionX
            cm.Parameters.Add("@PosicionY", SqlDbType.Float).Value = objeCE.PosicionY
            cm.Parameters.Add("@Letra", SqlDbType.Float).Value = objeCE.Letra
            cm.Parameters.Add("@Visible", SqlDbType.Bit).Value = objeCE.Visible
            cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objeCE.Activo
            cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeCE.Uc
            cm.Parameters.Add("@Alto", SqlDbType.Float).Value = objeCE.Alto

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
