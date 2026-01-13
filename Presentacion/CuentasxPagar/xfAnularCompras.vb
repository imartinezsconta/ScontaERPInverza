Imports DevExpress
Imports Negocio

Public Class xfAnularCompras
    Dim objnFG As New nFuncionesGenerales

    Private Sub xfAnularCompras_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarAP()
        Habilitar(True)
        ActualizarAP()
        ActualizarAPSalidas()
    End Sub

    Private Sub CargarAP()
        ModuloAccesado = 9
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
        CargarFechas(ModuloAccesado, deFIS.EditValue, deFFS.EditValue, False)
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        sbCrear.Enabled = Opc
        sbSalir.Enabled = Opc
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet

        Try
            Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
            Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Select Q1.IdCompra,Q1.NoFactura,Q1.[Tipo Compra],Q1.Fecha,Q1.Descripcion,Q1.IdProveedor,Q2.[Razon Social],Q1.Credito," &
                                                       "Q1.[Dias Credito],Q1.[Fecha Vencimiento],Q1.[Tasa Cambio],Q1.[Sub Total],Q1.[Sub Total Dolares],Q1.[IVA],Q1.[IVA Dolares]," &
                                                       "Q1.[Valor Cordobas],Q1.[Valor Cordobas Pagados],Q1.[Valor Dolares],Q1.[Valor Dolares Pagados],Q1.Moneda,Q1.Pagada,Q1.Contabilizado,Q1.IdAsientoContable As [Asiento Contable]," &
                                                       "Q1.Anulada,Q1.[Anulada Por],Q1.[Fecha Anulacion] " &
                                                       "From faCompras As Q1 Inner Join ciProveedores As Q2 On Q1.IdProveedor = Q2.IdProveedor And Q2.id_empresa = {2} " &
                                                       "Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.Anulada = 0 And Q1.id_empresa = {2} Order By Q1.Fecha", Fi, Ff, IdEmpresa), "Compras")
            If dsm.Tables("Compras").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("Select Q1.IdCompra,Q1.NoFactura,Q1.Linea,Q1.CuentaContable As [Cuenta Contable],Q1.NombreCuenta As [Nombre Cuenta],Q1.Documento," &
                                        "Q1.[DebeC$],Q1.[DebeU$],Q1.[HaberC$],Q1.[HaberU$],Q1.uc,Q1.um " &
                                        "From faComprasDetalle As Q1 Where Q1.id_empresa = {0}", IdEmpresa), "ComprasDetalle")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("Compras").Columns("IdCompra"), dsm.Tables("ComprasDetalle").Columns("IdCompra"), False)
                gcRegistros.DataSource = dsm.Tables("Compras")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvDetalle.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
                gvDetalle.BestFitColumns()
                gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = XtraGrid.Views.Grid.DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ActualizarAPSalidas()
        Dim dsm As New DataSet
        Dim Fis As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        Dim Ffs As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

        Try
            gcSalidas.DataSource = Nothing
            gvSalidas.Columns.Clear()
            gvSalidasDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Select Q1.IdCompra,Q1.NoFactura,Q1.[Tipo Compra],Q1.Fecha,Q1.Descripcion,Q1.IdProveedor,Q2.[Razon Social],Q1.Credito," &
                                                       "Q1.[Dias Credito],Q1.[Fecha Vencimiento],Q1.[Tasa Cambio],Q1.[Sub Total],Q1.[Sub Total Dolares],Q1.[IVA],Q1.[IVA Dolares]," &
                                                       "Q1.[Valor Cordobas],Q1.[Valor Cordobas Pagados],Q1.[Valor Dolares],Q1.[Valor Dolares Pagados],Q1.Moneda,Q1.Pagada,Q1.Contabilizado,Q1.IdAsientoContable As [Asiento Contable]," &
                                                       "Q1.Anulada,Q1.[Anulada Por],Q1.[Fecha Anulacion] " &
                                                       "From faCompras As Q1 Inner Join ciProveedores As Q2 On Q1.IdProveedor = Q2.IdProveedor And Q2.id_empresa = {2} " &
                                                       "Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.Anulada = 1 And Q1.id_empresa = {2} Order By Q1.Fecha", Fis, Ffs, IdEmpresa), "Compras")
            If dsm.Tables("Compras").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("Select Q1.NoFactura,Q1.Linea,Q1.CuentaContable As [Cuenta Contable],Q1.NombreCuenta As [Nombre Cuenta],Q1.Documento," &
                                        "Q1.[DebeC$],Q1.[DebeU$],Q1.[HaberC$],Q1.[HaberU$],Q1.uc,Q1.um " &
                                        "From faComprasDetalle As Q1 Where Q1.id_empresa = {0}", IdEmpresa), "ComprasDetalle")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("Compras").Columns("IdCompra"), dsm.Tables("ComprasDetalle").Columns("IdCompra"), False)
                gcRegistros.DataSource = dsm.Tables("Compras")
                gvSalidas.OptionsView.ColumnAutoWidth = False
                gvSalidasDetalle.OptionsView.ColumnAutoWidth = False
                gvSalidas.BestFitColumns()
                gvSalidasDetalle.BestFitColumns()
                gvSalidas.OptionsDetail.SmartDetailExpandButtonMode = XtraGrid.Views.Grid.DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbCrear_Click(sender As Object, e As EventArgs) Handles sbCrear.Click
        If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            Exit Sub
        End If
        If gvRegistros.GetFocusedRowCellValue("IdCompra") <> 0 And gvRegistros.GetFocusedRowCellValue("Anulada") = False And gvRegistros.GetFocusedRowCellValue("Pagada") = False And gvRegistros.GetFocusedRowCellValue("Contabilizado") = False Then
            objnFG.EjecutarComando(String.Format("Update faCompras Set Anulada = 1, [Anulada Por] = '{0}', [Fecha Anulacion] = GETDATE() " &
                                                 "Where IdCompra = {1} And id_empresa = {2};",
                                                 Usuario, gvRegistros.GetFocusedRowCellValue("IdCompra"), IdEmpresa))
            MsgBox("La Anulación se realizó Exitosamente", MsgBoxStyle.OkOnly, "Advertencia")
            ActualizarAP()
            ActualizarAPSalidas()
        Else
            MsgBox("No es posible Anular esta Compra ya que aún se encuentra Pagada, Anulada o Contabilizada, por favor verifique e inténtelo nuevamente", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
        End If
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub sbCargar_Click(sender As Object, e As EventArgs) Handles sbCargar.Click
        ActualizarAP()
        ModuloAccesado = 9
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)
    End Sub

    Private Sub sbCargarSalidas_Click_1(sender As Object, e As EventArgs) Handles sbCargarSalidas.Click
        ActualizarAPSalidas()
        ModuloAccesado = 9
        CargarFechas(ModuloAccesado, deFIS.EditValue, deFFS.EditValue, True)
    End Sub
End Class