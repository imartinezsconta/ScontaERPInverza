Imports Negocio

Public Class xfDesaprobarAP
    Dim objnFG As New nFuncionesGenerales

    Private Sub CargarAP()
        ModuloAccesado = 2
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet
        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

        Try
            gcDatos.DataSource = Nothing
            gvDatos.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Select  Q1.IdAP,
                                                                Q1.[Fecha Accion],
                                                                Q1.IdEmpleado,
                                                                Q2.[Nombre Completo],
                                                                Q1.IdTA,
                                                                Q3.Descripcion As [Tipo Accion],
                                                                Q1.Cantidad,
                                                                Q1.Monto 
                                                        From dhAccionesPersonal As Q1 
                                                        Inner Join dhColaborador As Q2 On 
                                                            Q1.IdEmpleado = Q2.IdEmpleado And 
                                                            Q1.id_empresa = Q2.id_empresa 
                                                        Inner Join dhTipoAP As Q3 On 
                                                            Q1.IdTA = Q3.IdTA And 
                                                            Q1.id_empresa = Q3.id_empresa 
                                                        Where Q1.[Fecha Accion] >= '{0}' And
                                                        Q1.[Fecha Accion] <= '{1}' And Q1.Anulada = 0 And Aprobada = 1 And Q1.id_empresa = {2}", Fi, Ff, IdEmpresa), "ProduccionDiaria")
            If dsm.Tables("ProduccionDiaria").Rows.Count > 0 Then
                gcDatos.DataSource = dsm.Tables(0)
                gvDatos.OptionsView.ColumnAutoWidth = False

                gvDatos.GroupSummary.Add()
                gvDatos.Columns.Item("Cantidad").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Cantidad")
                gvDatos.Columns.Item("Monto").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Monto")

                gvDatos.BestFitColumns()
            End If
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
        End Try
    End Sub

    Private Sub xfAprobarAccionesPersonal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarAP()
        ActualizarAP()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
    End Sub

    Private Sub sbConsulta_Click(sender As Object, e As EventArgs) Handles sbConsulta.Click
        ActualizarAP()
        ModuloAccesado = 2
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)
    End Sub

    Private Sub sbAplicar_Click(sender As Object, e As EventArgs) Handles sbAplicar.Click
        Dim ds As New DataSet

        Try
            'Dim fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
            'Dim ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

            Dim RegistrosSeleccionados As Integer() = gvDatos.GetSelectedRows
            If RegistrosSeleccionados.Length > 0 Then
                Dim FilaSeleccionada As DataRow
                Dim IdAsiento As String = ""
                For Each Fila As Integer In RegistrosSeleccionados
                    FilaSeleccionada = gvDatos.GetDataRow(Fila)

                    If FilaSeleccionada.Item(0) > 0 Then
                        ds = objnFG.Consultas(String.Format("SELECT COALESCE(COUNT(*),0) AS [Planilla Aprobada] FROM dhAccionesPersonal AS dap 	                                                    INNER JOIN dhColaborador AS dc ON 		                                                    dc.id_empresa = dap.id_empresa AND 		                                                    dc.IdEmpleado = dap.IdEmpleado	                                                    WHERE dap.id_empresa = {0} AND dc.IdNomina IN                                                             (SELECT dp.IdNomina													        FROM dhPlanillas AS dp													        WHERE dp.id_empresa = dap.id_empresa AND 													        dp.IdNomina = dc.IdNomina AND (dap.[Fecha Accion] BETWEEN dp.[Fecha Inicio] AND dp.[Fecha Fin])													        AND dp.Aprobada = 1)	                                                    AND dap.IdAP = {1}", IdEmpresa, FilaSeleccionada.Item(0)), "ValidaAP")

                        If ds.Tables(0).Rows.Count > 0 Then
                            If ds.Tables(0).Rows(0).Item(0) = 0 Then
                                objnFG.EjecutarComando(String.Format("Update dhAccionesPersonal 
                                                              Set 
                                                                    [Aprobado Por] = '', 
                                                                    [Fecha Aprobado] = NULL, 
                                                                    Aprobada = 0 
                                                              Where Aprobada = 1 And Anulada = 0 And id_empresa = {0}
                                                              And IdAP = {1};", IdEmpresa, FilaSeleccionada.Item(0)))
                            End If
                        End If
                        ds = Nothing
                    End If
                Next
                ActualizarAP()
            Else
                MsgBox("No ha seleccionado ninguna Acción de Personal para Desaplicar", MsgBoxStyle.OkOnly, "Advertencia")
            End If

            'For i = 0 To gvDatos.DataRowCount - 1
            '    ds = objnFG.Consultas(String.Format("SELECT COALESCE(COUNT(*),0) AS [Planilla Aprobada] FROM dhAccionesPersonal AS dap 
            '                                         INNER JOIN dhColaborador AS dc ON 
            '                                          dc.id_empresa = dap.id_empresa AND 
            '                                          dc.IdEmpleado = dap.IdEmpleado
            '                                         WHERE dap.id_empresa = {0} AND dc.IdNomina IN 
            '                                                (SELECT dp.IdNomina
            '	        FROM dhPlanillas AS dp
            '	        WHERE dp.id_empresa = dap.id_empresa AND 
            '	        dp.IdNomina = dc.IdNomina AND (dap.[Fecha Accion] BETWEEN dp.[Fecha Inicio] AND dp.[Fecha Fin])
            '	        AND dp.Aprobada = 1)
            '                                         AND dap.IdAP = {1}", IdEmpresa, gvDatos.GetRowCellValue(i, "IdAP")), "ValidaAP")

            '    If ds.Tables(0).Rows.Count > 0 Then
            '        If ds.Tables(0).Rows(0).Item(0) = 0 Then
            '            objnFG.EjecutarComando(String.Format("Update dhAccionesPersonal 
            '                                                  Set 
            '                                                        [Aprobado Por] = '', 
            '                                                        [Fecha Aprobado] = NULL, 
            '                                                        Aprobada = 0 
            '                                                  Where [Fecha Accion] Between '{0}' And '{1}'
            '                                                  And Aprobada = 1 And Anulada = 0 And id_empresa = {2}
            '                                                  And IdAP = {3};", fi, ff, IdEmpresa, gvDatos.GetRowCellValue(i, "IdAP")))
            '        End If
            '    End If
            '    ds = Nothing
            'Next i

            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
            ActualizarAP()
            tEmpresa.Text = IdEmpresa
            tRS.Text = RazonSocial
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class