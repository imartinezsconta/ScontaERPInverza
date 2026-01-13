Imports Entidades
Imports System.Data.SqlClient

Public Class dfaFacturas : Inherits dConectarBD

    Public Sub spFacturas(objeFacturas As efaFacturas, objeFacturasDetalle As efaFacturasDetalle)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaFacturas", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeFacturas.IdEmpresa
        If objeFacturas.IdFactura = "0" Then
            cm.Parameters.Add("@IdFactura", SqlDbType.VarChar).Value = objeFacturas.IdFactura
            cm.Parameters("@IdFactura").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdFactura").Size = 50
            cm.Parameters("@IdFactura").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdFactura", SqlDbType.VarChar).Value = objeFacturas.IdFactura
        End If
        If objeFacturas.NoFactura = "" Then
            cm.Parameters.Add("@NoFactura", SqlDbType.VarChar).Value = ""
            cm.Parameters("@NoFactura").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@NoFactura").Size = 50
            cm.Parameters("@NoFactura").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@NoFactura", SqlDbType.VarChar).Value = objeFacturas.NoFactura
        End If

        cm.Parameters.Add("@IdVendedor", SqlDbType.Int).Value = objeFacturas.IdVendedor
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeFacturas.Fecha
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeFacturas.Descripcion
        cm.Parameters.Add("@DiasCredito", SqlDbType.Int).Value = objeFacturas.DiasCredito
        cm.Parameters.Add("@IdCliente", SqlDbType.Int).Value = objeFacturas.IdCliente
        cm.Parameters.Add("@ClienteContado", SqlDbType.VarChar).Value = objeFacturas.ClienteContado
        cm.Parameters.Add("@IdBodega", SqlDbType.Int).Value = objeFacturas.IdBodega
        cm.Parameters.Add("@TipoFactura", SqlDbType.VarChar).Value = objeFacturas.TipoFactura
        cm.Parameters.Add("@IdEquipoProducto", SqlDbType.VarChar).Value = objeFacturasDetalle.IdEquipoProducto
        cm.Parameters.Add("@NombreProducto", SqlDbType.VarChar).Value = objeFacturasDetalle.NombreProducto
        If objeFacturasDetalle.Indice = 0 Then
            cm.Parameters.Add("@Indice", SqlDbType.Int).Value = objeFacturasDetalle.Indice
            cm.Parameters("@Indice").SqlDbType = SqlDbType.Int
            cm.Parameters("@Indice").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@Indice", SqlDbType.Int).Value = objeFacturasDetalle.Indice
        End If
        cm.Parameters.Add("@Cantidad", SqlDbType.Float).Value = objeFacturasDetalle.Cantidad
        cm.Parameters.Add("@UnidadMedida", SqlDbType.VarChar).Value = objeFacturasDetalle.UnidadMedida
        cm.Parameters.Add("@PrecioUnitario", SqlDbType.Float).Value = objeFacturasDetalle.PrecioUnitario
        cm.Parameters.Add("@DescuentoPor", SqlDbType.Float).Value = objeFacturasDetalle.DescuentoPorcentaje
        cm.Parameters.Add("@DescuentoValor", SqlDbType.Float).Value = objeFacturasDetalle.DescuentoValor
        cm.Parameters.Add("@Excento", SqlDbType.Bit).Value = objeFacturasDetalle.Excento
        cm.Parameters.Add("@PrecioUnitarioD", SqlDbType.Float).Value = objeFacturasDetalle.PrecioUnitarioUSD
        cm.Parameters.Add("@DescuentoValorD", SqlDbType.Float).Value = objeFacturasDetalle.DescuentoValorUSD
        cm.Parameters.Add("@TipoCambio", SqlDbType.Float).Value = objeFacturas.TipoCambio
        cm.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = objeFacturas.Moneda
        cm.Parameters.Add("@Regalia", SqlDbType.Bit).Value = objeFacturasDetalle.Regalia
        cm.Parameters.Add("@Combo", SqlDbType.Bit).Value = objeFacturasDetalle.Combo
        cm.Parameters.Add("@ComboDinamico", SqlDbType.Bit).Value = objeFacturasDetalle.ComboDinamico
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeFacturas.Uc
        cm.Parameters.Add("@Exportacion", SqlDbType.Bit).Value = objeFacturas.Exportacion
        cm.Parameters.Add("@Gravado", SqlDbType.Bit).Value = objeFacturas.Gravado
        cm.Parameters.Add("@ExcentoMaestro", SqlDbType.Bit).Value = objeFacturas.Excento
        cm.Parameters.Add("@Exonerado", SqlDbType.Bit).Value = objeFacturas.Exonerado
        cm.Parameters.Add("@IdCentroCosto", SqlDbType.Int).Value = objeFacturasDetalle.IdCentroCosto
        cm.Parameters.Add("@IdDescuento", SqlDbType.Int).Value = objeFacturas.IdDescuento
        cm.Parameters.Add("@DescuentoGlobal", SqlDbType.Float).Value = objeFacturas.DescuentoGlobal

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeFacturas.IdFactura = IIf(IsDBNull(cm.Parameters("@IdFactura").Value), "0", cm.Parameters("@IdFactura").Value)
            objeFacturas.NoFactura = IIf(IsDBNull(cm.Parameters("@NoFactura").Value), "", cm.Parameters("@NoFactura").Value)
            objeFacturasDetalle.Indice = IIf(IsDBNull(cm.Parameters("@Indice").Value), 0, cm.Parameters("@Indice").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

    Public Sub spFacturasD(objeFacturas As efaFacturas, objeFacturasDetalle As efaFacturasDetalle)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaFacturasD", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeFacturas.IdEmpresa
        If objeFacturas.IdFactura = "0" Then
            cm.Parameters.Add("@IdFactura", SqlDbType.VarChar).Value = objeFacturas.IdFactura
            cm.Parameters("@IdFactura").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdFactura").Size = 50
            cm.Parameters("@IdFactura").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdFactura", SqlDbType.VarChar).Value = objeFacturas.IdFactura
        End If
        If objeFacturas.NoFactura = "" Then
            cm.Parameters.Add("@NoFactura", SqlDbType.VarChar).Value = objeFacturas.NoFactura
            cm.Parameters("@NoFactura").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@NoFactura").Size = 50
            cm.Parameters("@NoFactura").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@NoFactura", SqlDbType.VarChar).Value = objeFacturas.NoFactura
        End If
        cm.Parameters.Add("@IdVendedor", SqlDbType.Int).Value = objeFacturas.IdVendedor
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeFacturas.Fecha
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeFacturas.Descripcion
        cm.Parameters.Add("@DiasCredito", SqlDbType.Int).Value = objeFacturas.DiasCredito
        cm.Parameters.Add("@IdCliente", SqlDbType.Int).Value = objeFacturas.IdCliente
        cm.Parameters.Add("@ClienteContado", SqlDbType.VarChar).Value = objeFacturas.ClienteContado
        cm.Parameters.Add("@IdBodega", SqlDbType.Int).Value = objeFacturas.IdBodega
        cm.Parameters.Add("@TipoFactura", SqlDbType.VarChar).Value = objeFacturas.TipoFactura
        cm.Parameters.Add("@IdEquipoProducto", SqlDbType.VarChar).Value = objeFacturasDetalle.IdEquipoProducto
        cm.Parameters.Add("@NombreProducto", SqlDbType.VarChar).Value = objeFacturasDetalle.NombreProducto
        If objeFacturasDetalle.Indice = 0 Then
            cm.Parameters.Add("@Indice", SqlDbType.Int).Value = objeFacturasDetalle.Indice
            cm.Parameters("@Indice").SqlDbType = SqlDbType.Int
            cm.Parameters("@Indice").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@Indice", SqlDbType.Int).Value = objeFacturasDetalle.Indice
        End If
        cm.Parameters.Add("@UnidadMedida", SqlDbType.VarChar).Value = objeFacturasDetalle.UnidadMedida
        cm.Parameters.Add("@Cantidad", SqlDbType.Float).Value = objeFacturasDetalle.Cantidad
        cm.Parameters.Add("@PrecioUnitario", SqlDbType.Float).Value = objeFacturasDetalle.PrecioUnitario
        cm.Parameters.Add("@DescuentoPor", SqlDbType.Float).Value = objeFacturasDetalle.DescuentoPorcentaje
        cm.Parameters.Add("@DescuentoValor", SqlDbType.Float).Value = objeFacturasDetalle.DescuentoValor
        cm.Parameters.Add("@Excento", SqlDbType.Bit).Value = objeFacturasDetalle.Excento
        cm.Parameters.Add("@PrecioUnitarioD", SqlDbType.Float).Value = objeFacturasDetalle.PrecioUnitarioUSD
        cm.Parameters.Add("@DescuentoValorD", SqlDbType.Float).Value = objeFacturasDetalle.DescuentoValorUSD
        cm.Parameters.Add("@TipoCambio", SqlDbType.Float).Value = objeFacturas.TipoCambio
        cm.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = objeFacturas.Moneda
        cm.Parameters.Add("@Regalia", SqlDbType.Bit).Value = objeFacturasDetalle.Regalia
        cm.Parameters.Add("@Combo", SqlDbType.Bit).Value = objeFacturasDetalle.Combo
        cm.Parameters.Add("@ComboDinamico", SqlDbType.Bit).Value = objeFacturasDetalle.ComboDinamico
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeFacturas.Uc
        cm.Parameters.Add("@Exportacion", SqlDbType.Bit).Value = objeFacturas.Exportacion
        cm.Parameters.Add("@Gravado", SqlDbType.Bit).Value = objeFacturas.Gravado
        cm.Parameters.Add("@ExcentoMaestro", SqlDbType.Bit).Value = objeFacturas.Excento
        cm.Parameters.Add("@Exonerado", SqlDbType.Bit).Value = objeFacturas.Exonerado
        cm.Parameters.Add("@IdCentroCosto", SqlDbType.Int).Value = objeFacturasDetalle.IdCentroCosto
        cm.Parameters.Add("@IdDescuento", SqlDbType.Int).Value = objeFacturas.IdDescuento
        cm.Parameters.Add("@DescuentoGlobal", SqlDbType.Float).Value = objeFacturas.DescuentoGlobal

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeFacturas.IdFactura = IIf(IsDBNull(cm.Parameters("@IdFactura").Value), "0", cm.Parameters("@IdFactura").Value)
            objeFacturas.NoFactura = IIf(IsDBNull(cm.Parameters("@NoFactura").Value), "", cm.Parameters("@NoFactura").Value)
            objeFacturasDetalle.Indice = IIf(IsDBNull(cm.Parameters("@Indice").Value), 0, cm.Parameters("@Indice").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

    Public Sub spFacturasMasivas(objeFacturas As efaFacturas, objeFacturasDetalle As efaFacturasDetalle)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaFacturasMasivas", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeFacturas.IdEmpresa
        If objeFacturas.IdFactura = "0" Then
            cm.Parameters.Add("@IdFactura", SqlDbType.VarChar).Value = objeFacturas.IdFactura
            cm.Parameters("@IdFactura").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdFactura").Size = 50
            cm.Parameters("@IdFactura").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdFactura", SqlDbType.VarChar).Value = objeFacturas.IdFactura
        End If
        cm.Parameters.Add("@NoFactura", SqlDbType.VarChar).Value = objeFacturas.NoFactura
        cm.Parameters.Add("@IdVendedor", SqlDbType.Int).Value = objeFacturas.IdVendedor
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeFacturas.Fecha
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeFacturas.Descripcion
        cm.Parameters.Add("@DiasCredito", SqlDbType.Int).Value = objeFacturas.DiasCredito
        cm.Parameters.Add("@IdCliente", SqlDbType.Int).Value = objeFacturas.IdCliente
        cm.Parameters.Add("@IdBodega", SqlDbType.Int).Value = objeFacturas.IdBodega
        cm.Parameters.Add("@TipoFactura", SqlDbType.VarChar).Value = objeFacturas.TipoFactura
        cm.Parameters.Add("@IdEquipoProducto", SqlDbType.VarChar).Value = objeFacturasDetalle.IdEquipoProducto
        cm.Parameters.Add("@Indice", SqlDbType.Int).Value = objeFacturasDetalle.Indice
        cm.Parameters.Add("@Cantidad", SqlDbType.Float).Value = objeFacturasDetalle.Cantidad
        cm.Parameters.Add("@UnidadMedida", SqlDbType.VarChar).Value = objeFacturasDetalle.UnidadMedida
        cm.Parameters.Add("@PrecioUnitario", SqlDbType.Float).Value = objeFacturasDetalle.PrecioUnitario
        cm.Parameters.Add("@DescuentoPor", SqlDbType.Float).Value = objeFacturasDetalle.DescuentoPorcentaje
        cm.Parameters.Add("@DescuentoValor", SqlDbType.Float).Value = objeFacturasDetalle.DescuentoValor
        cm.Parameters.Add("@Excento", SqlDbType.Bit).Value = objeFacturasDetalle.Excento
        cm.Parameters.Add("@PrecioUnitarioD", SqlDbType.Float).Value = objeFacturasDetalle.PrecioUnitarioUSD
        cm.Parameters.Add("@DescuentoValorD", SqlDbType.Float).Value = objeFacturasDetalle.DescuentoValorUSD
        cm.Parameters.Add("@TipoCambio", SqlDbType.Float).Value = objeFacturas.TipoCambio
        cm.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = objeFacturas.Moneda
        cm.Parameters.Add("@Regalia", SqlDbType.Bit).Value = objeFacturasDetalle.Regalia
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeFacturas.Uc
        cm.Parameters.Add("@Exportacion", SqlDbType.Bit).Value = objeFacturas.Exportacion
        cm.Parameters.Add("@Gravado", SqlDbType.Bit).Value = objeFacturas.Gravado
        cm.Parameters.Add("@ExcentoMaestro", SqlDbType.Bit).Value = objeFacturas.Excento
        cm.Parameters.Add("@Exonerado", SqlDbType.Bit).Value = objeFacturas.Exonerado

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeFacturas.IdFactura = IIf(IsDBNull(cm.Parameters("@IdFactura").Value), "0", cm.Parameters("@IdFactura").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

    Public Sub spFacturasMasivasD(objeFacturas As efaFacturas, objeFacturasDetalle As efaFacturasDetalle)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaFacturasMasivasD", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeFacturas.IdEmpresa
        If objeFacturas.IdFactura = "0" Then
            cm.Parameters.Add("@IdFactura", SqlDbType.VarChar).Value = objeFacturas.IdFactura
            cm.Parameters("@IdFactura").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@IdFactura").Size = 50
            cm.Parameters("@IdFactura").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdFactura", SqlDbType.VarChar).Value = objeFacturas.IdFactura
        End If
        cm.Parameters.Add("@NoFactura", SqlDbType.VarChar).Value = objeFacturas.NoFactura
        cm.Parameters.Add("@IdVendedor", SqlDbType.Int).Value = objeFacturas.IdVendedor
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeFacturas.Fecha
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeFacturas.Descripcion
        cm.Parameters.Add("@DiasCredito", SqlDbType.Int).Value = objeFacturas.DiasCredito
        cm.Parameters.Add("@IdCliente", SqlDbType.Int).Value = objeFacturas.IdCliente
        cm.Parameters.Add("@IdBodega", SqlDbType.Int).Value = objeFacturas.IdBodega
        cm.Parameters.Add("@TipoFactura", SqlDbType.VarChar).Value = objeFacturas.TipoFactura
        cm.Parameters.Add("@IdEquipoProducto", SqlDbType.VarChar).Value = objeFacturasDetalle.IdEquipoProducto
        cm.Parameters.Add("@Indice", SqlDbType.Int).Value = objeFacturasDetalle.Indice
        cm.Parameters.Add("@UnidadMedida", SqlDbType.VarChar).Value = objeFacturasDetalle.UnidadMedida
        cm.Parameters.Add("@Cantidad", SqlDbType.Float).Value = objeFacturasDetalle.Cantidad
        cm.Parameters.Add("@PrecioUnitario", SqlDbType.Float).Value = objeFacturasDetalle.PrecioUnitario
        cm.Parameters.Add("@DescuentoPor", SqlDbType.Float).Value = objeFacturasDetalle.DescuentoPorcentaje
        cm.Parameters.Add("@DescuentoValor", SqlDbType.Float).Value = objeFacturasDetalle.DescuentoValor
        cm.Parameters.Add("@Excento", SqlDbType.Bit).Value = objeFacturasDetalle.Excento
        cm.Parameters.Add("@PrecioUnitarioD", SqlDbType.Float).Value = objeFacturasDetalle.PrecioUnitarioUSD
        cm.Parameters.Add("@DescuentoValorD", SqlDbType.Float).Value = objeFacturasDetalle.DescuentoValorUSD
        cm.Parameters.Add("@TipoCambio", SqlDbType.Float).Value = objeFacturas.TipoCambio
        cm.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = objeFacturas.Moneda
        cm.Parameters.Add("@Regalia", SqlDbType.Bit).Value = objeFacturasDetalle.Regalia
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeFacturas.Uc
        cm.Parameters.Add("@Exportacion", SqlDbType.Bit).Value = objeFacturas.Exportacion
        cm.Parameters.Add("@Gravado", SqlDbType.Bit).Value = objeFacturas.Gravado
        cm.Parameters.Add("@ExcentoMaestro", SqlDbType.Bit).Value = objeFacturas.Excento
        cm.Parameters.Add("@Exonerado", SqlDbType.Bit).Value = objeFacturas.Exonerado

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeFacturas.IdFactura = IIf(IsDBNull(cm.Parameters("@IdFactura").Value), "0", cm.Parameters("@IdFactura").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            cm.Dispose()
            CerrarConexion()
        End Try
    End Sub

    Public Sub spAplicarFacturas(IdEmp As Integer, IdFactura As String, um As String)
        dConectarBD()
        Dim cm As New SqlCommand With {
            .CommandType = CommandType.StoredProcedure,
            .CommandText = "spfaAplicarFactura",
            .CommandTimeout = 5000,
            .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmp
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

    Public Sub spDesaplicaFacturas(IdEmp As Integer, IdFactura As String, um As String)
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spDesaplicarFacturas", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = IdEmp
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

    Public Function spfaImprimirFacturasC(IdFactura As Integer) As DataSet
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaImprimirFacturasC", .Connection = Conexion}
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        cm.Parameters.Add("@IdFactura", SqlDbType.VarChar).Value = IdFactura

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Function

    Public Function spfaImprimirFacturasD(IdFactura As Integer) As DataSet
        dConectarBD()
        Dim cm As New SqlCommand With {.CommandType = CommandType.StoredProcedure, .CommandText = "spfaImprimirFacturasD", .Connection = Conexion}
        Dim da As New SqlDataAdapter
        Dim ds As New DataSet

        cm.Parameters.Add("@IdFactura", SqlDbType.VarChar).Value = IdFactura

        Try
            AbrirConexion()
            da.SelectCommand = cm
            da.Fill(ds)
            Return ds
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Function
End Class
