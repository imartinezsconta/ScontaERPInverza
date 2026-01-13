Imports System.Data.SqlClient
Imports Entidades
Public Class dfa_VendedoresMetas : Inherits dConectarBD
    Public Sub spfaVendedoresMetas(objeVendedoresmetas As efa_VendedoresMetas)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaVendedoresMetas", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeVendedoresmetas.IdEmpresa
        If objeVendedoresmetas.id_VendedorMeta = 0 Then
            cm.Parameters.Add("@id_VendedorMeta", SqlDbType.Int).Value = objeVendedoresmetas.id_VendedorMeta
            cm.Parameters("@id_VendedorMeta").SqlDbType = SqlDbType.Int
            cm.Parameters("@id_VendedorMeta").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@id_VendedorMeta", SqlDbType.Int).Value = objeVendedoresmetas.id_VendedorMeta
        End If
        cm.Parameters.Add("@FechaIngreso", SqlDbType.Date).Value = objeVendedoresmetas.FechaIngreso
        cm.Parameters.Add("@IdVendedor", SqlDbType.Int).Value = objeVendedoresmetas.IdVendedor
        cm.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = objeVendedoresmetas.Moneda
        cm.Parameters.Add("@Año", SqlDbType.Int).Value = objeVendedoresmetas.Año
        cm.Parameters.Add("@Mes", SqlDbType.VarChar).Value = objeVendedoresmetas.Mes
        cm.Parameters.Add("@MontoMeta", SqlDbType.Decimal).Value = objeVendedoresmetas.MontoMeta
        cm.Parameters.Add("@TC", SqlDbType.Decimal).Value = objeVendedoresmetas.TC
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeVendedoresmetas.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeVendedoresmetas.Um
        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub
End Class
