Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio

Public Class xfSelectBancoPagoLiquidacion
    Dim objeDocumentos As New eDocumentos
    Dim objeDocumentosD As New eDocumentosD
    Dim ObjnDocumentos As New nDocumentosBancos
    Dim objnFG As New nFuncionesGenerales
    Dim columnaModifica As String
    Dim dsp As New DataSet
    Dim strCuentaPlanilla As String = ""
    Dim strDescripcionCCP As String = ""
    Dim CP As Boolean = False
    Dim ColumnaModificada As String = String.Empty
    Public tasaCambioFM As Double = 0.0000
    Dim FechaInicio As Date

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
                                                Where Q1.id_empresa = {0}", IdEmpresa), "Bancos")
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

    Private Sub xfSelectBancoPagoLiquidacion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Limpiar()
            CargarAuxiliares()

            With Me.glueBanco.Properties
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
        If gluevBanco.GetFocusedRowCellValue("MonedaExtranjera") = True Then
            tMoneda.Text = "DOLARES"
            Moneda = "DOLARES"
            lciTotalPlanilla.Text = "Total a Pagar U$:"
            tTCP.Properties.ReadOnly = False
        ElseIf gluevBanco.GetFocusedRowCellValue("MonedaExtranjera") = False Then
            tMoneda.Text = "CORDOBAS"
            Moneda = "CORDOBAS"
            lciTotalPlanilla.Text = "Total a Pagar C$:"
            tTCP.Properties.ReadOnly = True
        End If
        teMontoPlanilla.EditValue = CargarInfoPlanilla(teIdLiquidacion.EditValue, teIdEmpleado.EditValue)
    End Sub

    Public Function CargarInfoPlanilla(IdLiquidacion As Integer, IdEmpleado As Integer) As Double
        Dim ds As New DataSet
        Dim dt As New DataSet

        Dim Monto As Double = 0.00

        Try
            ds = objnFG.Consultas(String.Format("Select Coalesce(Q2.[Cuenta Contable Liquidacion],''),
                                                        Coalesce(Q3.Descripcion,'')
                                                 From dhColaborador As Q1
                                                 Inner Join dhNominas As Q2 On 
                                                    Q1.id_empresa = Q2.id_empresa And 
                                                    Q1.IdNomina = Q2.IdNomina
                                                 Inner Join cCatalogoContable As Q3 On
                                                    Q3.id_empresa = Q2.id_empresa And
                                                    Q3.Cuenta = Q2.[Cuenta Contable Liquidacion]
                                                 Where Q1.id_empresa = {0} And Q1.IdEmpleado = {1};",
                                                IdEmpresa, IdEmpleado), "Conf")

            strCuentaPlanilla = ds.Tables(0).Rows(0).Item(0)
            strDescripcionCCP = ds.Tables(0).Rows(0).Item(1)

            dt = objnFG.Consultas(String.Format("Select (Q1.[Neto a Pagar] - 
                                                            (Select Coalesce(Sum(Q3.[Valor Pagado]),0)
                                                             From dhLiquidacionPagosRealizados As Q3
                                                             Where Q3.id_empresa = Q1.id_empresa And
                                                             Q3.IdLiquidacion = Q1.IdLiquidacion And
                                                             Q3.IdEmpleado = Q1.IdEmpleado)) 
                                                        As [Neto a Pagar]
                                                 From dhLiquidacion As Q1
                                                 Inner Join dhColaborador As Q2 
                                                    On Q1.id_empresa = Q2.id_empresa And
                                                    Q1.IdEmpleado = Q2.IdEmpleado
                                                 Where Q1.id_empresa = {0} And
                                                 Q1.IdLiquidacion = {1} And Q1.IdEmpleado = {2} And
                                                 (Q1.Pagado Is Null Or Q1.Pagado = 0)", IdEmpresa, IdLiquidacion, IdEmpleado), "LC")

            If Moneda = "CORDOBAS" Then
                Monto = dt.Tables("LC").Rows(0).Item(0)
            Else
                Monto = Math.Round((dt.Tables("LC").Rows(0).Item(0) / tasaCambioFM), 4)
            End If

            Return Monto
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function

    Private Function Validar() As Boolean
        Validar = True
        If Me.glueBanco.EditValue = vbNullString Then
            MsgBox("Debe Especificar Cuenta Banacaria", vbOKOnly, "Advertencia")
            Validar = False
            Me.glueBanco.Focus()
        ElseIf Val(tTC.EditValue) <= 0 Or Val(tTCP.EditValue) <= 0 Then
            MsgBox("No puede continuar ya que no esta registrado el Tipo de Cambio Oficial O el Tipo de Cambio Paralelo, por favor verifique", vbOKOnly, "Advertencia")
            Validar = False
            tTC.Focus()
        ElseIf MesCerrado(Year(deFechaPago.EditValue), Month(deFechaPago.EditValue)) Then
            Validar = False
            MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
            deFecha.Focus()
        ElseIf (tBeneficiario.Text = vbNullString Or Len(tBeneficiario.Text) < 5) And ceCheque.Checked = True Then
            Validar = False
            MsgBox("Por favor debe ingresar el Nombre del Beneficiario del Cheque que se esta grabando", vbOKOnly, "Advertencia")
            tBeneficiario.Focus()
        ElseIf strCuentaPlanilla = vbNullString Or strCuentaPlanilla = "" Then
            Validar = False
            MsgBox("La Liquidación: " & Val(teIdLiquidacion.EditValue) & ", no tiene asociada la Cuenta Contable de la Liquidación, por favor verifique para poder continuar", vbOKOnly, "Advertencia")
            deFecha.Select()
            'ElseIf deFecha.EditValue > deFechaPago.EditValue Then
            '    Validar = False
            '    MsgBox("La Fecha de Pago es menor que la Fecha de la Liquidación, por favor verifique y cambie la fecha de pago para poder continuar", vbOKOnly, "Advertencia")
            '    deFechaPago.Select()
        ElseIf Val(teMontoPlanilla.EditValue) > Val(teSaldoLiquidacion.EditValue) Then
            Validar = False
            MsgBox("El Valor Total a Pagar en la Liquidación no puede ser mayor que el Saldo reportado", vbOKOnly, "Advertencia")
            teMontoPlanilla.Select()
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
            deFechaPago.EditValue = IIf(deFechaPago.EditValue = Nothing, Now, deFechaPago.EditValue)
            Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFechaPago.EditValue), "0000"), Format(Month(deFechaPago.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaPago.EditValue), "00"))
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

        If Val(tTC.EditValue) = 0 Then
            MsgBox("Se debe de cargar la Tasa de Cambio para la Fecha utilizada")
        ElseIf Val(tTCP.EditValue) <= 0 Then
            MsgBox("Se debe de cargar la Tasa de Cambio Paralelo para la Fecha utilizada")
            Exit Sub
        Else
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

                objeDocumentos.IdEmpresa = IdEmpresa
                objeDocumentos.IdDocumento = String.Empty
                objeDocumentos.IdBanco = IDBanco
                objeDocumentos.IdCuenta = IdCuenta
                If ceCheque.Checked Then
                    objeDocumentos.IdTipoMovimiento = 13
                    objeDocumentos.Concepto = "Cheque por Pago de Liquidación: " & Val(teIdLiquidacion.EditValue) &
                                                " a favor de: " & tBeneficiario.EditValue
                Else
                    objeDocumentos.IdTipoMovimiento = 14
                    objeDocumentos.Concepto = "Transferencia por Pago de Liquidación: " & Val(teIdLiquidacion.EditValue) &
                                                " a favor de: " & tBeneficiario.EditValue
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
                objeDocumentos.IdEncargado = 0
                objeDocumentos.Encargado = ""
                objeDocumentos.CajaChica = False
                objeDocumentos.IdProveedor = 0
                objeDocumentos.Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFechaPago.EditValue), "0000"), Format(Month(deFechaPago.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFechaPago.EditValue), "00"))

                objeDocumentos.TC = Val(tTC.EditValue)
                objeDocumentos.Conciliado = False
                objeDocumentos.Anulado = False
                objeDocumentos.Contabilizado = False
                objeDocumentos.Comentario = ""
                objeDocumentos.AsientoContable = ""
                objeDocumentos.FechaConciliacion = ""
                objeDocumentos.Moneda = IIf(Moneda = "CORDOBAS", "Cordobas", "Dolares")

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

                objeDocumentos.Uc = Usuario
                objeDocumentos.Um = Usuario

                If Moneda = "CORDOBAS" Then
                    objeDocumentosD.Linea = 1
                    objeDocumentosD.Documento = "Cheque No." & NoCheque & " - " & "Nómina: " & Val(teIdLiquidacion.EditValue) & " - Planilla: " & Val(teSaldoLiquidacion.EditValue)
                    objeDocumentosD.CuentaC = CuentaC
                    objeDocumentosD.NombreCuenta = NombreCuenta

                    objeDocumentosD.RUC = ""
                    objeDocumentosD.RazonSocial = ""
                    objeDocumentosD.Factura = ""
                    objeDocumentosD.SubTotal = 0
                    objeDocumentosD.FechaEmision = Format(deFechaPago.EditValue, "yyyy/MM/dd")
                    objeDocumentosD.IdRetencion = 0
                    objeDocumentosD.NumeroRetencion = String.Empty

                    objeDocumentosD.DebeC = 0
                    objeDocumentosD.DebeU = 0

                    objeDocumentosD.HaberC = Val(teMontoPlanilla.EditValue)
                    objeDocumentosD.HaberU = Math.Round(Val(teMontoPlanilla.EditValue) / (Val(tTC.EditValue)), 2)

                    objeDocumentosD.Um = Usuario
                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                    ChequeTransferenciaPlanilla = objeDocumentos.IdDocumento

                    objeDocumentosD.Linea = 2
                    objeDocumentosD.Documento = "Cheque No." & NoCheque & " - " & "Nómina: " & Val(teIdLiquidacion.EditValue) & " - Planilla: " & Val(teSaldoLiquidacion.EditValue)
                    objeDocumentosD.CuentaC = strCuentaPlanilla
                    objeDocumentosD.NombreCuenta = strDescripcionCCP

                    objeDocumentosD.RUC = ""
                    objeDocumentosD.RazonSocial = ""
                    objeDocumentosD.Factura = ""
                    objeDocumentosD.SubTotal = 0
                    objeDocumentosD.FechaEmision = Format(deFechaPago.EditValue, "yyyy/MM/dd")
                    objeDocumentosD.IdRetencion = 0
                    objeDocumentosD.NumeroRetencion = String.Empty

                    objeDocumentosD.HaberC = 0
                    objeDocumentosD.HaberU = 0

                    objeDocumentosD.DebeC = Val(teMontoPlanilla.EditValue)
                    objeDocumentosD.DebeU = Math.Round(Val(teMontoPlanilla.EditValue) / (Val(tTC.EditValue)), 2)

                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                Else
                    If tasaCambioFM = 0 Then
                        MsgBox("El Tipo de Cambio de Fin de Mes no puede ser cero si el pago se hará en dólares, por favor verifique para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If

                    objeDocumentosD.Linea = 1
                    objeDocumentosD.Documento = "Cheque No." & NoCheque & " - " & "Nómina: " & Val(teIdLiquidacion.EditValue) & " - Planilla: " & Val(teSaldoLiquidacion.EditValue)
                    objeDocumentosD.CuentaC = CuentaC
                    objeDocumentosD.NombreCuenta = NombreCuenta

                    objeDocumentosD.RUC = ""
                    objeDocumentosD.RazonSocial = ""
                    objeDocumentosD.Factura = ""
                    objeDocumentosD.SubTotal = 0
                    objeDocumentosD.FechaEmision = Format(deFechaPago.EditValue, "yyyy/MM/dd")
                    objeDocumentosD.IdRetencion = 0
                    objeDocumentosD.NumeroRetencion = String.Empty

                    objeDocumentosD.DebeC = 0
                    objeDocumentosD.DebeU = 0

                    objeDocumentosD.HaberC = Math.Round(Val(teMontoPlanilla.EditValue) * (Val(tTCP.EditValue)), 4)
                    objeDocumentosD.HaberU = Val(teMontoPlanilla.EditValue)

                    objeDocumentosD.Um = Usuario
                    ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)

                    ChequeTransferenciaPlanilla = objeDocumentos.IdDocumento

                    objeDocumentosD.Linea = 0
                    objeDocumentosD.Documento = "Cheque No." & NoCheque & " - " & "Nómina: " & Val(teIdLiquidacion.EditValue) & " - Planilla: " & Val(teSaldoLiquidacion.EditValue)
                    objeDocumentosD.CuentaC = strCuentaPlanilla
                    objeDocumentosD.NombreCuenta = strDescripcionCCP

                    objeDocumentosD.RUC = ""
                    objeDocumentosD.RazonSocial = ""
                    objeDocumentosD.Factura = ""
                    objeDocumentosD.SubTotal = 0
                    objeDocumentosD.FechaEmision = Format(deFechaPago.EditValue, "yyyy/MM/dd")
                    objeDocumentosD.IdRetencion = 0
                    objeDocumentosD.NumeroRetencion = String.Empty

                    objeDocumentosD.HaberC = 0
                    objeDocumentosD.HaberU = 0

                    objeDocumentosD.DebeC = Math.Round(Val(teMontoPlanilla.EditValue) * (Val(tasaCambioFM)), 4)
                    objeDocumentosD.DebeU = Val(teMontoPlanilla.EditValue)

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
                        objeDocumentosD.CuentaC = dsm.Tables(0).Rows(0).Item(0)
                        objeDocumentosD.NombreCuenta = dsm.Tables(0).Rows(0).Item(1)

                        objeDocumentosD.RUC = ""
                        objeDocumentosD.RazonSocial = ""
                        objeDocumentosD.Factura = ""
                        objeDocumentosD.SubTotal = 0
                        objeDocumentosD.FechaEmision = Format(deFechaPago.EditValue, "yyyy/MM/dd")
                        objeDocumentosD.IdRetencion = 0
                        objeDocumentosD.NumeroRetencion = String.Empty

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
                        objeDocumentosD.CuentaC = dsm.Tables(0).Rows(0).Item(0)
                        objeDocumentosD.NombreCuenta = dsm.Tables(0).Rows(0).Item(1)

                        objeDocumentosD.RUC = ""
                        objeDocumentosD.RazonSocial = ""
                        objeDocumentosD.Factura = ""
                        objeDocumentosD.SubTotal = 0
                        objeDocumentosD.FechaEmision = Format(deFechaPago.EditValue, "yyyy/MM/dd")
                        objeDocumentosD.IdRetencion = 0
                        objeDocumentosD.NumeroRetencion = String.Empty

                        objeDocumentosD.DebeC = 0
                        objeDocumentosD.DebeU = 0
                        objeDocumentosD.HaberC = Math.Round(Val(teMontoPlanilla.EditValue) * (Val(tTCP.EditValue)), 4) - Math.Round(Val(teMontoPlanilla.EditValue) * (Val(tasaCambioFM)), 4)
                        objeDocumentosD.HaberU = (Math.Round(Val(teMontoPlanilla.EditValue) * (Val(tTCP.EditValue)), 4) - Math.Round(Val(teMontoPlanilla.EditValue) * (Val(tasaCambioFM)), 4) / tasaCambioFM)

                        objeDocumentosD.Um = Usuario
                        ObjnDocumentos.acDocumentos(objeDocumentos, objeDocumentosD)
                    End If
                End If

                If ceCheque.Checked Then
                    objnFG.EjecutarComando(String.Format("Update bcBancosDetalles Set NoCheque = {0} Where NoCuenta = '{1}' And id_empresa = {2}", NoCheque, Trim(CuentaB), IdEmpresa))
                End If


                objnFG.EjecutarComando(String.Format("Insert Into dhLiquidacionPagosRealizados
                                                        (
                                                            id_empresa,
                                                            IdLiquidacion,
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
                                                            '{3}',
                                                            '{10}',
                                                            '{4}',
                                                            {5},
                                                            {6},
                                                            {7},
                                                            {8},
                                                            '{9}',
                                                            NULL,
                                                            GETDATE(),
                                                            NULL
                                                        )", IdEmpresa,
                                                    Val(teIdLiquidacion.EditValue),
                                                    Val(teIdEmpleado.EditValue),
                                                    ChequeTransferenciaPlanilla,
                                                    Format(deFechaPago.EditValue, "yyyy/MM/dd"),
                                                    Val(teMontoPlanilla.EditValue),
                                                    tasaCambioFM,
                                                    Val(tTC.EditValue),
                                                    Val(tTCP.EditValue),
                                                    Usuario,
                                                    teReferencia.EditValue))
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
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

    Private Sub glueColaborador_Popup(sender As Object, e As EventArgs)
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
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub tTCP_EditValueChanged(sender As Object, e As EventArgs) Handles tTCP.EditValueChanged
        If Moneda = "DOLARES" And Val(teIdLiquidacion.EditValue) > 0 Then
            teSaldoLiquidacion.EditValue = Math.Round((CargarInfoPlanilla(Val(teIdLiquidacion.EditValue), Val(teIdEmpleado.EditValue)) / Val(tTCP.EditValue)), 2)
        ElseIf Moneda = "CORDOBAS" And Val(teIdLiquidacion.EditValue) > 0 Then
            teSaldoLiquidacion.EditValue = Math.Round((CargarInfoPlanilla(Val(teIdLiquidacion.EditValue), Val(teIdEmpleado.EditValue))), 2)
        End If
        teMontoPlanilla.EditValue = Val(teSaldoLiquidacion.EditValue)
    End Sub

    Private Sub deFechaPago_EditValueChanged(sender As Object, e As EventArgs) Handles deFechaPago.EditValueChanged
        Try
            tTC.EditValue = BuscarTC()
            tTCP.EditValue = Val(tTC.EditValue)
            If Moneda = "DOLARES" And Val(teIdLiquidacion.EditValue) > 0 Then
                teSaldoLiquidacion.EditValue = Math.Round((CargarInfoPlanilla(Val(teIdLiquidacion.EditValue), Val(teIdEmpleado.EditValue)) / Val(tTCP.EditValue)), 6)
            ElseIf Moneda = "CORDOBAS" And Val(teIdLiquidacion.EditValue) > 0 Then
                teSaldoLiquidacion.EditValue = Math.Round((CargarInfoPlanilla(Val(teIdLiquidacion.EditValue), Val(teIdEmpleado.EditValue))), 6)
            End If
            teMontoPlanilla.EditValue = Val(teSaldoLiquidacion.EditValue)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ceCheque_CheckedChanged(sender As Object, e As EventArgs) Handles ceCheque.CheckedChanged
        Try
            If ceCheque.Checked Then
                tBeneficiario.Enabled = True
                teReferencia.Properties.ReadOnly = True
                teReferencia.EditValue = String.Empty
                'tBeneficiario.EditValue = Beneficiario()
            Else
                tBeneficiario.Enabled = False
                teReferencia.Properties.ReadOnly = False
                'tBeneficiario.EditValue = String.Empty
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function Beneficiario() As String
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("Select Q2.Beneficiario
                                                From dhPlanillasxColaborador As Q1
                                                Inner Join dhNominas As Q2 On 
                                                    Q1.id_empresa = Q2.id_empresa And 
                                                    Q1.IdNomina = Q2.IdNomina
                                                Where Q1.id_empresa = {0} And Q1.IdNomina = {1} And Q1.IdPlanilla = {2} And 
                                                (Q1.Pagado Is Null Or Q1.Pagado = 0);", IdEmpresa, Val(teIdLiquidacion.EditValue), Val(teSaldoLiquidacion.EditValue)), "PT")
            Return ds.Tables(0).Rows(0).Item(0)
        Catch ex As Exception
            Return String.Empty
            MsgBox(ex.Message)
        End Try
    End Function
End Class