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

Public Class xfcaROC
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
        'gcDetalle.Enabled = Not Opc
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
                                                                Q1.Contabilizado,
                                                                Q1.[Asiento Contable],
                                                                Q1.ROC,
                                                                Q1.IdCliente,
                                                                Q2.[Razon Social],
                                                                Q1.IdPuntoVenta,
                                                                Q5.Responsable As [Punto Venta],
                                                                --Q1.[Id Caja],
                                                                --Q3.Usuario,
                                                                Q1.Fecha,
                                                                --Q1.IdFormaPago,
                                                                Q1.Descripcion,
                                                                Q1.Concepto,
                                                                Q1.[Tasa Cambio],
                                                                Q1.[Tasa Cambio Paralelo],
                                                                Q1.[Monto C$] As [Sub Total C$], --Case When Q1.Moneda = 'C$' Then Q1.[Monto C$] Else 0 END As [Sub Total C$],
                                                                Q1.[Retenciones C$] As [Retenciones C$], --Case When Q1.Moneda = 'C$' Then Q1.[Retenciones C$] Else 0 END As [Retenciones C$],
                                                                --Case When Q1.Moneda = 'C$' Then COALESCE(Q1.[Pagos Adicionales C$],0) Else 0 End [Pagos Adicionales C$],
                                                                Q1.[ROC C$] As [Total ROC C$], --Case When Q1.Moneda = 'C$' Then Q1.[ROC C$] Else 0 END As [Total ROC C$],
                                                                Q1.[Monto USD$] As [Sub Total USD$], --Case When Q1.Moneda = 'USD$' Then Q1.[Monto USD$] Else 0 END As [Sub Total USD$],
                                                                Q1.[Retenciones USD$] As [Retenciones USD$], --Case When Q1.Moneda = 'USD$' Then Q1.[Retenciones USD$] Else 0 END As [Retenciones USD$],
                                                                --Case When Q1.Moneda = 'USD$' Then COALESCE(Q1.[Pagos Adicionales USD$],0) Else 0 END As [Pagos Adicionales USD$],
                                                                Q1.[ROC USD$] As [Total ROC USD$], --Case When Q1.Moneda = 'USD$' Then Q1.[ROC USD$] Else 0 END As [Total ROC USD$],
                                                                --Q1.Moneda,
                                                                --Q1.[Moneda Pago],
                                                                Q1.[Tipo ROC],
                                                                Coalesce(Q1.IdTipoPago,0) As IdTipoPago,
                                                                Coalesce(ctp.Descripcion,'') AS [Tipo Pago],
                                                                Q1.Anulado,
                                                                Coalesce(Q1.IdCentroCosto,0) As IdCentroCosto,
                                                                Q1.Depositado,
                                                                Q1.uc,
                                                                Q1.um,
                                                                Q1.fc,
                                                                Q1.fm 
                                                        From caROC As Q1 
                                                        Inner Join faClientes As Q2 On 
                                                            Q1.id_empresa = Q2.id_empresa And Q1.IdCliente = Q2.IdCliente 
                                                        Inner Join faPuntoVenta As Q5 On
                                                            Q1.id_empresa = Q5.id_empresa And
                                                            Q1.IdPuntoVenta = Q5.IdPuntoVenta
                                                        LEFT OUTER JOIN caTipoPago AS ctp ON 
	                                                        ctp.id_empresa = Q1.id_empresa AND 
	                                                        ctp.IdTipoPago = Q1.IdTipoPago
                                                        Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' /*And (Q1.IdTipoPago IS NULL Or Q1.IdTipoPago = 0)*/ And
                                                        Q1.id_empresa = {2} Order By Q1.ROC,Q1.Fecha", Fi, Ff, IdEmpresa), "ROC")
            If dsm.Tables("ROC").Rows.Count > 0 Then
                gcRegistros.DataSource = dsm.Tables("ROC")

                gvRegistros.Columns("Descripcion").Visible = False

                gvRegistros.GroupSummary.Add()
                gvRegistros.Columns.Item("Sub Total C$").Summary.Add(Data.SummaryItemType.Sum, "Sub Total C$", "{0:n2}")
                gvRegistros.Columns.Item("Retenciones C$").Summary.Add(Data.SummaryItemType.Sum, "Retenciones C$", "{0:n2}")
                'gvRegistros.Columns.Item("Pagos Adicionales C$").Summary.Add(Data.SummaryItemType.Sum, "Pagos Adicionales C$", "{0:n2}")
                gvRegistros.Columns.Item("Total ROC C$").Summary.Add(Data.SummaryItemType.Sum, "Total ROC C$", "{0:n2}")
                gvRegistros.Columns.Item("Sub Total USD$").Summary.Add(Data.SummaryItemType.Sum, "Sub Total USD$", "{0:n2}")
                gvRegistros.Columns.Item("Retenciones USD$").Summary.Add(Data.SummaryItemType.Sum, "Retenciones USD$", "{0:n2}")
                'gvRegistros.Columns.Item("Pagos Adicionales USD$").Summary.Add(Data.SummaryItemType.Sum, "Pagos Adicionales USD$", "{0:n2}")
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

    Private Function Validar() As Boolean
        Validar = True
        Try
            If glueCliente.EditValue = -1 Then
                MsgBox("Debe seleccionar el Cliente para poder continuar", vbOKOnly, "Advertencia")
                Validar = False
                glueCliente.Select()
            ElseIf gluePV.EditValue = -1 Then
                MsgBox("Debe seleccionar el Punto de Venta para poder continuar", vbOKOnly, "Advertencia")
                Validar = False
                gluePV.Select()
            ElseIf cbTROC.Text = "" Or cbTROC.Text = vbNullString Then
                MsgBox("Debe seleccionar el Tipo de ROC que se esta grabando", vbOKOnly, "Advertencia")
                Validar = False
                cbTROC.Select()
            ElseIf tDescripcion.Text = "" Or tDescripcion.Text = vbNullString Then
                MsgBox("El Concepto del ROC no debe ser vacío, por favor verifique", vbOKOnly, "Advertencia")
                Validar = False
                tDescripcion.Select()
            ElseIf UtilizaCC And glueCC.EditValue <= 0 Then
                Validar = False
                MsgBox("Debe seleccionar el Centro de Costo ya que esta empresa tiene habilitado el uso para poder continuar", vbOKOnly, "Advertencia")
                glueCC.Select()
            ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                Validar = False
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                deFecha.Select()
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
            ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                ValidacionPrevia = False
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                deFecha.Focus()
            ElseIf gluePV.EditValue = -1 Then
                ValidacionPrevia = False
                MsgBox("Debe seleccionar el Punto de venta para poder continuar", vbOKOnly, "Advertencia")
                gluePV.Select()
            ElseIf UtilizaCC And glueCC.EditValue = -1 Then
                ValidacionPrevia = False
                MsgBox("Debe seleccionar el Centro de Costo ya que esta empresa tiene habilitado el uso para poder continuar", vbOKOnly, "Advertencia")
                glueCC.Select()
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
            gluePV.EditValue = -1
            tROC.Text = String.Empty
            tDescripcion.Text = String.Empty
            tDescripcionImpresa.Text = String.Empty
            'tTC.EditValue = "0.0000"
            tMC.EditValue = "0.00"
            teRetROC.EditValue = "0.00"
            teTROC.EditValue = "0.00"
            teMD.EditValue = "0.00"
            teRetROCD.EditValue = "0.00"
            teTROCD.EditValue = "0.00"
            'tTCP.EditValue = "0.0000"
            cbTROC.Text = ""
            tROC.EditValue = ""
            glueCC.EditValue = -1
            glueIdTipoROC.EditValue = -1
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfcaROC_Load(sender As Object, e As EventArgs) Handles Me.Load
        CargarAP()
        Habilitar(True)
        ActualizarAP()
        CargarAuxiliares()
        FacturaROC = False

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

        With Me.gluePV.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        With Me.glueIdTipoROC.Properties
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
            teTROC.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Sub Total C$")), 0, gvRegistros.GetFocusedRowCellValue("Sub Total C$"))
            teRetROC.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Retenciones C$")), 0, gvRegistros.GetFocusedRowCellValue("Retenciones C$"))
            tMC.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Total ROC C$")), 0, gvRegistros.GetFocusedRowCellValue("Total ROC C$"))
            teTROCD.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Sub Total USD$")), 0, gvRegistros.GetFocusedRowCellValue("Sub Total USD$"))
            teRetROCD.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Retenciones USD$")), 0, gvRegistros.GetFocusedRowCellValue("Retenciones USD$"))
            teMD.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("Total ROC USD$")), 0, gvRegistros.GetFocusedRowCellValue("Total ROC USD$"))

            tID.Text = gvRegistros.GetFocusedRowCellValue("IdROC")
            tROC.EditValue = gvRegistros.GetFocusedRowCellValue("ROC")

            cbTROC.EditValue = gvRegistros.GetFocusedRowCellValue("Tipo ROC")
            deFecha.EditValue = gvRegistros.GetFocusedRowCellValue("Fecha")
            glueCliente.EditValue = gvRegistros.GetFocusedRowCellValue("IdCliente")
            tDescripcion.Text = gvRegistros.GetFocusedRowCellValue("Concepto")
            tDescripcionImpresa.Text = gvRegistros.GetFocusedRowCellValue("Descripcion")

            glueIdTipoROC.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("IdTipoPago")), 0, gvRegistros.GetFocusedRowCellValue("IdTipoPago"))

            'tTC.EditValue = gvRegistros.GetFocusedRowCellValue("Tasa Cambio")
            'tTCP.EditValue = gvRegistros.GetFocusedRowCellValue("Tasa Cambio Paralelo")
            'ceME.Checked = IIf(gvRegistros.GetFocusedRowCellValue("Moneda") = "C$", False, True)
            gluePV.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("IdPuntoVenta")), -1, gvRegistros.GetFocusedRowCellValue("IdPuntoVenta"))
            glueCC.EditValue = IIf(IsDBNull(gvRegistros.GetFocusedRowCellValue("IdCentroCosto")), -1, gvRegistros.GetFocusedRowCellValue("IdCentroCosto"))

            tROC.Properties.ReadOnly = True
            glueCliente.Properties.ReadOnly = True
            glueIdTipoROC.Properties.ReadOnly = True
            cbTROC.Properties.ReadOnly = True
            If UtilizaCC Then
                glueCC.Properties.ReadOnly = False
            Else
                glueCC.Properties.ReadOnly = True
            End If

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
            If ds.Tables(0).Rows(0).Item(0) > 0 Then
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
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
                Case "FC"
                    Moneda = ""
                    CrearROC()
                    FacturaROC = False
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
                        If MsgBox("¿Esta seguro que desea Borrar el ROC?", vbYesNo, "Borrando ROC") = vbYes Then
                            If gvRegistros.GetFocusedRowCellValue("Tipo ROC") = "ROC X ANTICIPO" Or gvRegistros.GetFocusedRowCellValue("Tipo ROC") = "ROC LOCAL" Then
                                objnFG.EjecutarComando(String.Format("  Declare     @IdPV INT,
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
                                                                        End;",
                                                                 IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdROC"),
                                                gvRegistros.GetFocusedRowCellValue("ROC"), gvRegistros.GetFocusedRowCellValue("IdCliente")))
                            Else
                                objnFG.EjecutarComando(String.Format("
                                                Declare @IdPV INT,
                                                        @MaxL INT

                                                Select @IdPV = IdPuntoVenta From caROC Where id_empresa = {0} And ROC = '{2}'
                                                Select @MaxL = Coalesce([Longitud ROC],0) From faPuntoVenta Where id_empresa = {0} And IdPuntoVenta = @IdPV
                                                
                                                Delete From faFacturasPagos Where id_empresa = {0} /*And IdROC = {1}*/ And ROC = '{2}' And IdCliente = {3};
                                                Delete From caROCSoportes Where id_empresa = {0} And IdROC = {1} And ROC = '{2}';
                                                Delete From caROCDetalleFormaPago Where id_empresa = {0} And IdROC = {1} And ROC = '{2}';
                                                Delete From caROCRetenciones Where id_empresa = {0} And IdROC = {1} And ROC = '{2}';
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

                                                Update faFacturas
                                                Set
                                                    IdROC = 0
                                                Where id_empresa = {0} And
                                                IdROC = {1};",
                                                IdEmpresa,
                                                gvRegistros.GetFocusedRowCellValue("IdROC"),
                                                gvRegistros.GetFocusedRowCellValue("ROC"),
                                                gvRegistros.GetFocusedRowCellValue("IdCliente"),
                                                gluePV.EditValue))
                                MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            End If
                            ActualizarAP()
                            FacturaROC = False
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
                Case "Descontabilizar"
                    Try
                        If PermisoAdministrador = False Then
                            MsgBox("Usted no tiene permisos para Descontabilizar ROC, por favor contacte al usuario que si lo tiene para que le apoye", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If

                        Dim RegistrosSeleccionados As Integer() = gvRegistros.GetSelectedRows
                        If RegistrosSeleccionados.Length > 0 Then
                            Dim FilaSeleccionada As DataRow
                            Dim IdAsiento As String = ""
                            For Each Fila As Integer In RegistrosSeleccionados
                                FilaSeleccionada = gvRegistros.GetDataRow(Fila)

                                If MesCerrado(Year(FilaSeleccionada.Item("Fecha")), Month(FilaSeleccionada.Item("Fecha"))) Then
                                    MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                                    Exit Sub
                                End If

                                If FilaSeleccionada.Item("Asiento Contable") <> vbNullString And FilaSeleccionada.Item("Contabilizado") = True Then
                                    objnFG.EjecutarComando(String.Format("Execute spDescontabilizarROC {0},{1},'{2}','{3}'", IdEmpresa,
                                                                         FilaSeleccionada.Item("IdROC"),
                                                                         FilaSeleccionada.Item("Asiento Contable"), Usuario))
                                    IdAsiento = vbNullString
                                End If
                            Next
                            ActualizarAP()
                        Else
                            MsgBox("No ha seleccionado ningún registro para Contabilizar", MsgBoxStyle.OkOnly, "Advertencia")
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Contabilizar ROC"
                    Try
                        Dim dt As New DataSet

                        If PermisoAdministrador = False Then
                            MsgBox("Usted no tiene permisos para Contabilizar ROC, por favor contacte al usuario que si lo tiene para que le apoye", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If

                        If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If

                        If gvRegistros.GetFocusedRowCellValue("Contabilizado") Then
                            MsgBox("No se puede Contabilizar ROC porque se encuentra Contabilizado, por favor verifique", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If

                        Dim RegistrosSeleccionados As Integer() = gvRegistros.GetSelectedRows

                        If RegistrosSeleccionados.Length > 0 Then
                            Dim FilaSeleccionada As DataRow
                            Dim IdAsiento As String = ""
                            For Each Fila As Integer In RegistrosSeleccionados
                                FilaSeleccionada = gvRegistros.GetDataRow(Fila)
                                If FilaSeleccionada.Item("ROC") <> vbNullString Then
                                    dt = objnFG.Consultas(String.Format("   Select Coalesce(Count(Q1.IdFactura),0)
                                                                            From faFacturasPagos As Q1 
                                                                            Where Q1.id_empresa = {0} And Q1.ROC = '{1}' And
                                                                            IdROC = {2};",
                                                                        IdEmpresa,
                                                                        FilaSeleccionada.Item("ROC"),
                                                                        FilaSeleccionada.Item("IdROC")), "ROCFacturas")

                                    If FilaSeleccionada.Item("Tipo ROC") = "ROC" And dt.Tables(0).Rows.Count > 0 Then
                                        objnFG.EjecutarComando(String.Format("  DECLARE @IdAsiento VARCHAR(50)
                                                                                EXECUTE spContabilizarROCFactura
                                                                                {0},
                                                                                {1},
                                                                                @IdAsiento OUTPUT,
                                                                                '{2}';",
                                                                         IdEmpresa,
                                                                         FilaSeleccionada.Item("IdROC"),
                                                                         Usuario))
                                    ElseIf FilaSeleccionada.Item("Tipo ROC") = "ROC X ANTICIPO" Or FilaSeleccionada.Item("Tipo ROC") = "ROC LOCAL" Then
                                        objnFG.EjecutarComando(String.Format("  DECLARE @IdAsiento VARCHAR(50)
                                                                                EXECUTE spContabilizarROCLocales
                                                                                          {0},
                                                                                          {1},
                                                                                          @IdAsiento OUTPUT,
                                                                                          '{2}';",
                                                                         IdEmpresa,
                                                                         FilaSeleccionada.Item("IdROC"),
                                                                         Usuario))
                                    End If
                                    IdAsiento = vbNullString
                                End If
                            Next
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                            ActualizarAP()
                        Else
                            MsgBox("No ha seleccionado ningún registro para Contabilizar", MsgBoxStyle.OkOnly, "Advertencia")
                        End If

                        ActualizarAP()
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ImprimirROC(IdROC As Integer)
        Dim dl As New DataSet
        Dim Informe As New PlantillaROCDolares

        dl = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

        Dim fCF As New xfConfigurarROC
        Dim Margenes As New Margins(0, 0, 0, 0)


        Informe = fCF.ConfigurarROC(Informe, IdEmpresa, 7)
        Informe.DataSource = Nothing
        Informe.DataSource = objnFG.Consultas(String.Format("Select * From dbo.fImprimeROC({0},'2021/10/01','2021/10/31',{1})",
                                                            IdEmpresa,
                                                            IdROC), "ReporteROC")

        'If gvRegistros.GetFocusedRowCellValue("Moneda") = "C$" Then
        '    Informe.lblMontoROC.TextFormatString = "{0:C$###,###,###,##0.00}"
        '    Informe.lblALMA.TextFormatString = "{0:C$###,###,###,##0.00}"
        '    Informe.lblMontoRetencion.TextFormatString = "{0:C$###,###,###,##0.00}"
        '    Informe.lblValorROC.TextFormatString = "{0:C$###,###,###,##0.00}"
        '    Informe.lblIR.TextFormatString = "{0:C$###,###,###,##0.00}"
        'Else
        '    Informe.lblMontoROC.TextFormatString = "{0:U$###,###,###,##0.00}"
        '    Informe.lblALMA.TextFormatString = "{0:U$###,###,###,##0.00}"
        '    Informe.lblMontoRetencion.TextFormatString = "{0:U$###,###,###,##0.00}"
        '    Informe.lblValorROC.TextFormatString = "{0:U$###,###,###,##0.00}"
        '    Informe.lblIR.TextFormatString = "{0:U$###,###,###,##0.00}"
        'End If

        Informe.lblMontoROC.TextFormatString = "{0:###,###,###,##0.00}"
        Informe.lblALMA.TextFormatString = "{0:###,###,###,##0.00}"
        Informe.lblMontoRetencion.TextFormatString = "{0:###,###,###,##0.00}"
        Informe.lblValorROC.TextFormatString = "{0:###,###,###,##0.00}"
        Informe.lblIR.TextFormatString = "{0:###,###,###,##0.00}"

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
        deFecha.Enabled = True
        deFecha.Properties.ReadOnly = False
        tROC.Properties.ReadOnly = False
        glueCliente.Properties.ReadOnly = False
        cbTROC.Properties.ReadOnly = False
        'ceME.Properties.ReadOnly = False
        glueCliente.Enabled = True
        tROC.Enabled = True
        If UtilizaCC Then
            glueCC.Enabled = True
            glueCC.Properties.ReadOnly = False
        Else
            glueCC.Enabled = False
            glueCC.EditValue = -1
            glueCC.Properties.ReadOnly = True
        End If
    End Sub

    Private Sub GuardarROC()
        Try
            If ((tID.Text <> vbNullString And (cbTROC.EditValue = "ROC X ANTICIPO" Or cbTROC.EditValue = "ROC LOCAL")) Or (tID.EditValue.ToString = "" And (cbTROC.EditValue = "ROC X ANTICIPO" Or cbTROC.EditValue = "ROC LOCAL"))) And Validar() Then
                If glueIdTipoROC.EditValue Is Nothing Then
                    MsgBox("No se puede grabar este ROC LOCAL o X ANTICIPO sino se selecciona el tipo de pago, por favor verifique", vbOKOnly, "Advertencia")
                    Exit Sub
                Else
                    If glueIdTipoROC.EditValue <= 0 Then
                        MsgBox("No se puede grabar este ROC LOCAL o X ANTICIPO sino se selecciona el tipo de pago, por favor verifique", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                End If
                objeROC.IdEmpresa = IdEmpresa
                objeROC.IdROC = Val(tID.EditValue)
                objeROC.ROC = tROC.EditValue
                objeROC.IdCliente = glueCliente.EditValue
                objeROC.ClienteContado = teClienteContado.EditValue 'glueCliente.GetSelectedDataRow("Razon Social")
                objeROC.IdCaja = 0 'glueCaja.EditValue
                objeROC.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                objeROC.IdFormaPago = 0 'glueFormaPago.EditValue
                objeROC.IdTipoPago = IIf(cbTROC.EditValue = "ROC X ANTICIPO" Or cbTROC.EditValue = "ROC LOCAL", glueIdTipoROC.EditValue, 0)
                objeROC.Concepto = tDescripcion.Text
                objeROC.Descripcion = tDescripcionImpresa.Text
                objeROC.TasaCambio = 0 'Val(tTC.EditValue)
                objeROC.TasaCambioParalelo = 0 'Val(tTCP.EditValue)

                objeROC.MontoC = Val(teTROC.EditValue) 'Val(tMC.EditValue)
                objeROC.MontoD = Val(teTROCD.EditValue) 'Val(tMC.EditValue) / Val(tTCP.EditValue)
                objeROC.Moneda = "" 'Moneda
                objeROC.MonedaPago = "" 'IIf(ceME.Checked, "USD$", "C$")
                objeROC.TipoROC = cbTROC.EditValue
                objeROC.AplicadoBanco = False
                objeROC.IdDocumento = ""
                objeROC.IdPuntoVenta = gluePV.EditValue
                objeROC.Anulado = False
                objeROC.Contabilizado = False
                objeROC.AsientoContable = ""
                objeROC.Uc = Usuario
                objeROC.IdCentroCosto = IIf(UtilizaCC, glueCC.EditValue, 0)
                objnROC.spcaROC(objeROC, NoROCManual)
                tID.EditValue = objeROC.IdROC
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotonesAcciones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotonesAcciones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString
            Dim ds As New DataSet
            Dim dt As New DataSet
            Dim dFP As New xfcaROCDFP

            Select Case tag
                Case "Guardar"
                    dt = objnFG.Consultas(String.Format("SELECT 
                                            (
	                                            SELECT	COALESCE(COUNT(*),0)
	                                            FROM mseConfiguracion AS mc
	                                            WHERE mc.id_empresa = {0} AND mc.Id IN (10,11) AND 
	                                            mc.Cuenta <> ''
                                            )
                                            +
                                            (
	                                            SELECT COALESCE(COUNT(*),0)
	                                            FROM faConfiguracionCxC
	                                            WHERE id_empresa = {0} AND 
	                                            Utilidad = 1 AND Activa = 1
                                            )
                                            +
                                            (
	                                            SELECT COALESCE(COUNT(*),0)
	                                            FROM faConfiguracionCxC
	                                            WHERE id_empresa = {0} AND 
	                                            Utilidad = 0 AND Activa = 1
                                            )", IdEmpresa), "Valida")
                    If dt.Tables(0).Rows(0).Item(0) = 0 Or dt.Tables(0).Rows(0).Item(0) = 1 Or dt.Tables(0).Rows(0).Item(0) = 3 Then
                        MsgBox("No se puede registrar este ROC porque la configuración de las cuentas por diferencias cambiarias no está completa, por favor verifique para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    GuardarROC()

                    ds = objnFG.Consultas(String.Format("   SELECT	crfp.[Moneda Origen],
		                                                            IIF(
                                                                            crfp.[Moneda Origen] = 'C$',
                                                                            SUM(crfp.[Valor Cordobas]),
                                                                            SUM(crfp.[Valor Dolares])
                                                                    )
                                                            FROM caROCDetalleFormaPago AS crfp
                                                            WHERE crfp.id_empresa = {0} AND 
                                                            crfp.IdROC = {1} AND
                                                            crfp.IdFormaPago IN
                                                            (
                                                                Select  IdFormaPago
                                                                From caFormasPago
                                                                Where id_empresa = crfp.id_empresa And
                                                                ([Diferencial Cambiario] = 0 Or [Diferencial Cambiario] IS NULL)
                                                            )
                                                            GROUP BY crfp.[Moneda Origen];",
                                                            IdEmpresa,
                                                            Val(tID.EditValue)), "VDFP")

                    If ds.Tables(0).Rows.Count > 0 Then
                        Select Case ds.Tables(0).Rows.Count
                            Case 1
                                If ds.Tables(0).Rows(0).Item(0) = "C$" Then
                                    If ds.Tables(0).Rows(0).Item(1) <> Val(teTROC.EditValue) Then
                                        MsgBox("El detalle de la forma de pago no corresponde con el valor a pagar en C$ del ROC, por favor verifique", vbOKOnly, "Advertencia")
                                        Exit Sub
                                    End If
                                Else
                                    If ds.Tables(0).Rows(0).Item(1) <> Val(teTROCD.EditValue) Then
                                        MsgBox("El detalle de la forma de pago no corresponde con el valor a pagar en USD$ del ROC, por favor verifique", vbOKOnly, "Advertencia")
                                        Exit Sub
                                    End If
                                End If
                            Case 2
                                If ds.Tables(0).Rows(0).Item(1) <> Val(teTROC.EditValue) Or ds.Tables(0).Rows(1).Item(1) <> Val(teTROCD.EditValue) Then
                                    MsgBox("El detalle de la forma de pago no corresponde con el valor a pagar en C$ o en USD$ del ROC, por favor verifique", vbOKOnly, "Advertencia")
                                    Exit Sub
                                End If
                        End Select
                    Else
                        MsgBox("No se puede contabilizar este ROC porque no tiene el detalle de la forma de pago completo, puede completarlo luego", vbExclamation, "Advertencia")
                        Exit Sub
                    End If

                    dt = objnFG.Consultas(String.Format("   Select Coalesce(Count(Q1.IdFactura),0)
                                                            From faFacturasPagos As Q1 
                                                            Where Q1.id_empresa = {0} And Q1.ROC = '{1}' And 
                                                            Q1.IdROC = {2};",
                                                        IdEmpresa,
                                                        objeROC.ROC,
                                                        objeROC.IdROC), "ROCFacturas")

                    If cbTROC.EditValue = "ROC" And dt.Tables(0).Rows.Count > 0 Then
                        objnFG.EjecutarComando(String.Format("  
                            DECLARE @IdAsiento VARCHAR(50)
                            
                            Update caROC
                            Set
                                Descripcion = '{3}',
                                Concepto = '{3}'
                            Where id_empresa = {0} And IdROC = {1};
                            
                            EXECUTE spContabilizarROCFactura
                                {0},
                                {1},
                                @IdAsiento OUTPUT,
                                '{2}';",
                        IdEmpresa,
                        Val(tID.EditValue),
                        Usuario,
                        tDescripcionImpresa.EditValue))
                    ElseIf cbTROC.EditValue = "ROC X ANTICIPO" Or cbTROC.EditValue = "ROC LOCAL" Then
                        objnFG.EjecutarComando(String.Format("  DECLARE @IdAsiento VARCHAR(50)
                                                                        EXECUTE spContabilizarROCLocales
                                                                                  {0},
                                                                                  {1},
                                                                                  @IdAsiento OUTPUT,
                                                                                  '{2}';",
                                                                 IdEmpresa,
                                                                 objeROC.IdROC,
                                                                 Usuario))
                    End If
                    MsgBox("Operación realizada con éxito, se ha contabilizado correctamente el RECIBO", vbOKOnly, "Felicidades")

                    Habilitar(True)
                    Limpiar()
                    xtcPestañas.SelectedTabPageIndex = 0
                    CargarAP()
                    ActualizarAP()
                    ReiniciarVariablesCaja()
                Case "Facturas"
                    'If ValidarConsecutivo(gluePV.EditValue) = False Then
                    '    MsgBox("El Consecutivo reflejado en el Punto de Venta no corresponde a ningún ROC grabado, esto puede suponer un salto, por favor verifique y actualice el punto de venta", vbExclamation, "Advertencia")
                    '    Exit Sub
                    'End If

                    Dim SelCuenta As New xfcaSelectFacturasPagar

                    Try
                        If ValidarNoROC() = False Then
                            Exit Sub
                        End If
                        If Not ValidacionPrevia() Then
                            Exit Sub
                        Else
                            IdROC = Val(tID.EditValue)
                            NoROC = tROC.EditValue
                            IdCaja = 0 'glueCaja.EditValue
                            IdFormaPago = 0 'glueFormaPago.EditValue
                            TipoROC = cbTROC.SelectedText
                            IdCliente = glueCliente.EditValue
                            FechaROC = deFecha.EditValue
                            TasaCambioParalelo = 0 'Val(tTCP.EditValue)
                        End If
                        NoROCAnterior = gluePV.GetSelectedDataRow("Ultimo ROC")
                        SelCuenta.MonedaROC = Moneda
                        SelCuenta.IdPV = gluePV.EditValue
                        SelCuenta.IdCC = glueCC.EditValue
                        'SelCuenta.ceME.Checked = IIf(Moneda = "C$", False, True)
                        SelCuenta.Descripcion = tDescripcionImpresa.Text
                        SelCuenta.ShowDialog(Me)

                        tID.Text = IdROC
                        tROC.EditValue = NoROC
                        tROC.Properties.ReadOnly = True

                        ActualizarConceptoyValores()

                        deFecha.Properties.ReadOnly = True
                        SelCuenta.Dispose()
                        'tDescripcion.Text = ConceptoROC
                        FacturaROC = False
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Venta de Productos"
                    Dim SelVenta As New xfcaFacturasROC

                    Try
                        If gluePV.EditValue = -1 Then
                            MsgBox("Debe seleccionar el Punto de Venta para poder continuar", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                        If ValidarNoROC() = False Then
                            Exit Sub
                        End If

                        SelVenta.CargarAuxiliares()
                        SelVenta.InicializarFactura("C$")

                        ds = objnFG.Consultas(String.Format("   Select Coalesce(IdBodega,0) 
                                                                From ciBodegas 
                                                                Where id_empresa = {0} And 
                                                                [Bodega Venta Caja] = 1;", IdEmpresa), "BVC")

                        If ds.Tables(0).Rows.Count = 0 Then
                            MsgBox("No Existe Bodega configurada para Venta desde Caja, por favor verifique para continuar", vbOKOnly, "Advertencia")
                            Exit Sub
                        ElseIf ds.Tables(0).Rows(0).Item(0) Is Nothing Then
                            MsgBox("No Existe Bodega configurada para Venta desde Caja, por favor verifique para continuar", vbOKOnly, "Advertencia")
                            Exit Sub
                        Else
                            If ds.Tables(0).Rows.Count = 0 Then
                                MsgBox("No hay Bodega Configurada para realizar Ventas desde Caja, por favor verifique", vbOKOnly, "Advertencia")
                                Exit Sub
                            Else
                                SelVenta.glueBodegaM.EditValue = ds.Tables(0).Rows(0).Item(0)
                                SelVenta.glueBodegaM.SelectedText = ds.Tables(0).Rows(0).Item(0)
                                SelVenta.IdBodegaCaja = ds.Tables(0).Rows(0).Item(0)
                            End If
                        End If
                        SelVenta.glueClientes.EditValue = glueCliente.EditValue
                        SelVenta.ceExcento.Checked = True
                        SelVenta.teTC.EditValue = SelVenta.BuscarTC()
                        SelVenta.rgOpc.SelectedIndex = 1
                        SelVenta.ROC = tROC.EditValue
                        SelVenta.glueVendedor.Select()
                        SelVenta.IdPV = gluePV.EditValue
                        SelVenta.ShowDialog(Me)

                        FacturaROC = True

                        tROC.Properties.ReadOnly = True

                        deFecha.Properties.ReadOnly = True
                        SelVenta.Dispose()
                        'tDescripcion.Text = ConceptoROC
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "FacturasDolares"
                    Dim SelVenta As New xfcaFacturasROC

                    Try
                        If ValidarNoROC() = False Then
                            Exit Sub
                        End If
                        SelVenta.CargarAuxiliares()
                        SelVenta.InicializarFactura("USD$")

                        ds = objnFG.Consultas(String.Format("   Select Coalesce(IdBodega,0) 
                                                                From ciBodegas 
                                                                Where id_empresa = {0} And 
                                                                [Bodega Venta Caja] = 1;", IdEmpresa), "BVC")

                        If ds.Tables(0).Rows.Count = 0 Then
                            MsgBox("No Existe Bodega configurada para Venta desde Caja, por favor verifique para continuar", vbOKOnly, "Advertencia")
                            Exit Sub
                        ElseIf ds.Tables(0).Rows(0).Item(0) Is Nothing Then
                            MsgBox("No Existe Bodega configurada para Venta desde Caja, por favor verifique para continuar", vbOKOnly, "Advertencia")
                            Exit Sub
                        Else
                            If ds.Tables(0).Rows.Count = 0 Then
                                MsgBox("No hay Bodega Configurada para realizar Ventas desde Caja, por favor verifique", vbOKOnly, "Advertencia")
                                Exit Sub
                            Else
                                SelVenta.glueBodegaM.EditValue = ds.Tables(0).Rows(0).Item(0)
                                SelVenta.glueBodegaM.SelectedText = ds.Tables(0).Rows(0).Item(0)
                                SelVenta.IdBodegaCaja = ds.Tables(0).Rows(0).Item(0)
                            End If
                        End If
                        SelVenta.glueClientes.EditValue = glueCliente.EditValue
                        SelVenta.ceExcento.Checked = True
                        SelVenta.teTC.EditValue = SelVenta.BuscarTC()
                        SelVenta.rgOpc.SelectedIndex = 1
                        SelVenta.ROC = tROC.EditValue
                        SelVenta.glueVendedor.Select()
                        SelVenta.IdPV = gluePV.EditValue
                        SelVenta.ShowDialog(Me)

                        FacturaROC = True
                        'tID.EditValue = IdROCVentaCaja 'IdROC
                        'tROC.EditValue = NoROC
                        tROC.Properties.ReadOnly = True
                        'ceME.Properties.ReadOnly = False

                        deFecha.Properties.ReadOnly = True
                        SelVenta.Dispose()
                        'tDescripcion.Text = ConceptoROC
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Ver Facturas"
                    Dim FacturasPagadas As New xfcaROCVerFacturasPagadas

                    FacturasPagadas.ROC = tROC.Text
                    FacturasPagadas.IdROC = Val(tID.EditValue)
                    FacturasPagadas.Moneda = Moneda

                    FacturasPagadas.ShowDialog()

                    ActualizarConceptoyValores()
                Case "Retenciones"
                    Dim dc As New DataSet

                    'If ValidarConsecutivo(gluePV.EditValue) = False Then
                    '    MsgBox("El Consecutivo reflejado en el Punto de Venta no corresponde a " &
                    '            "ningún ROC grabado, esto puede suponer un salto, por favor verifique y " &
                    '            "actualice el punto de venta", vbExclamation, "Advertencia")
                    '    Exit Sub
                    'End If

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
                            If cbTROC.EditValue = "ROC X ANTICIPO" Or cbTROC.EditValue = "ROC LOCAL" Then
                                Dim ROCRet As New xfcaSelectFacturasPagarRetLocal

                                NoROC = tROC.EditValue
                                TipoROC = cbTROC.SelectedText
                                IdCliente = glueCliente.EditValue
                                IdROC = Val(tID.EditValue)
                                FechaROC = String.Format(deFecha.EditValue, "yyyy/MM/dd")
                                TasaCambioParalelo = 0 'Val(tTCP.EditValue)

                                'ROCRet.MonedaROC = Moneda
                                ROCRet.TotalROCC = Val(teTROC.EditValue)
                                ROCRet.TotalROCD = Val(teTROCD.EditValue)

                                ROCRet.ShowDialog(Me)
                                tID.Text = IdROC
                                tROC.Properties.ReadOnly = True

                                ActualizarConceptoyValores()

                                deFecha.Properties.ReadOnly = True
                                ROCRet.Dispose()
                                'CargarDetalle(Val(tID.EditValue), NoROC)
                                'xtcPDetalle.SelectedTabPageIndex = 1
                            Else
                                Dim ROCRet As New xfcaSelectFacturasPagarRet

                                ds = objnFG.Consultas(String.Format("Select * From faFacturasPagos 
                                                                     Where id_empresa = {0} And 
                                                                     ROC = '{1}' And 
                                                                     IdROC = {2};",
                                                                    IdEmpresa,
                                                                    tROC.EditValue,
                                                                    Val(tID.EditValue)), "ValidarFacturas")

                                If ds.Tables(0).Rows.Count > 0 Then
                                    NoROC = tROC.EditValue
                                    IdCaja = 0 'glueCaja.EditValue
                                    IdFormaPago = 0 'glueFormaPago.EditValue
                                    TipoROC = cbTROC.SelectedText
                                    IdCliente = glueCliente.EditValue
                                    IdROC = Val(tID.EditValue)
                                    FechaROC = String.Format(deFecha.EditValue, "yyyy/MM/dd")
                                    TasaCambioParalelo = 0 'Val(tTCP.EditValue)

                                    ROCRet.MonedaROC = Moneda
                                    ROCRet.ShowDialog(Me)
                                    tID.Text = IdROC
                                    tROC.Properties.ReadOnly = True

                                    ActualizarConceptoyValores()

                                    deFecha.Properties.ReadOnly = True
                                    ROCRet.Dispose()
                                Else
                                    MsgBox("No hay registros de Facturas Pagadas con este ROC, por favor verifique", vbOKOnly, "Advertencia")
                                    Exit Sub
                                End If
                            End If
                            objnFG.EjecutarComando(String.Format("EXECUTE spAgregarConceptoRetenciones
	                                                                        {0},
	                                                                        {1},
	                                                                        '{2}',
	                                                                        '{3}';",
                                                                 IdEmpresa,
                                                                 Val(tID.EditValue),
                                                                 tROC.EditValue,
                                                                 Usuario))

                            dc = objnFG.Consultas(String.Format("   Select  Coalesce(Concepto,''),
                                                                            Coalesce(Descripcion,'')
                                                                    From caROC
                                                                    Where id_empresa = {0} And
                                                                    IdROC = {1} And
                                                                    ROC = '{2}';",
                                                                    IdEmpresa,
                                                                    Val(tID.EditValue),
                                                                    tROC.EditValue), "Concepto")
                            tDescripcion.Text = dc.Tables(0).Rows(0).Item(0)
                            tDescripcionImpresa.Text = dc.Tables(0).Rows(0).Item(0)
                        Else
                            MsgBox("No se puede grabar Retenciones sin antes haber grabado el pago de las Facturas", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Ver Retenciones"
                    Dim RetencionesAplicadas As New xfcaROCVerRetencionesAplicadas

                    RetencionesAplicadas.ROC = tROC.Text
                    RetencionesAplicadas.IdROC = Val(tID.EditValue)
                    RetencionesAplicadas.Moneda = Moneda

                    RetencionesAplicadas.ShowDialog()
                Case "Soportes"
                    If ValidarConsecutivo(gluePV.EditValue) = False Then
                        MsgBox("El Consecutivo reflejado en el Punto de Venta no corresponde a ningún ROC grabado, esto puede suponer un salto, por favor verifique y actualice el punto de venta", vbExclamation, "Advertencia")
                        Exit Sub
                    End If

                    Dim ROCS As New xfROCSoportes

                    Try
                        If Val(tID.EditValue) <> 0 Then
                            ROCS.tIdROC.EditValue = tID.EditValue
                            ROCS.teROC.EditValue = tROC.EditValue
                            ROCS.ShowDialog()
                            deFecha.EditValue = String.Format(ds.Tables(0).Rows(0).Item(0), "yyyy/MM/dd")
                            tMC.EditValue = ds.Tables(0).Rows(0).Item(1)
                            teRetROC.EditValue = ds.Tables(0).Rows(0).Item(3)
                            teTROC.EditValue = ds.Tables(0).Rows(0).Item(4)
                        Else
                            MsgBox("No se pueden grabar Soportes sin antes haber grabado el pago de las Facturas", vbOKOnly, "Advertencia")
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

    Private Sub ActualizarConceptoyValores()
        Try
            Dim dt As New DataSet
            Dim ds As New DataSet

            objnFG.EjecutarComando(String.Format("      
                        DECLARE @Concepto	NVARCHAR(4000) = 'Pago de';

                        IF NOT EXISTS(
                            Select TOP(1) IdFactura 
                            From faFacturasPagos 
                            Where id_empresa = {0} And 
                            ROC = '{1}' And
                            IdROC = {2}
                        )
                        Begin
                            Set @Concepto = ''
                        End
                        Else
                        Begin
                            SELECT	@Concepto = @Concepto + 
		                            ' - ' + 
                                    Case When ffp.[Tipo Pago] = 'ROC'
                                        THEN 'Fac: '
                                        ELSE 'Ret: '
                                    END +
                                    ffp.NoFactura + 
		                            ' (' + IIF(ffp.Moneda = 'USD$','USD$','C$') + 
		                            ' ' + CONVERT(VARCHAR,IIF(ffp.Moneda = 'USD$',ffp.[Valor Dolares],ffp.[Valor Cordobas])) +
		                            ')'		
                            FROM faFacturasPagos AS ffp
                            WHERE ffp.id_empresa = {0} AND 
                            ffp.ROC = '{1}' AND
                            ffp.IdROC = {2}
                        End
                        Update caROC
                        Set
                            Concepto = @Concepto,
                            Descripcion = @Concepto
                        Where id_empresa = {0} And ROC = '{1}';",
                    IdEmpresa,
                    tROC.EditValue,
                    Val(tID.EditValue)))

            dt = objnFG.Consultas(String.Format("   Select  Concepto,
                                                            Descripcion
                                                    From caROC
                                                    Where id_empresa = {0} And
                                                    ROC = '{1}';", IdEmpresa, tROC.EditValue), "Valida")

            If dt.Tables(0).Rows.Count = 0 Then
                tDescripcion.EditValue = String.Empty
                tDescripcionImpresa.EditValue = String.Empty
            Else
                tDescripcion.EditValue = dt.Tables(0).Rows(0).Item(0)
                tDescripcionImpresa.EditValue = dt.Tables(0).Rows(0).Item(1)
            End If

            ds = objnFG.Consultas(String.Format("   Select  Fecha,
                                                            [Monto C$],
                                                            [Monto USD$],
                                                            [Tasa Cambio Paralelo],
                                                            [Retenciones C$],
                                                            [Retenciones USD$],
                                                            [ROC C$],
                                                            [ROC USD$],
                                                            [Moneda Pago] 
                                                    From caROC 
                                                    Where id_empresa = {0} And IdROC = {1} And ROC = '{2}'", IdEmpresa, IdROC, NoROC), "ROC")
            If ds.Tables(0).Rows.Count > 0 Then
                deFecha.EditValue = String.Format(ds.Tables(0).Rows(0).Item(0), "yyyy/MM/dd")
                teTROC.EditValue = ds.Tables(0).Rows(0).Item(1)
                teTROCD.EditValue = ds.Tables(0).Rows(0).Item(2)
                teRetROC.EditValue = ds.Tables(0).Rows(0).Item(4)
                teRetROCD.EditValue = ds.Tables(0).Rows(0).Item(5)
                tMC.EditValue = ds.Tables(0).Rows(0).Item(6)
                teMD.EditValue = ds.Tables(0).Rows(0).Item(7)
            Else
                MsgBox("No hay valores registrados para este Documento, por favor verifique", vbOKOnly, "Advertencia")
                Exit Sub
            End If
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
                    'Informe.Margins = Margenes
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

    Private Sub glueCaja_Paint(sender As Object, e As PaintEventArgs)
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

    Private Sub tROC_EditValueChanged(sender As Object, e As EventArgs) Handles tROC.EditValueChanged
        If tROC.EditValue = vbNullString Or tROC.EditValue = String.Empty Then
            NoROCManual = False
        Else
            NoROCManual = True
        End If
    End Sub

    Private Function ValidarNoROC() As Boolean
        Dim dt As New DataSet

        Try
            dt = objnFG.Consultas(String.Format("Select Coalesce([Ultimo ROC],'')
                                             From faPuntoVenta Where id_empresa = {0} And IdPuntoVenta = {1}",
                                            IdEmpresa,
                                            gluePV.EditValue), "ValidaPV")

            If dt.Tables(0).Rows(0).Item(0) = "" And (tROC.EditValue = "" Or tROC.EditValue = vbNullString) Then
                MsgBox("Este Punto de Venta no admite el No de ROC vacío, por favor verifique", vbOKOnly, "Advertencia")
                Return False
            ElseIf dt.Tables(0).Rows(0).Item(0) <> "" And tROC.EditValue <> "" And val(tID.EditValue) <= 0 Then
                MsgBox("Este Punto de Venta no admite digitar el No de ROC, por favor verifique", vbOKOnly, "Advertencia")
                Return False
            Else
                Return True
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function

    Private Function ValidarExistenciaROC() As Boolean
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("
                                            IF NOT EXISTS
                                            (
                                                Select ROC From caROC 
                                                Where id_empresa = {0} And 
                                                ROC = '{1}' And
                                                IdPuntoVenta = {2}
                                            )
                                            BEGIN
                                                SELECT 1
                                            END
                                            ELSE
                                            BEGIN
                                                SELECT 0
                                            END
                                        ", IdEmpresa,
                                           tROC.Text,
                                           gluePV.EditValue), "ValidaROC")
            If ds.Tables(0).Rows(0).Item(0) = 0 And (Val(tID.EditValue) = 0 Or tID.EditValue = "" Or tID.EditValue = vbNullString) Then
                MsgBox("El ROC que intenta Ingresar ya esta registrado en el sistema, por favor verifique", vbOKOnly, "Advertencia")
                Return False
            Else
                Return True
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Sub tROC_Validating(sender As Object, e As CancelEventArgs) Handles tROC.Validating
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("
                                            IF NOT EXISTS
                                            (
                                                Select ROC From caROC 
                                                Where id_empresa = {0} And 
                                                ROC = '{1}' And
                                                IdPuntoVenta = {2}
                                            )
                                            BEGIN
                                                SELECT 1
                                            END
                                            ELSE
                                            BEGIN
                                                SELECT 0
                                            END
                                        ", IdEmpresa,
                                           tROC.Text,
                                           gluePV.EditValue), "ValidaROC")
        If ds.Tables(0).Rows(0).Item(0) = 0 And (Val(tID.EditValue) = 0 Or tID.EditValue = "" Or tID.EditValue = vbNullString) Then
            MsgBox("El ROC que intenta Ingresar ya esta registrado en el sistema, por favor verifique", vbOKOnly, "Advertencia")
            tROC.Select()
        End If
    End Sub

    Private Sub cbTROC_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbTROC.SelectedIndexChanged
        If (cbTROC.EditValue = "ROC X ANTICIPO" Or cbTROC.EditValue = "ROC LOCAL") And tID.EditValue = "" And Crear Then
            wuiBotonesAcciones.Buttons(2).Properties.Enabled = False
            wuiBotonesAcciones.Buttons(3).Properties.Enabled = False
            wuiBotonesAcciones.Buttons(4).Properties.Enabled = False
            wuiBotonesAcciones.Buttons(5).Properties.Enabled = False
            glueIdTipoROC.Properties.ReadOnly = False
            teTROC.Properties.ReadOnly = False
            teTROC.Enabled = True
            teTROC.EditValue = "0.00"
            teTROCD.Properties.ReadOnly = False
            teTROCD.Enabled = True
            teTROCD.EditValue = "0.00"
        ElseIf cbTROC.EditValue = "ROC" And tID.EditValue = "" And Crear Then
            wuiBotonesAcciones.Buttons(2).Properties.Enabled = True
            wuiBotonesAcciones.Buttons(3).Properties.Enabled = True
            wuiBotonesAcciones.Buttons(4).Properties.Enabled = True
            wuiBotonesAcciones.Buttons(5).Properties.Enabled = True
            glueIdTipoROC.EditValue = -1
            glueIdTipoROC.Properties.ReadOnly = True
            teTROC.Properties.ReadOnly = True
            teTROC.Enabled = True
            teTROC.EditValue = "0.00"
            teTROCD.Properties.ReadOnly = True
            teTROCD.Enabled = True
            teTROCD.EditValue = "0.00"
        ElseIf (cbTROC.EditValue = "ROC X ANTICIPO" Or cbTROC.EditValue = "ROC LOCAL") And tID.EditValue <> "" And Crear = False Then
            wuiBotonesAcciones.Buttons(2).Properties.Enabled = False
            wuiBotonesAcciones.Buttons(3).Properties.Enabled = False
            wuiBotonesAcciones.Buttons(4).Properties.Enabled = False
            wuiBotonesAcciones.Buttons(5).Properties.Enabled = False
            glueIdTipoROC.Properties.ReadOnly = False
            teTROC.Properties.ReadOnly = False
            teTROC.Enabled = True
            'teTROC.EditValue = "0.00"
            teTROCD.Properties.ReadOnly = False
            teTROCD.Enabled = True
            'teTROCD.EditValue = "0.00"
        ElseIf cbTROC.EditValue = "ROC" And tID.EditValue <> "" And Crear = False Then
            wuiBotonesAcciones.Buttons(2).Properties.Enabled = True
            wuiBotonesAcciones.Buttons(3).Properties.Enabled = True
            wuiBotonesAcciones.Buttons(4).Properties.Enabled = True
            wuiBotonesAcciones.Buttons(5).Properties.Enabled = True
            glueIdTipoROC.EditValue = -1
            glueIdTipoROC.Properties.ReadOnly = True
            teTROC.Properties.ReadOnly = True
            teTROC.Enabled = True
            'teTROC.EditValue = "0.00"
            teTROCD.Properties.ReadOnly = True
            teTROCD.Enabled = True
            'teTROCD.EditValue = "0.00"
        ElseIf cbTROC.EditValue = "" Then
            Exit Sub
        Else
            MsgBox("El ROC ya tiene grabados datos, no se puede cambiar el tipo", vbOKOnly, "Advertencia")
            Exit Sub
        End If
    End Sub

    Private Sub teTROC_EditValueChanged(sender As Object, e As EventArgs) Handles teTROC.EditValueChanged
        tMC.EditValue = Val(teTROC.EditValue) + Val(teRetROC.EditValue)
    End Sub

    Private Sub teRetROC_EditValueChanged(sender As Object, e As EventArgs) Handles teRetROC.EditValueChanged
        tMC.EditValue = Val(teTROC.EditValue) + Val(teRetROC.EditValue)
    End Sub

    Private Sub teTROCD_EditValueChanged(sender As Object, e As EventArgs) Handles teTROCD.EditValueChanged
        teMD.EditValue = Val(teTROCD.EditValue) + Val(teRetROCD.EditValue)
    End Sub

    Private Sub teRetROCD_EditValueChanged(sender As Object, e As EventArgs) Handles teRetROCD.EditValueChanged
        teMD.EditValue = Val(teTROCD.EditValue) + Val(teRetROCD.EditValue)
    End Sub

    Private Sub cbTROC_Validating(sender As Object, e As CancelEventArgs) Handles cbTROC.Validating
        If tID.EditValue = "" Then
            e.Cancel = False
        Else
            e.Cancel = True
        End If
    End Sub

    Private Function ValidaReferencia() As Boolean
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("Select Coalesce(ROC,'')
                                                 From caROC Where id_empresa = {0} And 
                                                 ROC = '{1}';", IdEmpresa, tROC.EditValue), "VerificaROC")
            If ds.Tables(0).Rows.Count = 0 Then
                Return False
            Else
                If ds.Tables(0).Rows(0).Item(0) = "" Then
                    Return False
                Else
                    Return True
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            Return False
        End Try
    End Function

    Private Sub sbFPC_Click(sender As Object, e As EventArgs) Handles sbFPC.Click
        Dim dFP As New xfcaROCDFP

        Try
            If cbTROC.EditValue = "ROC LOCAL" Or cbTROC.EditValue = "ROC X ANTICIPO" Then
                If glueIdTipoROC.EditValue Is Nothing Then
                    MsgBox("No se puede grabar este ROC LOCAL o X ANTICIPO sino se selecciona el tipo de pago, por favor verifique", vbOKOnly, "Advertencia")
                    Exit Sub
                Else
                    If glueIdTipoROC.EditValue <= 0 Then
                        MsgBox("No se puede grabar este ROC LOCAL o X ANTICIPO sino se selecciona el tipo de pago, por favor verifique", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                End If
            End If

            If (tDescripcion.EditValue = String.Empty Or tDescripcion.EditValue = "") And (cbTROC.EditValue = "ROC LOCAL" Or cbTROC.EditValue = "ROC X ANTICIPO") Then
                MsgBox("No se puede continuar si no se especifica un concepto para el ROC primero", vbOKOnly, "Advertencia")
                tDescripcion.Select()
                Exit Sub
            End If

            If VerificaROCPV() = 0 And (tROC.EditValue = "" Or tROC.EditValue = String.Empty) Then
                MsgBox("Es necesario especificar el número de ROC para continuar ya que no esta controlado por el sistema", vbOKOnly, "Validación")
                tROC.Select()
                Exit Sub
            End If

            If ValidaReferencia() And Val(tID.EditValue) = 0 Then
                MsgBox("El número de ROC que se ha digitado ya existe en la base de datos, por favor verifique", vbOKOnly, "Advertencia")
                Exit Sub
            End If

            If Val(tMC.EditValue) > 0 Then
                If Val(tID.EditValue) = 0 Then
                    GuardarROC()
                End If

                dFP.teIdROC.EditValue = Val(tID.EditValue)
                dFP.teROC.EditValue = tROC.EditValue
                dFP.teIdCliente.EditValue = glueCliente.EditValue
                dFP.teNC.EditValue = glueCliente.GetSelectedDataRow("Razon Social")
                dFP.vROCC = Val(teTROC.EditValue)
                dFP.tTCO.EditValue = BuscarTC()
                dFP.tTCV.EditValue = BuscarTC()
                dFP.MonedaPago = "C$"
                dFP.IdPuntoVenta = gluePV.EditValue
                dFP.ShowDialog()
            Else
                MsgBox("No se puede detallar forma de pago si el valor en córdobas es igual a cero", vbOKOnly, "Advertencia")
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbFPD_Click(sender As Object, e As EventArgs) Handles sbFPD.Click
        Dim dFP As New xfcaROCDFP

        Try
            If cbTROC.EditValue = "ROC LOCAL" Or cbTROC.EditValue = "ROC X ANTICIPO" Then
                If glueIdTipoROC.EditValue Is Nothing Then
                    MsgBox("No se puede grabar este ROC LOCAL o X ANTICIPO sino se selecciona el tipo de pago, por favor verifique", vbOKOnly, "Advertencia")
                    Exit Sub
                Else
                    If glueIdTipoROC.EditValue <= 0 Then
                        MsgBox("No se puede grabar este ROC LOCAL o X ANTICIPO sino se selecciona el tipo de pago, por favor verifique", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                End If
            End If

            If (tDescripcion.EditValue = String.Empty Or tDescripcion.EditValue = "") And (cbTROC.EditValue = "ROC LOCAL" Or cbTROC.EditValue = "ROC X ANTICIPO") Then
                MsgBox("No se puede continuar si no se especifica un concepto para el ROC primero", vbOKOnly, "Advertencia")
                tDescripcion.Select()
                Exit Sub
            End If

            If VerificaROCPV() = 0 And (tROC.EditValue = "" Or tROC.EditValue = String.Empty) Then
                MsgBox("Es necesario especificar el número de ROC para continuar ya que no esta controlado por el sistema", vbOKOnly, "Validación")
                tROC.Select()
                Exit Sub
            End If

            If ValidaReferencia() And Val(tID.EditValue) = 0 Then
                MsgBox("El número de ROC que se ha digitado ya existe en la base de datos, por favor verifique", vbOKOnly, "Advertencia")
                Exit Sub
            End If

            If Val(teMD.EditValue) > 0 Then
                If Val(tID.EditValue) = 0 Then
                    GuardarROC()
                End If

                dFP.teIdROC.EditValue = Val(tID.EditValue)
                dFP.teROC.EditValue = tROC.EditValue
                dFP.teIdCliente.EditValue = glueCliente.EditValue
                dFP.teNC.EditValue = glueCliente.GetSelectedDataRow("Razon Social")
                dFP.vROCD = Val(teTROCD.EditValue) 'Val(teMD.EditValue)
                dFP.tTCO.EditValue = BuscarTC()
                dFP.tTCV.EditValue = BuscarTC()
                dFP.MonedaPago = "USD$"
                dFP.IdPuntoVenta = gluePV.EditValue
                dFP.ShowDialog()
            Else
                MsgBox("No se puede detallar forma de pago si el valor en dólares es igual a cero", vbOKOnly, "Advertencia")
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueCliente_EditValueChanged(sender As Object, e As EventArgs) Handles glueCliente.EditValueChanged
        If glueCliente.EditValue Is Nothing Then
            teClienteContado.EditValue = String.Empty
        Else
            If glueCliente.EditValue <= 0 Then
                teClienteContado.EditValue = String.Empty
            Else
                teClienteContado.EditValue = glueCliente.GetSelectedDataRow("Razon Social")
                If cbTROC.EditValue = "ROC LOCAL" Then
                    teClienteContado.Properties.ReadOnly = False
                Else
                    teClienteContado.Properties.ReadOnly = True
                End If
            End If
        End If
    End Sub

    Private Function VerificaROCPV() As Integer
        Dim ds As New DataSet

        Try
            If gluePV.EditValue Is Nothing Then
                Return 0
            Else
                If gluePV.EditValue <= 0 Then
                    Return 0
                Else
                    ds = objnFG.Consultas(String.Format("Select Coalesce([Longitud ROC],0)
                                                 From faPuntoVenta Where id_empresa = {0} 
                                                 And IdPuntoVenta = {1};", IdEmpresa, gluePV.EditValue), "Validacion")
                    Return ds.Tables(0).Rows(0).Item(0)
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            Return 0
        End Try
    End Function
End Class