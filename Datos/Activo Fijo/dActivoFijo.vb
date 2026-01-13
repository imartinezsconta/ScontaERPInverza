Imports System.Data.SqlClient
Imports Entidades

Public Class dActivoFijo : Inherits dConectarBD

    Public Sub spafActivoFijo(ByVal objeafActivoFijo As eActivoFijo, ByVal objafActivoFijoDetalle As eActivoFijoDetalle)
        dConectarBD()
        Dim cm As New SqlCommand() With {.CommandType = CommandType.StoredProcedure, .CommandText = "spafActivosFijos", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeafActivoFijo.IdEmpresa
        If objeafActivoFijo.IdLoteActivo = 0 Then
            cm.Parameters.Add("@IdLoteActivo", SqlDbType.Int).Value = objeafActivoFijo.IdLoteActivo
            cm.Parameters("@IdLoteActivo").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdLoteActivo").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdLoteActivo", SqlDbType.Int).Value = objeafActivoFijo.IdLoteActivo
        End If

        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeafActivoFijo.Descripcion
        cm.Parameters.Add("@FechaCompra", SqlDbType.VarChar).Value = objeafActivoFijo.FechaCompra
        cm.Parameters.Add("@NoFactura", SqlDbType.VarChar).Value = objeafActivoFijo.NumFactura
        cm.Parameters.Add("@NoCheque", SqlDbType.VarChar).Value = objeafActivoFijo.NumCheque
        cm.Parameters.Add("@IdProveedor", SqlDbType.Int).Value = objeafActivoFijo.IdProveedor
        cm.Parameters.Add("@FechaIngreso", SqlDbType.VarChar).Value = objeafActivoFijo.FechaIngreso
        cm.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = objeafActivoFijo.Moneda
        cm.Parameters.Add("@TasaCambio", SqlDbType.Float).Value = objeafActivoFijo.TasaCambio
        cm.Parameters.Add("@SubTotalCordobas", SqlDbType.Float).Value = objeafActivoFijo.SubTotalCordoba
        cm.Parameters.Add("@IVACordobas", SqlDbType.Float).Value = objeafActivoFijo.IVACordoba
        cm.Parameters.Add("@TotalCordobas", SqlDbType.Float).Value = objeafActivoFijo.TotalCordoba
        cm.Parameters.Add("@SubTotalDolares", SqlDbType.Float).Value = objeafActivoFijo.SubTotalUSD
        cm.Parameters.Add("@IVADolares", SqlDbType.Float).Value = objeafActivoFijo.IVAUSD
        cm.Parameters.Add("@TotalDolares", SqlDbType.Float).Value = objeafActivoFijo.TotalUSD

        cm.Parameters.Add("@IdLoteDetalle", SqlDbType.Int).Value = objafActivoFijoDetalle.IdLoteDetalle
        cm.Parameters.Add("@NombreActivo", SqlDbType.VarChar).Value = objafActivoFijoDetalle.Descripcion
        cm.Parameters.Add("@NoFacturaD", SqlDbType.VarChar).Value = objafActivoFijoDetalle.NoFactura
        cm.Parameters.Add("@NoChequeD", SqlDbType.VarChar).Value = objafActivoFijoDetalle.NoCheque
        cm.Parameters.Add("@NombreProveedor", SqlDbType.VarChar).Value = objafActivoFijoDetalle.NombreProveedor
        cm.Parameters.Add("@Clasificacion", SqlDbType.VarChar).Value = objafActivoFijoDetalle.Clasificacion
        cm.Parameters.Add("@Estado", SqlDbType.Bit).Value = objafActivoFijoDetalle.Estado
        cm.Parameters.Add("@Etiqueta", SqlDbType.VarChar).Value = objafActivoFijoDetalle.Etiqueta
        cm.Parameters.Add("@VidaUtil", SqlDbType.Int).Value = objafActivoFijoDetalle.VidaUtil
        cm.Parameters.Add("@Cantidad", SqlDbType.Float).Value = objafActivoFijoDetalle.Cantidad
        cm.Parameters.Add("@Bajas", SqlDbType.Float).Value = objafActivoFijoDetalle.Bajas
        cm.Parameters.Add("@Vendidos", SqlDbType.Float).Value = objafActivoFijoDetalle.Vendidos
        cm.Parameters.Add("@SubTotal", SqlDbType.Float).Value = objafActivoFijoDetalle.SubTotal
        cm.Parameters.Add("@DepAcumInicial", SqlDbType.Float).Value = objafActivoFijoDetalle.DepAcumInic
        cm.Parameters.Add("@IVA", SqlDbType.Float).Value = objafActivoFijoDetalle.IVA
        cm.Parameters.Add("@SubTotalUSD", SqlDbType.Float).Value = objafActivoFijoDetalle.SubTotalDolar
        cm.Parameters.Add("@DepAcumInicialD", SqlDbType.Float).Value = objafActivoFijoDetalle.DepAcumInicDolar
        cm.Parameters.Add("@IVAUSD", SqlDbType.Float).Value = objafActivoFijoDetalle.IVADolar
        cm.Parameters.Add("@ValorRevaluacion", SqlDbType.Float).Value = objafActivoFijoDetalle.ValorRevaluacion
        cm.Parameters.Add("@ValorResidual", SqlDbType.Float).Value = objafActivoFijoDetalle.ValorResidual
        cm.Parameters.Add("@ValorLibros", SqlDbType.Float).Value = objafActivoFijoDetalle.ValorLibros
        cm.Parameters.Add("@NoVIN", SqlDbType.VarChar).Value = objafActivoFijoDetalle.NumVIN
        cm.Parameters.Add("@NoMotor", SqlDbType.VarChar).Value = objafActivoFijoDetalle.NumMotor
        cm.Parameters.Add("@Chasis", SqlDbType.VarChar).Value = objafActivoFijoDetalle.Chasis
        cm.Parameters.Add("@Placa", SqlDbType.VarChar).Value = objafActivoFijoDetalle.Placa
        cm.Parameters.Add("@Modelo", SqlDbType.VarChar).Value = objafActivoFijoDetalle.Modelo
        cm.Parameters.Add("@Marca", SqlDbType.VarChar).Value = objafActivoFijoDetalle.Marca
        cm.Parameters.Add("@Serie", SqlDbType.VarChar).Value = objafActivoFijoDetalle.Serie
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeafActivoFijo.uc
        cm.Parameters.Add("@ValorVentaInicial", SqlDbType.Float).Value = objafActivoFijoDetalle.ValorVentaInicial
        cm.Parameters.Add("@ValorBajaInicial", SqlDbType.Float).Value = objafActivoFijoDetalle.ValorVentaInicial
        cm.Parameters.Add("@ValorVentaInicialD", SqlDbType.Float).Value = objafActivoFijoDetalle.ValorVentaInicialD
        cm.Parameters.Add("@ValorBajaInicialD", SqlDbType.Float).Value = objafActivoFijoDetalle.ValorBajaInicialD
        cm.Parameters.Add("@CargaInicial", SqlDbType.Bit).Value = objeafActivoFijo.CargaInicial

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeafActivoFijo.IdLoteActivo = IIf(IsDBNull(cm.Parameters("@IdLoteActivo").Value), 0, cm.Parameters("@IdLoteActivo").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub spafActivosSoportes(ByVal eafAS As eafActivosSoportes)
        dConectarBD()
        Dim cm As New SqlCommand() With {.CommandType = CommandType.StoredProcedure, .CommandText = "spafActivosFijosSoportes", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = eafAS.IdEmpresa
        cm.Parameters.Add("@IdLoteActivo", SqlDbType.Int).Value = eafAS.IdLoteActivo
        cm.Parameters.Add("@IdLoteDetalle", SqlDbType.Int).Value = eafAS.IdLoteDetalle
        cm.Parameters.Add("@Etiqueta", SqlDbType.VarChar).Value = eafAS.Etiqueta
        If eafAS.IdSoporte = 0 Then
            cm.Parameters.Add("@IdSoporte", SqlDbType.Int).Value = eafAS.IdSoporte
            cm.Parameters("@IdSoporte").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdSoporte").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdSoporte", SqlDbType.Int).Value = eafAS.IdSoporte
        End If
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = eafAS.Fecha
        cm.Parameters.Add("@TipoDocumento", SqlDbType.VarChar).Value = eafAS.TipoDocumento
        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = eafAS.Descripcion
        cm.Parameters.Add("@TC", SqlDbType.Float).Value = eafAS.TipoCambio
        cm.Parameters.Add("@ValorCordobas", SqlDbType.Float).Value = eafAS.ValorCordobas
        cm.Parameters.Add("@ValorDolares", SqlDbType.Float).Value = eafAS.ValorDolares
        cm.Parameters.Add("@Imagen", SqlDbType.Image).Value = eafAS.Imagen
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = eafAS.uc

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            eafAS.IdSoporte = IIf(IsDBNull(cm.Parameters("@IdSoporte").Value), 0, cm.Parameters("@IdSoporte").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub

    Public Sub spActualizarImagenActivoFijo(ByVal objafActivoFijoDetalle As eActivoFijoDetalle)
        dConectarBD()
        Dim cm As New SqlCommand() With {.CommandType = CommandType.StoredProcedure, .CommandText = "spActualizarImagenActivoFijo", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objafActivoFijoDetalle.IdEmpresa
        cm.Parameters.Add("@Etiqueta", SqlDbType.VarChar).Value = objafActivoFijoDetalle.Etiqueta
        cm.Parameters.Add("@Imagen", SqlDbType.Image).Value = objafActivoFijoDetalle.Imagen
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objafActivoFijoDetalle.uc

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

    Public Sub spafCargaMasiva(ByVal objeafCM As eafCargaMasiva)
        dConectarBD()
        Dim cm As New SqlCommand() With {.CommandType = CommandType.StoredProcedure, .CommandText = "spafCargaMasiva", .Connection = Conexion}

        cm.Parameters.Add("@IdEmpresa", SqlDbType.Int).Value = objeafCM.IdEmpresa
        If objeafCM.IdLoteActivo = 0 Then
            cm.Parameters.Add("@IdLoteActivo", SqlDbType.Int).Value = objeafCM.IdLoteActivo
            cm.Parameters("@IdLoteActivo").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdLoteActivo").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdLoteActivo", SqlDbType.Int).Value = objeafCM.IdLoteActivo
        End If

        cm.Parameters.Add("@Descripcion", SqlDbType.VarChar).Value = objeafCM.Descripcion
        cm.Parameters.Add("@Fecha", SqlDbType.VarChar).Value = objeafCM.Fecha
        cm.Parameters.Add("@NoFactura", SqlDbType.VarChar).Value = objeafCM.NoFactura
        cm.Parameters.Add("@NoCheque", SqlDbType.VarChar).Value = objeafCM.NoCheque
        cm.Parameters.Add("@IdProveedor", SqlDbType.Int).Value = objeafCM.IdProveedor
        cm.Parameters.Add("@FechaIngreso", SqlDbType.VarChar).Value = objeafCM.FechaIngreso
        cm.Parameters.Add("@Moneda", SqlDbType.VarChar).Value = objeafCM.Moneda
        cm.Parameters.Add("@TasaCambio", SqlDbType.Float).Value = objeafCM.TasaCambio

        If objeafCM.IdLoteDetalle = 0 Then
            cm.Parameters.Add("@IdLoteDetalle", SqlDbType.Int).Value = objeafCM.IdLoteDetalle
            cm.Parameters("@IdLoteDetalle").SqlDbType = SqlDbType.Int
            cm.Parameters("@IdLoteDetalle").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@IdLoteDetalle", SqlDbType.Int).Value = objeafCM.IdLoteDetalle
        End If
        If objeafCM.Etiqueta = "" Or objeafCM.Etiqueta = vbNullString Then
            cm.Parameters.Add("@Etiqueta", SqlDbType.VarChar).Value = objeafCM.Etiqueta
            cm.Parameters("@Etiqueta").SqlDbType = SqlDbType.VarChar
            cm.Parameters("@Etiqueta").Size = 50
            cm.Parameters("@Etiqueta").Direction = ParameterDirection.Output
        Else
            cm.Parameters.Add("@Etiqueta", SqlDbType.VarChar).Value = objeafCM.Etiqueta
        End If

        cm.Parameters.Add("@NombreActivo", SqlDbType.VarChar).Value = objeafCM.NombreActivo
        cm.Parameters.Add("@Clasificacion", SqlDbType.VarChar).Value = objeafCM.Clasificacion
        cm.Parameters.Add("@VidaUtil", SqlDbType.Int).Value = objeafCM.VidaUtil
        cm.Parameters.Add("@Cantidad", SqlDbType.Float).Value = objeafCM.Cantidad
        cm.Parameters.Add("@ValorInicialCompra", SqlDbType.Float).Value = objeafCM.ValorInicialCompra
        cm.Parameters.Add("@ValorVentaInicial", SqlDbType.Float).Value = objeafCM.ValorVentaInicial
        cm.Parameters.Add("@ValorBajaInicial", SqlDbType.Float).Value = objeafCM.ValorBajaInicial
        cm.Parameters.Add("@DepAcumInicialC", SqlDbType.Float).Value = objeafCM.DepreciacionInicial
        cm.Parameters.Add("@SubTotalC", SqlDbType.Float).Value = objeafCM.SubTotalCompras
        cm.Parameters.Add("@ValorInicialCompraD", SqlDbType.Float).Value = objeafCM.ValorInicialCompraD
        cm.Parameters.Add("@ValorVentaInicialD", SqlDbType.Float).Value = objeafCM.ValorVentaInicialD
        cm.Parameters.Add("@ValorBajaInicialD", SqlDbType.Float).Value = objeafCM.ValorBajaInicialD
        cm.Parameters.Add("@DepAcumInicialD", SqlDbType.Float).Value = objeafCM.DepreciacionInicialD
        cm.Parameters.Add("@SubTotalD", SqlDbType.Float).Value = objeafCM.SubTotalComprasDolares
        cm.Parameters.Add("@NoVIN", SqlDbType.VarChar).Value = objeafCM.NoVIN
        cm.Parameters.Add("@NoMotor", SqlDbType.VarChar).Value = objeafCM.NoMotor
        cm.Parameters.Add("@Chasis", SqlDbType.VarChar).Value = objeafCM.Chasis
        cm.Parameters.Add("@Placa", SqlDbType.VarChar).Value = objeafCM.Placa
        cm.Parameters.Add("@Modelo", SqlDbType.VarChar).Value = objeafCM.Modelo
        cm.Parameters.Add("@Marca", SqlDbType.VarChar).Value = objeafCM.Marca
        cm.Parameters.Add("@Serie", SqlDbType.VarChar).Value = objeafCM.Serie
        cm.Parameters.Add("@uc", SqlDbType.VarChar).Value = objeafCM.Uc
        cm.Parameters.Add("@CargaInicial", SqlDbType.Bit).Value = objeafCM.CargaInicial
        cm.Parameters.Add("@NoFacturaD", SqlDbType.VarChar).Value = objeafCM.NoFacturaDetalle
        cm.Parameters.Add("@NoChequeD", SqlDbType.VarChar).Value = objeafCM.NoChequeDetalle
        cm.Parameters.Add("@NombreProveedor", SqlDbType.VarChar).Value = objeafCM.NombreProveedor

        Try
            AbrirConexion()
            cm.ExecuteNonQuery()
            objeafCM.IdLoteActivo = IIf(IsDBNull(cm.Parameters("@IdLoteActivo").Value), 0, cm.Parameters("@IdLoteActivo").Value)
            objeafCM.IdLoteDetalle = IIf(IsDBNull(cm.Parameters("@IdLoteDetalle").Value), 0, cm.Parameters("@IdLoteDetalle").Value)
            objeafCM.Etiqueta = IIf(IsDBNull(cm.Parameters("@Etiqueta").Value), "", cm.Parameters("@Etiqueta").Value)
        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            CerrarConexion()
            cm.Dispose()
        End Try
    End Sub
End Class
