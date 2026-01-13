Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio

Public Class xfTipoAccionPersonal
    Dim objNegFG As New nFuncionesGenerales
    Dim objNegTAP As New N_TipoAccionPersonal
    Dim objEntTAP As New E_TipoAP

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        Try
            ds = objNegFG.Consultas(String.Format(" Select TipoNovedad,
                                                           Descripcion,
                                                           Activa
                                                    From mseTipoNovedad 
                                                    Where Activa = 1;"), "TN")
            gluevTipoNovedad.Columns.Clear()
            glueTipoNovedad.Properties.DataSource = ds.Tables(0)
            glueTipoNovedad.Properties.ValueMember = "TipoNovedad"
            glueTipoNovedad.Properties.DisplayMember = "Descripcion"
            gluevTipoNovedad.OptionsView.ColumnAutoWidth = False
            gluevTipoNovedad.BestFitColumns()
            glueTipoNovedad.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objNegFG.Consultas(String.Format(" Select IdEstadoEmpleado,
                                                           Descripcion,
                                                           Activo,
                                                           Pago,
                                                           [Inactiva Colaborador]
                                                    From dhEstadoColaborador 
                                                    Where id_empresa = {0} And Activo = 1;", IdEmpresa), "TN")
            gluevEstadoColaborador.Columns.Clear()
            glueEstadoColaborador.Properties.DataSource = ds.Tables(0)
            glueEstadoColaborador.Properties.ValueMember = "IdEstadoEmpleado"
            glueEstadoColaborador.Properties.DisplayMember = "Descripcion"
            gluevEstadoColaborador.OptionsView.ColumnAutoWidth = False
            gluevEstadoColaborador.BestFitColumns()
            glueEstadoColaborador.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select * From dhTipoAP Where id_empresa = {0}", IdEmpresa), "TipoAP")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.Columns.Item("id_empresa").Width = 50
        gvDatos.Columns.Item("IdTA").Width = 60
        gvDatos.Columns.Item("Descripcion").Width = 300
        gvDatos.Columns.Item("TipoNovedad").Width = 100
        gvDatos.Columns.Item("Requerimiento").Width = 200
        gvDatos.Columns.Item("uc").Width = 60
        gvDatos.Columns.Item("um").Width = 60
        gvDatos.Columns.Item("fc").Width = 60
        gvDatos.Columns.Item("fm").Width = 60
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = Not opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        teIdTAP.Text = String.Empty
        teNombre.Text = String.Empty
        cbeClasificacion.EditValue = -1
        cbeClasificacion.Text = String.Empty
        glueTipoNovedad.EditValue = "-1"
        glueEstadoColaborador.EditValue = -1
        cbeRequerimiento.Text = String.Empty
    End Sub

    Private Sub ControlesObjeto()
        objEntTAP.IdEmpresa = IdEmpresa
        objEntTAP.IdTA = IIf(Val(teIdTAP.Text) = 0, 0, Val(teIdTAP.Text))
        objEntTAP.Descripcion = teNombre.Text
        objEntTAP.Clasificacion = cbeClasificacion.EditValue
        If glueTipoNovedad.EditValue Is Nothing Then
            objEntTAP.TipoNovedad = "-1"
        Else
            objEntTAP.TipoNovedad = glueTipoNovedad.EditValue
        End If
        objEntTAP.IdEstadoEmpleado = glueEstadoColaborador.EditValue
        objEntTAP.Requerimiento = cbeRequerimiento.EditValue
        objEntTAP.Uc = Usuario
        objEntTAP.Um = Usuario
    End Sub

    Private Sub xfTipoAccionPersonal_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load
        CargarDatos()
        CargarAuxiliares()
        Habilitar(True)
        Limpiar()
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial

        With Me.glueTipoNovedad.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueEstadoColaborador.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If teNombre.Text = vbNullString Then
            Validar = False
            MsgBox("El campo Descripción no puede ser vacío", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            teNombre.Select()
        ElseIf cbeClasificacion.Text = vbNullString Or cbeClasificacion.EditValue = "" Then
            Validar = False
            MsgBox("Debe elegir la clasificación para cada tipo de Acción de Personal", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            cbeClasificacion.Select()
        ElseIf glueEstadoColaborador.EditValue <= 0 Then
            Validar = False
            MsgBox("Debe elegir un estado del colaborador asociado al tipo de acción de personal para poder continuar", vbOKOnly, "Advertencia")
            glueEstadoColaborador.Select()
        ElseIf cbeRequerimiento.Text = vbNullString Or cbeRequerimiento.EditValue = "" Then
            Validar = False
            MsgBox("Debe seleccionar un Requerimiento para continuar", vbOKOnly, "Advertencia")
            cbeRequerimiento.Select()
        End If
    End Function

    Private Sub gcDatos_DoubleClick(ByVal sender As Object, ByVal e As EventArgs) Handles gcDatos.DoubleClick
        If gvDatos.GetFocusedRowCellValue("IdTA") > 13 Then
            Limpiar()
            tEmpresa.Text = IdEmpresa
            tRS.Text = RazonSocial
            teIdTAP.Text = gvDatos.GetFocusedRowCellValue("IdTA")
            teNombre.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
            cbeClasificacion.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Clasificacion")), "", gvDatos.GetFocusedRowCellValue("Clasificacion"))
            glueTipoNovedad.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("TipoNovedad")), "-1", gvDatos.GetFocusedRowCellValue("TipoNovedad"))
            glueEstadoColaborador.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("IdEstadoEmpleado")), -1, gvDatos.GetFocusedRowCellValue("IdEstadoEmpleado"))
            cbeRequerimiento.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Requerimiento")), "Sin Requisitos", gvDatos.GetFocusedRowCellValue("Requerimiento"))
            Habilitar(False)
            teNombre.Properties.ReadOnly = False
            cbeClasificacion.ReadOnly = False
            tEmpresa.Text = IdEmpresa
            tRS.Text = RazonSocial
            teNombre.Select()
        Else
            MsgBox("Solo se podrá editar el control correspondiente al Tipo de Novedad", vbOKOnly, "Advertencia")
            Limpiar()
            tEmpresa.Text = IdEmpresa
            tRS.Text = RazonSocial
            teIdTAP.Text = gvDatos.GetFocusedRowCellValue("IdTA")
            teNombre.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
            cbeClasificacion.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Clasificacion")), "", gvDatos.GetFocusedRowCellValue("Clasificacion"))
            glueTipoNovedad.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("TipoNovedad")), "-1", gvDatos.GetFocusedRowCellValue("TipoNovedad"))
            glueEstadoColaborador.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("IdEstadoEmpleado")), -1, gvDatos.GetFocusedRowCellValue("IdEstadoEmpleado"))
            cbeRequerimiento.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Requerimiento")), "Sin Requisitos", gvDatos.GetFocusedRowCellValue("Requerimiento"))
            Habilitar(False)
            teNombre.Properties.ReadOnly = True
            cbeClasificacion.ReadOnly = True
            tEmpresa.Text = IdEmpresa
            tRS.Text = RazonSocial
            glueTipoNovedad.ReadOnly = False
            glueTipoNovedad.Enabled = True
            glueTipoNovedad.Select()
        End If
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As DevExpress.XtraBars.Docking2010.ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Crear"
                    Habilitar(False)
                    Limpiar()
                    teNombre.Select()
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                Case "Guardar"
                    If Validar() Then
                        ControlesObjeto()
                        objNegTAP.abTipoAccionPersonal(objEntTAP)
                        MsgBox("Operación realizada con éxito", vbOKOnly, "Felicidades")
                        CargarDatos()
                        Limpiar()
                        Habilitar(True)
                        tEmpresa.Text = IdEmpresa
                        tRS.Text = RazonSocial
                    End If
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class