Imports DevExpress
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraEditors

Public Class xfIngresosCaja
    Dim objnFG As New nFuncionesGenerales
    Dim objnIng As New NcaIngresos
    Dim objeIng As New ecaIngresos
    Dim objeIngPago As New ecaIngresosPago
    Dim objeIngVuelto As New ecaIngresosVuelto

    Dim Crear As Boolean = False

    Dim FechaAux As String

    Private Sub CargarAP()
        ModuloAccesado = 8
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        Try
            gcMaestro.Enabled = Not Opc
            gcDetalle.Enabled = Not Opc
            sbCrear.Enabled = Opc
            sbImprimir.Enabled = Opc
            sbSalir.Enabled = Opc
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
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
            objnFG.ConsultaEspecial(dsm, String.Format("Select Q1.[Id Ingreso],Q1.Fecha,Q1.[Valor Ingreso],Q1.[Id Tipo Ingreso],Q3.Descripcion,Q1.IdCliente,Q2.[Razon Social],Q1.Documento,Q1.Concepto,Q1.Aplicado From caIngresos As Q1 " &
                                                       "Inner Join [ciClientes-Rentas] As Q2 On Q1.IdCliente = Q2.IdCliente And Q2.id_empresa = {2} " &
                                                       "Inner Join [caTipo Ingreso] As Q3 On Q1.[Id Tipo Ingreso] = Q3.[Id Tipo Ingreso] And Q3.id_empresa = {2} " &
                                                       "Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And Q1.id_empresa = {2} Order By Q1.Fecha", Fi, Ff, IdEmpresa), "Ingresos")
            If dsm.Tables("Ingresos").Rows.Count > 0 Then

                objnFG.ConsultaEspecial(dsm, String.Format("Select Q1.[Id Ingreso],Q1.Id,Q1.Moneda,Q1.Denominacion,Q1.Cantidad,Q1.[Valor Cordobas] " &
                                        "From [caIngresos Pago] As Q1 Where Q1.[Valor Cordobas] > 0 And Q1.[Valor Dolares] = 0 " &
                                        "Q1.id_empresa = {0}", IdEmpresa), "IngresosPagoCordobas")

                dsm.Relations.Add("Ingresos-Cordobas", dsm.Tables("Ingresos").Columns("Id Ingreso"), dsm.Tables("IngresosPagoCordobas").Columns("Id Ingreso"), False)

                objnFG.ConsultaEspecial(dsm, String.Format("Select Q1.[Id Ingreso],Q1.Id,Q1.Moneda,Q1.Denominacion,Q1.Cantidad,Q1.[Valor Dolares] " &
                                        "From [caIngresos Pago] As Q1 Where Q1.[Valor Cordobas] = 0 And Q1.[Valor Dolares] > 0 " &
                                        "Q1.id_empresa = {0}", IdEmpresa), "IngresosPagoDolares")

                dsm.Relations.Add("Ingresos-Dolares", dsm.Tables("Ingresos").Columns("Id Ingreso"), dsm.Tables("IngresosPagoDolares").Columns("Id Ingreso"), False)

                objnFG.ConsultaEspecial(dsm, String.Format("Select Q1.[Id Ingreso],Q1.Id,Q1.Moneda,Q1.Denominacion,Q1.Cantidad,Q1.[Vuelto Cordobas] " &
                                        "From [caIngresos Vuelto] As Q1 Where Q1.[Vuelto Cordobas] > 0 And Q1.[Vuelto Dolares] = 0 " &
                                        "Q1.id_empresa = {0}", IdEmpresa), "IngresosVueltoCordobas")

                dsm.Relations.Add("Ingresos-Vuelto-Cordobas", dsm.Tables("Ingresos").Columns("Id Ingreso"), dsm.Tables("IngresosVueltoCordobas").Columns("Id Ingreso"), False)

                objnFG.ConsultaEspecial(dsm, String.Format("Select Q1.[Id Ingreso],Q1.Id,Q1.Moneda,Q1.Denominacion,Q1.Cantidad,Q1.[Vuelto Dolares] " &
                                        "From [caIngresos Vuelto] As Q1 Where Q1.[Vuelto Cordobas] = 0 And Q1.[Vuelto Dolares] > 0 " &
                                        "Q1.id_empresa = {0}", IdEmpresa), "IngresosVueltoDolares")

                dsm.Relations.Add("Ingresos-Vuelto-Dolares", dsm.Tables("Ingresos").Columns("Id Ingreso"), dsm.Tables("IngresosVueltoDolares").Columns("Id Ingreso"), False)

                gcRegistros.DataSource = dsm.Tables("Ingresos")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvDetalle.OptionsView.ColumnAutoWidth = False
                gvRegistros.BestFitColumns()
                gvDetalle.BestFitColumns()
                gvRegistros.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
            End If
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
        End Try
    End Sub

    Private Sub sbSalir_Click(sender As Object, e As EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub xfIngresos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            CargarAP()
            Habilitar(True)
            ActualizarAP()
            Me.Text = "Registro de Ingresos, Id Empresa: " & IdEmpresa & " - " & RazonSocial
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbCargar_Click(sender As Object, e As EventArgs) Handles sbCargar.Click
        Try
            ActualizarAP()
            ModuloAccesado = 8
            CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarAuxiliares()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("Select q1.IdEquipoProducto,q1.Descripcion,q1.IdInventario,q1.IdVenta,Q2.Descripcion as Bodega From ciCatalogoEP " &
                                  "As Q1 inner join ciBodegas as q2 on q1.IdBodegaPermanente = q2.IdBodega And Q2.id_empresa = {0} " &
                                  "Where  Q1.Activa = 1 and Q1.transaccional = 1 And Q1.id_empresa = {0} And Q1.IdEquipoProducto NOT IN " &
                                  "(Select ID FROM ciEntradasDetalle Where Anulada = 0 And Aplicada = 1 And id_empresa = {0}) And Q1.EsActivo = 1 " &
                                  "UNION Select q1.IdEquipoProducto,q1.Descripcion,q1.IdInventario,q1.IdVenta,Q2.Descripcion as Bodega From ciCatalogoEP As Q1 " &
                                  "inner join ciBodegas as q2 on q1.IdBodegaPermanente = Q2.IdBodega And Q2.id_empresa = {0} Where Q1.Activa = 1 and " &
                                  "Q1.Transaccional = 1  And Q1.EsActivo = 0 And Q1.id_empresa = {0}", IdEmpresa), "Equipos")
            riglueEquipos.View.Columns.Clear()
            riglueEquipos.View.OptionsView.ColumnAutoWidth = False
            riglueEquipos.DataSource = ds.Tables(0)
            riglueEquipos.ValueMember = "IdEquipoProducto"
            riglueEquipos.DisplayMember = "Descripcion"
            riglueEquipos.PopupFormSize = New Size(400, 200)
            riglueEquipos.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select IdCliente,[RUC-Cedula],[Razon Social],Direccion,Telefono,Celular From [ciClientes-Rentas] " &
                                  "Where id_empresa = {0}", IdEmpresa), "Clientes")

            gluevClientes.Columns.Clear()
            gluevClientes.OptionsView.ColumnAutoWidth = False
            glueClientes.Properties.DataSource = ds.Tables(0)
            glueClientes.Properties.ValueMember = "IdCliente"
            glueClientes.Properties.DisplayMember = "Razon Social"
            glueClientes.Properties.PopupFormSize = New Size(400, 200)
            glueClientes.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select [Id Tipo Ingreso], Descripcion From [caTipo Ingreso] Where id_empresa = {0}", IdEmpresa), "TipoIngreso")

            cbTipoEntrada.Properties.Columns.Clear()
            cbTipoEntrada.Properties.DataSource = ds.Tables(0)
            cbTipoEntrada.Properties.DisplayMember = "Descripcion"
            cbTipoEntrada.Properties.ValueMember = "Id Tipo Ingreso"
            cbTipoEntrada.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function ValidarMesCerrado(Fec As Date) As Boolean
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("Select Case When Cerrado Is Null Then 0 Else Cerrado End From cPeriodoFiscal " &
                                                "Where Año = {0} And Mes = {1} And id_empresa = {2}", Year(Fec), Month(Fec), IdEmpresa), "ValidarCierre")
            If ds.Tables(0).Rows(0).Item(0) = 0 Then
                Return False
            Else
                Return True
            End If
        Catch ex As Exception
            Return False
        End Try

    End Function

    Private Sub sbCrear_Click(sender As Object, e As EventArgs) Handles sbCrear.Click
        Try
            Habilitar(False)
            Limpiar()
            teFactura.EditValue = 0
            deFecha.EditValue = Now

            CargarAuxiliares()
            xtcPestañas.SelectedTabPageIndex = 1
            deFecha.Focus()
            Crear = True

            FechaAux = String.Format("{2}/{1}/{0}", Microsoft.VisualBasic.Left(Now(), 2), Microsoft.VisualBasic.Mid(Now(), 4, 2), Microsoft.VisualBasic.Mid(Now(), 7, 4))
            objeIng.IdEmpresa = IdEmpresa
            objeIng.IdIngreso = 0
            objeIng.Fecha = FechaAux
            objeIng.IdTipoIngreso = 0
            objeIng.Documento = ""
            objeIng.Concepto = "REGISTRO DE INGRESOS"
            objeIng.IdCliente = 0
            objeIng.ValorIngreso = 0
            objeIng.TasaCambio = 0
            objeIng.Uc = Usuario

            objnIng.caInicializarIngresos(objeIng)

            tID.Text = objeIng.IdIngreso
            deFecha.EditValue = FechaAux
            tFactura.Text = ""
            teFactura.Text = 0
            cbTipoEntrada.EditValue = -1
            teTC.Text = BuscarTC()
            tDescripcion.Text = "REGISTRO DE INGRESOS"
            glueClientes.EditValue = -1

            deFecha.Enabled = True
            CargarDetalle(Val(tID.Text))
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Limpiar()
        Try
            tID.Text = String.Empty
            deFecha.EditValue = Now
            tDescripcion.Text = String.Empty
            tFactura.Text = String.Empty
            teFactura.Text = String.Empty
            cbTipoEntrada.EditValue = vbNullString
            teTC.Text = String.Empty
            tDescripcion.Text = String.Empty
            gvDetalleEntrada.Columns.Clear()
            gcDetalleEntrada.DataSource = Nothing
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarDetalle(ByVal IdEntrada As Integer)
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("Select Id,Moneda,Denominacion,Cantidad,[Valor Cordobas] From [caIngresos Pago] " &
                                                "Where [Id Ingreso] = {0} And Moneda = 'Cordoba' And id_empresa = {1}", IdEntrada, IdEmpresa), "Ingreso Pago C")
            gvDetalleEntrada.Columns.Clear()
            gcDetalleEntrada.DataSource = ds.Tables(0)
            gvDetalleEntrada.Columns("Id").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("Moneda").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("Denominacion").OptionsColumn.AllowEdit = False
            gvDetalleEntrada.Columns("Cantidad").Width = 130
            gvDetalleEntrada.Columns("Valor Cordobas").OptionsColumn.AllowEdit = False

            ritCantidad.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
            ritCantidad.Mask.EditMask = "n2"
            gvDetalleEntrada.Columns("Cantidad").ColumnEdit = ritCantidad

            ritVC.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
            ritVC.Mask.EditMask = "n2"
            gvDetalleEntrada.Columns("Valor Cordobas").ColumnEdit = ritVC

            gvDetalleEntrada.OptionsView.ColumnAutoWidth = False

            ds = objnFG.Consultas(String.Format("Select Id,Moneda,Denominacion,Cantidad,[Valor Dolares] From [caIngresos Pago] Where [Id Ingreso] = {0} And Moneda = 'Dolares'", IdEntrada), "Ingreso Pago D")
            gvDolares.Columns.Clear()
            gcDolares.DataSource = ds.Tables(0)
            gvDolares.Columns("Id").OptionsColumn.AllowEdit = False
            gvDolares.Columns("Moneda").OptionsColumn.AllowEdit = False
            gvDolares.Columns("Denominacion").OptionsColumn.AllowEdit = False
            gvDolares.Columns("Cantidad").Width = 130
            gvDolares.Columns("Valor Dolares").OptionsColumn.AllowEdit = False

            ritCantidadD.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
            ritCantidadD.Mask.EditMask = "n2"
            gvDolares.Columns("Cantidad").ColumnEdit = ritCantidadD

            ritVD.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
            ritVD.Mask.EditMask = "n2"
            gvDolares.Columns("Valor Dolares").ColumnEdit = ritVD

            gvDolares.OptionsView.ColumnAutoWidth = False

            ds = objnFG.Consultas(String.Format("Select Id,Moneda,Denominacion,Cantidad,[Vuelto Cordobas] From [caIngresos Vuelto] " &
                                                "Where [Id Ingreso] = {0} And Moneda = 'Cordoba' And id_empresa = {1}", IdEntrada, IdEmpresa), "Ingreso Pago C")
            gvVueltoCordoba.Columns.Clear()
            gcVueltoCordoba.DataSource = ds.Tables(0)
            gvVueltoCordoba.Columns("Id").OptionsColumn.AllowEdit = False
            gvVueltoCordoba.Columns("Moneda").OptionsColumn.AllowEdit = False
            gvVueltoCordoba.Columns("Denominacion").OptionsColumn.AllowEdit = False
            gvVueltoCordoba.Columns("Cantidad").Width = 130
            gvVueltoCordoba.Columns("Vuelto Cordobas").OptionsColumn.AllowEdit = False

            ritCantidad.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
            ritCantidad.Mask.EditMask = "n2"
            gvVueltoCordoba.Columns("Cantidad").ColumnEdit = ritCantidadVC

            ritVC.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
            ritVC.Mask.EditMask = "n2"
            gvVueltoCordoba.Columns("Vuelto Cordobas").ColumnEdit = ritVC

            gvVueltoCordoba.OptionsView.ColumnAutoWidth = False

            ds = objnFG.Consultas(String.Format("Select Id,Moneda,Denominacion,Cantidad,[Vuelto Dolares] From [caIngresos Vuelto] " &
                                                "Where [Id Ingreso] = {0} And Moneda = 'Dolares' And id_empresa = {1}", IdEntrada, IdEmpresa), "Ingreso Pago D")
            gvVueltoDolar.Columns.Clear()
            gcVueltoDolar.DataSource = ds.Tables(0)
            gvVueltoDolar.Columns("Id").OptionsColumn.AllowEdit = False
            gvVueltoDolar.Columns("Moneda").OptionsColumn.AllowEdit = False
            gvVueltoDolar.Columns("Denominacion").OptionsColumn.AllowEdit = False
            gvVueltoDolar.Columns("Cantidad").Width = 130
            gvVueltoDolar.Columns("Vuelto Dolares").OptionsColumn.AllowEdit = False

            ritCantidadD.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
            ritCantidadD.Mask.EditMask = "n2"
            gvVueltoDolar.Columns("Cantidad").ColumnEdit = ritCantidadVD

            ritVD.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
            ritVD.Mask.EditMask = "n2"
            gvVueltoDolar.Columns("Vuelto Dolares").ColumnEdit = ritVD

            gvVueltoDolar.OptionsView.ColumnAutoWidth = False

            gvDetalleEntrada.GroupSummary.Add()
            gvDetalleEntrada.Columns.Item("Cantidad").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Cantidad")
            gvDetalleEntrada.Columns.Item("Valor Cordobas").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Valor Cordobas")

            gvDolares.GroupSummary.Add()
            gvDolares.Columns.Item("Cantidad").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Cantidad")
            gvDolares.Columns.Item("Valor Dolares").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Valor Dolares")

            gvVueltoCordoba.GroupSummary.Add()
            gvVueltoCordoba.Columns.Item("Cantidad").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Cantidad")
            gvVueltoCordoba.Columns.Item("Vuelto Cordobas").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Vuelto Cordobas")

            gvVueltoDolar.GroupSummary.Add()
            gvVueltoDolar.Columns.Item("Cantidad").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Cantidad")
            gvVueltoDolar.Columns.Item("Vuelto Dolares").Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Vuelto Dolares")

            sccDetalleP.SplitterPosition = xtcDetalles.Width / 2
            sccVuelto.SplitterPosition = xtcDetalles.Width / 2

            CalcularVuelto()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbFinalizar_Click(sender As Object, e As EventArgs) Handles sbFinalizar.Click
        Try
            Dim ds As New DataSet
            If MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                deFecha.Focus()
                Exit Sub
            End If

            If Val(teVueltoC.EditValue) = 0 Then
                objnFG.EjecutarComando(String.Format("Update caIngresos Set Aplicado = 1 Where [Id Ingreso] = '{0}'", Val(tID.Text)))
                ActualizarMaestro()
                Habilitar(True)
                Limpiar()
                xtcPestañas.SelectedTabPageIndex = 0
                CargarAP()
                ActualizarAP()
            Else
                MsgBox("El Registro de este Ingreso no se puede finalizar mientras el Vuelto no sea 0, por favor, Verifique", MsgBoxStyle.OkOnly, "Advertencia")
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvDetalleEntrada_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvDetalleEntrada.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub gvDetalleEntrada_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gvDetalleEntrada.RowUpdated
        Try
            If Validar() Then
                objeIng.IdEmpresa = IdEmpresa
                objeIng.IdIngreso = Val(tID.Text)
                objeIng.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                objeIng.IdTipoIngreso = cbTipoEntrada.EditValue
                objeIng.Documento = tFactura.Text
                objeIng.Concepto = tDescripcion.Text
                objeIng.ValorIngreso = Val(teFactura.Text)
                objeIng.TasaCambio = Val(teTC.Text)
                objeIng.IdCliente = glueClientes.EditValue
                objeIngPago.Id = gvDetalleEntrada.GetFocusedRowCellValue("Id")
                objeIngPago.Moneda = gvDetalleEntrada.GetFocusedRowCellValue("Moneda")
                objeIngPago.Denominacion = gvDetalleEntrada.GetFocusedRowCellValue("Denominacion")
                objeIngPago.Cantidad = gvDetalleEntrada.GetFocusedRowCellValue("Cantidad")
                objeIng.Uc = Usuario

                objnIng.CaIngresos(objeIng, objeIngPago)
                tID.Text = objeIng.IdIngreso
                CargarDetalle(Val(tID.Text))
                CalcularVuelto()
            Else
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            CargarDetalle(Val(tID.Text))
        End Try
    End Sub

    Private Sub gvDetalleEntrada_ValidateRow(sender As Object, e As ValidateRowEventArgs) Handles gvDetalleEntrada.ValidateRow
        Try
            Dim Vista As XtraGrid.Views.Grid.GridView = CType(sender, XtraGrid.Views.Grid.GridView)
            Dim cCantidad As GridColumn = Vista.Columns("Cantidad")

            Dim vCantidad As Double = CType(Vista.GetRowCellValue(e.RowHandle, cCantidad), Double)

            If Val(Vista.GetRowCellValue(e.RowHandle, cCantidad)) < 0 Then
                e.Valid = False
                Vista.SetColumnError(cCantidad, "La cantidad a ingresar debe ser mayor o igual que cero, por favor verifique")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If Me.tDescripcion.Text = vbNullString Then
            Me.acMensajes.Show(Me, "Nuevo Mensaje", "La Descripción del Ingreso es un campo obligatorio, por favor ingresar información válida")
            Validar = False
            Me.tDescripcion.Focus()
        ElseIf glueClientes.EditValue = -1 Then
            Me.acMensajes.Show(Me, "Nuevo Mensaje", "Debe seleccionar el Cliente para esta transacción")
            Validar = False
            Me.glueClientes.Focus()
        ElseIf Val(teFactura.EditValue) <= 0 Then
            Me.acMensajes.Show(Me, "Mensaje de Validacion", "Debe digitar un Valor mayor a 0 para poder continuar")
            Validar = False
            teFactura.Focus()
        ElseIf cbTipoEntrada.EditValue = -1 Then
            Me.acMensajes.Show(Me, "Nuevo Mensaje", "Debe seleccionar el Tipo de Ingreso para esta transacción")
            Validar = False
            Me.cbTipoEntrada.Focus()
        ElseIf Val(teTC.EditValue) <= 0 Then
            Me.acMensajes.Show(Me, "Nuevo Mensaje", "Por favor debe Ingresar el Tipo de Cambio para la Fecha del Ingreso antes de continuar")
            Validar = False
            deFecha.Focus()
        ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
            Validar = False
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            deFecha.Focus()
        End If
    End Function

    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
        Try
            If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                deFecha.Focus()
                Exit Sub
            End If

            If gvRegistros.GetFocusedRowCellValue("Aplicado") = True Then
                MsgBox("Este Ingreso ya fue Finalizado y no puede ser modificado", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            Habilitar(False)
            Limpiar()
            CargarAuxiliares()
            xtcPestañas.SelectedTabPageIndex = 1
            deFecha.Focus()
            Crear = False

            FechaAux = String.Format("{2}/{1}/{0}", Microsoft.VisualBasic.Left(gvRegistros.GetFocusedRowCellValue("Fecha"), 2), Microsoft.VisualBasic.Mid(gvRegistros.GetFocusedRowCellValue("Fecha"), 4, 2), Microsoft.VisualBasic.Mid(gvRegistros.GetFocusedRowCellValue("Fecha"), 7, 4))
            deFecha.EditValue = FechaAux
            tID.Text = gvRegistros.GetFocusedRowCellValue("Id Ingreso")
            cbTipoEntrada.EditValue = gvRegistros.GetFocusedRowCellValue("Id Tipo Ingreso")
            tFactura.Text = gvRegistros.GetFocusedRowCellValue("Documento")
            teFactura.EditValue = gvRegistros.GetFocusedRowCellValue("Valor Ingreso")
            teTC.EditValue = gvRegistros.GetFocusedRowCellValue("Tasa Cambio")
            tDescripcion.Text = gvRegistros.GetFocusedRowCellValue("Concepto")
            glueClientes.EditValue = gvRegistros.GetFocusedRowCellValue("IdCliente")

            deFecha.Enabled = False
            CargarDetalle(Val(tID.Text))
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    'Private Sub sbImprimir_Click(sender As Object, e As EventArgs) Handles sbImprimir.Click
    '    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
    '    Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
    '    Dim Informe As New xrEntradas() With {.DataSource = Nothing}

    '    If gvRegistros.GetFocusedRowCellValue("IdEntrada") = Nothing Then
    '        Informe.DataSource = objnEnt.ImprimirEntradas("")
    '    Else
    '        Informe.DataSource = objnEnt.ImprimirEntradas(gvRegistros.GetFocusedRowCellValue("IdEntrada"))
    '    End If

    '    If Informe.RowCount > 0 Then
    '        Dim Reporte As New xfReportes
    '        Informe.Margins = Margenes
    '        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
    '        Informe.CreateDocument()
    '        Reporte.WindowState = FormWindowState.Maximized
    '        DialogodeEspera.Close()
    '        Reporte.ShowDialog()
    '    Else
    '        DialogodeEspera.Close()
    '        acMensajes.Show(Me, "Nuevo Mensaje", "No hay datos que imprimir")
    '    End If
    'End Sub

    Private Sub sbRefrescarProductos_Click(sender As Object, e As EventArgs) Handles sbRefrescarProductos.Click
        Try
            If MsgBox("Al Cancelar procederá a Eliminar los Detalles y Pagos realizados, hasta el momento", vbYesNo, "Advertencia") = vbYes Then
                objnFG.EjecutarComando(String.Format("Delete From [caIngresos Pago] Where [Id Ingreso] = {0} And id_empresa = {1}; " &
                                                     "Delete From [caIngresos Vuelto] Where [Id Ingreso] = {0} And id_empresa = {1}; " &
                                                     "Delete From caIngresos Where [Id Ingreso] = {0} And id_empresa = {1};", Val(tID.Text), IdEmpresa))
                Habilitar(True)
                Limpiar()
                xtcPestañas.SelectedTabPageIndex = 0
                CargarAP()
                ActualizarAP()
                Crear = False
            Else
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Try
            Dim v As New GridView
            v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
            v.OptionsView.ColumnAutoWidth = False
            v.BestFitColumns()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    'Private Sub sbDesaplicar_Click(sender As Object, e As EventArgs)
    '    If ValidarMesCerrado(gvRegistros.GetFocusedRowCellValue("Fecha")) Then
    '        MsgBox("El mes contable de la Fecha de Entrada esta cerrado, por favor ingresar la transacción en una fecha posterior", MsgBoxStyle.OkOnly, "Advertencia")
    '        Exit Sub
    '    End If
    '    If gvRegistros.GetFocusedRowCellValue("Aplicada") = True Or gvRegistros.GetFocusedRowCellValue("Anulada") = True Then
    '        Try
    '            objnFG.EjecutarComando(String.Format("Execute spDesaplicarEntradas '{0}','{1}'", gvRegistros.GetFocusedRowCellValue("IdEntrada"), Usuario))
    '            acMensajes.Show(Me, "Nuevo Mensaje", "Operación Realizada con Exito")
    '            ActualizarAP()
    '        Catch ex As Exception
    '            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
    '        End Try
    '    Else
    '        acMensajes.Show(Me, "Mensaje de Validacion", "No se puede desaplicar la entrada porque no esta Aplicada o esta Anulada")
    '    End If
    'End Sub

    Private Sub ActualizarMaestro()
        'Dim Ff As String = String.Format("{0}/{1}/{2}", Format(Year(deFechaFactura.EditValue), "0000"), Format(Month(deFechaFactura.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaFactura.EditValue), "00"))
        'objnFG.EjecutarComando(String.Format("Update ciEntradas Set Fecha = '{2}',[Numero Referencia] = '{0}',[Orden Compra] = '{1}',[Fecha Factura] = '{2}',Descripcion = '{3}',IdProveedor = '{4}',IdBodega = {5}, um = '{6}', [Tipo Entrada] = '{8}', Credito = {9}, [Dias Credito] = {10}, [Recibido Por] = '{11}' Where IdEntrada = '{7}'", tReferencia.Text, teOC.Text, Ff, tDescripcion.Text, glueProveedor.EditValue.ToString, glueBodegaM.EditValue, Usuario, tID.Text, cbTipoEntrada.EditValue, IIf(ceActivo.Checked = True, 1, 0), tDCredito.EditValue, teRecibidoPor.Text))
    End Sub

    'Private Sub sbVistaPrevia_Click(sender As Object, e As EventArgs)
    '    If tID.Text = String.Empty Or tID.Text = "Esperando..." Then
    '        acMensajes.Show(Me, "Mensaje de Validación", "No se puede visualizar la transacción ya que no se ha grabado aun, por favor verifique y grabe al menos un registro para poder continuar")
    '        Exit Sub
    '    End If
    '    Dim DialogodeEspera As New WaitDialogForm("Procesando datos para el informe", "Por favor, espere ¡¡¡")
    '    Dim Margenes As New System.Drawing.Printing.Margins(50, 50, 50, 50)
    '    Dim Informe As New xrEntradas() With {.DataSource = Nothing}

    '    Informe.DataSource = objnEnt.ImprimirEntradas(tID.Text)

    '    If Informe.RowCount > 0 Then
    '        Dim Reporte As New xfReportes
    '        Informe.Margins = Margenes
    '        Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem
    '        Informe.CreateDocument()
    '        Reporte.WindowState = FormWindowState.Maximized
    '        DialogodeEspera.Close()
    '        Reporte.ShowDialog()
    '    Else
    '        DialogodeEspera.Close()
    '        acMensajes.Show(Me, "Nuevo Mensaje", "No hay datos que imprimir")
    '    End If
    'End Sub

    'Private Sub deFechaFactura_EditValueChanged(sender As Object, e As EventArgs)
    '    deFecha.EditValue = deFechaFactura.EditValue
    'End Sub

    Private Function BuscarTC() As Double
        Dim ds As New DataSet
        Dim Fecha As String
        Try
            deFecha.EditValue = IIf(deFecha.EditValue = Nothing, Now, deFecha.EditValue)
            Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
            ds = objnFG.Consultas(String.Format("Select Case When ValorCompra Is Null Then 0 Else ValorCompra End From cTasaCambio Where Fecha = '{0}'", Fecha), "TasaCambio")
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
        End Try
        If ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item(0)
        Else
            Return 0
        End If

    End Function

    Private Sub gvDolares_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvDolares.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub gvDolares_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gvDolares.RowUpdated
        Try
            If Validar() Then
                objeIng.IdEmpresa = IdEmpresa
                objeIng.IdIngreso = Val(tID.Text)
                objeIng.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                objeIng.IdTipoIngreso = cbTipoEntrada.EditValue
                objeIng.Documento = tFactura.Text
                objeIng.Concepto = tDescripcion.Text
                objeIng.ValorIngreso = Val(teFactura.Text)
                objeIng.TasaCambio = Val(teTC.Text)
                objeIng.IdCliente = glueClientes.EditValue
                objeIngPago.Id = gvDolares.GetFocusedRowCellValue("Id")
                objeIngPago.Moneda = gvDolares.GetFocusedRowCellValue("Moneda")
                objeIngPago.Denominacion = gvDolares.GetFocusedRowCellValue("Denominacion")
                objeIngPago.Cantidad = gvDolares.GetFocusedRowCellValue("Cantidad")
                objeIng.Uc = Usuario

                objnIng.CaIngresos(objeIng, objeIngPago)
                tID.Text = objeIng.IdIngreso
                CargarDetalle(Val(tID.Text))
                CalcularVuelto()
            Else
                'MsgBox("No existe el Tipo de Cambio paralelo para el día, por favor ingreselo y vuelva a intentarlo")
                Exit Sub
            End If
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
            CargarDetalle(Val(tID.Text))
        End Try
    End Sub

    Private Sub gvDolares_ValidateRow(sender As Object, e As ValidateRowEventArgs) Handles gvDolares.ValidateRow
        Dim Vista As XtraGrid.Views.Grid.GridView = CType(sender, XtraGrid.Views.Grid.GridView)
        Dim cCantidad As GridColumn = Vista.Columns("Cantidad")

        Dim vCantidad As Double = CType(Vista.GetRowCellValue(e.RowHandle, cCantidad), Double)

        If Val(Vista.GetRowCellValue(e.RowHandle, cCantidad)) < 0 Then
            e.Valid = False
            Vista.SetColumnError(cCantidad, "La cantidad a ingresar debe ser mayor o igual que cero, por favor verifique")
        End If
    End Sub

    Private Sub gvVueltoCordoba_ValidateRow(sender As Object, e As ValidateRowEventArgs) Handles gvVueltoCordoba.ValidateRow
        Dim Vista As XtraGrid.Views.Grid.GridView = CType(sender, XtraGrid.Views.Grid.GridView)
        Dim cCantidad As GridColumn = Vista.Columns("Cantidad")

        Dim vCantidad As Double = CType(Vista.GetRowCellValue(e.RowHandle, cCantidad), Double)

        If Val(Vista.GetRowCellValue(e.RowHandle, cCantidad)) < 0 Then
            e.Valid = False
            Vista.SetColumnError(cCantidad, "La cantidad a ingresar debe ser mayor o igual que cero, por favor verifique")
        End If
    End Sub

    Private Sub gvVueltoCordoba_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gvVueltoCordoba.RowUpdated
        Try
            If Validar() Then
                objeIng.IdEmpresa = IdEmpresa
                objeIng.IdIngreso = Val(tID.Text)
                objeIng.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                objeIng.IdTipoIngreso = cbTipoEntrada.EditValue
                objeIng.Documento = tFactura.Text
                objeIng.Concepto = tDescripcion.Text
                objeIng.ValorIngreso = Val(teFactura.Text)
                objeIng.TasaCambio = Val(teTC.Text)
                objeIng.IdCliente = glueClientes.EditValue
                objeIngVuelto.Id = gvVueltoCordoba.GetFocusedRowCellValue("Id")
                objeIngVuelto.Moneda = gvVueltoCordoba.GetFocusedRowCellValue("Moneda")
                objeIngVuelto.Denominacion = gvVueltoCordoba.GetFocusedRowCellValue("Denominacion")
                objeIngVuelto.Cantidad = gvVueltoCordoba.GetFocusedRowCellValue("Cantidad")
                objeIng.Uc = Usuario

                objnIng.CaIngresosVuelto(objeIng, objeIngVuelto)
                tID.Text = objeIng.IdIngreso
                CargarDetalle(Val(tID.Text))
                CalcularVuelto()
            Else
                'MsgBox("No existe el Tipo de Cambio paralelo para el día, por favor ingreselo y vuelva a intentarlo")
                Exit Sub
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
            CargarDetalle(Val(tID.Text))
        End Try
    End Sub

    Private Sub gvVueltoCordoba_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvVueltoCordoba.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub gvVueltoDolar_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gvVueltoDolar.RowUpdated
        Try
            If Validar() Then
                objeIng.IdEmpresa = IdEmpresa
                objeIng.IdIngreso = Val(tID.Text)
                objeIng.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
                objeIng.IdTipoIngreso = cbTipoEntrada.EditValue
                objeIng.Documento = tFactura.Text
                objeIng.Concepto = tDescripcion.Text
                objeIng.ValorIngreso = Val(teFactura.Text)
                objeIng.TasaCambio = Val(teTC.Text)
                objeIng.IdCliente = glueClientes.EditValue
                objeIngVuelto.Id = gvVueltoDolar.GetFocusedRowCellValue("Id")
                objeIngVuelto.Moneda = gvVueltoDolar.GetFocusedRowCellValue("Moneda")
                objeIngVuelto.Denominacion = gvVueltoDolar.GetFocusedRowCellValue("Denominacion")
                objeIngVuelto.Cantidad = gvVueltoDolar.GetFocusedRowCellValue("Cantidad")
                objeIng.Uc = Usuario

                objnIng.CaIngresosVuelto(objeIng, objeIngVuelto)
                tID.Text = objeIng.IdIngreso
                CargarDetalle(Val(tID.Text))
                CalcularVuelto()
            Else
                'MsgBox("No existe el Tipo de Cambio paralelo para el día, por favor ingreselo y vuelva a intentarlo")
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            CargarDetalle(Val(tID.Text))
        End Try
    End Sub

    Private Sub gvVueltoDolar_ValidateRow(sender As Object, e As ValidateRowEventArgs) Handles gvVueltoDolar.ValidateRow
        Dim Vista As XtraGrid.Views.Grid.GridView = CType(sender, XtraGrid.Views.Grid.GridView)
        Dim cCantidad As GridColumn = Vista.Columns("Cantidad")

        Dim vCantidad As Double = CType(Vista.GetRowCellValue(e.RowHandle, cCantidad), Double)

        If Val(Vista.GetRowCellValue(e.RowHandle, cCantidad)) < 0 Then
            e.Valid = False
            Vista.SetColumnError(cCantidad, "La cantidad a ingresar debe ser mayor o igual que cero, por favor verifique")
        End If
    End Sub

    Private Sub gvVueltoDolar_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvVueltoDolar.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub CalcularVuelto()
        Try
            Dim ds As New DataSet
            Dim VC As Double
            Dim VD As Double

            ds = objnFG.Consultas(String.Format("Select SUM([Valor Cordobas]),SUM([Valor Dolares]),(Select SUM([Vuelto Cordobas]) From [caIngresos Vuelto] Where [Id Ingreso] = {0}),(Select SUM([Vuelto Dolares]) From [caIngresos Vuelto] Where [Id Ingreso] = {0}) From [caIngresos Pago] Where [Id Ingreso] = {0}", Val(tID.Text)), "Vuelto")
            VC = Val(teFactura.EditValue) - ds.Tables(0).Rows(0).Item(0) + ds.Tables(0).Rows(0).Item(2) - (ds.Tables(0).Rows(0).Item(1) * Val(teTC.EditValue))
            VD = ((Val(teFactura.EditValue) / Val(teTC.EditValue)) - ds.Tables(0).Rows(0).Item(1)) + ds.Tables(0).Rows(0).Item(3)
            teVueltoC.Text = Math.Round(VC, 4)
            teVueltoD.Text = Math.Round(VD, 4)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub teFactura_EditValueChanged(sender As Object, e As EventArgs) Handles teFactura.EditValueChanged
        Try
            If Val(teFactura.EditValue) <> 0 Then
                CalcularVuelto()
                teTC.EditValue = BuscarTC()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub deFecha_LostFocus(sender As Object, e As EventArgs) Handles deFecha.LostFocus
        Try
            If ValidarMesCerrado(deFecha.EditValue) = True Then
                MsgBox("El mes contable de la Fecha de Entrada esta cerrado, por favor ingresar la transacción en una fecha posterior", MsgBoxStyle.OkOnly, "Advertencia")
                Habilitar(True)
                Limpiar()
                xtcPestañas.SelectedTabPageIndex = 0
                CargarAP()
                ActualizarAP()
                Crear = False
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueClientes_Popup(sender As Object, e As EventArgs) Handles glueClientes.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub RepositoryItemGridLookUpEdit1_Popup(sender As Object, e As EventArgs) Handles RepositoryItemGridLookUpEdit1.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub RepositoryItemGridLookUpEdit2_Popup(sender As Object, e As EventArgs) Handles RepositoryItemGridLookUpEdit2.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub RepositoryItemGridLookUpEdit3_Popup(sender As Object, e As EventArgs) Handles RepositoryItemGridLookUpEdit3.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub RepositoryItemGridLookUpEdit4_Popup(sender As Object, e As EventArgs) Handles RepositoryItemGridLookUpEdit4.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub RepositoryItemGridLookUpEdit5_Popup(sender As Object, e As EventArgs) Handles RepositoryItemGridLookUpEdit5.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub RepositoryItemGridLookUpEdit6_Popup(sender As Object, e As EventArgs) Handles RepositoryItemGridLookUpEdit6.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class