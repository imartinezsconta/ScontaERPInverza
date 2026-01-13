Imports System.Data.SqlClient
Imports Entidades

Public Class dProveedores : Inherits dConectarBD

    Public Sub acProveedores(objeProveedores As eProveedores)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spciProveedores", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeProveedores.IdEmpresa
        If objeProveedores.IdProveedor = 0 Then
            cm.Parameters.Add("@IdProveedor", SqlDbType.Int).Value = objeProveedores.IdProveedor
            cm.Parameters("@IdProveedor").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdProveedor").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdProveedor", SqlDbType.Int).Value = objeProveedores.IdProveedor
        End If

        cm.Parameters.Add("@RUC", SqlDbType.VarChar).Value = objeProveedores.RUC
        cm.Parameters.Add("@RazonSocial", SqlDbType.VarChar).Value = objeProveedores.RazonSocial
        cm.Parameters.Add("@GC", SqlDbType.Bit).Value = objeProveedores.GranContribuyente
        cm.Parameters.Add("@PagoRetenciones", SqlDbType.VarChar).Value = objeProveedores.PagoRetenciones
        cm.Parameters.Add("@Contacto", SqlDbType.VarChar).Value = objeProveedores.Contacto
        cm.Parameters.Add("@Correo", SqlDbType.VarChar).Value = objeProveedores.Correo
        cm.Parameters.Add("@Direccion", SqlDbType.VarChar).Value = objeProveedores.Direccion
        cm.Parameters.Add("@Telefono", SqlDbType.VarChar).Value = objeProveedores.Telefono
        cm.Parameters.Add("@Celular", SqlDbType.VarChar).Value = objeProveedores.Celular
        cm.Parameters.Add("@CtaCredito", SqlDbType.VarChar).Value = objeProveedores.CCCredito
        cm.Parameters.Add("@DiasCredito", SqlDbType.Int).Value = objeProveedores.DiasCredito
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeProveedores.Uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = objeProveedores.Um

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeProveedores.IdProveedor = IIf(IsDBNull(cm.Parameters("@IdProveedor").Value), 0, cm.Parameters("@IdProveedor").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

End Class
