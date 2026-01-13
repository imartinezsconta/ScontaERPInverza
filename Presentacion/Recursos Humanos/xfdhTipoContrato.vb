Imports System.IO
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors

Partial Public Class xfdhTipoContrato
    Dim objnFG As New nFuncionesGenerales
    Dim objnTRL As New ndhTipoContrato
    Dim objeTRL As New edhTipoContrato

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Q1.IdTipoContrato, 
                                                    Q1.Descripcion,
                                                    Q1.[Profesion Empleador],
                                                    Q1.[Estado Civil Empleador],
                                                    Q1.Contrato, 
                                                    Q1.Activo,
                                                    Coalesce(Q1.IdDepartamentoGeografico,0) As IdDepartamento,
                                                    Coalesce(Q1.IdMunicipio,0) As IdMunicipio,
                                                    Q1.uc,
                                                    Q1.um,
                                                    Q1.fc,
                                                    Q1.fm
                                            from dhTipoContrato As Q1
                                            Where Q1.id_empresa = {0}", IdEmpresa), "TRL")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.Columns("Contrato").ColumnEdit = ritrteContrato
        gvDatos.BestFitColumns()
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("select idDepartamento,   
                                                      descripcion 
                                                from [mseDepartamento]
                                                where coalesce(Activo, 1) = 1
                                                and id_empresa = {0}
                                                order by descripcion asc", 0), "Departamento")
            gluevDepartamento.Columns.Clear()
            glueDepartameno.Properties.DataSource = ds.Tables(0)
            glueDepartameno.Properties.ValueMember = "idDepartamento"
            glueDepartameno.Properties.DisplayMember = "descripcion"
            gluevDepartamento.OptionsView.ColumnAutoWidth = False
            gluevDepartamento.BestFitColumns()
            glueDepartameno.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = Not opc
        wuiBotones.Buttons(2).Properties.Enabled = opc
        wuiBotones.Buttons(3).Properties.Enabled = Not opc
        wuiBotones.Buttons(4).Properties.Enabled = opc
        recContrato.Enabled = Not opc
    End Sub

    Private Sub Limpiar()
        tID.Text = String.Empty
        tDescripcion.Text = String.Empty
        ceActivo.Checked = False
        recContrato.RtfText = String.Empty
        teProfesion.Text = String.Empty
        glueDepartameno.EditValue = -1
        glueMunicipio.EditValue = -1
    End Sub

    Private Sub xfdhTipoContrato_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        CargarAuxiliares()
        Habilitar(True)
    End Sub

    Private Sub CargarObjeto()
        Dim stream As FileStream = Nothing

        Try
            recContrato.SaveDocument("temp.rtf", DevExpress.XtraRichEdit.DocumentFormat.Rtf)
            stream = New FileStream("temp.rtf", FileMode.Open, FileAccess.Read)
            Dim size As Integer = Convert.ToInt32(stream.Length)
            Dim rtf(size) As Byte
            stream.Read(rtf, 0, size)

            objeTRL.IdEmpresa = IdEmpresa
            objeTRL.IdTipoContrato = IIf(tID.Text = String.Empty, 0, Val(tID.EditValue))
            objeTRL.Descripcion = tDescripcion.Text
            objeTRL.Profesion = teProfesion.Text
            objeTRL.EstadoCivil = cbeEC.EditValue
            objeTRL.Contrato = IIf(rtf Is Nothing, Nothing, rtf)
            objeTRL.Activo = ceActivo.Checked
            objeTRL.IdDepartamentoGeografico = IIf(glueDepartameno.EditValue = -1, 0, glueDepartameno.EditValue)
            objeTRL.IdMunicipio = IIf(glueMunicipio.EditValue = -1, 0, glueMunicipio.EditValue)
            objeTRL.Uc = Usuario
            objeTRL.Um = Usuario
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If tDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("Se debe registrar la Descripción del Tipo de Pago ...", vbOKOnly, "Advertencia")
            tDescripcion.Select()
        ElseIf teProfesion.Text = "" Or teProfesion.Text = vbNullString Then
            Validar = False
            MsgBox("Debe especificar la Profesión del Empleador", vbOKOnly, "Advertencia")
            teProfesion.Select()
        ElseIf cbeEC.EditValue = "" Or cbeEC.EditValue = vbNullString Then
            Validar = False
            MsgBox("Debe seleccionar el Estado Civil del Empleador", vbOKOnly, "Advertencia")
            cbeEC.Focus()
        ElseIf recContrato Is Nothing Then
            Validar = False
            MsgBox("El cuerpo del contrato no puede ser vacío", vbOKOnly, "Advertencia")
            recContrato.Select()
        ElseIf glueDepartameno.EditValue = -1 Then
            Validar = False
            MsgBox("Debe seleccionar el Departamento de referencia en la plantilla del contrato", vbOKOnly, "Advertencia")
            glueDepartameno.Select()
        ElseIf glueMunicipio.EditValue = -1 Then
            Validar = False
            MsgBox("Debe seleccionar el Municipio de referencia en la plantilla del contrato", vbOKOnly, "Advertencia")
            glueMunicipio.Select()
        End If
    End Function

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
                Case "Crear"
                    Limpiar()
                    Habilitar(False)
                    tDescripcion.Focus()
                Case "Guardar"
                    Try
                        If Validar() Then
                            CargarObjeto()
                            objnTRL.spdhTipoContrato(objeTRL)
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            CargarDatos()
                            Limpiar()
                            Habilitar(True)
                            wuiBotones.Buttons(1).Properties.Enabled = True
                            xtcFormularios.SelectedTabPageIndex = 0
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Borrar"
                    Dim ds As New DataSet
                    Try
                        If MsgBox("¿Está Seguro que desea Borrar este Registro?", vbYesNo, "Por favor elija Si o No") = vbYes Then
                            ds = objnFG.Consultas(String.Format("Select COALESCE(Count(*),0) From dhColaboradorContrato 
                                                                Where id_empresa = {0} And IdTipoContrato = {1};",
                                                                IdEmpresa, gvDatos.GetFocusedRowCellValue("IdTipoContrato")), "TRL")
                            If ds.Tables(0).Rows(0).Item(0) > 0 Then
                                MsgBox("No se puede Borrar este registro porque tiene Colaboradores asociados, por favor verifique", vbOKOnly, "Advertencia")
                                Exit Sub
                            End If
                            objnFG.EjecutarComando(String.Format("DELETE FROM dhTipoContrato WHERE id_empresa = {0} And IdTipoContrato = {1};",
                                                                 IdEmpresa, gvDatos.GetFocusedRowCellValue("IdTipoContrato")))
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            CargarDatos()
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

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        CargarAuxiliares()
        tID.Text = gvDatos.GetFocusedRowCellValue("IdTipoContrato")
        tDescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
        ceActivo.Checked = gvDatos.GetFocusedRowCellValue("Activo")
        glueDepartameno.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("IdDepartamento")) = True, 0, gvDatos.GetFocusedRowCellValue("IdDepartamento"))
        glueMunicipio.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("IdMunicipio")) = True, 0, gvDatos.GetFocusedRowCellValue("IdMunicipio"))

        If Not IsDBNull(gvDatos.GetFocusedRowCellValue("Contrato")) Then
            recContrato.RtfText = objnTRL.RetornarContrato(IdEmpresa, gvDatos.GetFocusedRowCellValue("IdTipoContrato"), gvDatos.GetFocusedRowCellValue("Contrato"))
        Else
            recContrato.Text = String.Empty
        End If
        teProfesion.Text = gvDatos.GetFocusedRowCellValue("Profesion Empleador")
        cbeEC.EditValue = gvDatos.GetFocusedRowCellValue("Estado Civil Empleador")
        tDescripcion.Select()
    End Sub

    Private Sub glueDepartameno_EditValueChanged(sender As Object, e As EventArgs) Handles glueDepartameno.EditValueChanged
        Try
            Dim ds As New DataSet
            Dim value = glueDepartameno.EditValue
            If value > 0 Then
                ds = objnFG.Consultas(String.Format("
                    select idMunicipio as Municipio, Descripcion
                    from dbo.mseMunicipio
                    where idDepartamento = {0}
                    and id_empresa = {1}
                    order by descripcion Asc", glueDepartameno.EditValue, 0), "Municipio")
                gluevMunicipio.Columns.Clear()
                glueMunicipio.Properties.DataSource = ds.Tables(0)
                glueMunicipio.Properties.ValueMember = "Municipio"
                glueMunicipio.Properties.DisplayMember = "Descripcion"
                gluevMunicipio.OptionsView.ColumnAutoWidth = False
                gluevMunicipio.BestFitColumns()
                glueMunicipio.Properties.BestFitMode = BestFitMode.BestFitResizePopup
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueDepartameno_Popup(sender As Object, e As EventArgs) Handles glueDepartameno.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueMunicipio_Popup(sender As Object, e As EventArgs) Handles glueMunicipio.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
