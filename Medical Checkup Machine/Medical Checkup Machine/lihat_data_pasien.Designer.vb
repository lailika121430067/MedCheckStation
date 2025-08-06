<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class lihat_data_pasien
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(lihat_data_pasien))
        Dim ChartArea1 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend1 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series1 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Me.btn_close = New System.Windows.Forms.Label()
        Me.lbl_kelamin = New System.Windows.Forms.ComboBox()
        Me.lbl_tgl = New System.Windows.Forms.DateTimePicker()
        Me.lbl_alamat = New System.Windows.Forms.TextBox()
        Me.lbl_nama = New System.Windows.Forms.TextBox()
        Me.lbl_telp = New System.Windows.Forms.TextBox()
        Me.lbl_id = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dtg_riwayat = New System.Windows.Forms.DataGridView()
        Me.btn_excell = New Bunifu.Framework.UI.BunifuFlatButton()
        Me.btn_print = New Bunifu.Framework.UI.BunifuFlatButton()
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument()
        Me.Chart1 = New System.Windows.Forms.DataVisualization.Charting.Chart()
        CType(Me.dtg_riwayat, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Chart1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btn_close
        '
        Me.btn_close.AutoSize = True
        Me.btn_close.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_close.ForeColor = System.Drawing.Color.White
        Me.btn_close.Location = New System.Drawing.Point(970, 9)
        Me.btn_close.Name = "btn_close"
        Me.btn_close.Size = New System.Drawing.Size(18, 18)
        Me.btn_close.TabIndex = 52
        Me.btn_close.Text = "X"
        '
        'lbl_kelamin
        '
        Me.lbl_kelamin.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.lbl_kelamin.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.lbl_kelamin.Enabled = False
        Me.lbl_kelamin.FormattingEnabled = True
        Me.lbl_kelamin.Items.AddRange(New Object() {"Pria", "Wanita"})
        Me.lbl_kelamin.Location = New System.Drawing.Point(93, 99)
        Me.lbl_kelamin.Name = "lbl_kelamin"
        Me.lbl_kelamin.Size = New System.Drawing.Size(227, 21)
        Me.lbl_kelamin.TabIndex = 92
        '
        'lbl_tgl
        '
        Me.lbl_tgl.CustomFormat = "yyyy-MM-dd"
        Me.lbl_tgl.Enabled = False
        Me.lbl_tgl.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.lbl_tgl.Location = New System.Drawing.Point(621, 71)
        Me.lbl_tgl.Name = "lbl_tgl"
        Me.lbl_tgl.Size = New System.Drawing.Size(79, 20)
        Me.lbl_tgl.TabIndex = 89
        Me.lbl_tgl.Value = New Date(2022, 9, 12, 0, 0, 0, 0)
        '
        'lbl_alamat
        '
        Me.lbl_alamat.Enabled = False
        Me.lbl_alamat.Location = New System.Drawing.Point(386, 99)
        Me.lbl_alamat.Name = "lbl_alamat"
        Me.lbl_alamat.Size = New System.Drawing.Size(602, 20)
        Me.lbl_alamat.TabIndex = 90
        '
        'lbl_nama
        '
        Me.lbl_nama.Enabled = False
        Me.lbl_nama.Location = New System.Drawing.Point(93, 71)
        Me.lbl_nama.Name = "lbl_nama"
        Me.lbl_nama.Size = New System.Drawing.Size(227, 20)
        Me.lbl_nama.TabIndex = 87
        '
        'lbl_telp
        '
        Me.lbl_telp.Enabled = False
        Me.lbl_telp.Location = New System.Drawing.Point(829, 72)
        Me.lbl_telp.Name = "lbl_telp"
        Me.lbl_telp.Size = New System.Drawing.Size(159, 20)
        Me.lbl_telp.TabIndex = 91
        '
        'lbl_id
        '
        Me.lbl_id.Enabled = False
        Me.lbl_id.Location = New System.Drawing.Point(386, 72)
        Me.lbl_id.Name = "lbl_id"
        Me.lbl_id.Size = New System.Drawing.Size(119, 20)
        Me.lbl_id.TabIndex = 88
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.ForeColor = System.Drawing.Color.White
        Me.Label13.Location = New System.Drawing.Point(341, 102)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(39, 13)
        Me.Label13.TabIndex = 86
        Me.Label13.Text = "Alamat"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.ForeColor = System.Drawing.Color.White
        Me.Label5.Location = New System.Drawing.Point(543, 74)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(72, 13)
        Me.Label5.TabIndex = 85
        Me.Label5.Text = "Tanggal Lahir"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.ForeColor = System.Drawing.Color.White
        Me.Label11.Location = New System.Drawing.Point(12, 78)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(35, 13)
        Me.Label11.TabIndex = 84
        Me.Label11.Text = "Nama"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.ForeColor = System.Drawing.Color.White
        Me.Label4.Location = New System.Drawing.Point(12, 102)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(71, 13)
        Me.Label4.TabIndex = 83
        Me.Label4.Text = "Jenis Kelamin"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(341, 74)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(18, 13)
        Me.Label3.TabIndex = 82
        Me.Label3.Text = "ID"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.ForeColor = System.Drawing.Color.White
        Me.Label9.Location = New System.Drawing.Point(743, 75)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(80, 13)
        Me.Label9.TabIndex = 81
        Me.Label9.Text = "Nomor Telepon"
        '
        'Label1
        '
        Me.Label1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(12, 27)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(976, 23)
        Me.Label1.TabIndex = 93
        Me.Label1.Text = "RIWAYAT DATA PEMERIKSAAN"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'dtg_riwayat
        '
        Me.dtg_riwayat.AllowUserToAddRows = False
        Me.dtg_riwayat.AllowUserToResizeRows = False
        Me.dtg_riwayat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dtg_riwayat.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dtg_riwayat.Location = New System.Drawing.Point(15, 173)
        Me.dtg_riwayat.Name = "dtg_riwayat"
        Me.dtg_riwayat.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dtg_riwayat.Size = New System.Drawing.Size(568, 304)
        Me.dtg_riwayat.TabIndex = 94
        '
        'btn_excell
        '
        Me.btn_excell.Activecolor = System.Drawing.Color.MidnightBlue
        Me.btn_excell.BackColor = System.Drawing.Color.MidnightBlue
        Me.btn_excell.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btn_excell.BorderRadius = 0
        Me.btn_excell.ButtonText = "Save as"
        Me.btn_excell.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_excell.DisabledColor = System.Drawing.Color.Gray
        Me.btn_excell.Iconcolor = System.Drawing.Color.Transparent
        Me.btn_excell.Iconimage = CType(resources.GetObject("btn_excell.Iconimage"), System.Drawing.Image)
        Me.btn_excell.Iconimage_right = Nothing
        Me.btn_excell.Iconimage_right_Selected = Nothing
        Me.btn_excell.Iconimage_Selected = Nothing
        Me.btn_excell.IconMarginLeft = 0
        Me.btn_excell.IconMarginRight = 0
        Me.btn_excell.IconRightVisible = True
        Me.btn_excell.IconRightZoom = 0R
        Me.btn_excell.IconVisible = True
        Me.btn_excell.IconZoom = 90.0R
        Me.btn_excell.IsTab = False
        Me.btn_excell.Location = New System.Drawing.Point(893, 125)
        Me.btn_excell.Name = "btn_excell"
        Me.btn_excell.Normalcolor = System.Drawing.Color.MidnightBlue
        Me.btn_excell.OnHovercolor = System.Drawing.Color.SlateBlue
        Me.btn_excell.OnHoverTextColor = System.Drawing.Color.White
        Me.btn_excell.selected = False
        Me.btn_excell.Size = New System.Drawing.Size(95, 42)
        Me.btn_excell.TabIndex = 96
        Me.btn_excell.Text = "Save as"
        Me.btn_excell.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_excell.Textcolor = System.Drawing.Color.White
        Me.btn_excell.TextFont = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        '
        'btn_print
        '
        Me.btn_print.Activecolor = System.Drawing.Color.MidnightBlue
        Me.btn_print.BackColor = System.Drawing.Color.MidnightBlue
        Me.btn_print.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btn_print.BorderRadius = 0
        Me.btn_print.ButtonText = "Cetak"
        Me.btn_print.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btn_print.DisabledColor = System.Drawing.Color.Gray
        Me.btn_print.Iconcolor = System.Drawing.Color.Transparent
        Me.btn_print.Iconimage = CType(resources.GetObject("btn_print.Iconimage"), System.Drawing.Image)
        Me.btn_print.Iconimage_right = Nothing
        Me.btn_print.Iconimage_right_Selected = Nothing
        Me.btn_print.Iconimage_Selected = Nothing
        Me.btn_print.IconMarginLeft = 0
        Me.btn_print.IconMarginRight = 0
        Me.btn_print.IconRightVisible = True
        Me.btn_print.IconRightZoom = 0R
        Me.btn_print.IconVisible = True
        Me.btn_print.IconZoom = 90.0R
        Me.btn_print.IsTab = False
        Me.btn_print.Location = New System.Drawing.Point(792, 125)
        Me.btn_print.Name = "btn_print"
        Me.btn_print.Normalcolor = System.Drawing.Color.MidnightBlue
        Me.btn_print.OnHovercolor = System.Drawing.Color.SlateBlue
        Me.btn_print.OnHoverTextColor = System.Drawing.Color.White
        Me.btn_print.selected = False
        Me.btn_print.Size = New System.Drawing.Size(95, 42)
        Me.btn_print.TabIndex = 95
        Me.btn_print.Text = "Cetak"
        Me.btn_print.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_print.Textcolor = System.Drawing.Color.White
        Me.btn_print.TextFont = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        '
        'PrintPreviewDialog1
        '
        Me.PrintPreviewDialog1.AutoScrollMargin = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog1.AutoScrollMinSize = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog1.ClientSize = New System.Drawing.Size(400, 300)
        Me.PrintPreviewDialog1.Enabled = True
        Me.PrintPreviewDialog1.Icon = CType(resources.GetObject("PrintPreviewDialog1.Icon"), System.Drawing.Icon)
        Me.PrintPreviewDialog1.Name = "PrintPreviewDialog1"
        Me.PrintPreviewDialog1.Visible = False
        '
        'PrintDocument1
        '
        '
        'Chart1
        '
        ChartArea1.Name = "ChartArea1"
        Me.Chart1.ChartAreas.Add(ChartArea1)
        Legend1.Name = "Legend1"
        Me.Chart1.Legends.Add(Legend1)
        Me.Chart1.Location = New System.Drawing.Point(589, 173)
        Me.Chart1.Name = "Chart1"
        Series1.ChartArea = "ChartArea1"
        Series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Point
        Series1.Legend = "Legend1"
        Series1.Name = "Series1"
        Me.Chart1.Series.Add(Series1)
        Me.Chart1.Size = New System.Drawing.Size(399, 304)
        Me.Chart1.TabIndex = 97
        Me.Chart1.Text = "Chart1"
        '
        'lihat_data_pasien
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.MidnightBlue
        Me.ClientSize = New System.Drawing.Size(1000, 500)
        Me.Controls.Add(Me.Chart1)
        Me.Controls.Add(Me.btn_excell)
        Me.Controls.Add(Me.btn_print)
        Me.Controls.Add(Me.dtg_riwayat)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.lbl_kelamin)
        Me.Controls.Add(Me.lbl_tgl)
        Me.Controls.Add(Me.lbl_alamat)
        Me.Controls.Add(Me.lbl_nama)
        Me.Controls.Add(Me.lbl_telp)
        Me.Controls.Add(Me.lbl_id)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.btn_close)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "lihat_data_pasien"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "lihat_data_pasien"
        CType(Me.dtg_riwayat, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Chart1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btn_close As Label
    Friend WithEvents lbl_kelamin As ComboBox
    Friend WithEvents lbl_tgl As DateTimePicker
    Friend WithEvents lbl_alamat As TextBox
    Friend WithEvents lbl_nama As TextBox
    Friend WithEvents lbl_telp As TextBox
    Friend WithEvents lbl_id As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents dtg_riwayat As DataGridView
    Friend WithEvents btn_excell As Bunifu.Framework.UI.BunifuFlatButton
    Friend WithEvents btn_print As Bunifu.Framework.UI.BunifuFlatButton
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents Chart1 As DataVisualization.Charting.Chart
End Class
