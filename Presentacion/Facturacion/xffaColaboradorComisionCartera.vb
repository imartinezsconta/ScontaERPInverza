Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors

Partial Public Class xffaColaboradorComisionCartera
    Dim objnFG As New nFuncionesGenerales
    Dim objnVen As New nfaColaboradorComisionCartera
    Dim objeVen As New efaColaboradorComisionCartera

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("SELECT Q1.id_empresa, 
                                                    Q1.IdParametro, 
                                                    Q1.IdEmpleado,
                                                    Q2.[Nombre Completo] AS Colaborador, 
                                                    Q1.[Tipo Cartera], 
                                                    Q1.Porcentaje, 
                                                    Q1.Activo,
                                                    Q1.uc, 
                                                    Q1.um, 
                                                    Q1.fc, 
                                                    Q1.fm
                                            FROM faColaboradorComisionCartera As Q1
                                            INNER JOIN dhColaborador AS Q2 ON 
                                                Q2.id_empresa = Q1.id_empresa AND 
                                                Q2.IdEmpleado = Q1.IdEmpleado
                                            WHERE Q1.id_empresa = {0}", IdEmpresa), "ComisionVendedor")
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
        tIdParametro.Text = String.Empty
        glueColaborador.EditValue = -1
        tPorcentaje.Text = 0.00
        tPorcentaje.Text = 0.00
        cbeTipoCartera.Text = ""
        ceActivo.Checked = False
    End Sub

    Private Sub xffaColaboradorComisionCartera_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        CargarAuxiliares()
        Habilitar(True)

        With Me.glueColaborador.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub CargarObjeto()
        objeVen.IdEmpresa = IdEmpresa
        objeVen.IdParametro = IIf(tIdParametro.Text = String.Empty, 0, tIdParametro.Text)
        objeVen.IdEmpleado = glueColaborador.EditValue
        objeVen.Porcentaje = Val(tPorcentaje.EditValue)
        objeVen.TipoCartera = cbeTipoCartera.Text
        objeVen.Activo = ceActivo.Checked
        objeVen.Uc = Usuario
        objeVen.Um = Usuario
    End Sub

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tIdParametro.Text = gvDatos.GetFocusedRowCellValue("IdParametro")
        glueColaborador.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("IdEmpleado")), -1, gvDatos.GetFocusedRowCellValue("IdEmpleado"))
        tPorcentaje.EditValue = gvDatos.GetFocusedRowCellValue("Porcentaje")
        cbeTipoCartera.Text = gvDatos.GetFocusedRowCellValue("Tipo Cartera")
        ceActivo.Checked = gvDatos.GetFocusedRowCellValue("Activo")
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select IdEmpleado,
                                                    [Nombre Completo],
                                                    [No Cedula],
                                                    [No INSS],
                                                    [No Cuenta],
                                                    [Estado Civil],
                                                    [Estado Empleado],
                                                    [Tipo Empleado],
                                                    Direccion,
                                                    [Telefono Celular],
                                                    uc,
                                                    um,
                                                    fc,
                                                    fm 
                                            From dhColaborador 
                                            Where id_empresa = {0} And [Estado Empleado] IN (1,2,3);", IdEmpresa), "Vendedor")
        gluevVendedor.Columns.Clear()
        glueColaborador.Properties.DataSource = ds.Tables(0)
        glueColaborador.Properties.ValueMember = "IdEmpleado"
        glueColaborador.Properties.DisplayMember = "Nombre Completo"
        gluevVendedor.OptionsView.ColumnAutoWidth = False
        gluevVendedor.BestFitColumns()
        glueColaborador.Properties.BestFitMode = BestFitMode.BestFitResizePopup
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
                    'tRUC.Focus()
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                Case "Guardar"
                    Try
                        CargarObjeto()
                        objnVen.spfaColaboradorComisionCartera(objeVen)
                        MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                        CargarDatos()
                        CargarAuxiliares()
                        Limpiar()
                        Habilitar(True)
                        wuiBotones.Buttons(1).Properties.Enabled = True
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

    Private Sub glueVendedor_Popup(sender As Object, e As EventArgs)
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
