Imports Negocio
Imports DevExpress.XtraBars.Docking2010

Partial Public Class xfCerrarAbrirMes
    Dim objnAC As New nAsientos
    Dim objnFG As New nFuncionesGenerales

    Public Etiqueta As String

    Private Sub xfCerrarAbrirMes_Load(sender As Object, e As EventArgs) Handles Me.Load
        deFecha.EditValue = Now
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        Etiqueta = EtiquetaCierre
        wuiBotones.Buttons(0).Properties.Caption = Etiqueta
    End Sub

    Private Sub deFecha_EditValueChanged(sender As Object, e As EventArgs) Handles deFecha.EditValueChanged
        tPeriodo.Text = Format(Year(deFecha.EditValue), "0000") & "-" & Format(Month(deFecha.EditValue), "00")
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Dim Fecha As String
        Dim sFI As String
        Dim sFF As String
        Dim dFecha As Date

        Dim Comprobantes As Integer = 0
        Dim ds As New DataSet

        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Aplicar"
                    Fecha = Format(Year(deFecha.EditValue), "0000") & "/" & Format(Month(deFecha.EditValue), "00") & "/" & Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00")
                    dFecha = PrimerDiaDelMes(deFecha.EditValue)
                    sFI = String.Format("{0}/{1}/{2}", Format(Year(dFecha), "0000"), Format(Month(dFecha), "00"), Format(Microsoft.VisualBasic.Day(dFecha), "00"))
                    dFecha = UltimoDiaDelMes(deFecha.EditValue)
                    sFF = String.Format("{0}/{1}/{2}", Format(Year(dFecha), "0000"), Format(Month(dFecha), "00"), Format(Microsoft.VisualBasic.Day(dFecha), "00"))

                    If Etiqueta = "Aplicar Cierre" Then
                        Try
                            gcRegistros.DataSource = Nothing

                            'Validando que la Balanza del mes este cuadrada
                            ds = objnFG.Consultas(String.Format("
                                DECLARE @BC BIT;
                                EXEC @BC = dbo.fValidarBalanza {0},{1},{2};
                                SELECT @BC;",
                                IdEmpresa, Year(sFF), Month(sFF)), "VBancos")
                            If ds.Tables(0).Rows(0).Item(0) = False Then
                                MsgBox("El Cierre del Mes no se puede realizar porque la Balanza de Comprobación esta descuadrada, por favor verifique", vbOKOnly, "Advertencia")
                                Exit Sub
                            End If

                            'Validando Módulo de Bancos
                            ds = objnFG.Consultas(String.Format("Select * From fValidarCierreContableBancos({0},'{1}','{2}')", IdEmpresa, sFI, sFF), "VBancos")
                            If ds.Tables(0).Rows.Count > 0 Then
                                MsgBox("El Cierre del Mes no se puede realizar porque hay Transacciones en el módulo de Bancos pendientes de Contabilizar, por favor verifique el detalle a continuación", vbOKOnly, "Advertencia")
                                gcRegistros.DataSource = ds.Tables(0)
                                gvRegistros.OptionsView.ColumnAutoWidth = False
                                gvRegistros.BestFitColumns()
                                Exit Sub
                            End If

                            'Validando Módulo de Bancos - Documentos sin Conciliar
                            ds = objnFG.Consultas(String.Format("Select * From fValidarCierreDocumentosSinConciliar({0},'{1}','{2}')", IdEmpresa, sFI, sFF), "VBancos")
                            If ds.Tables(0).Rows.Count > 0 Then
                                MsgBox("El Cierre del Mes no se puede realizar porque hay Transacciones en el módulo de Bancos pendientes de Conciliar, por favor verifique el detalle a continuación", vbOKOnly, "Advertencia")
                                gcRegistros.DataSource = ds.Tables(0)
                                gvRegistros.OptionsView.ColumnAutoWidth = False
                                gvRegistros.BestFitColumns()
                                Exit Sub
                            End If

                            'Validando Módulo de Bancos - Conciliaciones sin Finalizar
                            ds = objnFG.Consultas(String.Format("Select * From fValidarCierreConciliacionesSinTerminar({0},'{1}','{2}')", IdEmpresa, sFI, sFF), "VBancos")
                            If ds.Tables(0).Rows.Count > 0 Then
                                MsgBox("El Cierre del Mes no se puede realizar porque hay Conciliaciones pendientes de Finalizar en el módulo de Bancos, por favor verifique el detalle a continuación", vbOKOnly, "Advertencia")
                                gcRegistros.DataSource = ds.Tables(0)
                                gvRegistros.OptionsView.ColumnAutoWidth = False
                                gvRegistros.BestFitColumns()
                                Exit Sub
                            End If

                            gcRegistros.DataSource = Nothing
                            'Validando Módulo de Clientes
                            ds = objnFG.Consultas(String.Format("Select * From fValidarCierreContableClientes({0},'{1}','{2}')", IdEmpresa, sFI, sFF), "VClientes")
                            If ds.Tables(0).Rows.Count > 0 Then
                                MsgBox("El Cierre del Mes no se puede realizar porque hay Transacciones en el módulo de Facturación pendientes de Contabilizar, por favor verifique el detalle a continuación", vbOKOnly, "Advertencia")
                                gcRegistros.DataSource = ds.Tables(0)
                                gvRegistros.OptionsView.ColumnAutoWidth = False
                                gvRegistros.BestFitColumns()
                                Exit Sub
                            End If

                            gcRegistros.DataSource = Nothing
                            'Validando Módulo de Inventario
                            ds = objnFG.Consultas(String.Format("Select * From fValidarCierreContableInventario({0},'{1}','{2}')", IdEmpresa, sFI, sFF), "VInventario")
                            If ds.Tables(0).Rows.Count > 0 Then
                                MsgBox("El Cierre del Mes no se puede realizar porque hay Transacciones en el módulo de Control de Inventario pendientes de Contabilizar, por favor verifique el detalle a continuación", vbOKOnly, "Advertencia")
                                gcRegistros.DataSource = ds.Tables(0)
                                gvRegistros.OptionsView.ColumnAutoWidth = False
                                gvRegistros.BestFitColumns()
                                Exit Sub
                            End If

                            gcRegistros.DataSource = Nothing
                            'Validando Módulo de Caja
                            ds = objnFG.Consultas(String.Format("Select * From fValidarCierreContableCaja({0},'{1}','{2}')", IdEmpresa, sFI, sFF), "VCaja")
                            If ds.Tables(0).Rows.Count > 0 Then
                                MsgBox("El Cierre del Mes no se puede realizar porque hay Transacciones en el módulo de Caja pendientes de Contabilizar, por favor verifique el detalle a continuación", vbOKOnly, "Advertencia")
                                gcRegistros.DataSource = ds.Tables(0)
                                gvRegistros.OptionsView.ColumnAutoWidth = False
                                gvRegistros.BestFitColumns()
                                Exit Sub
                            End If

                            gcRegistros.DataSource = Nothing
                            'Validando Módulo de CxP
                            ds = objnFG.Consultas(String.Format("Select * From fValidarCierreContableCuentasxPagar({0},'{1}','{2}')", IdEmpresa, sFI, sFF), "VCxP")
                            If ds.Tables(0).Rows.Count > 0 Then
                                MsgBox("El Cierre del Mes no se puede realizar porque hay Transacciones en el módulo de Cuentas por Pagar pendientes de Contabilizar, por favor verifique el detalle a continuación", vbOKOnly, "Advertencia")
                                gcRegistros.DataSource = ds.Tables(0)
                                gvRegistros.OptionsView.ColumnAutoWidth = False
                                gvRegistros.BestFitColumns()
                                Exit Sub
                            End If

                            gcRegistros.DataSource = Nothing
                            'Validando Módulo de CxP
                            ds = objnFG.Consultas(String.Format("Select * From fValidarCierreContableCuentasxPagarApliacionAnticipo({0},'{1}','{2}')", IdEmpresa, sFI, sFF), "VCxP")
                            If ds.Tables(0).Rows.Count > 0 Then
                                MsgBox("El Cierre del Mes no se puede realizar porque hay Transacciones en el módulo de Cuentas por Pagar (Aplicación de Anticipos) pendientes de Contabilizar, por favor verifique el detalle a continuación", vbOKOnly, "Advertencia")
                                gcRegistros.DataSource = ds.Tables(0)
                                gvRegistros.OptionsView.ColumnAutoWidth = False
                                gvRegistros.BestFitColumns()
                                Exit Sub
                            End If

                            gcRegistros.DataSource = Nothing
                            'Validando Módulo de CxP
                            ds = objnFG.Consultas(String.Format("Select * From fValidarCierreContableCuentasxPagarNC({0},'{1}','{2}')", IdEmpresa, sFI, sFF), "VCxP")
                            If ds.Tables(0).Rows.Count > 0 Then
                                MsgBox("El Cierre del Mes no se puede realizar porque hay Transacciones en el módulo de Cuentas por Pagar (Notas de Crédito) pendientes de Contabilizar, por favor verifique el detalle a continuación", vbOKOnly, "Advertencia")
                                gcRegistros.DataSource = ds.Tables(0)
                                gvRegistros.OptionsView.ColumnAutoWidth = False
                                gvRegistros.BestFitColumns()
                                Exit Sub
                            End If

                            objnAC.AplicarCierreMensual(tEmpresa.Text, Fecha, Comprobantes)
                            tComprobantes.Text = Comprobantes
                            MsgBox("Cierre Mensual ejectuado con éxito, a partir de este momento no se podrán modificar los Asientos grabados en este período, a menos que desaplique dicho mes", vbOKOnly, "Advertencia")
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    Else
                        Try
                            objnAC.DesaplicarCierreMensual(tEmpresa.Text, Fecha, Comprobantes)
                            tComprobantes.Text = Comprobantes
                            MsgBox("Apertura de Mes realizada con éxito", vbOKOnly, "Advertencia")
                        Catch ex As Exception
                            MsgBox(ex.Message)
                        End Try
                    End If
                Case "Regresar"
                    Me.Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Function PrimerDiaDelMes(ByVal dtmFecha As Date) As String
        PrimerDiaDelMes = DateSerial(Year(dtmFecha), Month(dtmFecha), 1)
    End Function

    Function UltimoDiaDelMes(ByVal dtmFecha As Date) As Date
        UltimoDiaDelMes = DateSerial(Year(dtmFecha), Month(dtmFecha) + 1, 0)
    End Function
End Class
