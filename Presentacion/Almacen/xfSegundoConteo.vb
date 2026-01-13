Imports Entidades
Imports Negocio
Imports DevExpress.XtraBars.Docking2010

Public Class xfSegundoConteo
    Dim objNegFG As New nFuncionesGenerales
    Dim objnCM As New nCatalogoMarcas
    Dim objeCM As New eCatalogoMarcas

    Private Sub CargarDatos()
        Dim ds As New DataSet
        ds = objNegFG.Consultas(String.Format("
            Select * 
            From ciInventarioFisicoDetalle 
            Where id_empresa = {0} And IdMarbete = '{1}'", IdEmpresa, teIdMarbete.EditValue), "Marbetes")
        If ds.Tables(0).Rows.Count > 0 Then
            teIdInventario.EditValue = ds.Tables(0).Rows(0).Item("IdInventario")
            teIdMarbete.EditValue = ds.Tables(0).Rows(0).Item("IdMarbete")
            teIdProducto.EditValue = ds.Tables(0).Rows(0).Item("IdEquipoProducto")
            teCodigoAlterno.EditValue = ds.Tables(0).Rows(0).Item("Codigo Alterno")
            teProducto.EditValue = ds.Tables(0).Rows(0).Item("Producto")
            teCantidad.EditValue = ds.Tables(0).Rows(0).Item("Primer Conteo")
        Else
            MsgBox("No existen datos para este número de marbete, por favor verifique", vbOKOnly, "Advertencia")
        End If
    End Sub

    Private Sub Habilitar(ByVal opc As Boolean)
        wuiBotones.Buttons(0).Properties.Enabled = opc
        'wuiBotones.Buttons(1).Properties.Enabled = Not opc
        'wuiBotones.Buttons(2).Properties.Enabled = Not opc
        'wuiBotones.Buttons(3).Properties.Enabled = opc
    End Sub

    Private Sub Limpiar()
        teIdInventario.EditValue = String.Empty
        teIdMarbete.EditValue = String.Empty
        teIdProducto.EditValue = String.Empty
        teCodigoAlterno.EditValue = String.Empty
        teProducto.EditValue = String.Empty
        teCantidad.EditValue = 0.00
    End Sub

    'Private Sub ControlesObjeto()
    '    objeCM.IdEmpresa = IdEmpresa
    '    objeCM.IdMarca = IIf(Val(teIdInventario.Text) = 0, 0, Val(teIdInventario.Text))
    '    objeCM.Marca = teDescripcion.Text
    '    objeCM.Activa = ceActiva.Checked
    '    objeCM.Distribuidor = teProducto.Text
    '    objeCM.Uc = Usuario
    '    objeCM.Um = Usuario
    'End Sub

    Private Function Validar() As Boolean
        Dim ds As New DataSet

        ds = objNegFG.Consultas(String.Format("
            Select  Coalesce([Primer Conteo],0),
                    Coalesce([Segundo Conteo],0)
            From ciInventarioFisico
            Where id_empresa = {0} And
            IdInventario = {1};
        ", IdEmpresa, Val(teIdInventario.EditValue)), "Val")

        Validar = True
        If Val(teCantidad.EditValue) < 0 Then
            Validar = False
            MsgBox("La cantidad correspondiente al primer conteo no puede ser igual a cero", MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Advertencia")
            teCantidad.Select()
        ElseIf ds.Tables(0).Rows(0).Item(0) And ds.Tables(0).Rows(0).Item(1) Then
            Validar = False
            MsgBox("No se puede ingresar información del segundo conteo porque ya esta cerrado, por favor verifique", vbOKOnly, "Advertencia")
            teIdMarbete.Select()
        ElseIf ds.Tables(0).Rows(0).Item(0) = False And ds.Tables(0).Rows(0).Item(1) = False Then
            Validar = False
            MsgBox("No se puede ingresar información del segundo conteo porque aún no esta cerrado el primer conteo, por favor verifique", vbOKOnly, "Advertencia")
            teIdMarbete.Select()
        End If
    End Function

    Private Sub xfSegundoConteo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Limpiar()
        teIdMarbete.Select()
        'Habilitar(True)
    End Sub

    Private Sub wuiBotones_ButtonClick(sender As Object, e As ButtonEventArgs) Handles wuiBotones.ButtonClick
        Try
            Dim tag As String = CType(e.Button, WindowsUIButton).Tag.ToString()
            Select Case tag
                'Case "Crear"
                '    Habilitar(False)
                '    Limpiar()
                '    teDescripcion.Focus()
                '    tEmpresa.Text = IdEmpresa
                '    tRS.Text = RazonSocial
                'Case "Guardar"
                '    If Validar() Then
                '        ControlesObjeto()
                '        objnCM.spCatalogoMarcas(objeCM)
                '        CargarDatos()
                '        Limpiar()
                '        Habilitar(True)
                '    End If
                'Case "Cancelar"
                '    Limpiar()
                '    Habilitar(True)
                Case "Regresar"
                    Close()
            End Select
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub teIdMarbete_KeyPress(sender As Object, e As KeyPressEventArgs) Handles teIdMarbete.KeyPress
        If e.KeyChar = Chr(13) Then
            CargarDatos()
            teCantidad.Select()
        End If
    End Sub

    Private Sub teCantidad_KeyPress(sender As Object, e As KeyPressEventArgs) Handles teCantidad.KeyPress
        If e.KeyChar = Chr(13) Then
            If Validar() Then
                objNegFG.EjecutarComando(String.Format("
                Declare @Existencia      Numeric(18,2),
                        @Id              Varchar(50),
                        @IdBodega        Int;
                
                Select @IdBodega = IdBodega
                From ciInventarioFisico
                Where id_empresa = {1} And IdInventario = {2}
                    
                Set @Id = RIGHT('{3}',10);

                Select @Existencia = unidadesSaldoFinal
                From [dbo].[fExistenciaInventarioxRangoFechaMovimientos]({1},@Id,CONVERT(DATE,Getdate()),CONVERT(DATE,Getdate()),@IdBodega,'','')
                
                Update ciInventarioFisicoDetalle
                Set
                    [Segundo Conteo] = {0},
                    [Sobrante SC] = IIF(@Existencia > {0},(@Existencia - {0}),0),
                    [Faltante SC] = IIF(@Existencia < {0},({0} - @Existencia),0),
                    [Existencia SC] = @Existencia
                Where id_empresa = {1} And IdInventario = {2} And IdMarbete = '{3}';
                /*Update ciInventarioFisicoDetalle
                Set
                    [Segundo Conteo] = {0}
                Where id_empresa = {1} And IdInventario = {2} And IdMarbete = '{3}';*/
            ", Val(teCantidad.EditValue), IdEmpresa, Val(teIdInventario.EditValue), teIdMarbete.EditValue))
                MsgBox("Operación Realizada con Exito", vbOKOnly, "Felicidades")
                Limpiar()
                teIdMarbete.Select()
            Else
                Limpiar()
            End If
        End If
    End Sub
End Class
