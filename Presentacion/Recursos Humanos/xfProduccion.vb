Imports DevExpress.Utils
Imports DevExpress.XtraEditors
Imports Entidades
Imports Negocio

Public Class xfProduccion
    Dim objnFG As New nFuncionesGenerales
    Dim objePD As New E_ColaboradorControlHoras
    Dim objnPD As New N_ColaboradorCH

    Private Sub CargarAP()
        deFI.EditValue = String.Format("01/{0}/{1}", Format(Month(Now), "00"), Format(Year(Now), "0000"))
        deFF.EditValue = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(Now), "00"), Format(Month(Now), "00"), Format(Year(Now), "0000"))
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet
        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

        Try
            'dsm = Nothing
            gvDatos.Columns.Clear()
            If glueEmpleado.EditValue = -1 Or glueEmpleado.EditValue = Nothing Then
                objnFG.ConsultaEspecial(dsm, String.Format("Select Q1.IdEmpleado,Q2.[Nombre Completo],Q1.Fecha,DateName(dw,Q1.Fecha) As Dia,Q1.IdProyecto,Q1.SalarioxDia,Q1.SalarioxHora,Q1.Dias,(Q1.SalarioxDia * Q1.Dias) As TotalxDia,Q1.Aprobado,Q1.[Total Horas Extras],Q1.Pagado,Q1.Observaciones From [dh Colaborador Control Horas] As Q1 Inner Join [dh Colaborador] As Q2 On Q1.IdEmpleado = Q2.IdEmpleado Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}'", Fi, Ff), "ProduccionDiaria")
            Else
                objnFG.ConsultaEspecial(dsm, String.Format("Select Q1.IdEmpleado,Q2.[Nombre Completo],Q1.Fecha,DateName(dw,Q1.Fecha) As Dia,Q1.IdProyecto,Q1.SalarioxDia,Q1.SalarioxHora,Q1.Dias,(Q1.SalarioxDia * Q1.Dias) As TotalxDia,Q1.Aprobado,Q1.[Total Horas Extras],Q1.Pagado,Q1.Observaciones From [dh Colaborador Control Horas] As Q1 Inner Join [dh Colaborador] As Q2 On Q1.IdEmpleado = Q2.IdEmpleado Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.IdEmpleado = {2}", Fi, Ff, glueEmpleado.EditValue), "ProduccionDiaria")
            End If

            If dsm.Tables("ProduccionDiaria").Rows.Count > 0 Then
                gcDatos.DataSource = dsm.Tables(0)
                gvDatos.Columns("IdEmpleado").OptionsColumn.AllowEdit = False
                gvDatos.Columns("Fecha").OptionsColumn.AllowEdit = False
                gvDatos.Columns("IdProyecto").ColumnEdit = riglueProyectos
                gvDatos.Columns("SalarioxDia").OptionsColumn.AllowEdit = False
                gvDatos.Columns("SalarioxHora").OptionsColumn.AllowEdit = False
                gvDatos.Columns("Dias").ColumnEdit = riteDias
                gvDatos.Columns("TotalxDia").OptionsColumn.AllowEdit = False
                gvDatos.Columns("Aprobado").OptionsColumn.AllowEdit = False
                gvDatos.Columns("Total Horas Extras").ColumnEdit = riteHE
                gvDatos.Columns("Pagado").OptionsColumn.AllowEdit = False

                gvDatos.OptionsView.ColumnAutoWidth = False

                gvDatos.GroupSummary.Add()
                gvDatos.Columns.Item("TotalxDia").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "TotalxDia")

                gvDatos.BestFitColumns()
            End If
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
        End Try
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = Nothing
        ds = objnFG.Consultas("Select IdProyecto,Descripcion,Supervisor,Ubicacion From Proyectos", "Proyectos")
        rigluevProyectos.Columns.Clear()
        riglueProyectos.DataSource = ds.Tables(0)
        riglueProyectos.ValueMember = "IdProyecto"
        riglueProyectos.DisplayMember = "Descripcion"
        'riglueProyectos.PopupFormSize = New Size(600, 200)
        rigluevProyectos.OptionsView.ColumnAutoWidth = False
        rigluevProyectos.BestFitColumns()
        riglueProyectos.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup

        ds = Nothing
        ds = objnFG.Consultas("Select IdEmpleado,[Nombre Completo],[No Cuenta],[No Cedula],[No INSS],Case When [Tipo Empleado] = 0 Then 'Administrativo' Else 'Producción' End As Clasificacion,Case When [Horas Extras] = 0 Then 'No' Else 'Si' End As [Horas Extras] From [dh Colaborador] Where ([Estado Empleado] = 1 Or [Estado Empleado] = 2) And ([Tipo Empleado] = 1 Or [Horas Extras] = 1)", "Colaboradores")
        gluevEmpleado.Columns.Clear()
        glueEmpleado.Properties.DataSource = ds.Tables(0)
        glueEmpleado.Properties.ValueMember = "IdEmpleado"
        glueEmpleado.Properties.DisplayMember = "Nombre Completo"
        'glueEmpleado.Properties.PopupFormSize = New Size(800, 300)
        gluevEmpleado.OptionsView.ColumnAutoWidth = False
        gluevEmpleado.BestFitColumns()
        glueEmpleado.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
    End Sub

    Private Sub xfProduccion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarAP()
        CargarAuxiliares()
    End Sub

    Private Sub sbActualizar_Click(sender As Object, e As EventArgs) Handles sbActualizar.Click
        ActualizarAP()
    End Sub

    Private Sub CargarObjeto()
        objePD.IdEmpleado = gvDatos.GetFocusedRowCellValue("IdEmpleado")
        objePD.Fecha = gvDatos.GetFocusedRowCellValue("Fecha")
        objePD.IdProyecto = gvDatos.GetFocusedRowCellValue("IdProyecto")
        objePD.SalarioxDia = 0
        objePD.SalarioxHora = 0
        objePD.Dias = gvDatos.GetFocusedRowCellValue("Dias")
        objePD.TotalHorasExt = gvDatos.GetFocusedRowCellValue("Total Horas Extras")
        objePD.Observaciones = gvDatos.GetFocusedRowCellValue("Observaciones")
        objePD.Pagado = False
        objePD.Uc = Usuario
        objePD.Um = Usuario
    End Sub

    Private Sub gvDatos_RowUpdated(sender As Object, e As DevExpress.XtraGrid.Views.Base.RowObjectEventArgs) Handles gvDatos.RowUpdated
        CargarObjeto()
        objnPD.abColaboradorCHoras(objePD)
        ActualizarAP()
    End Sub

    Private Sub sbImprimir_Click(sender As Object, e As EventArgs) Handles sbImprimir.Click
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
        Dim Informe As New xrProduccionDiaria With {
            .DataSource = Nothing
        }
        Informe.DataSource = objnFG.Consultas("Select * From vProduccionDiaria", "ProduccionDiaria")

        If Informe.RowCount > 0 Then
            Dim Reporte As New xfReportes
            Informe.Margins = Margenes
            Informe.xrlPeriodo.Text = String.Format("Período Comprendido entre el: {0} y el: {1}", deFI.EditValue, deFF.EditValue)
            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
            Informe.CreateDocument()
            Reporte.WindowState = FormWindowState.Maximized
            DialogodeEspera.Close()
            Reporte.ShowDialog()
        Else
            DialogodeEspera.Close()
            acMensajes.Show(Me, "Nuevo Mensaje", "No hay datos que imprimir")
        End If
    End Sub

    Private Sub glueEmpleado_Popup(sender As Object, e As EventArgs) Handles glueEmpleado.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class