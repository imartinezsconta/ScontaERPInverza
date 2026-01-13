Imports DevExpress.XtraLayout
Imports DevExpress.XtraBars.Docking2010
Imports Entidades
Imports Negocio
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraEditors.Controls
Imports DevExpress
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraEditors

Partial Public Class xfbcConciliaciones
    Public Transaccion As Boolean
    Dim objnFG As New nFuncionesGenerales
    Dim objeC As New eConciliacion
    Dim objeCD As New eConciliacionDetalle
    Dim objnC As New nConciliacion
    Dim Crear As Boolean = False
    Dim Moneda As String = ""

    Dim nIdBanco As Integer
    Dim nIdCuenta As Integer
    Dim sNoCuenta As String
    Dim sBanco As String

    Private Sub CargarAP()
        ModuloAccesado = 3
        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        gcMaestro.Enabled = Not Opc
        gcDetalle.Enabled = Not Opc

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
                                                        Select  (CONVERT(VARCHAR,Q1.IdBanco) + CONVERT(VARCHAR,Q1.IdCuenta) + CONVERT(VARCHAR,Q1.IdConciliacion)) As Llave,
                                                                Q1.IdBanco,
                                                                Q1.IdCuenta,
                                                                Q1.IdConciliacion,
                                                                Q1.NoCuenta,
                                                                Q2.[Nombre de Cuenta],
                                                                Q2.Me,
                                                                Q1.Fecha,
                                                                Q1.Periodo,
                                                                Q1.TC,
                                                                Case When Q2.Me = 0 
                                                                    Then Q1.SaldoInicial
                                                                    Else 0
                                                                End As SaldoInicial,
                                                                Case When Q2.Me = 0 
                                                                    Then Q1.Ingresos
                                                                    Else 0
                                                                End As Ingresos,
                                                                Case When Q2.Me = 0 
                                                                    Then Q1.Egresos
                                                                    Else 0
                                                                End As Egresos,
                                                                Case When Q2.Me = 0 
                                                                    Then Q1.IngresosFlotantes
                                                                    Else 0
                                                                End As IngresosFlotantes,
                                                                Case When Q2.Me = 0 
                                                                    Then Q1.EgresosFlotantes
                                                                    Else 0
                                                                End As EgresosFlotantes,
                                                                Case When Q2.Me = 0 
                                                                    Then Q1.SaldoFinal
                                                                    Else 0
                                                                End As SaldoFinal,
                                                                Case When Q2.Me = 0 
                                                                    Then Q1.SaldoBanco
                                                                    Else 0
                                                                End As SaldoBanco,
                                                                Case When Q2.Me = 1 
                                                                    Then Q1.SaldoInicialUS
                                                                    Else 0
                                                                End As SaldoInicialUS,
                                                                Case When Q2.Me = 1 
                                                                    Then Q1.IngresosUS
                                                                    Else 0
                                                                End As IngresosUS,
                                                                Case When Q2.Me = 1 
                                                                    Then Q1.EgresosUS
                                                                    Else 0
                                                                End As EgresosUS,
                                                                Case When Q2.Me = 1 
                                                                    Then Q1.IngresosFlotantesUS
                                                                    Else 0
                                                                End As IngresosFlotantesUS,
                                                                Case When Q2.Me = 1 
                                                                    Then Q1.EgresosFlotantesUS
                                                                    Else 0
                                                                End As EgresosFlotantesUS,
                                                                Case When Q2.Me = 1 
                                                                    Then Q1.SaldoFinalUS
                                                                    Else 0
                                                                End As SaldoFinalUS,
                                                                Case When Q2.Me = 1 
                                                                    Then Q1.SaldoBancoUS
                                                                    Else 0
                                                                End As SaldoBancoUS,
                                                                Q1.Finalizada,
                                                                Q1.uc,
                                                                Q1.um,
                                                                Q1.fc,
                                                                Q1.fm
                                                        From bcConciliacion As Q1 
                                                        Inner Join bcBancosDetalles As Q2 On Q1.id_empresa = Q2.id_empresa And
                                                            Q1.IdBanco = Q2.IdBanco And Q1.IdCuenta = Q2.IdCuenta And Q1.NoCuenta = Q2.NoCuenta
                                                        Where Q1.Fecha >= '{0}' And Q1.Fecha <= '{1}' And 
                                                        /*Q2.ME = 0 And*/ Q1.id_empresa = {2} Order By Q1.Fecha,Q2.Me", Fi, Ff, IdEmpresa), "Conciliaciones")
            If dsm.Tables("Conciliaciones").Rows.Count > 0 Then
                objnFG.ConsultaEspecial(dsm, String.Format("Select  (CONVERT(VARCHAR,Q1.IdBanco) + CONVERT(VARCHAR,Q1.IdCuenta) + CONVERT(VARCHAR,Q1.IdConciliacion)) As Llave,
                                                                    Q1.IdBanco,
                                                                    Q1.IdCuenta,
                                                                    Q1.IdConciliacion,
                                                                    Q1.Linea,
                                                                    Q1.IdDocumento,
                                                                    Q1.IdTipoDocumento,
                                                                    Q1.Transaccion As [Ingreso],
                                                                    Q1.Beneficiario,
                                                                    Q1.Fecha,
                                                                    Case When Q2.Me = 0
                                                                        Then Q1.MontoC$
                                                                        Else 0
                                                                    End As MontoC$,
                                                                    Case When Q2.Me = 0
                                                                        Then 0
                                                                        Else Q1.MontoU$
                                                                    End As MontoU$,
                                                                    Q1.TC,
                                                                    Q1.Conciliado,
                                                                    Q1.Banco,
                                                                    Q1.Local
                                                            From bcConciliacionDetalle As Q1
                                                            Inner Join bcBancosDetalles As Q2 On Q1.id_empresa = Q2.id_empresa And 
                                                            Q1.IdBanco = Q2.IdBanco And Q1.IdCuenta = Q2.IdCuenta
                                                            Where Q1.id_empresa = {0}", IdEmpresa), "ConciliacionDetalle")
                dsm.Relations.Add("Maestro-Detalle", dsm.Tables("Conciliaciones").Columns("Llave"), dsm.Tables("ConciliacionDetalle").Columns("Llave"), False)

                gcRegistros.DataSource = dsm.Tables("Conciliaciones")
                gvRegistros.OptionsView.ColumnAutoWidth = False
                gvRegistros.Columns("IdBanco").Visible = False
                gvRegistros.Columns("IdCuenta").Visible = False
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
            ds = objnFG.Consultas(String.Format("Select IdTipoDocumento,
                                                        Descripcion,
                                                        Activo 
                                                From bcTipoDocumento
                                                Where id_empresa = {0}", IdEmpresa), "TipoDocumentos")
            riglueCC.View.Columns.Clear()
            riglueCC.DataSource = ds.Tables(0)
            riglueCC.ValueMember = "IdTipoDocumento"
            riglueCC.DisplayMember = "Descripcion"
            riglueCC.View.OptionsView.ColumnAutoWidth = False
            rigluevCC.BestFitColumns()
            riglueCC.BestFitMode = BestFitMode.BestFitResizePopup

            'ds = objnFG.Consultas(String.Format("Select Q1.IdBanco,
            '                                            Q2.[Nombre Banco],
            '                                            Q1.IdCuenta,
            '                                            Q1.NoCuenta,
            '                                            Q1.[Nombre de Cuenta],
            '                                            Q1.CuentaContable,
            '                                            Q3.Descripcion,
            '                                            Q1.ME 
            '                                    From bcBancosDetalles As Q1 
            '                                    Inner Join bcBancos As Q2 ON Q1.id_empresa = Q2.id_empresa And Q1.IdBanco = Q2.IdBanco 
            '                                    Inner Join cCatalogoContable As Q3 On Q1.CuentaContable = Q3.Cuenta And Q3.id_empresa = Q1.id_empresa
            '                                    Where Q1.Activa = 1 And Q1.id_empresa = {0} /*And Q1.ME = 0*/", IdEmpresa), "CuentasBancos")
            'gluevCuentasBancos.Columns.Clear()
            'glueCuentasBancos.Properties.DataSource = ds.Tables(0)
            'glueCuentasBancos.Properties.ValueMember = "NoCuenta"
            'glueCuentasBancos.Properties.DisplayMember = "Nombre de Cuenta"
            'gluevCuentasBancos.OptionsView.ColumnAutoWidth = False
            'gluevCuentasBancos.BestFitColumns()
            'glueCuentasBancos.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarCuentasBancos()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("Select Q1.IdBanco,
                                                        Q2.[Nombre Banco],
                                                        Q1.IdCuenta,
                                                        Q1.NoCuenta,
                                                        Q1.[Nombre de Cuenta],
                                                        Q1.CuentaContable,
                                                        Q3.Descripcion,
                                                        Q1.ME 
                                                From bcBancosDetalles As Q1 
                                                Inner Join bcBancos As Q2 ON Q1.id_empresa = Q2.id_empresa And Q1.IdBanco = Q2.IdBanco 
                                                Inner Join cCatalogoContable As Q3 On Q1.CuentaContable = Q3.Cuenta And Q3.id_empresa = Q1.id_empresa
                                                Where Q1.Activa = 1 And Q1.id_empresa = {0} And Q1.ME = {1}", IdEmpresa, IIf(Moneda = "C$", 0, 1)), "CuentasBancos")
            gluevCuentasBancos.Columns.Clear()
            glueCuentasBancos.Properties.DataSource = ds.Tables(0)
            glueCuentasBancos.Properties.ValueMember = "NoCuenta"
            glueCuentasBancos.Properties.DisplayMember = "Nombre de Cuenta"
            gluevCuentasBancos.OptionsView.ColumnAutoWidth = False
            gluevCuentasBancos.BestFitColumns()
            glueCuentasBancos.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Limpiar()
        Try
            tID.Text = String.Empty
            glueCuentasBancos.EditValue = "-1"
            deFecha.EditValue = Now
            tPeriodo.Text = String.Empty
            tTC.Text = "0.0000"
            teSaldoInicial.Text = "0.00"
            teIngresos.Text = "0.00"
            teEgresos.Text = "0.00"
            teSaldoFinal.Text = "0.00"
            teIngresosFlotantes.Text = "0.00"
            teEgresosFlotantes.Text = "0.00"
            teSaldoFinalBanco.Text = "0.00"
            gvDetalleEntrada.Columns.Clear()
            gcDetalleEntrada.DataSource = Nothing
            glueCuentasBancos.EditValue = -1
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarMaestro(ByVal IdBanco As Integer, ByVal IdCuenta As Integer, ByVal NoCuenta As String, ByVal Conciliacion As Integer)
        Dim ds As New DataSet

        If Moneda = "C$" Then
            ds = objnFG.Consultas(String.Format("Select IdBanco,
                                                        IdCuenta,
                                                        IdConciliacion,
                                                        NoCuenta,
                                                        Fecha,
                                                        Periodo,
                                                        TC,
                                                        SaldoInicial,
                                                        Ingresos,
                                                        Egresos,
                                                        IngresosFlotantes,
                                                        EgresosFlotantes,
                                                        SaldoFinal,
                                                        SaldoBanco 
                                                From bcConciliacion 
                                                Where id_empresa = {0} And IdBanco = {1} And 
                                                IdCuenta = {2} And NoCuenta = '{3}' And IdConciliacion = {4}",
                                                IdEmpresa, IdBanco, IdCuenta, NoCuenta, Conciliacion), "Conciliacion")
        Else
            ds = objnFG.Consultas(String.Format("Select IdBanco,
                                                        IdCuenta,
                                                        IdConciliacion,
                                                        NoCuenta,
                                                        Fecha,
                                                        Periodo,
                                                        TC,
                                                        SaldoInicialUS,
                                                        IngresosUS,
                                                        EgresosUS,
                                                        IngresosFlotantesUS,
                                                        EgresosFlotantesUS,
                                                        SaldoFinalUS,
                                                        SaldoBancoUS 
                                                From bcConciliacion Where id_empresa = {0} 
                                                And IdBanco = {1} And IdCuenta = {2} And NoCuenta = '{3}' And IdConciliacion = {4}",
                                                IdEmpresa, IdBanco, IdCuenta, NoCuenta, Conciliacion), "Conciliacion")
        End If

        If ds.Tables(0).Rows.Count > 0 Then
            deFecha.EditValue = ds.Tables(0).Rows(0).Item(4)
            tPeriodo.EditValue = ds.Tables(0).Rows(0).Item(5)
            teSaldoInicial.EditValue = ds.Tables(0).Rows(0).Item(7)
            teIngresos.EditValue = ds.Tables(0).Rows(0).Item(8)
            teEgresos.EditValue = ds.Tables(0).Rows(0).Item(9)
            teIngresosFlotantes.EditValue = ds.Tables(0).Rows(0).Item(10)
            teEgresosFlotantes.EditValue = ds.Tables(0).Rows(0).Item(11)
            teSaldoFinal.EditValue = ds.Tables(0).Rows(0).Item(12)
            teSaldoFinalBanco.EditValue = ds.Tables(0).Rows(0).Item(13)
            glueCuentasBancos.EditValue = ds.Tables(0).Rows(0).Item(3)
            tID.EditValue = ds.Tables(0).Rows(0).Item(2)
            teSaldoFinalConciliacion.EditValue = ds.Tables(0).Rows(0).Item(13) - ds.Tables(0).Rows(0).Item(11) + ds.Tables(0).Rows(0).Item(10) - ds.Tables(0).Rows(0).Item(12)
            If Val(teSaldoFinalConciliacion.EditValue) = 0 Then
                lblCExitosa.Visible = True
                LayoutControlItem12.ContentVisible = True
            Else
                lblCExitosa.Visible = False
                LayoutControlItem12.ContentVisible = False
            End If
        End If
    End Sub

    Private Sub CargarDetalle(ByVal IdBanco As Integer, ByVal IdCuenta As Integer, ByVal NoCuenta As String, ByVal Conciliacion As Integer)
        Dim ds As New DataSet
        Try
            CargarAuxiliares()
            If Moneda = "C$" Then
                ds = objnFG.Consultas(String.Format("Select Linea,
                                                            IdDocumento,
                                                            IdTipoDocumento,
                                                            Transaccion As [Ingreso],
                                                            Beneficiario,
                                                            NoDocumento,
                                                            Concepto,
                                                            Fecha,
                                                            MontoC$,
                                                            TC,
                                                            Conciliado,
                                                            Banco,
                                                            Local
                                                    From bcConciliacionDetalle 
                                                    Where id_empresa = {0} And IdConciliacion = {3}  And IdBanco = {1} And IdCuenta = {2} 
                                                    Order By Fecha,Ingreso Desc,IdDocumento ",
                                                    IdEmpresa, IdBanco, IdCuenta, Conciliacion), "DocumentosDetalle")
                If ds.Tables(0).Rows.Count = 0 Then
                    MsgBox("No hay detalle para esta Conciliación, por favor verifique", vbOKOnly, "Advertencia")
                    Exit Sub
                End If
                gvDetalleEntrada.Columns.Clear()
                gcDetalleEntrada.DataSource = ds.Tables(0)
                gvDetalleEntrada.Columns("Linea").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Linea").Width = 40
                gvDetalleEntrada.Columns("IdTipoDocumento").ColumnEdit = riglueCC
                gvDetalleEntrada.Columns("IdTipoDocumento").Width = 80
                gvDetalleEntrada.Columns("IdDocumento").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("IdDocumento").Width = 60
                gvDetalleEntrada.Columns("IdTipoDocumento").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Ingreso").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Ingreso").Width = 40
                gvDetalleEntrada.Columns("Beneficiario").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Beneficiario").Width = 150
                gvDetalleEntrada.Columns("NoDocumento").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("NoDocumento").Width = 100
                gvDetalleEntrada.Columns("Concepto").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Concepto").Width = 250
                gvDetalleEntrada.Columns("Fecha").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("MontoC$").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("TC").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Conciliado").OptionsColumn.AllowEdit = True
                gvDetalleEntrada.Columns("Conciliado").Width = 50
                gvDetalleEntrada.Columns("Banco").OptionsColumn.AllowEdit = True
                gvDetalleEntrada.Columns("Banco").Width = 50
                gvDetalleEntrada.Columns("Local").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Local").Width = 50

                ritDebeC.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
                ritDebeC.Mask.EditMask = "n2"
                ritDebeC.DisplayFormat.FormatType = Utils.FormatType.Numeric
                ritDebeC.DisplayFormat.FormatString = "n2"


                gvDetalleEntrada.Columns("MontoC$").ColumnEdit = ritDebeC

                gvDetalleEntrada.OptionsView.ColumnAutoWidth = False

                gvDetalleEntrada.GroupSummary.Add()
                gvDetalleEntrada.Columns.Item("MontoC$").Summary.Add(Data.SummaryItemType.Sum, "MontoC$", "{0:n2}")
            Else
                ds = objnFG.Consultas(String.Format("Select Linea,
                                                            IdDocumento,
                                                            IdTipoDocumento,
                                                            Transaccion As [Ingreso],
                                                            Beneficiario,
                                                            NoDocumento,
                                                            Concepto,
                                                            Fecha,
                                                            MontoU$,
                                                            TC,
                                                            Conciliado,
                                                            Banco,
                                                            Local
                                                    From bcConciliacionDetalle 
                                                    Where id_empresa = {0} And IdConciliacion = {3} And IdBanco = {1} And IdCuenta = {2} 
                                                    Order By Fecha,Ingreso Desc,IdDocumento ",
                                                    IdEmpresa, IdBanco, IdCuenta, Conciliacion), "DocumentosDetalle")
                gvDetalleEntrada.Columns.Clear()
                gcDetalleEntrada.DataSource = ds.Tables(0)
                gvDetalleEntrada.Columns("Linea").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Linea").Width = 40
                gvDetalleEntrada.Columns("IdTipoDocumento").ColumnEdit = riglueCC
                gvDetalleEntrada.Columns("IdTipoDocumento").Width = 80
                gvDetalleEntrada.Columns("IdDocumento").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("IdDocumento").Width = 60
                gvDetalleEntrada.Columns("IdTipoDocumento").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Ingreso").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Ingreso").Width = 40
                gvDetalleEntrada.Columns("Beneficiario").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Beneficiario").Width = 150
                gvDetalleEntrada.Columns("NoDocumento").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("NoDocumento").Width = 100
                gvDetalleEntrada.Columns("Concepto").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Concepto").Width = 250
                gvDetalleEntrada.Columns("Fecha").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("MontoU$").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("TC").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Conciliado").OptionsColumn.AllowEdit = True
                gvDetalleEntrada.Columns("Conciliado").Width = 50
                gvDetalleEntrada.Columns("Banco").OptionsColumn.AllowEdit = True
                gvDetalleEntrada.Columns("Banco").Width = 50
                gvDetalleEntrada.Columns("Local").OptionsColumn.AllowEdit = False
                gvDetalleEntrada.Columns("Local").Width = 50

                ritDebeC.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
                ritDebeC.Mask.EditMask = "n2"
                ritDebeC.DisplayFormat.FormatType = Utils.FormatType.Numeric
                ritDebeC.DisplayFormat.FormatString = "n2"


                gvDetalleEntrada.Columns("MontoU$").ColumnEdit = ritDebeC

                gvDetalleEntrada.OptionsView.ColumnAutoWidth = False

                gvDetalleEntrada.GroupSummary.Add()
                gvDetalleEntrada.Columns.Item("MontoU$").Summary.Add(Data.SummaryItemType.Sum, "MontoU$", "{0:n2}")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Refrescar"
                    ActualizarAP()
                    ModuloAccesado = 3
                    CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, True)
                Case "Cordobas"
                    Try
                        Habilitar(False)
                        Limpiar()
                        CargarAuxiliares()
                        Moneda = "C$"
                        CargarCuentasBancos()
                        LabelControl15.Text = "Conciliación de Cuentas de Banco en Córdobas (C$)"
                        xtcPestañas.SelectedTabPageIndex = 1
                        deFecha.EditValue = Now
                        deFecha.Focus()
                        tID.Text = "0"
                        Crear = True
                        deFecha.Enabled = True
                        teSaldoFinalBanco.Enabled = True
                        glueCuentasBancos.Focus()
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Dolares"
                    Try
                        Habilitar(False)
                        Limpiar()
                        CargarAuxiliares()
                        Moneda = "U$"
                        CargarCuentasBancos()
                        LabelControl15.Text = "Conciliación de Cuentas de Banco en Dólares (U$)"
                        xtcPestañas.SelectedTabPageIndex = 1
                        deFecha.EditValue = Now
                        deFecha.Focus()
                        tID.Text = "0"
                        Crear = True
                        deFecha.Enabled = True
                        teSaldoFinalBanco.Enabled = True
                        glueCuentasBancos.Focus()
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Borrar"
                    If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    If gvRegistros.GetFocusedRowCellValue("Finalizada") Then
                        MsgBox("No se puede Borrar la Conciliación porque ya esta Finalizada", vbOKOnly, "Advertencia")
                        Exit Sub
                    Else
                        If MsgBox("¿Esta seguro que desea Borrar la Conciliación?", vbYesNo, "Empresa: " & IdEmpresa & " - " & RazonSocial) = vbYes Then
                            objnFG.EjecutarComando(String.Format(
                                        "Update bcDocumentos 
                                         Set 
                                            Conciliado = 0, 
                                            FechaConciliacion = NULL 
                                        Where id_empresa = {0} And IdDocumento IN
                                            (Select IdDocumento From bcConciliacionDetalle 
                                            Where id_empresa = {0} And IdConciliacion = {3} And IdBanco = {1}
                                            And IdCuenta = {2} And IdDocumento = bcDocumentos.IdDocumento) 
                                            And IdTipoDocumento <> 6 And IdBanco = {1} And IdCuenta = {2};

                                        Update bcDocumentos 
                                        Set 
                                            [Conciliado Destino] = 0, 
                                            FechaConciliacion = NULL 
                                        Where id_empresa = {0} And IdDocumento IN
                                            (Select IdDocumento From bcConciliacionDetalle 
                                            Where id_empresa = {0} And IdConciliacion = {3} And IdBanco = {1}
                                            And IdCuenta = {2} And IdDocumento = bcDocumentos.IdDocumento 
                                            And Transaccion = 1) And IdTipoDocumento = 6 And IdBanco = {1} And IdCuenta = {2};

                                        Update bcDocumentos 
                                        Set 
                                            Conciliado = 0, 
                                            FechaConciliacion = NULL 
                                        Where id_empresa = {0} And IdDocumento IN
                                            (Select IdDocumento From bcConciliacionDetalle 
                                            Where id_empresa = {0} And IdConciliacion = {3} And IdBanco = {2}
                                            And IdCuenta = {2} And IdDocumento = bcDocumentos.IdDocumento 
                                            And Transaccion = 0) And IdTipoDocumento = 6 And IdBanco = {1} And IdCuenta = {2};

                                        Delete From bcConciliacionDetalle Where id_empresa = {0} And IdBanco = {1} And IdCuenta = {2} And IdConciliacion = {3};

                                        Delete From bcConciliacion Where id_empresa = {0} And IdBanco = {1} And IdCuenta = {2} And IdConciliacion = {3}; ",
                                        IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdBanco"),
                                        gvRegistros.GetFocusedRowCellValue("IdCuenta"), gvRegistros.GetFocusedRowCellValue("IdConciliacion")))
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Empresa: " & IdEmpresa & " - " & RazonSocial)
                            ActualizarAP()
                        Else
                            Exit Sub
                        End If
                    End If
                Case "Reactivar"
                    If MesCerrado(Year(gvRegistros.GetFocusedRowCellValue("Fecha")), Month(gvRegistros.GetFocusedRowCellValue("Fecha"))) Then
                        MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    If gvRegistros.GetFocusedRowCellValue("Finalizada") = True Then
                        If MsgBox("¿Esta seguro(a) que desea Habilitar esta Conciliación?", vbYesNo, "Por favor Seleccione Si o No") = vbYes Then
                            objnFG.EjecutarComando(String.Format(
                                            "Update bcConciliacion
                                            Set
                                                Finalizada = 0
                                            Where id_empresa = {0} And IdConciliacion = {1} And IdBanco = {2} And IdCuenta = {3};

                                            Update bcDocumentos
                                            Set
                                                Conciliado = 0,
                                                FechaConciliacion = Null
                                            Where id_empresa = {0} And IdDocumento IN
                                            (Select IdDocumento From bcConciliacionDetalle
                                            Where id_empresa = {0} And IdConciliacion = {1} And IdBanco = {2} And IdCuenta = {3} And IdTipoDocumento <> 6)
                                            And IdTipoDocumento <> 6 And IdBanco = {2} And IdCuenta = {3};

                                            Update bcDocumentos
                                            Set
                                                Conciliado = 0,
                                                FechaConciliacion = Null
                                            Where id_empresa = {0} And IdDocumento IN
                                            (Select IdDocumento From bcConciliacionDetalle Where id_empresa = {0} And IdConciliacion = {1} And IdBanco = {2} And IdCuenta = {3}
                                            And IdTipoDocumento = 6 And Transaccion = 0)
                                            And IdTipoDocumento = 6 AND IdBanco = {2} AND IdCuenta = {3};

                                            Update bcDocumentos
                                            Set
                                                [Conciliado Destino] = 0,
                                                FechaConciliacion = Null
                                            Where id_empresa = {0} And IdDocumento IN
                                            (Select IdDocumento From bcConciliacionDetalle Where id_empresa = {0} And IdConciliacion = {1} And IdBanco = {2} And IdCuenta = {3}
                                            And IdTipoDocumento = 6  And Transaccion = 1) 
                                            And IdTipoDocumento = 6 And IdBancoD = {2} And IdCuentaD = {3};", IdEmpresa, gvRegistros.GetFocusedRowCellValue("IdConciliacion"),
                                            gvRegistros.GetFocusedRowCellValue("IdBanco"), gvRegistros.GetFocusedRowCellValue("IdCuenta")))
                        End If
                        MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                        CargarAP()
                        Habilitar(True)
                        ModuloAccesado = 3
                        CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
                        ActualizarAP()
                        tID.Text = "0"
                        teSaldoFinalBanco.EditValue = "0.00"
                    Else
                        MsgBox("No se puede Reactivar esta Conciliación porque no esta Finalizada, por favor verifique", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfbcConciliaciones_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarAP()
        Habilitar(True)
        ActualizarAP()

        With Me.glueCuentasBancos.Properties
            .PopupFilterMode = PopupFilterMode.Contains
            .TextEditStyle = TextEditStyles.Standard
            .AutoComplete = False
        End With

        tID.Text = "0"
        teSaldoFinalBanco.EditValue = "0.00"
    End Sub

    Private Sub wuiBotonesAcciones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotonesAcciones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString

            Select Case tag
                Case "Actualizar Catalogos"
                    CargarAuxiliares()
                Case "Finalizar"
                    Dim strFecha As String = Format(deFecha.EditValue, "yyyy/MM/dd")
                    If (Math.Round(Val(teSaldoFinalConciliacion.EditValue), 2) = 0) Then
                        If MsgBox("¿Esta seguro que desea Finalizar la Conciliación Bancaria?, una vez que lo haga no podrá editar este registro y su Saldo Final será el Saldo Inicial del siguiente mes", vbYesNo, "Advertencia") = vbYes Then
                            objnFG.EjecutarComando(String.Format("
                                                            Update bcConciliacion 
                                                            Set 
                                                                Finalizada = 1,
                                                                um = '{5}',
                                                                fm = GETDATE()
                                                            Where id_empresa = {0} And IdConciliacion = {1} And
                                                            IdBanco = {2} And IdCuenta = {3};

                                                            Update bcDocumentos 
                                                            Set 
                                                                Conciliado = 1, 
                                                                FechaConciliacion = '{4}' 
                                                            Where id_empresa = {0} And IdDocumento IN 
                                                                (Select IdDocumento From bcConciliacionDetalle Where id_empresa = {0} And IdConciliacion = {1} And IdBanco = {2}
                                                                And IdCuenta = {3} And IdDocumento = bcDocumentos.IdDocumento And Conciliado = 1) 
                                                            And IdTipoDocumento <> 6 And IdBanco = {2} And IdCuenta = {3};

                                                            Update bcDocumentos 
                                                            Set 
                                                                Conciliado = 1, 
                                                                FechaConciliacion = '{4}' 
                                                            Where id_empresa = {0} And IdDocumento IN
                                                                (Select IdDocumento From bcConciliacionDetalle Where id_empresa = {0} And IdConciliacion = {1} And IdBanco = {2}
                                                                And IdCuenta = {3} And IdDocumento = bcDocumentos.IdDocumento And Conciliado = 1 And Transaccion = 0) 
                                                            And IdTipoDocumento = 6  And IdBanco = {2} And IdCuenta = {3};

                                                            Update bcDocumentos 
                                                            Set 
                                                                [Conciliado Destino] = 1, 
                                                                FechaConciliacion = '{4}' 
                                                            Where id_empresa = {0} And IdDocumento IN
                                                                (Select IdDocumento From bcConciliacionDetalle Where id_empresa = {0} And IdConciliacion = {1} And IdBanco = {2}
                                                                And IdCuenta = {3} And IdDocumento = bcDocumentos.IdDocumento And Conciliado = 1 And Transaccion = 1) 
                                                            And IdTipoDocumento = 6 And IdBancoD = {2} And IdCuentaD = {3}; ",
                                               IdEmpresa,
                                               Val(tID.EditValue),
                                               glueCuentasBancos.GetSelectedDataRow("IdBanco"),
                                               glueCuentasBancos.GetSelectedDataRow("IdCuenta"),
                                               strFecha,
                                               Usuario))
                            MsgBox("Operación Realizada con Exito, la Conciliación Bancaria ha sido Finalizada", vbOKOnly, "Felicidades")
                            Habilitar(True)
                            Limpiar()
                            xtcPestañas.SelectedTabPageIndex = 0
                            CargarAP()
                            ModuloAccesado = 3
                            CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
                            ActualizarAP()
                            CargarAuxiliares()
                            tID.Text = "0"
                            teSaldoFinalBanco.EditValue = "0.00"
                        End If
                    Else
                        MsgBox("No puede Finalizar la Conciliación Bancaria pues los Saldos entre Banco y Local no coinciden", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                Case "Crear - Actualizar"
                    If tTC.EditValue = 0 Then
                        MsgBox("Cargar Tasa de Cambio para este mes", vbOKOnly, "Advertencia")
                    Else
                        Try
                            If Validar() = True Then
                                Dim ds As New DataSet

                                If tID.Text = vbNullString Or Val(tID.EditValue) = 0 Then
                                    If Moneda = "C$" Then
                                        ds = objnFG.Consultas(String.Format("
                                                    If Exists(  Select IdConciliacion From 
                                                                bcConciliacion Where id_empresa = {0} And IdBanco = {1} And IdCuenta = {2}) 
                                                    Begin 
	                                                    SELECT	Q.SaldoFinal FROM
	                                                    (
		                                                    SELECT	ROW_NUMBER() OVER (ORDER BY bc.IdConciliacion DESC) AS Id,* 
		                                                    FROM bcConciliacion AS bc
		                                                    WHERE bc.id_empresa = {0} AND bc.IdBanco = {1} AND bc.IdCuenta = {2} AND bc.Fecha < '{3}'
	                                                    ) AS Q
	                                                    WHERE Q.Id = 1
                                                    END 
                                                    ELSE 
                                                    BEGIN 
	                                                    SELECT bbd.SaldoInicial FROM bcBancosDetalles AS bbd WHERE bbd.id_empresa = {0} AND bbd.IdBanco = {1} AND bbd.IdCuenta = {2} 
                                                    END;",
                                                    IdEmpresa,
                                                    glueCuentasBancos.GetSelectedDataRow("IdBanco"),
                                                    glueCuentasBancos.GetSelectedDataRow("IdCuenta"),
                                                    Format(deFecha.EditValue, "yyyy/MM/dd")), "BuscaSaldoInicial")
                                    Else
                                        ds = objnFG.Consultas(String.Format("
                                                    If Exists(  Select IdConciliacion From 
                                                                bcConciliacion Where id_empresa = {0} And IdBanco = {1} And IdCuenta = {2}) 
                                                    Begin 
	                                                    SELECT	Q.SaldoFinalUS FROM
	                                                    (
		                                                    SELECT	ROW_NUMBER() OVER (ORDER BY bc.IdConciliacion DESC) AS Id,* 
		                                                    FROM bcConciliacion AS bc
		                                                    WHERE bc.id_empresa = {0} AND bc.IdBanco = {1} AND bc.IdCuenta = {2} AND bc.Fecha < '{3}'
	                                                    ) AS Q
	                                                    WHERE Q.Id = 1
                                                    END 
                                                    ELSE 
                                                    BEGIN 
	                                                    SELECT bbd.SaldoInicial FROM bcBancosDetalles AS bbd WHERE bbd.id_empresa = {0} AND bbd.IdBanco = {1} AND bbd.IdCuenta = {2} 
                                                    END;",
                                                    IdEmpresa,
                                                    glueCuentasBancos.GetSelectedDataRow("IdBanco"),
                                                    glueCuentasBancos.GetSelectedDataRow("IdCuenta"),
                                                    Format(deFecha.EditValue, "yyyy/MM/dd")), "BuscaSaldoInicial")
                                    End If
                                    'ds = objnFG.Consultas(String.Format("If Exists(Select IdConciliacion From bcConciliacion Where id_empresa = {0} And IdBanco = {1} And IdCuenta = {2} And Finalizada = 1) " &
                                    '                    "Begin SELECT bc.SaldoFinal FROM bcConciliacion AS bc WHERE bc.id_empresa = {0} And IdBanco = {1} And bc.IdCuenta = 2 AND bc.Finalizada = 1 " &
                                    '                    "      GROUP BY bc.IdConciliacion,bc.SaldoFinal	HAVING bc.IdConciliacion = MAX(bc.IdConciliacion) END " &
                                    '                    "ELSE BEGIN SELECT bbd.SaldoInicial FROM bcBancosDetalles AS bbd WHERE bbd.id_empresa = {0} AND bbd.IdBanco = {1} AND bbd.IdCuenta = {2} END; ",
                                    '                     IdEmpresa, glueCuentasBancos.GetSelectedDataRow("IdBanco"), glueCuentasBancos.GetSelectedDataRow("IdCuenta")), "BuscaSaldoInicial")

                                    If ds.Tables(0).Rows.Count > 0 Then
                                        teSaldoInicial.EditValue = ds.Tables(0).Rows(0).Item(0)
                                    Else
                                        teSaldoInicial.EditValue = 0
                                    End If

                                    objeC.IdEmpresa = IdEmpresa
                                    objeC.IdConciliacion = IIf(tID.Text = vbNullString, "", tID.Text)
                                    objeC.IdBanco = glueCuentasBancos.GetSelectedDataRow("IdBanco")
                                    objeC.IdCuenta = glueCuentasBancos.GetSelectedDataRow("IdCuenta")
                                    objeC.NoCuenta = glueCuentasBancos.GetSelectedDataRow("NoCuenta")
                                    objeC.Fecha = Format(deFecha.EditValue, "yyyy/MM/dd")
                                    objeC.Periodo = Year(deFecha.EditValue) * 100 + Month(deFecha.EditValue)
                                    objeC.TC = Val(tTC.EditValue)
                                    If Moneda = "C$" Then
                                        objeC.SaldoInicial = Val(teSaldoInicial.EditValue)
                                        objeC.Ingresos = Val(teIngresos.EditValue)
                                        objeC.Egresos = Val(teEgresos.EditValue)
                                        objeC.IngresosFlotantes = 0
                                        objeC.EgresosFlotantes = 0
                                        objeC.SaldoFinal = 0
                                        objeC.SaldoInicialD = 0
                                        objeC.IngresosD = 0
                                        objeC.EgresosD = 0
                                        objeC.IngresosFlotantesD = 0
                                        objeC.EgresosFlotantesD = 0
                                        objeC.SaldoFinalD = 0
                                        objeC.SaldoBanco = Val(teSaldoFinalBanco.EditValue)
                                        objeC.SaldoBancoD = 0
                                    Else
                                        objeC.SaldoInicial = 0
                                        objeC.Ingresos = 0
                                        objeC.Egresos = 0
                                        objeC.IngresosFlotantes = 0
                                        objeC.EgresosFlotantes = 0
                                        objeC.SaldoFinal = 0
                                        objeC.SaldoInicialD = Val(teSaldoInicial.EditValue)
                                        objeC.IngresosD = Val(teIngresos.EditValue)
                                        objeC.EgresosD = Val(teEgresos.EditValue)
                                        objeC.IngresosFlotantesD = 0
                                        objeC.EgresosFlotantesD = 0
                                        objeC.SaldoFinalD = 0
                                        objeC.SaldoBanco = 0
                                        objeC.SaldoBancoD = Val(teSaldoFinalBanco.EditValue)
                                    End If
                                    objeC.DiferencialCambiario = 0
                                    objeC.Finalizada = False
                                    objeC.Uc = Usuario

                                    If Moneda = "C$" Then
                                        objnC.spbcConciliacionCordobas(objeC, objeCD)
                                    Else
                                        objnC.spbcConciliacionDolares(objeC, objeCD)
                                        'objnC.spbcConciliacionCordobas(objeC, objeCD)
                                    End If

                                    tID.Text = objeC.IdConciliacion
                                Else
                                    objnFG.EjecutarComando(String.Format("Execute spActualizarConciliacion {0},{1},{2},'{3}',{4},'{5}','{6}'", IdEmpresa,
                                                             glueCuentasBancos.GetSelectedDataRow("IdBanco"), glueCuentasBancos.GetSelectedDataRow("IdCuenta"),
                                                             glueCuentasBancos.GetSelectedDataRow("NoCuenta"), Val(tID.EditValue), Format(deFecha.EditValue, "yyyy/MM/dd"),
                                                             Usuario))
                                End If

                                CargarMaestro(glueCuentasBancos.GetSelectedDataRow("IdBanco"), glueCuentasBancos.GetSelectedDataRow("IdCuenta"),
                                  glueCuentasBancos.GetSelectedDataRow("NoCuenta"), Val(tID.EditValue))
                                CargarDetalle(glueCuentasBancos.GetSelectedDataRow("IdBanco"), glueCuentasBancos.GetSelectedDataRow("IdCuenta"),
                                  glueCuentasBancos.GetSelectedDataRow("NoCuenta"), Val(tID.EditValue))
                                CargarAuxiliares()
                                CargarCuentasBancos()
                                gcDetalle.Enabled = True
                            End If

                        Catch ex As Exception
                            MsgBox(ex.Message)
                            CargarDetalle(glueCuentasBancos.GetSelectedDataRow("IdBanco"), glueCuentasBancos.GetSelectedDataRow("IdCuenta"),
                                  glueCuentasBancos.GetSelectedDataRow("NoCuenta"), Val(tID.EditValue))
                        End Try
                    End If
                Case "Marcar Todo"
                    Dim i As Integer = 0

                    Try
                        For i = 0 To gvDetalleEntrada.RowCount - 1
                            gvDetalleEntrada.SetRowCellValue(i, "Banco", True)
                            gvDetalleEntrada.SetRowCellValue(i, "Conciliado", True)
                        Next
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Desmarcar Todo"
                    Dim i As Integer = 0

                    Try
                        For i = 0 To gvDetalleEntrada.RowCount - 1
                            gvDetalleEntrada.SetRowCellValue(i, "Banco", False)
                            gvDetalleEntrada.SetRowCellValue(i, "Conciliado", False)
                        Next
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Aplicar Detalle"
                    AplicarDetallesConciliacion()
                Case "Regresar"
                    'Close()
                    Habilitar(True)
                    Limpiar()
                    xtcPestañas.SelectedTabPageIndex = 0
                    ModuloAccesado = 3
                    CargarFechas(ModuloAccesado, deFi.EditValue, deFf.EditValue, False)
                    CargarAP()
                    ActualizarAP()
                    CargarAuxiliares()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvDetalleEntrada_InitNewRow(sender As Object, e As InitNewRowEventArgs) Handles gvDetalleEntrada.InitNewRow
        Dim Vista As GridView = CType(sender, GridView)
        If Moneda = "C$" Then
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Linea"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdDocumento"), "")
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdTipoDocumento"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Transaccion"), False)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Beneficiario"), "")
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("NoDocumento"), "")
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Concepto"), "")
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Fecha"), String.Format(Now(), "yyyy/MM/dd"))
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("MontoC$"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("TC"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Conciliado"), False)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Banco"), False)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Local"), False)
            deFecha.Enabled = False
        Else
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Linea"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdDocumento"), "")
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("IdTipoDocumento"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Transaccion"), False)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Beneficiario"), "")
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("NoDocumento"), "")
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Concepto"), "")
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Fecha"), String.Format(Now(), "yyyy/MM/dd"))
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("MontoU$"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("TC"), 0)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Conciliado"), False)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Banco"), False)
            Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Local"), False)
            deFecha.Enabled = False
        End If
    End Sub

    Private Sub gvDetalleEntrada_InvalidRowException(sender As Object, e As InvalidRowExceptionEventArgs) Handles gvDetalleEntrada.InvalidRowException
        e.ExceptionMode = ExceptionMode.NoAction
    End Sub

    Private Sub gcRegistros_DoubleClick(sender As Object, e As EventArgs) Handles gcRegistros.DoubleClick
        If gvRegistros.GetFocusedRowCellValue("Finalizada") = True Then
            MsgBox("La Conciliación no puede ser editada ya que ha sido Finalizada, por favor verifique", vbOKOnly, "Advertencia")
            Exit Sub
        End If
        Habilitar(False)
        Limpiar()
        CargarAuxiliares()
        xtcPestañas.SelectedTabPageIndex = 1
        deFecha.Focus()
        Crear = False
        If gvRegistros.GetFocusedRowCellValue("Me") = True Then
            Moneda = "U$"
            LabelControl15.Text = "Conciliación de Cuentas de Banco en Dólares (U$)"
        Else
            Moneda = "C$"
            LabelControl15.Text = "Conciliación de Cuentas de Banco en Córdobas (C$)"
        End If
        CargarCuentasBancos()
        CargarMaestro(gvRegistros.GetFocusedRowCellValue("IdBanco"), gvRegistros.GetFocusedRowCellValue("IdCuenta"),
                      gvRegistros.GetFocusedRowCellValue("NoCuenta"), gvRegistros.GetFocusedRowCellValue("IdConciliacion"))
        CargarDetalle(gvRegistros.GetFocusedRowCellValue("IdBanco"), gvRegistros.GetFocusedRowCellValue("IdCuenta"),
                      gvRegistros.GetFocusedRowCellValue("NoCuenta"), gvRegistros.GetFocusedRowCellValue("IdConciliacion"))
    End Sub

    Private Sub gvRegistros_MasterRowExpanded(sender As Object, e As CustomMasterRowEventArgs) Handles gvRegistros.MasterRowExpanded
        Dim v As New GridView
        v = gvRegistros.GetDetailView(e.RowHandle, e.RelationIndex)
        v.OptionsView.ColumnAutoWidth = False
        v.BestFitColumns()
    End Sub

    Private Sub deFecha_EditValueChanged(sender As Object, e As EventArgs) Handles deFecha.EditValueChanged
        tTC.EditValue = BuscarTC()
        tPeriodo.Text = Year(deFecha.EditValue) & Format(Month(deFecha.EditValue), "00")
    End Sub

    Private Sub tTC_EditValueChanged(sender As Object, e As EventArgs) Handles tTC.EditValueChanged
        tTC.EditValue = BuscarTC()
    End Sub

    Private Sub glueCuentasBancos_EditValueChanged(sender As Object, e As EventArgs) Handles glueCuentasBancos.EditValueChanged
        Try
            If glueCuentasBancos.EditValue <> "-1" Then
                nIdBanco = glueCuentasBancos.GetSelectedDataRow("IdBanco")
                nIdCuenta = glueCuentasBancos.GetSelectedDataRow("IdCuenta")
                sNoCuenta = glueCuentasBancos.GetSelectedDataRow("NoCuenta")
                sBanco = glueCuentasBancos.GetSelectedDataRow("Nombre Banco")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CalcularCambios()
        CargarMaestro(glueCuentasBancos.GetSelectedDataRow("IdBanco"), glueCuentasBancos.GetSelectedDataRow("IdCuenta"),
                                  glueCuentasBancos.GetSelectedDataRow("NoCuenta"), Val(tID.EditValue))
        Dim tIngresos As Double = 0
        Dim tIngresosF As Double = 0
        Dim tEgresos As Double = 0
        Dim tEgresosF As Double = 0

        For i As Integer = 0 To gvDetalleEntrada.DataRowCount - 1
            If Moneda = "C$" Then
                If gvDetalleEntrada.GetRowCellValue(i, "Banco") And gvDetalleEntrada.GetRowCellValue(i, "Local") And gvDetalleEntrada.GetRowCellValue(i, "Ingreso") Then
                    tIngresos = tIngresos + gvDetalleEntrada.GetRowCellValue(i, "MontoC$")
                ElseIf gvDetalleEntrada.GetRowCellValue(i, "Banco") And gvDetalleEntrada.GetRowCellValue(i, "Local") And Not gvDetalleEntrada.GetRowCellValue(i, "Ingreso") Then
                    tEgresos = tEgresos + gvDetalleEntrada.GetRowCellValue(i, "MontoC$")
                ElseIf Not gvDetalleEntrada.GetRowCellValue(i, "Banco") And gvDetalleEntrada.GetRowCellValue(i, "Local") And gvDetalleEntrada.GetRowCellValue(i, "Ingreso") Then
                    tIngresosF = tIngresosF + gvDetalleEntrada.GetRowCellValue(i, "MontoC$")
                ElseIf Not gvDetalleEntrada.GetRowCellValue(i, "Banco") And gvDetalleEntrada.GetRowCellValue(i, "Local") And Not gvDetalleEntrada.GetRowCellValue(i, "Ingreso") Then
                    tEgresosF = tEgresosF + gvDetalleEntrada.GetRowCellValue(i, "MontoC$")
                End If
            Else
                If gvDetalleEntrada.GetRowCellValue(i, "Banco") And gvDetalleEntrada.GetRowCellValue(i, "Local") And gvDetalleEntrada.GetRowCellValue(i, "Ingreso") Then
                    tIngresos = tIngresos + gvDetalleEntrada.GetRowCellValue(i, "MontoU$")
                ElseIf gvDetalleEntrada.GetRowCellValue(i, "Banco") And gvDetalleEntrada.GetRowCellValue(i, "Local") And Not gvDetalleEntrada.GetRowCellValue(i, "Ingreso") Then
                    tEgresos = tEgresos + gvDetalleEntrada.GetRowCellValue(i, "MontoU$")
                ElseIf Not gvDetalleEntrada.GetRowCellValue(i, "Banco") And gvDetalleEntrada.GetRowCellValue(i, "Local") And gvDetalleEntrada.GetRowCellValue(i, "Ingreso") Then
                    tIngresosF = tIngresosF + gvDetalleEntrada.GetRowCellValue(i, "MontoU$")
                ElseIf Not gvDetalleEntrada.GetRowCellValue(i, "Banco") And gvDetalleEntrada.GetRowCellValue(i, "Local") And Not gvDetalleEntrada.GetRowCellValue(i, "Ingreso") Then
                    tEgresosF = tEgresosF + gvDetalleEntrada.GetRowCellValue(i, "MontoU$")
                End If
            End If
        Next i

        teIngresos.EditValue = tIngresos
        teIngresosFlotantes.EditValue = tIngresosF
        teEgresos.EditValue = tEgresos
        teEgresosFlotantes.EditValue = tEgresosF
        teSaldoFinal.EditValue = Val(teSaldoInicial.EditValue) + Val(teIngresos.EditValue) - Val(teEgresos.EditValue) +
            Val(teIngresosFlotantes.EditValue) - Val(teEgresosFlotantes.EditValue)
        teSaldoFinalConciliacion.EditValue = Val(teSaldoFinalBanco.EditValue) - Val(teEgresosFlotantes.EditValue) +
                    Val(teIngresosFlotantes.EditValue) - Val(teSaldoFinal.EditValue)
    End Sub

    Private Sub AplicarDetallesConciliacion()
        Try
            If Validar() Then
                For i As Integer = 0 To gvDetalleEntrada.DataRowCount - 1
                    If Moneda = "C$" Then
                        objnC.spConciliaDetalle(IdEmpresa,
                                            Val(teSaldoFinalBanco.EditValue),
                                            Val(tID.EditValue),
                                            gvDetalleEntrada.GetRowCellValue(i, "Linea"),
                                            gvDetalleEntrada.GetRowCellValue(i, "Banco"),
                                            gvDetalleEntrada.GetRowCellValue(i, "Local"),
                                            Usuario,
                                            glueCuentasBancos.GetSelectedDataRow("IdBanco"),
                                            glueCuentasBancos.GetSelectedDataRow("IdCuenta")
                                            )
                    Else
                        objnC.spConciliaDetalleDolares(IdEmpresa,
                                            Val(teSaldoFinalBanco.EditValue),
                                            Val(tID.EditValue),
                                            gvDetalleEntrada.GetRowCellValue(i, "Linea"),
                                            gvDetalleEntrada.GetRowCellValue(i, "Banco"),
                                            gvDetalleEntrada.GetRowCellValue(i, "Local"),
                                            Usuario,
                                            glueCuentasBancos.GetSelectedDataRow("IdBanco"),
                                            glueCuentasBancos.GetSelectedDataRow("IdCuenta")
                                            )
                    End If

                Next i
            Else
                Exit Sub
            End If
            CargarMaestro(glueCuentasBancos.GetSelectedDataRow("IdBanco"), glueCuentasBancos.GetSelectedDataRow("IdCuenta"),
                                  glueCuentasBancos.GetSelectedDataRow("NoCuenta"), Val(tID.EditValue))
            CargarDetalle(glueCuentasBancos.GetSelectedDataRow("IdBanco"), glueCuentasBancos.GetSelectedDataRow("IdCuenta"),
                                  glueCuentasBancos.GetSelectedDataRow("NoCuenta"), Val(tID.EditValue))
            CargarAuxiliares()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub gvDetalleEntrada_CellValueChanged(sender As Object, e As CellValueChangedEventArgs) Handles gvDetalleEntrada.CellValueChanged
        If e.Column.FieldName.ToString = "Banco" Then
            CalcularCambios()
        End If
    End Sub

    Private Sub teSaldoFinalBanco_EditValueChanged(sender As Object, e As EventArgs) Handles teSaldoFinalBanco.EditValueChanged
        teSaldoFinalConciliacion.EditValue = Val(teSaldoFinalBanco.EditValue) - Val(teEgresosFlotantes.IsEditorActive) +
                    Val(teIngresosFlotantes.EditValue) - Val(teSaldoFinal.EditValue)
    End Sub

    Private Sub glueCuentasBancos_Popup(sender As Object, e As EventArgs) Handles glueCuentasBancos.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Sub riglueCC_Popup(sender As Object, e As EventArgs) Handles riglueCC.Popup
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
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
        If IsDBNull(ds.Tables(0).Rows.Count) Then
            Return 0
        ElseIf ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item(0)
        Else
            Return 0
        End If
    End Function

    Private Function Validar() As Boolean
        Validar = True
        Try
            If glueCuentasBancos.EditValue.ToString = "-1" Then
                MsgBox("Debe seleccionar la Cuenta de Banco para poder continuar", vbRetry, "Advertencia")
                Validar = False
                glueCuentasBancos.Focus()
            ElseIf Val(tTC.Text) <= 0 Then
                MsgBox("Debe registrar el tipo de cambio para la fecha utilizada", vbRetry, "Advertencia")
                Validar = False
                tTC.Focus()
            ElseIf MesCerrado(Year(deFecha.EditValue), Month(deFecha.EditValue)) Then
                Validar = False
                MsgBox("El Mes correspondiente a la Fecha de la Transacción esta Cerrado, por favor cambie la Fecha o Aperture el mes Contable para poder continuar", vbOKOnly, "Advertencia")
                deFecha.Focus()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function

End Class