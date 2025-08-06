<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class admin_page
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(admin_page))
        Me.btn_close = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.btn_simpan = New System.Windows.Forms.Button()
        Me.lbl_user = New System.Windows.Forms.TextBox()
        Me.lbl_pass = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.dtg_operator = New System.Windows.Forms.DataGridView()
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.btn_excell = New Bunifu.Framework.UI.BunifuFlatButton()
        Me.btn_print = New Bunifu.Framework.UI.BunifuFlatButton()
        Me.search = New Bunifu.Framework.UI.BunifuTextbox()
        Me.btn_logout = New System.Windows.Forms.Button()
        Me.TabControl2 = New System.Windows.Forms.TabControl()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.btn_edit = New System.Windows.Forms.Button()
        Me.lbl_user_edit = New System.Windows.Forms.TextBox()
        Me.lbl_pass_edit = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.TabControl1.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        CType(Me.dtg_operator, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabControl2.SuspendLayout()
        Me.TabPage2.SuspendLayout()
        Me.SuspendLayout()
        '
        'btn_close
        '
        Me.btn_close.AutoSize = True
        Me.btn_close.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_close.ForeColor = System.Drawing.Color.White
        Me.btn_close.Location = New System.Drawing.Point(690, 9)
        Me.btn_close.Name = "btn_close"
        Me.btn_close.Size = New System.Drawing.Size(18, 18)
        Me.btn_close.TabIndex = 53
        Me.btn_close.Text = "X"
        '
        'Label1
        '
        Me.Label1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(2, 27)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(718, 23)
        Me.Label1.TabIndex = 94
        Me.Label1.Text = "INFORMASI DATA OPERATOR"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Location = New System.Drawing.Point(12, 69)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(341, 149)
        Me.TabControl1.TabIndex = 95
        '
        'TabPage1
        '
        Me.TabPage1.BackColor = System.Drawing.Color.Transparent
        Me.TabPage1.Controls.Add(Me.btn_simpan)
        Me.TabPage1.Controls.Add(Me.lbl_user)
        Me.TabPage1.Controls.Add(Me.lbl_pass)
        Me.TabPage1.Controls.Add(Me.Label11)
        Me.TabPage1.Controls.Add(Me.Label3)
        Me.TabPage1.Location = New System.Drawing.Point(4, 22)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(333, 123)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Tambah Operator"
        '
        'btn_simpan
        '
        Me.btn_simpan.Location = New System.Drawing.Point(238, 83)
        Me.btn_simpan.Name = "btn_simpan"
        Me.btn_simpan.Size = New System.Drawing.Size(75, 23)
        Me.btn_simpan.TabIndex = 74
        Me.btn_simpan.Text = "Simpan"
        Me.btn_simpan.UseVisualStyleBackColor = True
        '
        'lbl_user
        '
        Me.lbl_user.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.lbl_user.Location = New System.Drawing.Point(85, 19)
        Me.lbl_user.Name = "lbl_user"
        Me.lbl_user.Size = New System.Drawing.Size(228, 20)
        Me.lbl_user.TabIndex = 72
        '
        'lbl_pass
        '
        Me.lbl_pass.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.lbl_pass.Location = New System.Drawing.Point(85, 49)
        Me.lbl_pass.Name = "lbl_pass"
        Me.lbl_pass.Size = New System.Drawing.Size(228, 20)
        Me.lbl_pass.TabIndex = 73
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label11.Location = New System.Drawing.Point(6, 22)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(55, 13)
        Me.Label11.TabIndex = 71
        Me.Label11.Text = "Username"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label3.Location = New System.Drawing.Point(6, 52)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(53, 13)
        Me.Label3.TabIndex = 70
        Me.Label3.Text = "Password"
        '
        'dtg_operator
        '
        Me.dtg_operator.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dtg_operator.Location = New System.Drawing.Point(12, 272)
        Me.dtg_operator.Name = "dtg_operator"
        Me.dtg_operator.Size = New System.Drawing.Size(696, 181)
        Me.dtg_operator.TabIndex = 96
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
        'Timer1
        '
        Me.Timer1.Interval = 1000
        '
        'btn_excell
        '
        Me.btn_excell.Activecolor = System.Drawing.Color.MidnightBlue
        Me.btn_excell.BackColor = System.Drawing.Color.MidnightBlue
        Me.btn_excell.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btn_excell.BorderRadius = 0
        Me.btn_excell.ButtonText = "Excell"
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
        Me.btn_excell.Location = New System.Drawing.Point(433, 224)
        Me.btn_excell.Name = "btn_excell"
        Me.btn_excell.Normalcolor = System.Drawing.Color.MidnightBlue
        Me.btn_excell.OnHovercolor = System.Drawing.Color.SlateBlue
        Me.btn_excell.OnHoverTextColor = System.Drawing.Color.White
        Me.btn_excell.selected = False
        Me.btn_excell.Size = New System.Drawing.Size(95, 42)
        Me.btn_excell.TabIndex = 98
        Me.btn_excell.Text = "Excell"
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
        Me.btn_print.Location = New System.Drawing.Point(331, 224)
        Me.btn_print.Name = "btn_print"
        Me.btn_print.Normalcolor = System.Drawing.Color.MidnightBlue
        Me.btn_print.OnHovercolor = System.Drawing.Color.SlateBlue
        Me.btn_print.OnHoverTextColor = System.Drawing.Color.White
        Me.btn_print.selected = False
        Me.btn_print.Size = New System.Drawing.Size(95, 42)
        Me.btn_print.TabIndex = 97
        Me.btn_print.Text = "Cetak"
        Me.btn_print.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btn_print.Textcolor = System.Drawing.Color.White
        Me.btn_print.TextFont = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        '
        'search
        '
        Me.search.BackColor = System.Drawing.Color.White
        Me.search.BackgroundImage = CType(resources.GetObject("search.BackgroundImage"), System.Drawing.Image)
        Me.search.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.search.ForeColor = System.Drawing.Color.MidnightBlue
        Me.search.Icon = CType(resources.GetObject("search.Icon"), System.Drawing.Image)
        Me.search.Location = New System.Drawing.Point(534, 224)
        Me.search.Name = "search"
        Me.search.Size = New System.Drawing.Size(174, 42)
        Me.search.TabIndex = 99
        Me.search.text = ""
        '
        'btn_logout
        '
        Me.btn_logout.Location = New System.Drawing.Point(12, 459)
        Me.btn_logout.Name = "btn_logout"
        Me.btn_logout.Size = New System.Drawing.Size(696, 30)
        Me.btn_logout.TabIndex = 100
        Me.btn_logout.Text = "Logout"
        Me.btn_logout.UseVisualStyleBackColor = True
        '
        'TabControl2
        '
        Me.TabControl2.Controls.Add(Me.TabPage2)
        Me.TabControl2.Location = New System.Drawing.Point(359, 69)
        Me.TabControl2.Name = "TabControl2"
        Me.TabControl2.SelectedIndex = 0
        Me.TabControl2.Size = New System.Drawing.Size(349, 149)
        Me.TabControl2.TabIndex = 101
        '
        'TabPage2
        '
        Me.TabPage2.BackColor = System.Drawing.Color.Transparent
        Me.TabPage2.Controls.Add(Me.btn_edit)
        Me.TabPage2.Controls.Add(Me.lbl_user_edit)
        Me.TabPage2.Controls.Add(Me.lbl_pass_edit)
        Me.TabPage2.Controls.Add(Me.Label2)
        Me.TabPage2.Controls.Add(Me.Label4)
        Me.TabPage2.Location = New System.Drawing.Point(4, 22)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(341, 123)
        Me.TabPage2.TabIndex = 0
        Me.TabPage2.Text = "Edit Operator"
        '
        'btn_edit
        '
        Me.btn_edit.Enabled = False
        Me.btn_edit.Location = New System.Drawing.Point(249, 82)
        Me.btn_edit.Name = "btn_edit"
        Me.btn_edit.Size = New System.Drawing.Size(75, 23)
        Me.btn_edit.TabIndex = 79
        Me.btn_edit.Text = "Edit"
        Me.btn_edit.UseVisualStyleBackColor = True
        '
        'lbl_user_edit
        '
        Me.lbl_user_edit.Enabled = False
        Me.lbl_user_edit.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.lbl_user_edit.Location = New System.Drawing.Point(96, 18)
        Me.lbl_user_edit.Name = "lbl_user_edit"
        Me.lbl_user_edit.Size = New System.Drawing.Size(228, 20)
        Me.lbl_user_edit.TabIndex = 77
        '
        'lbl_pass_edit
        '
        Me.lbl_pass_edit.Enabled = False
        Me.lbl_pass_edit.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.lbl_pass_edit.Location = New System.Drawing.Point(96, 48)
        Me.lbl_pass_edit.Name = "lbl_pass_edit"
        Me.lbl_pass_edit.Size = New System.Drawing.Size(228, 20)
        Me.lbl_pass_edit.TabIndex = 78
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label2.Location = New System.Drawing.Point(17, 21)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(55, 13)
        Me.Label2.TabIndex = 76
        Me.Label2.Text = "Username"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label4.Location = New System.Drawing.Point(17, 51)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(53, 13)
        Me.Label4.TabIndex = 75
        Me.Label4.Text = "Password"
        '
        'admin_page
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.MidnightBlue
        Me.ClientSize = New System.Drawing.Size(720, 507)
        Me.Controls.Add(Me.TabControl2)
        Me.Controls.Add(Me.btn_logout)
        Me.Controls.Add(Me.search)
        Me.Controls.Add(Me.btn_excell)
        Me.Controls.Add(Me.btn_print)
        Me.Controls.Add(Me.dtg_operator)
        Me.Controls.Add(Me.TabControl1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btn_close)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "admin_page"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "admin_page"
        Me.TabControl1.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage1.PerformLayout()
        CType(Me.dtg_operator, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabControl2.ResumeLayout(False)
        Me.TabPage2.ResumeLayout(False)
        Me.TabPage2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btn_close As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents dtg_operator As DataGridView
    Friend WithEvents PrintPreviewDialog1 As PrintPreviewDialog
    Friend WithEvents PrintDocument1 As Printing.PrintDocument
    Friend WithEvents Timer1 As Timer
    Friend WithEvents btn_excell As Bunifu.Framework.UI.BunifuFlatButton
    Friend WithEvents btn_print As Bunifu.Framework.UI.BunifuFlatButton
    Friend WithEvents search As Bunifu.Framework.UI.BunifuTextbox
    Friend WithEvents btn_logout As Button
    Friend WithEvents TabControl2 As TabControl
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents lbl_user As TextBox
    Friend WithEvents lbl_pass As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents btn_simpan As Button
    Friend WithEvents btn_edit As Button
    Friend WithEvents lbl_user_edit As TextBox
    Friend WithEvents lbl_pass_edit As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label4 As Label
End Class
