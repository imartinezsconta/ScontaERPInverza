Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010

Partial Public Class xfcCentrosdeCostos
    Dim objnFG As New nFuncionesGenerales
    Dim objnTRL As New nCentrosCostos
    Dim objeTRL As New e_cCentrosCostos

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Q1.IdCentroCosto, 
                                                    Q1.Descripcion, 
                                                    Q1.Ubicacion, 
                                                    Q1.Activo
                                            From cCentrosCostos As Q1
                                            Where Q1.id_empresa = {0};", IdEmpresa), "TRL")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.BestFitColumns()
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = opc
        wuiBotones.Buttons(4).Properties.Enabled = Not opc
        wuiBotones.Buttons(5).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        tID.Text = String.Empty
        tDescripcion.Text = String.Empty
        teUbicacion.Text = String.Empty
        ceActivo.Checked = False
    End Sub

    Private Sub xfcCentrosdeCostos_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        'CargarAuxiliares()
        Habilitar(True)
    End Sub

    Private Sub CargarObjeto()
        objeTRL.IdEmpresa = IdEmpresa
        objeTRL.IdCentroCosto = IIf(tID.Text = String.Empty, 0, Val(tID.EditValue))
        objeTRL.Descripcion = tDescripcion.Text
        objeTRL.Ubicacion = teUbicacion.Text
        objeTRL.Activo = ceActivo.Checked
        objeTRL.Uc = Usuario
        objeTRL.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("Se debe registrar la Descripción del Centro de Costo ...", vbOKOnly, "Advertencia")
            tDescripcion.Select()
        ElseIf teUbicacion.Text = String.Empty Then
            Validar = False
            MsgBox("Se debe registrar la Ubicación del Centro de Costo ...", vbOKOnly, "Advertencia")
            teUbicacion.Select()
        End If
    End Function

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tID.Text = gvDatos.GetFocusedRowCellValue("IdCentroCosto")
        tDescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
        teUbicacion.Text = gvDatos.GetFocusedRowCellValue("Ubicacion")
        ceActivo.Checked = gvDatos.GetFocusedRowCellValue("Activo")
        tDescripcion.Select()
    End Sub

    'Private Sub CargarAuxiliares()
    '    Dim ds As New DataSet

    '    ds = objnFG.Consultas(String.Format("Select Cuenta,
    '                                                Descripcion,
    '                                                Nivel,
    '                                                Transaccional,
    '                                                Naturaleza 
    '                                        From cCatalogoContable Where Transaccional = 1 And id_empresa = {0}", IdEmpresa), "CC")
    '    gluevCC.Columns.Clear()
    '    glueCC.Properties.DataSource = ds.Tables(0)
    '    glueCC.Properties.ValueMember = "Cuenta"
    '    glueCC.Properties.DisplayMember = "Descripcion"
    '    gluevCC.OptionsView.ColumnAutoWidth = False
    '    gluevCC.BestFitColumns()
    '    glueCC.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    'End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                'Case "Actualizar Catalogos"
                '    CargarAuxiliares()
                '    MsgBox("Se actualizaron los Catálogos utilizados por el Formulario", vbOKOnly, "Felicidades")
                Case "Crear"
                    Limpiar()
                    Habilitar(False)
                    tDescripcion.Focus()
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                Case "Guardar"
                    Try
                        If Validar() Then
                            CargarObjeto()
                            objnTRL.spcCentrosCostos(objeTRL)
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            CargarDatos()
                            Limpiar()
                            Habilitar(True)
                            wuiBotones.Buttons(1).Properties.Enabled = True
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                'Case "Borrar"
                '    Dim ds As New DataSet
                '    Try
                '        If MsgBox("¿Está Seguro que desea Borrar este Registro?", vbYesNo, "Por favor elija Si o No") = vbYes Then
                '            ds = objnFG.Consultas(String.Format("Select COALESCE(Count(*),0) From caROC where id_empresa = {0} And IdTipoPago = {1}", IdEmpresa, gvDatos.GetFocusedRowCellValue("IdTipoPago")), "TRL")
                '            If ds.Tables(0).Rows(0).Item(0) > 0 Then
                '                MsgBox("No se puede Borrar este registro porque tiene ROC asociados, por favor verifique", vbOKOnly, "Advertencia")
                '                Exit Sub
                '            End If
                '            objnFG.EjecutarComando(String.Format("DELETE FROM caTipoPago WHERE id_empresa = {0} And IdTipoPago = {1};", IdEmpresa, gvDatos.GetFocusedRowCellValue("IdTipoPago")))
                '            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                '            CargarDatos()
                '            CargarAuxiliares()
                '            Limpiar()
                '            Habilitar(True)
                '            wuiBotones.Buttons(1).Properties.Enabled = True
                '        End If
                '    Catch ex As Exception
                '        MsgBox(ex.Message)
                '    End Try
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

    'Private Sub glueCC_Popup(sender As Object, e As EventArgs)
    '    Dim ctrl As GridLookUpEdit = sender
    '    ctrl.Properties.View.BestFitColumns()
    'End Sub
End Class
