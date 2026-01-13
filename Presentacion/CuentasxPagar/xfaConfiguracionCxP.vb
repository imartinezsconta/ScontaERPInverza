Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors

Partial Public Class xfaConfiguracionCxP
    Dim objnFG As New nFuncionesGenerales
    Dim objnCCxP As New nfaConfiguracionCxP
    Dim objeCCxP As New efaConfiguracionCxP

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Q1.Id, 
                                                    Q1.Descripcion, 
                                                    Q1.Cuenta, 
                                                    Q2.Descripcion As [Nombre Cuenta],
                                                    Q1.Afectacion,
                                                    Q1.Activa,
                                                    Q1.Utilidad,
                                                    Q1.uc,
                                                    Q1.fc,
                                                    Q1.um,
                                                    Q1.fm
                                            From faConfiguracionCxP As Q1
                                            Inner Join cCatalogoContable As Q2 On 
                                                Q1.id_empresa = Q2.id_empresa And 
                                                Q1.Cuenta = Q2.Cuenta
                                            Where Q1.id_empresa = {0}", IdEmpresa), "CCxP")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.OptionsView.ColumnAutoWidth = False
        gvDatos.BestFitColumns()
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        lcgControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = Not opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        tID.Text = String.Empty
        tDescripcion.Text = String.Empty
        glueCC.EditValue = "-1"
        cbeAfectacion.Text = String.Empty
        ceActiva.Checked = False
        ceUtilidad.Checked = False
    End Sub

    Private Sub xfaConfiguracionCxP_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        CargarAuxiliares()
        Habilitar(True)

        With Me.glueCC.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Cuenta,Descripcion,Transaccional,Nivel,Naturaleza From cCatalogoContable Where id_empresa = {0}", IdEmpresa), "CC")
        gluevCC.Columns.Clear()
        glueCC.Properties.DataSource = ds.Tables(0)
        glueCC.Properties.ValueMember = "Cuenta"
        glueCC.Properties.DisplayMember = "Descripcion"
        gluevCC.OptionsView.ColumnAutoWidth = False
        gluevCC.BestFitColumns()
        glueCC.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub CargarObjeto()
        objeCCxP.IdEmpresa = IdEmpresa
        objeCCxP.Id = IIf(tID.Text = String.Empty, 0, tID.Text)
        objeCCxP.Descripcion = tDescripcion.Text
        objeCCxP.Afectacion = IIf(cbeAfectacion.Text = "DEBE", "D", "H")
        objeCCxP.Cuenta = glueCC.EditValue
        objeCCxP.Activa = ceActiva.Checked
        objeCCxP.Utilidad = ceUtilidad.Checked
        objeCCxP.Uc = Usuario
        objeCCxP.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("La Descripción de la configuración asociada al módulo no puede ser vacío", vbOKOnly, "Advertencia")
            tDescripcion.Select()
        ElseIf glueCC.EditValue = "-1" Then
            Validar = False
            MsgBox("Debe seleccionar la Cuenta contable para continuar", vbOKOnly, "Advertencia")
            glueCC.Select()
        ElseIf glueCC.EditValue <> "-1" And glueCC.GetSelectedDataRow("Transaccional") = 0 Then
            Validar = False
            MsgBox("Debe seleccionar una Cuenta contable transaccional para poder continuar")
            glueCC.Select()
        End If
    End Function

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tID.Text = gvDatos.GetFocusedRowCellValue("Id")
        tDescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
        glueCC.EditValue = gvDatos.GetFocusedRowCellValue("Cuenta")
        cbeAfectacion.Text = IIf(gvDatos.GetFocusedRowCellValue("Afectacion") = "D", "DEBE", "HABER")
        ceActiva.Checked = gvDatos.GetFocusedRowCellValue("Activa")
        ceUtilidad.Checked = gvDatos.GetFocusedRowCellValue("Utilidad")
        tID.Select()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Crear"
                    Limpiar()
                    Habilitar(False)
                    tID.Focus()
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                Case "Guardar"
                    Try
                        If Validar() Then
                            CargarObjeto()
                            objnCCxP.spConfiguracionCxP(objeCCxP)
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            CargarDatos()
                            CargarAuxiliares()
                            Limpiar()
                            Habilitar(True)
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

    Private Sub glueArchivo_Popup(sender As Object, e As EventArgs) Handles glueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
