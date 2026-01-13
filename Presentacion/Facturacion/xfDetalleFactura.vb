Imports DevExpress
Imports DevExpress.Utils
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraEditors.Repository
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraGrid.Views.Grid
Imports Negocio

Public Class xfDetalleFactura
    Public Property IdFactura As String
    Public Property Moneda As String
    Public Property NoFactura As String
    Public Property IdCliente As Integer
    Public Property Fecha As String
    Public Property NoNC As String
    Public Property TipoCambio As Decimal
    Dim objnFG As New nFuncionesGenerales

#Region "Metodos"
    Private Sub CargarDetalleFactura(ByVal _IdFactura As String, ByRef _Moneda As String)
        Dim ds As New DataSet

        Dim editNumerico As New RepositoryItemTextEdit()
        editNumerico.Mask.MaskType = XtraEditors.Mask.MaskType.Numeric
        editNumerico.Mask.EditMask = "n2"
        editNumerico.DisplayFormat.FormatType = FormatType.Numeric
        editNumerico.DisplayFormat.FormatString = "n2"
        editNumerico.EditFormat.FormatType = FormatType.Numeric
        editNumerico.EditFormat.FormatString = "n2"

        ds = objnFG.Consultas(String.Format("SELECT Q1.[id_empresa]
                                                   ,Q1.[IdFactura]
                                                   ,Q1.[IdEquipoProducto]
                                                   ,Q2.Servicio
                                                   ,Q1.[Indice]
                                                   ,Q1.[Nombre Producto]
                                                   ,Coalesce(Q1.IdCentroCosto,0) IdCentroCosto
                                                   ,Q1.[Unidad Medida]
                                                   ,Q1.[Cantidad]
                                                   ,Q1.[Descuento %]
                                                   ,Q1.[Precio Unitario]
                                                   ,Q1.[Descuento Valor]
                                                   ,Q1.[Excento IVA]
                                                   ,Q1.[IVA]
                                                   ,Q1.[Total Factura]
                                                   ,Q1.[Precio Unitario USD]
                                                   ,Q1.[Descuento Valor USD]
                                                   ,Q1.[IVA USD]
                                                   ,Q1.[Total Factura USD]
                                                   ,0.00 [Cant. N/Crédito]
                                                   ,0.00 [Total N/Crédito]
                                             FROM [dbo].[faFacturasDetalle] As Q1
                                             INNER JOIN ciCatalogoEp As Q2 On
                                                Q1.id_empresa = Q2.id_empresa AND
                                                Q1.IdEquipoProducto = Q2.IdEquipoProducto
                                             WHERE Q1.id_empresa = {0} AND Q1.IdFactura = '{1}'", IdEmpresa, _IdFactura), "DetalleFactura")
        gvDatos.Columns.Clear()
        gcDatos.DataSource = ds.Tables(0)

        gvDatos.Columns("id_empresa").Visible = False
        gvDatos.Columns("Servicio").Visible = False
        gvDatos.Columns("IdFactura").OptionsColumn.AllowEdit = False
        gvDatos.Columns("IdFactura").OptionsColumn.AllowFocus = False
        gvDatos.Columns("IdFactura").Width = 90
        gvDatos.Columns("IdFactura").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        gvDatos.Columns("IdFactura").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        gvDatos.Columns("IdFactura").AppearanceCell.BackColor = Color.LightGray

        gvDatos.Columns("IdEquipoProducto").OptionsColumn.AllowEdit = False
        gvDatos.Columns("IdEquipoProducto").OptionsColumn.AllowFocus = False
        gvDatos.Columns("IdEquipoProducto").Width = 100
        gvDatos.Columns("IdEquipoProducto").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        gvDatos.Columns("IdEquipoProducto").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        gvDatos.Columns("IdEquipoProducto").AppearanceCell.BackColor = Color.LightGray

        gvDatos.Columns("Indice").OptionsColumn.AllowEdit = False
        gvDatos.Columns("Indice").OptionsColumn.AllowFocus = False
        gvDatos.Columns("Indice").Width = 90
        gvDatos.Columns("Indice").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        gvDatos.Columns("Indice").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        gvDatos.Columns("Indice").AppearanceCell.BackColor = Color.LightGray

        gvDatos.Columns("Nombre Producto").OptionsColumn.AllowEdit = False
        gvDatos.Columns("Nombre Producto").OptionsColumn.AllowFocus = False
        gvDatos.Columns("Nombre Producto").Width = 160
        gvDatos.Columns("Nombre Producto").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        gvDatos.Columns("Nombre Producto").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        gvDatos.Columns("Nombre Producto").AppearanceCell.BackColor = Color.LightGray

        gvDatos.Columns("IdCentroCosto").OptionsColumn.AllowEdit = False
        gvDatos.Columns("IdCentroCosto").OptionsColumn.AllowFocus = False
        gvDatos.Columns("IdCentroCosto").Width = 80
        gvDatos.Columns("IdCentroCosto").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        gvDatos.Columns("IdCentroCosto").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        gvDatos.Columns("IdCentroCosto").AppearanceCell.BackColor = Color.LightGray

        gvDatos.Columns("Unidad Medida").OptionsColumn.AllowEdit = False
        gvDatos.Columns("Unidad Medida").OptionsColumn.AllowFocus = False
        gvDatos.Columns("Unidad Medida").Width = 100
        gvDatos.Columns("Unidad Medida").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        gvDatos.Columns("Unidad Medida").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        gvDatos.Columns("Unidad Medida").AppearanceCell.BackColor = Color.LightGray

        gvDatos.Columns("Cantidad").OptionsColumn.AllowEdit = False
        gvDatos.Columns("Cantidad").OptionsColumn.AllowFocus = False
        gvDatos.Columns("Cantidad").Width = 100
        gvDatos.Columns("Cantidad").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        gvDatos.Columns("Cantidad").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        gvDatos.Columns("Cantidad").AppearanceCell.BackColor = Color.LightGray

        gvDatos.Columns("Descuento %").OptionsColumn.AllowEdit = False
        gvDatos.Columns("Descuento %").OptionsColumn.AllowFocus = False
        gvDatos.Columns("Descuento %").ColumnEdit = editNumerico
        gvDatos.Columns("Descuento %").Width = 100
        gvDatos.Columns("Descuento %").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        gvDatos.Columns("Descuento %").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        gvDatos.Columns("Descuento %").AppearanceCell.BackColor = Color.LightGray

        gvDatos.Columns("Excento IVA").OptionsColumn.AllowEdit = False
        gvDatos.Columns("Excento IVA").OptionsColumn.AllowFocus = False
        gvDatos.Columns("Excento IVA").Width = 100
        gvDatos.Columns("Excento IVA").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        gvDatos.Columns("Excento IVA").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        gvDatos.Columns("Excento IVA").AppearanceCell.BackColor = Color.LightGray

        If (_Moneda = "Cordobas") Then
            gvDatos.Columns("Precio Unitario USD").Visible = False
            gvDatos.Columns("Descuento Valor USD").Visible = False
            gvDatos.Columns("IVA USD").Visible = False
            gvDatos.Columns("Total Factura USD").Visible = False

            gvDatos.Columns("Precio Unitario").OptionsColumn.AllowEdit = False
            gvDatos.Columns("Precio Unitario").OptionsColumn.AllowFocus = False
            gvDatos.Columns("Precio Unitario").ColumnEdit = editNumerico
            gvDatos.Columns("Precio Unitario").Width = 120
            gvDatos.Columns("Precio Unitario").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            gvDatos.Columns("Precio Unitario").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            gvDatos.Columns("Precio Unitario").AppearanceCell.BackColor = Color.LightGray

            gvDatos.Columns("Descuento Valor").OptionsColumn.AllowEdit = False
            gvDatos.Columns("Descuento Valor").OptionsColumn.AllowFocus = False
            gvDatos.Columns("Descuento Valor").ColumnEdit = editNumerico
            gvDatos.Columns("Descuento Valor").Width = 120
            gvDatos.Columns("Descuento Valor").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            gvDatos.Columns("Descuento Valor").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            gvDatos.Columns("Descuento Valor").AppearanceCell.BackColor = Color.LightGray

            gvDatos.Columns("IVA").OptionsColumn.AllowEdit = False
            gvDatos.Columns("IVA").OptionsColumn.AllowFocus = False
            gvDatos.Columns("IVA").ColumnEdit = editNumerico
            gvDatos.Columns("IVA").Width = 80
            gvDatos.Columns("IVA").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            gvDatos.Columns("IVA").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            gvDatos.Columns("IVA").AppearanceCell.BackColor = Color.LightGray

            gvDatos.Columns("Total Factura").OptionsColumn.AllowEdit = False
            gvDatos.Columns("Total Factura").OptionsColumn.AllowFocus = False
            gvDatos.Columns("Total Factura").ColumnEdit = editNumerico
            gvDatos.Columns("Total Factura").Width = 120
            gvDatos.Columns("Total Factura").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            gvDatos.Columns("Total Factura").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            gvDatos.Columns("Total Factura").AppearanceCell.BackColor = Color.LightGray
        Else
            gvDatos.Columns("Precio Unitario").Visible = False
            gvDatos.Columns("Descuento Valor").Visible = False
            gvDatos.Columns("IVA").Visible = False
            gvDatos.Columns("Total Factura").Visible = False

            gvDatos.Columns("Precio Unitario USD").OptionsColumn.AllowEdit = False
            gvDatos.Columns("Precio Unitario USD").OptionsColumn.AllowFocus = False
            gvDatos.Columns("Precio Unitario USD").ColumnEdit = editNumerico
            gvDatos.Columns("Precio Unitario USD").Width = 120
            gvDatos.Columns("Precio Unitario USD").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            gvDatos.Columns("Precio Unitario USD").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            gvDatos.Columns("Precio Unitario USD").AppearanceCell.BackColor = Color.LightGray

            gvDatos.Columns("Descuento Valor USD").OptionsColumn.AllowEdit = False
            gvDatos.Columns("Descuento Valor USD").OptionsColumn.AllowFocus = False
            gvDatos.Columns("Descuento Valor USD").ColumnEdit = editNumerico
            gvDatos.Columns("Descuento Valor USD").Width = 120
            gvDatos.Columns("Descuento Valor USD").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            gvDatos.Columns("Descuento Valor USD").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            gvDatos.Columns("Descuento Valor USD").AppearanceCell.BackColor = Color.LightGray

            gvDatos.Columns("IVA USD").OptionsColumn.AllowEdit = False
            gvDatos.Columns("IVA USD").OptionsColumn.AllowFocus = False
            gvDatos.Columns("IVA USD").ColumnEdit = editNumerico
            gvDatos.Columns("IVA USD").Width = 120
            gvDatos.Columns("IVA USD").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            gvDatos.Columns("IVA USD").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            gvDatos.Columns("IVA USD").AppearanceCell.BackColor = Color.LightGray

            gvDatos.Columns("Total Factura USD").OptionsColumn.AllowEdit = False
            gvDatos.Columns("Total Factura USD").OptionsColumn.AllowFocus = False
            gvDatos.Columns("Total Factura USD").ColumnEdit = editNumerico
            gvDatos.Columns("Total Factura USD").Width = 120
            gvDatos.Columns("Total Factura USD").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            gvDatos.Columns("Total Factura USD").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
            gvDatos.Columns("Total Factura USD").AppearanceCell.BackColor = Color.LightGray
        End If

        gvDatos.Columns("Cant. N/Crédito").OptionsColumn.AllowEdit = True
        gvDatos.Columns("Cant. N/Crédito").OptionsColumn.AllowFocus = True
        gvDatos.Columns("Cant. N/Crédito").ColumnEdit = editNumerico
        gvDatos.Columns("Cant. N/Crédito").Width = 120
        gvDatos.Columns("Cant. N/Crédito").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        gvDatos.Columns("Cant. N/Crédito").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far

        gvDatos.Columns("Total N/Crédito").OptionsColumn.AllowEdit = True
        gvDatos.Columns("Total N/Crédito").OptionsColumn.AllowFocus = True
        gvDatos.Columns("Total N/Crédito").ColumnEdit = editNumerico
        gvDatos.Columns("Total N/Crédito").Width = 120
        gvDatos.Columns("Total N/Crédito").AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        gvDatos.Columns("Total N/Crédito").AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        gvDatos.Columns("Total N/Crédito").AppearanceCell.BackColor = Color.LightGray

        gvDatos.GroupSummary.Add()
        gvDatos.Columns.Item("Total N/Crédito").Summary.Add(Data.SummaryItemType.Sum, "Total N/Crédito", "{0:n2}")
        gvDatos.OptionsView.ColumnAutoWidth = False
    End Sub

    Private Sub GuardarPagoFacturaNC()
        Dim TotalNC As Decimal = 0
        Dim TotalNCDolar As Decimal = 0

        For i = 0 To gvDatos.DataRowCount - 1
            If (Moneda = "Cordobas") Then
                TotalNC = gvDatos.GetRowCellValue(i, "Total N/Crédito")
                TotalNCDolar = gvDatos.GetRowCellValue(i, "Total N/Crédito") / TipoCambio
            Else
                TotalNC = gvDatos.GetRowCellValue(i, "Total N/Crédito") * TipoCambio
                TotalNCDolar = gvDatos.GetRowCellValue(i, "Total N/Crédito")
            End If

            If (gvDatos.GetRowCellValue(i, "Cant. N/Crédito") > 0) Then
                objnFG.EjecutarComando(String.Format("SET DATEFORMAT YMD; Execute spfaPagoFacturaNC {0},{1},'{2}','{3}',{4},'{5}','{6}','{7}','{8}',{9},{10},{11},'{12}','{13}','{14}','{15}',{16};",
                                                         IdEmpresa,
                                                         0,
                                                         gvDatos.GetRowCellValue(i, "IdFactura"),
                                                         NoFactura,
                                                         IdCliente,
                                                         Fecha,
                                                         "Nota de Crédito",
                                                         NoNC,
                                                         Moneda.ToUpper(),
                                                         TipoCambio,
                                                         TotalNC,
                                                         TotalNCDolar,
                                                         "",
                                                         "",
                                                         Usuario,
                                                         gvDatos.GetRowCellValue(i, "IdEquipoProducto"),
                                                         gvDatos.GetRowCellValue(i, "IdCentroCosto")))
            End If
        Next
        MessageBox.Show("Datos procesados.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
#End Region

#Region "Acciones"
    Private Sub gvDatos_InitNewRow(sender As Object, e As InitNewRowEventArgs) Handles gvDatos.InitNewRow
        Dim Vista As GridView = CType(sender, GridView)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Cant. N/Crédito"), 0.00)
        Vista.SetRowCellValue(e.RowHandle, Vista.Columns("Total N/Crédito"), 0.00)
    End Sub

    'Validamos los datos
    Private Sub gvDatos_CellValueChanged(sender As Object, e As CellValueChangedEventArgs) Handles gvDatos.CellValueChanged
        Try
            Dim _CantidadOrigen As Decimal = 0
            Dim _Cantidad As Decimal = 0

            If e.Column.FieldName.ToString = "Cant. N/Crédito" Then
                _CantidadOrigen = Convert.ToDecimal(gvDatos.GetFocusedRowCellValue("Cantidad"))
                _Cantidad = Convert.ToDecimal(gvDatos.GetFocusedRowCellValue("Cant. N/Crédito"))
                If (_Cantidad > _CantidadOrigen) Then
                    gvDatos.SetFocusedRowCellValue("Cant. N/Crédito", 0.00)
                    gvDatos.SetFocusedRowCellValue("Total N/Crédito", 0.00)
                    MessageBox.Show("La cantidad ingresada no puede ser mayor a la cantidad del producto facturado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Sub
                Else
                    If (Moneda = "Cordobas") And gvDatos.GetFocusedRowCellValue("Excento IVA") = False Then
                        gvDatos.SetFocusedRowCellValue("Total N/Crédito", (gvDatos.GetFocusedRowCellValue("Precio Unitario") * gvDatos.GetFocusedRowCellValue("Cant. N/Crédito")) * 1.15)
                    ElseIf (Moneda = "Cordobas") And gvDatos.GetFocusedRowCellValue("Excento IVA") = True Then
                        gvDatos.SetFocusedRowCellValue("Total N/Crédito", (gvDatos.GetFocusedRowCellValue("Precio Unitario") * gvDatos.GetFocusedRowCellValue("Cant. N/Crédito")))
                    ElseIf (Moneda = "Dolares") And gvDatos.GetFocusedRowCellValue("Excento IVA") = False Then
                        gvDatos.SetFocusedRowCellValue("Total N/Crédito", (gvDatos.GetFocusedRowCellValue("Precio Unitario USD") * gvDatos.GetFocusedRowCellValue("Cant. N/Crédito")) * 1.15)
                    ElseIf (Moneda = "Dolares") And gvDatos.GetFocusedRowCellValue("Excento IVA") = True Then
                        gvDatos.SetFocusedRowCellValue("Total N/Crédito", (gvDatos.GetFocusedRowCellValue("Precio Unitario USD") * gvDatos.GetFocusedRowCellValue("Cant. N/Crédito")))
                    End If
                End If
            End If
        Catch ex As Exception
            Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub xfDetalleFactura_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            CargarDetalleFactura(Me.IdFactura, Moneda)
        Catch ex As Exception
            Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub WindowsUIButtonPanel1_Click(sender As Object, e As ButtonEventArgs) Handles WindowsUIButtonPanel1.ButtonClick
        Dim btn As WindowsUIButton = TryCast(e.Button, WindowsUIButton)
        Try
            If btn.Tag IsNot Nothing AndAlso btn.Tag.Equals("Aceptar") Then
                GuardarPagoFacturaNC()
            Else
                Me.Close()
            End If
        Catch ex As Exception
            Variables_Globales.Log(Variables_Globales.DirectorioDelLog, String.Format("Error - '{0}'", ex.Message), False, MessageBoxIcon.Error)
            MsgBox(ex.Message)
        End Try
    End Sub
#End Region

End Class