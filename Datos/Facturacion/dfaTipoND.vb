Imports Entidades
Imports System.Data.SqlClient
Public Class dfaTipoND : Inherits dConectarBD
    Public Sub spfaTiposNotasDebito(objefaTipoND As efaTipoND)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaTiposNotasDebito", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objefaTipoND.IdEmpresa
        If objefaTipoND.IdTipoND = 0 Then
            cm.Parameters.Add("@IdTipoND", SqlDbType.VarChar).Value = objefaTipoND.IdTipoND
            cm.Parameters("@IdTipoND").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdTipoND").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdTipoND", SqlDbType.VarChar).Value = objefaTipoND.IdTipoND
        End If
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objefaTipoND.Descripcion
        cm.Parameters.Add("@CuentaContable", SqlDbType.VarChar).Value = objefaTipoND.CuentaContable
        cm.Parameters.Add("@RevierteIVA", SqlDbType.Bit).Value = objefaTipoND.RevierteIVA
        cm.Parameters.Add("@GeneraEntrada", SqlDbType.Bit).Value = objefaTipoND.GeneraEntrada
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objefaTipoND.Uc

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objefaTipoND.IdTipoND = IIf(IsDBNull(cm.Parameters("@IdTipoND").Value), "0", cm.Parameters("@IdTipoND").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
