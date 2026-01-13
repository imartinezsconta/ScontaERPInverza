Imports System.IO
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports Negocio

Partial Public Class xfbcAnticipoProveedores

    Dim objnFG As New nFuncionesGenerales
    Dim objnBancos As New nDocumentosBancos
    Dim Fi As String
    Dim Ff As String

    Private Sub CargarAP()
        ModuloAccesado = 3
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet
        Try
            Fi = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
            Ff = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()

            objnFG.ConsultaEspecial(dsm, String.Format("
                Select	Q1.IdDocumento, 
		                Q1.NoCuenta, 
		                Q1.Fecha, 
		                Q1.Banco, 
		                Q1.NoDocumento, 
		                Q1.IdProveedor, 
		                Q2.[Razon Social], 
		                Q1.Beneficiario, 
		                Q1.Concepto,
                        Q1.[MontoC$] As [Monto Original C$],
		                (Q1.[MontoC$] - (
			                SELECT COALESCE(SUM(fcp.[Valor Cordobas]),0) 
		                    FROM faComprasPagos AS fcp WHERE fcp.id_empresa = Q1.id_empresa
			                And fcp.IdProveedor = Q1.IdProveedor And 
			                fcp.[Tipo Pago] = 'Aplicación de Anticipo' AND 
			                fcp.IdDocumentoBanco = Q1.IdDocumento AND 
			                fcp.Fecha <= '{1}')
		                ) 
		                As [MontoC$],
                        Q1.[MontoU$] As [Monto Original U$],
		                (Q1.[MontoU$] - (
			                SELECT COALESCE(SUM(fcp.[Valor Dolares]),0) 
			                FROM faComprasPagos AS fcp WHERE fcp.id_empresa = Q1.id_empresa
			                And fcp.IdProveedor = Q1.IdProveedor And 
			                fcp.[Tipo Pago] = 'Aplicación de Anticipo' AND 
			                fcp.IdDocumentoBanco = Q1.IdDocumento AND 
			                fcp.Fecha <= '{1}')
		                ) 
		                As [MontoU$],
		                Q1.TC, 
		                Q1.TCParalelo, 
		                Q1.Contabilizado, 
		                Q1.Moneda 
                From bcDocumentos As Q1
                Inner Join ciProveedoresClasificacion As Q3 On 
	                Q1.id_empresa = Q3.id_empresa And 
	                Q1.IdProveedor = Q3.TipoProveedor
                Inner Join ciProveedores As Q2 On 
	                Q3.IdProveedor = Q2.IdProveedor And 
	                Q3.id_empresa = Q2.id_empresa
                Where Q1.id_empresa = {0} And 
                Q1.IdTipoDocumento In (8, 10) And
                Q1.[MontoC$] > (
	                SELECT COALESCE(SUM(fcp.[Valor Cordobas]),0) 
                    FROM faComprasPagos AS fcp WHERE fcp.id_empresa = Q1.id_empresa
	                And fcp.IdProveedor = Q1.IdProveedor And 
	                fcp.[Tipo Pago] = 'Aplicación de Anticipo' AND 
	                fcp.IdDocumentoBanco = Q1.IdDocumento AND 
	                fcp.Fecha <= '{1}'
                )
                AND Q1.[MontoU$] > (
	                SELECT COALESCE(SUM(fcp.[Valor Dolares]),0) 
                    FROM faComprasPagos AS fcp
	                WHERE fcp.id_empresa = Q1.id_empresa And fcp.IdProveedor = Q1.IdProveedor
	                And fcp.[Tipo Pago] = 'Aplicación de Anticipo' AND fcp.IdDocumentoBanco = Q1.IdDocumento AND 
	                fcp.Fecha <= '{1}'
                )
                And Q1.Contabilizado = 1 And Q1.Anulado = 0 AND Q1.Fecha <= '{1}'; 

                /*Select	Q1.IdDocumento, 
		                                                        Q1.NoCuenta, 
		                                                        Q1.Fecha, 
		                                                        Q1.Banco, 
		                                                        Q1.NoDocumento, 
		                                                        Q1.IdProveedor, 
		                                                        Q2.[Razon Social], 
		                                                        Q1.Beneficiario, 
		                                                        Q1.Concepto,
                                                                Q1.[MontoC$] As [Monto Original C$],
		                                                        (Q1.[MontoC$] - (SELECT COALESCE(SUM(fcp.[Valor Cordobas]),0) 
		                                                                         FROM faComprasPagos AS fcp WHERE fcp.id_empresa = Q1.id_empresa
						                                                         And fcp.IdProveedor = Q1.IdProveedor And 
						                                                         fcp.[Tipo Pago] = 'Aplicación de Anticipo' AND 
						                                                         fcp.IdDocumentoBanco = Q1.IdDocumento)) 
		                                                        As [MontoC$],
                                                                Q1.[MontoU$] As [Monto Original U$],
		                                                        (Q1.[MontoU$] - (SELECT COALESCE(SUM(fcp.[Valor Dolares]),0) 
		                                                                         FROM faComprasPagos AS fcp WHERE fcp.id_empresa = Q1.id_empresa
						                                                        And fcp.IdProveedor = Q1.IdProveedor And 
						                                                        fcp.[Tipo Pago] = 'Aplicación de Anticipo' AND 
						                                                        fcp.IdDocumentoBanco = Q1.IdDocumento)) 
		                                                        As [MontoU$],
		                                                        Q1.TC, 
		                                                        Q1.TCParalelo, 
		                                                        Q1.Contabilizado, 
		                                                        Q1.Moneda 
                                                        From bcDocumentos As Q1
                                                        Inner Join ciProveedoresClasificacion As Q3 On 
	                                                        Q1.id_empresa = Q3.id_empresa And 
	                                                        Q1.IdProveedor = Q3.TipoProveedor
                                                        Inner Join ciProveedores As Q2 On 
	                                                        Q3.IdProveedor = Q2.IdProveedor And 
	                                                        Q3.id_empresa = Q2.id_empresa
                                                        Where Q1.id_empresa = {0} And 
                                                        Q1.IdTipoDocumento In (8, 10) And
                                                        Q1.[MontoC$] > (SELECT COALESCE(SUM(fcp.[Valor Cordobas]),0) 
                                                                        FROM faComprasPagos AS fcp WHERE fcp.id_empresa = {0}
				                                                        And fcp.IdProveedor = Q1.IdProveedor And 
				                                                        fcp.[Tipo Pago] = 'Aplicación de Anticipo' AND 
				                                                        fcp.IdDocumentoBanco = Q1.IdDocumento)
                                                        AND Q1.[MontoU$] > (SELECT COALESCE(SUM(fcp.[Valor Dolares]),0) 
                                                                            FROM faComprasPagos AS fcp
					                                                        WHERE fcp.id_empresa = Q1.id_empresa And fcp.IdProveedor = Q1.IdProveedor
					                                                        And fcp.[Tipo Pago] = 'Aplicación de Anticipo' AND fcp.IdDocumentoBanco = Q1.IdDocumento)
                                                        And Q1.Contabilizado = 1 And Q1.Anulado = 0;*/ ",
            IdEmpresa, Format(deFF.EditValue, "yyyy/MM/dd")), "Maestro")
            If dsm.Tables("Maestro").Rows.Count > 0 Then
                gcRegistros.DataSource = dsm.Tables("Maestro")

                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("MontoC$").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "MontoC$", "Total: {0:n4}")
                gvRegistros.Columns.Item("MontoU$").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "MontoU$", "Total: {0:n4}")

                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvDetalle.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
                gvDetalle.BestFitColumns()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Actualizar"
                    ActualizarAP()
                    ModuloAccesado = 3
                    CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)
                Case "Regresar"
                    Close()
                Case "Imprimir"
                    Try
                        Dim dl As New DataSet
                        Dim Informe As New xrbcListadoAnticipoProveedores

                        dl = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                        Informe.DataSource = Nothing
                        Informe.DataSource = gvRegistros.DataSource

                        If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                            Informe.xpLogo.Image = Nothing
                        Else
                            Dim Img() As Byte = Nothing
                            Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
                            Try
                                Dim ms As New MemoryStream(Img)
                                Informe.xpLogo.Sizing = PictureSizeMode.Stretch
                                Informe.xpLogo.Image = Image.FromStream(ms)
                            Catch ex As Exception
                                MsgBox(ex.Message)
                            End Try
                        End If

                        If Informe.RowCount > 0 Then
                            Dim Reporte As New xfReportes

                            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                            'Informe.Margins = Margenes
                            Informe.FilterString = gvRegistros.ActiveFilterString
                            'MsgBox(gvRegistros.SortInfo)
                            Informe.xlRS.Text = RazonSocial
                            Informe.xlPeriodo.Text = String.Format("Período del: " & Fi.ToString & " Al: " & Ff.ToString)
                            Informe.CreateDocument()
                            Reporte.WindowState = FormWindowState.Maximized
                            Reporte.ShowDialog()
                        Else
                            MsgBox("No hay Datos para Imprimir, por favor verifique", vbOKOnly, "Información")
                        End If
                        'End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfbcAnticipoProveedores_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarAP()
        ActualizarAP()
    End Sub

    Private Function LlenarDatos() As DataSet
        Dim ds As New DataSet
        objnFG.ConsultaEspecial(ds, String.Format("Select  Q1.IdDocumento,
                                                        Q1.IdBanco,
                                                        Q1.IdCuenta,
                                                        Q1.Banco,
                                                        Q1.NoCuenta,
                                                        Q1.NoDocumento,
                                                        Q1.IdTipoDocumento,
                                                        Q1.Beneficiario,
                                                        Q1.Fecha,
                                                        Q1.Concepto,
                                                        Case When Q1.Moneda = 'Cordobas'
                                                            Then Q1.MontoC$
                                                            Else 0
                                                        End As MontoC$,
                                                        Case When Q1.Moneda = 'Cordobas'
                                                            Then 0
                                                            Else Q1.MontoU$
                                                        End As MontoU$,
                                                        Q1.MontoLetras, 
                                                        Q1.TC as TipodeCambio,
                                                        Q1.Contabilizado,
                                                        Q1.AsientoContable,
                                                        Q1.Conciliado,
                                                        Q1.FechaConciliacion,
                                                        Q1.Transaccion As Ingresos,
                                                        Q1.Anulado,
                                                        Q1.Moneda, 
                                                        Q1.uc as UsuarioCreador,
                                                        Q1.um as UsuarioModificador, 
                                                        Q1.fc as FechaCreacion,
                                                        Q1.fm as FechaModificacion 
                                                From bcDocumentos As Q1
                                                Inner Join bcTipoDocumento As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdTipoDocumento = Q2.IdTipoDocumento
                                                Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.id_empresa = {2}
                                                And Q2.Ingreso = 0 And Q1.IdTipoDocumento IN (1000)", Fi, Ff, IdEmpresa), "Maestro")
        Dim rowHandle As Integer
        Dim gridRow As DataRow
        For i As Integer = 0 To gvRegistros.RowCount - 1
            rowHandle = gvRegistros.GetVisibleRowHandle(i)
            If (Not gvRegistros.IsGroupRow(rowHandle)) Then
                gridRow = gvRegistros.GetDataRow(rowHandle)
                ds.Tables(0).Rows.Add(gridRow.ItemArray)
            End If
        Next i
        Return ds
    End Function
End Class
