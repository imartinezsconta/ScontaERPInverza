Imports System.Data.SqlClient
Imports Entidades
Public Class dfa_LimiteCredito : Inherits dConectarBD
    Public Sub spcCLimiteCredito(objeEP As efaLimiteCredito)
        dConectarBD()
        Dim cm As New SqlCommand() With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaLimitedeCredito", .Connection = Conexion}
        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeEP.IdEmpresa
        cm.Parameters.Add("@IdLimiteCredito", SqlDbType.Int).Value = objeEP.IdLimiteCredito
        cm.Parameters.Add("@FechaRegistro", SqlDbType.NVarChar).Value = objeEP.FechaRegistro
        cm.Parameters.Add("@Descripcion", SqlDbType.NVarChar).Value = objeEP.Descripcion
        cm.Parameters.Add("@TC", SqlDbType.Decimal).Value = objeEP.TC
        cm.Parameters.Add("@DiasCredito", SqlDbType.Int).Value = objeEP.DiasCredito
        cm.Parameters.Add("@MontoLimiteC$", SqlDbType.Decimal).Value = objeEP.MontoLimiteC
        cm.Parameters.Add("@MontoLimiteU$", SqlDbType.Decimal).Value = objeEP.MontoLimiteU
        cm.Parameters.Add("@Activo", SqlDbType.Bit).Value = objeEP.Activo
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeEP.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeEP.Um

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeEP.IdLimiteCredito = IIf(IsDBNull(cm.Parameters("@IdLimiteCredito").Value), "0", cm.Parameters("@IdLimiteCredito").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub
End Class
