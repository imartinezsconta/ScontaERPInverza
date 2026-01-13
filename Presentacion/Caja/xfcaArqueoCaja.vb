Imports Entidades
Imports Negocio
Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors
Imports System.IO

Partial Public Class xfcaArqueoCaja
    Dim objnFG As New nFuncionesGenerales
    Dim objnCajas As New NcaCajas
    Dim objeCajas As New ecaCajas
    Dim MonedaCaja As String

    Private Sub CargarDatos()
        Try
            Dim ds As New DataSet
            ds = objnFG.Consultas(String.Format("Select Q1.IdArqueo,
                                                        Q1.IdCaja,
                                                        Q2.Usuario,
                                                        Q2.Moneda,
                                                        Q1.[Fecha],
                                                        Q1.[Saldo Inicial Cordobas],
                                                        Q1.[Saldo Inicial Dolares],
                                                        Q1.[Faltante Efectivo Cordobas],
                                                        Q1.[Faltante Efectivo Dolares],
                                                        Q1.[Faltante Documentos Cordobas],
                                                        Q1.[Faltante Documentos Dolares],
                                                        Q1.[Sobrante Efectivo Cordobas],
                                                        Q1.[Sobrante Efectivo Dolares],
                                                        Q1.[Sobrante Documentos Cordobas],
                                                        Q1.[Sobrante Documentos Dolares],
                                                        Q1.Aplicado,
                                                        Q1.IdAsientoContable,
                                                        Q1.Finalizado,
                                                        Q1.fc As [Fecha Creacion]
                                                From caArqueoCaja As Q1 
                                                Inner Join caCajas As Q2 On Q1.id_empresa = Q2.id_empresa And Q1.IdCaja = Q2.[Id Caja]
                                                Where Q1.id_empresa = {0};", IdEmpresa), "Arqueos")
            gvDatos.Columns.Clear()
            gcDatos.DataSource = ds.Tables(0)
            ritFechaCreacion.Mask.EditMask = "T"
            ritFechaCreacion.DisplayFormat.FormatString = "T"
            gvDatos.Columns("Fecha Creacion").ColumnEdit = ritFechaCreacion

            gvDatos.GroupSummary.Add()
            gvDatos.Columns.Item("Saldo Inicial Cordobas").Summary.Add(Data.SummaryItemType.Sum, "Saldo Inicial Cordobas", "{0:n2}")
            gvDatos.Columns.Item("Saldo Inicial Dolares").Summary.Add(Data.SummaryItemType.Sum, "Saldo Inicial Dolares", "{0:n2}")
            gvDatos.Columns.Item("Faltante Efectivo Cordobas").Summary.Add(Data.SummaryItemType.Sum, "Faltante Efectivo Cordobas", "{0:n2}")
            gvDatos.Columns.Item("Faltante Efectivo Dolares").Summary.Add(Data.SummaryItemType.Sum, "Faltante Efectivo Dolares", "{0:n2}")
            gvDatos.Columns.Item("Faltante Documentos Cordobas").Summary.Add(Data.SummaryItemType.Sum, "Faltante Documentos Cordobas", "{0:n2}")
            gvDatos.Columns.Item("Faltante Documentos Dolares").Summary.Add(Data.SummaryItemType.Sum, "Faltante Documentos Dolares", "{0:n2}")
            gvDatos.Columns.Item("Sobrante Efectivo Cordobas").Summary.Add(Data.SummaryItemType.Sum, "Sobrante Efectivo Cordobas", "{0:n2}")
            gvDatos.Columns.Item("Sobrante Efectivo Dolares").Summary.Add(Data.SummaryItemType.Sum, "Sobrante Efectivo Dolares", "{0:n2}")
            gvDatos.Columns.Item("Sobrante Documentos Cordobas").Summary.Add(Data.SummaryItemType.Sum, "Sobrante Documentos Cordobas", "{0:n2}")
            gvDatos.Columns.Item("Sobrante Documentos Dolares").Summary.Add(Data.SummaryItemType.Sum, "Sobrante Documentos Dolares", "{0:n2}")

            gvDatos.OptionsView.ColumnAutoWidth = False
            gvDatos.BestFitColumns()
            gvDatos.OptionsDetail.SmartDetailExpandButtonMode = DetailExpandButtonMode.CheckAllDetails
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarAuxiliares()
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("Select id_empresa,
				                                        [Id Caja],
				                                        [Fecha Apertura],
				                                        IdPuntoVenta,
				                                        Usuario,
				                                        [Tipo Caja],
				                                        [Cuenta Contable],
				                                        Moneda
                                                 From caCajas Where id_empresa = {0} And 
                                                 Cerrada = 0;", IdEmpresa), "PV")
            gluevCaja.Columns.Clear()
            gluevCaja.OptionsView.ColumnAutoWidth = False
            glueCaja.Properties.DataSource = ds.Tables(0)
            glueCaja.Properties.ValueMember = "Id Caja"
            glueCaja.Properties.DisplayMember = "Usuario"
            glueCaja.Properties.BestFitMode = BestFitMode.BestFitResizePopup
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        gcControles.Enabled = opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = opc
        wuiBotones.Buttons(2).Properties.Enabled = opc
        wuiBotones.Buttons(3).Properties.Enabled = opc
        wuiBotones.Buttons(4).Properties.Enabled = opc
        wuiBotones.Buttons(5).Properties.Enabled = opc
        wuiBotones.Buttons(6).Properties.Enabled = opc
        wuiBotones.Buttons(7).Properties.Enabled = opc
        wuiBotones.Buttons(8).Properties.Enabled = opc
        wuiBotones.Buttons(9).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        Try
            glueCaja.EditValue = -1
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub xfcaCajas_Load(sender As Object, e As EventArgs) Handles Me.Load
        Try
            CargarDatos()
            Habilitar(True)
            tEmpresa.Text = IdEmpresa
            tRS.Text = RazonSocial
            CargarAuxiliares()

            With Me.glueCaja.Properties
                .PopupFilterMode = PopupFilterMode.Contains
                .TextEditStyle = TextEditStyles.Standard
                .AutoComplete = False
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function Validar() As Boolean
        Dim ds As New DataSet
        'ds = objnFG.Consultas(String.Format("Select Case When Max([Id Caja]) Is Null Then 0 Else Max([Id Caja]) End 
        '                                     From caCajas Where Cerrada = 0 And id_empresa = {0}
        '                                     And IdPuntoVenta = {1} And Moneda = '{2}'", IdEmpresa, gluePV.EditValue, Moneda), "Cajas Abiertas")

        Validar = True
        If glueCaja.EditValue = -1 Then
            Validar = False
            MsgBox("Se debe seleccionar la Caja que se va a Arquear", vbOKOnly, "Advertencia")
            glueCaja.Select()
        End If
    End Function

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Actualizar Catalogos"
                    CargarDatos()
                    CargarAuxiliares()
                    MsgBox("Se actualizaron los Catálogos utilizados por el Formulario", vbOKOnly, "Felicidades")
                Case "Cerrar y Arquear"
                    If MsgBox("¿Esta seguro que desea Arquear esta Caja?, recuerde que parte del proceso es cerrar la caja en este momento", vbYesNo, "Elija su opción") = vbYes Then
                        objnFG.EjecutarComando(String.Format("Execute [spCierreyArqueoCaja]
                                                            {0},
                                                            {1},
                                                            '{2}',
                                                            '{3}'", IdEmpresa,
                                                                    glueCaja.EditValue,
                                                                    Usuario,
                                                                    Format(deFecha.EditValue, "yyyy/MM/dd")))
                    End If
                    Limpiar()
                    CargarDatos()
                Case "Efectivo"
                    If gvDatos.GetFocusedRowCellValue("Moneda") <> "C$" Then
                        If gvDatos.GetFocusedRowCellValue("Aplicada") = False Then
                            Dim Denominacion As New xfArqueoCajaDetalleEfectivo
                            Denominacion.Moneda = "USD$"
                            Denominacion.IdArqueo = gvDatos.GetFocusedRowCellValue("IdArqueo")
                            Denominacion.IdCaja = gvDatos.GetFocusedRowCellValue("IdCaja")
                            Denominacion.ShowDialog()
                            CargarDatos()
                        Else
                            MsgBox("El Arqueo de Caja ya se encuentra completo, por favor verifique", vbOKOnly, "Advertencia")
                        End If
                    Else
                        If gvDatos.GetFocusedRowCellValue("Aplicada") = False Then
                            Dim Denominacion As New xfArqueoCajaDetalleEfectivo
                            Denominacion.Moneda = "C$"
                            Denominacion.IdArqueo = gvDatos.GetFocusedRowCellValue("IdArqueo")
                            Denominacion.IdCaja = gvDatos.GetFocusedRowCellValue("IdCaja")
                            Denominacion.ShowDialog()
                            CargarDatos()
                        Else
                            MsgBox("El Arqueo de Caja ya se encuentra completo, por favor verifique", vbOKOnly, "Advertencia")
                        End If
                    End If
                Case "Documentos"
                    If gvDatos.GetFocusedRowCellValue("Moneda") <> "C$" Then
                        If gvDatos.GetFocusedRowCellValue("Aplicada") = False Then
                            Dim DocumentoD As New xfcaArqueoCajaDD
                            DocumentoD.Fecha = gvDatos.GetFocusedRowCellValue("Fecha")
                            DocumentoD.IdCaja = gvDatos.GetFocusedRowCellValue("IdCaja")
                            DocumentoD.IdArqueo = gvDatos.GetFocusedRowCellValue("IdArqueo")
                            DocumentoD.ShowDialog()
                            CargarDatos()
                        Else
                            MsgBox("El Arqueo de Caja ya se encuentra completo, por favor verifique", vbOKOnly, "Advertencia")
                        End If
                    Else
                        If gvDatos.GetFocusedRowCellValue("Aplicada") = False Then
                            Dim DocumentoC As New xfcaArqueoCajaDC
                            DocumentoC.Fecha = gvDatos.GetFocusedRowCellValue("Fecha")
                            DocumentoC.IdArqueo = gvDatos.GetFocusedRowCellValue("IdArqueo")
                            DocumentoC.IdCaja = gvDatos.GetFocusedRowCellValue("IdCaja")
                            DocumentoC.ShowDialog()
                            CargarDatos()
                        Else
                            MsgBox("El Arqueo de Caja ya se encuentra completo, por favor verifique", vbOKOnly, "Advertencia")
                        End If
                    End If
                Case "Borrar"
                    Dim ds As New DataSet
                    Try
                        If MsgBox("¿Está Seguro que desea Borrar este Registro?, la Caja se abrirá luego de Borrar el Arqueo ...", vbYesNo, "Por favor elija Si o No") = vbYes Then
                            If gvDatos.GetFocusedRowCellValue("Finalizado") Then
                                MsgBox("No se puede Borrar el Arqueo porque ya está Finalizado, por favor verifique", vbOKOnly, "Advertencia")
                                Exit Sub
                            End If
                            If gvDatos.GetFocusedRowCellValue("Aplicado") Then
                                MsgBox("No se puede Borrar el Arqueo porque ya está Aplicado, por favor verifique", vbOKOnly, "Advertencia")
                                Exit Sub
                            End If
                            objnFG.EjecutarComando(String.Format("DELETE FROM caArqueoCajaEfectivoFaltanteCordobas WHERE id_empresa = {0} And IdArqueo = {1} And IdCaja = {2};
                                                                  DELETE FROM caArqueoCajaEfectivoFaltanteDolares WHERE id_empresa = {0} And IdArqueo = {1} And IdCaja = {2};
                                                                  DELETE FROM caArqueoCajaEfectivoCordobas WHERE id_empresa = {0} And IdArqueo = {1} And IdCaja = {2};
                                                                  DELETE FROM caArqueoCajaEfectivoDolares WHERE id_empresa = {0} And IdArqueo = {1} And IdCaja = {2};
                                                                  DELETE FROM caArqueoCajaDocumentosCordobas Where id_empresa = {0} And IdArqueo = {1} And IdCaja = {2};
                                                                  DELETE FROM caArqueoCajaDocumentosDolares Where id_empresa = {0} And IdArqueo = {1} And IdCaja = {2};
                                                                  DELETE FROM caArqueoCajaAplicacion Where id_empresa = {0} And IdArqueo = {1} And IdCaja = {2};
                                                                  DELETE FROM caArqueoCaja Where id_empresa = {0} And IdArqueo = {1} And IdCaja = {2};
                                                                  UPDATE caCajas
                                                                  SET
                                                                    Arqueada = 0,
                                                                    Cerrada = 0
                                                                  WHERE id_empresa = {0} And [Id Caja] = {2};

                                                                  UPDATE caroc
                                                                  SET 
	                                                                Arqueado = 0,
	                                                                IdArqueo = 0
                                                                  WHERE id_empresa = {0} AND Fecha = '{3}' And 
                                                                  IdROC IN (Select IdROC From caROCDetalleFormaPago Where id_empresa = {0}
                                                                            And [Id Caja] = {2})

                                                                  UPDATE caROCDetalleFormaPago
                                                                  SET
                                                                    Arqueada = 0,
                                                                    IdArqueo = 	0
                                                                  WHERE id_empresa = {0} AND IdROC IN (SELECT cr.IdROC
                                                                                                     FROM caROC AS cr WHERE cr.id_empresa = 1 AND cr.Fecha = '{3}' And [Id Caja] = {2})",
                                                                 IdEmpresa,
                                                                 gvDatos.GetFocusedRowCellValue("IdArqueo"),
                                                                 gvDatos.GetFocusedRowCellValue("IdCaja"),
                                                                 Format(gvDatos.GetFocusedRowCellValue("Fecha"), "yyyy/MM/dd")))
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            CargarDatos()
                            CargarAuxiliares()
                            Limpiar()
                            Habilitar(True)
                            wuiBotones.Buttons(1).Properties.Enabled = True
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                    tEmpresa.Text = IdEmpresa
                    tRS.Text = RazonSocial
                Case "Regresar"
                    Close()
                Case "Denominacion"
                    Dim Denominacion As New xfCajaDetalleDenominacionCordobas
                    Denominacion.Moneda = MonedaCaja
                    Denominacion.ShowDialog()
                    CargarDatos()
                Case "Aplicar Arqueo"
                    Try
                        If MsgBox("¿Esta seguro de Aplicar el Arqueo?", vbYesNo, "Elija su opción") = vbYes Then
                            objnFG.EjecutarComando(String.Format("Execute spcaAplicaArqueoCaja {0},{1},{2},'{3}'", IdEmpresa,
                                                                 gvDatos.GetFocusedRowCellValue("IdCaja"),
                                                                 gvDatos.GetFocusedRowCellValue("IdArqueo"),
                                                                 Usuario))
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            CargarDatos()
                            CargarAuxiliares()
                            Limpiar()
                            Habilitar(True)
                            wuiBotones.Buttons(1).Properties.Enabled = True
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Imprimir"
                    ImprimirArqueoAplicado()
                Case "Desaplicar Arqueo"
                    Try
                        If Not IsDBNull(gvDatos.GetFocusedRowCellValue("Finalizado")) Then
                            If gvDatos.GetFocusedRowCellValue("Finalizado") Then
                                MsgBox("No se puede Borrar el Arqueo porque ya está Finalizado, por favor verifique", vbOKOnly, "Advertencia")
                                Exit Sub
                            End If
                        End If
                        If MsgBox("¿Esta seguro de Desaplicar el Arqueo?", vbYesNo, "Elija su opción") = vbYes Then
                            objnFG.EjecutarComando(String.Format("Update caArqueoCaja 
                                                                  Set 
                                                                        Aplicado = 0,
                                                                        [Faltante Efectivo Cordobas] = 0,
                                                                        [Faltante Efectivo Dolares] = 0,
                                                                        [Faltante Documentos Cordobas] = 0,
                                                                        [Faltante Documentos Dolares] = 0,
                                                                        [Sobrante Efectivo Cordobas] = 0,
                                                                        [Sobrante Efectivo Dolares] = 0,
                                                                        [Sobrante Documentos Cordobas] = 0,
                                                                        [Sobrante Documentos Dolares] = 0
                                                                  Where id_empresa = {0} And 
                                                                  IdCaja = {1} And 
                                                                  IdArqueo = {2};", IdEmpresa,
                                                                 gvDatos.GetFocusedRowCellValue("IdCaja"),
                                                                 gvDatos.GetFocusedRowCellValue("IdArqueo")))
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            CargarDatos()
                            CargarAuxiliares()
                            Limpiar()
                            Habilitar(True)
                            wuiBotones.Buttons(1).Properties.Enabled = True
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Finalizar"
                    objnFG.EjecutarComando(String.Format("Update caArqueoCaja
                                                          Set 
                                                            IdAsientoContable = ''
                                                          Where id_empresa = {0} And IdAsientoContable Is NULL;
                                                          Update caArqueoCaja
                                                          Set 
                                                            Finalizado = 0
                                                          Where id_empresa = {0} And Finalizado Is NULL;
                                                        ", IdEmpresa, gvDatos.GetFocusedRowCellValue("IdArqueo")))
                    'If InStr(UCase(Rol), UCase("Admin")) = 0 Then
                    If PermisoAdministrador = False Then
                        MsgBox("Usted no tiene permisos en el Rol para ejecutar esta acción, por favor contacte al administrador", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    If (gvDatos.GetFocusedRowCellValue("Faltante Efectivo Cordobas") < 0 Or gvDatos.GetFocusedRowCellValue("Faltante Efectivo Dolares") < 0) And (gvDatos.GetFocusedRowCellValue("IdAsientoContable") = "" Or gvDatos.GetFocusedRowCellValue("IdAsientoContable") = vbNullString) Then
                        MsgBox("No es posible Finalizar el actual Arqueo porque tiene un Faltante que no se ha integrado o no se ha creado la Cuenta por Cobrar, por favor verique")
                        Exit Sub
                    End If
                    If gvDatos.GetFocusedRowCellValue("Finalizado") = False Then
                        If MsgBox("¿Esta seguro que desea finalizar el Arqueo?, recuerde que luego de este paso ya no podrá modificar la información", vbYesNo, "Elija la opción adecuada") = vbYes Then
                            objnFG.EjecutarComando(String.Format("  SET DATEFORMAT DMY;
                                                                Update caROCDetalleFormaPago
                                                                Set
                                                                    Arqueada = 1,
                                                                    IdArqueo = {0}
                                                                Where id_empresa = {1} And [Id Caja] = {2}
                                                                And IdROC IN (Select IdROC From caROC Where id_empresa = {1} And Fecha = '{3}')

                                                                Update caROC
                                                                SET
                                                                    IdArqueo = {0},
                                                                    Arqueado = 1
                                                                Where id_empresa = {1} And IdROC IN (Select IdROC From caROCDetalleFormaPago As Q1 Where Q1.id_empresa = {1} And
                                                                IdArqueo = {0} AND [Id Caja] = {2}) And Fecha  = '{3}';

                                                                Update caCajas
                                                                Set
                                                                    Cerrada = 0,
                                                                    Arqueada = 1
                                                                Where id_empresa = {1} And [Id Caja] = {2};
                                
                                                                Update caArqueoCaja
                                                                Set
                                                                    Finalizado = 1
                                                                Where id_empresa = {1} And IdArqueo = {0} And IdCaja = {2};", gvDatos.GetFocusedRowCellValue("IdArqueo"),
                                                                                            IdEmpresa,
                                                                                            gvDatos.GetFocusedRowCellValue("IdCaja"),
                                                                                            Format(gvDatos.GetFocusedRowCellValue("Fecha"), "yyyy/MM/dd")))
                            MessageBox.Show(vbOK, "Felicidades, el Arqueo ha sido exitoso")
                            CargarDatos()
                        End If
                    Else
                        If gvDatos.GetFocusedRowCellValue("Finalizado") Then
                            If MsgBox("¿El Arqueo ya esta Finalizado, desea abrirlo?", vbYesNo, "Elija la Opción") = vbYes Then
                                objnFG.EjecutarComando(String.Format("  SET DATEFORMAT DMY;
                                                                Update caROCDetalleFormaPago
                                                                Set
                                                                    Arqueada = 0,
                                                                    IdArqueo = 0
                                                                Where id_empresa = {1} And [Id Caja] = {2}
                                                                And IdROC IN (Select IdROC From caROC Where id_empresa = {1} And Fecha = '{3}')

                                                                Update caROC
                                                                SET
                                                                    IdArqueo = 0,
                                                                    Arqueado = 0
                                                                Where id_empresa = {1} And IdROC IN (Select IdROC From caROCDetalleFormaPago As Q1 Where Q1.id_empresa = {1} And
                                                                IdArqueo = {0} AND [Id Caja] = {2}) And Fecha  = '{3}';

                                                                Update caCajas
                                                                Set
                                                                    Cerrada = 1,
                                                                    Arqueada = 0
                                                                Where id_empresa = {1} And [Id Caja] = {2};
                                
                                                                Update caArqueoCaja
                                                                Set
                                                                    Finalizado = 0
                                                                Where id_empresa = {1} And IdArqueo = {0} And IdCaja = {2};", gvDatos.GetFocusedRowCellValue("IdArqueo"),
                                                                                            IdEmpresa,
                                                                                            gvDatos.GetFocusedRowCellValue("IdCaja"),
                                                                                            Format(gvDatos.GetFocusedRowCellValue("Fecha"), "yyyy/MM/dd")))
                                MessageBox.Show(vbOK, "Felicidades, el Arqueo ha sido exitoso")
                                CargarDatos()
                                Exit Sub
                            End If
                        End If
                    End If
                Case "Procesar Faltante"
                    Dim Denominacion As New xfArqueoCajaDetalleEfectivoFaltante

                    If gvDatos.GetFocusedRowCellValue("Faltante Efectivo Cordobas") < 0 Or gvDatos.GetFocusedRowCellValue("Faltante Efectivo Dolares") < 0 Then
                        Denominacion.Moneda = MonedaCaja
                        Denominacion.IdArqueo = gvDatos.GetFocusedRowCellValue("IdArqueo")
                        Denominacion.IdCaja = gvDatos.GetFocusedRowCellValue("IdCaja")
                        Denominacion.Faltante = IIf(gvDatos.GetFocusedRowCellValue("Moneda") = "C$", gvDatos.GetFocusedRowCellValue("Faltante Efectivo Cordobas"), gvDatos.GetFocusedRowCellValue("Faltante Efectivo Dolares"))
                        Denominacion.ShowDialog()
                        CargarAuxiliares()
                        CargarDatos()
                    Else
                        MsgBox("No se puede abrir esta pantalla porque no hay faltantes", vbOKOnly, "Advertencia")
                    End If
                Case "Procesar Sobrante"
                    Dim fSobrante As New xfcaRegistrarSobrante

                    If gvDatos.GetFocusedRowCellValue("Moneda") = "C$" And gvDatos.GetFocusedRowCellValue("Sobrante Efectivo Cordobas") > 0 Then
                        fSobrante.teObservaciones.Text = String.Format("Registro Contable de Cuenta por Cobrar - Id Caja: {0}, IdArqueo: {1}, Fecha = '{2}', Monto: {3}",
                                                            gvDatos.GetFocusedRowCellValue("IdCaja"),
                                                            gvDatos.GetFocusedRowCellValue("IdArqueo"),
                                                            gvDatos.GetFocusedRowCellValue("Fecha"),
                                                            IIf(gvDatos.GetFocusedRowCellValue("Moneda") = "C$", gvDatos.GetFocusedRowCellValue("Sobrante Efectivo Cordobas"),
                                                                gvDatos.GetFocusedRowCellValue("Sobrante Efectivo Dolares")))
                        fSobrante.teMonto.EditValue = gvDatos.GetFocusedRowCellValue("Sobrante Efectivo Cordobas")
                    ElseIf gvDatos.GetFocusedRowCellValue("Moneda") = "USD$" And gvDatos.GetFocusedRowCellValue("Faltante Efectivo Dolares") < 0 Then
                        fSobrante.teObservaciones.Text = String.Format("Registro Contable de Cuenta por Cobrar - Id Caja: {0}, IdArqueo: {1}, Fecha = '{2}', Monto: {3}",
                                                            gvDatos.GetFocusedRowCellValue("IdCaja"),
                                                            gvDatos.GetFocusedRowCellValue("IdArqueo"),
                                                            gvDatos.GetFocusedRowCellValue("Fecha"),
                                                            IIf(gvDatos.GetFocusedRowCellValue("Moneda") = "C$", gvDatos.GetFocusedRowCellValue("Sobrante Efectivo Cordobas"),
                                                                gvDatos.GetFocusedRowCellValue("Sobrante Efectivo Dolares")))
                        fSobrante.teMonto.EditValue = Math.Round((gvDatos.GetFocusedRowCellValue("Sobrante Efectivo Dolares") * BuscarTC()), 2)
                    Else
                        MsgBox("El valor indicado no amerita registrar una Cuenta por Cobrar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    fSobrante.teIdCaja.EditValue = gvDatos.GetFocusedRowCellValue("IdCaja")
                    fSobrante.teIdArqueo.EditValue = gvDatos.GetFocusedRowCellValue("IdArqueo")
                    fSobrante.deFecha.EditValue = gvDatos.GetFocusedRowCellValue("Fecha")
                    fSobrante.ShowDialog()
                    CargarAuxiliares()
                    CargarDatos()
                Case "Observaciones"
                    Dim Obs As New xfcaObservacionesArqueo

                    Obs.teIdCaja.EditValue = gvDatos.GetFocusedRowCellValue("IdCaja")
                    Obs.teIdArqueo.EditValue = gvDatos.GetFocusedRowCellValue("IdArqueo")
                    Obs.deFecha.EditValue = gvDatos.GetFocusedRowCellValue("Fecha")
                    Obs.ShowDialog()
                    CargarAuxiliares()
                    CargarDatos()
                Case "Cuenta por Cobrar"
                    Dim fCxC As New xfcaCuentaxCobrarArqueo

                    If gvDatos.GetFocusedRowCellValue("Moneda") = "C$" And gvDatos.GetFocusedRowCellValue("Faltante Efectivo Cordobas") < 0 Then
                        fCxC.teObservaciones.Text = String.Format("Registro Contable de Cuenta por Cobrar - Id Caja: {0}, IdArqueo: {1}, Fecha = '{2}', Monto: {3}",
                                                            gvDatos.GetFocusedRowCellValue("IdCaja"),
                                                            gvDatos.GetFocusedRowCellValue("IdArqueo"),
                                                            gvDatos.GetFocusedRowCellValue("Fecha"),
                                                            IIf(gvDatos.GetFocusedRowCellValue("Moneda") = "C$", gvDatos.GetFocusedRowCellValue("Faltante Efectivo Cordobas"),
                                                                gvDatos.GetFocusedRowCellValue("Faltante Efectivo Dolares")))
                        fCxC.teMonto.EditValue = gvDatos.GetFocusedRowCellValue("Faltante Efectivo Cordobas")
                    ElseIf gvDatos.GetFocusedRowCellValue("Moneda") = "USD$" And gvDatos.GetFocusedRowCellValue("Faltante Efectivo Dolares") < 0 Then
                        fCxC.teObservaciones.Text = String.Format("Registro Contable de Cuenta por Cobrar - Id Caja: {0}, IdArqueo: {1}, Fecha = '{2}', Monto: {3}",
                                                            gvDatos.GetFocusedRowCellValue("IdCaja"),
                                                            gvDatos.GetFocusedRowCellValue("IdArqueo"),
                                                            gvDatos.GetFocusedRowCellValue("Fecha"),
                                                            IIf(gvDatos.GetFocusedRowCellValue("Moneda") = "C$", gvDatos.GetFocusedRowCellValue("Faltante Efectivo Cordobas"),
                                                                gvDatos.GetFocusedRowCellValue("Faltante Efectivo Dolares")))
                        fCxC.teMonto.EditValue = Math.Round((gvDatos.GetFocusedRowCellValue("Faltante Efectivo Dolares") * BuscarTC()), 2)
                    Else
                        MsgBox("El valor indicado no amerita registrar una Cuenta por Cobrar", vbOKOnly, "Advertencia")
                        Exit Sub
                    End If
                    fCxC.teIdCaja.EditValue = gvDatos.GetFocusedRowCellValue("IdCaja")
                    fCxC.teIdArqueo.EditValue = gvDatos.GetFocusedRowCellValue("IdArqueo")
                    fCxC.deFecha.EditValue = gvDatos.GetFocusedRowCellValue("Fecha")
                    fCxC.ShowDialog()
                    CargarAuxiliares()
                    CargarDatos()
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
            Fecha = String.Format("{0}/{1}/{2}", Format(Year(gvDatos.GetFocusedRowCellValue("Fecha")), "0000"), Format(Month(gvDatos.GetFocusedRowCellValue("Fecha")), "00"), Format(Microsoft.VisualBasic.Day(gvDatos.GetFocusedRowCellValue("Fecha")), "00"))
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

    Private Sub ImprimirArqueoAplicado()
        'Dim Fi As String
        'Dim Ff As String
        Dim ds As New DataSet
        Dim dr As New DataSet
        Dim dt As New DataSet
        Dim dc As New DataSet
        Dim dcaja As New DataSet

        Dim sTC As String
        Dim sROCS As String
        Dim sTotalROC As String

        Dim InformeArqueoCajaEfectivoC As New xrsrArqueoCajaEfectivo
        Dim InformeArqueoCajaDocumentosC As New xrsrArqueoCajaDocumentos
        Dim InformeArqueoCajaEfectivoD As New xrsrArqueoCajaEfectivoD
        Dim InformeArqueoCajaDocumentosD As New xrsrArqueoCajaDocumentosD
        Dim InformeArqueoCajaC As New xrArqueoCajaCordobas
        Dim InformeArqueoCajaD As New xrArqueoCajaDolares

        Dim Margenes As New System.Drawing.Printing.Margins(30, 30, 30, 30)
        Dim MargSubr As New System.Drawing.Printing.Margins(0, 0, 0, 0)
        Dim Informe As New xrArqueoCajaResumen 'xrAplicarArqueoCaja


        ds = objnFG.Consultas(String.Format("Select Logo From mseEmpresas Where id_empresa = {0}", IdEmpresa), "Logo")

        Try
            dt = objnFG.Consultas(String.Format("   SELECT MAX(crfp.[TC Venta])
                                                FROM caROCDetalleFormaPago AS crfp
                                                WHERE crfp.id_empresa = {0} /*AND 
                                                crfp.Fecha = '{1}'*/ AND crfp.[Id Caja] = {2} And
                                                crfp.IdRoc IN (Select IdRoc From caROC Where id_empresa = {0} And Fecha = '{1}')", IdEmpresa,
                                                                                               Format(gvDatos.GetFocusedRowCellValue("Fecha"), "yyyy/MM/dd"),
                                                                                                gvDatos.GetFocusedRowCellValue("IdCaja")), "TCP")

            sTC = String.Format("T/C DEL DÍA: {0}", dt.Tables(0).Rows(0).Item(0))

            dr = objnFG.Consultas(String.Format("Select Min(cr.ROC),Max(cr.ROC) From caROC AS cr
                                                 WHERE cr.id_empresa = {0} AND cr.Fecha = '{1}'", IdEmpresa,
                                                                                                  Format(gvDatos.GetFocusedRowCellValue("Fecha"), "yyyy/MM/dd")), "ROC")

            dc = objnFG.Consultas(String.Format("Select Coalesce(Sum([ROC USD$]),0)
                                                 From caROC Where id_empresa = {0} 
                                                 And Fecha = '{2}' /*AND IdROC IN (
								                                                 SELECT crfp.IdROC
                                                                                 FROM caROCDetalleFormaPago AS crfp WHERE crfp.id_empresa = {0}
								                                                 AND crfp.[Id Caja] = {1} AND crfp.Fecha = '{2}'
							                                                    )*/;", IdEmpresa,
                                                                       gvDatos.GetFocusedRowCellValue("IdCaja"),
                                                                       Format(gvDatos.GetFocusedRowCellValue("Fecha"), "yyyy/MM/dd")), "TotalROC")

            sTotalROC = String.Format("TOTAL DE RECIBOS (USD$): {0}", Format(dc.Tables(0).Rows(0).Item(0), "###,###,###,##0.00"))
            sROCS = String.Format("RANGO DE ROC AFECTADOS: {0} - {1}", dr.Tables(0).Rows(0).Item(0), dr.Tables(0).Rows(0).Item(1))

            Informe.DataSource = Nothing

            If gvDatos.GetFocusedRowCellValue("Moneda") = "C$" Then
                dcaja = objnFG.Consultas(String.Format("Select Q1.IdCaja,Q1.IdArqueo From caArqueoCaja As Q1 
                                                        Inner Join caCajas As Q2 On
                                                            Q2.id_empresa = Q1.id_empresa And
                                                            Q2.[Id Caja] = Q1.IdCaja
                                                        Where Q1.id_empresa = {0} And
                                                        Convert(Date,Q1.Fecha) = '{1}' And Q2.Moneda = 'USD$'", IdEmpresa,
                                                                                          Format(gvDatos.GetFocusedRowCellValue("Fecha"), "yyyy/MM/dd")),
                                         "CajaCordoba")
                If dcaja.Tables(0).Rows.Count > 0 Then
                    InformeArqueoCajaD.DataSource = objnFG.Consultas(String.Format("Select * 
                                                                                        From dbo.fImprimirArqueoAplicado({0},{1},{2}) 
                                                                                        ORDER BY idseccion;", IdEmpresa, dcaja.Tables(0).Rows(0).Item(0),
                                                                 dcaja.Tables(0).Rows(0).Item(1)), "Arqueo")

                    InformeArqueoCajaEfectivoD.DataSource = objnFG.Consultas(String.Format("
                                                                                        Select  *
                                                                                        From caArqueoCajaEfectivoDolares
                                                                                        Where id_empresa = {0} And IdArqueo = {1}
                                                                                        And IdCaja = {2};", IdEmpresa,
                                                                                        dcaja.Tables(0).Rows(0).Item(1),
                                                                                            dcaja.Tables(0).Rows(0).Item(0)), "EfectivoD")

                    InformeArqueoCajaDocumentosD.DataSource = objnFG.Consultas(String.Format("
                                                                                            Select  Q1.*,Q2.Descripcion As [Forma Pago]
                                                                                            From caArqueoCajaDocumentosDolares As Q1
                                                                                            Inner Join caFormasPago As Q2 On 
                                                                                                Q1.id_empresa = Q2.id_empresa And 
                                                                                                Q1.IdFormaPago = Q2.IdFormaPago
                                                                                            Where Q1.id_empresa = {0} And Q1.IdArqueo = {1}
                                                                                            And Q1.IdCaja = {2};", IdEmpresa,
                                                                                            dcaja.Tables(0).Rows(0).Item(1),
                                                                                            dcaja.Tables(0).Rows(0).Item(0)), "DocuementosD")
                End If
                InformeArqueoCajaC.DataSource = objnFG.Consultas(String.Format("Select * 
                                                                                        From dbo.fImprimirArqueoAplicado({0},{1},{2}) 
                                                                                        ORDER BY idseccion;", IdEmpresa, gvDatos.GetFocusedRowCellValue("IdCaja"),
                                                                 gvDatos.GetFocusedRowCellValue("IdArqueo")), "Arqueo")

                InformeArqueoCajaEfectivoC.DataSource = objnFG.Consultas(String.Format("
                                                                                        Select  *
                                                                                        From caArqueoCajaEfectivoCordobas
                                                                                        Where id_empresa = {0} And IdArqueo = {1}
                                                                                        And IdCaja = {2};", IdEmpresa,
                                                                                        gvDatos.GetFocusedRowCellValue("IdArqueo"),
                                                                                            gvDatos.GetFocusedRowCellValue("IdCaja")), "EfectivoC")

                InformeArqueoCajaDocumentosC.DataSource = objnFG.Consultas(String.Format("
                                                                                        Select  Q1.*,Q2.Descripcion As [Forma Pago]
                                                                                        From caArqueoCajaDocumentosCordobas As Q1
                                                                                        Inner Join caFormasPago As Q2 On 
                                                                                            Q1.id_empresa = Q2.id_empresa And 
                                                                                            Q1.IdFormaPago = Q2.IdFormaPago
                                                                                        Where Q1.id_empresa = {0} And Q1.IdArqueo = {1}
                                                                                        And Q1.IdCaja = {2};", IdEmpresa,
                                                                                        gvDatos.GetFocusedRowCellValue("IdArqueo"),
                                                                                            gvDatos.GetFocusedRowCellValue("IdCaja")), "DocuementosC")
            ElseIf gvDatos.GetFocusedRowCellValue("Moneda") = "USD$" Then
                dcaja = objnFG.Consultas(String.Format("Select Q1.IdCaja,Q1.IdArqueo From caArqueoCaja As Q1 
                                                        Inner Join caCajas As Q2 On
                                                            Q2.id_empresa = Q1.id_empresa And
                                                            Q2.[Id Caja] = Q1.IdCaja
                                                        Where Q1.id_empresa = {0} And
                                                        Convert(Date,Q1.Fecha) = '{1}' And Q2.Moneda = 'C$'", IdEmpresa,
                                                                                          Format(gvDatos.GetFocusedRowCellValue("Fecha"), "yyyy/MM/dd")),
                                         "CajaCordoba")
                If dcaja.Tables(0).Rows.Count > 0 Then
                    InformeArqueoCajaC.DataSource = objnFG.Consultas(String.Format("Select * 
                                                                                        From dbo.fImprimirArqueoAplicado({0},{1},{2}) 
                                                                                        ORDER BY idseccion;", IdEmpresa, dcaja.Tables(0).Rows(0).Item(0),
                                                                 dcaja.Tables(0).Rows(0).Item(1)), "Arqueo")

                    InformeArqueoCajaEfectivoC.DataSource = objnFG.Consultas(String.Format("
                                                                                        Select  *
                                                                                        From caArqueoCajaEfectivoCordobas
                                                                                        Where id_empresa = {0} And IdArqueo = {1}
                                                                                        And IdCaja = {2};", IdEmpresa,
                                                                                        dcaja.Tables(0).Rows(0).Item(1),
                                                                                            dcaja.Tables(0).Rows(0).Item(0)), "EfectivoC")

                    InformeArqueoCajaDocumentosC.DataSource = objnFG.Consultas(String.Format("
                                                                                        Select  Q1.*,Q2.Descripcion As [Forma Pago]
                                                                                        From caArqueoCajaDocumentosCordobas As Q1
                                                                                        Inner Join caFormasPago As Q2 On 
                                                                                            Q1.id_empresa = Q2.id_empresa And 
                                                                                            Q1.IdFormaPago = Q2.IdFormaPago
                                                                                        Where Q1.id_empresa = {0} And Q1.IdArqueo = {1}
                                                                                        And Q1.IdCaja = {2};", IdEmpresa,
                                                                                           dcaja.Tables(0).Rows(0).Item(1),
                                                                                                dcaja.Tables(0).Rows(0).Item(0)), "DocuementosC")
                End If
                InformeArqueoCajaC.DataSource = objnFG.Consultas(String.Format("Select * 
                                                                                        From dbo.fImprimirArqueoAplicado({0},{1},{2}) 
                                                                                        ORDER BY idseccion;", IdEmpresa, gvDatos.GetFocusedRowCellValue("IdCaja"),
                                                                 gvDatos.GetFocusedRowCellValue("IdArqueo")), "Arqueo")

                InformeArqueoCajaEfectivoD.DataSource = objnFG.Consultas(String.Format("
                                                                                        Select  *
                                                                                        From caArqueoCajaEfectivoDolares
                                                                                        Where id_empresa = {0} And IdArqueo = {1}
                                                                                        And IdCaja = {2};", IdEmpresa,
                                                                                        gvDatos.GetFocusedRowCellValue("IdArqueo"),
                                                                                            gvDatos.GetFocusedRowCellValue("IdCaja")), "EfectivoD")

                InformeArqueoCajaDocumentosD.DataSource = objnFG.Consultas(String.Format("
                                                                                            Select  Q1.*,Q2.Descripcion As [Forma Pago]
                                                                                            From caArqueoCajaDocumentosDolares As Q1
                                                                                            Inner Join caFormasPago As Q2 On 
                                                                                                Q1.id_empresa = Q2.id_empresa And 
                                                                                                Q1.IdFormaPago = Q2.IdFormaPago
                                                                                            Where Q1.id_empresa = {0} And Q1.IdArqueo = {1}
                                                                                            And Q1.IdCaja = {2};", IdEmpresa,
                                                                                        gvDatos.GetFocusedRowCellValue("IdArqueo"),
                                                                                        gvDatos.GetFocusedRowCellValue("IdCaja")), "DocuementosD")
            End If

            Informe.subDetalleDenominacion.ReportSource = InformeArqueoCajaEfectivoC
            Informe.subDetalleDocumentos.ReportSource = InformeArqueoCajaDocumentosC
            Informe.subDetalleDenominacionD.ReportSource = InformeArqueoCajaEfectivoD
            Informe.subDetalleDocumentosD.ReportSource = InformeArqueoCajaDocumentosD
            Informe.xrsrCajaCordobas.ReportSource = InformeArqueoCajaC
            Informe.xrsrCajaDolares.ReportSource = InformeArqueoCajaD

            If IsDBNull(ds.Tables(0).Rows(0).Item(0)) Then
                Informe.xrpbLogo.Image = Nothing
            Else
                Dim Img() As Byte = Nothing
                Img = CType(ds.Tables(0).Rows(0).Item(0), Byte())
                Try
                    Dim ms As New MemoryStream(Img)
                    Informe.xrpbLogo.Sizing = PictureSizeMode.Stretch
                    Informe.xrpbLogo.Image = Image.FromStream(ms)
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
            End If

            Dim Reporte As New xfReportes
            Informe.Margins = Margenes
            InformeArqueoCajaC.Margins = MargSubr
            InformeArqueoCajaD.Margins = MargSubr
            InformeArqueoCajaDocumentosC.Margins = MargSubr
            InformeArqueoCajaDocumentosD.Margins = MargSubr
            InformeArqueoCajaEfectivoC.Margins = MargSubr
            InformeArqueoCajaEfectivoD.Margins = MargSubr

            Reporte.PrintControl1.PrintingSystem = Informe.PrintingSystem

            If gvDatos.GetFocusedRowCellValue("Moneda") = "USD$" Then
                Informe.xrlAnexo01.Text = "01 - Detalle de Efectivo (Moneda C$ y USD$)"
                Informe.xrlAnexo02.Text = "02 - Detalle de Documentos (Moneda C$ y USD$)"
            Else
                Informe.xrlAnexo01.Text = "01 - Detalle de Efectivo (Moneda C$ y USD$)"
                Informe.xrlAnexo02.Text = "02 - Detalle de Documentos (Moneda C$ y USD$)"
            End If
            Informe.xrlTC.Text = sTC
            Informe.xrlROCAfectados.Text = sROCS
            Informe.xrlTotaROC.Text = sTotalROC
            Informe.xrRazonSocial.Text = RazonSocial
            'Informe.xlPeriodoBC.Text = String.Format("Fecha de Cierre: '{0}' - Responsable de Caja: '{1}'",
            'Format(gvDatos.GetFocusedRowCellValue("Fecha"), "yyyy/MM/dd"),
            'gvDatos.GetFocusedRowCellValue("Usuario"))
            Informe.xlFechaCierre.Text = String.Format("Fecha de Cierre: {0}", Format(gvDatos.GetFocusedRowCellValue("Fecha"), "D"))
            Informe.xlRC.Text = String.Format("Responsable de Caja: {0}", UCase(gvDatos.GetFocusedRowCellValue("Usuario")))
            Informe.xlHoraCierre.Text = String.Format("Hora de Cierre: {0}", Format(gvDatos.GetFocusedRowCellValue("Fecha Creacion"), "T"))
            Informe.CreateDocument()
            Reporte.WindowState = FormWindowState.Maximized
            Reporte.Show(Me)
        Catch ex As Exception
            MsgBox(ex.Message, vbOKOnly, "Advertencia")
        End Try
    End Sub

    Private Function Margins() As Object
        Throw New NotImplementedException()
    End Function

    Private Sub glueCaja_Popup(sender As Object, e As EventArgs)
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub
End Class
