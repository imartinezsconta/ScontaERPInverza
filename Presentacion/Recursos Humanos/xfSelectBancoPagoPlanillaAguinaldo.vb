Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.Data
Imports Entidades
Imports Negocio
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress
Imports DevExpress.XtraGrid.Columns

Public Class xfSelectBancoPagoPlanillaAguinaldo
    Dim objeDocumentos As New eDocumentos
    Dim objeDocumentosD As New eDocumentosD
    Dim ObjnDocumentos As New nDocumentosBancos
    Dim objnFG As New nFuncionesGenerales
    Dim columnaModifica As String
    Dim dsp As New DataSet
    Dim strCuentaPlanilla As String = ""
    Dim strNombreCuentaPlanilla As String = ""
    Dim CP As Boolean = False
    Dim ColumnaModificada As String = String.Empty
    Public tasaCambioFM As Double = 0.0000
    Dim FechaInicio As Date
    Dim FechaFin As Date

    Public sIdDoc As String

    Private Sub CargarAuxiliares()
        Dim ds As New DataSet

        Try
            ds = objnFG.Consultas(String.Format("Select Q1.IdBanco,
                                                        Q1.IdCuenta,
                                                        Q2.[Nombre Banco],
                                                        Q1.[Nombre de Cuenta],
                                                        Q1.NoCuenta,
                                                        Q1.CuentaContable,
                                                        Q3.Descripcion As NombreCuenta,
                                                        Q1.ME as MonedaExtranjera,
                                                        Q1.SaldoInicial,
                                                        Q1.NoCheque 
                                                From bcBancosDetalles As Q1 
                                                Inner Join bcBancos As Q2 On Q1.IdBanco = Q2.IdBanco And Q2.id_empresa = {0} 
                                                Inner Join cCatalogoContable As Q3 On Q1.CuentaContable = Q3.Cuenta And Q3.id_empresa = {0}
                                                Where Q1.id_empresa = {0} And Q1.Activa = 1", IdEmpresa), "Bancos")
            gluevBanco.Columns.Clear()
            glueBanco.Properties.DataSource = ds.Tables(0)
            glueBanco.Properties.ValueMember = "CuentaContable"
            glueBanco.Properties.DisplayMember = "Nombre Banco"
            gluevBanco.OptionsView.ColumnAutoWidth = False
            gluevBanco.BestFitColumns()
            glueBanco.Properties.BestFitMode = BestFitMode.BestFitResizePopup

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfSelectBancoPagoPlanillaAguinaldo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Limpiar()
            CargarAuxiliares()

            With Me.glueBanco.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With

            With Me.glueColaborador.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Limpiar()
        glueBanco.EditValue = String.Empty
        tCuentaB.Text = String.Empty
        tCuentaC.Text = String.Empty
        tMoneda.Text = String.Empty
        teMontoPlanilla.EditValue = 0.0000
        tePagoParcial.EditValue = 0.0000
    End Sub

    Private Sub glueBanco_EditValueChanged(sender As Object, e As EventArgs) Handles glueBanco.EditValueChanged
        tCuentaB.Text = gluevBanco.GetFocusedRowCellValue("NoCuenta")
        CuentaC = gluevBanco.GetFocusedRowCellValue("CuentaContable")
        tCuentaC.Text = gluevBanco.GetFocusedRowCellValue("CuentaContable")
        CuentaB = gluevBanco.GetFocusedRowCellValue("NoCuenta")
        Banco = gluevBanco.GetFocusedRowCellValue("Nombre de Cuenta")
        NombreCuenta = gluevBanco.GetFocusedRowCellValue("NombreCuenta")
        IDBanco = gluevBanco.GetFocusedRowCellValue("IdBanco")
        IdCuenta = gluevBanco.GetFocusedRowCellValue("IdCuenta")
        ceCheque.Checked = False
        teMontoPlanilla.EditValue = 0.0000
        tePagoParcial.EditValue = 0.0000
        If gluevBanco.GetFocusedRowCellValue("MonedaExtranjera") = True Then
            tMoneda.Text = "DOLARES"
            Moneda = "DOLARES"
            lciTotalPlanilla.Text = "Total Planilla U$:"
            lciPagoParcial.Text = "Pago a Colaborador U$:"
            tTCP.Properties.ReadOnly = False
        ElseIf gluevBanco.GetFocusedRowCellValue("MonedaExtranjera") = False Then
            tMoneda.Text = "CORDOBAS"
            Moneda = "CORDOBAS"
            lciTotalPlanilla.Text = "Total Planilla C$:"
            lciPagoParcial.Text = "Pago a Colaborador C$:"
            tTCP.Properties.ReadOnly = True
        End If
    End Sub

    Public Function CargarInfoPlanilla(IdNomina As Integer, IdAguinaldo As Integer) As Double
        Dim ds As New DataSet
        Dim dc As New DataSet
        Dim Monto As Double = 0.00

        Try
            ds = objnFG.Consultas(String.Format("Select Q2.Beneficiario,
                                                        Coalesce(Q2.[Cuenta Contable Pago Aguinaldo],''),
                                                        Q3.[Fecha Inicial],
                                                        Q4.Descripcion
                                                 From dhPlanillasAguinaldoxColaborador As Q1
                                                 Inner Join dhNominas As Q2 On 
                                                    Q2.id_empresa = Q1.id_empresa And 
                                                    Q2.IdNomina = Q1.IdNomina
                                                 Left Outer Join cCatalogoContable As Q4 ON
                                                    Q4.id_empresa = Q2.id_empresa And
                                                    Q4.Cuenta = Q2.[Cuenta Contable Pago Aguinaldo]
                                                 Inner Join dhPlanillasAguinaldo As Q3 ON
                                                    Q3.id_empresa = Q1.id_empresa And
                                                    Q3.IdNomina = Q1.IdNomina And
                                                    Q3.IdAguinaldo = Q1.IdAguinaldo
                                                 Where Q1.id_empresa = {0} And Q1.IdNomina = {1} And Q1.IdAguinaldo = {2} And 
                                                 (Q3.Pagado Is Null Or Q3.Pagado = 0);",
                                                IdEmpresa,
                                                IdNomina,
                                                IdAguinaldo), "Conf")

            If ceCheque.Checked Then
                tBeneficiario.EditValue = ds.Tables("Conf").Rows(0).Item(0)
                teReferencia.EditValue = String.Empty
            Else
                tBeneficiario.EditValue = String.Empty
            End If

            strCuentaPlanilla = ds.Tables(0).Rows(0).Item(1)

            ds = objnFG.Consultas(String.Format("Select Q1.IdNomina,
                                                        Q1.IdAguinaldo,
                                                        Q1.IdEmpleado,
                                                        Q2.[Nombre Completo],
                                                        (Q1.[Neto] - 
                                                            (Select Coalesce(Sum(Q3.[Valor Pagado]),0)
                                                             From dhPlanillasxColaboradorPagosRealizadosAguinaldo As Q3
                                                             Where Q3.id_empresa = Q1.id_empresa And
                                                             Q3.IdNomina = Q1.IdNomina And
                                                             Q3.IdAguinaldo = Q1.IdAguinaldo And
                                                             Q3.IdEmpleado = Q1.IdEmpleado))
                                                        As [Neto a Pagar],
                                                        Q2.[No Cuenta] As Cuenta
                                                 From dhPlanillasAguinaldoxColaborador As Q1
                                                 Inner Join dhPlanillasAguinaldo As Q3 ON
                                                    Q1.id_empresa = Q3.id_empresa AND
                                                    Q1.IdNomina = Q3.IdNomina AND
                                                    Q1.IdAguinaldo = Q3.IdAguinaldo
                                                 Inner Join dhColaborador As Q2 
                                                    On Q1.id_empresa = Q2.id_empresa And
                                                    Q1.IdEmpleado = Q2.IdEmpleado
                                                 Where Q1.id_empresa = {0} And
                                                 Q1.IdNomina = {1} And Q1.IdAguinaldo = {2} And
                                                 (Q3.Pagado Is Null Or Q3.Pagado = 0)", IdEmpresa, IdNomina, IdAguinaldo), "LC")
            gluevColaborador.Columns.Clear()
            gluevColaborador.OptionsView.ColumnAutoWidth = False
            glueColaborador.Properties.DataSource = ds.Tables("LC")
            glueColaborador.Properties.ValueMember = "IdEmpleado"
            glueColaborador.Properties.DisplayMember = "Nombre Completo"
            gluevColaborador.OptionsView.ColumnAutoWidth = False
            gluevColaborador.BestFitColumns()
            glueColaborador.Properties.BestFitMode = BestFitMode.BestFitResizePopup

            ds = objnFG.Consultas(String.Format("Select COALESCE(SUM([Neto a Pagar]),0)
                                                 From dhPlanillasxColaboradorExcluidosAguinaldo
                                                 Where id_empresa = {0} And IdNomina = {1} And
                                                 IdAguinaldo = {2} And Excluido = 0 And [Año] = {3};",
                                                IdEmpresa,
                                                IdNomina,
                                                IdAguinaldo,
                                                Year(deFechaPago.EditValue)), "MTP")
            Monto = ds.Tables("MTP").Rows(0).Item(0)

            ds = objnFG.Consultas(String.Format("Select IdEmpleado,
                                                        [Nombre Completo],
                                                        Cargo,
                                                        [Neto a Recibir],
                                                        Case When Excluido = 1
                                                            Then 0
                                                            Else [Neto a Pagar]
                                                        End As [Neto a Pagar],
                                                        Excluido
                                                 From dhPlanillasxColaboradorExcluidosAguinaldo
                                                 Where id_empresa = {0} And IdNomina = {1} And
                                                 IdAguinaldo = {2}  And [Año] = {3};",
                                                IdEmpresa,
                                                IdNomina,
                                                IdAguinaldo,
                                                Year(deFechaPago.EditValue)), "EE")
            gvDatos.Columns.Clear()
            gcDatos.DataSource = ds.Tables("EE")
            gvDatos.BestFitColumns()

            gvDatos.Columns("IdEmpleado").OptionsColumn.AllowEdit = False
            gvDatos.Columns("Nombre Completo").OptionsColumn.AllowEdit = False
            gvDatos.Columns("Cargo").OptionsColumn.AllowEdit = False
            gvDatos.Columns("Neto a Recibir").OptionsColumn.AllowEdit = False
            gvDatos.Columns("Neto a Pagar").OptionsColumn.AllowEdit = True
            gvDatos.Columns("Excluido").OptionsColumn.AllowEdit = True

            gvDatos.GroupSummary.Add()
            gvDatos.Columns.Item("Neto a Recibir").Summary.Add(SummaryItemType.Sum, "Neto a Recibir", "{0:n2}")
            gvDatos.Columns.Item("Neto a Pagar").Summary.Add(SummaryItemType.Sum, "Neto a Pagar", "{0:n2}")
            Return Monto
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function

    Private Function Validar() As Boolean
        Dim ds As New DataSet

        ds = objnFG.Consultas(String.Format("Select [Fecha Inicial] From dhPlanillasAguinaldo Where id_empresa = {0} And
                                             IdNomina = {1} And IdAguinaldo = {2}", IdEmpresa,
                                                                                   Val(teIdNomina.EditValue),
                                                                                   Val(teIdPlanilla.EditValue)), "FIP")

        Validar = True
        If Me.glueBanco.EditValue = vbNullString Then
            MsgBox("Debe Espeificar Cuenta Banacaria", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueBanco.Focus()
        ElseIf Val(tTC.EditValue) <= 0 Or Val(tTCP.EditValue) <= 0 Then
            MsgBox("No puede continuar ya que no esta registrado el Tipo de Cambio Oficial O el Tipo de Cambio Paralelo, por favor verifique", vbOKOnly, "Advertencia")
            Validar = False
            tTC.Focus()
        ElseIf MesCerrado(Year(deFechaPago.EditValue), Month(deFechaPago.EditValue)) Then
            Validar = False
            MsgBox("El Mes correspondiente a la Fecha de Pago de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            deFecha.Focus()
        ElseIf (tBeneficiario.Text = vbNullString Or Len(tBeneficiario.Text) < 5) And ceCheque.Checked = True Then
            Validar = False
            MsgBox("Por favor debe ingresar el Nombre del Beneficiario del Cheque que se esta grabando", vbOKOnly, "Advertencia")
            tBeneficiario.Focus()
        ElseIf Val(teMontoPlanilla.EditValue) <= 0 And Val(tePagoParcial.EditValue) <= 0 Then
            Validar = False
            MsgBox("El valor de la Planilla o Pago parcial debe ser mayor que cero, por favor corrija", vbOKOnly, "Advertencia")
            deFecha.Select()
        ElseIf Val(tePagoParcial.EditValue) > 0 And glueColaborador.EditValue = -1 And Val(teMontoPlanilla.EditValue) >= 0 Then
            Validar = False
            MsgBox("Debe seleccionar al Colaborador para realizar el pago parcial de la Planilla", vbOKOnly, "Advertencia")
            glueColaborador.Select()
        ElseIf strCuentaPlanilla = vbNullString Or strCuentaPlanilla = "" Then
            Validar = False
            MsgBox("La Nómina: " & Val(teIdNomina.EditValue) & ", no tiene asociada la Cuenta Contable del Pago, por favor verifique para poder continuar", vbOKOnly, "Advertencia")
            deFecha.Select()
        ElseIf deFechaPago.EditValue < Format(ds.Tables(0).Rows(0).Item(0), "yyyy/MM/dd") Then
            Validar = False
            MsgBox("La Fecha de Pago es menor que la Fecha Inicial de la Planilla, por favor verifique y cambie la fecha de pago para poder continuar", vbOKOnly, "Advertencia")
            deFechaPago.Select()
        ElseIf teReferencia.Properties.ReadOnly = False And (teReferencia.EditValue = String.Empty Or teReferencia.EditValue = "") Then
            Validar = False
            MsgBox("Debe agregar el documento de referencia de esta transferencia para poder continuar", vbOKOnly, "Advertencia")
            teReferencia.Select()
        End If
    End Function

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

    Private Sub GrabarCheque()
        Dim IdPago As Integer = 0
        Dim dsm As New DataSet
        Dim dt As New DataSet

        If Val(tTC.EditValue) = 0 Then
            MsgBox("Se debe de cargar la Tasa de Cambio para la Fecha utilizada")
            Exit Sub
        ElseIf Val(tTCP.EditValue) <= 0 Then
            MsgBox("Se debe de cargar la Tasa de Cambio Paralelo para la Fecha utilizada")
            Exit Sub
        ElseIf tePagoParcial.Properties.ReadOnly = False Then
            If Val(tePagoParcial.EditValue) > IIf(glueColaborador Is Nothing, 0, glueColaborador.GetSelectedDataRow("Neto a Pagar")) Then
                MsgBox("El valor a pagar para este colaborador no puede ser mayor que el valor original a pagar", vbOKOnly, "Advertencia")
                tePagoParcial.Select()
                Exit Sub
            End If
        End If

        Try
            Dim NoCheque As String = String.Empty

            If ceCheque.Checked Then
                NoCheque = BuscarCheque()
                If MsgBox("El número consecutivo de cheque es: " & NoCheque & ", si esta de acuerdo para continuar elija Si, en caso contrario actualice dicho consecutivo para continuar", vbYesNo, "Elija su opción") = vbNo Then
                    MsgBox("El Proceso se ha Cancelado", vbOKOnly, "Advertencia")
                    Exit Sub
                End If
            Else
                NoCheque = String.Empty
            End If

            dsm = objnFG.Consultas(String.Format("Select Q1.[Fecha Inicial],
                                                         Q1.[Fecha Final],
                                                         Q2.Descripcion
                                                From dhPlanillasAguinaldo As Q1
                                                Inner Join dhNominas As Q2 On 
                                                    Q2.id_empresa = Q1.id_empresa And 
                                                    Q2.IdNomina = Q1.IdNomina
                                                Where Q1.id_empresa = {0} And Q1.IdNomina = {1} 
                                                And Q1.IdAguinaldo = {2} And Q1.Año = {3}",
                        IdEmpresa,
                        Val(teIdNomina.EditValue),
                        Val(teIdPlanilla.EditValue),
                        Year(deFechaPago.EditValue)), "Periodo")

            FechaInicio = dsm.Tables(0).Rows(0).Item(0)
            FechaFin = dsm.Tables(0).Rows(0).Item(1)

            objeDocumentos.IdEmpresa = IdEmpresa
            objeDocumentos.IdDocumento = String.Empty
            objeDocumentos.IdBanco = IDBanco
            objeDocumentos.IdCuenta = IdCuenta
            If ceCheque.Checked Then
                objeDocumentos.IdTipoMovimiento = 11
                objeDocumentos.Concepto = "Cheque por Pago de Aguinaldo - Nómina: " & Val(teIdNomina.EditValue) & " - " & dsm.Tables(0).Rows(0).Item(2) &
                                                " IdAguinaldo: " & Val(teIdPlanilla.EditValue) & ", correspondiente al período del : " &
                                                Format(FechaInicio, "yyyy/MM/dd") & " al " & Format(FechaFin, "yyyy/MM/dd")
            Else
                objeDocumentos.IdTipoMovimiento = 12
                objeDocumentos.Concepto = "Transferencia por Pago de Aguinaldo - Nómina: " & Val(teIdNomina.EditValue) & " - " & dsm.Tables(0).Rows(0).Item(2) &
                                                " IdAguinaldo: " & Val(teIdPlanilla.EditValue) & ", correspondiente al período del : " &
                                                Format(FechaInicio, "yyyy/MM/dd") & " al " & Format(FechaFin, "yyyy/MM/dd")
            End If
            objeDocumentos.Banco = Banco
            objeDocumentos.NoCuenta = CuentaB
            If ceCheque.Checked Then
                objeDocumentos.NoDocumento = NoCheque
            Else
                objeDocumentos.NoDocumento = teReferencia.EditValue
            End If

            objeDocumentos.Transaccion = False
            objeDocumentos.Beneficiario = tBeneficiario.Text
            objeDocumentos.IdProveedor = 0
            objeDocumentos.IdEncargado = 0
            objeDocumentos.Encargado = ""
            objeDocumentos.CajaChica = False
            objeDocumentos.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFechaPago.EditValue), "0000"), Format(Month(deFechaPago.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaPago.EditValue), "00"))

            objeDocumentos.TC = Val(tTC.EditValue)
            objeDocumentos.Conciliado = False
            objeDocumentos.Anulado = False
            objeDocumentos.Contabilizado = False
            objeDocumentos.Comentario = ""
            objeDocumentos.AsientoContable = ""
            objeDocumentos.FechaConciliacion = ""
            objeDocumentos.Moneda = IIf(Moneda = "CORDOBAS", "Cordobas", "Dolares")

            If glueColaborador.EditValue <> Nothing Then
                If glueColaborador.EditValue <> -1 Then
                    If Moneda = "CORDOBAS" Then
                        objeDocumentos.MontoC = Val(tePagoParcial.EditValue)
                        objeDocumentos.MontoU = Math.Round((Val(tePagoParcial.EditValue) / Val(tTCP.EditValue)), 4)
                    Else
                        objeDocumentos.MontoC = Math.Round((Val(tePagoParcial.EditValue) * Val(tTCP.EditValue)), 4)
                        objeDocumentos.MontoU = Val(tePagoParcial.EditValue)
                    End If
                    Dim largo = Len(CStr(Format(CDbl(Val(tePagoParcial.EditValue)), "#,###.00")))
                    Dim decimales = Mid(CStr(Format(CDbl(Val(tePagoParcial.EditValue)), "#,###.00")), largo - 2)
                    objeDocumentos.MontoLetras = String.Format(" ***{0} {1} CON  {2}/100 ***", GetMyNumberToWords(Val(tePagoParcial.EditValue) - decimales), Moneda.ToUpper, Mid(decimales, Len(decimales) - 1))
                Else
                    If Moneda = "CORDOBAS" Then
                        objeDocumentos.MontoC = Val(teMontoPlanilla.EditValue)
                        objeDocumentos.MontoU = Math.Round((Val(teMontoPlanilla.EditValue) / Val(tTCP.EditValue)), 4)
                    Else
                        objeDocumentos.MontoC = Math.Round((Val(teMontoPlanilla.EditValue) * Val(tTCP.EditValue)), 4)
                        objeDocumentos.MontoU = Val(teMontoPlanilla.EditValue)
                    End If
                    Dim largo = Len(CStr(Format(CDbl(Val(teMontoPlanilla.EditValue)), "#,###.00")))
                    Dim decimales = Mid(CStr(Format(CDbl(Val(teMontoPlanilla.EditValue)), "#,###.00")), largo - 2)
                    objeDocumentos.MontoLetras = String.Format(" ***{0} {1} CON  {2}/100 ***", GetMyNumberToWords(Val(teMontoPlanilla.EditValue) - decimales), Moneda.ToUpper, Mid(decimales, Len(decimales) - 1))
                End If
            Else
                If Moneda = "CORDOBAS" Then
                    objeDocumentos.MontoC = Val(teMontoPlanilla.EditValue)
                    objeDocumentos.MontoU = Math.Round((Val(teMontoPlanilla.EditValue) / Val(tTCP.EditValue)), 4)
                Else
                    objeDocumentos.MontoC = Math.Round((Val(teMontoPlanilla.EditValue) * Val(tTCP.EditValue)), 4)
                    objeDocumentos.MontoU = Val(teMontoPlanilla.EditValue)
                End If
                Dim largo = Len(CStr(Format(CDbl(Val(teMontoPlanilla.EditValue)), "#,###.00")))
                Dim decimales = Mid(CStr(Format(CDbl(Val(teMontoPlanilla.EditValue)), "#,###.00")), largo - 2)
                objeDocumentos.MontoLetras = String.Format(" ***{0} {1} CON  {2}/100 ***", GetMyNumberToWords(Val(teMontoPlanilla.EditValue) - decimales), Moneda.ToUpper, Mid(decimales, Len(decimales) - 1))
            End If
            objeDocumentos.Uc = Usuario
            objeDocumentos.Um = Usuario

            If Moneda = "CORDOBAS" Then
                objeDocumentosD.Linea = 1
                objeDocumentosD.Documento = "Cheque No." & NoCheque & " - " & "Nómina: " & Val(teIdNomina.EditValue) & " - IdAguinaldo: " & Val(teIdPlanilla.EditValue)

                objeDocumentosD.RUC = ""
                objeDocumentosD.RazonSocial = ""
                objeDocumentosD.Factura = ""
                objeDocumentosD.SubTotal = 0.00
                objeDocumentosD.FechaEmision = Format(deFechaPago.EditValue, "yyyy/MM/dd")
                objeDocumentosD.IdRetencion = 0
                objeDocumentosD.NumeroRetencion = String.Empty

                objeDocumentosD.CuentaC = CuentaC
                objeDocumentosD.NombreCuenta = NombreCuenta
                objeDocumentosD.DebeC = 0
                objeDocumentosD.DebeU = 0

                If glueColaborador.EditValue <> Nothing Then
                    If glueColaborador.EditValue <> -1 Then
                        objeDocumentosD.HaberC = Val(tePagoParcial.EditValue)
                        objeDocumentosD.HaberU = Math.Round(Val(tePagoParcial.EditValue) / (Val(tTC.EditValue)), 2)
                    Else
                        objeDocumentosD.HaberC = Val(teMontoPlanilla.EditValue)
                        objeDocumentosD.HaberU = Math.Round(Val(teMontoPlanilla.EditValue) / (Val(tTC.EditValue)), 2)
                    End If
                Else
                    objeDocumentosD.HaberC = Val(teMontoPlanilla.EditValue)
                    objeDocumentosD.HaberU = Math.Round(Val(teMontoPlanilla.EditValue) / (Val(tTC.EditValue)), 2)
                End If

                objeDocumentosD.Um = Usuario
                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                ChequeTransferenciaPlanilla = objeDocumentos.IdDocumento

                objeDocumentosD.Linea = 2
                objeDocumentosD.Documento = "Cheque No." & NoCheque & " - " & "Nómina: " & Val(teIdNomina.EditValue) & " - IdAguinaldo: " & Val(teIdPlanilla.EditValue)

                objeDocumentosD.RUC = ""
                objeDocumentosD.RazonSocial = ""
                objeDocumentosD.Factura = ""
                objeDocumentosD.SubTotal = 0.00
                objeDocumentosD.FechaEmision = Format(deFechaPago.EditValue, "yyyy/MM/dd")
                objeDocumentosD.IdRetencion = 0
                objeDocumentosD.NumeroRetencion = String.Empty

                objeDocumentosD.CuentaC = strCuentaPlanilla
                objeDocumentosD.NombreCuenta = strNombreCuentaPlanilla
                objeDocumentosD.HaberC = 0
                objeDocumentosD.HaberU = 0

                If glueColaborador.EditValue <> Nothing Then
                    If glueColaborador.EditValue <> -1 Then
                        objeDocumentosD.DebeC = Val(tePagoParcial.EditValue)
                        objeDocumentosD.DebeU = Math.Round(Val(tePagoParcial.EditValue) / (Val(tTC.EditValue)), 2)
                    Else
                        objeDocumentosD.DebeC = Val(teMontoPlanilla.EditValue)
                        objeDocumentosD.DebeU = Math.Round(Val(teMontoPlanilla.EditValue) / (Val(tTC.EditValue)), 2)
                    End If
                Else
                    objeDocumentosD.DebeC = Val(teMontoPlanilla.EditValue)
                    objeDocumentosD.DebeU = Math.Round(Val(teMontoPlanilla.EditValue) / (Val(tTC.EditValue)), 2)
                End If

                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
            Else
                If tasaCambioFM = 0 Then
                    MsgBox("El Tipo de Cambio de Fin de Mes no puede ser cero si el pago se hará en dólares, por favor verifique para poder continuar", vbOKOnly, "Advertencia")
                    Exit Sub
                End If

                objeDocumentosD.Linea = 1
                objeDocumentosD.Documento = "Cheque No." & NoCheque & " - " & "Nómina: " & Val(teIdNomina.EditValue) & " - Planilla: " & Val(teIdPlanilla.EditValue)

                objeDocumentosD.RUC = ""
                objeDocumentosD.RazonSocial = ""
                objeDocumentosD.Factura = ""
                objeDocumentosD.SubTotal = 0.00
                objeDocumentosD.FechaEmision = Format(deFechaPago.EditValue, "yyyy/MM/dd")
                objeDocumentosD.IdRetencion = 0
                objeDocumentosD.NumeroRetencion = String.Empty

                objeDocumentosD.CuentaC = CuentaC
                objeDocumentosD.NombreCuenta = NombreCuenta
                objeDocumentosD.DebeC = 0
                objeDocumentosD.DebeU = 0

                If glueColaborador.EditValue <> Nothing Then
                    If glueColaborador.EditValue <> -1 Then
                        objeDocumentosD.HaberC = Math.Round(Val(tePagoParcial.EditValue) * (Val(tTCP.EditValue)), 4)
                        objeDocumentosD.HaberU = Val(tePagoParcial.EditValue)
                    Else
                        objeDocumentosD.HaberC = Math.Round(Val(teMontoPlanilla.EditValue) * (Val(tTCP.EditValue)), 4)
                        objeDocumentosD.HaberU = Val(teMontoPlanilla.EditValue)
                    End If
                Else
                    objeDocumentosD.HaberC = Math.Round(Val(teMontoPlanilla.EditValue) * (Val(tTCP.EditValue)), 4)
                    objeDocumentosD.HaberU = Val(teMontoPlanilla.EditValue)
                End If

                objeDocumentosD.Um = Usuario
                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                ChequeTransferenciaPlanilla = objeDocumentos.IdDocumento

                objeDocumentosD.Linea = 0
                objeDocumentosD.Documento = "Cheque No." & NoCheque & " - " & "Nómina: " & Val(teIdNomina.EditValue) & " - IdAguinaldo: " & Val(teIdPlanilla.EditValue)

                objeDocumentosD.RUC = ""
                objeDocumentosD.RazonSocial = ""
                objeDocumentosD.Factura = ""
                objeDocumentosD.SubTotal = 0.00
                objeDocumentosD.FechaEmision = Format(deFechaPago.EditValue, "yyyy/MM/dd")
                objeDocumentosD.IdRetencion = 0
                objeDocumentosD.NumeroRetencion = String.Empty

                objeDocumentosD.CuentaC = strCuentaPlanilla
                objeDocumentosD.NombreCuenta = strNombreCuentaPlanilla
                objeDocumentosD.HaberC = 0
                objeDocumentosD.HaberU = 0

                If glueColaborador.EditValue <> Nothing Then
                    If glueColaborador.EditValue <> -1 Then
                        objeDocumentosD.DebeC = Math.Round(Val(tePagoParcial.EditValue) * (Val(tasaCambioFM)), 4)
                        objeDocumentosD.DebeU = Val(tePagoParcial.EditValue)
                    Else
                        objeDocumentosD.DebeC = Math.Round(Val(teMontoPlanilla.EditValue) * (Val(tasaCambioFM)), 4)
                        objeDocumentosD.DebeU = Val(teMontoPlanilla.EditValue)
                    End If
                Else
                    objeDocumentosD.DebeC = Math.Round(Val(teMontoPlanilla.EditValue) * (Val(tasaCambioFM)), 4)
                    objeDocumentosD.DebeU = Val(teMontoPlanilla.EditValue)
                End If

                objeDocumentosD.Um = Usuario
                ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                If Math.Round(Val(teMontoPlanilla.EditValue) * (Val(tasaCambioFM)), 4) > Math.Round(Val(teMontoPlanilla.EditValue) * (Val(tTCP.EditValue)), 4) Then
                    dsm = objnFG.Consultas(String.Format("Select    Q1.Cuenta,
                                                                    Q2.Descripcion 
                                                            From mseConfiguracion As Q1
                                                            Inner Join cCatalogoContable As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.Cuenta = Q2.Cuenta
                                                            Where Q1.id_empresa = {0} And Id = 11;", IdEmpresa), "Ingresos")
                    objeDocumentosD.Linea = 0
                    objeDocumentosD.Documento = "Cheque No." & NoCheque & " - " & "Documento: " & objeDocumentos.IdDocumento

                    objeDocumentosD.RUC = ""
                    objeDocumentosD.RazonSocial = ""
                    objeDocumentosD.Factura = ""
                    objeDocumentosD.SubTotal = 0.00
                    objeDocumentosD.FechaEmision = Format(deFechaPago.EditValue, "yyyy/MM/dd")
                    objeDocumentosD.IdRetencion = 0
                    objeDocumentosD.NumeroRetencion = String.Empty

                    objeDocumentosD.CuentaC = dsm.Tables(0).Rows(0).Item(0)
                    objeDocumentosD.NombreCuenta = dsm.Tables(0).Rows(0).Item(1)
                    objeDocumentosD.DebeC = 0
                    objeDocumentosD.DebeU = 0
                    objeDocumentosD.HaberC = Math.Round(Val(teMontoPlanilla.EditValue) * (Val(tasaCambioFM)), 4) - Math.Round(Val(teMontoPlanilla.EditValue) * (Val(tTCP.EditValue)), 4)
                    objeDocumentosD.HaberU = ((Math.Round(Val(teMontoPlanilla.EditValue) * (Val(tasaCambioFM)), 4) - Math.Round(Val(teMontoPlanilla.EditValue) * (Val(tTCP.EditValue)), 4)) / tasaCambioFM)

                    objeDocumentosD.Um = Usuario
                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                ElseIf Math.Round(Val(teMontoPlanilla.EditValue) * (Val(tasaCambioFM)), 4) < Math.Round(Val(teMontoPlanilla.EditValue) * (Val(tTCP.EditValue)), 4) Then
                    dsm = objnFG.Consultas(String.Format("Select    Q1.Cuenta,
                                                                    Q2.Descripcion 
                                                            From mseConfiguracion As Q1
                                                            Inner Join cCatalogoContable As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.Cuenta = Q2.Cuenta
                                                            Where Q1.id_empresa = {0} And Id = 10;", IdEmpresa), "Ingresos")
                    objeDocumentosD.Linea = 0
                    objeDocumentosD.Documento = "Cheque No." & NoCheque & " - " & "Documento: " & objeDocumentos.IdDocumento

                    objeDocumentosD.RUC = ""
                    objeDocumentosD.RazonSocial = ""
                    objeDocumentosD.Factura = ""
                    objeDocumentosD.SubTotal = 0.00
                    objeDocumentosD.FechaEmision = Format(deFechaPago.EditValue, "yyyy/MM/dd")
                    objeDocumentosD.IdRetencion = 0
                    objeDocumentosD.NumeroRetencion = String.Empty

                    objeDocumentosD.CuentaC = dsm.Tables(0).Rows(0).Item(0)
                    objeDocumentosD.NombreCuenta = dsm.Tables(0).Rows(0).Item(1)
                    objeDocumentosD.DebeC = 0
                    objeDocumentosD.DebeU = 0
                    objeDocumentosD.HaberC = Math.Round(Val(teMontoPlanilla.EditValue) * (Val(tTCP.EditValue)), 4) - Math.Round(Val(teMontoPlanilla.EditValue) * (Val(tasaCambioFM)), 4)
                    objeDocumentosD.HaberU = (Math.Round(Val(teMontoPlanilla.EditValue) * (Val(tTCP.EditValue)), 4) - Math.Round(Val(teMontoPlanilla.EditValue) * (Val(tasaCambioFM)), 4) / tasaCambioFM)

                    objeDocumentosD.Um = Usuario
                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                End If
            End If

            If ceCheque.Checked Then
                If glueColaborador.EditValue <= 0 Then
                    objnFG.EjecutarComando(String.Format("Update bcBancosDetalles 
                                                      Set 
                                                        NoCheque = {0} 
                                                      Where NoCuenta = '{1}' And id_empresa = {2};

                                                     Update dhPlanillasAguinaldo
                                                     Set
                                                        Pagado = 1,
                                                        IdDocumento = '{3}'
                                                     Where id_empresa = {2} And IdNomina = {4} And IdAguinaldo = {5};",
                                                     NoCheque,
                                                     Trim(CuentaB),
                                                     IdEmpresa,
                                                     objeDocumentos.IdDocumento,
                                                     teIdNomina.EditValue,
                                                     teIdPlanilla.EditValue))
                Else
                    objnFG.EjecutarComando(String.Format("Update bcBancosDetalles 
                                                      Set 
                                                        NoCheque = {0} 
                                                      Where NoCuenta = '{1}' And id_empresa = {2};",
                                                     NoCheque,
                                                     Trim(CuentaB),
                                                     IdEmpresa,
                                                     objeDocumentos.IdDocumento,
                                                     teIdNomina.EditValue,
                                                     teIdPlanilla.EditValue))
                End If

            End If

            If glueColaborador.EditValue <> Nothing Then
                If glueColaborador.EditValue <> -1 Then
                    objnFG.EjecutarComando(String.Format("Insert Into dhPlanillasxColaboradorPagosRealizadosAguinaldo
                                                                (
                                                                    id_empresa,
                                                                    IdNomina,
                                                                    IdAguinaldo,
                                                                    IdEmpleado,
                                                                    IdDocumento,
                                                                    Referencia,
                                                                    Fecha,
                                                                    [Valor Pagado],
                                                                    [TC Fin Mes],
                                                                    [TC Oficial],
                                                                    [TC Paralelo],
                                                                    uc,
                                                                    um,
                                                                    fc,
                                                                    fm
                                                                )
                                                                Values
                                                                (
                                                                    {0},
                                                                    {1},
                                                                    {2},
                                                                    {3},
                                                                    '{4}',
                                                                    '{11}',
                                                                    '{5}',
                                                                    {6},
                                                                    {7},
                                                                    {8},
                                                                    {9},
                                                                    '{10}',
                                                                    NULL,
                                                                    GETDATE(),
                                                                    NULL
                                                                )", IdEmpresa,
                                                                    Val(teIdNomina.EditValue),
                                                                    Val(teIdPlanilla.EditValue),
                                                                    glueColaborador.EditValue,
                                                                    ChequeTransferenciaPlanilla,
                                                                    Format(deFechaPago.EditValue, "yyyy/MM/dd"),
                                                                    Val(tePagoParcial.EditValue),
                                                                    tasaCambioFM,
                                                                    Val(tTC.EditValue),
                                                                    Val(tTCP.EditValue),
                                                                    Usuario,
                                                                    teReferencia.EditValue))
                Else
                    For i = 0 To gvDatos.DataRowCount - 1
                        objnFG.EjecutarComando(String.Format("Insert Into dhPlanillasxColaboradorPagosRealizadosAguinaldo
                                                                (
                                                                    id_empresa,
                                                                    IdNomina,
                                                                    IdAguinaldo,
                                                                    IdEmpleado,
                                                                    IdDocumento,
                                                                    Referencia,
                                                                    Fecha,
                                                                    [Valor Pagado],
                                                                    [TC Fin Mes],
                                                                    [TC Oficial],
                                                                    [TC Paralelo],
                                                                    uc,
                                                                    um,
                                                                    fc,
                                                                    fm
                                                                )
                                                                Select
                                                                    id_empresa,
                                                                    IdNomina,
                                                                    IdAguinaldo,
                                                                    IdEmpleado,
                                                                    '{3}',
                                                                    '{11}',
                                                                    '{4}',
                                                                    {5},
                                                                    {6},
                                                                    {7},
                                                                    {8},
                                                                    '{9}',
                                                                    NULL,
                                                                    GETDATE(),
                                                                    NULL
                                                                From dhPlanillasxColaboradorExcluidosAguinaldo
                                                                Where id_empresa = {0} And 
                                                                IdNomina = {1} And
                                                                IdAguinaldo = {2} And 
                                                                Excluido = 0 And
                                                                IdEmpleado = {10}", IdEmpresa,
                                                                Val(teIdNomina.EditValue),
                                                                Val(teIdPlanilla.EditValue),
                                                                ChequeTransferenciaPlanilla,
                                                                Format(deFechaPago.EditValue, "yyyy/MM/dd"),
                                                                gvDatos.GetRowCellValue(i, "Neto a Pagar"),
                                                                tasaCambioFM,
                                                                Val(tTC.EditValue),
                                                                Val(tTCP.EditValue),
                                                                Usuario,
                                                                gvDatos.GetRowCellValue(i, "IdEmpleado"),
                                                                teReferencia.EditValue))
                    Next i
                End If
            Else
                For i = 0 To gvDatos.DataRowCount - 1
                    objnFG.EjecutarComando(String.Format("Insert Into dhPlanillasxColaboradorPagosRealizadosAguinaldo
                                                                (
                                                                    id_empresa,
                                                                    IdNomina,
                                                                    IdAguinaldo,
                                                                    IdEmpleado,
                                                                    IdDocumento,
                                                                    Referencia,
                                                                    Fecha,
                                                                    [Valor Pagado],
                                                                    [TC Fin Mes],
                                                                    [TC Oficial],
                                                                    [TC Paralelo],
                                                                    uc,
                                                                    um,
                                                                    fc,
                                                                    fm
                                                                )
                                                                Select
                                                                    id_empresa,
                                                                    IdNomina,
                                                                    IdAguinaldo,
                                                                    IdEmpleado,
                                                                    '{3}',
                                                                    '{11}',
                                                                    '{4}',
                                                                    {5},
                                                                    {6},
                                                                    {7},
                                                                    {8},
                                                                    '{9}',
                                                                    NULL,
                                                                    GETDATE(),
                                                                    NULL
                                                                From dhPlanillasxColaboradorExcluidosAguinaldo
                                                                Where id_empresa = {0} And 
                                                                IdNomina = {1} And
                                                                IdAguinaldo = {2} And 
                                                                Excluido = 0 And
                                                                IdEmpleado = {10}", IdEmpresa,
                                                                Val(teIdNomina.EditValue),
                                                                Val(teIdPlanilla.EditValue),
                                                                ChequeTransferenciaPlanilla,
                                                                Format(deFechaPago.EditValue, "yyyy/MM/dd"),
                                                                gvDatos.GetRowCellValue(i, "Neto a Pagar"),
                                                                tasaCambioFM,
                                                                Val(tTC.EditValue),
                                                                Val(tTCP.EditValue),
                                                                Usuario,
                                                                gvDatos.GetRowCellValue(i, "IdEmpleado"),
                                                                teReferencia.EditValue))
                Next i
            End If
            'End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        'End If
    End Sub

    Private Function BuscarCheque() As Double
        Dim ch As New DataSet
        Try
            ch = objnFG.Consultas(String.Format("Select Case When MAX(NoCheque) Is Null Then 1 Else MAX(NoCheque) + 1 End From bcBancosDetalles " &
                                                "Where IdBanco = {0} And NoCuenta = '{1}' And id_empresa = {2} ", IDBanco, CuentaB, IdEmpresa), "ChequeNo")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        If IsDBNull(ch.Tables(0).Rows(0).Item(0)) Then
            Return 0
        ElseIf ch.Tables(0).Rows.Count > 0 Then
            Return ch.Tables(0).Rows(0).Item(0)
        Else
            Return 0
        End If
    End Function

    Private Function BuscarLetras(Valor As String) As String
        Dim largo = Len(CStr(Format(CDbl(Valor), "#,###.00")))
        Dim decimales = Mid(CStr(Format(CDbl(Valor), "#,###.00")), largo - 2)
        Return String.Format(" ***{0} {1} CON  {2}/100 ***", GetMyNumberToWords(Valor - decimales), Moneda.ToUpper, Mid(decimales, Len(decimales) - 1))
    End Function

    Private Sub glueBanco_Popup(sender As Object, e As EventArgs) Handles glueBanco.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub glueColaborador_Popup(sender As Object, e As EventArgs) Handles glueColaborador.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Pagar"
                    If Validar() Then
                        If MesCerrado(Year(deFechaPago.EditValue), Month(deFechaPago.EditValue)) Then
                            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                            Exit Sub
                        End If
                        GrabarCheque()
                        CP = False
                        MsgBox("Operación Realizada con Exito, el IdDocumento es: " & ChequeTransferenciaPlanilla, vbOKOnly, "Felicidades")
                        Dim Fecha As String = String.Format("{0}/{1}/{2}", Format(Year(deFechaPago.EditValue), "0000"), Format(Month(deFechaPago.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaPago.EditValue), "00"))
                        'If MsgBox("Si guarda el Documento no podra modificarlo mas adelante, Esta seguro que desea continuar?", MsgBoxStyle.YesNo, "Advertencia") = MsgBoxResult.Yes Then
                        objnFG.EjecutarComando(String.Format("Execute spbcContabilizarCK {0},'{1}','{2}','{3}','{4}'", IdEmpresa, ChequeTransferenciaPlanilla, Fecha, objeDocumentos.Concepto, Usuario))
                        'End If
                        Me.Close()
                    End If
                Case "Excluir"
                    ActualizarExclusion()
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ActualizarExclusion()
        Try
            For i = 0 To gvDatos.DataRowCount - 1
                'If (gvDatos.GetRowCellValue(i, "Neto a Pagar") > 0 And gvDatos.GetRowCellValue(i, "Excluido") = False) Or (gvDatos.GetRowCellValue(i, "Neto a Pagar") = 0 And gvDatos.GetRowCellValue(i, "Excluido")) Then
                objnFG.EjecutarComando(String.Format("Update dhPlanillasxColaboradorExcluidosAguinaldo
                                                  Set
                                                     Excluido = '{4}'
                                                  Where id_empresa = {0} And
                                                  IdNomina = {1} And
                                                  IdAguinaldo = {2} And
                                                  IdEmpleado = {3};", IdEmpresa,
                                                                        Val(teIdNomina.EditValue),
                                                                        Val(teIdPlanilla.EditValue),
                                                                        gvDatos.GetRowCellValue(i, "IdEmpleado"),
                                                                        gvDatos.GetRowCellValue(i, "Excluido")
                                                                        ))
                'End If
            Next i
            teMontoPlanilla.EditValue = CargarInfoPlanilla(Val(teIdNomina.EditValue), Val(teIdPlanilla.EditValue))
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub tTCP_EditValueChanged(sender As Object, e As EventArgs) Handles tTCP.EditValueChanged
        Try
            If Moneda = "DOLARES" And Val(teIdNomina.EditValue) > 0 Then
                teMontoPlanilla.EditValue = Math.Round((CargarInfoPlanilla(Val(teIdNomina.EditValue), Val(teIdPlanilla.EditValue)) / Val(tTCP.EditValue)), 2)
            ElseIf Moneda = "CORDOBAS" And Val(teIdNomina.EditValue) > 0 Then
                teMontoPlanilla.EditValue = Math.Round((CargarInfoPlanilla(Val(teIdNomina.EditValue), Val(teIdPlanilla.EditValue))), 2)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueColaborador_EditValueChanged(sender As Object, e As EventArgs) Handles glueColaborador.EditValueChanged
        If glueColaborador.EditValue <> Nothing Then
            If glueColaborador.EditValue <> -1 Then
                tePagoParcial.Properties.ReadOnly = False
                If Moneda = "CORDOBAS" Then
                    tePagoParcial.EditValue = glueColaborador.GetSelectedDataRow("Neto a Pagar")
                Else
                    tePagoParcial.EditValue = Math.Round((glueColaborador.GetSelectedDataRow("Neto a Pagar") / tasaCambioFM), 4)
                End If
                gcDatos.Enabled = False
                teMontoPlanilla.EditValue = 0.0000
                wuiBotones.Buttons(0).Properties.Enabled = False
                If ceCheque.Checked Then
                    tBeneficiario.Text = glueColaborador.GetSelectedDataRow("Nombre Completo")
                    teReferencia.Properties.ReadOnly = True
                    teReferencia.EditValue = String.Empty
                Else
                    tBeneficiario.Text = String.Empty
                    teReferencia.Properties.ReadOnly = False
                End If

            Else
                gcDatos.Enabled = True
                tePagoParcial.Properties.ReadOnly = True
                tePagoParcial.EditValue = 0.0000
                If Moneda = "CORDOBAS" Then
                    teMontoPlanilla.EditValue = CargarInfoPlanilla(Val(teIdNomina.EditValue), Val(teIdPlanilla.EditValue))
                Else
                    teMontoPlanilla.EditValue = Math.Round((CargarInfoPlanilla(Val(teIdNomina.EditValue), Val(teIdPlanilla.EditValue)) / tasaCambioFM), 4)
                End If
                If ceCheque.Checked Then
                    tBeneficiario.EditValue = Beneficiario()
                    teReferencia.Properties.ReadOnly = True
                    teReferencia.EditValue = String.Empty
                Else
                    tBeneficiario.EditValue = String.Empty
                    teReferencia.Properties.ReadOnly = False
                End If
                wuiBotones.Buttons(0).Properties.Enabled = True
            End If
        Else
            glueColaborador.EditValue = -1
            gcDatos.Enabled = True
            tePagoParcial.EditValue = 0.0000
            tePagoParcial.Properties.ReadOnly = True
            If Moneda = "CORDOBAS" Then
                teMontoPlanilla.EditValue = CargarInfoPlanilla(Val(teIdNomina.EditValue), Val(teIdPlanilla.EditValue))
            Else
                teMontoPlanilla.EditValue = Math.Round((CargarInfoPlanilla(Val(teIdNomina.EditValue), Val(teIdPlanilla.EditValue)) / tasaCambioFM), 4)
            End If
            If ceCheque.Checked Then
                tBeneficiario.EditValue = Beneficiario()
                teReferencia.Properties.ReadOnly = True
                teReferencia.EditValue = String.Empty
            Else
                tBeneficiario.EditValue = String.Empty
                teReferencia.Properties.ReadOnly = False
            End If
            wuiBotones.Buttons(0).Properties.Enabled = True
        End If
    End Sub

    Private Sub deFechaPago_EditValueChanged(sender As Object, e As EventArgs) Handles deFechaPago.EditValueChanged
        Try
            tTC.EditValue = BuscarTC()
            tTCP.EditValue = Val(tTC.EditValue)
            If Moneda = "DOLARES" And Val(teIdNomina.EditValue) > 0 Then
                teMontoPlanilla.EditValue = Math.Round((CargarInfoPlanilla(Val(teIdNomina.EditValue), Val(teIdPlanilla.EditValue)) / Val(tTCP.EditValue)), 6)
            ElseIf Moneda = "CORDOBAS" And Val(teIdNomina.EditValue) > 0 Then
                teMontoPlanilla.EditValue = Math.Round((CargarInfoPlanilla(Val(teIdNomina.EditValue), Val(teIdPlanilla.EditValue))), 6)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvDatos_RowUpdated(sender As Object, e As RowObjectEventArgs) Handles gvDatos.RowUpdated
        Try
            If ColumnaModificada = "Neto a Pagar" Then
                objnFG.EjecutarComando(String.Format("Update dhPlanillasxColaboradorExcluidosAguinaldo
                                                  Set
                                                     [Neto a Pagar] = {4}
                                                  Where id_empresa = {0} And
                                                  IdNomina = {1} And
                                                  IdAguinaldo = {2} And
                                                  IdEmpleado = {3};", IdEmpresa,
                                                                        Val(teIdNomina.EditValue),
                                                                        Val(teIdPlanilla.EditValue),
                                                                        gvDatos.GetFocusedRowCellValue("IdEmpleado"),
                                                                        gvDatos.GetFocusedRowCellValue("Neto a Pagar")
                                                                        ))
                teMontoPlanilla.EditValue = CargarInfoPlanilla(Val(teIdNomina.EditValue), Val(teIdPlanilla.EditValue))
                ColumnaModificada = String.Empty
            Else
                Exit Sub
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvDatos_CellValueChanged(sender As Object, e As CellValueChangedEventArgs) Handles gvDatos.CellValueChanged
        If e.Column.FieldName.ToString = "Neto a Pagar" Then
            ColumnaModificada = "Neto a Pagar"
        End If
    End Sub

    Private Sub gvDatos_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvDatos.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub gvDatos_ValidateRow(sender As Object, e As ValidateRowEventArgs) Handles gvDatos.ValidateRow
        Dim Vista As XtraGrid.Views.Grid.GridView = CType(sender, XtraGrid.Views.Grid.GridView)
        Dim cNAP As GridColumn = Vista.Columns("Neto a Pagar")
        Dim cNAR As GridColumn = Vista.Columns("Neto a Recibir")
        Dim cExc As GridColumn = Vista.Columns("Excluido")

        Dim vNAP As Double = CType(Vista.GetRowCellValue(e.RowHandle, cNAP), Double)
        Dim vNAR As Double = CType(Vista.GetRowCellValue(e.RowHandle, cNAR), Double)
        Dim vExc As Boolean = CType(Vista.GetRowCellValue(e.RowHandle, cExc), Boolean)

        Try
            If ColumnaModificada = "Neto a Pagar" Then
                If Val(Vista.GetRowCellValue(e.RowHandle, cNAP)) = 0 And Vista.GetRowCellValue(e.RowHandle, cExc) = False Then
                    e.Valid = False
                    Vista.SetColumnError(cNAP, "El valor del campo Neto a Pagar no puede ser cero si no esta excluido")
                ElseIf Val(Vista.GetRowCellValue(e.RowHandle, cNAP)) < 0 Then
                    e.Valid = False
                    Vista.SetColumnError(cNAP, "El valor del campo Neto a Pagar no puede ser menor que vero, por favor verifique")
                ElseIf Val(Vista.GetRowCellValue(e.RowHandle, cNAP)) > Val(Vista.GetRowCellValue(e.RowHandle, cNAR)) Then
                    e.Valid = False
                    Vista.SetColumnError(cNAP, "El valor del campo Neto a Pagar no puede ser mayor que el valor del campo Neto a Recibir")
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ceCheque_CheckedChanged(sender As Object, e As EventArgs) Handles ceCheque.CheckedChanged
        Try
            If ceCheque.Checked Then
                tBeneficiario.Enabled = True
                teReferencia.EditValue = String.Empty
                teReferencia.Properties.ReadOnly = True
                If glueColaborador.EditValue <> Nothing Then
                    If glueColaborador.EditValue <> -1 Then
                        tBeneficiario.EditValue = glueColaborador.GetSelectedDataRow("Nombre Completo")
                    Else
                        tBeneficiario.EditValue = Beneficiario()
                    End If
                Else
                    tBeneficiario.EditValue = Beneficiario()
                End If
            Else
                tBeneficiario.Enabled = False
                tBeneficiario.EditValue = String.Empty
                teReferencia.Properties.ReadOnly = False
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function Beneficiario() As String
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("Select Q2.Beneficiario
                                                From dhPlanillasAguinaldoxColaborador As Q1
                                                Inner Join dhPlanillasAguinaldo As Q3 On
                                                    Q3.id_empresa = Q1.id_empresa AND
                                                    Q3.IdNomina = Q1.IdNomina AND
                                                    Q3.IdAguinaldo = Q1.IdAguinaldo
                                                Inner Join dhNominas As Q2 On 
                                                    Q1.id_empresa = Q2.id_empresa And 
                                                    Q1.IdNomina = Q2.IdNomina
                                                Where Q1.id_empresa = {0} And Q1.IdNomina = {1} And Q1.IdAguinaldo = {2} And 
                                                (Q3.Pagado Is Null Or Q3.Pagado = 0);",
                                                IdEmpresa,
                                                Val(teIdNomina.EditValue),
                                                Val(teIdPlanilla.EditValue)), "PT")
            Return ds.Tables(0).Rows(0).Item(0)
        Catch ex As Exception
            Return String.Empty
            MsgBox(ex.Message)
        End Try
    End Function
End Class