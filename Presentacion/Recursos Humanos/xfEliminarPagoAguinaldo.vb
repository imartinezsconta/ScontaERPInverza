Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.Data
Imports Negocio

Public Class xfEliminarPagoAguinaldo
    Dim objnFG As New nFuncionesGenerales
    Public IdNomina As Integer
    Public IdAguinaldo As Integer

    Private Sub CargarDatos()
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("Select 
		                                            Q1.id_empresa, 
		                                            Q1.IdNomina, 
		                                            Q1.IdAguinaldo, 
		                                            CASE WHEN (SELECT COALESCE(COUNT(*),0) FROM
					                                            dhPlanillasxColaboradorPagosRealizadosAguinaldo AS Q2
					                                            WHERE Q2.id_empresa = Q1.id_empresa AND
					                                            Q2.IdNomina = Q1.IdNomina AND
					                                            Q2.IdAguinaldo = Q1.IdAguinaldo AND
					                                            Q2.IdDocumento = Q1.IdDocumento) > 1
			                                            THEN 'Documento de Pago Masivo'
			                                            ELSE (SELECT dc.[Nombre Completo] FROM
					                                            dhColaborador AS dc
					                                            WHERE dc.id_empresa = Q1.id_empresa
					                                            AND dc.IdEmpleado IN (SELECT Q3.IdEmpleado
					                                                                  FROM dhPlanillasxColaboradorPagosRealizadosAguinaldo AS Q3
					                                                                  WHERE Q3.id_empresa = Q1.id_empresa AND 
					                                                                  Q3.IdDocumento = Q1.IdDocumento)
				                                             )
		                                            END AS [Nombre Completo],
		                                            Q1.IdDocumento, 
		                                            Q3.Conciliado,
		                                            Q3.Anulado,
		                                            Q1.Fecha,
		                                            COALESCE(SUM(Q1.[Valor Pagado]), 0) AS [Valor Pagado], 
		                                            Q1.[TC Fin Mes], 
		                                            Q1.[TC Oficial]
	                                            From dhPlanillasxColaboradorPagosRealizadosAguinaldo As Q1 
	                                            Inner Join bcDocumentos As Q3 On Q1.id_empresa = Q3.id_empresa And Q1.IdDocumento = Q3.IdDocumento
	                                            Where Q1.id_empresa = {0}
	                                            GROUP BY	Q1.id_empresa, 
				                                            Q1.IdNomina, 
				                                            Q1.IdAguinaldo, 
				                                            Q1.IdDocumento,
				                                            Q3.Conciliado,
				                                            Q3.Anulado,
				                                            Q1.Fecha,
				                                            Q1.[TC Fin Mes],
				                                            Q1.[TC Oficial],
				                                            Q1.[TC Paralelo] ", IdEmpresa), "PagosRealizados")
            gvDatos.Columns.Clear()
            gcDatos.DataSource = ds.Tables("PagosRealizados")
            gvDatos.BestFitColumns()

            gvDatos.GroupSummary.Add()
            gvDatos.Columns.Item("Valor Pagado").Summary.Add(SummaryItemType.Sum, "Valor Pagado", "{0:n2}")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfEliminarPagoAguinaldo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarDatos()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Eliminar"
                    If MesCerrado(Year(gvDatos.GetFocusedRowCellValue("Fecha")), Month(gvDatos.GetFocusedRowCellValue("Fecha"))) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    If Not IsDBNull(gvDatos.GetFocusedRowCellValue("Conciliado")) Then
                        If gvDatos.GetFocusedRowCellValue("Conciliado") Then
                            MsgBox("El Documento ha sido Conciliado, por favor verifique y abra la Conciliación para poder eliminar este pago", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                    End If
                    If Not IsDBNull(gvDatos.GetFocusedRowCellValue("Anulado")) Then
                        If gvDatos.GetFocusedRowCellValue("Anulado") Then
                            MsgBox("El Documento ha sido Anulado, por favor verifique la transacción", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                    End If
                    If MsgBox("¿Esta seguro que desea eliminar este pago?, tome en cuenta que se va a descontabilizar el pago, luego se elimina el pago y se restablece al valor pendiente por pagar en la planilla", vbYesNo, "Por favor elija una opción") = vbYes Then
                        objnFG.EjecutarComando(String.Format("Declare @Error            NVARCHAR(4000)

                                                              Begin Tran
                                                              Begin Try
                                                                Delete From cAsientoDetalle Where id_empresa = {0} And IdAsiento = '{1}';
                                                                Delete From cAsientoMaestro Where id_empresa = {0} And IdAsiento = '{1}';
                                                                Delete From bcDocumentosDetalle Where id_empresa = {0} And IdDocumento = '{2}';
                                                                Delete From bcDocumentos Where id_empresa = {0} And IdDocumento = '{2}';
                                                                Delete From dhPlanillasxColaboradorPagosRealizadosAguinaldo Where id_empresa = {0} And IdNomina = {3} 
                                                                And IdAguinaldo = {4} And IdDocumento = '{2}';

                                                                Update dhPlanillasAguinaldo
                                                                Set
                                                                    Pagado = 0,
                                                                    IdDocumento = ''
                                                                Where id_empresa = {0} And IdNomina = {3} And IdAguinaldo = {4};
                                                                
                                                                Commit Tran
                                                              End Try
                                                              Begin Catch
                                                                Set @Error = ERROR_MESSAGE()
                                                                Raiserror(@Error,16,1)
                                                                RollBack Tran
                                                              End Catch", IdEmpresa,
                                                                         gvDatos.GetFocusedRowCellValue("Asiento Contable"),
                                                                         gvDatos.GetFocusedRowCellValue("IdDocumento"),
                                                                         gvDatos.GetFocusedRowCellValue("IdNomina"),
                                                                         gvDatos.GetFocusedRowCellValue("IdAguinaldo")))
                        MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                        CargarDatos()
                    Else
                        Exit Sub
                    End If
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class