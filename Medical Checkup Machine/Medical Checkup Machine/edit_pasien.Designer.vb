<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class edit_pasien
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
        Me.btn_simpan = New System.Windows.Forms.Button()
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
        Me.btn_close = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'btn_simpan
        '
        Me.btn_simpan.Location = New System.Drawing.Point(13, 295)
        Me.btn_simpan.Name = "btn_simpan"
        Me.btn_simpan.Size = New System.Drawing.Size(420, 30)
        Me.btn_simpan.TabIndex = 98
        Me.btn_simpan.Text = "Simpan"
        Me.btn_simpan.UseVisualStyleBackColor = True
        '
        'lbl_kelamin
        '
        Me.lbl_kelamin.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.lbl_kelamin.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.lbl_kelamin.FormattingEnabled = True
        Me.lbl_kelamin.Items.AddRange(New Object() {"Pria", "Wanita"})
        Me.lbl_kelamin.Location = New System.Drawing.Point(117, 125)
        Me.lbl_kelamin.Name = "lbl_kelamin"
        Me.lbl_kelamin.Size = New System.Drawing.Size(315, 21)
        Me.lbl_kelamin.TabIndex = 97
        '
        'lbl_tgl
        '
        Me.lbl_tgl.CustomFormat = "yyyy-MM-dd"
        Me.lbl_tgl.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.lbl_tgl.Location = New System.Drawing.Point(117, 152)
        Me.lbl_tgl.Name = "lbl_tgl"
        Me.lbl_tgl.Size = New System.Drawing.Size(93, 20)
        Me.lbl_tgl.TabIndex = 94
        Me.lbl_tgl.Value = New Date(2022, 9, 12, 0, 0, 0, 0)
        '
        'lbl_alamat
        '
        Me.lbl_alamat.Location = New System.Drawing.Point(117, 178)
        Me.lbl_alamat.Multiline = True
        Me.lbl_alamat.Name = "lbl_alamat"
        Me.lbl_alamat.Size = New System.Drawing.Size(315, 65)
        Me.lbl_alamat.TabIndex = 95
        '
        'lbl_nama
        '
        Me.lbl_nama.Location = New System.Drawing.Point(117, 73)
        Me.lbl_nama.Name = "lbl_nama"
        Me.lbl_nama.Size = New System.Drawing.Size(315, 20)
        Me.lbl_nama.TabIndex = 92
        '
        'lbl_telp
        '
        Me.lbl_telp.Location = New System.Drawing.Point(117, 249)
        Me.lbl_telp.Name = "lbl_telp"
        Me.lbl_telp.Size = New System.Drawing.Size(315, 20)
        Me.lbl_telp.TabIndex = 96
        '
        'lbl_id
        '
        Me.lbl_id.Enabled = False
        Me.lbl_id.Location = New System.Drawing.Point(117, 99)
        Me.lbl_id.Name = "lbl_id"
        Me.lbl_id.Size = New System.Drawing.Size(315, 20)
        Me.lbl_id.TabIndex = 93
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.ForeColor = System.Drawing.Color.White
        Me.Label13.Location = New System.Drawing.Point(12, 181)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(39, 13)
        Me.Label13.TabIndex = 91
        Me.Label13.Text = "Alamat"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.ForeColor = System.Drawing.Color.White
        Me.Label5.Location = New System.Drawing.Point(12, 154)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(72, 13)
        Me.Label5.TabIndex = 90
        Me.Label5.Text = "Tanggal Lahir"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.ForeColor = System.Drawing.Color.White
        Me.Label11.Location = New System.Drawing.Point(12, 76)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(35, 13)
        Me.Label11.TabIndex = 89
        Me.Label11.Text = "Nama"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.ForeColor = System.Drawing.Color.White
        Me.Label4.Location = New System.Drawing.Point(12, 128)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(71, 13)
        Me.Label4.TabIndex = 88
        Me.Label4.Text = "Jenis Kelamin"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(12, 102)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(65, 13)
        Me.Label3.TabIndex = 87
        Me.Label3.Text = "Generate ID"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.ForeColor = System.Drawing.Color.White
        Me.Label9.Location = New System.Drawing.Point(12, 252)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(80, 13)
        Me.Label9.TabIndex = 86
        Me.Label9.Text = "Nomor Telepon"
        '
        'btn_close
        '
        Me.btn_close.AutoSize = True
        Me.btn_close.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_close.ForeColor = System.Drawing.Color.White
        Me.btn_close.Location = New System.Drawing.Point(420, 16)
        Me.btn_close.Name = "btn_close"
        Me.btn_close.Size = New System.Drawing.Size(18, 18)
        Me.btn_close.TabIndex = 84
        Me.btn_close.Text = "X"
        '
        'Label1
        '
        Me.Label1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(0, 27)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(450, 23)
        Me.Label1.TabIndex = 85
        Me.Label1.Text = "EDIT DATA PASIEN"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'edit_pasien
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.MidnightBlue
        Me.ClientSize = New System.Drawing.Size(450, 350)
        Me.Controls.Add(Me.btn_simpan)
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
        Me.Controls.Add(Me.Label1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "edit_pasien"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "edit_pasien"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btn_simpan As Button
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
    Friend WithEvents btn_close As Label
    Friend WithEvents Label1 As Label
End Class
