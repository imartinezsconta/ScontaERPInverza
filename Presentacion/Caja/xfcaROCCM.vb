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

Public Class xfcaROCCM
    Public Transaccion As Boolean
    Dim objnFG As New nFuncionesGenerales
    Dim objeROC As New ecaROCConversionMoneda
    Dim objnROC As New ncaROCConversionMoneda
    Dim Crear As Boolean = False
    Dim MontoOrigenCordobas As Double = 0.0000
    Dim MontoOrigenDolares As Double = 0.0000

    Private Sub CargarAP()
        ModuloAccesado = 8
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcMaestro.Enabled = Not Opc
        wuiBotonesAcciones.Enabled = Not Opc
        wuiBotones.Buttons(0).Properties.Enabled = Opc
        wuiBotones.Buttons(1).Properties.Enabled = Opc
        wuiBotones.Buttons(2).Properties.Enabled = Opc
        wuiBotones.Buttons(3).Properties.Enabled = Opc
        wuiBotones.Buttons(4).Properties.Enabled = Opc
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
                                                        Select  Q1.IdConversion,
                                                                Q1.IdROC,
                                                                Q1.ROC,
                                                                Q1.IdCajaOrigen,
                                                                Q3.Usuario As [Usuario Caja Origen],
                                                                Q1.IdCajaDestino,
                                                                Q4.Usuario As [Usuario Caja Destino],
                                                                Q1.IdCliente,
                                                                CASE WHEN Q2.[Razon Social] = 'CLIENTE CONTADO' OR 
                                                                          Q2.[Razon Social] = 'CLIENTE DE CONTADO' 
                                                                    THEN
                                                                         Q2.[Razon Social]
                                                                    ELSE
                                                                         Q2.[Razon Social]
                                                                END AS [Razon Social],
                                                                Q1.[Moneda Origen],
                                                                Q1.[Moneda Destino],
                                                                Q1.Fecha,
                                                                Q1.Concepto,
                                                                Q1.Concepto,
                                                                Q1.[TCOficial],
                                                                Q1.[TCParalelo],
                                                                Q1.[Monto Origen C$],
                                                                Q1.[Monto Destino C$],
                                                                Q1.[Monto Origen USD$],
                                                                Q1.[Monto Destino USD$],
                                                                Q1.Aplicada,
                                                                Q1.Contabilizada,
                                                                Q1.[IdAsientoContable],
                                                                Q1.IdArqueo,
                                                                Q1.Arqueado,
                                                                Q1.uc,
                                                                Q1.um,
                                                                Q1.fc,
                                                                Q1.fm 
                                                        From caROCConversionMoneda As Q1 
                                                        Inner Join faClientes As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdCliente = Q2.IdCliente 
                                                        Inner Join caCajas As Q3 On Q1.id_empresa = Q3.id_empresa And Q1.[IdCajaOrigen] = Q3.[Id Caja] 
                                                        Inner Join caCajas As Q4 On Q1.id_empresa = Q4.id_empresa And Q1.[IdCajaDestino] = Q4.[Id Caja]
                                                        Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And
                                                        Q1.id_empresa = {2} Order By Q1.Fecha", Fi, Ff, IdEmpresa), "ROCCM")
            If dsm.Tables("ROCCM").Rows.Count > 0 Then
                gcRegistros.DataSource = dsm.Tables("ROCCM")

                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("Monto Origen C$").Summary.Add(Data.SummaryItemType.Sum, "Monto Origen C$", "{0:n2}")
                gvRegistros.Columns.Item("Monto Destino C$").Summary.Add(Data.SummaryItemType.Sum, "Monto Destino C$", "{0:n2}")
                gvRegistros.Columns.Item("Monto Origen USD$").Summary.Add(Data.SummaryItemType.Sum, "Monto Origen USD$", "{0:n2}")
                gvRegistros.Columns.Item("Monto Destino USD$").Summary.Add(Data.SummaryItemType.Sum, "Monto Destino USD$", "{0:n2}")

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
                                                        Q1.[RUC-Cedula], 
                                                        Q1.[Razon Social], 
                                                        Q1.IdDescuento, 
                                                        Q1.Celular, 
                                                        Q1.IdNivelAcademico,
                                                        Q3.Descripcion As [Nivel Academico],
                                                        Q3.[CC Cuentas por Cobrar] As [Cuenta x Cobrar], 
                                                        Q2.Descripcion, 
                                                        Q1.IdGrado,
                                                        Q4.Descripcion As Grado
                                                From faClientes As Q1 
                                                Inner Join faGrado As Q4 On 
                                                    Q1.id_empresa = Q4.id_empresa And 
                                                    Q1.IdGrado = Q4.IdGrado
                                                Inner Join faNivelAcademico As Q3 On 
                                                    Q1.id_empresa = Q3.id_empresa And 
                                                    Q1.IdNivelAcademico = Q3.IdNivelAcademico
                                                Inner Join cCatalogoContable As Q2 On 
                                                    Q3.id_empresa = Q2.id_empresa And 
                                                    Q3.[CC Cuentas por Cobrar] = Q2.Cuenta 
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
                                                From caCajas As Q1 Inner Join cCatalogoContable As Q2 On Q1.id_empresa = Q2.id_empresa And
                                                Q1.[Cuenta Contable] = Q2.Cuenta Inner Join faPuntoVenta As Q3 On Q1.id_empresa = Q3.id_empresa And Q1.IdPuntoVenta = Q3.IdPuntoVenta
                                                Where Q1.id_empresa = {0} And Q1.Cerrada = 0", IdEmpresa), "Cajas")
            gluevCajaOrigen.Columns.Clear()
            glueCajaOrigen.Properties.DataSource = ds.Tables(0)
            glueCajaOrigen.Properties.ValueMember = "Id Caja"
            glueCajaOrigen.Properties.DisplayMember = "Usuario"
            gluevCajaOrigen.OptionsView.ColumnAutoWidth = False
            gluevCajaOrigen.BestFitColumns()
            glueCajaOrigen.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select Q1.IdROC,
                                                        Q1.ROC,
                                                        Q1.IdCliente,
                                                        CASE WHEN Q2.[Razon Social] = 'CLIENTE CONTADO' OR 
                                                                    Q2.[Razon Social] = 'CLIENTE DE CONTADO' 
                                                            THEN
                                                                    Q1.[Cliente Contado]
                                                            ELSE
                                                                    Q2.[Razon Social]
                                                        END AS [Cliente Contado],
                                                        --Q1.[Id Caja],
                                                        --Q3.Usuario As [Usuario Caja Origen],
                                                        Q1.Fecha,
                                                        Q1.Moneda,
                                                        Q1.IdFormaPago,
                                                        Q1.Concepto,
                                                        Q1.[Tasa Cambio],
                                                        Q1.[Tasa Cambio Paralelo],
                                                        Case When Q1.Moneda = 'USD$'
                                                            Then
                                                                (Q1.[ROC USD$] - (Select Coalesce(Sum([Monto Destino USD$]),0)
                                                                                  From caROCConversionMoneda Where id_empresa = Q1.id_empresa
                                                                                  And IdROC = Q1.IdROC And ROC = Q1.ROC And IdCliente = Q1.IdCliente
                                                                                  And Aplicada = 0 And Arqueado = 0)
                                                                )
                                                            Else
                                                                0
                                                        End As [ROC USD$],
                                                        Case When Q1.Moneda = 'C$'
                                                            Then
                                                                (Q1.[ROC C$] - (Select Coalesce(Sum([Monto Destino C$]),0)
                                                                                  From caROCConversionMoneda Where id_empresa = Q1.id_empresa
                                                                                  And IdROC = Q1.IdROC And ROC = Q1.ROC And IdCliente = Q1.IdCliente
                                                                                  And Aplicada = 0 And Arqueado = 0)
                                                                )
                                                            Else
                                                                0
                                                        End As [ROC C$],
                                                        Q1.Contabilizado,
                                                        Q1.[Asiento Contable],
                                                        Q1.uc,
                                                        Q1.um,
                                                        Q1.fc,
                                                        Q1.fm
                                                 From caROC As Q1
                                                 Inner Join faClientes As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdCliente = Q2.IdCliente 
                                                 --Inner Join caCajas As Q3 On Q1.id_empresa = Q3.id_empresa And Q1.[Id Caja] = Q3.[Id Caja] 
                                                 Where Q1.id_empresa = {0} And (Q1.Arqueado = 0 Or Q1.Arqueado Is NULL) And Q1.Anulado = 0", IdEmpresa), "ROC")
            gluevROCO.Columns.Clear()
            glueROCO.Properties.DataSource = ds.Tables(0)
            glueROCO.Properties.ValueMember = "IdROC"
            glueROCO.Properties.DisplayMember = "Concepto"
            gluevROCO.OptionsView.ColumnAutoWidth = False
            gluevROCO.BestFitColumns()
            glueROCO.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        Try
            If glueCajaDestino.EditValue = -1 Then
                MsgBox("Debe seleccionar la Caja para poder continuar", vbOKOnly, "Advertencia")
                Validar = False
                glueCajaDestino.Focus()
            ElseIf glueCliente.EditValue = -1 Then
                MsgBox("Debe seleccionar el Cliente para poder continuar", vbOKOnly, "Advertencia")
                Validar = False
                glueCliente.Focus()
            ElseIf glueCajaOrigen.EditValue = -1 Then
                MsgBox("Debe seleccionar la Caja asociada al ROC para poder continuar", vbOKOnly, "Advertencia")
                Validar = False
                glueCajaOrigen.Focus()
            ElseIf cbeMonedaDestino.Text = "" Or cbeMonedaDestino.Text = vbNullString Then
                MsgBox("Debe seleccionar el Tipo de ROC que se esta grabando", vbOKOnly, "Advertencia")
                Validar = False
                cbeMonedaDestino.Focus()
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
            ElseIf tROC.EditValue = "" Or tROC.EditValue = vbNullString Then
                MsgBox("Debe de Ingresar el # de ROC de esta Transacción para Continuar", vbOKOnly, "Advertencia")
                Validar = False
                tROC.Focus()
            ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                Validar = False
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                deFecha.Focus()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function

    Private Function ValidacionPrevia() As Boolean
        ValidacionPrevia = True
        Try
            If glueCajaDestino.EditValue = -1 Then
                MsgBox("Debe seleccionar la Forma de Pago para poder continuar", vbOKOnly, "Advertencia")
                ValidacionPrevia = False
                glueCajaDestino.Focus()
            ElseIf glueCliente.EditValue = -1 Then
                MsgBox("Debe seleccionar el Cliente para poder continuar", vbOKOnly, "Advertencia")
                ValidacionPrevia = False
                glueCliente.Focus()
            ElseIf glueCajaOrigen.EditValue = -1 Then
                MsgBox("Debe seleccionar la Caja asociada al ROC para poder continuar", vbOKOnly, "Advertencia")
                ValidacionPrevia = False
                glueCajaOrigen.Focus()
            ElseIf cbeMonedaDestino.Text = "" Or cbeMonedaDestino.Text = vbNullString Then
                MsgBox("Debe seleccionar el Tipo de ROC que se esta grabando", vbOKOnly, "Advertencia")
                ValidacionPrevia = False
                cbeMonedaDestino.Focus()
            ElseIf tROC.EditValue = "" Or tROC.EditValue = vbNullString Then
                MsgBox("Debe de Ingresar el # de ROC de esta Transacción para Continuar", vbOKOnly, "Advertencia")
                ValidacionPrevia = False
                tROC.Focus()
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
            glueROCO.EditValue = -1
            tID.Text = String.Empty
            tROC.EditValue = ""
            deFecha.EditValue = Now
            glueCajaOrigen.EditValue = -1
            glueCajaDestino.EditValue = -1
            cbeMonedaOrigen.Text = ""
            cbeMonedaDestino.Text = ""
            glueCliente.EditValue = -1
            tDescripcion.Text = String.Empty
            tTC.EditValue = "0.0000"
            tTCP.EditValue = "0.0000"
            tMC.EditValue = 0.00
            teTROC.EditValue = 0.00
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfcaROCCM_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarAP()
        Habilitar(True)
        ActualizarAP()
        CargarAuxiliares()

        With Me.glueCajaDestino.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueCajaOrigen.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueCliente.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueROCO.Properties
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
            If gvRegistros.GetFocusedRowCellValue("Aplicado") = True Or gvRegistros.GetFocusedRowCellValue("Contabilizado") = True Then
                MsgBox("Este registro de Conversión de Moneda no puede ser modificado porque puede estar Contabilizado o Aplicado")
                Exit Sub
            End If
            Habilitar(False)
            Limpiar()
            CargarAuxiliares()
            xtcPestañas.SelectedTabPageIndex = 1
            deFecha.Focus()
            Crear = False

            Moneda = gvRegistros.GetFocusedRowCellValue("Moneda")

            glueROCO.EditValue = gvRegistros.GetFocusedRowCellValue("IdROC")
            tID.Text = gvRegistros.GetFocusedRowCellValue("IdROC")
            tROC.EditValue = gvRegistros.GetFocusedRowCellValue("ROC")
            deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
            glueCajaOrigen.EditValue = gvRegistros.GetFocusedRowCellValue("IdCajaOrigen")
            glueCajaDestino.EditValue = gvRegistros.GetFocusedRowCellValue("IdCajaDestino")
            cbeMonedaOrigen.EditValue = gvRegistros.GetFocusedRowCellValue("Moneda Origen")
            cbeMonedaDestino.EditValue = gvRegistros.GetFocusedRowCellValue("Moneda Destino")
            glueCliente.EditValue = gvRegistros.GetFocusedRowCellValue("IdCliente")
            tDescripcion.Text = gvRegistros.GetFocusedRowCellValue("Concepto")
            tTC.EditValue = gvRegistros.GetFocusedRowCellValue("TCOficial")
            tTCP.EditValue = gvRegistros.GetFocusedRowCellValue("TCParalelo")
            If Moneda = "USD$" Then
                LayoutControlItem18.Text = "Monto ROC Origen USD$"
                LayoutControlItem20.Text = "Monto ROC Destino C$"
                tMC.EditValue = gvRegistros.GetFocusedRowCellValue("Monto Origen USD$")
                teTROC.EditValue = gvRegistros.GetFocusedRowCellValue("Monto Destino USD$")
            Else
                LayoutControlItem18.Text = "Monto ROC Origen C$"
                LayoutControlItem20.Text = "Monto ROC Destino USD$"
                tMC.EditValue = gvRegistros.GetFocusedRowCellValue("Monto Origen C$")
                teTROC.EditValue = gvRegistros.GetFocusedRowCellValue("Monto Destino C$")
            End If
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
                Case "Conversion de Moneda"
                    CrearROC()
                Case "Borrar"
                    If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        deFecha.Focus()
                        Exit Sub
                    End If
                    If gvRegistros.GetFocusedRowCellValue("Contabilizada") Or gvRegistros.GetFocusedRowCellValue("Anulado") Then
                        MsgBox("No se puede Borrar el registro porque esta contabilizado", vbOKOnly, "Advertencia")
                        Exit Sub
                    Else
                        If MsgBox("¿Esta seguro que desea Borrar el registro de conversión de moneda?", vbYesNo, "Empresa: " & IdEmpresa & " - " & RazonSocial) = vbYes Then
                            objnFG.EjecutarComando(String.Format("Delete From caROCConversionMoneda Where id_empresa = {0} And 
                                                                  IdConversion = {1} And IdROC = {2} And ROC = '{3}';",
                                                                 IdEmpresa,
                                                                 gvRegistros.GetFocusedRowCellValue("IdConversion"),
                                                                 gvRegistros.GetFocusedRowCellValue("IdROC"),
                                                                 gvRegistros.GetFocusedRowCellValue("ROC")))
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                            ActualizarAP()
                        Else
                            Exit Sub
                        End If
                    End If
                Case "Regresar"
                    Close()
                Case "Imprimir"
                    ds = objnFG.Consultas(String.Format("Select Q1.IdArchivoPlantilla,
                                                                Q2.Voucher 
                                                        From faTipoFactura As Q1
                                                        Inner Join faReporteFactura As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdArchivoPlantilla = Q2.IdArchivo
                                                        Where Q1.id_empresa = {0} And Q1.IdTipoFactura = '{1}'",
                                                          IdEmpresa, gvRegistros.GetFocusedRowCellValue("Tipo Factura")), "Plantilla")
                    Dim dl As New DataSet
                    Dim Informe As New PlantillaFactura
                    Dim InformeV As New PlantillaFacturaVoucher

                    dl = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

                    Dim fCF As New xfConfigurarPlantillaFactura
                    Dim Margenes As New Margins(0, 0, 0, 0)

                    If ds.Tables(0).Rows.Count > 0 Then

                        If ds.Tables(0).Rows(0).Item(1) = False Then
                            Informe = fCF.ConfigurarFactura(Informe, IdEmpresa, ds.Tables(0).Rows(0).Item(0))
                            Informe.DataSource = Nothing
                            Informe.DataSource = objnFG.Consultas(String.Format("Select * From dbo.[fImprimirFacturas]({0},{1})", IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdFactura")), "ReporteFactura")

                            If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                                Informe.xpLogo.Image = Nothing
                            Else
                                Dim Img() As Byte = Nothing
                                Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
                                Try
                                    Dim ms As New MemoryStream(Img)
                                    Informe.xpLogo.Sizing = PictureSizeMode.Stretch
                                    Informe.xpLogo.Image = Image.FromStream(ms)
                                Catch ex As Exception
                                    MsgBox(ex.Message)
                                End Try
                            End If

                            If gvRegistros.GetFocusedRowCellValue("Moneda") = "Cordobas" Then
                                Informe.lblSubTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblPrecioUnitario.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblSubTotalFacturaDos.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblTotalExcento.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblIVA.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblDescuentoFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblSubTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblSumTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                Informe.lblTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                            Else
                                Informe.lblSubTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblPrecioUnitario.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblSubTotalFacturaDos.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblTotalExcento.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblIVA.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblDescuentoFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblSubTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblSumTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                Informe.lblTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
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
                        Else
                            InformeV = fCF.ConfigurarFactura(InformeV, IdEmpresa, ds.Tables(0).Rows(0).Item(0))
                            InformeV.DataSource = Nothing
                            InformeV.DataSource = objnFG.Consultas(String.Format("Select * From dbo.[fImprimirFacturas]({0},{1})", IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdFactura")), "ReporteFactura")

                            If IsDBNull(dl.Tables(0).Rows(0).Item(0)) Then
                                InformeV.xpLogo.Image = Nothing
                            Else
                                Dim Img() As Byte = Nothing
                                Img = CType(dl.Tables(0).Rows(0).Item(0), Byte())
                                Try
                                    Dim ms As New MemoryStream(Img)
                                    InformeV.xpLogo.Sizing = PictureSizeMode.Stretch
                                    InformeV.xpLogo.Image = Image.FromStream(ms)
                                Catch ex As Exception
                                    MsgBox(ex.Message)
                                End Try
                            End If

                            If gvRegistros.GetFocusedRowCellValue("Moneda") = "Cordobas" Then
                                InformeV.lblSubTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeV.lblPrecioUnitario.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeV.lblSubTotalFacturaDos.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeV.lblTotalExcento.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeV.lblIVA.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeV.lblDescuentoFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeV.lblSubTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeV.lblSumTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                                InformeV.lblTotalFactura.TextFormatString = "{0:C$###,###,###,##0.00}"
                            Else
                                InformeV.lblSubTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeV.lblPrecioUnitario.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeV.lblSubTotalFacturaDos.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeV.lblTotalExcento.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeV.lblIVA.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeV.lblDescuentoFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeV.lblSubTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeV.lblSumTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                                InformeV.lblTotalFactura.TextFormatString = "{0:U$###,###,###,##0.00}"
                            End If

                            If InformeV.RowCount > 0 Then
                                Dim Reporte As New xfReportes
                                Reporte.PrintControl1.PrintingSystem = InformeV.PrintingSystem
                                InformeV.Margins = Margenes
                                InformeV.CreateDocument()
                                Reporte.WindowState = FormWindowState.Maximized
                                Reporte.ShowDialog()
                            Else
                                MsgBox("No hay Plantilla para Imprimir Facturas, por favor verifique", vbOKOnly, "Información")
                            End If
                        End If
                    End If
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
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
        deFecha.Enabled = True
        deFecha.Properties.ReadOnly = False
        tROC.Properties.ReadOnly = True
        glueCliente.Properties.ReadOnly = True
        glueCliente.Enabled = True
        tROC.Enabled = True
    End Sub

    Private Sub wuiBotonesAcciones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotonesAcciones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString
            Dim ds As New DataSet

            Select Case tag
                Case "Guardar"
                    If Validar() Then
                        objeROC.IdEmpresa = IdEmpresa
                        objeROC.IdConversion = 0
                        objeROC.IdROC = Val(tID.EditValue)
                        objeROC.ROC = tROC.EditValue
                        objeROC.IdCajaOrigen = glueCajaOrigen.EditValue
                        objeROC.IdCajaDestino = glueCajaDestino.EditValue
                        objeROC.MonedaOrigen = cbeMonedaOrigen.Text
                        objeROC.MonedaDestino = cbeMonedaDestino.Text
                        objeROC.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                        objeROC.IdCliente = glueCliente.EditValue
                        objeROC.Concepto = tDescripcion.Text
                        objeROC.TCOficial = Val(tTC.EditValue)
                        objeROC.TCParalelo = Val(tTCP.EditValue)
                        If cbeMonedaOrigen.Text = "Córdobas (C$)" Then
                            objeROC.MontoOrigenC = Val(tMC.EditValue)
                            objeROC.MontoOrigenD = Val(tMC.EditValue) / Val(tTCP.EditValue)
                            objeROC.MontoDestinoC = teTROC.EditValue * Val(tTCP.EditValue)
                            objeROC.MontoDestinoD = teTROC.EditValue
                        Else
                            objeROC.MontoOrigenC = Val(tMC.EditValue) * Val(tTC.EditValue)
                            objeROC.MontoOrigenD = Val(tMC.EditValue)
                            objeROC.MontoDestinoD = Val(tMC.EditValue)
                            objeROC.MontoDestinoC = Val(tMC.EditValue) * Val(tTCP.EditValue)
                        End If
                        objeROC.Contabilizada = False
                        objeROC.IdAsientoContable = ""
                        objeROC.Arqueado = False
                        objeROC.IdArqueo = 0
                        objeROC.Uc = Usuario
                        objnROC.spcaROCConversionMoneda(objeROC)

                        objnFG.EjecutarComando(String.Format("  DECLARE @IdAsiento VARCHAR(50)
                                                                EXECUTE spContabilizarROCConversionMoneda
                                                                          {0},
                                                                          {1},
                                                                          {2},
                                                                          @IdAsiento OUTPUT,
                                                                          '{3}';",
                                                             IdEmpresa,
                                                             objeROC.IdConversion,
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

    Private Sub deFecha_EditValueChanged(sender As Object, e As EventArgs) Handles deFecha.EditValueChanged
        tTC.EditValue = BuscarTC()
        tTCP.EditValue = Val(tTC.EditValue)
    End Sub

    Private Sub tMC_EditValueChanged(sender As Object, e As EventArgs) Handles tMC.EditValueChanged
        If cbeMonedaOrigen.Text = "" Then
            Exit Sub
        End If
        If cbeMonedaOrigen.Text = "Dólares (USD$)" Then
            If Val(tMC.EditValue) > MontoOrigenDolares Then 'glueROCO.GetSelectedDataRow("ROC USD$") Then
                MsgBox("El Monto digitado es mayor que el valor original, por favor verifique", vbOKOnly, "Advertencia")
                tMC.EditValue = MontoOrigenDolares 'glueROCO.GetSelectedDataRow("ROC USD$")
                teTROC.EditValue = Val(tMC.EditValue) * Val(tTCP.EditValue)
                Exit Sub
            End If
            teTROC.EditValue = Val(tMC.EditValue) * Val(tTCP.EditValue)
        Else
            If Val(tMC.EditValue) > (MontoOrigenCordobas) Then '(glueROCO.GetSelectedDataRow("ROC USD$") * Val(tTCP.EditValue)) Then
                MsgBox("El Monto digitado es mayor que el valor original, por favor verifique", vbOKOnly, "Advertencia")
                tMC.EditValue = MontoOrigenCordobas 'glueROCO.GetSelectedDataRow("ROC C$")
                teTROC.EditValue = Val(tMC.EditValue) * Val(tTCP.EditValue)
                Exit Sub
            End If
            teTROC.EditValue = Val(tMC.EditValue) / Val(tTCP.EditValue)
        End If
    End Sub

    Private Sub teRetROC_EditValueChanged(sender As Object, e As EventArgs)
        'If cbeMonedaOrigen.Text = "USD$" Then
        '    teTROC.EditValue = Val(tMC.EditValue) / Val(tTCP.EditValue)
        'End If
    End Sub

    Private Sub glueCajaOrigen_Popup(sender As Object, e As EventArgs) Handles glueCajaOrigen.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCliente_Popup(sender As Object, e As EventArgs) Handles glueCliente.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueCajaDestino_Popup(sender As Object, e As EventArgs) Handles glueCajaDestino.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub RepositoryItemGridLookUpEdit2_Popup(sender As Object, e As EventArgs)
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub tROC_LostFocus(sender As Object, e As EventArgs) Handles tROC.LostFocus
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
        If ds.Tables(0).Rows(0).Item(0) = 1 Then
            Exit Sub
        Else
            MsgBox("El ROC que intenta Ingresar ya esta registrado en el sistema, por favor verifique", vbOKOnly, "Advertencia")
            tROC.Select()
        End If
    End Sub

    Private Sub glueROCO_EditValueChanged(sender As Object, e As EventArgs) Handles glueROCO.EditValueChanged
        Dim ds As New DataSet

        Try
            If glueROCO.EditValue Is Nothing Then
                Exit Sub
            Else
                If glueROCO.EditValue = -1 Then
                    Exit Sub
                Else
                    tID.EditValue = glueROCO.EditValue
                    tROC.EditValue = glueROCO.GetSelectedDataRow("ROC")
                    'glueCajaOrigen.EditValue = glueROCO.GetSelectedDataRow("Id Caja")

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
                                                Inner Join cCatalogoContable As Q2 On 
                                                    Q1.id_empresa = Q2.id_empresa And
                                                    Q1.[Cuenta Contable] = Q2.Cuenta 
                                                Inner Join faPuntoVenta As Q3 On 
                                                    Q1.id_empresa = Q3.id_empresa And 
                                                    Q1.IdPuntoVenta = Q3.IdPuntoVenta
                                                Where Q1.id_empresa = {0} And Q1.Cerrada = 0 
                                                /*And Q1.[Id Caja] <> {1} And Q1.Moneda <> '{2}'*/", IdEmpresa,
                                                glueROCO.EditValue,
                                                glueROCO.GetSelectedDataRow("Moneda")), "Cajas")

                    gluevCajaDestino.Columns.Clear()
                    glueCajaDestino.Properties.DataSource = ds.Tables(0)
                    glueCajaDestino.Properties.ValueMember = "Id Caja"
                    glueCajaDestino.Properties.DisplayMember = "Usuario"
                    gluevCajaDestino.OptionsView.ColumnAutoWidth = False
                    gluevCajaDestino.BestFitColumns()
                    glueCajaDestino.Properties.BestFitMode = BestFitMode.BestFitResizePopup

                    cbeMonedaOrigen.Text = glueROCO.GetSelectedDataRow("Moneda")
                    glueCliente.EditValue = glueROCO.GetSelectedDataRow("IdCliente")

                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueCajaOrigen_EditValueChanged(sender As Object, e As EventArgs) Handles glueCajaOrigen.EditValueChanged
        If glueCajaOrigen.EditValue = -1 Then
            Exit Sub
        End If
        Dim ds As New DataSet

        If glueCajaOrigen.GetSelectedDataRow("Moneda") = "C$" Then
            ds = objnFG.Consultas(String.Format("Select Coalesce(SUM([Valor Cordobas]),0)
                                                 From caROCDetalleFormaPago
                                                 Where id_empresa = {0} And ROC = '{1}' 
                                                 And Moneda = 'C$'", IdEmpresa, glueROCO.GetSelectedDataRow("ROC")), "Validar")
            If ds.Tables(0).Rows.Count = 0 Then
                MontoOrigenCordobas = 0
            Else
                MontoOrigenCordobas = ds.Tables(0).Rows(0).Item(0)
            End If
            cbeMonedaOrigen.Text = "Córdobas (C$)"
            cbeMonedaDestino.Text = "Dólares (USD$)"
            LayoutControlItem18.Text = "Monto ROC Origen C$"
            LayoutControlItem20.Text = "Monto ROC Destino USD$"
            tMC.EditValue = MontoOrigenCordobas
        Else
            ds = objnFG.Consultas(String.Format("Select Coalesce(SUM([Valor Dolares]),0)
                                                 From caROCDetalleFormaPago
                                                 Where id_empresa = {0} And ROC = '{1}' 
                                                 And Moneda = 'USD$'", IdEmpresa, glueROCO.GetSelectedDataRow("ROC")), "Validar")
            If ds.Tables(0).Rows.Count = 0 Then
                MontoOrigenDolares = 0
            Else
                MontoOrigenDolares = ds.Tables(0).Rows(0).Item(0)
            End If
            cbeMonedaOrigen.Text = "Dólares (USD$)"
            cbeMonedaDestino.Text = "Córdobas (C$)"
            LayoutControlItem18.Text = "Monto ROC Origen USD$"
            LayoutControlItem20.Text = "Monto ROC Destino C$"
            tMC.EditValue = MontoOrigenDolares
        End If
    End Sub
End Class