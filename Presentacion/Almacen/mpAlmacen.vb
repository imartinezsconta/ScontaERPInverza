Imports DevExpress.LookAndFeel
Imports DevExpress.XtraBars.Helpers
Imports DevExpress.XtraBars.Ribbon
Imports Negocio

Public Class mpAlmacen
    Dim objnOxR As New nOpcionesxRol
    Dim objnFG As New nFuncionesGenerales

    Sub InitSkins()
        Dim Ambiente As String = ""
        Ambiente = My.Settings.Fachada
        DevExpress.Skins.SkinManager.EnableFormSkins()
        DevExpress.UserSkins.BonusSkins.Register()
        UserLookAndFeel.Default.SetSkinStyle(Ambiente)
    End Sub

    Private Sub InitSkinGallery()
        SkinHelper.InitSkinGallery(rgbiFormas, True)
    End Sub

    Private Sub CargarPermisos()
        Dim ds As New DataSet
        Dim i As Integer = 1
        Dim j As Integer = 1

        ds = objnOxR.ExtraerOpcionesxRol(Usuario, ModuloAccesado)
        If ds.Tables(0).Rows.Count > 0 Then
            For i = 1 To ds.Tables(0).Rows.Count
                For Each cPage As RibbonPage In Me.RibbonControl1.Pages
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

    Private Sub btAlmacenes_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btAlmacenes.ItemClick
        MostrarFormulario(xfCatalogoBodegas, Me, acMensajes)
    End Sub

    Private Sub mpAlmacen_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim ds As New DataSet

        Try
            InitSkins()
            Me.InitSkinGallery()

            If Month(Now()) = 11 Or Month(Now()) = 12 Then
                TemaNavideño()
            End If

            CargarPermisos()
            ds = objnFG.Consultas(String.Format("SET DATEFORMAT DMY; Select ValorOficial From cTasaCambio Where Fecha = '{0}'", Format(Now(), "dd/MM/yyyy")), "TCDia")
            If ds.Tables(0).Rows.Count > 0 Then
                beiInfo.EditValue = "Usuario: " & Usuario & ", " & NombreCompleto & " - " & IdEmpresa & " " & RazonSocial & " - Módulo # 7: Control de Inventario" & ", TC Día: " & ds.Tables(0).Rows(0).Item(0)
            Else
                MsgBox("No se ha registrado la Tasa de cambio del mes actual, por favor regístrela para grabar Transacciones", vbOKOnly, "Advertencia")
                beiInfo.EditValue = "Usuario: " & Usuario & ", " & NombreCompleto & " - " & IdEmpresa & RazonSocial & " - Módulo # 7: Control de Inventario" & ", TC Día: 0.0000"
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Me.Text = String.Format("INVENTARIO, Empresa: {1} - {0}", RazonSocial, IdEmpresa)
    End Sub

    Private Sub btEquipos_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btEquipos.ItemClick
        'MostrarFormulario(xfEquipos, Me, acMensajes)
        'MostrarFormulario(xfCatalogoEP, Me, acMensajes)
        MostrarFormulario(xfCatalogoProductos, Me, acMensajes)
    End Sub

    'Private Sub btProveedores_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btProveedores.ItemClick
    '    MostrarFormulario(xfProveedores, Me, acMensajes)
    'End Sub

    Private Sub btInv_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btInv.ItemClick
        'MostrarFormulario(xfInventario, Me, acMensajes)
        MostrarFormulario(xfExistencias, Me, acMensajes)
    End Sub

    Private Sub btEntradas_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btEntradas.ItemClick
        'MostrarFormulario(xfEntradas, Me, acMensajes)
        MostrarFormulario(xfEntradasInv, Me, acMensajes)
    End Sub

    Private Sub btSalidas_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btSalidas.ItemClick
        'MostrarFormulario(xfSalidasProyectos, Me, acMensajes)
        MostrarFormulario(xfSalidasInv, Me, acMensajes)
    End Sub

    Private Sub btTraslados_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btTraslados.ItemClick
        'MostrarFormulario(xfTraslados, Me, acMensajes)
        MostrarFormulario(xfTrasladosInv, Me, acMensajes)
    End Sub

    Private Sub btOT_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btOT.ItemClick
        'MostrarFormulario(xfOT, Me, acMensajes)
    End Sub

    'Private Sub btSolicitudes_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btSolicitudesRE.ItemClick
    '    TipoSolicitudes = 1
    '    MostrarFormulario(xfSolicitudes, Me, acMensajes)
    'End Sub

    Private Sub btaEntrada_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btaEntrada.ItemClick
        MostrarFormulario(xfAnularEntradas, Me, acMensajes)
    End Sub

    Private Sub btaSalidas_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btaSalidas.ItemClick
        MostrarFormulario(xfAnularSalidas, Me, acMensajes)
    End Sub

    Private Sub btaTraslados_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btaTraslados.ItemClick
        MostrarFormulario(xfAnularTraslados, Me, acMensajes)
    End Sub

    'Private Sub btDespacharSolicitudes_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btDespacharSolicitudes.ItemClick
    '    MostrarFormulario(xfSalidas, Me, acMensajes)
    'End Sub

    Private Sub rgbiFormas_GalleryItemCheckedChanged(sender As Object, e As GalleryItemEventArgs) Handles rgbiFormas.GalleryItemCheckedChanged
        My.Settings.Fachada = e.Item.Caption
        If My.Settings.FechaFinal = vbNullString Then
            My.Settings.FechaInicial = String.Format("01/{0}/{1}", Format(Month(Now), "00"), Format(Year(Now), "0000"))
            My.Settings.FechaFinal = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(Now), "00"), Format(Month(Now), "00"), Format(Year(Now), "0000"))
        End If
        My.Settings.Save()
    End Sub

    Private Sub bbiContraseña_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiContraseña.ItemClick
        MostrarFormulario(xfCambiarPassword, Me, acMensajes)
    End Sub

    Private Sub bbiAprobarOT_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAprobarOT.ItemClick
        'MostrarFormulario(xfAprobarOT, Me, acMensajes)
    End Sub

    'Private Sub bbiAprobarSolicitud_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs)
    '    MostrarFormulario(xfAprobarSolicitudes, Me, acMensajes)
    'End Sub

    Private Sub bbiProyectos_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiProyectos.ItemClick
        'MostrarFormulario(xfProyectos, Me, acMensajes)
    End Sub

    'Private Sub bbiSolicitudesI_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiSolicitudesI.ItemClick
    '    TipoSolicitudes = 2
    '    MostrarFormulario(xfSolicitudes, Me, acMensajes)
    'End Sub

    'Private Sub bbiSolicitudesV_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiSolicitudesV.ItemClick
    '    TipoSolicitudes = 6
    '    MostrarFormulario(xfSolicitudes, Me, acMensajes)
    'End Sub

    'Private Sub bbiSolicitudesHP_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiSolicitudesHP.ItemClick
    '    TipoSolicitudes = 2
    '    MostrarFormulario(xfSolicitudes, Me, acMensajes)
    'End Sub

    'Private Sub bbiSolicitudesP_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiSolicitudesP.ItemClick
    '    TipoSolicitudes = 3
    '    MostrarFormulario(xfSolicitudes, Me, acMensajes)
    'End Sub

    'Private Sub bbiDespacharOT_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiDespacharOT.ItemClick
    '    MostrarFormulario(xfSalidaxOT, Me, acMensajes)
    'End Sub

    Private Sub bbiCerrarHT_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCerrarHT.ItemClick
        'MostrarFormulario(xfCerrarOT, Me, acMensajes)
    End Sub

    'Private Sub bbiAprobarSolicitudes_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiAprobarSolicitudes.ItemClick
    '    MostrarFormulario(xfAprobarSolicitudes, Me, acMensajes)
    'End Sub

    Private Sub BarButtonItem1_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles BarButtonItem1.ItemClick
        xfUbicacion.ShowDialog()
    End Sub

    Private Sub bbiDetalleMov_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiDetalleMov.ItemClick
        'xfDetalleMovProductos.ShowDialog()
        MostrarFormulario(xfDetaMovProd, Me, acMensajes)
    End Sub

    'Private Sub bbiSolicitudes_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiSolicitudes.ItemClick
    '    TipoSolicitudes = 3
    '    MostrarFormulario(xfSolicitudes, Me, acMensajes)
    'End Sub

    Private Sub bbiClientesRenta_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiClientesRenta.ItemClick
        'MostrarFormulario(xfClientesRentas, Me, acMensajes)
        'MostrarFormulario(xfEquiposMaq, Me, acMensajes)
    End Sub

    Private Sub bbiSalidasProyectos_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiSalidasProyectos.ItemClick
        'MostrarFormulario(xfSalidasProyectos, Me, acMensajes)
    End Sub

    'Private Sub bbiSalidasRenta_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiSalidasRenta.ItemClick
    '    MostrarFormulario(xfSalidasxRenta, Me, acMensajes)
    'End Sub

    Private Sub bbiEntradasxProyecto_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiEntradasxProyecto.ItemClick
        'MostrarFormulario(xfEntradasxProyecto, Me, acMensajes)
    End Sub

    Private Sub bbiEntradasxRenta_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs)
        'MostrarFormulario(xfEntradasxCliente, Me, acMensajes)
    End Sub

    Private Sub bbiReportesEntradas_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiReportesEntradas.ItemClick
        MostrarFormulario(xfConsultasEntradas, Me, acMensajes)
    End Sub

    Private Sub bbiReportesSalidas_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiReportesSalidas.ItemClick
        MostrarFormulario(xfConsultasSalidas, Me, acMensajes)
    End Sub

    Private Sub bbiReportesTraslados_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiReportesTraslados.ItemClick
        MostrarFormulario(xfConsultasTraslados, Me, acMensajes)
    End Sub

    Private Sub bbiResumenxLinea_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiResumenxLinea.ItemClick
        MostrarFormulario(xfDetaMovLinea, Me, acMensajes)
    End Sub

    Private Sub bbiCatalogoMarcas_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCatalogoMarcas.ItemClick
        MostrarFormulario(xfCatalogoMarcas, Me, acMensajes)
    End Sub

    Private Sub bbiEntradaMasivaInventario_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiEntradaMasivaInventario.ItemClick
        MostrarFormulario(xfCargaInventarioMasivo, Me, acMensajes)
    End Sub

    Private Sub bbiClasificacionProveedores_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) 
        MostrarFormulario(xfTipoProveedor, Me, acMensajes)
    End Sub
	
    Private Sub bbiReporteExistencias_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiReporteExistencias.ItemClick
        MostrarFormulario(xfExistenciaAFecha, Me, acMensajes)
    End Sub

    Private Sub bbiTipoGastosPoliza_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiTipoGastosPoliza.ItemClick
        MostrarFormulario(xfCatalogoTipoGastosPoliza, Me, acMensajes)
    End Sub

    Private Sub bbiLiquidacionesPoliza_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiLiquidacionesPoliza.ItemClick
        MostrarFormulario(xfLiquidaciondePolizas, Me, acMensajes)
    End Sub

    Private Sub bbiActualizaPrecios_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiActualizaPrecios.ItemClick
        MostrarFormulario(xfModificarListaPrecios, Me, acMensajes)
    End Sub

    Private Sub bbiTrasladosMasivos_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiTrasladosMasivos.ItemClick
        MostrarFormulario(xfCargaTrasladosMasivos, Me, acMensajes)
    End Sub

    Private Sub bbiExistenciaAFecha_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiExistenciaAFecha.ItemClick
        Dim xfEAF As New xfExistenciaAFecha
        OpcionReportesAlmacen = "Existencia a Fecha"
        MostrarFormulario(xfEAF, Me, acMensajes)
    End Sub

    Private Sub bbiExistenciaAFechaResumida_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiExistenciaAFechaResumida.ItemClick
        Dim xfEAF As New xfExistenciaAFechaResumida
        OpcionReportesAlmacen = "Existencia a Fecha Resumida"
        MostrarFormulario(xfEAF, Me, acMensajes)
    End Sub

    Private Sub bbiExistenciaTomaFisica_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiExistenciaTomaFisica.ItemClick
        Dim xfEAF As New xfExistenciaTomaFisica
        OpcionReportesAlmacen = "Existencia para toma física"
        MostrarFormulario(xfEAF, Me, acMensajes)
    End Sub

    Private Sub bbiValuacion_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiValuacion.ItemClick
        Dim xfEAF As New xfValuacion
        OpcionReportesAlmacen = "Valuación"
        MostrarFormulario(xfEAF, Me, acMensajes)
    End Sub

    Private Sub bbiMovimientos_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiMovimientos.ItemClick
        Dim xfEAF As New xfMovimientos
        OpcionReportesAlmacen = "Movimientos"
        MostrarFormulario(xfEAF, Me, acMensajes)
    End Sub

    Private Sub bbiMovimientosKardex_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiMovimientosKardex.ItemClick
        Dim xfEAF As New xfMovimientosKardex
        OpcionReportesAlmacen = "Movimientos Kardex"
        MostrarFormulario(xfEAF, Me, acMensajes)
    End Sub

    Private Sub bbiDetalleMovimiento_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiDetalleMovimiento.ItemClick
        Dim xfEAF As New xfMovimientosDetalle
        OpcionReportesAlmacen = "Detalle de Movimientos"
        MostrarFormulario(xfEAF, Me, acMensajes)
    End Sub

    Private Sub bbiDetalleMovimientoK_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiDetalleMovimientoK.ItemClick
        Dim xfEAF As New xfMovimientosDetalleKardex
        OpcionReportesAlmacen = "Detalle de Movimientos Kardex"
        MostrarFormulario(xfEAF, Me, acMensajes)
    End Sub

    Private Sub bbiUtilidad_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiUtilidad.ItemClick
        Dim xfEAF As New xfUtilidad
        OpcionReportesAlmacen = "Utilidad"
        MostrarFormulario(xfEAF, Me, acMensajes)
    End Sub

    Private Sub bbiUtilidadProducto_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiUtilidadProducto.ItemClick
        Dim xfEAF As New xfUtilidadxProducto
        OpcionReportesAlmacen = "Utilidad por Producto"
        MostrarFormulario(xfEAF, Me, acMensajes)
    End Sub

    Private Sub bbiUtilidadProductoAC_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiUtilidadProductoAC.ItemClick
        Dim xfEAF As New xfUtilidadxProductoAnalisisC
        OpcionReportesAlmacen = "Utilidad por Producto Análisis C$"
        MostrarFormulario(xfEAF, Me, acMensajes)
    End Sub

    Private Sub bbiUtilidadProductoAD_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiUtilidadProductoAD.ItemClick
        Dim xfEAF As New xfUtilidadxProductoAnalisisD
        OpcionReportesAlmacen = "Utilidad por Producto Análisis U$"
        MostrarFormulario(xfEAF, Me, acMensajes)
    End Sub

    Private Sub bbiCargaMasivaPoliza_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiCargaMasivaPoliza.ItemClick
        MostrarFormulario(xfCargaMasivaPoliza, Me, acMensajes)
    End Sub

    Private Sub bbiActualizarPrecioPoliza_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiActualizarPrecioPoliza.ItemClick
        MostrarFormulario(xfModificarListaPreciosPoliza, Me, acMensajes)
    End Sub

    Private Sub bbiInventarioFisico_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiInventarioFisico.ItemClick
        MostrarFormulario(xfInventarioFisico, Me, acMensajes)
    End Sub

    Private Sub bbiPrimerConteo_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiPrimerConteo.ItemClick
        Dim frmPC As New xfPrimerConteo
        frmPC.ShowDialog()
    End Sub

    Private Sub bbiSegundoConteo_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiSegundoConteo.ItemClick
        Dim frmSC As New xfSegundoConteo
        frmSC.ShowDialog()
    End Sub

    Private Sub bbiImpresionMarbetes_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles bbiImpresionMarbetes.ItemClick
        MostrarFormulario(xfImprimirMarbetes, Me, acMensajes)
    End Sub
End Class