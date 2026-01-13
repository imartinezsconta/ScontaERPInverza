
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors

Public Class xfCatalogoDeducciones
    Dim objNegFG As New nFuncionesGenerales
    Dim objNegDeducciones As New N_Deducciones
    Dim objEntDeducciones As New E_Deducciones

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format(" Select  IdDeduccion,
                                                        Descripcion,
                                                        Activa,
                                                        IdPagarA,
                                                        [Afecta Aguinaldo],
                                                        [Totalizar Liquidacion],
                                                        AP,
                                                        Proporcion,
                                                        [Valor Base],
                                                        [Antes INSS],
                                                        Clasificacion,
                                                        Coalesce(TipoNovedad,'-1') As TipoNovedad,
                                                        uc,
                                                        um,
                                                        fc,
                                                        fm
                                                From dhDeducciones Where id_empresa = {0}", IdEmpresa), "Deducciones")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.Columns.Item("IdDeduccion").Width = 60
        gvDatos.Columns.Item("Descripcion").Width = 200
        gvDatos.Columns.Item("Activa").Width = 60
        gvDatos.Columns.Item("IdPagarA").Width = 60
        gvDatos.Columns.Item("Afecta Aguinaldo").Width = 60
        gvDatos.Columns.Item("Totalizar Liquidacion").Width = 60
        gvDatos.Columns.Item("AP").Width = 50
        gvDatos.Columns.Item("Proporcion").Width = 60
        gvDatos.Columns.Item("Valor Base").Width = 80
        gvDatos.Columns.Item("Antes INSS").Width = 70
        gvDatos.Columns.Item("Clasificacion").Width = 120
        gvDatos.Columns.Item("TipoNovedad").Width = 70
        gvDatos.Columns.Item("uc").Width = 60
        gvDatos.Columns.Item("um").Width = 60
        gvDatos.Columns.Item("fc").Width = 100
        gvDatos.Columns.Item("fm").Width = 100
    End Sub

    Private Sub CargarBeneficiarios()
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select   IdPagarA,
                                                        [Razon Social],
                                                        [Pagarse A],
                                                        Direccion 
                                                From dhPagarRetA 
                                                Where id_empresa = {0}", IdEmpresa), "RetPagarA")
        gluePagarAFavor.Properties.DataSource = ds.Tables(0)
        gluePagarAFavor.Properties.ValueMember = "IdPagarA"
        gluePagarAFavor.Properties.DisplayMember = "Razon Social"
        gluevPagarA.OptionsView.ColumnAutoWidth = False
        gluevPagarA.BestFitColumns()
        gluePagarAFavor.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        If ds.Tables(0).Rows.Count = 0 Then
            MsgBox("No existen Beneficiarios a listar, por favor verifique", vbOKOnly, "Advertencia")
        End If
    End Sub

    Private Sub CargarNovedadINSS()
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("Select   TipoNovedad,
                                                        Descripcion,
                                                        Activa 
                                                From mseTipoNovedad 
                                                Where Activa = 1", IdEmpresa), "NovedadINSS")
        glueNovedadINSS.Properties.DataSource = ds.Tables(0)
        glueNovedadINSS.Properties.ValueMember = "TipoNovedad"
        glueNovedadINSS.Properties.DisplayMember = "Descripcion"
        gluevNovedadINSS.OptionsView.ColumnAutoWidth = False
        gluevNovedadINSS.BestFitColumns()
        glueNovedadINSS.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        If ds.Tables(0).Rows.Count = 0 Then
            MsgBox("No existen datos en el catálogo de Tipos de Novedades INSS a listar, por favor verifique", vbOKOnly, "Advertencia")
        End If
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        lcgControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = Not opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        teIdDeduccion.Text = String.Empty
        teDescripcion.Text = String.Empty
        ceAAP.Checked = False
        ceAntesINSS.Checked = False
        ceAplicada.Checked = False
        teProporcion.Text = String.Empty
        teValorBase.Text = String.Empty
        gluePagarAFavor.EditValue = -1
        ceAfectaAguinaldo.Checked = False
        ceTotalizarLiq.Checked = False
        ceDeduccionesMasivas.Checked = False
        cbeClasificacion.Text = String.Empty
        gluevNovedadINSS.EditingValue = "-1"
    End Sub

    Private Sub ControlesObjeto()
        objEntDeducciones.IdEmpresa = IdEmpresa
        objEntDeducciones.IdDeduccion = IIf(Val(teIdDeduccion.Text) = 0, 0, Val(teIdDeduccion.Text))
        objEntDeducciones.Descripcion = teDescripcion.Text
        objEntDeducciones.Activa = ceAplicada.Checked
        objEntDeducciones.IdPagarA = gluePagarAFavor.EditValue
        objEntDeducciones.AP = ceAAP.Checked
        objEntDeducciones.Proporcion = Val(teProporcion.EditValue)
        objEntDeducciones.ValorBase = IIf(teValorBase.Text = vbNullString, 0, Val(teValorBase.Text))
        objEntDeducciones.AntesINSS = ceAntesINSS.Checked
        objEntDeducciones.AfectarAguinaldo = ceAfectaAguinaldo.Checked
        objEntDeducciones.TotalizarLiquidacion = ceTotalizarLiq.Checked
        objEntDeducciones.CargaMasiva = ceDeduccionesMasivas.Checked
        objEntDeducciones.Clasificacion = cbeClasificacion.Text
        objEntDeducciones.TipoNovedad = glueNovedadINSS.EditValue
        objEntDeducciones.Uc = Usuario
        objEntDeducciones.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If teDescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("El campo Descripción no puede ser vacío", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            teDescripcion.Focus()
        ElseIf cbeClasificacion.Text = String.Empty Or cbeClasificacion.Text = "" Then
            Validar = False
            MsgBox("Debe seleccionar la Clasificación del Tipo de Deducción", vbOKOnly, "Advertencia")
            cbeClasificacion.Focus()
        End If
    End Function

    Private Sub xfCatalogoDeducciones_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Limpiar()
            tEmpresa.Text = IdEmpresa
            tRS.Text = RazonSocial
            CargarDatos()
            CargarBeneficiarios()
            CargarNovedadINSS()
            Habilitar(True)

            With Me.gluePagarAFavor.Properties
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
        tEmpresa.Text = gvDatos.GetFocusedRowCellValue("id_empresa")
        teIdDeduccion.Text = gvDatos.GetFocusedRowCellValue("IdDeduccion")
        teDescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
        ceAplicada.Checked = gvDatos.GetFocusedRowCellValue("Activa")
        gluePagarAFavor.EditValue = gvDatos.GetFocusedRowCellValue("IdPagarA")
        ceAAP.Checked = gvDatos.GetFocusedRowCellValue("AP")
        teProporcion.Text = gvDatos.GetFocusedRowCellValue("Proporcion")
        teValorBase.Text = gvDatos.GetFocusedRowCellValue("Valor Base")
        ceAntesINSS.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Antes INSS")), False, gvDatos.GetFocusedRowCellValue("Antes INSS"))
        ceAfectaAguinaldo.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Afecta Aguinaldo")), False, gvDatos.GetFocusedRowCellValue("Afecta Aguinaldo"))
        ceTotalizarLiq.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Totalizar Liquidacion")), False, gvDatos.GetFocusedRowCellValue("Totalizar Liquidacion"))
        ceDeduccionesMasivas.Checked = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Carga Masiva")), False, gvDatos.GetFocusedRowCellValue("Carga Masiva"))
        cbeClasificacion.Text = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("Clasificacion")), "", gvDatos.GetFocusedRowCellValue("Clasificacion"))
        glueNovedadINSS.EditValue = IIf(IsDBNull(gvDatos.GetFocusedRowCellValue("TipoNovedad")), "-1", gvDatos.GetFocusedRowCellValue("TipoNovedad"))
        teDescripcion.Focus()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Crear"
                    Habilitar(False)
                    Limpiar()
                    teDescripcion.Focus()
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                Case "Guardar"
                    If Validar() Then
                        ControlesObjeto()
                        objNegDeducciones.abDeducciones(objEntDeducciones)
                        CargarDatos()
                        Limpiar()
                        Habilitar(True)
                    End If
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

    Private Sub gluePagarAFavor_Popup(sender As Object, e As EventArgs) Handles gluePagarAFavor.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueNovedadINSS_Popup(sender As Object, e As EventArgs) Handles glueNovedadINSS.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
