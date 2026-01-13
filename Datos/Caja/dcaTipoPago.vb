Imports System.Data.SqlClient
Imports Entidades

Public Class dcaTipoPago : Inherits dConectarBD
    Public Sub spcaTipoPago(objeTRL As ecaTipoPago)
        dConectarBD()

        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spcaTipoPago", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeTRL.IdEmpresa
        If objeTRL.IdTipoPago = 0 Then
            cm.Parameters.Add("@IdTipoPago", SqlDbType.Int).Value = objeTRL.IdTipoPago
            cm.Parameters("@IdTipoPago").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdTipoPago").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdTipoPago", SqlDbType.Int).Value = objeTRL.IdTipoPago
        End If
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeTRL.Descripcion
        cm.Parameters.Add("@CuentaContable", SqlDbType.VarChar).Value = objeTRL.CuentaContable
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objeTRL.Activo
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeTRL.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeTRL.Um

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeTRL.IdTipoPago = IIf(IsDBNull(cm.Parameters("@IdTipoPago").Value), 0, cm.Parameters("@IdTipoPago").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
