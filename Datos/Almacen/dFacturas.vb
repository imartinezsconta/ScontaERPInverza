Imports Entidades
Imports System.Data.SqlClient

Public Class dFacturas : Inherits dConectarBD

    Public Sub spFacturas(objeFacturas As eFacturas, objeFacturasDetalle As eFacturasDetalle)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spFacturas", .Connection = Conexion}

        If objeFacturas.IdFactura = "Esperando ..." Then
            cm.Parameters.Add("@IdFactura", SqlDbType.VarChar).Value = objeFacturas.IdFactura
            cm.Parameters("@IdFactura").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdFactura").Size = 50
            cm.Parameters("@IdFactura").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdFactura", SqlDbType.VarChar).Value = objeFacturas.IdFactura
        End If

        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeFacturas.Fecha
        cm.Parameters.Add("@Credito", SqlDbType.Bit).Value = objeFacturas.Credito
        cm.Parameters.Add("@IdCliente", SqlDbType.Int).Value = objeFacturas.IdCliente
        cm.Parameters.Add("@IdBodega", SqlDbType.Int).Value = objeFacturas.IdBodega
        cm.Parameters.Add("@Transporte", SqlDbType.Bit).Value = objeFacturas.Transporte
        cm.Parameters.Add("@DireccionEntrega", SqlDbType.NVarChar).Value = objeFacturas.DireccionEntrega
        cm.Parameters.Add("@Id", SqlDbType.VarChar).Value = objeFacturasDetalle.Id
        If objeFacturasDetalle.Indice = 0 Then
            cm.Parameters.Add("@Indice", SqlDbType.Int).Value = objeFacturasDetalle.Indice
            cm.Parameters("@Indice").SqlDbType = SqlDbType.Int
            cm.Parameters("@Indice").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@Indice", SqlDbType.Int).Value = objeFacturasDetalle.Indice
        End If
        cm.Parameters.Add("@UnidadMedida", SqlDbType.VarChar).Value = objeFacturasDetalle.UnidadMedida
        cm.Parameters.Add("@Cantidad", SqlDbType.Float).Value = objeFacturasDetalle.Cantidad
        cm.Parameters.Add("@PrecioVenta", SqlDbType.Money).Value = objeFacturasDetalle.PrecioVenta
        cm.Parameters.Add("@DescuentoValor", SqlDbType.Money).Value = objeFacturasDetalle.Descuento
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeFacturas.Uc

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeFacturas.IdFactura = IIf(IsDBNull(cm.Parameters("@IdFactura").Value), "Esperando ...", cm.Parameters("@IdFactura").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

    Public Sub spAplicarFacturas(IdFactura As String, um As String)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spciAplicarFactura", .Connection = Conexion}

        cm.Parameters.Add("@IdFactura", SqlDbType.VarChar).Value = IdFactura
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = um

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

    Public Sub AnularFacturas(IdFacturas As String, uc As String, um As String)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spAnularFacturas", .Connection = Conexion}

        cm.Parameters.Add("@IdFactura", SqlDbType.VarChar).Value = IdFacturas
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = uc
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = um

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

    Public Sub spDesaplicaFacturas(IdFactura As String, um As String)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spDesaplicarFacturas", .Connection = Conexion}

        cm.Parameters.Add("@IdFactura", SqlDbType.VarChar).Value = IdFactura
        cm.Parameters.Add("@um", SqlDbType.VarChar).Value = um

        Try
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
