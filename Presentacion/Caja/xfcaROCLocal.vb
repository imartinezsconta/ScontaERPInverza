Imports Entidades
Imports Negocio
Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.Utils
Imports System.Drawing.Printing
Imports System.IO
Imports DevExpress.XtraEditors
Imports System.ComponentModel

Public Class xfcaROCLocal
    Public Transaccion As Boolean
    Dim objnFG As New nFuncionesGenerales
    Dim objeROC As New ecaROC
    Dim objnROC As New ncaROC
    Dim Crear As Boolean = False

    Private Sub CargarAP()
        ModuloAccesado = 8
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcMaestro.Enabled = Not Opc
        gcDetalle.Enabled = Not Opc
        wuiBotonesAcciones.Enabled = Not Opc
        wuiBotones.Buttons(0).Properties.Enabled = Opc
        wuiBotones.Buttons(1).Properties.Enabled = Opc
        wuiBotones.Buttons(2).Properties.Enabled = Opc
        wuiBotones.Buttons(3).Properties.Enabled = Opc
        wuiBotones.Buttons(4).Properties.Enabled = Opc
        wuiBotones.Buttons(5).Properties.Enabled = Opc
        wuiBotones.Buttons(6).Properties.Enabled = Opc
    End Sub

    Private Sub ActualizarAP()
        Dim Fi As String
        Dim dsm As New DataSet
        Dim Ff As String

        Fi = String.Format("{0}/{1}/{2}", Format(Year(deFi.EditValue), "0000"), Format(Month(deFi.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFi.EditValue), "00"))
        Ff = String.Format("{0}/{1}/{2}", Format(Year(deFf.EditValue), "0000"), Format(Month(deFf.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFf.EditValue), "00"))

        Try
            gcRegistros.DataSource = Nothing
            gvRegistros.Columns.Clear()
            gvDetalle.Columns.Clear()
            objnFG.ConsultaEspecial(dsm, String.Format("Set DateFormat DMY; 
                                                        Select  Q1.IdROC,
                                                                Q1.ROC,
                                                                Q1.IdCliente,
                                                                CASE WHEN Q2.[Razon Social] = 'CLIENTE CONTADO' OR 
                                                                          Q2.[Razon Social] = 'CLIENTE DE CONTADO' 
                                                                    THEN
                                                                         Q1.[Cliente Contado]
                                                                    ELSE
                                                                         Q2.[Razon Social]
                                                                END AS [Cliente Contado],
                                                                Q1.Fecha,
                                                                Q1.IdTipoPago As [Id Tipo Pago],
                                                                Q5.Descripcion As [Tipo Pago Local],
                                                                Q1.Concepto,
                                                                Q1.[Tasa Cambio],
                                                                Q1.[Tasa Cambio Paralelo],
                                                                Case When Q1.Moneda = 'C$' Then Q1.[Monto C$] Else 0 END As [Sub Total C$],
                                                                Case When Q1.Moneda = 'C$' Then Q1.[Retenciones C$] Else 0 END As [Retenciones C$],
                                                                Case When Q1.Moneda = 'C$' Then Q1.[ROC C$] Else 0 END As [Total ROC C$],
                                                                Case When Q1.Moneda = 'USD$' Then Q1.[Monto USD$] Else 0 END As [Sub Total USD$],
                                                                Case When Q1.Moneda = 'USD$' Then Q1.[Retenciones USD$] Else 0 END As [Retenciones USD$],
                                                                Case When Q1.Moneda = 'USD$' Then Q1.[ROC USD$] Else 0 END As [Total ROC USD$],
                                                                Q1.Moneda,
                                                                Q1.[Moneda Pago],
                                                                Q1.[Tipo ROC],
                                                                Q1.Contabilizado,
                                                                Q1.[Asiento Contable],
                                                                Q1.Anulado,
                                                                Coalesce(Q1.IdPuntoVenta,0) As IdPuntoVenta,
                                                                Coalesce(Q1.IdCentroCosto,0) As IdCentroCosto,
                                                                Q1.Depositado,
                                                                Q1.uc,
                                                                Q1.um,
                                                                Q1.fc,
                                                                Q1.fm 
                                                        From caROC As Q1 
                                                        Inner Join faClientes As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdCliente = Q2.IdCliente 
                                                        --Inner Join caCajas As Q3 On Q1.id_empresa = Q3.id_empresa And Q1.[Id Caja] = Q3.[Id Caja] 
                                                        --Inner Join caFormasPago As Q4 On Q1.id_empresa = Q4.id_empresa And Q1.IdFormaPago = Q4.IdFormaPago
                                                        Inner Join caTipoPago As Q5 On Q1.id_empresa = Q5.id_empresa And Q1.IdTipoPago = Q5.IdTipoPago
                                                        Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And (Q1.IdTipoPago IS NOT NULL Or Q1.IdTipoPago > 0) And
                                                        Q1.id_empresa = {2} Order By Q1.Fecha", Fi, Ff, IdEmpresa), "ROC")
            If dsm.Tables("ROC").Rows.Count > 0 Then
                gcRegistros.DataSource = dsm.Tables("ROC")

                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("Sub Total C$").Summary.Add(Data.SummaryItemType.Sum, "Sub Total C$", "{0:n2}")
                gvRegistros.Columns.Item("Retenciones C$").Summary.Add(Data.SummaryItemType.Sum, "Retenciones C$", "{0:n2}")
                gvRegistros.Columns.Item("Total ROC C$").Summary.Add(Data.SummaryItemType.Sum, "Total ROC C$", "{0:n2}")
                gvRegistros.Columns.Item("Sub Total USD$").Summary.Add(Data.SummaryItemType.Sum, "Sub Total USD$", "{0:n2}")
                gvRegistros.Columns.Item("Retenciones USD$").Summary.Add(Data.SummaryItemType.Sum, "Retenciones USD$", "{0:n2}")
                gvRegistros.Columns.Item("Total ROC USD$").Summary.Add(Data.SummaryItemType.Sum, "Total ROC USD$", "{0:n2}")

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
            ds = objnFG.Consultas(String.Format("Select Q1.IdCliente, 
                                                        Q1.IdClienteOrigen,
                                                        Q1.[RUC-Cedula], 
                                                        Q1.[Razon Social], 
                                                        Q1.IdDescuento, 
                                                        Q1.Celular, 
                                                        Q1.[Cuenta Contable] As [Cuenta x Cobrar], 
                                                        Q2.Descripcion
                                                From faClientes As Q1 
                                                Inner Join cCatalogoContable As Q2 On 
                                                    Q1.id_empresa = Q2.id_empresa And 
                                                    Q1.[Cuenta Contable] = Q2.Cuenta 
                                                Where Q1.id_empresa = {0}", IdEmpresa), "Clientes")
            gluevCliente.Columns.Clear()
            glueCliente.Properties.DataSource = ds.Tables(0)
            glueCliente.Properties.ValueMember = "IdCliente"
            glueCliente.Properties.DisplayMember = "Razon Social"
            gluevCliente.OptionsView.ColumnAutoWidth = False
            gluevCliente.BestFitColumns()
            glueCliente.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select Q1.IdPuntoVenta, 
                                                        Q1.Responsable,
                                                        Q1.Ubicacion, 
                                                        Q1.[Serie ROC], 
                                                        Q1.[Separador ROC], 
                                                        Q1.[Longitud ROC], 
                                                        Q1.[Ultimo ROC],
                                                        Q1.Activo
                                                From faPuntoVenta As Q1 
                                                Where Q1.id_empresa = {0}", IdEmpresa), "Clientes")
            gluevPV.Columns.Clear()
            gluePV.Properties.DataSource = ds.Tables(0)
            gluePV.Properties.ValueMember = "IdPuntoVenta"
            gluePV.Properties.DisplayMember = "Responsable"
            gluevPV.OptionsView.ColumnAutoWidth = False
            gluevPV.BestFitColumns()
            gluePV.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select Q1.IdTipoPago, 
                                                        Q1.Descripcion,
                                                        Q1.[Cuenta Contable],
                                                        Q2.Descripcion As [Nombre Cuenta Contable]
                                                 From caTipoPago As Q1
                                                 Inner Join cCatalogoContable As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.[Cuenta Contable] = Q2.Cuenta
                                                 Where Q1.id_empresa = {0}", IdEmpresa), "TipoPago")
            gluevIdTipoROC.Columns.Clear()
            glueIdTipoROC.Properties.DataSource = ds.Tables(0)
            glueIdTipoROC.Properties.ValueMember = "IdTipoPago"
            glueIdTipoROC.Properties.DisplayMember = "Descripcion"
            gluevIdTipoROC.OptionsView.ColumnAutoWidth = False
            gluevIdTipoROC.BestFitColumns()
            glueIdTipoROC.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select * 
                                                From cCentrosCostos 
                                                Where id_empresa = {0} And Activo = 1;", IdEmpresa), "CatalogoCC")
            gluevCC.Columns.Clear()
            glueCC.Properties.DataSource = ds.Tables(0)
            glueCC.Properties.ValueMember = "IdCentroCosto"
            glueCC.Properties.DisplayMember = "Descripcion"
            gluevCC.OptionsView.ColumnAutoWidth = False
            gluevCC.BestFitColumns()
            glueCC.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Public Sub CargarDetalle(ByVal IdROC As Integer, ROC As String)
        Dim ds As New DataSet
        Try
            If Moneda = "C$" Then
                ds = objnFG.Consultas(String.Format("Select Q1.IdRetencion,
                                                        Q1.Referencia,
                                                        Q2.Descripcion,
                                                        Q1.Moneda,
                                                        Q1.[Monto C$]
                                                 From caROCRetencionesLocales As Q1 Inner Join faRetenciones As Q2 On Q1.id_empresa = Q2.id_empresa And
                                                 Q1.IdRetencion = Q2.IdRetencion Where Q1.id_empresa = {0} And Q1.IdROC = {1} And Q1.ROC = '{2}' ", IdEmpresa, IdROC, ROC), "ROCRetenciones")
                gvRetenciones.Columns.Clear()
                gcRetenciones.DataSource = ds.Tables(0)

                gvRetenciones.OptionsView.ColumnAutoWidth = False
                gvRetenciones.BestFitColumns()

                gvRetenciones.GroupSummary.Add()
                gvRetenciones.Columns.Item("Monto C$").Summary.Add(Data.SummaryItemType.Sum, "Monto C$")

                ds = objnFG.Consultas(String.Format("Select Q1.IdROC,
                                                        Q1.ROC,
                                                        Q1.IdSoporte,
                                                        Q1.Descripcion,
                                                        Q1.[Nombre Archivo],    
                                                        Q1.ImagenSoporte
                                                From caROCSoportes As Q1
                                                Where Q1.id_empresa = {0} And Q1.IdROC = {1} And Q1.ROC = '{2}' ", IdEmpresa, IdROC, ROC), "ROCRetenciones")
                gvSoportes.Columns.Clear()
                gcSoportes.DataSource = ds.Tables(0)

                gvSoportes.OptionsView.ColumnAutoWidth = False
                gvSoportes.BestFitColumns()

                gvSoportes.GroupSummary.Add()
                gvSoportes.Columns.Item("IdSoporte").Summary.Add(Data.SummaryItemType.Count, "IdSoporte")
            Else
                ds = objnFG.Consultas(String.Format("Select Q1.IdRetencion,
                                                            Q1.Referencia,
                                                            Q2.Descripcion,
                                                            Q1.Moneda,
                                                            Q1.[Monto C$] " &
                                            "From caROCRetencionesLocales As Q1 Inner Join faRetenciones As Q2 On Q1.id_empresa = Q2.id_empresa And " &
                                            "Q1.IdRetencion = Q2.IdRetencion Where Q1.id_empresa = {0} And Q1.IdROC = {1} And Q1.ROC = '{2}' ", IdEmpresa, IdROC, ROC), "ROCRetenciones")
                gvRetenciones.Columns.Clear()
                gcRetenciones.DataSource = ds.Tables(0)

                gvRetenciones.OptionsView.ColumnAutoWidth = False
                gvRetenciones.BestFitColumns()

                gvRetenciones.GroupSummary.Add()
                gvRetenciones.Columns.Item("Monto C$").Summary.Add(Data.SummaryItemType.Sum, "Monto C$")

                ds = objnFG.Consultas(String.Format("Select Q1.IdROC,
                                                            Q1.ROC,
                                                            Q1.IdSoporte,
                                                            Q1.Descripcion,
                                                            Q1.[Nombre Archivo],
                                                            Q1.ImagenSoporte " &
                                                "From caROCSoportes As Q1 " &
                                                "Where Q1.id_empresa = {0} And Q1.IdROC = {1} And Q1.ROC = '{2}' ", IdEmpresa, IdROC, ROC), "ROCRetenciones")
                gvSoportes.Columns.Clear()
                gcSoportes.DataSource = ds.Tables(0)

                gvSoportes.OptionsView.ColumnAutoWidth = False
                gvSoportes.BestFitColumns()

                gvSoportes.GroupSummary.Add()
                gvSoportes.Columns.Item("IdSoporte").Summary.Add(Data.SummaryItemType.Count, "IdSoporte")
            End If
            xtcPDetalle.SelectedTabPageIndex = 0
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        Try
            If glueCliente.EditValue = -1 Then
                MsgBox("Debe seleccionar el Cliente para poder continuar", vbOKOnly, "Advertencia")
                Validar = False
                glueCliente.Focus()
            ElseIf gluePV.EditValue = -1 Then
                MsgBox("Debe seleccionar el Punto de Venta para poder continuar", vbOKOnly, "Advertencia")
                Validar = False
                gluePV.Select()
            ElseIf cbTROC.Text = "" Or cbTROC.Text = vbNullString Then
                MsgBox("Debe seleccionar el Tipo de ROC que se esta grabando", vbOKOnly, "Advertencia")
                Validar = False
                cbTROC.Focus()
            ElseIf tDescripcion.Text = "" Or tDescripcion.Text = vbNullString Then
                MsgBox("El Concepto del ROC no debe ser vacío, por favor verifique", vbRetry, "Advertencia")
                Validar = False
                tDescripcion.Focus()
            ElseIf Val(tTC.EditValue) <= 0 Then
                MsgBox("Debe registrar el tipo de cambio para la fecha utilizada", vbRetry, "Advertencia")
                Validar = False
                tTC.Focus()
            ElseIf Val(tTCP.EditValue) <= 0 Then
                MsgBox("Debe registrar el tipo de cambio paralelo para la fecha utilizada", vbRetry, "Advertencia")
                Validar = False
                tTCP.Focus()
            ElseIf Val(tMC.Text) <= 0 Then
                MsgBox("El valor del monto en Córdobas y su equivalente en dólares debe ser mayor que 0, por favor verifique", vbRetry, "Advertencia")
                Validar = False
                tMC.Focus()
            ElseIf UtilizaCC And glueCC.EditValue = -1 Then
                Validar = False
                MsgBox("Debe seleccionar el Centro de Costo ya que esta empresa tiene habilitado el uso para poder continuar", vbOKOnly, "Advertencia")
                glueCC.Select()
            ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                Validar = False
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                deFecha.Focus()
            ElseIf glueIdTipoROC.EditValue = -1 And cbTROC.Text <> "ROC x Anticipo" Then
                Validar = False
                MsgBox("Debe seleccionar el Tipo de Pago que se realiza con este ROC Local, por favor verifique", vbOKOnly, "Advertencia")
                glueIdTipoROC.Focus()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function

    Private Function ValidacionPrevia() As Boolean
        ValidacionPrevia = True
        Try
            If glueCliente.EditValue = -1 Then
                MsgBox("Debe seleccionar el Cliente para poder continuar", vbOKOnly, "Advertencia")
                ValidacionPrevia = False
                glueCliente.Focus()
            ElseIf cbTROC.Text = "" Or cbTROC.Text = vbNullString Then
                MsgBox("Debe seleccionar el Tipo de ROC que se esta grabando", vbOKOnly, "Advertencia")
                ValidacionPrevia = False
                cbTROC.Focus()
            ElseIf UtilizaCC And glueCC.EditValue = -1 Then
                ValidacionPrevia = False
                MsgBox("Debe seleccionar el Centro de Costo ya que esta empresa tiene habilitado el uso para poder continuar", vbOKOnly, "Advertencia")
                glueCC.Select()
            ElseIf Val(tTC.EditValue) <= 0 Then
                MsgBox("El Tipo de Cambio para la fecha seleccionada no puede ser cero, por favor corrija", vbOKOnly, "Advertencia")
                ValidacionPrevia = False
                tTC.Focus()
            ElseIf Val(tTCP.EditValue) <= 0 Then
                MsgBox("El Tipo de Cambio Päralelo para la fecha seleccionada no puede ser cero, por favor corrija", vbOKOnly, "Advertencia")
                ValidacionPrevia = False
                tTCP.Focus()
            ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                ValidacionPrevia = False
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                deFecha.Focus()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function

    Private Sub Limpiar()
        Try
            tID.Text = String.Empty
            deFecha.EditValue = Now
            glueCliente.EditValue = -1
            tROC.Text = String.Empty
            gluePV.EditValue = -1
            teClienteContado.Text = String.Empty
            tDescripcion.Text = String.Empty
            tTC.EditValue = "0.0000"
            tMC.EditValue = "0.00"
            teRetROC.EditValue = "0.00"
            teTROC.EditValue = "0.00"
            tTCP.EditValue = "0.0000"
            cbTROC.Text = ""
            tROC.EditValue = ""
            gvRetenciones.Columns.Clear()
            gcRetenciones.DataSource = Nothing
            glueIdTipoROC.EditValue = -1
            gvSoportes.Columns.Clear()
            gcSoportes.DataSource = Nothing
            ceME.Checked = False
            glueCC.EditValue = -1
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfcaROCLocal_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarAP()
        Habilitar(True)
        ActualizarAP()
        CargarAuxiliares()

        With Me.glueCC.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueCliente.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueIdTipoROC.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.gluePV.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With
    End Sub

    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
        Try
            If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                deFecha.Focus()
                Exit Sub
            End If
            If gvRegistros.GetFocusedRowCellValue("Anulado") = True Or gvRegistros.GetFocusedRowCellValue("Contabilizado") = True Then
                MsgBox("Este ROC no puede ser modificado porque puede estar Contabilizado o Anulado")
                Exit Sub
            End If
            Habilitar(False)
            Limpiar()
            CargarAuxiliares()
            xtcPestañas.SelectedTabPageIndex = 1
            deFecha.Focus()
            Crear = False
            Moneda = gvRegistros.GetFocusedRowCellValue("Moneda")
            If gvRegistros.GetFocusedRowCellValue("Moneda") = "C$" Then
                ceME.Checked = False
                tMC.EditValue = gvRegistros.GetFocusedRowCellValue("Sub Total C$")
                teRetROC.EditValue = gvRegistros.GetFocusedRowCellValue("Retenciones C$")
                teTROC.EditValue = gvRegistros.GetFocusedRowCellValue("Total ROC C$")
            Else
                ceME.Checked = True
                tMC.EditValue = gvRegistros.GetFocusedRowCellValue("Sub Total USD$")
                teRetROC.EditValue = gvRegistros.GetFocusedRowCellValue("Retenciones USD$")
                teTROC.EditValue = gvRegistros.GetFocusedRowCellValue("Total ROC USD$")
            End If
            tID.Text = gvRegistros.GetFocusedRowCellValue("IdROC")
            tROC.EditValue = gvRegistros.GetFocusedRowCellValue("ROC")
            glueIdTipoROC.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Id Tipo Pago")), -1, gvRegistros.GetFocusedRowCellValue("Id Tipo Pago"))
            cbTROC.EditValue = gvRegistros.GetFocusedRowCellValue("Tipo ROC")
            deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
            glueCliente.EditValue = gvRegistros.GetFocusedRowCellValue("IdCliente")
            teClienteContado.EditValue = gvRegistros.GetFocusedRowCellValue("Cliente Contado")
            tDescripcion.Text = gvRegistros.GetFocusedRowCellValue("Concepto")
            tTC.EditValue = gvRegistros.GetFocusedRowCellValue("Tasa Cambio")
            tTCP.EditValue = gvRegistros.GetFocusedRowCellValue("Tasa Cambio Paralelo")
            If gvRegistros.GetFocusedRowCellValue("Moneda") = "C$" Then
                LayoutControlItem18.Text = "Total Pago C$"
                LayoutControlItem19.Text = "Total Retenciones C$"
                LayoutControlItem20.Text = "Total ROC C$"
            Else
                LayoutControlItem18.Text = "Total Pago USD$"
                LayoutControlItem19.Text = "Total Retenciones USD$"
                LayoutControlItem20.Text = "Total ROC USD$"
            End If
            gluePV.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("IdPuntoVenta")), -1, gvRegistros.GetFocusedRowCellValue("IdPuntoVenta"))
            glueCC.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("IdCentroCosto")), -1, gvRegistros.GetFocusedRowCellValue("IdCentroCosto"))

            CargarDetalle(Val(tID.EditValue), tROC.EditValue)
            tROC.Properties.ReadOnly = True
            glueCliente.Properties.ReadOnly = True
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub

    Private Function BuscarTC() As Double
        Dim ds As New DataSet
        Dim Fecha As String
        Try
            If deFecha.EditValue <> Nothing Then
                deFecha.EditValue = IIf(deFecha.EditValue = Nothing, Now, deFecha.EditValue)
                Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                ds = objnFG.Consultas(String.Format("Select Case When ValorOficial Is Null Then 0 Else ValorOficial End From cTasaCambio Where Fecha = '{0}'", Fecha), "TasaCambio")
            Else
                Return 0
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        If IsDBNull(ds.Tables(0).Rows.Count) Then
            Return 0
        ElseIf ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item(0)
        Else
            Return 0
        End If
    End Function

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim ds As New DataSet
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Actualizar"
                    ActualizarAP()
                    ModuloAccesado = 8
                    CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
                    CargarAuxiliares()
                Case "FC Local"
                    Moneda = "C$"
                    CrearROC()
                Case "FD Local"
                    Moneda = "USD$"
                    LayoutControlItem18.Text = "Total Pago USD$"
                    LayoutControlItem19.Text = "Total Retenciones USD$"
                    LayoutControlItem20.Text = "Total ROC USD$"
                    CrearROC()
                Case "Borrar"
                    If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        deFecha.Focus()
                        Exit Sub
                    End If
                    If gvRegistros.GetFocusedRowCellValue("Contabilizado") Or gvRegistros.GetFocusedRowCellValue("Anulado") Then
                        MsgBox("No se puede Borrar el registro porque esta contabilizado", vbOKOnly, "Advertencia")
                        Exit Sub
                    Else
                        If MsgBox("¿Esta seguro que desea Borrar el ROC?", vbYesNo, "Empresa: " & IdEmpresa & " - " & RazonSocial) = vbYes Then
                            objnFG.EjecutarComando(String.Format("Declare   @IdPV INT,
                                                                            @MaxL INT

                                                                    Select @IdPV = IdPuntoVenta From caROC Where id_empresa = {0} And ROC = '{2}'
                                                                    Select @MaxL = Coalesce([Longitud ROC],0) From faPuntoVenta Where id_empresa = {0} And IdPuntoVenta = @IdPV
                                                
                                                                    Delete From caROCSoportes Where id_empresa = {0} And IdROC = {1} And ROC = '{2}';
                                                                    Delete From caROCDetalleFormaPago Where id_empresa = {0} And IdROC = {1} And ROC = '{2}';
                                                                    Delete From caROCRetencionesLocales Where id_empresa = {0} And IdROC = {1} And ROC = '{2}';
                                                                    Delete From caROC Where id_empresa = {0} And IdROC = {1} And ROC = '{2}' And IdCliente = {3};
                                                
                                                                    If @MaxL > 0 
                                                                    Begin
                                                                        Update faPuntoVenta
                                                                        Set
                                                                            [Ultimo ROC] = (Select Max(ROC)
                                                                                            From caROC Where id_empresa = {0}
                                                                                            And IdPuntoVenta = @IdPV)
                                                                        Where id_empresa = {0} And IdPuntoVenta = @IdPV
                                                                    End;
                                                                  /*Delete From caROCSoportes Where id_empresa = {0} And IdROC = {1} And ROC = '{2}';
                                                                  Delete From caROCDetalleFormaPago Where id_empresa = {0} And IdROC = {1} And ROC = '{2}';
                                                                  Delete From caROCRetencionesLocales Where id_empresa = {0} And IdROC = {1} And ROC = '{2}';
                                                                  Delete From caROC Where id_empresa = {0} And IdROC = {1} And ROC = '{2}' And IdCliente = {3};*/ ",
                                                                 IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdROC"),
                                                gvRegistros.GetFocusedRowCellValue("ROC"), gvRegistros.GetFocusedRowCellValue("IdCliente")))
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                            ActualizarAP()
                        Else
                            Exit Sub
                        End If
                    End If
                Case "Regresar"
                    Close()
                Case "Imprimir"
                    ImprimirROC(gvRegistros.GetFocusedRowCellValue("IdROC"))
                Case "Detalle de Pago"
                    Dim fDetalleGeneralFormadePagoxCaja As New xfcaROCVerDetallePagoGeneralxCaja

                    fDetalleGeneralFormadePagoxCaja.FechaInicial = deFi.EditValue
                    fDetalleGeneralFormadePagoxCaja.FechaFinal = deFf.EditValue
                    fDetalleGeneralFormadePagoxCaja.CargarCajas()

                    fDetalleGeneralFormadePagoxCaja.ShowDialog()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ImprimirROC(IdROC As Integer)
        Dim dl As New DataSet
        Dim Informe As New PlantillaROCDolares

        dl = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

        Dim fCF As New xfConfigurarROC 'xfConfigurarPlantillaFactura
        Dim Margenes As New Margins(0, 0, 0, 0)


        Informe = fCF.ConfigurarROC(Informe, IdEmpresa, 7)
        Informe.DataSource = Nothing
        Informe.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fImprimeROC({0},'2021/10/01','2021/10/31',{1})",
                                                            IdEmpresa,
                                                            IdROC), "ReporteROC")

        'If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
        '    Informe.xpLogo.Image = Nothing
        'Else
        '    Dim Img() As Byte = Nothing
        '    Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
        '    Try
        '        Dim ms As New MemoryStream(Img)
        '        Informe.xpLogo.Sizing = PictureSizeMode.Stretch
        '        Informe.xpLogo.Image = Image.FromStream(ms)
        '    Catch ex As Exception
        '        MsgBox(ex.Message)
        '    End Try
        'End If

        If gvRegistros.GetFocusedRowCellValue("Moneda") = "C$" Then
            Informe.lblMontoROC.TextFormatString = "{0:C$###,###,###,##0.00}"
            Informe.lblALMA.TextFormatString = "{0:C$###,###,###,##0.00}"
            Informe.lblMontoRetencion.TextFormatString = "{0:C$###,###,###,##0.00}"
            Informe.lblValorROC.TextFormatString = "{0:C$###,###,###,##0.00}"
            Informe.lblIR.TextFormatString = "{0:C$###,###,###,##0.00}"
        Else
            Informe.lblMontoROC.TextFormatString = "{0:U$###,###,###,##0.00}"
            Informe.lblALMA.TextFormatString = "{0:U$###,###,###,##0.00}"
            Informe.lblMontoRetencion.TextFormatString = "{0:U$###,###,###,##0.00}"
            Informe.lblValorROC.TextFormatString = "{0:U$###,###,###,##0.00}"
            Informe.lblIR.TextFormatString = "{0:U$###,###,###,##0.00}"
        End If

        If Informe.RowCount > 0 Then
            Dim Reporte As New xfReportes
            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
            Informe.Margins = Margenes
            Informe.CreateDocument()
            Reporte.WindowState = FormWindowState.Maximized
            Reporte.ShowDialog()
        Else
            MsgBox("No hay Plantilla para Imprimir Facturas, por favor verifique", vbOKOnly, "Información")
        End If
    End Sub

    Private Sub CrearROC()
        Habilitar(False)
        Limpiar()
        CargarAuxiliares()
        xtcPestañas.SelectedTabPageIndex = 1
        deFecha.EditValue = Now
        deFecha.Focus()
        tID.Text = ""
        Crear = True
        CargarDetalle(Val(tID.EditValue), tROC.EditValue)
        deFecha.Enabled = True
        deFecha.Properties.ReadOnly = False
        'ceME.Checked = False
        tROC.Properties.ReadOnly = False
        glueCliente.Properties.ReadOnly = False
        'ceME.Properties.ReadOnly = False
        glueCliente.Enabled = True
        tROC.Enabled = True
    End Sub

    Private Function ValidarConsecutivo(IdPV As Integer) As Boolean
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("DECLARE @MaxL INT

                                                SELECT @MaxL = COALESCE(fpv.[Longitud ROC],0)
                                                FROM faPuntoVenta AS fpv WHERE fpv.id_empresa = {0} 
                                                AND fpv.IdPuntoVenta = {1}

                                                IF @MaxL > 0
                                                BEGIN
	                                                IF EXISTS (	SELECT cr.ROC
				                                                FROM caROC AS cr
				                                                WHERE cr.id_empresa = {0} AND cr.ROC IN (	SELECT fpv.[Ultimo ROC]
														                                                    FROM faPuntoVenta AS fpv WHERE fpv.id_empresa = {0}
														                                                    AND fpv.IdPuntoVenta = {1}))
	                                                BEGIN
		                                                SELECT 1
	                                                END
	                                                ELSE
	                                                BEGIN
		                                                SELECT 0
	                                                END
                                                END
                                                ELSE
                                                BEGIN
	                                                SELECT 1
                                                END;", IdEmpresa, gluePV.EditValue), "ValidaROC")
            If ds.Tables(0).Rows(0).Item(0) Then
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Sub wuiBotonesAcciones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotonesAcciones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString
            Dim ds As New DataSet
            Dim dFP As New xfcaROCDFP

            Select Case tag
                Case "Guardar"
                    If ValidarConsecutivo(gluePV.EditValue) = False Then
                        MsgBox("El Consecutivo reflejado en el Punto de Venta no corresponde a " &
                                "ningún ROC grabado, esto puede suponer un salto, por favor verifique y " &
                                "actualice el punto de venta", vbExclamation, "Advertencia")
                        Exit Sub
                    End If
                    If ValidarNoROC() = False Then
                        Exit Sub
                    End If
                    If Validar() Then
                        objeROC.IdEmpresa = IdEmpresa
                        objeROC.IdROC = IIf(tID.Text = "", 0, Val(tID.EditValue))
                        objeROC.ROC = tROC.EditValue
                        objeROC.IdCliente = glueCliente.EditValue
                        objeROC.ClienteContado = teClienteContado.EditValue
                        objeROC.IdCaja = 0 'glueCaja.EditValue
                        objeROC.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                        objeROC.IdFormaPago = 0 'glueFormaPago.EditValue
                        objeROC.IdTipoPago = glueIdTipoROC.EditValue
                        objeROC.Descripcion = tDescripcion.Text
                        objeROC.Concepto = tDescripcion.Text
                        objeROC.TasaCambio = Val(tTC.EditValue)
                        objeROC.TasaCambioParalelo = Val(tTCP.EditValue)
                        If Moneda = "C$" Then
                            objeROC.MontoC = Val(teTROC.EditValue)
                            objeROC.MontoD = Val(teTROC.EditValue) / Val(tTCP.EditValue)
                        Else
                            objeROC.MontoC = Val(teTROC.EditValue) * Val(tTCP.EditValue)
                            objeROC.MontoD = Val(teTROC.EditValue)
                        End If
                        objeROC.Moneda = Moneda
                        objeROC.MonedaPago = Moneda 'IIf(ceME.Checked, "USD$", "C$")
                        objeROC.TipoROC = cbTROC.Text
                        objeROC.AplicadoBanco = False
                        objeROC.IdDocumento = ""
                        objeROC.IdPuntoVenta = gluePV.EditValue
                        objeROC.Anulado = False
                        objeROC.Contabilizado = False
                        objeROC.AsientoContable = ""
                        objeROC.IdCentroCosto = IIf(UtilizaCC, glueCC.EditValue, 0)
                        objeROC.Uc = Usuario
                        objnROC.spcaROC(objeROC, NoROCManual)
                        tID.EditValue = objeROC.IdROC
                        tROC.EditValue = objeROC.ROC

                        dFP.ROCLocal = True
                        dFP.teIdROC.EditValue = Val(tID.EditValue)
                        dFP.teROC.EditValue = tROC.EditValue
                        dFP.teIdCliente.EditValue = glueCliente.EditValue
                        dFP.tTCO.EditValue = Val(tTC.EditValue)
                        'dFP.tTCC.EditValue = Val(tTC.EditValue)
                        dFP.teNC.EditValue = glueCliente.GetSelectedDataRow("Razon Social")
                        dFP.vROCC = objeROC.MontoC
                        dFP.vROCD = objeROC.MontoD
                        dFP.MonedaPago = Moneda
                        dFP.IdPuntoVenta = gluePV.EditValue
                        dFP.ShowDialog()

                        If RegresaROC Then
                            Exit Sub
                        End If

                        If DFPexitosa = False Then
                            MsgBox("Se eliminó el ROC actual, vuelva a intentarlo más tarde", vbOKOnly, "Advertencia")
                            Habilitar(True)
                            Limpiar()
                            xtcPestañas.SelectedTabPageIndex = 0
                            CargarAP()
                            ActualizarAP()
                            ReiniciarVariablesCaja()
                            Exit Sub
                        End If

                        If MsgBox("¿Desea Imprimir el ROC Actual?", vbYesNo, "Elija la Opción") = vbYes Then
                            ImprimirROC(objeROC.IdROC)
                        End If

                        objnFG.EjecutarComando(String.Format("  DECLARE @IdAsiento VARCHAR(50)
                                                                EXECUTE spContabilizarROCLocales
                                                                          {0},
                                                                          {1},
                                                                          @IdAsiento OUTPUT,
                                                                          '{2}';",
                                                             IdEmpresa,
                                                             objeROC.IdROC,
                                                             Usuario))

                        MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)

                        Habilitar(True)
                        Limpiar()
                        xtcPestañas.SelectedTabPageIndex = 0
                        CargarAP()
                        ActualizarAP()
                        ReiniciarVariablesCaja()
                    End If
                Case "Retenciones"
                    If ValidarConsecutivo(gluePV.EditValue) = False Then
                        MsgBox("El Consecutivo reflejado en el Punto de Venta no corresponde a 
                                ningún ROC grabado, esto puede suponer un salto, por favor verifique y 
                                actualice el punto de venta", vbExclamation, "Advertencia")
                        Exit Sub
                    End If
                    Dim ROCRet As New xfcaSelectFacturasPagarRetLocal
                    Try
                        If ValidarNoROC() = False Then
                            Exit Sub
                        End If
                        If MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                            deFecha.Focus()
                            Exit Sub
                        End If
                        If Val(tID.EditValue) <> 0 Then
                            NoROC = tROC.EditValue
                            'IdCaja = glueCaja.EditValue
                            'IdFormaPago = glueFormaPago.EditValue
                            TipoROC = cbTROC.SelectedText
                            IdCliente = glueCliente.EditValue
                            IdROC = Val(tID.EditValue)
                            FechaROC = String.Format(deFecha.EditValue, "yyyy/MM/dd")
                            TasaCambioParalelo = Val(tTCP.EditValue)

                            ROCRet.MonedaROC = Moneda
                            ROCRet.ShowDialog(Me)
                            tID.Text = IdROC
                            tROC.Properties.ReadOnly = True
                            'ceME.Properties.ReadOnly = True

                            ds = objnFG.Consultas(String.Format("Select Fecha,[Monto C$],[Tasa Cambio Paralelo],[Retenciones C$],[ROC C$],[Moneda Pago] From caROC Where id_empresa = {0} And IdROC = {1} And ROC = '{2}'", IdEmpresa, IdROC, NoROC), "ROC")
                            If ds.Tables(0).Rows.Count > 0 Then
                                deFecha.EditValue = String.Format(ds.Tables(0).Rows(0).Item(0), "yyyy/MM/dd")
                                tMC.EditValue = ds.Tables(0).Rows(0).Item(1)
                                tTCP.EditValue = ds.Tables(0).Rows(0).Item(2)
                                teRetROC.EditValue = ds.Tables(0).Rows(0).Item(3)
                                teTROC.EditValue = ds.Tables(0).Rows(0).Item(4)
                                'ceME.Checked = IIf(ds.Tables(0).Rows(0).Item(5) = "USD$", True, False)
                            Else
                                MsgBox("No hay valores registrados para este Documento, por favor verifique", vbOKOnly, "Advertencia")
                                Exit Sub
                            End If

                            deFecha.Properties.ReadOnly = True
                            ROCRet.Dispose()
                            CargarDetalle(Val(tID.EditValue), NoROC)
                            xtcPDetalle.SelectedTabPageIndex = 1
                        Else
                            MsgBox("No se puede grabar Retenciones sin antes haber grabado el ROC", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Soportes"
                    If ValidarConsecutivo(gluePV.EditValue) = False Then
                        MsgBox("El Consecutivo reflejado en el Punto de Venta no corresponde a 
                                ningún ROC grabado, esto puede suponer un salto, por favor verifique y 
                                actualice el punto de venta", vbExclamation, "Advertencia")
                        Exit Sub
                    End If
                    Dim ROCS As New xfROCSoportes
                    Try
                        If Val(tID.EditValue) <> 0 Then
                            ds = objnFG.Consultas(String.Format("Select * From faFacturasPagos 
                                                                 Where id_empresa = {0} And 
                                                                 ROC = '{1}' And
                                                                 IdROC = {2};",
                                                                IdEmpresa,
                                                                tROC.EditValue,
                                                                Val(tID.EditValue)), "ValidarFacturas")

                            If ds.Tables(0).Rows.Count > 0 Then
                                ROCS.tIdROC.EditValue = tID.EditValue
                                ROCS.teROC.EditValue = tROC.EditValue
                                ROCS.ShowDialog()

                                ds = objnFG.Consultas(String.Format("Select Fecha,[Monto C$],[Tasa Cambio Paralelo],[Retenciones C$],[ROC C$] From caROC Where id_empresa = {0} And IdROC = {1} And ROC = '{2}'", IdEmpresa, Val(tID.EditValue), tROC.EditValue), "ROC")

                                If ds.Tables(0).Rows.Count > 0 Then
                                    deFecha.EditValue = String.Format(ds.Tables(0).Rows(0).Item(0), "yyyy/MM/dd")
                                    tMC.EditValue = ds.Tables(0).Rows(0).Item(1)
                                    tTCP.EditValue = ds.Tables(0).Rows(0).Item(2)
                                    teRetROC.EditValue = ds.Tables(0).Rows(0).Item(3)
                                    teTROC.EditValue = ds.Tables(0).Rows(0).Item(4)
                                Else
                                    MsgBox("No hay valores registrados para este Documento, por favor verifique", vbOKOnly, "Advertencia")
                                    Exit Sub
                                End If

                                CargarDetalle(Val(tID.EditValue), tROC.EditValue)
                                xtcPDetalle.SelectedTabPageIndex = 2
                            Else
                                MsgBox("No hay registros de Facturas Pagadas con este ROC, por favor verifique", vbOKOnly, "Advertencia")
                                Exit Sub
                            End If
                        Else
                            MsgBox("No se puede grabar Retenciones sin antes haber grabado el pago de las Facturas", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Regresar"
                    Habilitar(True)
                    Limpiar()
                    xtcPestañas.SelectedTabPageIndex = 0
                    CargarAP()
                    ActualizarAP()
                    ReiniciarVariablesCaja()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub imprimir(idFactura As Integer)
        Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
        Dim reporteConfigurado As New xfConfiguraReporteCk
        Dim ds As New DataSet
        Try
            ds = objnFG.Consultas(String.Format("Select idReporte From bcReporte Where id_empresa = {0} and archivo = 'xrFacturaDetalle' ", IdEmpresa), "Logo")

            If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                MsgBox("La empresa no tiene un registro de factura asignado")
            Else
                Dim idReporte
                idReporte = ds.Tables(0).Rows(0).Item(0)

                Dim informe As New xrFacturaDetalle()

                informe = reporteConfigurado.configuraReporte(informe, IdEmpresa, idReporte)
                informe.DataSource = Nothing
                If gvRegistros.GetFocusedRowCellValue("Moneda") = "Cordobas" Then
                    informe.unitPrice.TextFormatString = "{0:C$0.00}"
                    informe.lineTotal.TextFormatString = "{0:C$0.00}"
                    informe.total.TextFormatString = "{0:C$0.00}"

                    informe.DataSource = objnFG.Consultas(String.Format("
                            select em.ruc,
	                        fac.NoFactura, 	
	                        cli.direccion,
	                        cli.telefono,
	                        fac.Credito,
	                        fac.[Dias Credito] as diaCredito,
	                        fac.Fecha,
	                        cli.[Razon Social] as cliente,
                            cli.[Direccion],
	                        q1.Cantidad,
	                        cce.Descripcion,
	                        q1.[Precio Unitario] + coalesce(q1.[IVA], 0) as precioUnitario,
	                        q1.[Total Factura] as totalProducto,
	                        SUM(q1.[Total Factura]) total
                        from faFacturasDetalle AS Q1 
                        INNER JOIN faFacturas fac
	                        on fac.IdFactura = q1.IdFactura and fac.id_empresa = {1}
                        INNER JOIN ciCatalogoEP AS cce 
	                        ON Q1.IdEquipoProducto = cce.IdEquipoProducto AND cce.id_empresa = {1}
                        INNER JOIN mseEmpresas em
	                        on em.id_empresa = fac.id_empresa
                        INNER JOIN faClientes cli
	                        on cli.IdCliente = fac.IdCliente and cli.id_empresa = fac.id_empresa
                        Where Q1.IdFactura = {0} AND Q1.id_empresa = {1}
                        group by em.ruc,
	                        cli.direccion,
	                        cli.telefono,
	                        fac.Credito,
	                        cli.[Razon Social],
                            cli.[Direccion],
	                        fac.[Dias Credito],
	                        fac.Fecha,
	                        q1.Cantidad,
	                        cce.Descripcion,
	                        q1.[Precio Unitario],
                            q1.[IVA],
	                        q1.[Total Factura],
	                        fac.NoFactura", idFactura, IdEmpresa), "fac")
                Else
                    informe.unitPrice.TextFormatString = "{0:$0.00}"
                    informe.lineTotal.TextFormatString = "{0:$0.00}"
                    informe.total.TextFormatString = "{0:$0.00}"

                    informe.DataSource = objnFG.Consultas(String.Format("
                            select em.ruc,
	                        fac.NoFactura, 	
	                        cli.direccion,
	                        cli.telefono,
	                        fac.Credito,
	                        fac.[Dias Credito] as diaCredito,
	                        fac.Fecha,
	                        cli.[Razon Social] as cliente,
                            cli.[Direccion],
	                        q1.Cantidad,
	                        cce.Descripcion,
	                        q1.[Precio Unitario USD] + coalesce(q1.[IVA USD], 0) as precioUnitario,
	                        q1.[Total Factura USD] as totalProducto,
	                        SUM(q1.[Total Factura USD]) total
                        from faFacturasDetalle AS Q1 
                        INNER JOIN faFacturas fac
	                        on fac.IdFactura = q1.IdFactura and fac.id_empresa = {1}
                        INNER JOIN ciCatalogoEP AS cce 
	                        ON Q1.IdEquipoProducto = cce.IdEquipoProducto AND cce.id_empresa = {1}
                        INNER JOIN mseEmpresas em
	                        on em.id_empresa = fac.id_empresa
                        INNER JOIN faClientes cli
	                        on cli.IdCliente = fac.IdCliente and cli.id_empresa = fac.id_empresa
                        Where Q1.IdFactura = {0} AND Q1.id_empresa = {1}
                        group by em.ruc,
	                        cli.direccion,
	                        cli.telefono,
	                        fac.Credito,
	                        cli.[Razon Social],
                            cli.[Direccion],
	                        fac.[Dias Credito],
	                        fac.Fecha,
	                        q1.Cantidad,
	                        cce.Descripcion,
	                        q1.[Precio Unitario USD],
                            q1.[IVA USD],
	                        q1.[Total Factura USD],
	                        fac.NoFactura", idFactura, IdEmpresa), "fac")
                End If
                If informe.RowCount > 0 Then
                    Dim Reporte As New xfReportes
                    Reporte.PrintControl1.PrintingSystem = informe.PrintingSystem
                    informe.CreateDocument()
                    Reporte.WindowState = FormWindowState.Maximized
                    DialogodeEspera.Close()
                    Reporte.ShowDialog()
                Else
                    DialogodeEspera.Close()
                    MsgBox("No hay datos que imprimir", vbOKOnly, "Advertencia")
                End If
            End If
            DialogodeEspera.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
            DialogodeEspera.Close()
        End Try
    End Sub

    'Private Sub ceME_CheckedChanged(sender As Object, e As EventArgs)
    '    If ceME.Checked Then
    '        MonedaPago = True
    '    Else
    '        MonedaPago = False
    '    End If
    'End Sub

    Private Sub deFecha_EditValueChanged(sender As Object, e As EventArgs) Handles deFecha.EditValueChanged
        tTC.EditValue = BuscarTC()
        tTCP.EditValue = Val(tTC.EditValue)
    End Sub

    Private Sub glueCliente_EditValueChanged(sender As Object, e As EventArgs) Handles glueCliente.EditValueChanged
        Try
            If glueCliente.EditValue Is Nothing Then
                Exit Sub
            Else
                If glueCliente.EditValue = -1 Then
                    Exit Sub
                Else
                    CargarAuxiliares()
                    If glueCliente.GetSelectedDataRow("Razon Social") = "CLIENTE CONTADO" Or
                        glueCliente.GetSelectedDataRow("Razon Social") = "CLIENTES DE CONTADO" Or
                        glueCliente.GetSelectedDataRow("Razon Social") = "CLIENTES CONTADO" Then
                        teClienteContado.Properties.ReadOnly = False
                        teClienteContado.Enabled = True
                        teClienteContado.Text = glueCliente.GetSelectedDataRow("Razon Social")
                    Else
                        teClienteContado.Properties.ReadOnly = True
                        teClienteContado.Enabled = False
                        teClienteContado.Text = glueCliente.GetSelectedDataRow("Razon Social")
                    End If
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub tMC_EditValueChanged(sender As Object, e As EventArgs) Handles tMC.EditValueChanged
        teTROC.EditValue = Val(tMC.EditValue) - Val(teRetROC.EditValue)
    End Sub

    Private Sub teRetROC_EditValueChanged(sender As Object, e As EventArgs) Handles teRetROC.EditValueChanged
        teTROC.EditValue = Val(tMC.EditValue) - Val(teRetROC.EditValue)
    End Sub

    Private Sub glueCaja_Popup(sender As Object, e As EventArgs)
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCliente_Popup(sender As Object, e As EventArgs) Handles glueCliente.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueFormaPago_Popup(sender As Object, e As EventArgs)
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueIdTipoROC_Popup(sender As Object, e As EventArgs) Handles glueIdTipoROC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub RepositoryItemGridLookUpEdit2_Popup(sender As Object, e As EventArgs) Handles RepositoryItemGridLookUpEdit2.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub riglueCC_Popup(sender As Object, e As EventArgs) Handles riglueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub cbTROC_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbTROC.SelectedIndexChanged
        If cbTROC.Text = "ROC x Anticipo" Then
            glueIdTipoROC.Properties.ReadOnly = True
            glueIdTipoROC.EditValue = 18
        Else
            glueIdTipoROC.Properties.ReadOnly = False
        End If
    End Sub

    Private Sub tROC_LostFocus(sender As Object, e As EventArgs) Handles tROC.LostFocus
        'Dim ds As New DataSet

        'ds = objnFG.Consultas(String.Format("
        '                                    IF NOT EXISTS(Select ROC From caROC Where id_empresa = {0} And ROC = '{1}')
        '                                    BEGIN
        '                                        SELECT 1
        '                                    END
        '                                    ELSE
        '                                    BEGIN
        '                                        SELECT 0
        '                                    END
        '                                ", IdEmpresa, tROC.Text), "ValidaROC")
        'If ds.Tables(0).Rows(0).Item(0) = 1 Then
        '    Exit Sub
        'Else
        '    MsgBox("El ROC que intenta Ingresar ya esta registrado en el sistema, por favor verifique", vbOKOnly, "Advertencia")

        '    'tROC.Select()
        'End If
    End Sub

    Private Sub ceME_CheckedChanged(sender As Object, e As EventArgs) Handles ceME.CheckedChanged
        If ceME.Checked Then
            Moneda = "USD$"
            LayoutControlItem18.Text = "Total Pago USD$"
            LayoutControlItem19.Text = "Total Retenciones USD$"
            LayoutControlItem20.Text = "Total ROC USD$"
        Else
            Moneda = "C$"
            LayoutControlItem18.Text = "Total Pago C$"
            LayoutControlItem19.Text = "Total Retenciones C$"
            LayoutControlItem20.Text = "Total ROC C$"
        End If
    End Sub

    Private Sub tROC_EditValueChanged(sender As Object, e As EventArgs) Handles tROC.EditValueChanged
        If tROC.EditValue = vbNullString Or tROC.EditValue = String.Empty Then
            NoROCManual = False
        Else
            NoROCManual = True
        End If
    End Sub

    Private Sub tROC_Validating(sender As Object, e As CancelEventArgs) Handles tROC.Validating
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("
                                            IF NOT EXISTS(Select ROC From caROC Where id_empresa = {0} And ROC = '{1}')
                                            BEGIN
                                                SELECT 1
                                            END
                                            ELSE
                                            BEGIN
                                                SELECT 0
                                            END
                                        ", IdEmpresa, tROC.Text), "ValidaROC")
        If ds.Tables(0).Rows(0).Item(0) = 0 Then
            '    Exit Sub
            'Else
            MsgBox("El ROC que intenta Ingresar ya esta registrado en el sistema, por favor verifique", vbOKOnly, "Advertencia")
            tROC.Select()
        End If
    End Sub

    Private Function ValidarNoROC() As Boolean
        Dim dt As New DataSet

        dt = objnFG.Consultas(String.Format("Select Coalesce([Ultimo ROC],'')
                                             From faPuntoVenta Where id_empresa = {0} And IdPuntoVenta = {1}",
                                            IdEmpresa,
                                            gluePV.EditValue), "ValidaPV")

        If dt.Tables(0).Rows(0).Item(0) = "" And (tROC.EditValue = "" Or tROC.EditValue = vbNullString) Then
            MsgBox("Este Punto de Venta no admite el No de ROC vacío, por favor verifique", vbOKOnly, "Advertencia")
            Return False
        ElseIf dt.Tables(0).Rows(0).Item(0) <> "" And tROC.EditValue <> "" Then
            MsgBox("Este Punto de Venta no admite digitar el No de ROC, por favor verifique", vbOKOnly, "Advertencia")
            Return False
        Else
            Return True
        End If
    End Function

    Private Sub glueCC_Popup(sender As Object, e As EventArgs) Handles glueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class