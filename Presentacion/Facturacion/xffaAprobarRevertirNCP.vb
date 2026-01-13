Imports DevExpress
Imports DevExpress.XtraBars.Docking2010
Imports Negocio

Partial Public Class xffaAprobarRevertirNCP
    Dim objnFG As New nFuncionesGenerales

    Private Sub CargarAP()
        ModuloAccesado = 6
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
        CargarFechas(ModuloAccesado, deFIS.EditValue, deFFS.EditValue, False)
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        wuiBotones.Buttons(0).Properties.Enabled = Opc
        wuiBotones.Buttons(1).Properties.Enabled = Opc
        wuiBotones.Buttons(2).Properties.Enabled = Opc

        wuiBotonesC.Buttons(0).Properties.Enabled = Opc
        wuiBotonesC.Buttons(1).Properties.Enabled = Opc
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet

        Try
            Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
            Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Select  Q1.IdPago,
                                                                Q1.IdFactura,
                                                                Q1.NoFactura,
                                                                Q1.Fecha,
                                                                Q1.Referencia,
                                                                Q1.[Tipo Pago],
                                                                Q1.IdTipoNC,
                                                                Q1.IdCliente,
                                                                Q2.[Razon Social],
                                                                Q1.Moneda,
                                                                Q1.[Tasa Cambio],
                                                                Q1.[Tasa Cambio Paralelo],
                                                                Q1.[Valor Cordobas],
                                                                Q1.[Valor Dolares],
                                                                Q1.Contabilizado,
                                                                Q1.AsientoContable,
                                                                Q1.Aprobada,
                                                                Q1.IdEntrada
                                                        From faFacturasPagos As Q1 
                                                        Inner Join faClientes As Q2 On 
                                                            Q2.IdCliente = Q1.IdCliente And 
                                                            Q2.id_empresa = Q1.id_empresa
                                                        Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.Anulado = 0 And 
                                                        Q1.id_empresa = {2} And Q1.[Tipo Pago] = 'Nota de Crédito' And 
                                                        Q1.Aprobada = 0 And Q1.Contabilizado = 1 And
                                                        Q1.IdPago IN (Select Q3.IdPago From faFacturasPagosProductos As Q3 Where Q3.id_empresa = Q1.id_empresa)
                                                        Order By Q1.NoFactura,Q1.Fecha", Fi, Ff, IdEmpresa), "Facturas")
            If dsm.Tables("Facturas").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("Select  Q1.IdPago,
                                                                    Q1.IdFactura,
                                                                    Q1.Moneda,
                                                                    Q1.Id,
                                                                    Q2.Descripcion,
                                                                    Q1.Cantidad,
                                                                    Q1.[Descuento Porcentaje],
                                                                    IIF(Q1.Moneda = 'Cordobas',Q1.Costo,Q1.[Costo USD]) As Costo,
                                                                    IIF(Q1.Moneda = 'Cordobas',Q1.[Descuento Valor],Q1.[Descuento Valor USD]) As Descuento,
                                                                    IIF(Q1.Moneda = 'Cordobas',Q1.[Sub Total],Q1.[Sub Total USD]) As [Sub Total],
                                                                    IIF(Q1.Moneda = 'Cordobas',Q1.IVA,Q1.[IVA USD]) As IVA,
                                                                    IIF(Q1.Moneda = 'Cordobas',Q1.[Total Devolucion],Q1.[Total Devolucion USD]) As [Total Devolucion],
                                                                    Q1.[TC],
                                                                    Q1.[TCP]
                                                            From faFacturasPagosProductos As Q1 
                                                            Inner Join ciCatalogoEP As Q2 On 
                                                                Q2.IdEquipoProducto = Q1.Id And 
                                                                Q2.id_empresa = Q1.id_empresa 
                                                            Where Q1.id_empresa = {0};", IdEmpresa), "FacturasDetalle")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("Facturas").Columns("IdPago"), dsm.Tables("FacturasDetalle").Columns("IdPago"), False)
                gcRegistros.DataSource = dsm.Tables("Facturas")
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

        Try
            Dim Fis As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
            Dim Ffs As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

            gcSalidas.DataSource = Nothing
            gvSalidas.Columns.Clear()
            gvSalidasDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Select  Q1.IdPago,
                                                                Q1.IdFactura,
                                                                Q1.NoFactura,
                                                                Q1.Fecha,
                                                                Q1.Referencia,
                                                                Q1.[Tipo Pago],
                                                                Q1.IdTipoNC,
                                                                Q1.IdCliente,
                                                                Q2.[Razon Social],
                                                                Q1.Moneda,
                                                                Q1.[Tasa Cambio],
                                                                Q1.[Tasa Cambio Paralelo],
                                                                Q1.[Valor Cordobas],
                                                                Q1.[Valor Dolares],
                                                                Q1.Contabilizado,
                                                                Q1.AsientoContable,
                                                                Q1.Aprobada,
                                                                Q1.IdEntrada
                                                        From faFacturasPagos As Q1 
                                                        Inner Join faClientes As Q2 On 
                                                            Q2.IdCliente = Q1.IdCliente And
                                                            Q2.id_empresa = Q1.id_empresa
                                                        Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.Anulado = 0 And 
                                                        Q1.id_empresa = {2} And Q1.[Tipo Pago] = 'Nota de Crédito' And 
                                                        Q1.Aprobada = 1 And Q1.IdEntrada <> '' And Q1.IdEntrada IS NOT NUll And
                                                        Q1.IdPago In (Select Q3.IdPago From faFacturasPagosProductos As Q3 Where Q3.id_empresa = Q1.id_empresa)
                                                        Order By Q1.NoFactura, Q1.Fecha", Fis, Ffs, IdEmpresa), "Facturas")
            If dsm.Tables("Facturas").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("Select  Q1.IdPago,
                                                                    Q1.IdFactura,
                                                                    Q1.Moneda,
                                                                    Q1.Id,
                                                                    Q2.Descripcion,
                                                                    Q1.Cantidad,
                                                                    Q1.[Descuento Porcentaje],
                                                                    IIF(Q1.Moneda = 'Cordobas',Q1.Costo,Q1.[Costo USD]) As Costo,
                                                                    IIF(Q1.Moneda = 'Cordobas',Q1.[Descuento Valor],Q1.[Descuento Valor USD]) As Descuento,
                                                                    IIF(Q1.Moneda = 'Cordobas',Q1.[Sub Total],Q1.[Sub Total USD]) As [Sub Total],
                                                                    IIF(Q1.Moneda = 'Cordobas',Q1.IVA,Q1.[IVA USD]) As IVA,
                                                                    IIF(Q1.Moneda = 'Cordobas',Q1.[Total Devolucion],Q1.[Total Devolucion USD]) As [Total Devolucion],
                                                                    Q1.[TC],
                                                                    Q1.[TCP]
                                                            From faFacturasPagosProductos As Q1 
                                                            Inner Join ciCatalogoEP As Q2 On 
                                                                Q2.IdEquipoProducto = Q1.Id And 
                                                                Q2.id_empresa = Q1.id_empresa 
                                                            Where Q1.id_empresa = {0};", IdEmpresa), "FacturasDetalle")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("Facturas").Columns("IdFactura"), dsm.Tables("FacturasDetalle").Columns("IdFactura"), False)
                gcSalidas.DataSource = dsm.Tables("Facturas")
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

    Private Sub xffaAprobarRevertirNCP_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarAP()
        Habilitar(True)
        ActualizarAP()
        ActualizarAPSalidas()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Cargar Datos"
                    ActualizarAP()
                    ModuloAccesado = 6
                    CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)
                Case "Aprobar"
                    If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    If (gvRegistros.GetFocusedRowCellValue("IdFactura") <> "0" And
                        gvRegistros.GetFocusedRowCellValue("IdFactura") <> vbNullString) Then

                        If MsgBox("A continuación se va a generar una entrada en bodega, se hará recalculo del costo promedio para los productos afectados, ¿está seguro de continuar?", vbYesNo, "Elija su opción") = vbYes Then
                            objnFG.EjecutarComando(String.Format("
                                                Declare @IdEntrada      Varchar(50);                     
                                                Execute spGrabarNCDPEntrada {0},{1},@IdEntrada OUTPUT,'{2}';",
                                                             IdEmpresa,
                                                             gvRegistros.GetFocusedRowCellValue("IdPago"),
                                                             Usuario))
                            MsgBox("La Aprobación se realizó Exitosamente", MsgBoxStyle.OkOnly, "Advertencia")
                            ActualizarAP()
                            ActualizarAPSalidas()
                        Else
                            Exit Sub
                        End If
                    Else
                        MsgBox("No es posible Anular esta Factura ya que aún se encuentra Pagada, Anulada o Contabilizada, por favor verifique e inténtelo nuevamente", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                    End If
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotonesC_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotonesC.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Cargar Datos"
                    ActualizarAPSalidas()
                    ModuloAccesado = 6
                    CargarFechas(ModuloAccesado, deFIS.EditValue, deFFS.EditValue, True)
                Case "Reactivar"
                    If MesCerrado(Year(gvSalidas.GetFocusedRowCellValue("Fecha")), Month(gvSalidas.GetFocusedRowCellValue("Fecha"))) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    If (gvSalidas.GetFocusedRowCellValue("IdFactura") <> "0" And
                        gvSalidas.GetFocusedRowCellValue("IdFactura") <> vbNullString) Then

                        If MsgBox("Desaprobar la Devolución de Productos implica descontabilizar la entrada, desaplicarla, borrarla y luego recalcular el costo promedio para los productos antes utilizados, ¿está seguro?", vbYesNo, "Elija su opción por favor") = vbYes Then
                            objnFG.EjecutarComando(String.Format("EXECUTE spDesaprobarNCDPEntrada {0},{1},'{2}','{3}';",
                                                         IdEmpresa,
                                                         gvSalidas.GetFocusedRowCellValue("IdPago"),
                                                         gvSalidas.GetFocusedRowCellValue("IdEntrada"),
                                                         Usuario))
                            MsgBox("La Desaprovación se realizó Exitosamente", MsgBoxStyle.OkOnly, "Advertencia")
                        End If
                        ActualizarAP()
                        ActualizarAPSalidas()
                    Else
                        MsgBox("No es posible Desaprobar esta devolución de productos ya que el número de factura no es correcto, por favor verifique e inténtelo nuevamente", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                    End If
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class
