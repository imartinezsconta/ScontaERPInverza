Imports DevExpress.XtraEditors.Controls
Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors

Partial Public Class xfLimitedeCredito
    Dim objnFG As New nFuncionesGenerales
    Dim objnTF As New nfaLimiteCredito
    Dim objeTF As New efaLimiteCredito

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objnFG.Consultas(String.Format("Select Q1.id_empresa,
                                                    Q1.IdLimiteCredito,   
                                                    Q1.FechaRegistro,   
                                                    Q3.[razon_social],
                                                    Q1.Descripcion,
                                                    Q1.[Dias Credito],
                                                    Q1.TC,
                                                    Q1.[Monto Limite C$],
                                                    Q1.[Monto Limite U$],
                                                    Q1.Activo,
                                                    Q1.uc,
                                                    Q1.fc,
                                                    Q1.um,
                                                    Q1.fm
                                            From faLimitedeCredito As Q1                                           
                                            INNER JOIN mseEmpresas AS Q3 ON Q3.id_empresa = Q1.id_empresa
                                            Where Q1.id_empresa = {0}", IdEmpresa), "Limite de Credito")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)
        gvDatos.Columns.Item("id_empresa").Visible = False
        gvDatos.Columns.Item("razon_social").Visible = False
        gvDatos.Columns.Item("IdLimiteCredito").Visible = False
        gvDatos.Columns.Item("Activo").Visible = False
        gvDatos.OptionsView.ColumnAutoWidth = False
        gvDatos.BestFitColumns()
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        lcgControles.Enabled = Not opc
        wuiBotones.Buttons(0).Properties.Enabled = opc
        wuiBotones.Buttons(1).Properties.Enabled = Not opc
        wuiBotones.Buttons(2).Properties.Enabled = Not opc
        wuiBotones.Buttons(3).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        tIDLimitedeCredito.Text = "0"
        tIDLimitedeCredito.Enabled = False
        deFecha.EditValue = Now
        mdescripcion.Text = String.Empty
        NDiasdeCredito.Text = 0
        TeMontoLimiteC.Text = 0.00
        teMontoLimiteU.Text = 0.00
        ChkEstado.Checked = False
    End Sub

    Private Sub xfLimitedeCredito_Load(sender As Object, e As EventArgs) Handles Me.Load
        teTC.EditValue = BuscarTCE()
        CargarDatos()
        Habilitar(True)
    End Sub


#Region "BuscarTC"
    Private Function BuscarTC() As Double
        Dim ds As New DataSet
        Dim Fecha As String
        Try
            deFecha.EditValue = IIf(deFecha.EditValue = Nothing, Now, deFecha.EditValue)
            Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"),
                                                                     Format(Month(deFecha.EditValue), "00"),
                                                                     Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
            ds = objnFG.Consultas(String.Format("SELECT CASE WHEN ValorOficial IS NULL 
                                                                                         THEN 0 
                                                                                         ELSE ValorOficial 
                                                                                END
                                                                    FROM    cTasaCambio 
                                                                    WHERE  Fecha = '{0}'", Fecha), "TasaCambio")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        If ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item(0)
        Else
            Return 0
        End If
    End Function
#End Region

    Private Sub ValidarTC()
        teTC.Text = BuscarTC()
        If Val(teTC.Text) = 0 Or teTC.Text = vbNullString Then
            MsgBox("El Tipo de Cambio de Compra no ha sido registrada para esta fecha, por favor ingrese el valor antes de intentar grabar la Factura", vbOKOnly, "Advertencia")
            Habilitar(True)
            Limpiar()
        End If
    End Sub

    Private Sub CargarObjeto()
        objeTF.IdEmpresa = IdEmpresa
        objeTF.IdLimiteCredito = IIf(tIDLimitedeCredito.Text = String.Empty, 0, Val(tIDLimitedeCredito.EditValue))
        objeTF.FechaRegistro = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"),
                                                                                                     Format(Month(deFecha.EditValue), "00"),
                                                                                                     Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
        objeTF.TC = teTC.Text
        objeTF.Descripcion = mdescripcion.Text
        objeTF.DiasCredito = NDiasdeCredito.Text
        objeTF.MontoLimiteC = TeMontoLimiteC.Text
        objeTF.MontoLimiteU = teMontoLimiteU.Text
        If ChkEstado.Checked = True Then
            objeTF.Activo = True
        Else
            objeTF.Activo = False
        End If
        objeTF.Uc = Usuario
        objeTF.Um = Usuario
    End Sub

    Private Function Validar() As Boolean
        Validar = True
        If mdescripcion.Text = vbNullString Then
            Validar = False
            MsgBox("La descripcion no puede ser vacío", vbOKOnly, "Advertencia")
            mdescripcion.Focus()
        End If
    End Function

    Private Sub gcDatos_DoubleClick(sender As Object, e As EventArgs) Handles gcDatos.DoubleClick
        Limpiar()
        Habilitar(False)
        tEmpresa.Text = gvDatos.GetFocusedRowCellValue("id_empresa")
        tRS.Text = gvDatos.GetFocusedRowCellValue("razon_social")
        tIDLimitedeCredito.Text = gvDatos.GetFocusedRowCellValue("IdLimiteCredito")
        deFecha.EditValue = gvDatos.GetFocusedRowCellValue("FechaRegistro")
        mdescripcion.Text = gvDatos.GetFocusedRowCellValue("Descripcion")
        NDiasdeCredito.Text = gvDatos.GetFocusedRowCellValue("Dias Credito")
        teTC.Text = gvDatos.GetFocusedRowCellValue("TC")
        TeMontoLimiteC.Text = gvDatos.GetFocusedRowCellValue("Monto Limite C$")
        teMontoLimiteU.Text = gvDatos.GetFocusedRowCellValue("Monto Limite U$")
        ChkEstado.Checked = gvDatos.GetFocusedRowCellValue("Activo")
        tIDLimitedeCredito.Enabled = False
        mdescripcion.Focus()
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                Case "Crear"
                    Limpiar()
                    Habilitar(False)
                    mdescripcion.Focus()
                    tEmpresa.Text = IdEmpresa
                    tIDLimitedeCredito.EditValue = "0"
                    tRS.Text = RazonSocial
                    ChkEstado.Checked = True
                Case "Guardar"
                    Try
                        If Validar() Then
                            CargarObjeto()
                            objnTF.acLimiteCredito(objeTF)
                            MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                            CargarDatos()
                            Limpiar()
                            Habilitar(True)
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                    End Try
                Case "Cancelar"
                    Limpiar()
                    Habilitar(True)
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub glueArchivo_Popup(sender As Object, e As EventArgs)
        Dim ctrl As GridLookUpEdit = sender
        ctrl.Properties.View.BestFitColumns()
    End Sub

    Private Function BuscarTCE() As Double
        Dim ds As New DataSet
        Dim Fecha As String
        Try
            Fecha = String.Format("{0}/{1}/{2}", Format(Year(deFecha.EditValue), "0000"), Format(Month(deFecha.EditValue), "00"), Format(Microsoft.VisualBasic.Day(deFecha.EditValue), "00"))
            ds = objnFG.Consultas(String.Format(" SELECT CASE WHEN ValorOficial IS NULL 
                                                                                 THEN 0 
                                                                                 ELSE ValorOficial 
                                                                                 END 
                                                                     FROM    cTasaCambio 
                                                                     WHERE  Fecha = '{0}'", Fecha), "TasaCambio")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        If ds.Tables(0).Rows.Count > 0 Then
            Return ds.Tables(0).Rows(0).Item(0)
        Else
            Return 0
        End If
    End Function

    Private Sub deFecha_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles deFecha.Validating
        ValidarTC()
    End Sub

    Private Sub TeMontoLimiteC_Validating(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles TeMontoLimiteC.Validating
        teMontoLimiteU.Text = Math.Round(TeMontoLimiteC.Text / teTC.Text, 4, MidpointRounding.ToEven)

    End Sub
End Class
