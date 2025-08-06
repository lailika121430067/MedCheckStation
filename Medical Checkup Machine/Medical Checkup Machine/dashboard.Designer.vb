<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class dashboard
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
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.lbl_title = New System.Windows.Forms.Label()
        Me.Timer_dt = New System.Windows.Forms.Timer(Me.components)
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.lbl_dt = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PictureBox7 = New System.Windows.Forms.PictureBox()
        Me.PictureBox8 = New System.Windows.Forms.PictureBox()
        Me.PictureBox10 = New System.Windows.Forms.PictureBox()
        Me.PictureBox9 = New System.Windows.Forms.PictureBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.btn_periksa = New System.Windows.Forms.PictureBox()
        Me.btn_pasien = New System.Windows.Forms.PictureBox()
        Me.logout = New System.Windows.Forms.PictureBox()
        Me.PictureBox5 = New System.Windows.Forms.PictureBox()
        Me.PictureBox4 = New System.Windows.Forms.PictureBox()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.list_focus = New System.Windows.Forms.PictureBox()
        Me.btn_min = New System.Windows.Forms.Label()
        Me.btn_close = New System.Windows.Forms.Label()
        Me.DoubleBitmapControl1 = New BunifuAnimatorNS.DoubleBitmapControl()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.PictureBox13 = New System.Windows.Forms.PictureBox()
        Me.setting = New System.Windows.Forms.PictureBox()
        Me.Pemeriksaan1 = New Medical_Checkup_Machine.pemeriksaan()
        Me.Pasien1 = New Medical_Checkup_Machine.pasien()
        Me.Panel2.SuspendLayout()
        CType(Me.PictureBox7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox10, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox9, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.btn_periksa, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btn_pasien, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.logout, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.list_focus, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox13, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.setting, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lbl_title
        '
        Me.lbl_title.Font = New System.Drawing.Font("Arial Rounded MT Bold", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_title.Location = New System.Drawing.Point(788, 54)
        Me.lbl_title.Name = "lbl_title"
        Me.lbl_title.Size = New System.Drawing.Size(543, 50)
        Me.lbl_title.TabIndex = 27
        Me.lbl_title.Text = "DASHBOARD"
        Me.lbl_title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Timer_dt
        '
        Me.Timer_dt.Interval = 1000
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.Silver
        Me.Panel2.Controls.Add(Me.Label6)
        Me.Panel2.Controls.Add(Me.Label4)
        Me.Panel2.Controls.Add(Me.lbl_dt)
        Me.Panel2.Controls.Add(Me.Label5)
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Controls.Add(Me.Label1)
        Me.Panel2.Controls.Add(Me.PictureBox7)
        Me.Panel2.Controls.Add(Me.PictureBox8)
        Me.Panel2.Controls.Add(Me.PictureBox10)
        Me.Panel2.Controls.Add(Me.PictureBox9)
        Me.Panel2.Location = New System.Drawing.Point(151, 6)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(544, 150)
        Me.Panel2.TabIndex = 24
        '
        'Label6
        '
        Me.Label6.Font = New System.Drawing.Font("Arial Rounded MT Bold", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.DarkBlue
        Me.Label6.Location = New System.Drawing.Point(320, 17)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(163, 35)
        Me.Label6.TabIndex = 12
        Me.Label6.Text = "MACHINE"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.DarkBlue
        Me.Label4.Location = New System.Drawing.Point(20, 86)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(35, 17)
        Me.Label4.TabIndex = 11
        Me.Label4.Text = "dan"
        '
        'lbl_dt
        '
        Me.lbl_dt.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_dt.Location = New System.Drawing.Point(31, 113)
        Me.lbl_dt.Name = "lbl_dt"
        Me.lbl_dt.Size = New System.Drawing.Size(377, 23)
        Me.lbl_dt.TabIndex = 9
        Me.lbl_dt.Text = "dd-mm-yyyy"
        Me.lbl_dt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label5
        '
        Me.Label5.Font = New System.Drawing.Font("Arial Rounded MT Bold", 22.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.DarkBlue
        Me.Label5.Location = New System.Drawing.Point(61, 83)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(419, 41)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "Klasifikasi Status Gizi"
        '
        'Label2
        '
        Me.Label2.Font = New System.Drawing.Font("Arial Rounded MT Bold", 22.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(17, 48)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(572, 41)
        Me.Label2.TabIndex = 9
        Me.Label2.Text = "Mesin Pengukuran Tanda Vital"
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Arial Rounded MT Bold", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(17, 17)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(321, 35)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "MEDICAL CHECK-UP "
        '
        'PictureBox7
        '
        Me.PictureBox7.Image = Global.Medical_Checkup_Machine.My.Resources.Resources.rt
        Me.PictureBox7.Location = New System.Drawing.Point(519, 0)
        Me.PictureBox7.Name = "PictureBox7"
        Me.PictureBox7.Size = New System.Drawing.Size(25, 25)
        Me.PictureBox7.TabIndex = 7
        Me.PictureBox7.TabStop = False
        '
        'PictureBox8
        '
        Me.PictureBox8.Image = Global.Medical_Checkup_Machine.My.Resources.Resources.lt
        Me.PictureBox8.Location = New System.Drawing.Point(0, 0)
        Me.PictureBox8.Name = "PictureBox8"
        Me.PictureBox8.Size = New System.Drawing.Size(25, 25)
        Me.PictureBox8.TabIndex = 7
        Me.PictureBox8.TabStop = False
        '
        'PictureBox10
        '
        Me.PictureBox10.Image = Global.Medical_Checkup_Machine.My.Resources.Resources.rb
        Me.PictureBox10.Location = New System.Drawing.Point(519, 125)
        Me.PictureBox10.Name = "PictureBox10"
        Me.PictureBox10.Size = New System.Drawing.Size(25, 25)
        Me.PictureBox10.TabIndex = 7
        Me.PictureBox10.TabStop = False
        '
        'PictureBox9
        '
        Me.PictureBox9.Image = Global.Medical_Checkup_Machine.My.Resources.Resources.lb
        Me.PictureBox9.Location = New System.Drawing.Point(0, 125)
        Me.PictureBox9.Name = "PictureBox9"
        Me.PictureBox9.Size = New System.Drawing.Size(25, 25)
        Me.PictureBox9.TabIndex = 7
        Me.PictureBox9.TabStop = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.MidnightBlue
        Me.Panel1.Controls.Add(Me.Label9)
        Me.Panel1.Controls.Add(Me.Label8)
        Me.Panel1.Controls.Add(Me.Label7)
        Me.Panel1.Controls.Add(Me.btn_periksa)
        Me.Panel1.Controls.Add(Me.btn_pasien)
        Me.Panel1.Controls.Add(Me.logout)
        Me.Panel1.Controls.Add(Me.PictureBox5)
        Me.Panel1.Controls.Add(Me.PictureBox4)
        Me.Panel1.Controls.Add(Me.PictureBox3)
        Me.Panel1.Controls.Add(Me.PictureBox2)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Controls.Add(Me.list_focus)
        Me.Panel1.Location = New System.Drawing.Point(11, 6)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(120, 758)
        Me.Panel1.TabIndex = 23
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label9.Location = New System.Drawing.Point(35, 718)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(45, 15)
        Me.Label9.TabIndex = 32
        Me.Label9.Text = "Logout"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label8.Location = New System.Drawing.Point(20, 351)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(80, 15)
        Me.Label8.TabIndex = 31
        Me.Label8.Text = "Pemeriksaan"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label7.Location = New System.Drawing.Point(27, 238)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(73, 15)
        Me.Label7.TabIndex = 30
        Me.Label7.Text = "Data pasien"
        '
        'btn_periksa
        '
        Me.btn_periksa.Image = Global.Medical_Checkup_Machine.My.Resources.Resources.periksa
        Me.btn_periksa.Location = New System.Drawing.Point(40, 291)
        Me.btn_periksa.Name = "btn_periksa"
        Me.btn_periksa.Size = New System.Drawing.Size(40, 40)
        Me.btn_periksa.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btn_periksa.TabIndex = 7
        Me.btn_periksa.TabStop = False
        '
        'btn_pasien
        '
        Me.btn_pasien.BackColor = System.Drawing.Color.White
        Me.btn_pasien.Image = Global.Medical_Checkup_Machine.My.Resources.Resources.pasien_choose
        Me.btn_pasien.Location = New System.Drawing.Point(40, 175)
        Me.btn_pasien.Name = "btn_pasien"
        Me.btn_pasien.Size = New System.Drawing.Size(40, 40)
        Me.btn_pasien.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.btn_pasien.TabIndex = 7
        Me.btn_pasien.TabStop = False
        '
        'logout
        '
        Me.logout.Image = Global.Medical_Checkup_Machine.My.Resources.Resources.icons8_exit_52px_1
        Me.logout.Location = New System.Drawing.Point(40, 675)
        Me.logout.Name = "logout"
        Me.logout.Size = New System.Drawing.Size(40, 40)
        Me.logout.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.logout.TabIndex = 7
        Me.logout.TabStop = False
        '
        'PictureBox5
        '
        Me.PictureBox5.Image = Global.Medical_Checkup_Machine.My.Resources.Resources.logo
        Me.PictureBox5.Location = New System.Drawing.Point(10, 20)
        Me.PictureBox5.Name = "PictureBox5"
        Me.PictureBox5.Size = New System.Drawing.Size(100, 100)
        Me.PictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox5.TabIndex = 7
        Me.PictureBox5.TabStop = False
        '
        'PictureBox4
        '
        Me.PictureBox4.Image = Global.Medical_Checkup_Machine.My.Resources.Resources.rb
        Me.PictureBox4.Location = New System.Drawing.Point(95, 733)
        Me.PictureBox4.Name = "PictureBox4"
        Me.PictureBox4.Size = New System.Drawing.Size(25, 25)
        Me.PictureBox4.TabIndex = 7
        Me.PictureBox4.TabStop = False
        '
        'PictureBox3
        '
        Me.PictureBox3.Image = Global.Medical_Checkup_Machine.My.Resources.Resources.lb
        Me.PictureBox3.Location = New System.Drawing.Point(0, 733)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(25, 25)
        Me.PictureBox3.TabIndex = 7
        Me.PictureBox3.TabStop = False
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = Global.Medical_Checkup_Machine.My.Resources.Resources.lt
        Me.PictureBox2.Location = New System.Drawing.Point(0, 0)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(25, 25)
        Me.PictureBox2.TabIndex = 7
        Me.PictureBox2.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.Medical_Checkup_Machine.My.Resources.Resources.rt
        Me.PictureBox1.Location = New System.Drawing.Point(95, 0)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(25, 25)
        Me.PictureBox1.TabIndex = 7
        Me.PictureBox1.TabStop = False
        '
        'list_focus
        '
        Me.list_focus.Image = Global.Medical_Checkup_Machine.My.Resources.Resources.bg_choose2
        Me.list_focus.Location = New System.Drawing.Point(20, 155)
        Me.list_focus.Name = "list_focus"
        Me.list_focus.Size = New System.Drawing.Size(100, 80)
        Me.list_focus.TabIndex = 7
        Me.list_focus.TabStop = False
        '
        'btn_min
        '
        Me.btn_min.AutoSize = True
        Me.btn_min.Font = New System.Drawing.Font("Arial Unicode MS", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_min.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btn_min.Location = New System.Drawing.Point(1312, 4)
        Me.btn_min.Name = "btn_min"
        Me.btn_min.Size = New System.Drawing.Size(19, 26)
        Me.btn_min.TabIndex = 22
        Me.btn_min.Text = "-"
        '
        'btn_close
        '
        Me.btn_close.AutoSize = True
        Me.btn_close.Font = New System.Drawing.Font("Arial Unicode MS", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_close.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btn_close.Location = New System.Drawing.Point(1337, 10)
        Me.btn_close.Name = "btn_close"
        Me.btn_close.Size = New System.Drawing.Size(18, 18)
        Me.btn_close.TabIndex = 21
        Me.btn_close.Text = "X"
        '
        'DoubleBitmapControl1
        '
        Me.DoubleBitmapControl1.Location = New System.Drawing.Point(209, 69)
        Me.DoubleBitmapControl1.Name = "DoubleBitmapControl1"
        Me.DoubleBitmapControl1.Size = New System.Drawing.Size(75, 23)
        Me.DoubleBitmapControl1.TabIndex = 20
        Me.DoubleBitmapControl1.Text = "DoubleBitmapControl1"
        Me.DoubleBitmapControl1.Visible = False
        '
        'Label3
        '
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(941, 89)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(232, 23)
        Me.Label3.TabIndex = 12
        Me.Label3.Text = "Halaman Data Pasien dan Pemeriksaan"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'PictureBox13
        '
        Me.PictureBox13.Image = Global.Medical_Checkup_Machine.My.Resources.Resources.ALERT
        Me.PictureBox13.Location = New System.Drawing.Point(701, 43)
        Me.PictureBox13.Name = "PictureBox13"
        Me.PictureBox13.Size = New System.Drawing.Size(25, 25)
        Me.PictureBox13.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox13.TabIndex = 25
        Me.PictureBox13.TabStop = False
        '
        'setting
        '
        Me.setting.Image = Global.Medical_Checkup_Machine.My.Resources.Resources.SETTING
        Me.setting.Location = New System.Drawing.Point(701, 12)
        Me.setting.Name = "setting"
        Me.setting.Size = New System.Drawing.Size(25, 25)
        Me.setting.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.setting.TabIndex = 26
        Me.setting.TabStop = False
        '
        'Pemeriksaan1
        '
        Me.Pemeriksaan1.BackColor = System.Drawing.Color.White
        Me.Pemeriksaan1.Location = New System.Drawing.Point(150, 160)
        Me.Pemeriksaan1.Name = "Pemeriksaan1"
        Me.Pemeriksaan1.Size = New System.Drawing.Size(1200, 603)
        Me.Pemeriksaan1.TabIndex = 29
        '
        'Pasien1
        '
        Me.Pasien1.BackColor = System.Drawing.Color.White
        Me.Pasien1.Location = New System.Drawing.Point(150, 160)
        Me.Pasien1.Name = "Pasien1"
        Me.Pasien1.Size = New System.Drawing.Size(1200, 603)
        Me.Pasien1.TabIndex = 28
        '
        'dashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1366, 768)
        Me.Controls.Add(Me.Pemeriksaan1)
        Me.Controls.Add(Me.Pasien1)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.lbl_title)
        Me.Controls.Add(Me.PictureBox13)
        Me.Controls.Add(Me.setting)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.btn_min)
        Me.Controls.Add(Me.btn_close)
        Me.Controls.Add(Me.DoubleBitmapControl1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "dashboard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "dashboard"
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.PictureBox7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox10, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox9, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.btn_periksa, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btn_pasien, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.logout, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.list_focus, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox13, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.setting, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ToolTip1 As ToolTip
    Friend WithEvents lbl_title As Label
    Friend WithEvents PictureBox13 As PictureBox
    Friend WithEvents setting As PictureBox
    Friend WithEvents Timer_dt As Timer
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label4 As Label
    Friend WithEvents lbl_dt As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox7 As PictureBox
    Friend WithEvents PictureBox8 As PictureBox
    Friend WithEvents PictureBox10 As PictureBox
    Friend WithEvents PictureBox9 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents list_focus As PictureBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btn_pasien As PictureBox
    Friend WithEvents logout As PictureBox
    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents btn_min As Label
    Friend WithEvents btn_close As Label
    Friend WithEvents DoubleBitmapControl1 As BunifuAnimatorNS.DoubleBitmapControl
    Friend WithEvents Label3 As Label
    Friend WithEvents btn_periksa As PictureBox
    Friend WithEvents Pasien1 As pasien
    Friend WithEvents Pemeriksaan1 As pemeriksaan
    Friend WithEvents Label6 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label9 As Label
End Class
