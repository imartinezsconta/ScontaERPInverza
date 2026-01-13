Imports DevExpress.Skins
Imports DevExpress.LookAndFeel
Imports DevExpress.UserSkins
Imports DevExpress.XtraBars.Helpers
Imports DevExpress.XtraBars.Ribbon
Imports Negocio

Public Class mpFacturacion
    Dim objnOxR As New nOpcionesxRol
    Dim objnFG As New nFuncionesGenerales

    Sub InitSkins()
        Dim Ambiente As String = ""
        Ambiente = My.Settings.Fachada
        SkinManager.EnableFormSkins()
        BonusSkins.Register()
        UserLookAndFeel.Default.SetSkinStyle(Ambiente)
    End Sub

    Private Sub InitSkinGallery()
        SkinHelper.InitSkinGallery(rgbiFormas, True)
    End Sub

    Private Sub MenuPrincipal_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Dim ds As New DataSet
            InitSkins()
            Me.InitSkinGallery()

            If Month(Now()) = 11 Or Month(Now()) = 12 Then
                TemaNavideño()
            End If

            If EmpresaServicios Then
                bbiServicios.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
            Else
                bbiServicios.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
            End If
            CargarPermisos()
            ds = objnFG.Consultas(String.Format("SET DATEFORMAT DMY; Select ValorOficial From cTasaCambio Where Fecha = '{0}'", Format(Now(), "dd/MM/yyyy")), "TCDia")
            If ds.Tables(0).Rows.Count > 0 Then
                beiInfo.EditValue = "Usuario: " & Usuario & ", " & NombreCompleto & " - " & RazonSocial & " - Módulo # 6: Clientes" & ", TC Día: " & ds.Tables(0).Rows(0).Item(0)
            Else
                MsgBox("No se ha registrado la Tasa de cambio del mes actual, por favor regístrela para grabar transacciones", vbOKOnly, "Advertencia")
                beiInfo.EditValue = "Usuario: " & Usuario & ", " & NombreCompleto & " - " & RazonSocial & " - Módulo # 6: Clientes" & ", TC Día: 0.0000"
            End If
            'If EmpresaServicios Then
            '    bbiServicios.Visibility = DevExpress.XtraBars.BarItemVisibility.Always
            'Else
            '    bbiServicios.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
            'End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Me.Text = String.Format("CLIENTES, Empresa: {0} - {1}", IdEmpresa, RazonSocial)
    End Sub

    Private Sub CargarPermisos()

        Dim ds As New DataSet
        Dim i As Integer = 1
        Dim j As Integer = 1

        ds = objnOxR.ExtraerOpcionesxRol(Usuario, ModuloAccesado)
        If ds.Tables(0).Rows.Count > 0 Then
            For i = 1 To ds.Tables(0).Rows.Count
                For Each cPage As RibbonPage In Me.rcMenuDH.Pages
                    For Each cGroup As RibbonPageGroup In cPage.Groups
                        For Each cbbi As DevExpress.XtraBars.BarButtonItemLink In cGroup.ItemLinks
                            If cbbi.Item.Name = ds.Tables(0).Rows(i - 1).Item(6) Then
                                cbbi.Item.Enabled = True
                            End If
                        Next
                    Next
                Next
            Next
        Else
            MsgBox("No tiene ningún permiso para este módulo!!!", vbOKOnly, "Advertencia")
            Me.Close()
        End If
    End Sub

    Private Sub bbiCC_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs)
        'Dim Pantalla As New xfCentrosdeCosto
        'Pantalla.MdiParent = Me
        'Pantalla.Show()
    End Sub

    Private Sub bbiPrestamos_ItemClick(ByVal sender As Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAplicarPagos.ItemClick
        'Dim PagoFacturas As New xfPagoFactura
        'MostrarFormulario(PagoFacturas, Me, acMensajes)
    End Sub

    Private Sub rgbiFormas_GalleryItemClick(sender As Object, e As GalleryItemClickEventArgs) Handles rgbiFormas.GalleryItemClick

    End Sub

    Private Sub bbiProyectos_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiProyectos.ItemClick
        'Dim Proyectos As New xfProyectos
        'MostrarFormulario(Proyectos, Me, acMensajes)
    End Sub

    'Private Sub bbiProveedores_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiProveedores.ItemClick
    '    Dim Proveedores As New xfProveedores
    '    MostrarFormulario(Proveedores, Me, acMensajes)
    'End Sub

    Private Sub bbiServicios_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiServicios.ItemClick
        'Dim Servicios As New xfServicios
        'MostrarFormulario(Servicios, Me, acMensajes)
        MostrarFormulario(xfCatalogoProductos, Me, acMensajes)
    End Sub

    Private Sub bbiGrabarFacturaC_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiGrabarFacturaC.ItemClick
        Dim FacturasC As New xffaFacturas 'xfFacturas
        MostrarFormulario(FacturasC, Me, acMensajes)
    End Sub

    Private Sub bbiClientes_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiClientes.ItemClick
        Dim Clientes As New xffaClientes
        MostrarFormulario(Clientes, Me, acMensajes)
    End Sub

    Private Sub bbiGrabarFacturaD_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiGrabarFacturaD.ItemClick
        Dim FacturasD As New xffaFacturas 'xfFacturasD
        MostrarFormulario(FacturasD, Me, acMensajes)
    End Sub

    Private Sub bbiAnularFactura_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAnularFactura.ItemClick
        Dim AnularFacturas As New xffaAnularFacturas 'xfAnularFacturas
        MostrarFormulario(AnularFacturas, Me, acMensajes)
    End Sub

    Private Sub bbiEstadoCuenta_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiEstadoCuenta.ItemClick
        Dim EC As New xfEstadoCuentaProveedor
        MostrarFormulario(EC, Me, acMensajes)
    End Sub

    Private Sub bbiConsultaFacturasC_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiConsultaFacturasC.ItemClick
        MostrarFormulario(xfConsultasFC, Me, acMensajes)
    End Sub

    Private Sub bbiConsultaFacturasD_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiConsultaFacturasD.ItemClick
        MostrarFormulario(xfConsultasFD, Me, acMensajes)
    End Sub

    Private Sub bbiDescuentos_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiDescuentos.ItemClick
        MostrarFormulario(xfDescuentos, Me, acMensajes)
    End Sub

    Private Sub bbiAntiguedadSaldo_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAntiguedadSaldo.ItemClick
        MostrarFormulario(xfAntiguedadDeSaldos, Me, acMensajes)
    End Sub

    Private Sub bbiDetallePagosFacturas_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiDetallePagosFacturas.ItemClick
        MostrarFormulario(xfDetallePagosFacturas, Me, acMensajes)
    End Sub

    Private Sub bbiCargarFacturasMasivas_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCargarFacturasMasivas.ItemClick
        MostrarFormulario(xfCargaFacturasMasivas, Me, acMensajes)
    End Sub

    Private Sub bbifaTipoNC_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbifaTipoNC.ItemClick
        MostrarFormulario(xfTipoNCfa, Me, acMensajes)
    End Sub

    Private Sub bbiVendedores_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiVendedores.ItemClick
        MostrarFormulario(xffaVendedores, Me, acMensajes)
    End Sub

    Private Sub bbiPuntoVenta_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiPuntoVenta.ItemClick
        MostrarFormulario(xffaPuntosVenta, Me, acMensajes)
    End Sub

    Private Sub bbiConfigurarRC_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiConfigurarRC.ItemClick
        MostrarFormulario(xfConfigurarPlantillaFactura, Me, acMensajes)
    End Sub

    Private Sub bbiTipoFactura_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiTipoFactura.ItemClick
        MostrarFormulario(xffaTipoFactura, Me, acMensajes)
    End Sub

    Private Sub bbiNotaCreditoClientes_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiNotaCreditoClientes.ItemClick
        MostrarFormulario(xfNotaCreditoClientes, Me, acMensajes)
    End Sub

    Private Sub rgbiFormas_GalleryItemCheckedChanged(sender As Object, e As GalleryItemEventArgs) Handles rgbiFormas.GalleryItemCheckedChanged
        My.Settings.Fachada = e.Item.Caption
        My.Settings.Save()
    End Sub

    Private Sub bbiCambiarPassword_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCambiarPassword.ItemClick
        MostrarFormulario(xfCambiarPassword, Me, acMensajes)
    End Sub

    Private Sub bbiNotaDebitoClientes_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiNotaDebitoClientes.ItemClick
        MostrarFormulario(xfNotaDebitoClientes, Me, acMensajes)
    End Sub

    Private Sub bbiDetalleFacturacion_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiDetalleFacturacion.ItemClick
        MostrarFormulario(xfConsultaDetalleFactura, Me, acMensajes)
    End Sub

    Private Sub bbiDetalleNotaC_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiDetalleNotaC.ItemClick
        MostrarFormulario(xfConsultaDetalleNotaCreditoClientes, Me, acMensajes)
    End Sub

    Private Sub bbiListadoNotadeCredito_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiListadoNotadeCredito.ItemClick
        MostrarFormulario(xfConsultaListadoNotadeCredito, Me, acMensajes)
    End Sub

    Private Sub bbiEstadoCuentaCliente_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiEstadoCuentaCliente.ItemClick
        MostrarFormulario(xfParametroEstadoCuentaCliente, Me, acMensajes)
    End Sub

    Private Sub bbiZonaGeografica_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiZonaGeografica.ItemClick
        MostrarFormulario(xfZonaGeografica, Me, acMensajes)
    End Sub

    Private Sub bbiLimiteCredito_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiLimiteCredito.ItemClick
        MostrarFormulario(xfLimitedeCredito, Me, acMensajes)
    End Sub

    Private Sub bbiConfigurarCxC_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiConfigurarCxC.ItemClick
        MostrarFormulario(xfaConfiguracionCxC, Me, acMensajes)
    End Sub

    Private Sub bbiTiposND_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiTiposND.ItemClick
        MostrarFormulario(xfTipoNDfa, Me, acMensajes)
    End Sub

    Private Sub bbiClasificacionClientes_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiClasificacionClientes.ItemClick
        MostrarFormulario(xffaClasificacionClientes, Me, acMensajes)
    End Sub

    Private Sub bbiClientesContratos_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiClientesContratos.ItemClick
        MostrarFormulario(xffaClientesContrato, Me, acMensajes)
    End Sub

    Private Sub bbiConstanciaCompraCirculacion_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiConstanciaCompraCirculacion.ItemClick
        MostrarFormulario(xfConstanciaCompraCirculacion, Me, acMensajes)
    End Sub

    Private Sub bbiGraficoMasVendidos_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiGraficoMasVendidos.ItemClick
        MostrarFormulario(xfConsultaProductosmasVendidos, Me, acMensajes)
    End Sub

    Private Sub bbiProductosMenosVendidos_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiProductosMenosVendidos.ItemClick
        MostrarFormulario(xfConsultaProductosMenosVendidos, Me, acMensajes)
    End Sub

    Private Sub bbiProductosMayorUtilidad_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiProductosMayorUtilidad.ItemClick
        MostrarFormulario(xfConsultaProductosMayorU, Me, acMensajes)
    End Sub

    Private Sub bbiProductosMenorUtilidad_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiProductosMenorUtilidad.ItemClick
        MostrarFormulario(xfConsultaProductosMenorU, Me, acMensajes)
    End Sub

    Private Sub bbiCotizaciones_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCotizaciones.ItemClick
        MostrarFormulario(xffaCotizacion, Me, acMensajes)
    End Sub

    Private Sub bbiCatalogoSoporteClientes_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCatalogoSoporteClientes.ItemClick
        MostrarFormulario(xffaCatalogoSoporteClientes, Me, acMensajes)
    End Sub

    Private Sub bbiVendedoresMetas_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiVendedoresMetas.ItemClick
        MostrarFormulario(xfaDetalleVendedorMetas, Me, acMensajes)
    End Sub

    Private Sub bbiReporteRecuperacion_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiReporteRecuperacion.ItemClick
        MostrarFormulario(xfRecuperacionCartera, Me, acMensajes)
    End Sub

    Private Sub bbiAuxiliarxVendedor_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAuxiliarxVendedor.ItemClick
        MostrarFormulario(xffaAuxiliaresVendedor, Me, acMensajes)
    End Sub

    Private Sub bbiAprobaryDesaprobarNCP_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAprobaryDesaprobarNCP.ItemClick
        MostrarFormulario(xffaAprobarRevertirNCP, Me, acMensajes)
    End Sub

    Private Sub bbiPorcentajeComisionVendedor_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiPorcentajeComisionVendedor.ItemClick
        MostrarFormulario(xffaComisionVendedor, Me, acMensajes)
    End Sub

    Private Sub bbiPorcentajeComisionAuxiliar_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiPorcentajeComisionAuxiliar.ItemClick
        MostrarFormulario(xffaComisionAuxiliar, Me, acMensajes)
    End Sub

    Private Sub bbiColaboradorComisionCartera_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiColaboradorComisionCartera.ItemClick
        MostrarFormulario(xffaColaboradorComisionCartera, Me, acMensajes)
    End Sub

    Private Sub bbiReportedeComisiones_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiReportedeComisiones.ItemClick
        MostrarFormulario(xffaComisionesxVenta, Me, acMensajes)
    End Sub

    Private Sub bbiAnalisisVentas_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAnalisisVentas.ItemClick
        MostrarFormulario(xffaAnalisisdeVentas, Me, acMensajes)
    End Sub

    Private Sub bbiEstadoCuentaClienteComercial_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiEstadoCuentaClienteComercial.ItemClick
        MostrarFormulario(xfEstadoCuentaCliente, Me, acMensajes)
    End Sub
End Class