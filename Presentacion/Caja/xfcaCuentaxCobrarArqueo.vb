Imports Negocio
Imports Entidades
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors

Partial Public Class xfcaCuentaxCobrarArqueo
    Dim objnFG As New nFuncionesGenerales
    Dim objeACM As New e_cAsientoMaestro
    Dim objeACD As New e_cAsientoDetalle
    Dim objnAC As New nAsientos
    Dim IdAsiento As String

    Private Sub xfcaCuentaxCobrarArqueo_Load(sender As Object, e As EventArgs) Handles Me.Load
        tIdEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
        CargarAuxiliares()

        With Me.glueCC.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Regresar"
                    Close()
                Case "Guardar"
                    Try
                        If Validar() Then
                            CrearAsiento()
                            objnFG.EjecutarComando(String.Format("
                                                                Update caArqueoCaja
                                                                Set
                                                                    IdAsientoContable = '{0}'
                                                                Where id_empresa = {1} And IdArqueo = {2} And IdCaja = {3}", IdAsiento, IdEmpresa, teIdArqueo.EditValue, teIdCaja.EditValue))
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Advertencia")
                            Dispose()
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("   Select  Cuenta,
                                                        Descripcion,
                                                        Nivel,
                                                        Transaccional,
                                                        Naturaleza 
                                                From cCatalogoContable Where id_empresa = {0}", IdEmpresa), "CC")
        gluevCC.Columns.Clear()
        glueCC.Properties.DataSource = ds.Tables(0)
        glueCC.Properties.ValueMember = "Cuenta"
        glueCC.Properties.DisplayMember = "Descripcion"
        gluevCC.OptionsView.ColumnAutoWidth = False
        gluevCC.BestFitColumns()
        glueCC.Properties.BestFitMode = BestFitMode.BestFitResizePopup
    End Sub

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If teObservaciones.Text = vbNullString Then
            Validar = False
            MsgBox("Se debe registrar el Concepto del Asiento Contable", vbOKOnly, "Advertencia")
            teObservaciones.Select()
        ElseIf glueCC.EditValue = "-1" Then
            Validar = False
            MsgBox("Debe seleccionar la Cuenta Contable asociada al Cliente para continuar", vbOKOnly, "Advertencia")
            glueCC.Select()
        ElseIf EsTransaccional(glueCC.EditValue) = False Then
            Validar = False
            MsgBox("Se debe seleccionar una Cuenta Contable Transaccional para poder continuar, por favor verifique", vbOKOnly, "Advertencia")
            glueCC.Select()
        End If
    End Function

    Private Function EsTransaccional(Cuenta As String) As Boolean
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select Transaccional From cCatalogoContable Where id_empresa = {0} And Cuenta = '{1}'", IdEmpresa, Cuenta), "CT")
        EsTransaccional = ds.Tables(0).Rows(0).Item(0)
    End Function

    Private Sub CrearAsiento()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("Select [Cuenta Contable] From caCajas Where id_empresa = {0} And [Id Caja] = {1}",
                                                IdEmpresa,
                                                Val(teIdCaja.EditValue)), "CCaja")
            If ds.Tables(0).Rows.Count > 0 Then
                If Validar() Then
                    objeACM.IdEmpresa = IdEmpresa
                    objeACM.IdAsiento = "Esperando..."
                    objeACM.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                    objeACM.Descripcion = teObservaciones.Text
                    objeACM.TipoAsiento = 3
                    objeACM.TipoDocumento = 8
                    objeACM.TasaCambio = BuscarTC()
                    objeACM.Uc = Usuario
                    objeACM.Um = Usuario

                    objeACD.IdEmpresa = IdEmpresa
                    objeACD.IdAsiento = "Esperando..."
                    objeACD.Id = 0
                    objeACD.Cuenta = glueCC.EditValue
                    objeACD.Documento = teObservaciones.Text
                    objeACD.RUC = ""
                    objeACD.RazonSocial = ""
                    objeACD.Factura = ""
                    objeACD.SubTotalFactura = 0.00
                    objeACD.FechaEmision = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

                    objeACD.DebeCOR = (Val(teMonto.EditValue) * -1)
                    objeACD.HaberCOR = 0.00
                    objeACD.DebeUSD = Math.Round(((Val(teMonto.EditValue) * -1) / BuscarTC()), 2)
                    objeACD.HaberUSD = 0.00

                    objeACD.Uc = Usuario
                    objeACD.Um = Usuario
                    objnAC.acAsientos(objeACM, objeACD, 1)

                    IdAsiento = objeACM.IdAsiento

                    objeACM.IdAsiento = IdAsiento
                    objeACD.IdEmpresa = IdEmpresa
                    objeACD.IdAsiento = IdAsiento
                    objeACD.Id = 0
                    objeACD.Cuenta = ds.Tables(0).Rows(0).Item(0)
                    objeACD.Documento = teObservaciones.Text
                    objeACD.RUC = ""
                    objeACD.RazonSocial = ""
                    objeACD.Factura = ""
                    objeACD.SubTotalFactura = 0.00
                    objeACD.FechaEmision = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))

                    objeACD.DebeCOR = 0.00
                    objeACD.HaberCOR = (Val(teMonto.EditValue) * -1)
                    objeACD.DebeUSD = 0.00
                    objeACD.HaberUSD = Math.Round(((Val(teMonto.EditValue) * -1) / BuscarTC()), 2)

                    objeACD.Uc = Usuario
                    objeACD.Um = Usuario
                    objnAC.acAsientos(objeACM, objeACD, 1)

                    CargarAuxiliares()
                End If
            Else
                MsgBox("No se puede crear el Asiento Contable porque no hay una Cuenta Contable asociada a la Caja")
                Exit Sub
            End If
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
End Class
