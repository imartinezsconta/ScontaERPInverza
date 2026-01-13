Imports System.Data.SqlClient
Imports Entidades

Public Class D_RubrosProvision : Inherits dConectarBD

    Public Sub spRubrosProvision(ByVal objeRP As E_RubrosProvision, ByVal objeRPD As E_RubrosProvisionDetalle)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spRubrosProvision", .Connection = Conexion}

        Try
            cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeRP.IdEmpresa
            If objeRP.IdProvision = 0 Then
                cm.Parameters.Add("@IdProvision", SqlDbType.Int).Value = objeRP.IdProvision
                cm.Parameters("@IdProvision").SqlDbType = SqlDbType.Int
                cm.Parameters("@IdProvision").Direction = ParameterDirection.Output
            Else
                cm.Parameters.Add("@IdProvision", SqlDbType.Int).Value = objeRP.IdProvision
            End If
            cm.Parameters.Add("@Nombre", SqlDbType.VarChar).Value = objeRP.Nombre
            cm.Parameters.Add("@CCGasto", SqlDbType.VarChar).Value = objeRP.CCGasto
            cm.Parameters.Add("@CCPagar", SqlDbType.VarChar).Value = objeRP.CCPagar
            cm.Parameters.Add("@IdIngreso", SqlDbType.Int).Value = objeRPD.IdIngreso
            cm.Parameters.Add("@Proporcion", SqlDbType.Float).Value = objeRPD.Proporcion
            cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeRP.Uc

            AbrirConexion()
            cm.ExecuteNonQuery()
            objeRP.IdProvision = IIf(IsDBNull(cm.Parameters("@IdProvision").Value), 0, cm.Parameters("@IdProvision").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

End Class
