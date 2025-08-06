<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class pasien
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(pasien))
        Me.dtg_pasien = New System.Windows.Forms.DataGridView()
        Me.lbl_title = New System.Windows.Forms.Label()
        Me.all = New System.Windows.Forms.Label()
        Me.lbl_halaman = New System.Windows.Forms.Label()
        Me.sebelumnya = New System.Windows.Forms.Label()
        Me.selanjutnya = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.search = New Bunifu.Framework.UI.BunifuTextbox()
        Me.btn_print = New Bunifu.Framework.UI.BunifuFlatButton()
        Me.download = New Bunifu.Framework.UI.BunifuFlatButton()
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument()
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.btn_excell = New Bunifu.Framework.UI.BunifuFlatButton()
        Me.Label1 = New System.Windows.Forms.Label()
        CType(Me.dtg_pasien, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dtg_pasien
        '
        Me.dtg_pasien.AllowUserToAddRows = False
        Me.dtg_pasien.AllowUserToResizeRows = False
        Me.dtg_pasien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dtg_pasien.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dtg_pasien.Location = New System.Drawing.Point(16, 62)
        Me.dtg_pasien.Name = "dtg_pasien"
        Me.dtg_pasien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dtg_pasien.Size = New System.Drawing.Size(1168, 525)
        Me.dtg_pasien.TabIndex = 3
        '
        'lbl_title
        '
        Me.lbl_title.BackColor = System.Drawing.Color.Transparent
        Me.lbl_title.Font = New System.Drawing.Font("Arial Rounded MT Bold", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_title.Location = New System.Drawing.Point(12, -1)
        Me.lbl_title.Name = "lbl_title"
        Me.lbl_title.Size = New System.Drawing.Size(144, 50)
        Me.lbl_title.TabIndex = 28
        Me.lbl_title.Text = "Data Pasien"
        Me.lbl_title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'all
        '
        Me.all.AutoSize = True
        Me.all.Location = New System.Drawing.Point(454, 36)
        Me.all.Name = "all"
        Me.all.Size = New System.Drawing.Size(40, 13)
        Me.all.TabIndex = 34
        Me.all.Text = "Semua"
        '
        'lbl_halaman
        '
        Me.lbl_halaman.Location = New System.Drawing.Point(403, 36)
        Me.lbl_halaman.Name = "lbl_halaman"
        Me.lbl_halaman.Size = New System.Drawing.Size(25, 13)
        Me.lbl_halaman.TabIndex = 30
        Me.lbl_halaman.Text = "1"
        '
        'sebelumnya
        '
        Me.sebelumnya.AutoSize = True
        Me.sebelumnya.ForeColor = System.Drawing.Color.Navy
        Me.sebelumnya.Location = New System.Drawing.Point(331, 36)
        Me.sebelumnya.Name = "sebelumnya"
        Me.sebelumnya.Size = New System.Drawing.Size(19, 13)
        Me.sebelumnya.TabIndex = 31
        Me.sebelumnya.Text = "<<"
        '
        'selanjutnya
        '
        Me.selanjutnya.AutoSize = True
        Me.selanjutnya.ForeColor = System.Drawing.Color.Navy
        Me.selanjutnya.Location = New System.Drawing.Point(429, 36)
        Me.selanjutnya.Name = "selanjutnya"
        Me.selanjutnya.Size = New System.Drawing.Size(19, 13)
        Me.selanjutnya.TabIndex = 32
        Me.selanjutnya.Text = ">>"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(355, 36)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(49, 13)
        Me.Label2.TabIndex = 33
        Me.Label2.Text = "Halaman"
        '
        'Timer1
        '
        Me.Timer1.Interval = 1000
        '
        'search
        '
        Me.search.BackColor = System.Drawing.Color.White
        Me.search.BackgroundImage = CType(resources.GetObject("search.BackgroundImage"), System.Drawing.Image)
        Me.search.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.search.ForeColor = System.Drawing.Color.MidnightBlue
        Me.search.Icon = CType(resources.GetObject("search.Icon"), System.Drawing.Image)
        Me.search.Location = New System.Drawing.Point(934, 14)
        Me.search.Name = "search"
        Me.search.Size = New System.Drawing.Size(250, 42)
        Me.search.TabIndex = 36
        Me.search.text = ""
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
        Me.btn_print.Location = New System.Drawing.Point(526, 14)
        Me.btn_print.Name = "btn_print"
        Me.btn_print.Normalcolor = System.Drawing.Color.MidnightBlue
        Me.btn_print.OnHovercolor = System.Drawing.Color.SlateBlue
        Me.btn_print.OnHoverTextColor = System.Drawing.Color.White
        Me.btn_print.selected = False
        Me.btn_print.Size = New System.Drawing.Size(95, 42)
        Me.btn_print.TabIndex = 35
        Me.btn_print.Text = "Cetak"
        Me.btn_print.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_print.Textcolor = System.Drawing.Color.White
        Me.btn_print.TextFont = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        '
        'download
        '
        Me.download.Activecolor = System.Drawing.Color.MidnightBlue
        Me.download.BackColor = System.Drawing.Color.MidnightBlue
        Me.download.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.download.BorderRadius = 0
        Me.download.ButtonText = "Tambah Pasien"
        Me.download.Cursor = System.Windows.Forms.Cursors.Hand
        Me.download.DisabledColor = System.Drawing.Color.Gray
        Me.download.Iconcolor = System.Drawing.Color.Transparent
        Me.download.Iconimage = CType(resources.GetObject("download.Iconimage"), System.Drawing.Image)
        Me.download.Iconimage_right = Nothing
        Me.download.Iconimage_right_Selected = Nothing
        Me.download.Iconimage_Selected = Nothing
        Me.download.IconMarginLeft = 0
        Me.download.IconMarginRight = 0
        Me.download.IconRightVisible = True
        Me.download.IconRightZoom = 0R
        Me.download.IconVisible = True
        Me.download.IconZoom = 90.0R
        Me.download.IsTab = False
        Me.download.Location = New System.Drawing.Point(728, 14)
        Me.download.Name = "download"
        Me.download.Normalcolor = System.Drawing.Color.MidnightBlue
        Me.download.OnHovercolor = System.Drawing.Color.SlateBlue
        Me.download.OnHoverTextColor = System.Drawing.Color.White
        Me.download.selected = False
        Me.download.Size = New System.Drawing.Size(200, 42)
        Me.download.TabIndex = 29
        Me.download.Text = "Tambah Pasien"
        Me.download.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.download.Textcolor = System.Drawing.Color.White
        Me.download.TextFont = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        '
        'PrintDocument1
        '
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
        Me.btn_excell.Location = New System.Drawing.Point(627, 14)
        Me.btn_excell.Name = "btn_excell"
        Me.btn_excell.Normalcolor = System.Drawing.Color.MidnightBlue
        Me.btn_excell.OnHovercolor = System.Drawing.Color.SlateBlue
        Me.btn_excell.OnHoverTextColor = System.Drawing.Color.White
        Me.btn_excell.selected = False
        Me.btn_excell.Size = New System.Drawing.Size(95, 42)
        Me.btn_excell.TabIndex = 37
        Me.btn_excell.Text = "Save as"
        Me.btn_excell.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_excell.Textcolor = System.Drawing.Color.White
        Me.btn_excell.TextFont = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.ForeColor = System.Drawing.Color.DarkRed
        Me.Label1.Location = New System.Drawing.Point(13, 46)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(338, 13)
        Me.Label1.TabIndex = 39
        Me.Label1.Text = "* Ketuk dua kali pada data pasien untuk melihat riwayat pemeriksaan. "
        '
        'pasien
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btn_excell)
        Me.Controls.Add(Me.search)
        Me.Controls.Add(Me.btn_print)
        Me.Controls.Add(Me.all)
        Me.Controls.Add(Me.lbl_halaman)
        Me.Controls.Add(Me.sebelumnya)
        Me.Controls.Add(Me.selanjutnya)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.download)
        Me.Controls.Add(Me.dtg_pasien)
        Me.Controls.Add(Me.lbl_title)
        Me.Name = "pasien"
        Me.Size = New System.Drawing.Size(1200, 603)
        CType(Me.dtg_pasien, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dtg_pasien As DataGridView
    Friend WithEvents lbl_title As Label
    Friend WithEvents download As Bunifu.Framework.UI.BunifuFlatButton
    Friend WithEvents all As Label
    Friend WithEvents lbl_halaman As Label
    Friend WithEvents sebelumnya As Label
    Friend WithEvents selanjutnya As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btn_print As Bunifu.Framework.UI.BunifuFlatButton
    Friend WithEvents search As Bunifu.Framework.UI.BunifuTextbox
    Friend WithEvents Timer1 As Timer
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents btn_excell As Bunifu.Framework.UI.BunifuFlatButton
    Friend WithEvents Label1 As Label
End Class
