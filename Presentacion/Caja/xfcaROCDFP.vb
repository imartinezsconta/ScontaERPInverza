Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.Data

Partial Public Class xfcaROCDFP
    Dim objnFG As New nFuncionesGenerales
    Dim objnUXC As New ncaROCDetalleFormaPago
    Dim objeUXC As New ecaROCDetalleFormaPago

    Public nIdROC As Integer
    Public sROC As String
    Public nIdCliente As Integer
    Public sRS As String
    Public vROCC As Double
    Public vROCD As Double
    Public MonedaPago As String
    Public ROCLocal As Boolean
    Public IdPuntoVenta As Integer

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Q1.Linea,
                                                    Q1.IdROC, 
                                                    Q1.ROC,
                                                    Q1.IdCliente,
                                                    Q3.[Razon Social],
                                                    Q1.[Id Caja], 
                                                    Q2.Usuario,
                                                    Q1.[Moneda Origen],
                                                    Q1.Moneda, 
                                                    Q1.IdFormaPago,
                                                    Q4.Descripcion As [Forma Pago],
                                                    Q1.Descripcion,
                                                    Q1.[Valor Cordobas],
                                                    Q1.[Valor Dolares],
                                                    Q1.[Tarjeta Habiente],
                                                    Q1.[No Tarjeta],
                                                    Q1.[Vencimiento],
                                                    Q1.[Referencia],
                                                    Q1.[TCOficial],
                                                    Q1.[TC Compra],
                                                    Q1.[TC Venta], 
                                                    --Q1.Activa,
                                                    Q1.uc,
                                                    Q1.um,
                                                    Q1.fc,
                                                    Q1.fm
                                            from caROCDetalleFormaPago As Q1
                                            Inner Join caFormasPago As Q4 On 
                                                Q1.id_empresa = Q4.id_empresa And 
                                                Q1.IdFormaPago = Q4.IdFormaPago
                                            Inner Join caCajas As Q2 On 
                                                Q1.id_empresa = Q2.id_empresa And 
                                                Q1.[Id Caja] = Q2.[Id Caja]
                                            Inner Join faClientes As Q3 On 
                                                Q1.id_empresa = Q3.id_empresa And 
                                                Q1.IdCliente = Q3.IdCliente
                                            Where Q1.id_empresa = {0} And 
                                            Q1.IdROC = {1} And 
                                            /*Q1.ROC = '{2}' And
                                            Q1.IdCliente = {3} And*/ 
                                            Q1.[Moneda Origen] = '{4}';",
                                            IdEmpresa,
                                            Val(teIdROC.EditValue),
                                            teROC.EditValue,
                                            Val(teIdCliente.EditValue),
                                            MonedaPago), "CXU")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.Columns("IdCliente").Visible = False
        gvDatos.Columns("IdFormaPago").Visible = False
        gvDatos.Columns("Descripcion").Visible = False

        gvDatos.GroupSummary.Add()
        gvDatos.Columns.Item("Valor Cordobas").Summary.Add(SummaryItemType.Sum, "Valor Cordobas", "{0:n2}")
        gvDatos.Columns.Item("Valor Dolares").Summary.Add(SummaryItemType.Sum, "Valor Dolares", "{0:n2}")

        gvDatos.OptionsView.ColumnAutoWidth = False
        gvDatos.BestFitColumns()
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
        wuiBotones.Buttons(2).Properties.Enabled = opc
        wuiBotones.Buttons(3).Properties.Enabled = Not opc
        wuiBotones.Buttons(4).Properties.Enabled = Not opc
        wuiBotones.Buttons(5).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        'tTCP.Text = String.Empty
        glueFP.EditValue = -1
        glueCaja.EditValue = -1
        teLinea.EditValue = 0
        teVC.EditValue = 0.00
        teVD.EditValue = 0.00
        teReferencia.EditValue = String.Empty
        teTH.EditValue = String.Empty
    End Sub

    Private Sub xfcaROCDFP_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarDatos()
        CargarAuxiliares()
        Habilitar(True)

        With Me.glueCaja.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueFP.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub CargarObjeto()
        objeUXC.IdEmpresa = IdEmpresa
        objeUXC.Linea = Val(teLinea.EditValue)
        objeUXC.IdROC = Val(teIdROC.EditValue)
        objeUXC.ROC = teROC.EditValue
        objeUXC.IdCliente = Val(teIdCliente.EditValue)
        objeUXC.IdCaja = glueCaja.EditValue
        objeUXC.IdFormaPago = glueFP.EditValue
        objeUXC.Descripcion = glueFP.Text

        objeUXC.TarjetaHabiente = teTH.EditValue
        objeUXC.NoTarjeta = ""
        objeUXC.Vencimiento = ""
        objeUXC.Referencia = teReferencia.EditValue

        objeUXC.MonedaOrigen = MonedaPago
        objeUXC.Moneda = glueCaja.GetSelectedDataRow("Moneda")
        If glueFP.GetSelectedDataRow("Cambio") Is Nothing Then
            If glueCaja.GetSelectedDataRow("Moneda") = "C$" Then
                objeUXC.ValorCordobas = Val(teVC.EditValue)
                objeUXC.ValorDolares = (Val(teVC.EditValue) / Val(tTCV.EditValue))
            Else
                objeUXC.ValorCordobas = (Val(teVD.EditValue) * Val(tTCO.EditValue))
                objeUXC.ValorDolares = Val(teVD.EditValue)
            End If
        Else
            If IsDBNull(glueFP.GetSelectedDataRow("Cambio")) Then
                If glueCaja.GetSelectedDataRow("Moneda") = "C$" Then
                    objeUXC.ValorCordobas = Val(teVC.EditValue)
                    objeUXC.ValorDolares = (Val(teVC.EditValue) / Val(tTCV.EditValue)) 'Val(tTCP.EditValue))
                Else
                    If MonedaPago = "USD$" Then
                        objeUXC.ValorCordobas = (Val(teVD.EditValue) * Val(tTCO.EditValue))
                        objeUXC.ValorDolares = Val(teVD.EditValue)
                    Else
                        objeUXC.ValorCordobas = Val(teVC.EditValue) '(Val(teVD.EditValue) * Val(tTCO.EditValue))
                        objeUXC.ValorDolares = Val(teVD.EditValue)
                    End If
                End If
            Else
                If glueFP.GetSelectedDataRow("Cambio") Then
                    'Insertar código para averiguar si el cambio en córdobas fue ocasionado por los dólares o no
                    If glueCaja.GetSelectedDataRow("Moneda") = "C$" Then
                        If PagoCompletoDolares() Then
                            objeUXC.ValorCordobas = Val(teVC.EditValue) * -1
                            objeUXC.ValorDolares = (Val(teVC.EditValue) / Val(tTCV.EditValue)) * -1
                        Else
                            objeUXC.ValorCordobas = Val(teVC.EditValue) * -1
                            objeUXC.ValorDolares = (Val(teVC.EditValue) / Val(tTCV.EditValue)) * -1 'Val(tTCP.EditValue)) * -1
                        End If
                    Else
                        objeUXC.ValorCordobas = (Val(teVD.EditValue) * Val(tTCV.EditValue)) * -1
                        objeUXC.ValorDolares = Val(teVD.EditValue) * -1
                    End If
                Else
                    If glueCaja.GetSelectedDataRow("Moneda") = "C$" Then
                        objeUXC.ValorCordobas = Val(teVC.EditValue)
                        objeUXC.ValorDolares = (Val(teVC.EditValue) / Val(tTCV.EditValue))
                    Else
                        objeUXC.ValorCordobas = (Val(teVD.EditValue) * Val(tTCV.EditValue))
                        objeUXC.ValorDolares = Val(teVD.EditValue)
                    End If
                End If
            End If
        End If
        objeUXC.TCOficial = Val(tTCO.EditValue)
        objeUXC.TCVenta = Val(tTCV.EditValue)
        objeUXC.TCCompra = Val(tTCV.EditValue)
        objeUXC.Uc = Usuario
        objeUXC.Um = Usuario
    End Sub

    Private Function PagoCompletoDolares() As Boolean
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("Select [ROC USD$],(Select Coalesce(Sum([Valor Dolares]),0) From caROCDetalleFormaPago Where id_empresa = Q1.id_empresa And 
                                                                    IdROC = Q1.IdROC And Moneda = 'USD$') 
                                                 From caROC As Q1 Where Q1.id_empresa = {0} And Q1.IdROC = {1};", IdEmpresa, teIdROC.EditValue), "ValidaPD")
            If ds.Tables(0).Rows.Count > 0 Then
                If ds.Tables(0).Rows(0).Item(1) >= ds.Tables(0).Rows(0).Item(0) Then
                    Return True
                Else
                    Return False
                End If
            Else
                Return False
            End If
        Catch ex As Exception
            Return False
            MsgBox(ex.Message)
        End Try
    End Function

    Private Function Validar() As Boolean
        Dim ds As New DataSet
        Try
            Validar = True
            If Val(glueFP.EditValue) <= 0 Then
                Validar = False
                MsgBox("Se debe seleccionar la Forma de Pago para continuar ...", vbOKOnly, "Advertencia")
                glueFP.Select()
            ElseIf val(glueCaja.EditValue) <= 0 Then
                Validar = False
                MsgBox("Debe elegir la Caja para poder continuar", vbOKOnly, "Advertencia")
                glueCaja.Select()
            ElseIf rgMoneda.SelectedIndex = -1 Then
                Validar = False
                MsgBox("Debe seleccionar la Moneda con la que se registrará el Pago, por favor elija para continuar", vbOKOnly, "Advertencia")
                rgMoneda.Select()
            ElseIf Val(teVC.EditValue) <= 0 And Val(teVD.EditValue) <= 0 Then
                Validar = False
                MsgBox("Debe digitarse un valor mayor que cero, por favor verifique", vbOKOnly, "Advertencia")
                teVC.Select()
            ElseIf InStr(glueFP.Text, "TARJE") > 0 And teTH.EditValue = String.Empty Then
                Validar = False
                MsgBox("Debe digitar el Nombre del Tarjeta Habiente para poder continuar", vbOKOnly, "Advertencia")
                teTH.Select()
            ElseIf InStr(glueFP.Text, "TARJE") > 0 And teReferencia.EditValue = String.Empty Then
                Validar = False
                MsgBox("Debe digitar el Número de Voucher emitido por el cobro con TARJETA", vbOKOnly, "Advertencia")
                teReferencia.Select()
            ElseIf InStr(glueFP.Text, "PAY") > 0 And teTH.EditValue = String.Empty Then
                Validar = False
                MsgBox("Debe digitar el Nombre del Tarjeta Habiente del servicio PAYPHONE para poder continuar", vbOKOnly, "Advertencia")
                teTH.Select()
            ElseIf InStr(UCase(glueFP.Text), "PAY") > 0 And teReferencia.EditValue = String.Empty Then
                Validar = False
                MsgBox("Debe digitar el Número de Referencia emitido por el cobro por PAYPHONE", vbOKOnly, "Advertencia")
                teReferencia.Select()
                'ElseIf Val(tTCC.EditValue) <= 0 Then
                '    Validar = False
                '    MsgBox("Debe digitar el tipo de cambio de Compra, no puede ser cero", vbOKOnly, "Advertencia")
                '    tTCC.Select()
            ElseIf Val(tTCV.EditValue) <= 0 Then
                Validar = False
                MsgBox("Debe digitar el tipo de cambio de Venta, no puede ser cero", vbOKOnly, "Advertencia")
                tTCV.Select()
            ElseIf Val(tTCO.EditValue) <= 0 Then
                Validar = False
                MsgBox("Debe digitar el tipo de cambio de Oficial, no puede ser cero", vbOKOnly, "Advertencia")
                tTCO.Select()
            ElseIf (InStr(glueFP.Text, "TRANS") > 0 Or InStr(glueFP.Text, "CHE") > 0 Or InStr(glueFP.Text, "NOT") > 0 Or InStr(glueFP.Text, "EGRE") > 0) And
                    teReferencia.EditValue = String.Empty Then
                Validar = False
                MsgBox("Debe digitar la Referencia o Documento generado por este pago para poder continuar", vbOKOnly, "Advertencia")
                teReferencia.Select()
            ElseIf (InStr(glueFP.Text, "TRANS") > 0 Or InStr(glueFP.Text, "CHE") > 0 Or
                    InStr(glueFP.Text, "NOT") > 0 Or InStr(glueFP.Text, "EGRE") > 0 Or
                    InStr(glueFP.Text, "TARJE") > 0 Or InStr(glueFP.Text, "PAY") > 0) And
                    teReferencia.EditValue <> String.Empty Then
                ds = objnFG.Consultas(String.Format("Select Coalesce(Referencia,'') From caROCDetalleFormaPago
                                                     Where id_empresa = {0} And Referencia = '{1}';", IdEmpresa, teReferencia.EditValue), "Ref")
                If ds.Tables(0).Rows.Count > 0 Then
                    Validar = False
                    MsgBox("La Referencia digitada ya existe en el sistema, por favor verificar para poder continuar", vbOKOnly, "Advertencia")
                    teReferencia.Select()
                End If
            End If
        Catch ex As Exception
            Validar = False
            MsgBox(ex.Message)
        End Try
    End Function

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        teLinea.EditValue = gvDatos.GetFocusedRowCellValue("Linea")
        teIdROC.EditValue = gvDatos.GetFocusedRowCellValue("IdROC")
        teROC.EditValue = gvDatos.GetFocusedRowCellValue("ROC")
        teIdCliente.EditValue = gvDatos.GetFocusedRowCellValue("IdCliente")
        If gvDatos.GetFocusedRowCellValue("Moneda") = "C$" Then
            rgMoneda.SelectedIndex = 0
        Else
            rgMoneda.SelectedIndex = 1
        End If
        glueCaja.EditValue = gvDatos.GetFocusedRowCellValue("Id Caja")
        glueFP.EditValue = gvDatos.GetFocusedRowCellValue("IdFormaPago")
        teVC.EditValue = gvDatos.GetFocusedRowCellValue("Valor Cordobas")
        teVD.EditValue = gvDatos.GetFocusedRowCellValue("Valor Dolares")
        'tTCC.Text = gvDatos.GetFocusedRowCellValue("TC Compra")
        tTCV.Text = gvDatos.GetFocusedRowCellValue("TC Venta")

        glueFP.Select()
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Q1.IdFormaPago,
                                                    Q1.Descripcion,
                                                    Q1.Cambio,
                                                    Q1.[CC Impuesto],
                                                    Q1.[CC Comision],
                                                    Q1.[CC Ajuste],
                                                    Q1.[CC Egreso],
                                                    Q1.Moneda,
                                                    Q1.[Egreso Caja]
                                            From caFormasPago As Q1
                                            Where Q1.id_empresa = {0}", IdEmpresa), "Usuarios")
        gluevFP.Columns.Clear()
        glueFP.Properties.DataSource = ds.Tables(0)
        glueFP.Properties.ValueMember = "IdFormaPago"
        glueFP.Properties.DisplayMember = "Descripcion"
        gluevFP.OptionsView.ColumnAutoWidth = False
        gluevFP.BestFitColumns()
        glueFP.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Actualizar Catalogos"
                    CargarAuxiliares()
                    MsgBox("Se actualizaron los Catálogos utilizados por el Formulario", vbOKOnly, "Felicidades")
                Case "Crear"
                    Limpiar()
                    Habilitar(False)
                    rgMoneda.SelectedIndex = -1
                    teLinea.EditValue = 0
                    rgMoneda.Select()
                    ValidarCambioFactura()
                Case "Guardar"
                    Try
                        If Validar() Then
                            CargarObjeto()
                            ds = objnFG.Consultas(String.Format("Select Coalesce(Q2.[TC Venta],0),
                                                                        Coalesce(Q2.[TC Compra],0)
                                                                 From caCajasxUsuario As Q1
                                                                 Inner Join caCajas As Q2 On 
                                                                    Q1.id_empresa = Q2.id_empresa And 
                                                                    Q1.IdCaja = Q2.[Id Caja]
                                                                 Where Q1.id_empresa = {0} And Q1.IdUsuario = '{1}' And 
                                                                 Q2.Moneda = '{2}' And Q1.Activa = 1;", IdEmpresa, Usuario, MonedaPago), "TCP")

                            objnUXC.spcaROCDetalleFormaPago(objeUXC)
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            CargarDatos()
                            CargarAuxiliares()
                            Limpiar()
                            Habilitar(True)
                            wuiBotones.Buttons(1).Properties.Enabled = True
                            If MonedaPago = "C$" Then
                                teCambioC.EditValue = ValidarCambioFactura()
                                teCambioD.EditValue = Val(teCambioC.EditValue) / ds.Tables(0).Rows(0).Item(0)
                            Else
                                teCambioD.EditValue = ValidarCambioFactura()
                                If Val(teCambioD.EditValue) < 0 Then
                                    teCambioC.EditValue = Val(teCambioD.EditValue) * Val(tTCO.EditValue)
                                Else
                                    teCambioC.EditValue = Val(teCambioD.EditValue) * Val(tTCV.EditValue)
                                End If
                            End If
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Borrar"
                    Try
                        If MsgBox("¿Está Seguro que desea Borrar este Registro?", vbYesNo, "Por favor elija Si o No") = vbYes Then
                            ds = objnFG.Consultas(String.Format("Select Coalesce(Q2.[TC Venta],0),
                                                                        Coalesce(Q2.[TC Compra],0)
                                                                 From caCajasxUsuario As Q1
                                                                 Inner Join caCajas As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdCaja = Q2.[Id Caja]
                                                                 Where Q1.id_empresa = {0} And Q1.IdUsuario = '{1}' And 
                                                                 Q2.Moneda = '{2}' And Q1.Activa = 1;", IdEmpresa, Usuario, MonedaPago), "TCP")

                            objnFG.EjecutarComando(String.Format("DELETE FROM caROCDetalleFormaPago WHERE id_empresa = {0} And IdROC = {1}
                                                                  And ROC = '{2}' /*And IdCliente = {3}*/ And IdFormaPago = {4} And Linea = {5};",
                                                                 IdEmpresa,
                                                                 Val(teIdROC.EditValue),
                                                                 teROC.EditValue,
                                                                 Val(teIdCliente.EditValue),
                                                                 gvDatos.GetFocusedRowCellValue("IdFormaPago"),
                                                                 gvDatos.GetFocusedRowCellValue("Linea")))
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            CargarDatos()
                            CargarAuxiliares()
                            Limpiar()
                            Habilitar(True)
                            wuiBotones.Buttons(1).Properties.Enabled = True
                            If MonedaPago = "C$" Then
                                teCambioC.EditValue = ValidarCambioFactura()
                                teCambioD.EditValue = Val(teCambioC.EditValue) / ds.Tables(0).Rows(0).Item(0)
                            Else
                                teCambioD.EditValue = ValidarCambioFactura()
                                If Val(teCambioD.EditValue) < 0 Then
                                    teCambioC.EditValue = Val(teCambioD.EditValue) * Val(tTCV.EditValue)
                                Else
                                    teCambioC.EditValue = Val(teCambioD.EditValue) * Val(tTCV.EditValue)
                                End If
                            End If
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                Case "Regresar"
                    If ValidarCancelacionFactura() Then
                        DFPexitosa = True
                        RegresaROC = False
                        Close()
                    Else
                        If ROCLocal = False Then
                            If MsgBox("No se puede regresar a la pantalla principal porque no se ha cancelado el monto total, ¿Desea Eliminar el ROC?", vbYesNo, "Advertencia") = vbYes Then
                                objnFG.EjecutarComando(String.Format("
                                                                    Declare @IdPV INT,
                                                                            @MaxL INT,
                                                                            @NoFac VARCHAR(50),
                                                                            @Credito BIT

                                                                    Select @IdPV = IdPuntoVenta From caROC Where id_empresa = {0} And ROC = '{2}'
                                                                    Select @MaxL = Coalesce([Longitud ROC],0) From faPuntoVenta Where id_empresa = {0} And IdPuntoVenta = @IdPV
                                                                    
                                                                    Select  @NoFac = Coalesce(ffp.IdFactura,''),
                                                                            @Credito = ff.Credito
                                                                    From faFacturasPagos As ffp
                                                                    Inner Join faFacturas As ff On
                                                                        ffp.id_empresa = ff.id_empresa And
                                                                        ffp.IdFactura = ff.IdFactura
                                                                    Where ffp.id_empresa = {0} And 
                                                                    ffp.IdROC = {1} And
                                                                    ffp.ROC = '{2}';
                                                                    
                                                                    If @NoFac <> '' And @Credito = 0
                                                                    Begin
                                                                        Delete From faFacturasDetalle Where id_empresa = {0} And IdFactura = @NoFac;
                                                                        Delete From faFacturas Where id_empresa = {0} And IdFactura = @NoFac;
                                                                    End
                                                                    Delete From caROCDetalleFormaPago Where id_empresa = {0} And IdROC = {1} And ROC = '{2}'; 
                                                                    Delete From caROCRetenciones Where id_empresa = {0} And IdROC = {1} And ROC = '{2}';
                                                                    Delete From faFacturasPagos Where id_empresa = {0} And ROC = '{2}';
                                                                    Delete From caROC Where id_empresa = {0} And IdROC = {1} And ROC = '{2}';

                                                                    If @MaxL > 0 
                                                                    Begin
                                                                        Update faPuntoVenta
                                                                        Set
                                                                            [Ultimo ROC] = (Select Top (1) ROC
                                                                                            From caROC Where id_empresa = {0}
                                                                                            And IdPuntoVenta = @IdPV ORDER BY IdROC DESC)
                                                                        Where id_empresa = {0} And IdPuntoVenta = @IdPV
                                                                    End;
                                                                    ", IdEmpresa,
                                                                   teIdROC.EditValue,
                                                                   teROC.EditValue,
                                                                   NoROCAnterior,
                                                                   IdPuntoVenta))

                                DFPexitosa = False
                                RegresaROC = False
                                Close()
                            Else
                                Exit Sub
                            End If
                        Else
                            If MsgBox("No se puede regresar a la pantalla principal porque no se ha cancelado el monto total, ¿Desea Eliminar el ROC?", vbYesNo, "Advertencia") = vbYes Then
                                objnFG.EjecutarComando(String.Format("
                                                                        Declare @IdPV INT,
                                                                                @MaxL INT

                                                                        Select @IdPV = IdPuntoVenta From caROC Where id_empresa = {0} And ROC = '{2}'
                                                                        Select @MaxL = Coalesce([Longitud ROC],0) From faPuntoVenta Where id_empresa = {0} And IdPuntoVenta = @IdPV

                                                                    
                                                                        Delete From caROCDetalleFormaPago Where id_empresa = {0} And IdROC = {1} And ROC = '{2}'; 
                                                                        Delete From caROCRetencionesLocales Where id_empresa = {0} And IdROC = {1} And ROC = '{2}';
                                                                        Delete From caROC Where id_empresa = {0} And IdROC = {1} And ROC = '{2}';

                                                                        If @MaxL > 0 
                                                                        Begin
                                                                            Update faPuntoVenta
                                                                            Set
                                                                                [Ultimo ROC] = (Select Top (1) ROC
                                                                                                From caROC Where id_empresa = {0}
                                                                                                And IdPuntoVenta = @IdPV ORDER BY IdROC DESC)
                                                                            Where id_empresa = {0} And IdPuntoVenta = @IdPV
                                                                        End;",
                                                                     IdEmpresa,
                                                                     teIdROC.EditValue,
                                                                     teROC.EditValue,
                                                                     NoROCAnterior,
                                                                     IdPuntoVenta))

                                DFPexitosa = False
                                RegresaROC = False
                                Close()
                            Else
                                Exit Sub
                            End If
                        End If
                    End If
                Case "RegresarROC"
                    RegresaROC = True
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Public Function ValidarCambioFactura() As Double
        Dim ds As New DataSet
        Dim nValor As Double

        Try
            If MonedaPago = "C$" Then
                ds = objnFG.Consultas(String.Format("Select  Coalesce(Sum(Q1.[Valor Cordobas]),0)
                                                     From caROCDetalleFormaPago As Q1
                                                     Where Q1.id_empresa = {0} And Q1.IdROC = {1} And
                                                     Q1.ROC = '{2}' And Q1.IdCliente = {3} And
                                                     Q1.[Moneda Origen] = '{4}'",
                                                    IdEmpresa,
                                                    Val(teIdROC.EditValue),
                                                    teROC.EditValue,
                                                    Val(teIdCliente.EditValue),
                                                    MonedaPago), "SFP")
                nValor = vROCC - ds.Tables(0).Rows(0).Item(0)
            Else
                ds = objnFG.Consultas(String.Format("Select  Coalesce(Sum(Q1.[Valor Dolares]),0)
                                                     From caROCDetalleFormaPago As Q1
                                                     Where Q1.id_empresa = {0} And Q1.IdROC = {1} And
                                                     Q1.ROC = '{2}' And Q1.IdCliente = {3} And
                                                     Q1.[Moneda Origen] = '{4}'",
                                                    IdEmpresa,
                                                    Val(teIdROC.EditValue),
                                                    teROC.EditValue,
                                                    Val(teIdCliente.EditValue),
                                                    MonedaPago), "SFP")
                nValor = vROCD - ds.Tables(0).Rows(0).Item(0)
            End If
            Return nValor
        Catch ex As Exception
            MsgBox(ex.Message)
            Return -1
        End Try
    End Function

    Private Function ValidarCancelacionFactura() As Boolean
        Dim ds As New DataSet

        Try
            If MonedaPago = "C$" Then
                ds = objnFG.Consultas(String.Format("Select  Coalesce(Sum(Q1.[Valor Cordobas]),0)
                                                     From caROCDetalleFormaPago As Q1
                                                     Where Q1.id_empresa = {0} And Q1.IdROC = {1} And
                                                     Q1.ROC = '{2}' And Q1.IdCliente = {3} And
                                                     Q1.[Moneda Origen] = '{4}' And Q1.IdFormaPago IN
                                                     (
                                                        Select Q2.IdFormaPago
                                                        From caFormasPago As Q2
                                                        Where Q2.id_empresa = Q1.id_empresa And
                                                        (Q2.[Diferencial Cambiario] =  0 Or
                                                         Q2.[Diferencial Cambiario] IS NULL)
                                                     );",
                                                    IdEmpresa,
                                                    Val(teIdROC.EditValue),
                                                    teROC.EditValue,
                                                    Val(teIdCliente.EditValue),
                                                    MonedaPago), "SFP")
                If ds.Tables(0).Rows(0).Item(0) = vROCC Then
                    Return True
                Else
                    Return False
                End If
            Else
                ds = objnFG.Consultas(String.Format("Select  Coalesce(Sum(Q1.[Valor Dolares]),0)
                                                     From caROCDetalleFormaPago As Q1
                                                     Where Q1.id_empresa = {0} And Q1.IdROC = {1} And
                                                     Q1.ROC = '{2}' And Q1.IdCliente = {3} And
                                                     Q1.[Moneda Origen] = '{4}' And Q1.IdFormaPago IN
                                                     (
                                                        Select Q2.IdFormaPago
                                                        From caFormasPago As Q2
                                                        Where Q2.id_empresa = Q1.id_empresa And
                                                        (Q2.[Diferencial Cambiario] =  0 Or
                                                         Q2.[Diferencial Cambiario] IS NULL)
                                                     );",
                                                    IdEmpresa,
                                                    Val(teIdROC.EditValue),
                                                    teROC.EditValue,
                                                    Val(teIdCliente.EditValue),
                                                    MonedaPago), "SFP")
                If ds.Tables(0).Rows(0).Item(0) = vROCD Then
                    Return True
                Else
                    Return False
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCaja.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCaja_EditValueChanged(sender As Object, e As EventArgs) Handles glueCaja.EditValueChanged
        If glueCaja.EditValue Is Nothing Then
            Exit Sub
        Else
            If glueCaja.EditValue = -1 Then
                Exit Sub
            Else
                'tTCV.EditValue = glueCaja.GetSelectedDataRow("TC Venta")
                'tTCC.EditValue = glueCaja.GetSelectedDataRow("TC Compra")
                If glueCaja.GetSelectedDataRow("Moneda") = "C$" Then
                    teVD.Properties.ReadOnly = True
                    teVC.Properties.ReadOnly = False
                Else
                    teVD.Properties.ReadOnly = False
                    teVC.Properties.ReadOnly = True
                End If
            End If
        End If
    End Sub

    Private Sub glueFP_EditValueChanged(sender As Object, e As EventArgs) Handles glueFP.EditValueChanged
        Try
            Dim ds As New DataSet

            If glueFP.EditValue Is Nothing Then
                Exit Sub
            Else
                If Val(glueFP.EditValue) <= 0 Then
                    Exit Sub
                Else
                    If rgMoneda.SelectedIndex = 0 Then
                        teVC.Select()
                    Else
                        teVD.Select()
                    End If
                    If InStr(glueFP.Text, "TARJETA") > 0 Or InStr(glueFP.Text, "PAY") > 0 Then
                        teTH.Properties.ReadOnly = False
                        teReferencia.EditValue = String.Empty
                        teReferencia.Properties.ReadOnly = False
                    ElseIf InStr(glueFP.Text, "TRANSF") > 0 Or InStr(glueFP.Text, "CHE") > 0 Or InStr(glueFP.Text, "NOT") > 0 Then
                        teTH.Properties.ReadOnly = True
                        teTH.EditValue = String.Empty
                        teReferencia.Properties.ReadOnly = False
                    Else
                        teTH.Properties.ReadOnly = True
                        teTH.EditValue = String.Empty
                        teReferencia.Properties.ReadOnly = True
                        teReferencia.EditValue = String.Empty
                    End If

                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub rgMoneda_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rgMoneda.SelectedIndexChanged
        Try
            Dim ds As New DataSet

            If rgMoneda.SelectedIndex = -1 Then
                Exit Sub
            Else
                ds = objnFG.Consultas(String.Format("Select Q1.[Id Caja],
                                                            Q1.IdEmpleado,
                                                            Q1.Usuario,
                                                            Q1.[TC Venta],
                                                            Q1.[TC Compra],
                                                            Q1.[Tipo Caja],
                                                            Q1.[Cuenta Contable],
                                                            Q1.Moneda,
                                                            Q2.Naturaleza 
                                                    From caCajas As Q1
                                                    Inner Join cCatalogoContable As Q2 On 
                                                        Q1.id_empresa = Q2.id_empresa And 
                                                        Q1.[Cuenta Contable] = Q2.Cuenta 
                                                    Where Q2.Transaccional = 1 And 
                                                    Q1.id_empresa = {0} And 
                                                    Q1.Cerrada = 0 And 
                                                    Q1.Moneda = '{2}' And
                                                    Q1.[TC Venta] > 0 And
                                                    Q1.[TC Compra] > 0 And
                                                    Q1.IdPuntoVenta = {3} And
                                                    Q1.[Id Caja] In (
                                                                        Select IdCaja 
                                                                        From caCajasxUsuario 
                                                                        Where id_empresa = {0}
                                                                        And IdUsuario = '{1}' 
                                                                        And Moneda = '{2}' 
                                                                        And Activa = 1
                                                                    )", IdEmpresa,
                                                                        Usuario,
                                                                        IIf(rgMoneda.SelectedIndex = 0, "C$", "USD$"),
                                                                        IdPuntoVenta), "Caja")
                If ds.Tables(0).Rows.Count = 0 Then
                    MsgBox("No hay registro de cajas, por favor verifique que no esté cerrada, que la moneda sea incorrecta o no tenga valor en el tipo de cambio de venta y compra", vbOKOnly, "Advertencia")
                    Exit Sub
                End If
                gluevCaja.Columns.Clear()
                glueCaja.Properties.DataSource = ds.Tables(0)
                glueCaja.Properties.ValueMember = "Id Caja"
                glueCaja.Properties.DisplayMember = "Usuario"
                gluevCaja.OptionsView.ColumnAutoWidth = False
                gluevCaja.BestFitColumns()
                glueCaja.Properties.BestFitMode = BestFitMode.BestFitResizePopup

                glueCaja.EditValue = ds.Tables(0).Rows(0).Item(0)

                If MonedaPago = "C$" Then
                    teCambioC.EditValue = ValidarCambioFactura()
                    teCambioD.EditValue = Val(teCambioC.EditValue) / Val(tTCO.EditValue)
                Else
                    teCambioD.EditValue = ValidarCambioFactura()
                    If Val(teCambioD.EditValue) > 0 Then
                        lciCordobas.Text = "Saldo C$"
                        lciDolares.Text = "Saldo USD$"
                        If rgMoneda.SelectedIndex = 0 Then
                            teCambioC.EditValue = Val(teCambioD.EditValue) * Val(tTCV.EditValue)
                        Else
                            teCambioC.EditValue = Val(teCambioD.EditValue) * Val(tTCO.EditValue)
                        End If

                    Else
                        lciCordobas.Text = "Cambio C$"
                        lciDolares.Text = "Cambio USD$"
                        If rgMoneda.SelectedIndex = 0 Then
                            If PagoCompletoDolares() Then
                                teCambioC.EditValue = Val(teCambioD.EditValue) * Val(tTCV.EditValue)
                            Else
                                teCambioC.EditValue = Val(teCambioD.EditValue) * Val(tTCV.EditValue)
                            End If
                        Else
                            teCambioC.EditValue = Val(teCambioD.EditValue) * Val(tTCO.EditValue)
                        End If

                    End If
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub teVD_EditValueChanged(sender As Object, e As EventArgs) Handles teVD.EditValueChanged
        If Val(tTCV.EditValue) > 0 And rgMoneda.SelectedIndex = 1 Then
            teVC.EditValue = Val(teVD.EditValue) * Val(tTCV.EditValue)
        End If
    End Sub

    Private Sub tTCV_EditValueChanged(sender As Object, e As EventArgs) Handles tTCV.EditValueChanged
        If Val(tTCV.EditValue) > 0 And rgMoneda.SelectedIndex = 1 And MonedaPago = "C$" Then
            'teCambioC.EditValue = Val(teCambioD.EditValue) * Val(tTCV.EditValue)
            teCambioD.EditValue = Val(teCambioC.EditValue) / Val(tTCV.EditValue)
            teVC.EditValue = Val(teVD.EditValue) * Val(tTCV.EditValue)
        ElseIf Val(tTCO.EditValue) > 0 And rgMoneda.SelectedIndex = 0 And MonedaPago = "USD$" Then
            teCambioC.EditValue = Val(teCambioD.EditValue) * Val(tTCV.EditValue)
            teVC.EditValue = Val(teVD.EditValue) * Val(tTCV.EditValue)
        End If
    End Sub

    Private Sub teVC_EditValueChanged(sender As Object, e As EventArgs) Handles teVC.EditValueChanged
        If rgMoneda.SelectedIndex = 0 And MonedaPago = "USD$" Then
            'teCambioC.EditValue = Val(teCambioD.EditValue) * Val(tTCV.EditValue)
            teVD.EditValue = Math.Round((Val(teVC.EditValue) / Val(tTCV.EditValue)), 2, MidpointRounding.AwayFromZero)
        End If
    End Sub
End Class
