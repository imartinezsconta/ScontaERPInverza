Imports DevExpress.XtraBars.Docking2010
Imports Entidades
Imports Negocio
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraEditors.Controls
Imports DevExpress
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraEditors

Partial Public Class xfafDistribucionxCC
    Public Transaccion As Boolean
    Dim objnFG As New nFuncionesGenerales
    Dim objeC As New eConciliacion
    Dim objeCD As New eConciliacionDetalle
    Dim objnC As New nConciliacion
    Dim Crear As Boolean = False

    Dim nIdBanco As Integer
    Dim nIdCuenta As Integer
    Dim sNoCuenta As String
    Dim sBanco As String

    Private Sub CargarAP()
        ModuloAccesado = 4
        'CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcMaestro.Enabled = Not Opc
        gcDetalle.Enabled = Not Opc

        wuiBotones.Buttons(0).Properties.Enabled = Opc
        wuiBotones.Buttons(1).Properties.Enabled = Opc
        wuiBotones.Buttons(2).Properties.Enabled = Opc
    End Sub

    Public Sub ActualizarAP()
        'Dim Fi As String
        Dim dsm As New DataSet
        'Dim Ff As String

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Set DateFormat DMY;
                                                        Select  Q1.Etiqueta,
                                                                Q1.IdCentroCosto,
                                                                Q2.Descripcion As [Centro de Costo],
                                                                Q1.[Fecha Inicial],
                                                                Q1.[Fecha Final],
                                                                Q1.Valor,
                                                                Q2.uc,
                                                                Q2.um,
                                                                Q1.fc,
                                                                Q1.fm
                                                        From afActivosFijosDetallexCentroCosto As Q1 
                                                        Inner Join cCentrosCostos As Q2 On 
                                                            Q1.id_empresa = Q2.id_empresa And
                                                            Q1.IdCentroCosto = Q2.IdCentroCosto
                                                        Where Q1.id_empresa = {0};", IdEmpresa), "DxCC")
            If dsm.Tables("DxCC").Rows.Count > 0 Then
                gcRegistros.DataSource = dsm.Tables("DxCC")

                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("Valor").Summary.Add(Data.SummaryItemType.Sum, "Valor", "{0:n4}")

                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
                gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("Select * 
                                                From cCentrosCostos 
                                                Where id_empresa = {0} And Activo = 1;", IdEmpresa), "CatalogoCC")
            gluevCC.Columns.Clear()
            glueCC.Properties.DataSource = ds.Tables(0)
            glueCC.Properties.ValueMember = "IdCentroCosto"
            glueCC.Properties.DisplayMember = "Descripcion"
            glueCC.Properties.View.OptionsView.ColumnAutoWidth = False
            gluevCC.BestFitColumns()
            glueCC.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Limpiar()
        Try
            glueCC.EditValue = -1
            gvDetalleEntrada.Columns.Clear()
            gcDetalleEntrada.DataSource = Nothing
            glueCC.EditValue = -1
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Refrescar"
                    ActualizarAP()
                Case "Crear"
                    Try
                        Habilitar(False)
                        Limpiar()
                        CargarAuxiliares()
                        ModuloAccesado = 4
                        CargarFechas(ModuloAccesado, deFechaInicial.EditValue, deFechaFinal.EditValue, False)
                        xtcPestañas.SelectedTabPageIndex = 1
                        glueCC.Focus()
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Borrar"
                    If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    'If gvRegistros.GetFocusedRowCellValue("Finalizada") Then
                    '    MsgBox("No se puede Borrar la Conciliación porque ya esta Finalizada", vbOKOnly, "Advertencia")
                    '    Exit Sub
                    'Else
                    If MsgBox("¿Esta seguro que desea Borrar la Distribución de Centros de Costos seleccionada?", vbYesNo, "Empresa: " & IdEmpresa & " - " & RazonSocial) = vbYes Then
                        objnFG.EjecutarComando(String.Format(
                                        "/*Update bcDocumentos  
                                         Set 
                                            Conciliado = 0, 
                                            FechaConciliacion = NULL 
                                        Where id_empresa = {0} And IdDocumento IN
                                            (Select IdDocumento From bcConciliacionDetalle 
                                            Where id_empresa = {0} And IdConciliacion = {3} And IdBanco = {1}
                                            And IdCuenta = {2} And IdDocumento = bcDocumentos.IdDocumento) 
                                            And IdTipoDocumento <> 6 And IdBanco = {1} And IdCuenta = {2};

                                        Update bcDocumentos 
                                        Set 
                                            [Conciliado Destino] = 0, 
                                            FechaConciliacion = NULL 
                                        Where id_empresa = {0} And IdDocumento IN
                                            (Select IdDocumento From bcConciliacionDetalle 
                                            Where id_empresa = {0} And IdConciliacion = {3} And IdBanco = {1}
                                            And IdCuenta = {2} And IdDocumento = bcDocumentos.IdDocumento 
                                            And Transaccion = 1) And IdTipoDocumento = 6 And IdBanco = {1} And IdCuenta = {2};

                                        Update bcDocumentos 
                                        Set 
                                            Conciliado = 0, 
                                            FechaConciliacion = NULL 
                                        Where id_empresa = {0} And IdDocumento IN
                                            (Select IdDocumento From bcConciliacionDetalle 
                                            Where id_empresa = {0} And IdConciliacion = {3} And IdBanco = {2}
                                            And IdCuenta = {2} And IdDocumento = bcDocumentos.IdDocumento 
                                            And Transaccion = 0) And IdTipoDocumento = 6 And IdBanco = {1} And IdCuenta = {2};

                                        Delete From bcConciliacionDetalle Where id_empresa = {0} And IdBanco = {1} And IdCuenta = {2} And IdConciliacion = {3};

                                        Delete From bcConciliacion Where id_empresa = {0} And IdBanco = {1} And IdCuenta = {2} And IdConciliacion = {3};*/ ",
                                        IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdBanco"),
                                        gvRegistros.GetFocusedRowCellValue("IdCuenta"), gvRegistros.GetFocusedRowCellValue("IdConciliacion")))
                        MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                        ActualizarAP()
                    Else
                        Exit Sub
                    End If
                    'End If
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfafDistribucionxCC_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        With Me.glueCC.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        CargarAP()
        Habilitar(True)
        ActualizarAP()
    End Sub

    Private Sub wuiBotonesAcciones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotonesAcciones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString
            Dim i As Integer = 0
            Dim dv As New DataSet

            Select Case tag
                Case "Actualizar Catalogos"
                    CargarAuxiliares()
                Case "Finalizar"
                    Try
                        For i = 0 To gvDetalleEntrada.RowCount - 1
                            If gvDetalleEntrada.GetRowCellValue(i, "Distribuir") Then

                                dv = objnFG.Consultas(String.Format("   SELECT COALESCE(COUNT(aafdcc.Etiqueta),0)
                                                                        FROM afActivosFijosDetallexCentroCosto AS aafdcc
                                                                        WHERE aafdcc.id_empresa = {0} AND etiqueta = '{1}'
                                                                        AND aafdcc.[Fecha Inicial] BETWEEN '{2}' AND '{3}'",
                                                                    IdEmpresa,
                                                                    gvDetalleEntrada.GetRowCellValue(i, "Etiqueta"),
                                                                    Format(deFechaInicial.EditValue, "yyyy/MM/dd"),
                                                                    Format(deFechaFinal.EditValue, "yyyy/MM/dd")), "VF")

                                If dv.Tables(0).Rows(0).Item(0) >= 1 Then
                                    MsgBox(String.Format("Ya existe una distribución para el Activo Fijo: '{0}', en el rango de fecha inicial, por favor verifique", gvDetalleEntrada.GetRowCellValue(i, "Etiqueta")), vbOKOnly, "Advertencia")
                                    gvDetalleEntrada.SetRowCellValue(i, "Distribuir", False)
                                    Exit Sub
                                End If

                                dv = objnFG.Consultas(String.Format("   SELECT COALESCE(COUNT(aafdcc.Etiqueta),0)
                                                                        FROM afActivosFijosDetallexCentroCosto AS aafdcc
                                                                        WHERE aafdcc.id_empresa = {0} AND etiqueta = '{1}'
                                                                        AND aafdcc.[Fecha Final] BETWEEN '{2}' AND '{3}'",
                                                                    IdEmpresa,
                                                                    gvDetalleEntrada.GetRowCellValue(i, "Etiqueta"),
                                                                    Format(deFechaInicial.EditValue, "yyyy/MM/dd"),
                                                                    Format(deFechaFinal.EditValue, "yyyy/MM/dd")), "VF")

                                If dv.Tables(0).Rows(0).Item(0) >= 1 Then
                                    MsgBox(String.Format("Ya existe una distribución para el Activo Fijo: '{0}', en el rango de fecha final, por favor verifique", gvDetalleEntrada.GetRowCellValue(i, "Etiqueta")), vbOKOnly, "Advertencia")
                                    gvDetalleEntrada.SetRowCellValue(i, "Distribuir", False)
                                    Exit Sub
                                End If

                                objnFG.EjecutarComando(String.Format("Execute [spafActivosFijosDetallexCentroCosto] {0},
                                                                                                                    '{1}',
                                                                                                                    {2},
                                                                                                                    '{3}',
                                                                                                                    '{4}',
                                                                                                                    {5},
                                                                                                                    '{6}'",
                                                                     IdEmpresa,
                                                                     gvDetalleEntrada.GetRowCellValue(i, "Etiqueta"),
                                                                     glueCC.EditValue,
                                                                     Format(deFechaInicial.EditValue, "yyyy/MM/dd"),
                                                                     Format(deFechaFinal.EditValue, "yyyy/MM/dd"),
                                                                     gvDetalleEntrada.GetRowCellValue(i, "Sub Total"),
                                                                     Usuario, "Grabar"))
                            End If
                            'gvDetalleEntrada.SetRowCellValue(i, "Distribuir", False)
                        Next
                        Habilitar(True)
                        Limpiar()
                        xtcPestañas.SelectedTabPageIndex = 0
                        CargarAP()
                        ActualizarAP()
                        CargarAuxiliares()
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Crear - Actualizar"
                    Try
                        Dim ds As New DataSet

                        If glueCC.EditValue = -1 Then
                            MsgBox("Debes seleccionar el Centro de Costo donde se hará la Distribución para poder continuar", vbOKOnly, "Advertencia")
                            glueCC.Select()
                            Exit Sub
                        End If

                        ds = objnFG.Consultas(String.Format("
                                                    SELECT	aaf.IdLoteActivo, 
					                                        CASE WHEN aaf.[Carga Inicial] = 0
						                                        THEN aafd.[Fecha Compra]
						                                        ELSE aaf.[Fecha Ingreso]
					                                        END,
					                                        aaf.[Tasa Cambio],
					                                        aafd.IdLoteDetalle, 
					                                        aafd.Etiqueta,
                                                            aafd.Descripcion,
		      		                                        aafd.Clasificacion, 
		      		                                        aafd.[Vida Util], 
		      		                                        aafd.[Sub Total],
		      		                                        aaf.[Carga Inicial],
                                                            Convert(Bit,0) As Distribuir
			                                        FROM afActivosFijos AS aaf
			                                        INNER JOIN afActivosFijosDetalle AS aafd ON 
				                                        aafd.id_empresa = aaf.id_empresa AND 
				                                        aafd.IdLoteActivo = aaf.IdLoteActivo
			                                        WHERE aaf.id_empresa = {0} AND 
			                                        /*afd.[Fecha Compra] <= @FechaDep AND */
			                                        COALESCE(aafd.[Depreciacion Acumulada],0) < aafd.[Valor Compra] AND
			                                        aafd.Disponible > 0 AND aafd.[Vida Util] > 0;",
                                                    IdEmpresa), "Activos")

                        If ds.Tables("Activos").Rows.Count > 0 Then
                            gcDetalleEntrada.DataSource = ds.Tables("Activos")

                            gvDetalleEntrada.OptionsView.ColumnAutoWidth = False
                            gvDetalleEntrada.BestFitColumns()
                            gvDetalleEntrada.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Marcar Todo"
                    'Dim i As Integer = 0

                    Try
                        For i = 0 To gvDetalleEntrada.RowCount - 1
                            gvDetalleEntrada.SetRowCellValue(i, "Distribuir", True)
                        Next
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Desmarcar Todo"
                    'Dim i As Integer = 0

                    Try
                        For i = 0 To gvDetalleEntrada.RowCount - 1
                            gvDetalleEntrada.SetRowCellValue(i, "Distribuir", False)
                        Next
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Aplicar Detalle"
                    AplicarDetallesConciliacion()
                Case "Regresar"
                    'Close()
                    Habilitar(True)
                    Limpiar()
                    xtcPestañas.SelectedTabPageIndex = 0
                    CargarAP()
                    ActualizarAP()
                    CargarAuxiliares()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvDetalleEntrada_InitNewRow(sender As Object, e As InitNewRowEventArgs) Handles gvDetalleEntrada.InitNewRow
        Dim Vista As GridView = CType(sender, GridView)
        If Moneda = "C$" Then
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Linea"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdDocumento"), "")
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdTipoDocumento"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Transaccion"), False)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Beneficiario"), "")
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("NoDocumento"), "")
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Concepto"), "")
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Fecha"), String.Format(Now(), "yyyy/MM/dd"))
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("MontoC$"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("TC"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Conciliado"), False)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Banco"), False)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Local"), False)
            'deFecha.Enabled = False
        Else
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Linea"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdDocumento"), "")
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdTipoDocumento"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Transaccion"), False)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Beneficiario"), "")
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("NoDocumento"), "")
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Concepto"), "")
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Fecha"), String.Format(Now(), "yyyy/MM/dd"))
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("MontoU$"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("TC"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Conciliado"), False)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Banco"), False)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Local"), False)
            'deFecha.Enabled = False
        End If
    End Sub

    Private Sub gvDetalleEntrada_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvDetalleEntrada.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub

    Private Sub glueCuentasBancos_EditValueChanged(sender As Object, e As EventArgs) Handles glueCC.EditValueChanged
        'Try
        '    If glueCC.EditValue <> "-1" Then
        '        nIdBanco = glueCC.GetSelectedDataRow("IdBanco")
        '        nIdCuenta = glueCC.GetSelectedDataRow("IdCuenta")
        '        sNoCuenta = glueCC.GetSelectedDataRow("NoCuenta")
        '        sBanco = glueCC.GetSelectedDataRow("Nombre Banco")
        '    End If
        'Catch ex As Exception
        '    MsgBox(ex.Message)
        'End Try
    End Sub

    Private Sub CalcularCambios()
        'CargarMaestro(glueCC.GetSelectedDataRow("IdBanco"), glueCC.GetSelectedDataRow("IdCuenta"),
        '                          glueCC.GetSelectedDataRow("NoCuenta"), Val(tID.EditValue))
        'Dim tIngresos As Double = 0
        'Dim tIngresosF As Double = 0
        'Dim tEgresos As Double = 0
        'Dim tEgresosF As Double = 0

        'For i As Integer = 0 To gvDetalleEntrada.DataRowCount - 1
        '    If Moneda = "C$" Then
        '        If gvDetalleEntrada.GetRowCellValue(i, "Banco") And gvDetalleEntrada.GetRowCellValue(i, "Local") And gvDetalleEntrada.GetRowCellValue(i, "Ingreso") Then
        '            tIngresos = tIngresos + gvDetalleEntrada.GetRowCellValue(i, "MontoC$")
        '        ElseIf gvDetalleEntrada.GetRowCellValue(i, "Banco") And gvDetalleEntrada.GetRowCellValue(i, "Local") And Not gvDetalleEntrada.GetRowCellValue(i, "Ingreso") Then
        '            tEgresos = tEgresos + gvDetalleEntrada.GetRowCellValue(i, "MontoC$")
        '        ElseIf Not gvDetalleEntrada.GetRowCellValue(i, "Banco") And gvDetalleEntrada.GetRowCellValue(i, "Local") And gvDetalleEntrada.GetRowCellValue(i, "Ingreso") Then
        '            tIngresosF = tIngresosF + gvDetalleEntrada.GetRowCellValue(i, "MontoC$")
        '        ElseIf Not gvDetalleEntrada.GetRowCellValue(i, "Banco") And gvDetalleEntrada.GetRowCellValue(i, "Local") And Not gvDetalleEntrada.GetRowCellValue(i, "Ingreso") Then
        '            tEgresosF = tEgresosF + gvDetalleEntrada.GetRowCellValue(i, "MontoC$")
        '        End If
        '    Else
        '        If gvDetalleEntrada.GetRowCellValue(i, "Banco") And gvDetalleEntrada.GetRowCellValue(i, "Local") And gvDetalleEntrada.GetRowCellValue(i, "Ingreso") Then
        '            tIngresos = tIngresos + gvDetalleEntrada.GetRowCellValue(i, "MontoU$")
        '        ElseIf gvDetalleEntrada.GetRowCellValue(i, "Banco") And gvDetalleEntrada.GetRowCellValue(i, "Local") And Not gvDetalleEntrada.GetRowCellValue(i, "Ingreso") Then
        '            tEgresos = tEgresos + gvDetalleEntrada.GetRowCellValue(i, "MontoU$")
        '        ElseIf Not gvDetalleEntrada.GetRowCellValue(i, "Banco") And gvDetalleEntrada.GetRowCellValue(i, "Local") And gvDetalleEntrada.GetRowCellValue(i, "Ingreso") Then
        '            tIngresosF = tIngresosF + gvDetalleEntrada.GetRowCellValue(i, "MontoU$")
        '        ElseIf Not gvDetalleEntrada.GetRowCellValue(i, "Banco") And gvDetalleEntrada.GetRowCellValue(i, "Local") And Not gvDetalleEntrada.GetRowCellValue(i, "Ingreso") Then
        '            tEgresosF = tEgresosF + gvDetalleEntrada.GetRowCellValue(i, "MontoU$")
        '        End If
        '    End If
        'Next i

        'teIngresos.EditValue = tIngresos
        'teIngresosFlotantes.EditValue = tIngresosF
        'teEgresos.EditValue = tEgresos
        'teEgresosFlotantes.EditValue = tEgresosF
        'teSaldoFinal.EditValue = Val(teSaldoInicial.EditValue) + Val(teIngresos.EditValue) - Val(teEgresos.EditValue) +
        '    Val(teIngresosFlotantes.EditValue) - Val(teEgresosFlotantes.EditValue)
        'teSaldoFinalConciliacion.EditValue = Val(teSaldoFinalBanco.EditValue) - Val(teEgresosFlotantes.EditValue) +
        '            Val(teIngresosFlotantes.EditValue) - Val(teSaldoFinal.EditValue)
    End Sub

    Private Sub AplicarDetallesConciliacion()
        Try
            If Validar() Then
                For i As Integer = 0 To gvDetalleEntrada.DataRowCount - 1
                    'If Moneda = "C$" Then
                    '    objnC.spConciliaDetalle(IdEmpresa,
                    '                        Val(teSaldoFinalBanco.EditValue),
                    '                        Val(tID.EditValue),
                    '                        gvDetalleEntrada.GetRowCellValue(i, "Linea"),
                    '                        gvDetalleEntrada.GetRowCellValue(i, "Banco"),
                    '                        gvDetalleEntrada.GetRowCellValue(i, "Local"),
                    '                        Usuario,
                    '                        glueCC.GetSelectedDataRow("IdBanco"),
                    '                        glueCC.GetSelectedDataRow("IdCuenta")
                    '                        )
                    'Else
                    '    objnC.spConciliaDetalleDolares(IdEmpresa,
                    '                        Val(teSaldoFinalBanco.EditValue),
                    '                        Val(tID.EditValue),
                    '                        gvDetalleEntrada.GetRowCellValue(i, "Linea"),
                    '                        gvDetalleEntrada.GetRowCellValue(i, "Banco"),
                    '                        gvDetalleEntrada.GetRowCellValue(i, "Local"),
                    '                        Usuario,
                    '                        glueCC.GetSelectedDataRow("IdBanco"),
                    '                        glueCC.GetSelectedDataRow("IdCuenta")
                    '                        )
                    'End If

                Next i
            Else
                Exit Sub
            End If
            'CargarMaestro(glueCC.GetSelectedDataRow("IdBanco"), glueCC.GetSelectedDataRow("IdCuenta"),
            '                      glueCC.GetSelectedDataRow("NoCuenta"), Val(tID.EditValue))
            'CargarDetalle(glueCC.GetSelectedDataRow("IdBanco"), glueCC.GetSelectedDataRow("IdCuenta"),
            '                      glueCC.GetSelectedDataRow("NoCuenta"), Val(tID.EditValue))
            CargarAuxiliares()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvDetalleEntrada_CellValueChanged(sender As Object, e As CellValueChangedEventArgs) Handles gvDetalleEntrada.CellValueChanged
        If e.Column.FieldName.ToString = "Banco" Then
            CalcularCambios()
        End If
    End Sub

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub riglueCC_Popup(sender As Object, e As EventArgs) Handles riglueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Function BuscarTC() As Double
        'Dim ds As New DataSet
        'Dim Fecha As String
        'Try
        '    deFecha.EditValue = IIf(deFecha.EditValue = Nothing, Now, deFecha.EditValue)
        '    Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
        '    ds = objnFG.Consultas(String.Format("Select Case When ValorOficial Is Null Then 0 Else ValorOficial End From cTasaCambio Where Fecha = '{0}'", Fecha), "TasaCambio")
        'Catch ex As Exception
        '    MsgBox(ex.Message)
        'End Try
        'If IsDBNull(ds.Tables(0).Rows.Count) Then
        '    Return 0
        'ElseIf ds.Tables(0).Rows.Count > 0 Then
        '    Return ds.Tables(0).Rows(0).Item(0)
        'Else
        '    Return 0
        'End If
    End Function

    Private Function Validar() As Boolean
        Validar = True
        Try
            If glueCC.EditValue.ToString = -1 Then
                MsgBox("Debe seleccionar el Centro de Costos para poder continuar", vbRetry, "Advertencia")
                Validar = False
                glueCC.Focus()
                'ElseIf Val(tTC.Text) <= 0 Then
                '    MsgBox("Debe registrar el tipo de cambio para la fecha utilizada", vbRetry, "Advertencia")
                '    Validar = False
                '    tTC.Focus()
                'ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                '    Validar = False
                '    MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                '    deFecha.Focus()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function

End Class