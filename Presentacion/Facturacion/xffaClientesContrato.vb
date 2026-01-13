Imports DevExpress.XtraEditors
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.Utils
Imports DevExpress.XtraEditors.Controls
Imports System.IO

Partial Public Class xffaClientesContrato
    Dim objNegFG As New nFuncionesGenerales
    Dim objNegContratos As New nfaClientesContrato
    Dim objEntContratos As New efaClientesContrato
    Dim objnTC As New ndhTipoContrato

    Private Function ContarRegistros() As Integer
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select COALESCE(COUNT(*),0) As Registros From faClientesContrato Where id_empresa = {0}", IdEmpresa), "Registros")
        Return ds.Tables(0).Rows(0).Item(0)
    End Function

    Private Sub CargarDatos()
        Try
            Dim ds As New DataSet
            ds = objNegFG.Consultas(String.Format("Select * From faClientesContrato Where id_empresa = {0}", IdEmpresa), "Contratos")
            gvDatos.Columns.Clear()
            gcDatos.DataSource = ds.Tables(0)
            gvDatos.Columns.Item("id_empresa").Width = 50
            gvDatos.Columns.Item("IdCliente").Width = 50
            gvDatos.Columns.Item("IdTipoContrato").Width = 50
            'gvDatos.Columns.Item("Clasificacion").Width = 100
            gvDatos.Columns.Item("Fecha Inicio").Width = 100
            gvDatos.Columns.Item("Fecha Fin").Width = 100
            gvDatos.Columns.Item("Fecha Realizacion").Width = 100
            gvDatos.Columns.Item("Fecha Firma").Width = 100
            'gvDatos.Columns.Item("Condiciones").Width = 250
            gvDatos.Columns.Item("uc").Width = 60
            gvDatos.Columns.Item("um").Width = 60
            gvDatos.Columns.Item("fc").Width = 60
            gvDatos.Columns.Item("fm").Width = 60
            gcConsulta.Text = String.Format("Botones de Acción (Registros Grabados: {0})", ContarRegistros())
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc
        gcControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = Not opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = opc
        wuiBotones.Buttons(4).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        'teIdContrato.Text = "0"
        glueTC.EditValue = -1
        glueEmp.EditValue = -1
        'cbeClasificacion.EditValue = String.Empty
        deFI.EditValue = "01/01/1900"
        deFF.EditValue = "01/01/1900"
        'meCondiciones.Text = String.Empty
        deFR.EditValue = "01/01/1900"
        deFFirma.EditValue = "01/01/1900"
    End Sub

    Private Sub ControlesObjeto()
        objEntContratos.IdEmpresa = IdEmpresa
        objEntContratos.IdTipoContrato = glueTC.EditValue 'IIf(Val(teIdContrato.Text) = 0, 0, Val(teIdContrato.Text))
        objEntContratos.IdCliente = glueEmp.EditValue
        objEntContratos.Clasificacion = "" 'cbeClasificacion.EditValue
        objEntContratos.FechaInicio = deFI.EditValue
        objEntContratos.FechaFin = deFF.EditValue
        objEntContratos.Condiciones = "" 'meCondiciones.Text
        objEntContratos.FechaRealizacion = deFR.EditValue
        objEntContratos.FechaFirma = deFFirma.EditValue
        objEntContratos.Uc = Usuario
        objEntContratos.Um = Usuario
    End Sub

    Private Sub CargarAuxiliares()
        Try
            Dim ds As New DataSet
            ds = objNegFG.Consultas(String.Format(" Select  Q1.id_empresa,
                                                            Q1.IdCliente,
                                                            Q1.[RUC-Cedula],
                                                            Q1.[Razon Social],
                                                            Q1.Direccion,
                                                            Q1.[Cuenta Contable] 
                                                    From faClientes As Q1
                                                    Where Q1.id_empresa = {0}", IdEmpresa), "Empleados")
            gluevEmp.Columns.Clear()
            glueEmp.Properties.DataSource = ds.Tables(0)
            glueEmp.Properties.ValueMember = "IdCliente"
            glueEmp.Properties.DisplayMember = "Razon Social"
            glueEmp.Properties.View.OptionsView.ColumnAutoWidth = False
            gluevEmp.BestFitColumns()
            glueEmp.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objNegFG.Consultas(String.Format(" Select  Q1.id_empresa,
                                                            Q1.IdTipoContrato,
                                                            Q1.Descripcion,
                                                            Q1.[Profesion Empleador],
                                                            Q1.[Estado Civil Empleador] 
                                                    From dhTipoContrato As Q1
                                                    Where Q1.id_empresa = {0}", IdEmpresa), "Empleados")
            gluevTC.Columns.Clear()
            glueTC.Properties.DataSource = ds.Tables(0)
            glueTC.Properties.ValueMember = "IdTipoContrato"
            glueTC.Properties.DisplayMember = "Descripcion"
            glueTC.Properties.View.OptionsView.ColumnAutoWidth = False
            gluevTC.BestFitColumns()
            glueTC.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xffaClientesContrato_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            CargarDatos()
            CargarAuxiliares()
            Habilitar(True)
            Limpiar()

            With Me.glueEmp.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueTC.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If glueEmp.EditValue = -1 Then
            Validar = False
            MsgBox("Debe seleccionar el Cliente con el cual se celebrará el contrato", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            glueEmp.Focus()
        ElseIf glueTC.EditValue = -1 Then
            Validar = False
            MsgBox("Debe seleccionar el Tipo de Contrato", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            glueTC.Focus()
        End If
    End Function

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Crear"
                    Habilitar(False)
                    Limpiar()
                    glueTC.Focus()
                Case "Guardar"
                    If Validar() Then
                        ControlesObjeto()
                        objNegContratos.spClientesContrato(objEntContratos)
                        MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                        CargarDatos()
                        CargarAuxiliares()
                        Limpiar()
                        Habilitar(True)
                        gcConsulta.Text = "Botones de Acción (Registros Grabados: " & ContarRegistros() & ")"
                    End If
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                Case "Imprimir"
                    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
                    Try
                        Dim Margenes As New System.Drawing.Printing.Margins(40, 40, 40, 40)
                        Dim Informe As New xrClientesContratos With {.DataSource = Nothing}
                        Dim ds As New DataSet
                        Dim dc As New DataSet
                        Dim dt As New DataSet
                        Dim Texto As String = String.Empty

                        ds = objNegFG.Consultas(String.Format("Select Contrato From dhTipoContrato Where id_empresa = {0} And IdTipoContrato = {1}",
                                                              IdEmpresa,
                                                              gvDatos.GetFocusedRowCellValue("IdTipoContrato")), "TC")
                        dc = objNegFG.Consultas(String.Format("SELECT * FROM dbo.fImprimirClientesContrato({0},{1},'{2}',{3});",
                                                              IdEmpresa, gvDatos.GetFocusedRowCellValue("IdCliente"),
                                                              gvDatos.GetFocusedRowCellValue("Fecha Inicio"),
                                                              gvDatos.GetFocusedRowCellValue("IdTipoContrato")), "Colaborador")
                        dt = objNegFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                        Texto = objnTC.RetornarContrato(IdEmpresa, gvDatos.GetFocusedRowCellValue("IdTipoContrato"), ds.Tables(0).Rows(0).Item(0))

                        If IsDBNull(dt.Tables(0).Rows(0).Item(0)) Then
                            Informe.xrpbLogo.Image = Nothing
                        Else
                            Dim Img() As Byte = Nothing
                            Img = CType(dt.Tables(0).Rows(0).Item(0), Byte())
                            Try
                                Dim ms As New MemoryStream(Img)
                                Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
                                Informe.xrpbLogo.Image = Image.FromStream(ms)
                                If dc.Tables(0).Rows(0).Item("ancho_logo") = 0 Then
                                    Informe.xrpbLogo.Left = 300.17
                                Else
                                    Informe.xrpbLogo.SizeF = New Size(dc.Tables(0).Rows(0).Item("ancho_logo"), dc.Tables(0).Rows(0).Item("alto_logo"))
                                    Informe.xrpbLogo.Left = ((Informe.PageWidth - 80) / 2) - (dc.Tables(0).Rows(0).Item("ancho_logo") / 2)
                                End If
                            Catch ex As Exception
                                MsgBox(ex.Message)
                            End Try
                        End If

                        If dc.Tables(0).Rows.Count > 0 Then
                            Dim Reporte As New xfReportes

                            Texto = Replace(Texto, "[Representante Legal]", dc.Tables(0).Rows(0).Item(0).ToString)
                            Texto = Replace(Texto, "[Estado Civil Empleador]", dc.Tables(0).Rows(0).Item(1).ToString)
                            Texto = Replace(Texto, "[Profesion Empleador]", dc.Tables(0).Rows(0).Item(2))
                            Texto = Replace(Texto, "[Ruc Cedula]", dc.Tables(0).Rows(0).Item(3))
                            Texto = Replace(Texto, "[Razon Social]", dc.Tables(0).Rows(0).Item(4))
                            Texto = Replace(Texto, "[Nombre Completo]", dc.Tables(0).Rows(0).Item(5))
                            Texto = Replace(Texto, "[Estado Civil Colaborador]", dc.Tables(0).Rows(0).Item(6))
                            Texto = Replace(Texto, "[Profesion Colaborador]", dc.Tables(0).Rows(0).Item(7))
                            Texto = Replace(Texto, "[Departamento Colaborador]", dc.Tables(0).Rows(0).Item(8))
                            Texto = Replace(Texto, "[Cedula Colaborador]", dc.Tables(0).Rows(0).Item(9))
                            Texto = Replace(Texto, "[Cargo Colaborador]", dc.Tables(0).Rows(0).Item(10))
                            Texto = Replace(Texto, "[Salario Letras]", dc.Tables(0).Rows(0).Item(11))
                            Texto = Replace(Texto, "[Salario Cordobas]", Format(dc.Tables(0).Rows(0).Item(12), "#,###,###,##0.00"))
                            Texto = Replace(Texto, "[Salario Dolares]", Format(dc.Tables(0).Rows(0).Item(13), "#,###,###,##0.00"))
                            Texto = Replace(Texto, "[Salario Letras Dolares]", dc.Tables(0).Rows(0).Item(14))
                            Texto = Replace(Texto, "[Dia]", dc.Tables(0).Rows(0).Item(15))
                            Texto = Replace(Texto, "[Mes]", dc.Tables(0).Rows(0).Item(16))
                            Texto = Replace(Texto, "[Ano]", dc.Tables(0).Rows(0).Item(17))
                            Texto = Replace(Texto, "[Direccion]", dc.Tables(0).Rows(0).Item(18))
                            Texto = Replace(Texto, "[Dia Letras]", dc.Tables(0).Rows(0).Item(19))
                            Texto = Replace(Texto, "[Mes Letras]", dc.Tables(0).Rows(0).Item(20))
                            Texto = Replace(Texto, "[Ano Letras]", dc.Tables(0).Rows(0).Item(21))
                            Texto = Replace(Texto, "[Departamento]", dc.Tables(0).Rows(0).Item(22))
                            Texto = Replace(Texto, "[Municipio]", dc.Tables(0).Rows(0).Item(23))
                            Texto = Replace(Texto, "[Departamento Contrato]", dc.Tables(0).Rows(0).Item(24))
                            Texto = Replace(Texto, "[Municipio Contrato]", dc.Tables(0).Rows(0).Item(25))

                            Informe.Margins = Margenes

                            Informe.xrtrfContrato.Rtf = Texto
                            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
                            Informe.CreateDocument()
                            Reporte.WindowState = FormWindowState.Maximized
                            DialogodeEspera.Close()
                            Reporte.ShowDialog()
                        Else
                            DialogodeEspera.Close()
                            MsgBox("No hay datos que imprimir", vbInformation + MsgBoxStyle.OkOnly, "Advertencia")
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                        DialogodeEspera.Close()
                    End Try
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Try
            Limpiar()
            Habilitar(False)
            glueTC.EditValue = gvDatos.GetFocusedRowCellValue("IdTipoContrato")
            glueEmp.EditValue = gvDatos.GetFocusedRowCellValue("IdEmpleado")
            'cbeClasificacion.EditValue = gvDatos.GetFocusedRowCellValue("Clasificacion")
            deFI.EditValue = gvDatos.GetFocusedRowCellValue("Fecha Inicio")
            deFF.EditValue = gvDatos.GetFocusedRowCellValue("Fecha Fin")
            'meCondiciones.Text = gvDatos.GetFocusedRowCellValue("Condiciones")
            deFR.EditValue = gvDatos.GetFocusedRowCellValue("Fecha Realizacion")
            deFFirma.EditValue = gvDatos.GetFocusedRowCellValue("Fecha Firma")
            glueEmp.Focus()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueEmp_Popup(sender As Object, e As EventArgs) Handles glueEmp.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueTC_Popup(sender As Object, e As EventArgs) Handles glueTC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
