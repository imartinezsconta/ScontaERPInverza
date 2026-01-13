Imports Entidades
Imports Negocio
Imports DevExpress.XtraEditors.Repository
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraBars.Docking2010


Partial Public Class xfafDepreciacion
    Dim objnFG As New nFuncionesGenerales
    Dim objeSal As New eSalidas
    Dim objeSalD As New eSalidasDetalle
    Dim objnSal As New nSalidas
    Dim Crear As Boolean = False

    Dim ritCantidad As New RepositoryItemTextEdit
    Dim ritCosto As New RepositoryItemTextEdit
    Dim riglueMaq As New RepositoryItemGridLookUpEdit

    Private Sub Habilitar(ByVal Opc As Boolean)
        wuiBotones.Buttons(0).Properties.Enabled = Opc
        wuiBotones.Buttons(1).Properties.Enabled = Opc
        wuiBotones.Buttons(2).Properties.Enabled = Opc
        wuiBotones.Buttons(3).Properties.Enabled = Opc
        wuiBotones.Buttons(4).Properties.Enabled = Opc
        wuiBotones.Buttons(5).Properties.Enabled = Opc
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("SET DATEFORMAT DMY; 
                                                        Select  Q1.Año,
                                                                Q1.Contabilizado,
                                                                Q1.IdAsientoContable As [Id Asiento Contable], 
                                                                Q1.Mes,
                                                                Q1.IdDepreciacion,
                                                                Q1.Fecha,
                                                                Q1.Descripcion,
                                                                Q1.Anulado,
                                                                Q1.[Anulado Por],
                                                                Q1.[Fecha Anulacion]
                                                       From afDepreciacion As Q1
                                                       Where id_empresa = {0} 
                                                       Order By Q1.Fecha", IdEmpresa), "Depre")
            If dsm.Tables("Depre").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("Select  Q1.IdDepreciacion,
                                                                    Q1.Etiqueta,
                                                                    Q2.Descripcion As [Nombre Activo],
                                                                    Q1.[Dias Depreciados],
                                                                    Q1.[Depreciacion Aplicada],
                                                                    Q1.[Depreciacion Aplicada USD$],
                                                                    Q1.uc,
                                                                    Q1.fc 
                                                            From afDepreciacionDetalle As Q1 
                                                            Inner Join afActivosFijosDetalle As Q2 On 
                                                                Q1.Etiqueta = Q2.Etiqueta And 
                                                                Q1.id_empresa = Q2.id_empresa
                                                            Where Q1.id_empresa = {0}", IdEmpresa), "DepreDetalle")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("Depre").Columns("IdDepreciacion"), dsm.Tables("DepreDetalle").Columns("IdDepreciacion"), False)
                gcRegistros.DataSource = dsm.Tables("Depre")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvDetalle.OptionsView.ColumnAutoWidth = False

                gvRegistros.BestFitColumns()
                gvDetalle.BestFitColumns()
                gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfafDepreciacion_Load(sender As Object, e As EventArgs) Handles Me.Load
        Habilitar(True)
        ActualizarAP()
    End Sub

    Private Function ValidarMesCerrado(Fec As Date) As Boolean
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Cerrado From cPeriodoFiscal Where id_empresa = {2} and Año = {0} And Mes = {1}", Year(Fec), Month(Fec), IdEmpresa), "ValidarCierre")
        If ds.Tables(0).Rows(0).Item(0) = 0 Then
            Return False
        Else
            Return True
        End If
    End Function

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Actualizar"
                    ActualizarAP()
                Case "Depreciar"
                    Dim sDescripcion As String = String.Format("Depreciación de Activos Fijos correspondiente al mes de: {0} - {1}",
                                                               MonthName(Month(deFI.EditValue)),
                                                               Year(deFI.EditValue))

                    If ValidarMesCerrado(deFI.EditValue) Then
                        MsgBox("No se puede depreciar este mes porque se encuentra cerrado, por favor verifique", vbOKOnly, "Validación")
                        Exit Sub
                    End If

                    If MsgBox("¿Está seguro que va a depreciar el mes seleccionado?", vbYesNo, "Por favor elija la opción") = vbYes Then
                        objnFG.EjecutarComando(String.Format("
                                                                Execute [spafDepreciacion]
                                                                    {0},
                                                                    '{1}',
                                                                    '{2}',
                                                                    '{3}';
                                                             ", IdEmpresa, Format(deFI.EditValue, "yyyy/MM/dd"), sDescripcion, IdUsuario))
                        MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                        ActualizarAP()
                    End If
                Case "Borrar"
                    If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    If gvRegistros.GetFocusedRowCellValue("Contabilizado") = True And gvRegistros.GetFocusedRowCellValue("Id Asiento Contable") <> "" Then
                        MsgBox("La Depreciación ya se encuentra Contabilizada, por favor verificar", MsgBoxStyle.OkOnly, "Advertencia")
                        Exit Sub
                    End If
                    Try
                        If MsgBox("¿Está seguro que va a Borrar la depreciación seleccionada?", vbYesNo, "Por favor elija la opción") = vbYes Then
                            objnFG.EjecutarComando(String.Format("
                                                                Execute [spafBorrarDepreciacion]
                                                                    {0},
                                                                    '{1}',
                                                                    '{2}';
                                                             ", IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdDepreciacion"), IdUsuario))
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            ActualizarAP()
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Regresar"
                    Close()
                Case "Contabilizar"
                    Try
                        If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                            deFI.Select()
                            Exit Sub
                        End If
                        If gvRegistros.GetFocusedRowCellValue("Contabilizado") Or gvRegistros.GetFocusedRowCellValue("Anulado") = True Then
                            MsgBox("No se puede Contabilizar el registro porque ya esta contabilizado o anulado", vbOKOnly, "Advertencia")
                            Exit Sub
                        Else
                            objnFG.EjecutarComando(String.Format("  Execute [spContabilizarDepreciacionActivos]
                                                                        {0},
                                                                        {1},
                                                                        '',
                                                                        '{2}';", IdEmpresa,
                                                                                 gvRegistros.GetFocusedRowCellValue("IdDepreciacion"),
                                                                                 Usuario))
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            ActualizarAP()
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Descontabilizar"
                    Try
                        If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                            deFI.Select()
                            Exit Sub
                        End If
                        If gvRegistros.GetFocusedRowCellValue("Contabilizado") = False Or gvRegistros.GetFocusedRowCellValue("Anulado") Then
                            MsgBox("No se puede Descontabilizar el registro porque no está contabilizado o está anulado", vbOKOnly, "Advertencia")
                            Exit Sub
                        Else
                            If MsgBox("¿Está Seguro que desea Borrar este Registro?", vbYesNo, "Por favor elija Si o No") = vbYes Then
                                objnFG.EjecutarComando(String.Format("  Execute [spDescontabilizarDepreciacionActivos]
                                                                        {0},
                                                                        {1},
                                                                        '{3}',
                                                                        '{2}';",
                                                                    IdEmpresa,
                                                                    gvRegistros.GetFocusedRowCellValue("IdDepreciacion"),
                                                                    Usuario,
                                                                    gvRegistros.GetFocusedRowCellValue("Id Asiento Contable")))
                                MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                                ActualizarAP()
                            End If
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class
