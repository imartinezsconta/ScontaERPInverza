Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors

Public Class xfdhColaboradorPrestamoCancelacionManual
    Dim objNegFG As New nFuncionesGenerales
    Dim objnCPCM As New ndhColaboradorPrestamoCancelacionManual
    Dim objeCPCM As New edhColaboradorPrestamoCancelacionManual
    Dim Nuevo As Boolean

    Private Sub CargarDatos()
        Dim ds As New DataSet

        Try
            ds = objNegFG.Consultas(String.Format("Select Q1.IdPagoManual,
                                                          Q1.IdPrestamo,
                                                          Q1.IdEmpleado,    
                                                          Q2.[Nombre Completo],
                                                          Q1.Fecha,
                                                          Q1.Comentarios,
                                                          Q1.[Monto Prestamo],
                                                          Q1.[Monto Cancelado Manual],
                                                          Q1.Moneda,
                                                          Q1.uc,
                                                          Q1.um,
                                                          Q1.fc,
                                                          Q1.fm
                                               From dhColaboradorPrestamoCancelacionManual As Q1
                                               Inner Join dhColaborador As Q2 ON 
                                                    Q1.id_empresa = Q2.id_empresa And 
                                                    Q1.IdEmpleado = Q2.IdEmpleado
                                               Where Q1.id_empresa = {0}", IdEmpresa), "HNA")
            gvDatos.Columns.Clear()
            gcDatos.DataSource = ds.Tables(0)
            gvDatos.BestFitColumns()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        lcgControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = Not opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        teIdPM.EditValue = 0
        gluePrestamos.EditValue = -1
        teIdPrestamo.Text = "0"
        teIdC.Text = "0"
        teColaborador.Text = String.Empty
        teComentarios.Text = String.Empty
        teMP.EditValue = 0.00
        teMPC.EditValue = 0.00
        teMoneda.Text = String.Empty
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        Try
            ds = objNegFG.Consultas(String.Format("Select   Q1.IdPrestamo,
                                                            Q1.IdDeduccion,
                                                            Q1.IdEmpleado,
                                                            Q2.[Nombre Completo],
                                                            Q3.Descripcion As [Tipo Prestamo],
                                                            Q1.[Fecha Prestamo],
                                                            Q1.[Monto Prestamo],
                                                            Q1.Cuotas,
                                                            (Select COALESCE(SUM(Q4.[Monto Cuota]),0) - COALESCE(SUM(Q4.[Monto Pagado]),0) 
                                                             From dhColaboradorPrestamoPagos As Q4 Where Q4.id_empresa = Q1.id_empresa
                                                             And Q4.IdPrestamo = Q1.IdPrestamo And Q4.IdEmpleado = Q1.IdEmpleado
                                                             /*And Q4.[Monto Pagado] < Q4.[Monto Cuota]*/) As [Saldo Prestamo],
                                                            Q1.Moneda
                                                   From dhColaboradorPrestamo As Q1
                                                   Inner Join dhColaborador As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdEmpleado = Q2.IdEmpleado
                                                   Inner Join dhTiposPrestamo As Q3 On Q1.id_empresa = Q3.id_empresa And Q1.IdTipoPrestamo = Q3.IdTipoPrestamo
                                                   Where Q1.id_empresa = {0} And Q1.Pagado = 0", IdEmpresa), "Departamento")
            gluevPrestamos.Columns.Clear()
            gluePrestamos.Properties.DataSource = ds.Tables(0)
            gluePrestamos.Properties.ValueMember = "IdPrestamo"
            gluePrestamos.Properties.DisplayMember = "Nombre Completo"
            gluevPrestamos.OptionsView.ColumnAutoWidth = False
            gluevPrestamos.BestFitColumns()
            gluePrestamos.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ControlesObjeto()
        objeCPCM.IdEmpresa = IdEmpresa
        objeCPCM.IdPagoManual = IIf(Val(teIdPM.Text) = 0, 0, Val(teIdPM.Text))
        objeCPCM.IdPrestamo = Val(teIdPrestamo.EditValue)
        objeCPCM.IdEmpleado = Val(teIdC.EditValue)
        objeCPCM.Fecha = deFecha.EditValue
        objeCPCM.Comentarios = teComentarios.Text
        objeCPCM.MontoPrestamo = Val(teMP.EditValue)
        objeCPCM.MontoCancelado = Val(teMPC.EditValue)
        objeCPCM.Moneda = teMoneda.Text
        objeCPCM.Uc = Usuario
        objeCPCM.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If teIdPrestamo.Text = vbNullString Then
            Validar = False
            MsgBox("El campo Código de Empresa no puede ser vacío", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            teIdPrestamo.Focus()
        ElseIf gluePrestamos.EditValue = -1 And Nuevo Then
            Validar = False
            MsgBox("Debe seleccionar el Préstamo a Cancelar para poder continuar", vbOKOnly, "Advertencia")
            gluePrestamos.Focus()
        ElseIf teComentarios.Text = vbNullString Then
            Validar = False
            MsgBox("Debe registrar el comentario correspondiente a la cancelación manual de este préstamo para continuar", vbOKOnly, "Advertencia")
            teComentarios.Focus()
        End If
    End Function

    Private Sub xfdhColaboradorPrestamoCancelacionManual_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            CargarDatos()
            Habilitar(True)
            Limpiar()
            CargarAuxiliares()
            Nuevo = True

            With Me.gluePrestamos.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gcDatos_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        Nuevo = False
        teIdPM.Text = gvDatos.GetFocusedRowCellValue("IdPagoManual")
        deFecha.EditValue = gvDatos.GetFocusedRowCellValue("Fecha")
        teIdPrestamo.Text = gvDatos.GetFocusedRowCellValue("IdPrestamo")
        teIdC.Text = gvDatos.GetFocusedRowCellValue("IdEmpleado")
        teColaborador.Text = gvDatos.GetFocusedRowCellValue("Nombre Completo")
        teComentarios.Text = gvDatos.GetFocusedRowCellValue("Comentarios")
        teMP.EditValue = gvDatos.GetFocusedRowCellValue("Monto Prestamo")
        teMPC.EditValue = gvDatos.GetFocusedRowCellValue("Monto Cancelado Manual")
        gluePrestamos.EditValue = -1
        teMoneda.Text = gvDatos.GetFocusedRowCellValue("Moneda")
        deFecha.Focus()
        gluePrestamos.Enabled = False
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim Texto As String = String.Empty

            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Crear"
                    Habilitar(False)
                    Limpiar()
                    deFecha.Focus()
                    Nuevo = True
                    gluePrestamos.Enabled = True
                Case "Guardar"
                    If Validar() Then
                        If MsgBox("¿Está seguro de proceder a cancelar el préstamo?", vbYesNo, "Por favor elija") = vbYes Then
                            ControlesObjeto()
                            objnCPCM.spdhColaboradorPrestamoCancelacionManual(objeCPCM)
                        End If
                        CargarDatos()
                        Limpiar()
                        Habilitar(True)
                        CargarAuxiliares()
                    End If
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                'Case "Imprimir"
                '    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                '    Dim Margenes As New Printing.Margins(35, 35, 35, 35)

                '    Dim Informe = New xrHojaNoAccidentes
                '    Dim dt As New DataSet

                '    Texto = Informe.XrRichText1.Rtf

                '    'If dt.Tables(0).Rows.Count > 0 Then
                '    Dim Reporte As New xfReportes

                '    Texto = Replace(Texto, "[Codigo Empresa]", "")
                '    Texto = Replace(Texto, "[Razon Social]", gvDatos.GetFocusedRowCellValue("Razon Social"))
                '    Texto = Replace(Texto, "[Direccion]", gvDatos.GetFocusedRowCellValue("Direccion"))
                '    Texto = Replace(Texto, "[Mes]", gvDatos.GetFocusedRowCellValue("Mes"))
                '    Texto = Replace(Texto, "[Ano]", gvDatos.GetFocusedRowCellValue("Año"))
                '    Texto = Replace(Texto, "[Trabajadores]", gvDatos.GetFocusedRowCellValue("Trabajadores"))
                '    Texto = Replace(Texto, "[Trabajadoras]", gvDatos.GetFocusedRowCellValue("Trabajadoras"))
                '    Texto = Replace(Texto, "[Total T]", gvDatos.GetFocusedRowCellValue("Trabajadores") + gvDatos.GetFocusedRowCellValue("Trabajadoras"))
                '    Texto = Replace(Texto, "[Departamento]", gvDatos.GetFocusedRowCellValue("Departamento"))
                '    Texto = Replace(Texto, "[Municipio]", gvDatos.GetFocusedRowCellValue("Municipio"))
                '    Texto = Replace(Texto, "[Nombre Completo]", gvDatos.GetFocusedRowCellValue("Representante Legal"))
                '    Texto = Replace(Texto, "[Cargo Empresa]", gvDatos.GetFocusedRowCellValue("Cargo Empresa"))
                '    Texto = Replace(Texto, "[Fecha]", gvDatos.GetFocusedRowCellValue("Fecha"))


                '    Informe.XrRichText1.Rtf = Texto

                '    Informe.Margins = Margenes
                '    Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                '    Informe.CreateDocument()
                '    Reporte.WindowState = FormWindowState.Maximized
                '    DialogodeEspera.Close()
                '    Reporte.Show(Me)
                    'Else
                    '    DialogodeEspera.Close()
                    '    MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                    'End If
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gluePrestamos_EditValueChanged(sender As Object, e As EventArgs) Handles gluePrestamos.EditValueChanged
        Try
            If Nuevo And gluePrestamos.EditValue > -1 Then
                teIdPrestamo.EditValue = gluePrestamos.GetSelectedDataRow("IdPrestamo")
                teIdC.EditValue = gluePrestamos.GetSelectedDataRow("IdEmpleado")
                teColaborador.Text = gluePrestamos.GetSelectedDataRow("Nombre Completo")
                teMP.EditValue = gluePrestamos.GetSelectedDataRow("Monto Prestamo")
                teMPC.EditValue = gluePrestamos.GetSelectedDataRow("Saldo Prestamo")
                teMoneda.Text = gluePrestamos.GetSelectedDataRow("Moneda")
            Else
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Private Sub gluePrestamos_Popup(sender As Object, e As EventArgs) Handles gluePrestamos.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
