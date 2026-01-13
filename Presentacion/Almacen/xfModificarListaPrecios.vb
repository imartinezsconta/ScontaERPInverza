Imports DevExpress
Imports Negocio

Public Class xfModificarListaPrecios
    Dim objnFG As New nFuncionesGenerales

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Try
            Me.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

#Region "LOAD"
    Private Sub xfModificarListaPrecios_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        tTC.EditValue = BuscarTC()
        CargarProductos()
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

            If RegistraVehiculos Then
                objnFG.ConsultaEspecial(dsm, String.Format("
                            SELECT	cce.IdEquipoProducto, 
		                            cce.[Codigo Alterno], 
		                            cce.Descripcion,
      	                            cce.[Unidad Medida], 
      	                            cce.[Precio Venta],
      	                            0.00 AS [Nuevo Precio],
      	                            COALESCE(cce.[Tipo Vehiculo],'') AS [Tipo Vehiculo], 
      	                            COALESCE(cce.Marca,'') AS Marca, 
      	                            COALESCE(cce.Modelo,'') AS Modelo, 
      	                            COALESCE(cce.Clase,'') AS Clase,
      	                            COALESCE(cce.Color,'') AS Color, 
      	                            COALESCE(cce.Chasis,'') AS Chasis, 
      	                            COALESCE(cce.Motor,'') AS Motor, 
      	                            COALESCE(cce.VIN,'') AS VIN, 
      	                            COALESCE(cce.Cilindros,0) AS Cilindros, 
      	                            COALESCE(cce.Cilindraje,'') AS Cilindraje,
      	                            COALESCE(cce.Combustible,'') AS Combustible, 
      	                            COALESCE(cce.[Numero Asiento],0) AS [Numero Asiento], 
      	                            COALESCE(cce.[Numero Pasajeros],0) AS [Numero Pasajeros],
      	                            COALESCE(cce.Declaracion,'') AS Declaracion,
      	                            COALESCE(cce.[Año],0) AS [Año],
      	                            cce.[Precio Dolarizado],
      	                            COALESCE(cce.Margen,0.00) AS Margen 
                            FROM ciCatalogoEP AS cce
                            WHERE cce.id_empresa = {0} AND 
                            cce.Transaccional = 1;", IdEmpresa), "Productos")
            Else
                objnFG.ConsultaEspecial(dsm, String.Format("
                            SELECT	cce.IdEquipoProducto, 
		                            cce.[Codigo Alterno], 
		                            cce.Descripcion,
      	                            cce.[Unidad Medida], 
      	                            cce.[Precio Dolarizado],
      	                            COALESCE(cce.Margen,0.00) AS Margen, 
      	                            cce.[Precio Venta],
      	                            0.00 AS [Nuevo Precio]
                            FROM ciCatalogoEP AS cce
                            WHERE cce.id_empresa = {0} AND 
                            cce.Transaccional = 1;", IdEmpresa), "Productos")
            End If

            If dsm.Tables("Productos").Rows.Count > 0 Then
                gcRegistros.DataSource = dsm.Tables("Productos")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()

                ritPagoActualC.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
                ritPagoActualC.Mask.EditMask = "n2"
                ritPagoActualC.DisplayFormat.FormatType = Utils.FormatType.Numeric
                ritPagoActualC.DisplayFormat.FormatString = "n2"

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
                gvRegistros.Columns("Margen").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Margen").Width = 80
                gvRegistros.Columns("Precio Venta").OptionsColumn.AllowEdit = False
                gvRegistros.Columns("Precio Venta").Width = 60
                gvRegistros.Columns("Precio Venta").ColumnEdit = ritPagoActualC

                'If RegistraVehiculos Then
                '    gvRegistros.Columns("Tipo Vehiculo").OptionsColumn.AllowEdit = False
                '    gvRegistros.Columns("Tipo Vehiculo").Width = 150
                '    gvRegistros.Columns("Marca").OptionsColumn.AllowEdit = False
                '    gvRegistros.Columns("Marca").Width = 150
                '    gvRegistros.Columns("Modelo").OptionsColumn.AllowEdit = False
                '    gvRegistros.Columns("Modelo").Width = 150
                '    gvRegistros.Columns("Clase").OptionsColumn.AllowEdit = False
                '    gvRegistros.Columns("Clase").Width = 150
                '    gvRegistros.Columns("Color").OptionsColumn.AllowEdit = False
                '    gvRegistros.Columns("Color").Width = 150
                '    gvRegistros.Columns("Chasis").OptionsColumn.AllowEdit = False
                '    gvRegistros.Columns("Chasis").Width = 150
                '    gvRegistros.Columns("Motor").OptionsColumn.AllowEdit = False
                '    gvRegistros.Columns("Motor").Width = 150
                '    gvRegistros.Columns("VIN").OptionsColumn.AllowEdit = False
                '    gvRegistros.Columns("VIN").Width = 150
                '    gvRegistros.Columns("Cilindros").OptionsColumn.AllowEdit = False
                '    gvRegistros.Columns("Cilindros").Width = 100
                '    gvRegistros.Columns("Cilindraje").OptionsColumn.AllowEdit = False
                '    gvRegistros.Columns("Cilindraje").Width = 100
                '    gvRegistros.Columns("Combustible").OptionsColumn.AllowEdit = False
                '    gvRegistros.Columns("Combustible").Width = 150
                '    gvRegistros.Columns("Numero Asiento").OptionsColumn.AllowEdit = False
                '    gvRegistros.Columns("Numero Asiento").Width = 100
                '    gvRegistros.Columns("Numero Pasajeros").OptionsColumn.AllowEdit = False
                '    gvRegistros.Columns("Numero Pasajeros").Width = 100
                '    gvRegistros.Columns("Declaracion").OptionsColumn.AllowEdit = False
                '    gvRegistros.Columns("Declaracion").Width = 150
                '    gvRegistros.Columns("Año").OptionsColumn.AllowEdit = False
                '    gvRegistros.Columns("Año").Width = 100
                'End If

                ritPagoActualD.DisplayFormat.FormatType = Utils.FormatType.Numeric
                ritPagoActualD.DisplayFormat.FormatString = "n2"
                ritPagoActualD.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
                ritPagoActualD.Mask.EditMask = "n2"

                gvRegistros.Columns("Nuevo Precio").OptionsColumn.AllowEdit = True
                gvRegistros.Columns("Nuevo Precio").ColumnEdit = ritPagoActualD
                gvRegistros.Columns("Nuevo Precio").Width = 90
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
        CargarProductos()
    End Sub
#End Region
End Class