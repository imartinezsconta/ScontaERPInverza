Imports DevExpress
Imports DevExpress.XtraBars.Docking2010
Imports Negocio

Partial Public Class xffaAnularFacturas
    Dim objnFG As New nFuncionesGenerales

    Private Sub CargarAP()
        ModuloAccesado = 6
        CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, False)
        CargarFechas(ModuloAccesado, deFIS.EditValue, deFFS.EditValue, False)
        deFechaAnulacion.EditValue = deFF.EditValue
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        wuiBotones.Buttons(0).Properties.Enabled = Opc
        wuiBotones.Buttons(1).Properties.Enabled = Opc
        wuiBotones.Buttons(2).Properties.Enabled = Opc

        wuiBotonesC.Buttons(0).Properties.Enabled = Opc
        wuiBotonesC.Buttons(1).Properties.Enabled = Opc
    End Sub

    Private Sub ActualizarAP()
        Dim dsm As New DataSet

        Try
            Dim Fi As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
            Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Select  Q1.IdFactura,
                                                                Q1.NoFactura,
                                                                Q1.Fecha,
                                                                Q1.Descripcion,
                                                                Q1.IdCliente,
                                                                Q1.IdBodega,
                                                                Q2.[Razon Social],
                                                                Q1.[Dias Credito],
                                                                Q1.[Fecha Vencimiento],
                                                                Q1.[Sub Total],
                                                                Q1.Descuento,
                                                                Q1.[IVA],
                                                                Q1.[Total Factura],
                                                                Q1.[Tipo Factura],
                                                                Q1.Credito,
                                                                Q1.Moneda,
                                                                Q1.[Tipo Cambio],
                                                                Q1.Pagada,
                                                                Q1.Contabilizada,
                                                                Q1.IdAsientoContable As [Asiento Contable],
                                                                Q1.Anulada,
                                                                Q1.[Anulada Por],
                                                                Q1.[Fecha Anulacion]
                                                        From faFacturas As Q1 
                                                        Inner Join faClientes As Q2 On Q1.IdCliente = Q2.IdCliente And Q2.id_empresa = {2}
                                                        Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.Anulada = 0 And Q1.id_empresa = {2} 
                                                        Order By Q1.NoFactura,Q1.Fecha", Fi, Ff, IdEmpresa), "Facturas")
            If dsm.Tables("Facturas").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("Select  Q1.IdFactura,
                                                                    Q1.IdEquipoProducto,    
                                                                    Q1.Indice,
                                                                    Q1.[Unidad Medida],
                                                                    Q1.[Precio Unitario],
                                                                    Q2.Descripcion,
                                                                    Q1.[Precio Unitario],
                                                                    Q1.[Descuento Valor],
                                                                    Q1.[Excento IVA],
                                                                    Q1.IVA,
                                                                    Q1.[Total Factura]
                                                            From faFacturasDetalle As Q1 
                                                            Inner Join ciCatalogoEP As Q2 On Q1.IdEquipoProducto = Q2.IdEquipoProducto
                                                            And Q2.id_empresa = {0}", IdEmpresa), "FacturasDetalle")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("Facturas").Columns("IdFactura"), dsm.Tables("FacturasDetalle").Columns("IdFactura"), False)
                gcRegistros.DataSource = dsm.Tables("Facturas")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvDetalle.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
                gvDetalle.BestFitColumns()
                gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = XtraGrid.Views.Grid.DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ActualizarAPSalidas()
        Dim dsm As New DataSet

        Try
            Dim Fis As String = String.Format("{0}/{1}/{2}", Format(Year(deFI.EditValue), "0000"), Format(Month(deFI.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFI.EditValue), "00"))
            Dim Ffs As String = String.Format("{0}/{1}/{2}", Format(Year(deFF.EditValue), "0000"), Format(Month(deFF.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFF.EditValue), "00"))

            gcSalidas.DataSource = Nothing
            gvSalidas.Columns.Clear()
            gvSalidasDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Select  Q1.IdFactura,
                                                                Q1.NoFactura,
                                                                Q1.Fecha,
                                                                Q1.Descripcion,
                                                                Q1.IdCliente,
                                                                Q1.IdBodega,
                                                                Q2.[Razon Social],
                                                                Q1.[Dias Credito],
                                                                Q1.[Fecha Vencimiento],
                                                                Q1.[Sub Total],
                                                                Q1.Descuento,
                                                                Q1.[IVA],
                                                                Q1.[Total Factura],
                                                                Q1.[Tipo Factura],
                                                                Q1.Credito,
                                                                Q1.Moneda,
                                                                Q1.[Tipo Cambio],
                                                                Q1.Pagada,
                                                                Q1.Contabilizada,
                                                                Q1.IdAsientoContable As [Asiento Contable],
                                                                Q1.Anulada,
                                                                Q1.[Anulada Por],
                                                                Q1.[Fecha Anulacion]
                                                       From faFacturas As Q1 
                                                       Inner Join faClientes As Q2 On Q1.IdCliente = Q2.IdCliente And Q2.id_empresa = {2}
                                                       Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.Anulada = 1 And Q1.id_empresa = {2} Order By Q1.Fecha", Fis, Ffs, IdEmpresa), "Facturas")
            If dsm.Tables("Facturas").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("Select  Q1.IdFactura,
                                                                    Q1.IdEquipoProducto,
                                                                    Q1.Indice,
                                                                    Q1.[Unidad Medida],
                                                                    Q1.[Precio Unitario],
                                                                    Q2.Descripcion,
                                                                    Q1.[Precio Unitario],
                                                                    Q1.[Descuento Valor],
                                                                    Q1.[Excento IVA],
                                                                    Q1.IVA,
                                                                    Q1.[Total Factura]
                                                            From faFacturasDetalle As Q1 
                                                            Inner Join ciCatalogoEP As Q2 On Q1.IdEquipoProducto = Q2.IdEquipoProducto
                                                            And Q2.id_empresa = {0}", IdEmpresa), "FacturasDetalle")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("Facturas").Columns("IdFactura"), dsm.Tables("FacturasDetalle").Columns("IdFactura"), False)
                gcSalidas.DataSource = dsm.Tables("Facturas")
                gvSalidas.OptionsView.ColumnAutoWidth = False
                gvSalidasDetalle.OptionsView.ColumnAutoWidth = False
                gvSalidas.BestFitColumns()
                gvSalidasDetalle.BestFitColumns()
                gvSalidas.OptionsDetail.SmartDetailExpandButtonMode = XtraGrid.Views.Grid.DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xffaAnularFacturas_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarAP()
        Habilitar(True)
        ActualizarAP()
        ActualizarAPSalidas()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Cargar Datos"
                    ActualizarAP()
                    ModuloAccesado = 6
                    CargarFechas(ModuloAccesado, deFI.EditValue, deFF.EditValue, True)
                Case "Anular"
                    If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    If MesCerrado(Year(deFechaAnulacion.EditValue), Month(deFechaAnulacion.EditValue)) Then
                        MsgBox("El Mes correspondiente a la Fecha de Anulación seleccionada esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    If Year(gvRegistros.GetFocusedRowCellValue("Fecha")) <> Year(deFechaAnulacion.EditValue) Then
                        MsgBox("No se puede Anular esta factura porque el Año no corresponde al año de anulación, verifique", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    If (Year(gvRegistros.GetFocusedRowCellValue("Fecha")) = Year(deFechaAnulacion.EditValue)) And (Month(gvRegistros.GetFocusedRowCellValue("Fecha")) <> Month(deFechaAnulacion.EditValue)) Then
                        MsgBox("El mes de Anulación no puede ser diferente del mes de la factura, por favor verifique", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    If teAnuladoPor.EditValue = vbNullString Or Len(teAnuladoPor.EditValue) < 5 Then
                        MsgBox("Debe llenar el campo de Anulado Por y porqué, para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    If (gvRegistros.GetFocusedRowCellValue("IdFactura") <> "0" Or
                        gvRegistros.GetFocusedRowCellValue("IdFactura") <> vbNullString) And
                        gvRegistros.GetFocusedRowCellValue("Anulada") = False And
                        (gvRegistros.GetFocusedRowCellValue("Pagada") = False Or (gvRegistros.GetFocusedRowCellValue("Pagada") = True And gvRegistros.GetFocusedRowCellValue("Tipo Factura") = "Contado")) Then

                        If gvRegistros.GetFocusedRowCellValue("Contabilizada") = False Then
                            objnFG.EjecutarComando(String.Format("Update faFacturas 
                                                                  Set 
                                                                        Anulada = 1, 
                                                                        [Anulada Por] = '{0}', 
                                                                        [Fecha Anulacion] = CONVERT(DATE,'{3}')
                                                                  Where IdFactura = '{1}' And id_empresa = {2}; 

                                                                  Update faFacturasDetalle 
                                                                  Set 
                                                                        Anulada = 1 
                                                                  Where IdFactura = '{1}'
                                                                  And id_empresa = {2};",
                                                             String.Format("{0} - {1}", Usuario, teAnuladoPor.EditValue),
                                                             gvRegistros.GetFocusedRowCellValue("IdFactura"),
                                                             IdEmpresa,
                                                             Format(deFechaAnulacion.EditValue, "yyyy/MM/dd")))
                            MsgBox("La Anulación se realizó Exitosamente", MsgBoxStyle.OkOnly, "Advertencia")
                        Else
                            objnFG.EjecutarComando(String.Format("
                                                                  Declare @Error NVARCHAR(4000),
                                                                          @IdAsiento VARCHAR(50),
                                                                          @Descripcion VARCHAR(300) = 'Reversión del No de Factura: ' + '{8}' + ', en concepto de: ' + '{5}'
                                                                  Begin Tran
                                                                  Begin Try
                                                                      Update faFacturas 
                                                                      Set 
                                                                            Anulada = 1, 
                                                                            [Anulada Por] = '{0}', 
                                                                            [Fecha Anulacion] = CONVERT(DATE,'{9}')
                                                                      Where IdFactura = '{1}' And id_empresa = {2}; 

                                                                      Update faFacturasDetalle 
                                                                      Set 
                                                                            Anulada = 1 
                                                                      Where IdFactura = '{1}'
                                                                      And id_empresa = {2};

                                                                      EXECUTE spRevertirAsientos
	                                                                            {2},
	                                                                            @IdAsiento,
	                                                                            '{4}',
	                                                                            @Descripcion,
	                                                                            3,
	                                                                            6,
	                                                                            {6},
	                                                                            0,
	                                                                            '{3}',
	                                                                            '{7}',
	                                                                            '{7}';

                                                                      Commit Tran
                                                                  End Try
                                                                  Begin Catch
                                                                      Set @Error = ERROR_MESSAGE()
			                                                          RaisError(@Error,16,1)
			                                                          RollBack Tran
                                                                  End Catch;",
                                                             String.Format("{0} - {1}", Usuario, teAnuladoPor.EditValue),
                                                             gvRegistros.GetFocusedRowCellValue("IdFactura"),
                                                             IdEmpresa,
                                                             gvRegistros.GetFocusedRowCellValue("Asiento Contable"),
                                                             Format(gvRegistros.GetFocusedRowCellValue("Fecha"), "dd/MM/yyyy"),
                                                             gvRegistros.GetFocusedRowCellValue("Descripcion"),
                                                             gvRegistros.GetFocusedRowCellValue("Tipo Cambio"),
                                                             Usuario,
                                                             gvRegistros.GetFocusedRowCellValue("NoFactura"),
                                                             Format(deFechaAnulacion.EditValue, "yyyy/MM/dd")))
                            MsgBox("La Anulación y Reversión del Asiento Contable se realizaron Exitosamente", MsgBoxStyle.OkOnly, "Advertencia")
                        End If

                        ActualizarAP()
                        ActualizarAPSalidas()
                    Else
                        MsgBox("No es posible Anular esta Factura ya que aún se encuentra Pagada, Anulada o Contabilizada, por favor verifique e inténtelo nuevamente", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                    End If
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotonesC_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotonesC.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Cargar Datos"
                    ActualizarAPSalidas()
                    ModuloAccesado = 6
                    CargarFechas(ModuloAccesado, deFIS.EditValue, deFFS.EditValue, True)
                Case "Reactivar"
                    If MesCerrado(Year(gvSalidas.GetFocusedRowCellValue("Fecha")), Month(gvSalidas.GetFocusedRowCellValue("Fecha"))) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    If (gvSalidas.GetFocusedRowCellValue("IdFactura") <> "0" Or
                        gvSalidas.GetFocusedRowCellValue("IdFactura") <> vbNullString) And
                        gvSalidas.GetFocusedRowCellValue("Anulada") = True And
                        (gvSalidas.GetFocusedRowCellValue("Pagada") = False Or (gvSalidas.GetFocusedRowCellValue("Pagada") = True And gvSalidas.GetFocusedRowCellValue("Tipo Factura") = "Contado")) Then

                        If gvSalidas.GetFocusedRowCellValue("Contabilizada") = False Then
                            objnFG.EjecutarComando(String.Format("Update faFacturas 
                                                                  Set 
                                                                        Anulada = 0, 
                                                                        [Anulada Por] = '', 
                                                                        [Fecha Anulacion] = NULL
                                                                  Where IdFactura = '{1}' And id_empresa = {2}; 

                                                                  Update faFacturasDetalle 
                                                                  Set 
                                                                        Anulada = 0 
                                                                  Where IdFactura = '{1}'
                                                                  And id_empresa = {2};",
                                                             Usuario, gvSalidas.GetFocusedRowCellValue("IdFactura"), IdEmpresa))
                            MsgBox("La Reactivación se realizó Exitosamente", MsgBoxStyle.OkOnly, "Advertencia")
                        Else
                            objnFG.EjecutarComando(String.Format("Declare @Error NVARCHAR(4000),
                                                                          @IdAsiento VARCHAR(50),
                                                                          @AsientoReversion VARCHAR(50)
                                                                  Select @AsientoReversion = IdAsiento
                                                                  From cAsientoMaestro Where id_empresa = {2}
                                                                  And AsientoReversion = '{3}'
                                                                  Begin Tran
                                                                  Begin Try
                                                                      Delete From cAsientoSoportes Where id_empresa = {2} And IdAsiento = @AsientoReversion;
                                                                      Delete From cAsientoDetalle Where id_empresa = {2} And IdAsiento = @AsientoReversion;
                                                                      Delete From cAsientoMaestro Where id_empresa = {2} And IdAsiento = @AsientoReversion;
                                                                        
                                                                      Update faFacturas 
                                                                      Set 
                                                                            Anulada = 0, 
                                                                            [Anulada Por] = '', 
                                                                            [Fecha Anulacion] = NULL
                                                                      Where IdFactura = '{1}' And id_empresa = {2}; 

                                                                      Update faFacturasDetalle 
                                                                      Set 
                                                                            Anulada = 0 
                                                                      Where IdFactura = '{1}'
                                                                      And id_empresa = {2};
                                                                      
                                                                      Update cAsientoMaestro
                                                                      Set
                                                                            Revertido = 0,
                                                                            AsientoReversion = '',
                                                                            FechaReversion = NULL
                                                                      Where id_empresa = {2} And
                                                                      IdAsiento = '{3}'
                                                                        
                                                                      Commit Tran
                                                                  End Try
                                                                  Begin Catch
                                                                      Set @Error = ERROR_MESSAGE()
			                                                          RaisError(@Error,16,1)
			                                                          RollBack Tran
                                                                  End Catch;",
                                                             Usuario,
                                                             gvSalidas.GetFocusedRowCellValue("IdFactura"),
                                                             IdEmpresa,
                                                             gvSalidas.GetFocusedRowCellValue("Asiento Contable"),
                                                             gvSalidas.GetFocusedRowCellValue("Fecha"),
                                                             gvSalidas.GetFocusedRowCellValue("Descripcion"),
                                                             gvSalidas.GetFocusedRowCellValue("Tipo Cambio"),
                                                             Usuario))
                            MsgBox("La Reactivación y Eliminación del Asiento de Reversión se realizaron Exitosamente", MsgBoxStyle.OkOnly, "Advertencia")
                        End If

                        ActualizarAP()
                        ActualizarAPSalidas()
                    Else
                        MsgBox("No es posible Anular esta Factura ya que aún se encuentra Pagada, Anulada o Contabilizada, por favor verifique e inténtelo nuevamente", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
                    End If
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class
