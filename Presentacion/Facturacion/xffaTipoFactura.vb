Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors

Partial Public Class xffaTipoFactura
    Dim objnFG As New nFuncionesGenerales
    Dim objnTF As New nfaTipoFactura
    Dim objeTF As New efaTipoFactura

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Q1.IdTipoFactura, 
                                                    Q1.Descripcion, 
                                                    Q1.IdArchivoPlantilla, 
                                                    Q2.Archivo,
                                                    Q1.[Aplica Descuento],
                                                    Q1.uc,
                                                    Q1.fc,
                                                    Q1.um,
                                                    Q1.fm
                                            From faTipoFactura As Q1
                                            Inner Join faReporteFactura As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdArchivoPlantilla = Q2.IdArchivo
                                            Where Q1.id_empresa = {0}", IdEmpresa), "TF")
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
        glueArchivo.EditValue = -1
        ceAplicaDescuento.Checked = False
    End Sub

    Private Sub xffaTipoFactura_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        CargarAuxiliares()
        Habilitar(True)

        With Me.glueArchivo.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select IdArchivo,
                                                    IdModulo,
                                                    Archivo,
                                                    Papel,
                                                    Orientacion,
                                                    Letra,
                                                    Voucher 
                                            From faReporteFactura 
                                            Where IdModulo = 6 And id_empresa = {0}", IdEmpresa), "Archivos")
        gluevArchivo.Columns.Clear()
        glueArchivo.Properties.DataSource = ds.Tables(0)
        glueArchivo.Properties.ValueMember = "IdArchivo"
        glueArchivo.Properties.DisplayMember = "Archivo"
        gluevArchivo.OptionsView.ColumnAutoWidth = False
        gluevArchivo.BestFitColumns()
        glueArchivo.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub CargarObjeto()
        objeTF.IdEmpresa = IdEmpresa
        objeTF.IdTipoFactura = IIf(tID.Text = String.Empty, "", tID.Text)
        objeTF.Descripcion = tDescripcion.Text
        objeTF.IdArchivoPlantilla = glueArchivo.EditValue
        objeTF.AplicaDescuento = ceAplicaDescuento.Checked
        objeTF.Uc = Usuario
        objeTF.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("La Descripción del Tipo de Factura no puede ser vacío", vbOKOnly, "Advertencia")
            tDescripcion.Select()
        ElseIf glueArchivo.EditValue = -1 Then
            Validar = False
            MsgBox("Debe seleccionar la Plantilla del Archvio para continuar", vbOKOnly, "Advertencia")
            glueArchivo.Select()
        End If
    End Function

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tID.Text = gvDatos.GetFocusedRowCellValue("IdTipoFactura")
        tDescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
        glueArchivo.EditValue = gvDatos.GetFocusedRowCellValue("IdArchivoPlantilla")
        ceAplicaDescuento.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Aplica Descuento")), False, gvDatos.GetFocusedRowCellValue("Aplica Descuento"))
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
                            objnTF.spfaTipoFactura(objeTF)
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            CargarDatos()
                            CargarAuxiliares()
                            Limpiar()
                            Habilitar(True)
                            'wuiBotones.Buttons(1).Properties.Enabled = True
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

    Private Sub glueArchivo_Popup(sender As Object, e As EventArgs) Handles glueArchivo.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
