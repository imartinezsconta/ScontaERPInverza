Imports Entidades
Imports Negocio
Imports DevExpress
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors

Partial Public Class xfcaArqueoCajaDC
    Dim objnFG As New nFuncionesGenerales
    Dim objnCajas As New ncaArqueoCajaDocumentosCordobas
    Dim objeCajas As New ecaArqueoDocumentosCordobas
    Public IdCaja As Integer
    Public IdArqueo As Integer
    Public Fecha As Date
    Dim MonedaCaja As String

    Private Sub CargarDatos()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("SELECT	crfp.Linea, 
		                                                crfp.IdROC, 
		                                                crfp.ROC, 
                                                        cr.Fecha,
                                                        crfp.Referencia,
		                                                crfp.[Id Caja], 
                                                        crfp.IdFormaPago,
		                                                crfp.Descripcion,
      	                                                crfp.[Valor Cordobas], 
      	                                                crfp.Moneda,
      	                                                CONVERT(BIT,CASE WHEN crfp.Referencia IN 
      		                                                (
      			                                                SELECT	cacdd.Documento
      			                                                FROM caArqueoCajaDocumentosCordobas AS cacdd
      			                                                WHERE cacdd.id_empresa = crfp.id_empresa AND cacdd.IdCaja = crfp.[Id Caja]
                                                                And cacdd.IdArqueo = {2}
      		                                                )
      		                                                THEN 1
      		                                                ELSE 0
      	                                                END) AS Grabado,
                                                        CONVERT(BIT,CASE WHEN crfp.Referencia IN 
      		                                                (
      			                                                SELECT	cacdd.Documento
      			                                                FROM caArqueoCajaDocumentosCordobas AS cacdd
      			                                                WHERE cacdd.id_empresa = crfp.id_empresa AND cacdd.IdCaja = crfp.[Id Caja]
                                                                And cacdd.IdArqueo = {2}
      		                                                )
      		                                                THEN 0
      		                                                ELSE 1
      	                                                END) AS Registrar
                                                FROM caROCDetalleFormaPago AS crfp
                                                INNER JOIN caROC AS cr ON 
	                                                cr.id_empresa = crfp.id_empresa AND 
	                                                cr.IdROC = crfp.IdROC AND 
	                                                cr.ROC = crfp.ROC
                                                INNER JOIN caFormasPago AS cfp ON 
	                                                cfp.id_empresa = crfp.id_empresa AND 
	                                                cfp.IdFormaPago = crfp.IdFormaPago
                                                WHERE crfp.id_empresa = {0} AND crfp.[Id Caja] = {1} AND 
                                                (cfp.Cambio = 0 Or cfp.Cambio IS NULL) AND CHARINDEX('EFEC',cfp.Descripcion,0) = 0 AND
                                                (cr.Arqueado = 0 OR cr.Arqueado Is NULL) AND cr.Fecha <= '{3}' AND
                                                crfp.ROC NOT IN (Select Q1.ROC From caROCPagos As Q1 Where Q1.id_empresa = {0} AND
                                                Q1.IdCaja = {1} AND Q1.IdFormaPago NOT IN (1,7))", IdEmpresa, IdCaja, IdArqueo, Format(Fecha, "yyyy/MM/dd")), "ArqueoCajaDocumentosD")
            gvDatos.Columns.Clear()
            gcDatos.DataSource = ds.Tables(0)
            gvDatos.GroupSummary.Add()
            gvDatos.Columns.Item("Valor Cordobas").Summary.Add(Data.SummaryItemType.Sum, "Valor Cordobas", "{0:n2}")

            gvDatos.Columns("Linea").OptionsColumn.AllowEdit = False
            gvDatos.Columns("IdROC").OptionsColumn.AllowEdit = False
            gvDatos.Columns("ROC").OptionsColumn.AllowEdit = False
            gvDatos.Columns("Id Caja").OptionsColumn.AllowEdit = False
            gvDatos.Columns("Descripcion").OptionsColumn.AllowEdit = False
            gvDatos.Columns("Fecha").OptionsColumn.AllowEdit = False
            gvDatos.Columns("Valor Cordobas").OptionsColumn.AllowEdit = False
            gvDatos.Columns("Moneda").OptionsColumn.AllowEdit = False
            gvDatos.Columns("Referencia").OptionsColumn.AllowEdit = False
            gvDatos.Columns("IdFormaPago").OptionsColumn.AllowEdit = False

            gvDatos.Columns("Grabado").ColumnEdit = ricGrabado
            gvDatos.Columns("Grabado").OptionsColumn.AllowEdit = False

            gvDatos.Columns("Registrar").ColumnEdit = ricConciliar
            gvDatos.Columns("Registrar").OptionsColumn.AllowEdit = True

            gvDatos.OptionsView.ColumnAutoWidth = False
            gvDatos.BestFitColumns()
            gvDatos.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
        wuiBotones.Buttons(2).Properties.Enabled = opc
        wuiBotones.Buttons(3).Properties.Enabled = opc
        wuiBotones.Buttons(4).Properties.Enabled = opc
        wuiBotones.Buttons(5).Properties.Enabled = opc
    End Sub

    Private Sub xfcaArqueoCajaDC_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            CargarDatos()
            Habilitar(True)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Actualizar Catalogos"
                    CargarDatos()
                Case "Documento"
                    'Limpiar()
                    'Habilitar(False)
                    'CargarAuxiliares()
                    'teDocumento.Select()
                    'tEmpresa.Text = IdEmpresa
                    'tRS.Text = RazonSocial
                Case "Guardar"
                    Try
                        For i = 0 To gvDatos.DataRowCount - 1
                            If gvDatos.GetRowCellValue(i, "Registrar") = True Then
                                objeCajas.IdEmpresa = IdEmpresa
                                objeCajas.IdArqueo = IdArqueo
                                objeCajas.IdCaja = IdCaja
                                objeCajas.Fecha = gvDatos.GetRowCellValue(i, "Fecha")
                                objeCajas.Documento = gvDatos.GetRowCellValue(i, "Referencia")
                                objeCajas.ROC = gvDatos.GetRowCellValue(i, "ROC")
                                objeCajas.IdFormaPago = gvDatos.GetRowCellValue(i, "IdFormaPago")
                                objeCajas.Monto = gvDatos.GetRowCellValue(i, "Valor Cordobas")
                                objeCajas.Uc = Usuario
                                objeCajas.Um = Usuario
                                objnCajas.spArqueoCajaDocumentosC(objeCajas)
                            End If
                        Next i
                        MsgBox("Operación Realizada con Exito, los registros marcados para Registrar se completaron", vbOKOnly, "Felicidades")
                        CargarDatos()
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Borrar"
                    Dim ds As New DataSet
                    Try
                        If MsgBox("¿Está Seguro que desea Borrar los Registros marcados en Rojo en la Columna Registrar?", vbYesNo, "Por favor elija Si o No") = vbYes Then
                            For i = 0 To gvDatos.DataRowCount - 1
                                If gvDatos.GetRowCellValue(i, "Registrar") = False Then
                                    objnFG.EjecutarComando(String.Format("DELETE FROM caArqueoCajaDocumentosCordobas WHERE id_empresa = {0} And 
                                                                    IdArqueo = {1} And IdCaja = {2} And Documento = '{3}';",
                                                                         IdEmpresa,
                                                                         IdArqueo,
                                                                         IdCaja,
                                                                         gvDatos.GetRowCellValue(i, "Referencia")))
                                End If
                            Next i
                            MsgBox("Operación Realizada con Exito, el o los registros fueron Eliminados", vbOKOnly, "Felicidades")
                            CargarDatos()
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Cancelar"
                    'Limpiar()
                    'Habilitar(True)
                    'tEmpresa.Text = IdEmpresa
                    'tRS.Text = RazonSocial
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueFormaPago_Popup(sender As Object, e As EventArgs)
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
