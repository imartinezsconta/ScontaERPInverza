Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors

Partial Public Class xffaComisionVendedor
    Dim objnFG As New nFuncionesGenerales
    Dim objnVen As New nfaComisionVendedor
    Dim objeVen As New efaComisionVendedor

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("SELECT Q1.id_empresa, 
                                                    Q1.IdVendedor, 
                                                    Q1.IdComision, 
                                                    Q2.[Nombre Completo] AS Vendedor, 
                                                    Q1.PorcentajeInicial, 
                                                    Q1.PorcentajeFinal, 
                                                    Q1.PorcentajeComisionVehiculo, 
                                                    Q1.CONTADO,
                                                    Q1.[CREDITO CORRIENTE],
                                                    Q1.[DE 1 A 30 DIAS],
                                                    Q1.[DE 31 A 60 DIAS],
                                                    Q1.[DE 61 A MAS DIAS],
                                                    Q1.PorcentajeCxR, 
                                                    Q1.uc, 
                                                    Q1.um, 
                                                    Q1.fc, 
                                                    Q1.fm
                                            FROM faComisionVendedor As Q1
                                            INNER JOIN faVendedores AS Q2 ON Q1.id_empresa = Q2.id_empresa AND Q1.IdVendedor = Q2.IdVendedor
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
        tIdComision.Text = String.Empty
        glueVendedor.EditValue = -1
        tPorcentajeInicial.Text = 0.00
        tPorcentajeFinal.Text = 0.00
        tPorcentajeComisionVehiculo.Text = 0.00
        tPorcentajeCXR.Text = 0.00
        teContado.EditValue = 0.00
        teCreditoCorriente.EditValue = 0.00
        te1a30dias.EditValue = 0.00
        te31a60Dias.EditValue = 0.00
        te61aMasDias.EditValue = 0.00
    End Sub

    Private Sub xffaComisionVendedor_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        CargarAuxiliares()
        Habilitar(True)

        With Me.glueVendedor.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

    End Sub

    Private Sub CargarObjeto()
        objeVen.IdEmpresa = IdEmpresa
        objeVen.IdComision = IIf(tIdComision.Text = String.Empty, 0, tIdComision.Text)
        objeVen.id_Vendedor = glueVendedor.EditValue
        objeVen.PorcentajeInicial = tPorcentajeInicial.Text
        objeVen.PorcentajeFinal = tPorcentajeFinal.Text
        objeVen.PorcentajeComisionVehiculo = tPorcentajeComisionVehiculo.Text
        objeVen.Contado = teContado.EditValue
        objeVen.CreditoCorriente = teCreditoCorriente.EditValue
        objeVen.De1a30dias = te1a30dias.EditValue
        objeVen.De31a60dias = te31a60Dias.EditValue
        objeVen.De61amasdias = te61aMasDias.EditValue
        objeVen.PorcentajeCxR = tPorcentajeCXR.Text
        objeVen.Uc = Usuario
        objeVen.Um = Usuario
    End Sub

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tIdComision.Text = gvDatos.GetFocusedRowCellValue("IdComision")
        glueVendedor.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("IdVendedor")), -1, gvDatos.GetFocusedRowCellValue("IdVendedor"))
        tPorcentajeInicial.Text = gvDatos.GetFocusedRowCellValue("PorcentajeInicial")
        tPorcentajeFinal.Text = gvDatos.GetFocusedRowCellValue("PorcentajeFinal")
        tPorcentajeComisionVehiculo.Text = gvDatos.GetFocusedRowCellValue("PorcentajeComisionVehiculo")
        teContado.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("CONTADO")), 0.00, gvDatos.GetFocusedRowCellValue("CONTADO"))
        teCreditoCorriente.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("CREDITO CORRIENTE")), 0.00, gvDatos.GetFocusedRowCellValue("CREDITO CORRIENTE"))
        te1a30dias.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("DE 1 A 30 DIAS")), 0.00, gvDatos.GetFocusedRowCellValue("DE 1 A 30 DIAS"))
        te31a60Dias.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("DE 31 A 60 DIAS")), 0.00, gvDatos.GetFocusedRowCellValue("DE 31 A 60 DIAS"))
        te61aMasDias.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("DE 61 A MAS DIAS")), 0.00, gvDatos.GetFocusedRowCellValue("DE 61 A MAS DIAS"))
        tPorcentajeCXR.Text = gvDatos.GetFocusedRowCellValue("PorcentajeCxR")
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select IdVendedor,
                                                    [Nombre Completo],
                                                    Cedula,
                                                    ComisionGeneral,
                                                    IdZonaGeografica,
                                                    Login,
                                                    ComisionGeneral,
                                                    ComisionxRecuperacion,
                                                    uc,
                                                    um,
                                                    fc,
                                                    fm 
                                            From faVendedores 
                                            Where id_empresa = {0} And Activo = 1;", IdEmpresa), "Vendedor")
        gluevVendedor.Columns.Clear()
        glueVendedor.Properties.DataSource = ds.Tables(0)
        glueVendedor.Properties.ValueMember = "IdVendedor"
        glueVendedor.Properties.DisplayMember = "Nombre Completo"
        gluevVendedor.OptionsView.ColumnAutoWidth = False
        gluevVendedor.BestFitColumns()
        glueVendedor.Properties.BestFitMode = BestFitMode.BestFitResizePopup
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
                        objnVen.spfaComisionVendedor(objeVen)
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
