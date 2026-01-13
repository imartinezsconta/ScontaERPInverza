Imports DevExpress.XtraTreeList
Imports DevExpress.XtraTreeList.Columns
Imports DevExpress.XtraTreeList.Nodes
Imports Entidades
Imports Negocio

Public Class xfConfigurarCC
    Dim objnFG As New nFuncionesGenerales
    Dim objeCC As New e_cConfigurarCatalogoContable
    Dim objnCC As New nCatalogoContable

    Dim Guardar As Boolean = False
    Dim Cancelar As Boolean = False

    Private Sub sbSalir_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles sbSalir.Click
        Close()
    End Sub

    Private Sub CargarDatos()
        Try
            Dim ds As New DataSet
            ds = objnFG.Consultas(String.Format("Select * From cConfiguracionCatalogoContable Where id_empresa = {0}", IdEmpresa), "Configuracion")
            gvRegistros.Columns.Clear()
            gcRegistros.DataSource = ds.Tables(0)
            gvRegistros.BestFitColumns()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Habilitar(ByVal Opc As Boolean)
        Try
            gcControles.Enabled = Not Opc
            sbCrear.Enabled = Opc
            sbCancelar.Enabled = Not Opc
            sbImprimir.Enabled = Opc
            sbGuardar.Enabled = Not Opc
            sbSalir.Enabled = Opc
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Limpiar()
        Try
            cbeSeparador.Text = String.Empty
            cbeSeparador.Focus()
            seNivel1.EditValue = 0
            seNivel2.EditValue = 0
            seNivel3.EditValue = 0
            seNivel4.EditValue = 0
            seNivel5.EditValue = 0
            seNivel6.EditValue = 0
            tlCC.Columns.Clear()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbCrear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles sbCrear.Click
        Try
            Dim ds As New DataSet

            ds = objnFG.Consultas(String.Format("SELECT CASE WHEN COUNT(cad.id_empresa) IS NULL THEN 0 ELSE COUNT(cad.id_empresa) END AS Cuenta " &
                                                "FROM cConfiguracionCatalogoContable AS cad WHERE cad.id_empresa = {0}", IdEmpresa), "ConfigCatalogoContable")
            If ds.Tables(0).Rows(0).Item(0) > 0 Then
                MsgBox("No se puede Crear una nueva estructura del Catálogo Contable porque ya existe una registrada para esta empresa, modifique " &
                       "el registro actual para ajustarlo a sus necesidades", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            Limpiar()
            Habilitar(False)
            cbeSeparador.Focus()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub sbCancelar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles sbCancelar.Click
        Try
            Limpiar()
            Habilitar(True)
            Guardar = False
            Cancelar = True
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CargarObjeto()
        Try
            objeCC.IdEmpresa = IdEmpresa
            objeCC.Separador = cbeSeparador.EditValue
            objeCC.Nivel1 = seNivel1.EditValue
            objeCC.Nivel2 = seNivel2.EditValue
            objeCC.Nivel3 = seNivel3.EditValue
            objeCC.Nivel4 = seNivel4.EditValue
            objeCC.Nivel5 = seNivel5.EditValue
            objeCC.Nivel6 = seNivel6.EditValue
            objeCC.Uc = Usuario
            objeCC.Um = Usuario
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function Validar() As Boolean
        Try
            Validar = True
            If seNivel1.EditValue <= 0 Then
                Validar = False
                MsgBox("La longitud seleccionada para el Nivel01 no puede ser igual a cero, por favor verifique", vbOKOnly, "Advertencia")
                seNivel1.Focus()
            ElseIf seNivel2.EditValue <= 0 Then
                Validar = False
                MsgBox("La longitud seleccionada para el Nivel02 no puede ser igual a cero, por favor verifique", vbOKOnly, "Advertencia")
                seNivel2.Focus()
            ElseIf seNivel3.EditValue <= 0 Then
                Validar = False
                MsgBox("La longitud seleccionada para el Nivel03 no puede ser igual a cero, por favor verifique", vbOKOnly, "Advertencia")
                seNivel3.Focus()
            ElseIf seNivel4.EditValue <= 0 Then
                Validar = False
                MsgBox("La longitud seleccionada para el Nivel04 no puede ser igual a cero, por favor verifique", vbOKOnly, "Advertencia")
                seNivel4.Focus()
            ElseIf seNivel5.EditValue <= 0 Then
                Validar = False
                MsgBox("La longitud seleccionada para el Nivel05 no puede ser igual a cero, por favor verifique", vbOKOnly, "Advertencia")
                seNivel5.Focus()
            ElseIf seNivel6.EditValue <= 0 Then
                Validar = False
                MsgBox("La longitud seleccionada para el Nivel06 no puede ser igual a cero, por favor verifique", vbOKOnly, "Advertencia")
                seNivel6.Focus()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Function

    Private Sub sbGuardar_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles sbGuardar.Click
        Try
            If Validar() Then
                Guardar = True
                Cancelar = False
                CargarObjeto()
                objnCC.spConfigurarCatalogoContable(objeCC)
                CargarDatos()
                Limpiar()
                Habilitar(True)
                sbCrear.Focus()
            End If
        Catch ex As Exception
            acMensajes.Show(Me, "Nuevo Mensaje", ex.Message)
        End Try
    End Sub

    Private Sub xfTipoAsiento_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        CargarDatos()
        Habilitar(True)
        tEmpresa.Text = IdEmpresa
        tRS.Text = RazonSocial
    End Sub

    Private Sub gcRegistros_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles gcRegistros.DoubleClick
        Try
            Dim ds As New DataSet
            ds = objnFG.Consultas(String.Format("SELECT CASE WHEN COUNT(cad.Cuenta) IS NULL THEN 0 ELSE COUNT(cad.Cuenta) END AS Cuenta " &
                                                "FROM cAsientoDetalle AS cad WHERE cad.id_empresa = {0}", IdEmpresa), "CatalogoContable")
            If ds.Tables(0).Rows(0).Item(0) > 0 Then
                MsgBox("No se puede modificar la estructura del Catálogo Contable porque ya hay transacciones registradas", vbOKOnly, "Advertencia")
                Exit Sub
            End If
            ds = Nothing
            ds = objnFG.Consultas(String.Format("SELECT CASE WHEN COUNT(cad.Cuenta) IS NULL THEN 0 ELSE COUNT(cad.Cuenta) END AS Cuenta " &
                                                "FROM cCatalogoContable AS cad WHERE cad.id_empresa = {0}", IdEmpresa), "CatalogoContable")
            If ds.Tables(0).Rows(0).Item(0) > 0 Then
                MsgBox("No se puede modificar la estructura del Catálogo Contable porque ya hay Cuentas Contables registradas, elimine las " &
                       "cuentas y luego retorne a esta pantalla para continuar", vbOKOnly, "Advertencia")
                Exit Sub
            End If

            Limpiar()
            Habilitar(False)
            Guardar = False
            Cancelar = False
            tEmpresa.Text = IdEmpresa
            tRS.Text = RazonSocial
            cbeSeparador.EditValue = gvRegistros.GetFocusedRowCellValue("Separador")
            seNivel1.EditValue = gvRegistros.GetFocusedRowCellValue("Nivel01")
            seNivel2.EditValue = gvRegistros.GetFocusedRowCellValue("Nivel02")
            seNivel3.EditValue = gvRegistros.GetFocusedRowCellValue("Nivel03")
            seNivel4.EditValue = gvRegistros.GetFocusedRowCellValue("Nivel04")
            seNivel5.EditValue = gvRegistros.GetFocusedRowCellValue("Nivel05")
            seNivel6.EditValue = gvRegistros.GetFocusedRowCellValue("Nivel06")
            cbeSeparador.Focus()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub CrearColumnas(ByVal tl As TreeList)
        Try
            tl.BeginUpdate()
            Dim col1 As TreeListColumn = tl.Columns.Add()
            Dim col2 As TreeListColumn = tl.Columns.Add()

            col1.Caption = "Nivel"
            col1.VisibleIndex = 0
            col2.Caption = "Catálogo Contable"
            col2.VisibleIndex = 1
            tl.EndUpdate()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub seNivel1_EditValueChanged(sender As Object, e As EventArgs) Handles seNivel1.EditValueChanged
        Try
            If Guardar Or Cancelar Then
                Exit Sub
            End If
            If seNivel1.EditValue >= 0 Then
                tlCC.Columns.Clear()
                tlCC.Nodes.Clear()
                CrearColumnas(tlCC)
                Dim rootNivel1 As TreeListNode = tlCC.AppendNode(New Object() {1, RetornarCadena(seNivel1.EditValue)}, 0)
            Else
                MsgBox("La longitud de caracteres de este nivel no puede ser menor que 0", vbOKOnly, "Advertencia")
                seNivel1.EditValue = 1
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function RetornarCadena(Cantidad As Integer) As String
        Dim Indice As Integer = IIf(Cantidad = 1, 1, Cantidad - 1)
        Dim Caracter As String = IIf(Cantidad = 1, "", StrDup(Indice, "0")) & "1"
        Return Caracter
    End Function

    Private Sub seNivel2_EditValueChanged(sender As Object, e As EventArgs) Handles seNivel2.EditValueChanged
        Try
            If Guardar Or Cancelar Then
                Exit Sub
            End If
            If cbeSeparador.EditValue.ToString = "-1" Or cbeSeparador.EditValue.ToString = "" Then
                MsgBox("Debe seleccionar el caracter separador para los diferentes niveles", vbOKOnly, "Advertencia")
                cbeSeparador.Focus()
                Exit Sub
            Else
                If seNivel2.EditValue >= 0 Then
                    tlCC.Columns.Clear()
                    tlCC.Nodes.Clear()
                    CrearColumnas(tlCC)

                    Dim strN1 As String = RetornarCadena(seNivel1.EditValue)
                    Dim strN2 As String = strN1 & cbeSeparador.EditValue & RetornarCadena(seNivel2.EditValue)

                    tlCC.BeginUnboundLoad()
                    Dim rootNivel1 As TreeListNode = tlCC.AppendNode(New Object() {1, strN1}, 0)
                    Dim rootNivel2 As TreeListNode = tlCC.AppendNode(New Object() {2, strN2}, rootNivel1)
                    tlCC.EndUnboundLoad()
                    tlCC.ExpandAll()
                Else
                    MsgBox("La longitud de caracteres de este nivel no puede ser menor que 0", vbOKOnly, "Advertencia")
                    seNivel1.EditValue = 1
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub seNivel3_EditValueChanged(sender As Object, e As EventArgs) Handles seNivel3.EditValueChanged
        Try
            If Guardar Or Cancelar Then
                Exit Sub
            End If
            If cbeSeparador.EditValue.ToString = "-1" Or cbeSeparador.EditValue.ToString = "" Then
                MsgBox("Debe seleccionar el caracter separador para los diferentes niveles", vbOKOnly, "Advertencia")
                cbeSeparador.Focus()
                Exit Sub
            Else
                If seNivel3.EditValue >= 0 Then
                    tlCC.Columns.Clear()
                    tlCC.Nodes.Clear()
                    CrearColumnas(tlCC)

                    Dim strN1 As String = RetornarCadena(seNivel1.EditValue)
                    Dim strN2 As String = strN1 & cbeSeparador.EditValue & RetornarCadena(seNivel2.EditValue)
                    Dim strN3 As String = strN2 & cbeSeparador.EditValue & RetornarCadena(seNivel3.EditValue)

                    tlCC.BeginUnboundLoad()
                    Dim rootNivel1 As TreeListNode = tlCC.AppendNode(New Object() {1, strN1}, 0)
                    Dim rootNivel2 As TreeListNode = tlCC.AppendNode(New Object() {2, strN2}, rootNivel1)
                    Dim rootNivel3 As TreeListNode = tlCC.AppendNode(New Object() {3, strN3}, rootNivel2)
                    tlCC.EndUnboundLoad()
                    tlCC.ExpandAll()
                Else
                    MsgBox("La longitud de caracteres de este nivel no puede ser menor que 0", vbOKOnly, "Advertencia")
                    seNivel1.EditValue = 1
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub seNivel4_EditValueChanged(sender As Object, e As EventArgs) Handles seNivel4.EditValueChanged
        Try
            If Guardar Or Cancelar Then
                Exit Sub
            End If
            If cbeSeparador.EditValue.ToString = "-1" Or cbeSeparador.EditValue.ToString = "" Then
                MsgBox("Debe seleccionar el caracter separador para los diferentes niveles", vbOKOnly, "Advertencia")
                cbeSeparador.Focus()
                Exit Sub
            Else
                If seNivel4.EditValue >= 0 Then
                    tlCC.Columns.Clear()
                    tlCC.Nodes.Clear()
                    CrearColumnas(tlCC)

                    Dim strN1 As String = RetornarCadena(seNivel1.EditValue)
                    Dim strN2 As String = strN1 & cbeSeparador.EditValue & RetornarCadena(seNivel2.EditValue)
                    Dim strN3 As String = strN2 & cbeSeparador.EditValue & RetornarCadena(seNivel3.EditValue)
                    Dim strN4 As String = strN3 & cbeSeparador.EditValue & RetornarCadena(seNivel4.EditValue)

                    tlCC.BeginUnboundLoad()
                    Dim rootNivel1 As TreeListNode = tlCC.AppendNode(New Object() {1, strN1}, 0)
                    Dim rootNivel2 As TreeListNode = tlCC.AppendNode(New Object() {2, strN2}, rootNivel1)
                    Dim rootNivel3 As TreeListNode = tlCC.AppendNode(New Object() {3, strN3}, rootNivel2)
                    Dim rootNivel4 As TreeListNode = tlCC.AppendNode(New Object() {4, strN4}, rootNivel3)
                    tlCC.EndUnboundLoad()
                    tlCC.ExpandAll()
                Else
                    MsgBox("La longitud de caracteres de este nivel no puede ser menor que 0", vbOKOnly, "Advertencia")
                    seNivel1.EditValue = 1
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub seNivel5_EditValueChanged(sender As Object, e As EventArgs) Handles seNivel5.EditValueChanged
        Try
            If Guardar Or Cancelar Then
                Exit Sub
            End If
            If cbeSeparador.EditValue.ToString = "-1" Or cbeSeparador.EditValue.ToString = "" Then
                MsgBox("Debe seleccionar el caracter separador para los diferentes niveles", vbOKOnly, "Advertencia")
                cbeSeparador.Focus()
                Exit Sub
            Else
                If seNivel5.EditValue >= 0 Then
                    tlCC.Columns.Clear()
                    tlCC.Nodes.Clear()
                    CrearColumnas(tlCC)

                    Dim strN1 As String = RetornarCadena(seNivel1.EditValue)
                    Dim strN2 As String = strN1 & cbeSeparador.EditValue & RetornarCadena(seNivel2.EditValue)
                    Dim strN3 As String = strN2 & cbeSeparador.EditValue & RetornarCadena(seNivel3.EditValue)
                    Dim strN4 As String = strN3 & cbeSeparador.EditValue & RetornarCadena(seNivel4.EditValue)
                    Dim strN5 As String = strN4 & cbeSeparador.EditValue & RetornarCadena(seNivel5.EditValue)

                    tlCC.BeginUnboundLoad()
                    Dim rootNivel1 As TreeListNode = tlCC.AppendNode(New Object() {1, strN1}, 0)
                    Dim rootNivel2 As TreeListNode = tlCC.AppendNode(New Object() {2, strN2}, rootNivel1)
                    Dim rootNivel3 As TreeListNode = tlCC.AppendNode(New Object() {3, strN3}, rootNivel2)
                    Dim rootNivel4 As TreeListNode = tlCC.AppendNode(New Object() {4, strN4}, rootNivel3)
                    Dim rootNivel5 As TreeListNode = tlCC.AppendNode(New Object() {5, strN5}, rootNivel4)
                    tlCC.EndUnboundLoad()
                    tlCC.ExpandAll()
                Else
                    MsgBox("La longitud de caracteres de este nivel no puede ser menor que 0", vbOKOnly, "Advertencia")
                    seNivel1.EditValue = 1
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub seNivel6_EditValueChanged(sender As Object, e As EventArgs) Handles seNivel6.EditValueChanged
        Try
            If Guardar Or Cancelar Then
                Exit Sub
            End If
            If cbeSeparador.EditValue.ToString = "-1" Or cbeSeparador.EditValue.ToString = "" Then
                MsgBox("Debe seleccionar el caracter separador para los diferentes niveles", vbOKOnly, "Advertencia")
                cbeSeparador.Focus()
                Exit Sub
            Else
                If seNivel6.EditValue >= 0 Then
                    tlCC.Columns.Clear()
                    tlCC.Nodes.Clear()
                    CrearColumnas(tlCC)

                    Dim strN1 As String = RetornarCadena(seNivel1.EditValue)
                    Dim strN2 As String = strN1 & cbeSeparador.EditValue & RetornarCadena(seNivel2.EditValue)
                    Dim strN3 As String = strN2 & cbeSeparador.EditValue & RetornarCadena(seNivel3.EditValue)
                    Dim strN4 As String = strN3 & cbeSeparador.EditValue & RetornarCadena(seNivel4.EditValue)
                    Dim strN5 As String = strN4 & cbeSeparador.EditValue & RetornarCadena(seNivel5.EditValue)
                    Dim strN6 As String = strN5 & cbeSeparador.EditValue & RetornarCadena(seNivel6.EditValue)

                    tlCC.BeginUnboundLoad()
                    Dim rootNivel1 As TreeListNode = tlCC.AppendNode(New Object() {1, strN1}, 0)
                    Dim rootNivel2 As TreeListNode = tlCC.AppendNode(New Object() {2, strN2}, rootNivel1)
                    Dim rootNivel3 As TreeListNode = tlCC.AppendNode(New Object() {3, strN3}, rootNivel2)
                    Dim rootNivel4 As TreeListNode = tlCC.AppendNode(New Object() {4, strN4}, rootNivel3)
                    Dim rootNivel5 As TreeListNode = tlCC.AppendNode(New Object() {5, strN5}, rootNivel4)
                    Dim rootNivel6 As TreeListNode = tlCC.AppendNode(New Object() {6, strN6}, rootNivel5)
                    tlCC.EndUnboundLoad()
                    tlCC.ExpandAll()
                Else
                    MsgBox("La longitud de caracteres de este nivel no puede ser menor que 0", vbOKOnly, "Advertencia")
                    seNivel1.EditValue = 1
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class