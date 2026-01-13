Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors

Partial Public Class xfcaSelectFacturasPagarRetLocal
    Dim objnROCRet As New ncaROCRetenciones
    Dim objeROCRet As New ecaROCRetencionesLocales
    Dim objnFG As New nFuncionesGenerales
    Dim columnaModificada As String

    Public sIdDoc As String
    Public MonedaROC As String

    Public TotalROCC As Double
    Public TotalROCD As Double

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("Select Q1.IdCliente, 
                                                        Q1.[RUC-Cedula], 
                                                        Q1.[Razon Social], 
                                                        Q1.IdDescuento, 
                                                        Q1.Celular, 
                                                        Q1.[Cuenta Contable] As [Cuenta x Cobrar],
                                                        Q2.Descripcion 
                                                From faClientes As Q1 
                                                Inner Join cCatalogoContable As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.[Cuenta Contable] = Q2.Cuenta
                                                Where Q1.id_empresa = {0}", IdEmpresa), "Clientes")
            gluevCliente.Columns.Clear()
            glueCliente.Properties.DataSource = ds.Tables(0)
            glueCliente.Properties.ValueMember = "IdCliente"
            glueCliente.Properties.DisplayMember = "Razon Social"
            gluevCliente.OptionsView.ColumnAutoWidth = False
            gluevCliente.BestFitColumns()
            glueCliente.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select Q1.[Id Caja], 
                                                        Q1.[Fecha Apertura], 
                                                        Q1.Usuario, 
                                                        Q1.IdPuntoVenta, 
                                                        Q3.Ubicacion, 
                                                        Q1.[Tipo Caja], 
                                                        Q1.[Cuenta Contable],
                                                        Q2.Descripcion, 
                                                        Q1.Moneda 
                                                From caCajas As Q1 
                                                Inner Join cCatalogoContable As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.[Cuenta Contable] = Q2.Cuenta 
                                                Inner Join faPuntoVenta As Q3 On Q1.id_empresa = Q3.id_empresa And Q1.IdPuntoVenta = Q3.IdPuntoVenta
                                                Where Q1.id_empresa = {0} And Q1.Cerrada = 0", IdEmpresa), "Cajas")
            gluevCaja.Columns.Clear()
            glueCaja.Properties.DataSource = ds.Tables(0)
            glueCaja.Properties.ValueMember = "Id Caja"
            glueCaja.Properties.DisplayMember = "Usuario"
            gluevCaja.OptionsView.ColumnAutoWidth = False
            gluevCaja.BestFitColumns()
            glueCaja.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select IdFormaPago, Descripcion From caFormasPago " &
                                                "Where id_empresa = {0} And Moneda = '{1}'", IdEmpresa, MonedaROC), "FormasPago")
            gluevFormaPago.Columns.Clear()
            glueFormaPago.Properties.DataSource = ds.Tables(0)
            glueFormaPago.Properties.ValueMember = "IdFormaPago"
            glueFormaPago.Properties.DisplayMember = "Descripcion"
            gluevFormaPago.OptionsView.ColumnAutoWidth = False
            gluevFormaPago.BestFitColumns()
            glueFormaPago.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select IdRetencion,
                                                        CodigoDGI,
                                                        Descripcion,
                                                        Porcentaje,
                                                        [Monto Minimo] 
                                                From faRetenciones 
                                                Where id_empresa = {0} And Efectuadas = 1", IdEmpresa), "Ret")
            gluevRet.Columns.Clear()
            gluevRet.OptionsView.ColumnAutoWidth = False
            glueRet.Properties.DataSource = ds.Tables(0)
            glueRet.Properties.ValueMember = "IdRetencion"
            glueRet.Properties.DisplayMember = "Descripcion"
            gluevRet.OptionsView.ColumnAutoWidth = False
            gluevRet.BestFitColumns()
            glueRet.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Limpiar()
        glueCliente.EditValue = String.Empty
        glueFormaPago.EditValue = String.Empty
        glueCaja.EditValue = String.Empty
        tTCP.EditValue = "0.0000"
        tTC.EditValue = "0.0000"
        ceME.Checked = False
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        GroupControl2.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
        wuiBotones.Buttons(2).Properties.Enabled = opc
    End Sub

    Private Sub xfcaSelectFacturasPagarRetLocal_Load(sender As Object, e As EventArgs) Handles Me.Load
        Limpiar()
        CargarAuxiliares()
        glueCaja.EditValue = IdCaja
        glueCliente.EditValue = IdCliente
        glueFormaPago.EditValue = IdFormaPago
        tROC.Text = NoROC
        teIdROC.EditValue = IdROC
        deFecha.EditValue = FechaROC
        'tTCP.EditValue = TasaCambioParalelo
        glueCaja.Properties.ReadOnly = True
        glueCliente.Properties.ReadOnly = True
        glueFormaPago.Properties.ReadOnly = True
        tROC.ReadOnly = True

        With Me.glueCaja.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueCliente.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueFormaPago.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueRet.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If glueCliente.EditValue = -1 Then
            MsgBox("Debe seleccionar el Cliente para poder continuar", vbOKOnly, "Advertencia")
            Validar = False
            glueCliente.Select()
        ElseIf Val(tTC.EditValue) <= 0 Or Val(tTCP.EditValue) <= 0 Then
            MsgBox("No puede continuar ya que no esta registrado el Tipo de Cambio Oficial O el Tipo de Cambio Paralelo, por favor verifique", vbOKOnly, "Advertencia")
            Validar = False
            tTC.Select()
        ElseIf Val(teMontoRetencion.EditValue) <= 0 Then
            MsgBox("El Monto de la Retención no puede ser menor o igual que cero, por favor verifique", vbOKOnly, "Error")
            Validar = False
            teMontoRetencion.Select()
        ElseIf glueFormaPago.EditValue = -1 Then
            MsgBox("Debe seleccionar la Forma de Pago para poder continuar", vbOKOnly, "Advertencia")
            Validar = False
            glueFormaPago.Select()
        ElseIf glueCaja.EditValue = -1 Then
            MsgBox("Debe seleccionar la Caja General a la que se cargará el ROC para poder continuar", vbOKOnly, "Advertencia")
            Validar = False
            glueCaja.Select()
        ElseIf teReferencia.EditValue = "" Or teReferencia.EditValue = vbNullString Then
            MsgBox("Debe digitar la Referencia o Documento Oficial por la Retención Aplicada", vbOKOnly, "Advertencia")
            Validar = False
            teReferencia.Select()
        ElseIf glueRet.EditValue = -1 Then
            MsgBox("Debe Seleccionar la Retención que se Aplicará al ROC para poder continuar", vbOKOnly, "Advertencia")
            Validar = False
            glueRet.Select()
        ElseIf Val(teMontoRetencion.EditValue) > 0 And TotalROCC = 0 And ceME.Checked = False Then
            MsgBox("No se puede grabar esta retención en C$ porque el valor del ROC en córdobas es cero, por favor verifique", vbOKOnly, "Advertencia")
            Validar = False
            ceME.Select()
        ElseIf Val(teMontoRetencion.EditValue) > 0 And TotalROCD = 0 And ceME.Checked = True Then
            MsgBox("No se puede grabar esta retención en USD$ porque el valor del ROC en dólares es cero, por favor verifique", vbOKOnly, "Advertencia")
            Validar = False
            ceME.Select()
        End If
    End Function

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Guardar"
                    If Validar() Then
                        IdCliente = glueCliente.EditValue
                        IdFormaPago = glueFormaPago.EditValue
                        IdCaja = glueCaja.EditValue
                        'TipoROC = "ROC "
                        NoROC = tROC.EditValue
                        If GrabarCheque() Then
                            MsgBox("Operación Realizada con Exito, el ROC Generado es: " & IdROC, vbOKOnly, "Felicidades")
                            Me.Close()
                        Else
                            Exit Sub
                        End If
                    End If
                Case "Regresar"
                    CerrarFormulario = False
                    Me.Close()
                Case "Actualizar"
                    CargarAuxiliares()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function BuscarTC() As Double
        Dim ds As New DataSet
        Dim Fecha As String
        Try
            deFecha.EditValue = IIf(deFecha.EditValue = Nothing, Now, deFecha.EditValue)
            Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
            ds = objnFG.Consultas(String.Format("Select Case When ValorOficial Is Null Then 0 Else ValorOficial End From cTasaCambio Where Fecha = '{0}'", Fecha), "TasaCambio")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        If ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item(0)
        Else
            Return 0
        End If
    End Function

    Private Function GrabarCheque() As Boolean
        'Dim i As Integer
        Dim IdPago As Integer = 0

        If tTC.EditValue = 0 Then
            MsgBox("Se debe de cargar la Tasa de Cambio para el mes actual")
        ElseIf glueRet.EditValue = -1 Or glueRet.EditValue = 0 Then
            MsgBox("Debe seleccionar la Retención que se aplicará al ROC para poder continuar", vbOKOnly, "Advertencia")
            Return False
        Else
            Try
                objeROCRet.IdEmpresa = IdEmpresa
                objeROCRet.IdROC = IIf(teIdROC.Text = String.Empty, 0, Val(teIdROC.EditValue))
                objeROCRet.ROC = tROC.EditValue
                objeROCRet.IdRetencion = glueRet.EditValue
                objeROCRet.IdPago = 0
                objeROCRet.Moneda = IIf(ceME.Checked, "USD$", "C$")
                objeROCRet.Referencia = teReferencia.EditValue
                If ceME.Checked Then
                    objeROCRet.MontoD = Val(teMontoRetencion.EditValue)
                    objeROCRet.MontoC = Math.Round(Val(teMontoRetencion.EditValue) * Val(tTC.EditValue), 2)
                Else
                    objeROCRet.MontoD = Math.Round(Val(teMontoRetencion.EditValue) / Val(tTC.EditValue), 2)
                    objeROCRet.MontoC = Val(teMontoRetencion.EditValue)
                End If

                objeROCRet.TasaCambio = Val(tTC.EditValue)
                objeROCRet.TasaCambioParalelo = Val(tTCP.EditValue)
                objeROCRet.Uc = Usuario
                objeROCRet.Um = Usuario
                objnROCRet.spcaROCRetencionesLocales(objeROCRet)

                TasaCambioParalelo = Val(tTCP.EditValue)
                Return True
            Catch ex As Exception
                MsgBox(ex.Message)
                Return False
            End Try
        End If
    End Function

    Private Sub deFecha_EditValueChanged(sender As Object, e As EventArgs) Handles deFecha.EditValueChanged
        tTC.EditValue = BuscarTC()
        tTCP.EditValue = BuscarTC()
    End Sub

    Private Sub glueCaja_Popup(sender As Object, e As EventArgs) Handles glueCaja.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCliente_Popup(sender As Object, e As EventArgs) Handles glueCliente.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueFormaPago_Popup(sender As Object, e As EventArgs) Handles glueFormaPago.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueRet_Popup(sender As Object, e As EventArgs) Handles glueRet.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class









































