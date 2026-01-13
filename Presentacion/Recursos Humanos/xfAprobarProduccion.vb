Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraReports
Imports DevExpress.Utils
Imports System.Reflection
Imports System.IO
Imports System.ComponentModel
Imports Entidades
Imports Negocio

Public Class xfAprobarProduccion
    Dim objnFG As New nFuncionesGenerales

    Private Sub CargarAP()
        deFI.EditValue = String.Format("01/{0}/{1}", Format(Month(Now), "00"), Format(Year(Now), "0000"))
        deFF.EditValue = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(Now), "00"), Format(Month(Now), "00"), Format(Year(Now), "0000"))
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet
        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

        Try
            gcDatos.DataSource = Nothing
            gvDatos.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Select  IdEmpleado,
                                                                Fecha,
                                                                IdProyecto,
                                                                SalarioxDia,
                                                                SalarioxHora,
                                                                Dias,
                                                                (SalarioxDia * Dias) As TotalxDia,
                                                                Aprobado,
                                                                [Total Horas Extras],
                                                                Pagado 
                                                        From [dh Colaborador Control Horas] 
                                                        Where Fecha >= '{0}' And Fecha <= '{1}' And Pagado = 0 And Aprobado = 0", Fi, Ff), "ProduccionDiaria")
            If dsm.Tables("ProduccionDiaria").Rows.Count > 0 Then
                gcDatos.DataSource = dsm.Tables(0)
                gvDatos.OptionsView.ColumnAutoWidth = False

                gvDatos.GroupSummary.Add()
                gvDatos.Columns.Item("TotalxDia").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "TotalxDia")

                gvDatos.BestFitColumns()
            End If
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
        End Try
    End Sub

    Private Sub xfAprobarProduccion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarAP()
        ActualizarAP()
    End Sub

    Private Sub sbConsulta_Click(sender As Object, e As EventArgs) Handles sbConsulta.Click
        ActualizarAP()
    End Sub

    Private Sub sbAplicar_Click(sender As Object, e As EventArgs) Handles sbAplicar.Click
        Dim fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        Dim ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))
        If MsgBox("Presione Si, para confirmar que se aprobaran los reportes de trabajo de la fecha mostrada o No si desea verificarlo", vbYesNo, "Advertencia") = vbYes Then
            Try
                objnFG.EjecutarComando(String.Format("Update [dh Colaborador Control Horas] Set Aprobado = 1 Where Fecha Between '{0}' And '{1}' And Aprobado = 0 And Pagado = 0", fi, ff))
                acMensajes.Show(Me, "Nuevo Mensaje", "Operación Realizada con Exito")
                ActualizarAP()
            Catch ex As Exception
                acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
            End Try
        End If
    End Sub
End Class