Imports DevExpress
Imports Negocio

Public Class xfModificarListaPreciosPoliza
    Dim objnFG As New nFuncionesGenerales

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Try
            Me.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

#Region "LOAD"
    Private Sub xfModificarListaPreciosPoliza_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        tTC.EditValue = BuscarTC()
        'CargarProductos()
    End Sub
#End Region

#Region "Aceptar"
    Private Sub sbAceptar_Click(sender As Object, e As EventArgs) Handles sbAceptar.Click
        Try
            If MsgBox("¿Esta seguro que desea grabar todos los precios modificados?", vbYesNo, "Por favor elija su opción") = vbYes Then
                GrabarNuevoPrecio()
                CargarProductos()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "BuscarTC"
    Private Function BuscarTC() As Double
        Dim ds As New DataSet
        Dim Fecha As String
        Try
            Fecha = String.Format("{0}/{1}/{2}", Format(Year(Now()), "0000"), Format(Month(Now()), "00"), Format(Microsoft.VisualBasic.Day(Now()), "00"))
            ds = objnFG.Consultas(String.Format("SELECT COALESCE(ValorOficial,0.0000)
                                                FROM cTasaCambio 
                                                WHERE Fecha = '{0}'", Fecha), "TasaCambio")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        If ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item(0)
        Else
            Return 0
        End If
    End Function
#End Region

#Region "Grabar Nuevo Precio"
    Private Sub GrabarNuevoPrecio()
        Dim i As Integer
        Dim IdPago As Integer = 0
        Dim dsm As New DataSet
        Dim dt As New DataSet
        Dim dm As New DataSet
        Dim sVL As String = String.Empty

        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "Nuevo Precio") > 0 Then
                    objnFG.EjecutarComando(String.Format("
                        Update ciCatalogoEP
                        SET
                            [Precio Venta] = {2}
                        WHERE id_empresa = {0} And IdEquipoProducto = '{1}'
                    ", IdEmpresa,
                      gvRegistros.GetRowCellValue(i, "IdEquipoProducto"),
                     gvRegistros.GetRowCellValue(i, "Nuevo Precio")))
                End If
            Next i
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "CargarProductos"
    Private Sub CargarProductos()
        Try
            Dim dsm As New DataSet

            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()

            objnFG.ConsultaEspecial(dsm, String.Format("
                            SELECT	cce.IdEquipoProducto, 
		                            cce.[Codigo Alterno], 
		                            cce.Descripcion,
      	                            cce.[Unidad Medida], 
      	                            cce.[Precio Venta],
      	                            cce.[Precio Dolarizado],
      	                            COALESCE(me.[Porcentaje Costo Administrativo],0) AS [Porcentaje Costo Administrativo], 
      	                            COALESCE(me.[Margen Utilidad],0) AS [Margen Utilidad],
      	                            cmp.Cantidad,
		                            cmp.[Costo Unitario U$],
		                            cmp.[Costo Total U$],
		                            IIF(cce.[Precio Dolarizado] = 1,(
			                            (
				                            (cmp.[Costo Unitario U$] / (100 - (me.[Porcentaje Costo Administrativo] + me.[Margen Utilidad])) * 100)	
			                            )
		                            ),0) AS [Precio Sugerido U$],
		                            IIF(cce.[Precio Dolarizado] = 0,(
			                            (cmp.[Costo Unitario U$] / (100 - (me.[Porcentaje Costo Administrativo] + me.[Margen Utilidad])) * 100) * {2}
		                            ),0) AS [Precio Sugerido C$],
		                            IIF(cce.[Precio Venta] = 0,
		                            (
			                            IIF(cce.[Precio Dolarizado] = 1,
				                            (
					                            (cmp.[Costo Unitario U$] / (100 - (me.[Porcentaje Costo Administrativo] + me.[Margen Utilidad])) * 100)	
				                            ),
				                            (
					                            (cmp.[Costo Unitario U$] / (100 - (me.[Porcentaje Costo Administrativo] + me.[Margen Utilidad])) * 100) * 36.6243
				                            )
			                            )	
		                            ),
		                            0.00) AS [Nuevo Precio]
                            FROM ciMLiquidacionPoliza AS cmp 
                            INNER JOIN mseEmpresas AS me ON 
	                            me.id_empresa = cmp.id_empresa
                            INNER JOIN ciCatalogoEP AS cce ON 
	                            cce.id_empresa = cmp.id_empresa AND 
	                            cce.IdEquipoProducto = cmp.IdProducto
                            WHERE cmp.id_empresa = {0} AND cmp.NumeroPoliza = '{1}' AND 
                            cce.Transaccional = 1;",
                            IdEmpresa,
                            teNoPoliza.EditValue,
                            Val(tTC.EditValue)), "Productos")

            If dsm.Tables("Productos").Rows.Count > 0 Then
                gcRegistros.DataSource = dsm.Tables("Productos")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()

                ritPagoActualC.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
                ritPagoActualC.Mask.EditMask = "n6"
                ritPagoActualC.DisplayFormat.FormatType = Utils.FormatType.Numeric
                ritPagoActualC.DisplayFormat.FormatString = "n6"

                gvRegistros.Columns("IdEquipoProducto").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("IdEquipoProducto").Width = 90
                gvRegistros.Columns("Codigo Alterno").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Codigo Alterno").Width = 90
                gvRegistros.Columns("Descripcion").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Descripcion").Width = 240
                gvRegistros.Columns("Unidad Medida").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Unidad Medida").Width = 120
                gvRegistros.Columns("Precio Dolarizado").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Precio Dolarizado").Width = 80
                gvRegistros.Columns("Precio Venta").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Precio Venta").Width = 60
                gvRegistros.Columns("Precio Venta").ColumnEdit = ritPagoActualC

                ritPagoActualD.DisplayFormat.FormatType = Utils.FormatType.Numeric
                ritPagoActualD.DisplayFormat.FormatString = "n6"
                ritPagoActualD.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
                ritPagoActualD.Mask.EditMask = "n6"

                gvRegistros.Columns("Nuevo Precio").OptionsColumn.AllowEdit = True
                gvRegistros.Columns("Nuevo Precio").ColumnEdit = ritPagoActualD
                gvRegistros.Columns("Nuevo Precio").Width = 90

                gvRegistros.Columns("Precio Sugerido C$").OptionsColumn.AllowEdit = True
                gvRegistros.Columns("Precio Sugerido C$").ColumnEdit = ritPagoActualD
                gvRegistros.Columns("Precio Sugerido C$").Width = 120

                gvRegistros.Columns("Costo Unitario U$").OptionsColumn.AllowEdit = True
                gvRegistros.Columns("Costo Unitario U$").ColumnEdit = ritPagoActualD
                gvRegistros.Columns("Costo Unitario U$").Width = 120

                gvRegistros.Columns("Costo Total U$").OptionsColumn.AllowEdit = True
                gvRegistros.Columns("Costo Total U$").ColumnEdit = ritPagoActualD
                gvRegistros.Columns("Costo Total U$").Width = 90

                gvRegistros.Columns("Precio Sugerido U$").OptionsColumn.AllowEdit = True
                gvRegistros.Columns("Precio Sugerido U$").ColumnEdit = ritPagoActualD
                gvRegistros.Columns("Precio Sugerido U$").Width = 90
            Else
                MsgBox("No hay registros de Productos o Servicios", vbOKOnly, "Advertencia")
                sbAceptar.Enabled = False
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "DesmarcarTodo"
    Private Sub sbDesmarcarTodo_Click(sender As Object, e As EventArgs) Handles sbDesmarcarTodo.Click
        Try
            For i = 0 To gvRegistros.DataRowCount - 1
                If gvRegistros.GetRowCellValue(i, "Nuevo Precio") > 0 And gvRegistros.GetRowCellValue(i, "Nuevo Precio") > 0 Then
                    gvRegistros.SetRowCellValue(i, "Nuevo Precio", 0)
                End If
            Next i
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbActualizar_Click(sender As Object, e As EventArgs) Handles sbActualizar.Click
        If teNoPoliza.EditValue = "" Or teNoPoliza.EditValue = vbNullString Then
            MsgBox("Por favor debe digitar un número de póliza válido para visualizar los datos, verifique", vbOKOnly, "Advertencia")
            Exit Sub
        End If
        CargarProductos()
    End Sub
#End Region
End Class