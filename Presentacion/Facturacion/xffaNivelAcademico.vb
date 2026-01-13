Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors

Partial Public Class xffaNivelAcademico
    Dim objnFG As New nFuncionesGenerales
    Dim objnFNA As New nfaNivelAcademico
    Dim objeFNA As New efaNivelAcademico

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Q1.*
                                            From faNivelAcademico As Q1
                                            Where Q1.id_empresa = {0}", IdEmpresa), "NA")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.BestFitColumns()
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = Not opc
        wuiBotones.Buttons(4).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        tID.Text = String.Empty
        tDescripcion.Text = String.Empty
        glueCC.EditValue = "-1"
        glueDescuento.EditValue = "-1"
    End Sub

    Private Sub xffaNivelAcademico_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        CargarAuxiliares()
        Habilitar(True)

        With Me.glueCC.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueDescuento.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub CargarObjeto()
        objeFNA.IdEmpresa = IdEmpresa
        objeFNA.IdNivelAcademico = IIf(tID.Text = String.Empty, 0, tID.Text)
        objeFNA.Descripcion = tDescripcion.Text
        objeFNA.CCCxC = glueCC.EditValue
        objeFNA.CCDescuentos = glueDescuento.EditValue
        objeFNA.Uc = Usuario
        objeFNA.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("Se debe registrar la descripción del Nivel Académico", vbOKOnly, "Advertencia")
            tDescripcion.Select()
        ElseIf glueDescuento.EditValue = "-1" Then
            Validar = False
            MsgBox("Debe seleccionar la cuenta contable para descuentos para continuar", vbOKOnly, "Advertencia")
            glueDescuento.Focus()
        ElseIf glueCC.EditValue = "-1" Then
            Validar = False
            MsgBox("Debe seleccionar la Cuenta Contable asociada al Cliente para continuar", vbOKOnly, "Advertencia")
            glueCC.Focus()
        End If
    End Function

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tID.Text = gvDatos.GetFocusedRowCellValue("IdNivelAcademico")
        tDescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
        glueDescuento.EditValue = gvDatos.GetFocusedRowCellValue("[CC Descuentos")
        glueCC.EditValue = gvDatos.GetFocusedRowCellValue("CC Cuentas por Cobrar")
        tDescripcion.Select()
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Cuenta,Descripcion,Nivel,Transaccional,Naturaleza From cCatalogoContable Where Transaccional = 1 And id_empresa = {0}", IdEmpresa), "CC")
        gluevCC.Columns.Clear()
        glueCC.Properties.DataSource = ds.Tables(0)
        glueCC.Properties.ValueMember = "Cuenta"
        glueCC.Properties.DisplayMember = "Descripcion"
        gluevCC.OptionsView.ColumnAutoWidth = False
        gluevCC.BestFitColumns()
        glueCC.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        ds = objnFG.Consultas(String.Format("Select IdDescuento,Descripcion,Porcentaje,[Fecha Inicial],[Fecha Final] From faDescuentos Where id_empresa = {0}", IdEmpresa), "Descuentos")
        gluevDescuento.Columns.Clear()
        glueDescuento.Properties.DataSource = ds.Tables(0)
        glueDescuento.Properties.ValueMember = "IdDescuento"
        glueDescuento.Properties.DisplayMember = "Descripcion"
        gluevDescuento.OptionsView.ColumnAutoWidth = False
        gluevDescuento.BestFitColumns()
        glueDescuento.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Actualizar Catalogos"
                    CargarAuxiliares()
                    MsgBox("Se actualizaron los Catálogos utilizados por el Formulario", vbOKOnly, "Felicidades")
                Case "Crear"
                    Limpiar()
                    Habilitar(False)
                    tDescripcion.Select()
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                Case "Guardar"
                    Try
                        If Validar() Then
                            CargarObjeto()
                            objnFNA.spfaNivelAcademico(objeFNA)
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            CargarDatos()
                            CargarAuxiliares()
                            Limpiar()
                            Habilitar(True)
                            wuiBotones.Buttons(1).Properties.Enabled = True
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueDescuento_Popup(sender As Object, e As EventArgs) Handles glueDescuento.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
