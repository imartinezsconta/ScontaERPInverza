Imports Negocio

Public Class xfAprobarAccionesPersonal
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
                                                                Q2.Nombres + ' ' + Q2.Apellidos As [Nombre Completo],
                                                                Q1.IdTA,
                                                                Q3.Descripcion As [Tipo Accion],
                                                                Q1.Cantidad,
                                                                Q1.Monto 
                                                        From dhAccionesPersonal As Q1
                                                        Inner Join dhColaborador As Q2 On Q1.IdEmpleado = Q2.IdEmpleado And Q2.id_empresa = Q1.id_empresa 
                                                        Inner Join dhTipoAP As Q3 On Q1.IdTA = Q3.IdTA And Q1.id_empresa = Q3.id_empresa
                                                        Where Q1.[Fecha Accion] >= '{0}' And Q1.[Fecha Accion] <= '{1}'  
                                                        And coalesce(Q1.Aplicada, 0) = 0 And coalesce(Q1.Anulada, 0) = 0 And coalesce(Aprobada,0) = 0
                                                        And Q1.id_empresa = {2}", Fi, Ff, IdEmpresa), "ProduccionDiaria")
            If dsm.Tables("ProduccionDiaria").Rows.Count > 0 Then
                gcDatos.DataSource = dsm.Tables(0)
                gvDatos.OptionsView.ColumnAutoWidth = False

                gvDatos.GroupSummary.Add()
                gvDatos.Columns.Item("Cantidad").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Cantidad")
                gvDatos.Columns.Item("Monto").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Monto")

                gvDatos.BestFitColumns()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfAprobarAccionesPersonal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        CargarAP()
        ActualizarAP()
    End Sub

    Private Sub sbConsulta_Click(sender As Object, e As EventArgs) Handles sbConsulta.Click
        ActualizarAP()
        ModuloAccesado = 2
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)
    End Sub

    Private Sub sbAplicar_Click(sender As Object, e As EventArgs) Handles sbAplicar.Click
        Dim fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        Dim ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))
        If MsgBox("Presione Si, para confirmar que se aprobaran los reportes de trabajo de la fecha mostrada o No si desea verificarlo", vbYesNo, "Advertencia") = vbYes Then
            Try
                objnFG.EjecutarComando(String.Format("Update dhAccionesPersonal Set [Aprobado Por] = '{2}', [Fecha Aprobado] = GETDATE(), Aprobada = 1 Where [Fecha Accion] Between '{0}' " &
                                                     "And '{1}'  And COALESCE(Aplicada, 0) = 0  And COALESCE(Aprobada, 0) = 0 And COALESCE(Anulada,0) = 0 And id_empresa = {2}", fi, ff, IdEmpresa))
                MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                ActualizarAP()
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub
End Class