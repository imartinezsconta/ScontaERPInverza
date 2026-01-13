Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.Utils
Imports Entidades
Imports Negocio
Imports DevExpress.XtraEditors

Public Class xfRevertirAsientos
    Dim objnFG As New nFuncionesGenerales
    Dim objeACM As New e_cAsientoMaestro
    Dim objnAC As New nAsientos

    Dim Fi As String
    Dim Ff As String

    Private Sub CargarAP()
        ModuloAccesado = 1
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        'sbCrear.Enabled = Opc
        sbImprimir.Enabled = Opc
        sbCancelar.Enabled = Not Opc
        sbSalir.Enabled = Opc
        'gcConsulta.Enabled = Opc
        gcRegistros.Enabled = Opc
        gcControles.Enabled = Not Opc
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet
        Dim dsd As New DataSet

        Fi = Format(Year(deFI.EditValue), "0000") & "/" & Format(Month(deFI.EditValue), "00") & "/" & Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00")
        Ff = Format(Year(deFF.EditValue), "0000") & "/" & Format(Month(deFF.EditValue), "00") & "/" & Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00")

        ModuloAccesado = 1
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)

        Try
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Select Q1.id_empresa,Q1.IdAsiento,Q1.Fecha,Q1.Descripcion,Q1.TipoAsiento,Q2.Descripcion As [Nombre Asiento], " &
                                                       "Q1.TipoDocumento,Q3.Descripcion As [Nombre Documento],Q1.TasaCambio,Q1.Aplicado,Q1.Declarado,Q1.Revertido " &
                                                       "From cAsientoMaestro As Q1 Inner Join cTipoAsiento As Q2 On Q1.TipoAsiento = Q2.TipoAsiento And Q1.id_empresa = Q2.id_empresa " &
                                                       "Inner Join cDocumentos As Q3 On Q1.TipoDocumento = Q3.TipoDocumento And Q1.id_empresa = Q3.id_empresa " &
                                                       "Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And q1.id_empresa = {2}", Fi, Ff, IdEmpresa), "AsientoMaestro")
            If dsm.Tables("AsientoMaestro").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, "Select id_empresa,IdAsiento,Cuenta,Documento,DebeCOR,HaberCOR,DebeUSD,HaberUSD From cAsientoDetalle Where id_empresa = " & IdEmpresa, "AsientoDetalle")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("AsientoMaestro").Columns("IdAsiento"), dsm.Tables("AsientoDetalle").Columns("IdAsiento"), False)
                gcRegistros.DataSource = dsm.Tables("AsientoMaestro")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvDetalle.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
                gvDetalle.BestFitColumns()
                gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = XtraGrid.Views.Grid.DetailExpandButtonMode.CheckAllDetails
            Else
                MsgBox("No hay Asientos Contables para el período marcado", vbOKOnly, "Advertencia")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfRevertirAsientos_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        CargarAP()
        ActualizarAP()
        Habilitar(True)
        tEmpresa.Text = IdEmpresa
    End Sub

    Private Sub sbActualizar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles sbActualizar.Click
        ActualizarAP()
    End Sub

    Private Sub sbSalir_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select TipoAsiento,Descripcion,Activo From cTipoAsiento Where Activo = 1 And id_empresa = {0}", IdEmpresa), "TipoAsiento")
        gluevTipoAsiento.Columns.Clear()
        glueTipoAsiento.Properties.DataSource = ds.Tables(0)
        glueTipoAsiento.Properties.ValueMember = "TipoAsiento"
        glueTipoAsiento.Properties.DisplayMember = "Descripcion"
        gluevTipoAsiento.OptionsView.ColumnAutoWidth = False
        gluevTipoAsiento.BestFitColumns()
        glueTipoAsiento.Properties.BestFitMode = BestFitMode.BestFit

        ds = objnFG.Consultas(String.Format("Select TipoDocumento,Descripcion,Activo From cDocumentos Where Activo = 1 And id_empresa = {0}", IdEmpresa), "Documentos")
        gluevDocumento.Columns.Clear()
        glueDocumento.Properties.DataSource = ds.Tables(0)
        glueDocumento.Properties.ValueMember = "TipoDocumento"
        glueDocumento.Properties.DisplayMember = "Descripcion"
        gluevDocumento.OptionsView.ColumnAutoWidth = False
        gluevDocumento.BestFitColumns()
        glueDocumento.Properties.BestFitMode = BestFitMode.BestFit
    End Sub

    Private Sub Limpiar()
        tIdAsiento.Text = String.Empty
        deFecha.EditValue = Now
        tDescripcion.Text = String.Empty
        glueTipoAsiento.EditValue = -1
        glueTipoAsiento.Text = String.Empty
        glueDocumento.EditValue = -1
        glueDocumento.Text = String.Empty
        tAsientoOriginal.Text = String.Empty
        tTC.Text = String.Empty
    End Sub

    Private Sub sbFinalizar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles sbFinalizar.Click
        Guardar()
        Habilitar(True)
        Limpiar()
        CargarAP()
        ActualizarAP()
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If Me.tDescripcion.Text = vbNullString Then
            MsgBox("La Descripción del Asiento Contable es un campo obligatorio, por favor ingresar información válida", vbOKOnly, "Advertencia")
            Validar = False
            Me.tDescripcion.Focus()
        ElseIf glueTipoAsiento.EditValue = -1 Then
            MsgBox("Debe seleccionar el tipo de asiento contable", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueTipoAsiento.Focus()
        ElseIf glueDocumento.EditValue = -1 Then
            MsgBox("Debe seleccionar el tipo de documento del asiento contable", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueDocumento.Focus()
        ElseIf Val(tTC.Text) = 0 Or tTC.Text = vbNullString Then
            MsgBox("La tasa de cambio para la fecha actual debe ser mayor que cero", vbOKOnly, "Advertencia")
            Validar = False
            Me.tTC.Focus()
        ElseIf tAsientoOriginal.Text = vbNullString Then
            MsgBox("El Asiento Original o el que será revertido no puede ser vacío", vbOKOnly, "Advertencia")
            Validar = False
            Me.tAsientoOriginal.Focus()
        ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
            Validar = False
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            deFecha.Focus()
        End If
    End Function

    Private Sub gcRegistros_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles gcRegistros.DoubleClick
        If gvRegistros.GetFocusedRowCellValue("Revertido") = True Or gvRegistros.GetFocusedRowCellValue("Aplicado") = True Or gvRegistros.GetFocusedRowCellValue("Declarado") = True Then
            acMensajes.Show(Me, "Nuevo Mensaje", "Este Asiento no puede ser modificado porque puede estar Revertido, Aplicado o Declarado")
            Exit Sub
        End If
        Habilitar(False)
        Limpiar()
        CargarAuxiliares()
        deFecha.Focus()
        tEmpresa.Text = gvRegistros.GetFocusedRowCellValue("id_empresa")
        tAsientoOriginal.Text = gvRegistros.GetFocusedRowCellValue("IdAsiento")
        deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
        tDescripcion.Text = "Reversión automática del Asiento Contable: " & gvRegistros.GetFocusedRowCellValue("IdAsiento") & ", Efectuado el: '" & Convert.ToString(Now) & "'"
        glueTipoAsiento.EditValue = Val(gvRegistros.GetFocusedRowCellValue("TipoAsiento"))
        glueDocumento.EditValue = Val(gvRegistros.GetFocusedRowCellValue("TipoDocumento"))
        tTC.Text = Val(gvRegistros.GetFocusedRowCellValue("TasaCambio"))
        deFecha.Enabled = False
    End Sub

    Private Sub Guardar()
        Try
            If Validar() Then
                objeACM.IdEmpresa = IdEmpresa
                objeACM.IdAsiento = IIf(tIdAsiento.Text = vbNullString, "", tIdAsiento.Text)
                objeACM.Fecha = Format(Year(deFecha.EditValue), "0000") & "/" & Format(Month(deFecha.EditValue), "00") & "/" & Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00")
                objeACM.Descripcion = tDescripcion.Text
                objeACM.TipoAsiento = glueTipoAsiento.EditValue
                objeACM.TipoDocumento = glueDocumento.EditValue
                objeACM.TasaCambio = Val(tTC.Text)
                objeACM.Revertido = True
                objeACM.AsientoReversion = tAsientoOriginal.Text
                objeACM.Uc = Usuario
                objeACM.Um = Usuario
                objnAC.acRevertirAsientos(objeACM)
                tIdAsiento.Text = objeACM.IdAsiento
                MsgBox("Operación Realizada con éxito", vbOKOnly, "Felicidades")
            End If
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
        End Try
    End Sub

    Private Sub sbCancelar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbCancelar.Click
        Habilitar(True)
        Limpiar()
    End Sub

    Private Sub sbImprimir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles sbImprimir.Click
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
        Dim Informe As New xrAsientos With {
            .DataSource = Nothing
        }

        Fi = Format(Year(deFI.EditValue), "0000") & "/" & Format(Month(deFI.EditValue), "00") & "/" & Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00")
        Ff = Format(Year(deFF.EditValue), "0000") & "/" & Format(Month(deFF.EditValue), "00") & "/" & Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00")


        If gvRegistros.GetFocusedRowCellValue("IdAsiento") = Nothing Then
            Informe.DataSource = objnAC.ImprimirAsientos(IdEmpresa, "", Fi, Ff)
        Else
            Informe.DataSource = objnAC.ImprimirAsientos(IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdAsiento"), Fi, Ff)
        End If

        If Informe.RowCount > 0 Then
            Dim Reporte As New xfReportes
            Informe.Margins = Margenes
            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
            Informe.xrTitulo.Text = "Impresión de Asientos Contables"
            Informe.CreateDocument()
            Reporte.WindowState = FormWindowState.Maximized
            DialogodeEspera.Close()
            Reporte.Show(Me)
        Else
            DialogodeEspera.Close()
            acMensajes.Show(Me, "Nuevo Mensaje", "No hay datos que imprimir")
        End If
    End Sub

    Private Sub glueDocumento_Popup(sender As Object, e As EventArgs) Handles glueDocumento.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueTipoAsiento_Popup(sender As Object, e As EventArgs) Handles glueTipoAsiento.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class