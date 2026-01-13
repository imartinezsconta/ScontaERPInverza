Imports System.Data.SqlClient
Imports Entidades

Public Class D_DepartamentosRubrosProvision : Inherits dConectarBD

    Public Sub spDepartamentosRubrosProvision(ByVal objeRP As E_DepartamentosRubrosProvision)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spDepartamentosRubrosProvision", .Connection = Conexion}

        Try
            cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeRP.IdEmpresa
            cm.Parameters.Add("@IdDepartamento", SqlDbType.Int).Value = objeRP.IdDepartamento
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
            cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeRP.Uc
            cm.Parameters.Add("@IdCentroCosto", SqlDbType.Int).Value = objeRP.IdCentroCosto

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
