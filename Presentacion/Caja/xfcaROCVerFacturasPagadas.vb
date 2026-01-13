Imports Negocio
Imports DevExpress
Imports DevExpress.XtraBars.Docking2010

Partial Public Class xfcaROCVerFacturasPagadas
    Dim objnFG As New nFuncionesGenerales
    Public IdROC As Integer
    Public ROC As String
    Public Moneda As String


    Public Sub CargarDatos()
        Dim ds As New DataSet

        If Moneda = "C$" Then
            ds = objnFG.Consultas(String.Format("Select Q1.IdPago,
                                                        Q1.IdFactura,
                                                        Q1.NoFactura,
                                                        Q1.IdCliente,
                                                        Q2.[Razon Social],
                                                        Q1.IdRetencion,
                                                        Q1.Fecha,
                                                        Q1.[Tipo Pago],
                                                        Q1.Moneda,
                                                        Q1.IdROC,
                                                        Q1.ROC, 
                                                        Q1.[Tasa Cambio],
                                                        Q1.[Tasa Cambio Paralelo],
                                                        Q1.[Valor Cordobas],
                                                        Q1.[Valor Dolares] 
                                                From faFacturasPagos As Q1 
                                                Inner Join faClientes As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdCliente = Q2.IdCliente 
                                                INNER JOIN caROC AS cr ON cr.id_empresa = Q1.id_empresa AND cr.IdCliente = Q1.IdCliente AND cr.ROC = Q1.ROC
                                                Where Q1.id_empresa = {0} And 
                                                Q1.ROC = '{1}' /*And Q1.IdROC = {2}*/;", IdEmpresa, ROC, IdROC), "ROCFacturas")
            gvDatos.Columns.Clear()
            gcDatos.DataSource = ds.Tables(0)

            gvDatos.OptionsView.ColumnAutoWidth = False
            gvDatos.BestFitColumns()

            gvDatos.GroupSummary.Add()
            gvDatos.Columns.Item("Valor Cordobas").Summary.Add(Data.SummaryItemType.Sum, "Valor Cordobas")
            gvDatos.Columns.Item("Valor Dolares").Summary.Add(Data.SummaryItemType.Sum, "Valor Dolares")
        Else
            ds = objnFG.Consultas(String.Format("Select Q1.IdPago,
                                                        Q1.IdFactura,
                                                        Q1.NoFactura,
                                                        Q1.IdCliente,
                                                        Q2.[Razon Social],
                                                        Q1.IdRetencion,
                                                        Q1.Fecha,
                                                        Q1.[Tipo Pago],
                                                        Q1.Moneda,
                                                        Q1.IdROC,
                                                        Q1.ROC,
                                                        Q1.[Tasa Cambio],
                                                        Q1.[Tasa Cambio Paralelo],
                                                        Q1.[Valor Cordobas],
                                                        Q1.[Valor Dolares] 
                                                From faFacturasPagos As Q1 
                                                Inner Join faClientes As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdCliente = Q2.IdCliente 
                                                INNER JOIN caROC AS cr ON cr.id_empresa = Q1.id_empresa AND cr.IdCliente = Q1.IdCliente AND cr.ROC = Q1.ROC
                                                Where Q1.id_empresa = {0} And 
                                                Q1.ROC = '{1}' And
                                                Q1.IdROC = {2};",
                                                IdEmpresa, ROC, IdROC), "ROCFacturas")
            gvDatos.Columns.Clear()
            gcDatos.DataSource = ds.Tables(0)

            gvDatos.OptionsView.ColumnAutoWidth = False
            gvDatos.BestFitColumns()

            gvDatos.GroupSummary.Add()
            gvDatos.Columns.Item("Valor Cordobas").Summary.Add(Data.SummaryItemType.Sum, "Valor Cordobas")
            gvDatos.Columns.Item("Valor Dolares").Summary.Add(Data.SummaryItemType.Sum, "Valor Dolares")
        End If
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        'gcControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
    End Sub

    Private Sub xfcaROCVerFacturasPagadas_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        Habilitar(True)
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Regresar"
                    Close()
                Case "Borrar Pago"
                    Try
                        If MesCerrado(Year(gvDatos.GetFocusedRowCellValue("Fecha")), Month(gvDatos.GetFocusedRowCellValue("Fecha"))) Then
                            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                        If gvDatos.GetFocusedRowCellValue("Contabilizado") Or gvDatos.GetFocusedRowCellValue("Anulado") Then
                            MsgBox("No se puede Borrar el registro porque esta contabilizado", vbOKOnly, "Advertencia")
                            Exit Sub
                        Else
                            If MsgBox("¿Esta seguro que desea Borrar el ROC, sus soportes, formas de pago y facturas afectadas?", vbYesNo, "Empresa: " & IdEmpresa & " - " & RazonSocial) = vbYes Then
                                objnFG.EjecutarComando(String.Format("
                                                Delete From faFacturasPagos Where id_empresa = {0} And IdROC = {1} And ROC = '{2}' And IdCliente = {3};
                                                Delete From caROCSoportes Where id_empresa = {0} And IdROC = {1} And ROC = '{2}';
                                                Delete From caROCDetalleFormaPago Where id_empresa = {0} And IdROC = {1} And ROC = '{2}';
                                                Delete From caROCRetenciones Where id_empresa = {0} And IdROC = {1} And ROC = '{2}';
                                                Delete From caROC Where id_empresa = {0} And IdROC = {1} And ROC = '{2}' And IdCliente = {3};",
                                                                IdEmpresa,
                                                                gvDatos.GetFocusedRowCellValue("IdROC"),
                                                                gvDatos.GetFocusedRowCellValue("ROC"),
                                                                gvDatos.GetFocusedRowCellValue("IdCliente")))
                                MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                                CargarDatos()
                            Else
                                Exit Sub
                            End If
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class
