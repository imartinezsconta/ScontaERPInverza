Imports DevExpress.Utils
Imports DevExpress.XtraEditors
Imports Entidades
Imports Negocio

Public Class xfProduccionDiaria
    Dim objnFG As New nFuncionesGenerales
    Dim objePD As New E_ColaboradorControlHoras
    Dim objnPD As New N_ColaboradorCH

    Private Sub CargarAP()
        deFI.EditValue = String.Format("01/{0}/{1}", Format(Month(Now), "00"), Format(Year(Now), "0000"))
        deFF.EditValue = String.Format("{0}/{1}/{2}", Format(Microsoft.VisualBasic.Day(Now), "00"), Format(Month(Now), "00"), Format(Year(Now), "0000"))
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcControles.Enabled = Not Opc
        sbCrear.Enabled = Opc
        sbCancelar.Enabled = Not Opc
        sbImprimir.Enabled = Opc
        sbGuardar.Enabled = Not Opc
        sbSalir.Enabled = Opc
        'If Rol = "Jefe Capital Humano" Then
        '    sbEliminar.Enabled = Opc
        'Else
        '    sbEliminar.Enabled = False
        'End If
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet
        Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
        Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

        Try
            gcDatos.DataSource = Nothing
            gvDatos.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Select IdEmpleado,Fecha,IdProyecto,SalarioxDia,SalarioxHora,Dias,(SalarioxDia * Dias) As TotalxDia,Aprobado,[Total Horas Extras]," &
                                                       "Pagado From [dh Colaborador Control Horas] Where Fecha >= '{0}' And Fecha <= '{1}'", Fi, Ff), "ProduccionDiaria")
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

    Private Sub xfProduccionDiaria_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarAP()
        ActualizarAP()
        CargarAuxiliares()
        Habilitar(True)
        Limpiar()
    End Sub

    Private Sub sbActualizar_Click(sender As Object, e As EventArgs) Handles sbActualizar.Click
        ActualizarAP()
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas("Select IdProyecto,Descripcion,Supervisor,Ubicacion From Proyectos", "Proyectos")
        gluevProyectos.Columns.Clear()
        glueProyectos.Properties.DataSource = Nothing
        glueProyectos.Properties.DataSource = ds.Tables(0)
        glueProyectos.Properties.ValueMember = "IdProyecto"
        glueProyectos.Properties.DisplayMember = "Descripcion"
        'glueProyectos.Properties.PopupFormSize = New Size(600, 200)
        gluevProyectos.OptionsView.ColumnAutoWidth = False
        gluevProyectos.BestFitColumns()
        glueProyectos.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas("Select IdEmpleado,[Nombre Completo],[No Cuenta],[No Cedula],[No INSS],Case When [Tipo Empleado] = 0 Then 'Administrativo' Else 'Producción' End As Clasificacion,Case When [Horas Extras] = 0 Then 'No' Else 'Si' End As [Horas Extras] From [dh Colaborador] Where ([Estado Empleado] = 1 Or [Estado Empleado] = 2) And ([Tipo Empleado] = 1 Or [Horas Extras] = 1)", "Colaboradores")
        gluevEmpleado.Columns.Clear()
        glueEmpleado.Properties.DataSource = Nothing
        glueEmpleado.Properties.DataSource = ds.Tables(0)
        glueEmpleado.Properties.ValueMember = "IdEmpleado"
        glueEmpleado.Properties.DisplayMember = "Nombre Completo"
        'glueEmpleado.Properties.PopupFormSize = New Size(800, 300)
        gluevEmpleado.OptionsView.ColumnAutoWidth = False
        gluevEmpleado.BestFitColumns()
        glueEmpleado.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup

    End Sub

    Private Sub Limpiar()
        deFecha.EditValue = Now
        tDias.Text = String.Empty
        tHE.Text = String.Empty
        tReferencia.Text = String.Empty
        meObservaciones.Text = String.Empty
    End Sub

    Private Sub sbCrear_Click(sender As Object, e As EventArgs) Handles sbCrear.Click
        Limpiar()
        Habilitar(False)
        glueEmpleado.Focus()
    End Sub

    Private Sub sbCancelar_Click(sender As Object, e As EventArgs) Handles sbCancelar.Click
        Limpiar()
        Habilitar(True)
    End Sub

    Private Sub CargarObjeto()
        objePD.IdEmpleado = glueEmpleado.EditValue
        objePD.Fecha = deFecha.EditValue
        objePD.IdProyecto = glueProyectos.EditValue
        objePD.SalarioxDia = 0
        objePD.SalarioxHora = 0
        objePD.Dias = IIf(tDias.Text = String.Empty, 0, Val(tDias.Text))
        objePD.TotalHorasExt = IIf(tHE.Text = String.Empty, 0, Val(tHE.Text))
        objePD.Observaciones = meObservaciones.Text
        objePD.Pagado = False
        objePD.Uc = Usuario
        objePD.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If glueEmpleado.EditValue = -1 Then
            MsgBox("Debe elegir al Colaborador al que se la registrará el familiar", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            Validar = False
            glueEmpleado.Focus()
        ElseIf glueProyectos.EditValue = -1 Then
            MsgBox("Debe elegir el proyecto donde se registra la producción del colaborador", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            Validar = False
            glueProyectos.Focus()
        ElseIf (tDias.Text = String.Empty Or Val(tDias.Text) <= 0) And (tHE.Text = String.Empty Or Val(tHE.Text) <= 0) Then
            MsgBox("Se de registrar un valor diferente de vacío o mayor que cero en alguno de los campos de Días o Horas Extras, ambos en cero o vacíos no es correcto", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            Validar = False
            tDias.Focus()
        ElseIf tReferencia.Text = String.Empty Then
            MsgBox("Debe registrar la referencia de este registro, es decir, el soporte de esta información", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            Validar = False
            tReferencia.Focus()
        End If
    End Function

    Private Sub sbGuardar_Click(sender As Object, e As EventArgs) Handles sbGuardar.Click
        If Validar() Then
            CargarObjeto()
            objnPD.abColaboradorCHoras(objePD)
            Limpiar()
            Habilitar(True)
            ActualizarAP()
        End If
    End Sub

    Private Sub gvDatos_DoubleClick(sender As Object, e As EventArgs) Handles gvDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        glueEmpleado.EditValue = gvDatos.GetFocusedRowCellValue("IdEmpleado")
        glueProyectos.EditValue = gvDatos.GetFocusedRowCellValue("IdProyecto")
        deFecha.EditValue = gvDatos.GetFocusedRowCellValue("Fecha")
        tDias.Text = gvDatos.GetFocusedRowCellValue("Dias")
        tHE.Text = gvDatos.GetFocusedRowCellValue("Total Horas Extras")
        tReferencia.Text = gvDatos.GetFocusedRowCellValue("Referencia")
        meObservaciones.Text = gvDatos.GetFocusedRowCellValue("Observaciones")
        glueEmpleado.Enabled = False
        glueProyectos.Enabled = False
    End Sub

    Private Sub glueEmpleado_EditValueChanged(sender As Object, e As EventArgs) Handles glueEmpleado.EditValueChanged
        If gluevEmpleado.GetFocusedRowCellValue("Clasificacion") = "Administrativo" Then
            tDias.Enabled = False
            tDias.Text = 0
        Else
            tDias.Enabled = True
            tDias.Text = String.Empty
        End If
        If gluevEmpleado.GetFocusedRowCellValue("Horas Extras") = "Si" Then
            tHE.Enabled = True
            tHE.Text = String.Empty
        Else
            tHE.Enabled = False
            tHE.Text = 0
        End If
    End Sub

    Private Sub sbEliminar_Click(sender As Object, e As EventArgs) Handles sbEliminar.Click
        Dim Fecha As String = String.Format("{0}/{1}/", Format(Year(gvDatos.GetFocusedRowCellValue("Fecha")), "0000"), Format(Month(gvDatos.GetFocusedRowCellValue("Fecha")), "00")) & Format(Microsoft.VisualBasic.Day(gvDatos.GetFocusedRowCellValue("Fecha")), "00")
        Try
            objnPD.dProduccionDiaria(gvDatos.GetFocusedRowCellValue("IdEmpleado"), Fecha, gvDatos.GetFocusedRowCellValue("IdProyecto"))
            Habilitar(True)
            Limpiar()
            CargarAP()
            ActualizarAP()
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
        End Try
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