<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class pemeriksaan
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(pemeriksaan))
        Me.lbl_title = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btn_connect = New System.Windows.Forms.Button()
        Me.cmb_com = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.search = New Bunifu.Framework.UI.BunifuTextbox()
        Me.dtg_pasien = New System.Windows.Forms.DataGridView()
        Me.SerialPort1 = New System.IO.Ports.SerialPort(Me.components)
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Label5 = New System.Windows.Forms.Label()
        Me.lbl_kelamin = New System.Windows.Forms.ComboBox()
        Me.lbl_tgl = New System.Windows.Forms.DateTimePicker()
        Me.lbl_alamat = New System.Windows.Forms.TextBox()
        Me.lbl_nama = New System.Windows.Forms.TextBox()
        Me.lbl_telp = New System.Windows.Forms.TextBox()
        Me.lbl_id = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.lbl_hr = New System.Windows.Forms.Label()
        Me.lbl_suhu = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.lbl_tekanan = New System.Windows.Forms.Label()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.btn_periksa_1 = New System.Windows.Forms.Button()
        Me.btn_simpan = New System.Windows.Forms.Button()
        Me.btn_selanjutnya = New System.Windows.Forms.Button()
        Me.btn_periksa_2 = New System.Windows.Forms.Button()
        Me.btn_simpan_2 = New System.Windows.Forms.Button()
        Me.btn_selesai = New System.Windows.Forms.Button()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.lbl_berat = New System.Windows.Forms.Label()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.lbl_tinggi = New System.Windows.Forms.Label()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.Label27 = New System.Windows.Forms.Label()
        Me.btn_restart = New System.Windows.Forms.Button()
        Me.lbl_saturasi = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.simpan_tekanan = New System.Windows.Forms.Button()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtg_pasien, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lbl_title
        '
        Me.lbl_title.Font = New System.Drawing.Font("Arial Rounded MT Bold", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_title.Location = New System.Drawing.Point(12, 14)
        Me.lbl_title.Name = "lbl_title"
        Me.lbl_title.Size = New System.Drawing.Size(249, 62)
        Me.lbl_title.TabIndex = 29
        Me.lbl_title.Text = "Halaman Pemeriksaan"
        Me.lbl_title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Arial Rounded MT Bold", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(236, 23)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(237, 50)
        Me.Label1.TabIndex = 30
        Me.Label1.Text = ". . . . . .  ikuti instruksi yang diberikan."
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(437, 23)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(69, 60)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 31
        Me.PictureBox1.TabStop = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(13, 89)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(225, 13)
        Me.Label2.TabIndex = 32
        Me.Label2.Text = "1. Hubungkan alat ke laptop dan klik Restart ."
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(13, 116)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(186, 13)
        Me.Label3.TabIndex = 32
        Me.Label3.Text = "2. Pilih COM yang sesuai dengan alat:"
        '
        'btn_connect
        '
        Me.btn_connect.Location = New System.Drawing.Point(332, 107)
        Me.btn_connect.Name = "btn_connect"
        Me.btn_connect.Size = New System.Drawing.Size(75, 23)
        Me.btn_connect.TabIndex = 34
        Me.btn_connect.Text = "Connect"
        Me.btn_connect.UseVisualStyleBackColor = True
        '
        'cmb_com
        '
        Me.cmb_com.FormattingEnabled = True
        Me.cmb_com.Location = New System.Drawing.Point(205, 108)
        Me.cmb_com.Name = "cmb_com"
        Me.cmb_com.Size = New System.Drawing.Size(121, 21)
        Me.cmb_com.TabIndex = 33
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(13, 164)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(236, 13)
        Me.Label4.TabIndex = 32
        Me.Label4.Text = "3. Cari Nama/ID pasien dan klik Pilih pada tabel:"
        '
        'search
        '
        Me.search.BackColor = System.Drawing.Color.White
        Me.search.BackgroundImage = CType(resources.GetObject("search.BackgroundImage"), System.Drawing.Image)
        Me.search.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.search.ForeColor = System.Drawing.Color.MidnightBlue
        Me.search.Icon = CType(resources.GetObject("search.Icon"), System.Drawing.Image)
        Me.search.Location = New System.Drawing.Point(257, 135)
        Me.search.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.search.Name = "search"
        Me.search.Size = New System.Drawing.Size(250, 42)
        Me.search.TabIndex = 37
        Me.search.text = ""
        '
        'dtg_pasien
        '
        Me.dtg_pasien.AllowUserToAddRows = False
        Me.dtg_pasien.AllowUserToResizeRows = False
        Me.dtg_pasien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dtg_pasien.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dtg_pasien.Location = New System.Drawing.Point(16, 183)
        Me.dtg_pasien.Name = "dtg_pasien"
        Me.dtg_pasien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dtg_pasien.Size = New System.Drawing.Size(491, 117)
        Me.dtg_pasien.TabIndex = 38
        '
        'Timer1
        '
        Me.Timer1.Interval = 1000
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(13, 309)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(75, 13)
        Me.Label5.TabIndex = 32
        Me.Label5.Text = "Pasien terpilih:"
        '
        'lbl_kelamin
        '
        Me.lbl_kelamin.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.lbl_kelamin.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.lbl_kelamin.Enabled = False
        Me.lbl_kelamin.FormattingEnabled = True
        Me.lbl_kelamin.Items.AddRange(New Object() {"Pria", "Wanita"})
        Me.lbl_kelamin.Location = New System.Drawing.Point(121, 379)
        Me.lbl_kelamin.Name = "lbl_kelamin"
        Me.lbl_kelamin.Size = New System.Drawing.Size(386, 21)
        Me.lbl_kelamin.TabIndex = 109
        '
        'lbl_tgl
        '
        Me.lbl_tgl.CustomFormat = "yyyy-MM-dd"
        Me.lbl_tgl.Enabled = False
        Me.lbl_tgl.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.lbl_tgl.Location = New System.Drawing.Point(121, 406)
        Me.lbl_tgl.Name = "lbl_tgl"
        Me.lbl_tgl.Size = New System.Drawing.Size(93, 20)
        Me.lbl_tgl.TabIndex = 106
        Me.lbl_tgl.Value = New Date(2022, 9, 12, 0, 0, 0, 0)
        '
        'lbl_alamat
        '
        Me.lbl_alamat.Enabled = False
        Me.lbl_alamat.Location = New System.Drawing.Point(121, 432)
        Me.lbl_alamat.Multiline = True
        Me.lbl_alamat.Name = "lbl_alamat"
        Me.lbl_alamat.Size = New System.Drawing.Size(386, 40)
        Me.lbl_alamat.TabIndex = 107
        '
        'lbl_nama
        '
        Me.lbl_nama.Enabled = False
        Me.lbl_nama.Location = New System.Drawing.Point(121, 327)
        Me.lbl_nama.Name = "lbl_nama"
        Me.lbl_nama.Size = New System.Drawing.Size(386, 20)
        Me.lbl_nama.TabIndex = 104
        '
        'lbl_telp
        '
        Me.lbl_telp.Enabled = False
        Me.lbl_telp.Location = New System.Drawing.Point(121, 478)
        Me.lbl_telp.Name = "lbl_telp"
        Me.lbl_telp.Size = New System.Drawing.Size(386, 20)
        Me.lbl_telp.TabIndex = 108
        '
        'lbl_id
        '
        Me.lbl_id.Enabled = False
        Me.lbl_id.Location = New System.Drawing.Point(121, 353)
        Me.lbl_id.Name = "lbl_id"
        Me.lbl_id.Size = New System.Drawing.Size(386, 20)
        Me.lbl_id.TabIndex = 105
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.ForeColor = System.Drawing.Color.Black
        Me.Label13.Location = New System.Drawing.Point(13, 439)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(39, 13)
        Me.Label13.TabIndex = 103
        Me.Label13.Text = "Alamat"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.ForeColor = System.Drawing.Color.Black
        Me.Label6.Location = New System.Drawing.Point(13, 412)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(72, 13)
        Me.Label6.TabIndex = 102
        Me.Label6.Text = "Tanggal Lahir"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.ForeColor = System.Drawing.Color.Black
        Me.Label11.Location = New System.Drawing.Point(13, 334)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(35, 13)
        Me.Label11.TabIndex = 101
        Me.Label11.Text = "Nama"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.ForeColor = System.Drawing.Color.Black
        Me.Label7.Location = New System.Drawing.Point(13, 386)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(71, 13)
        Me.Label7.TabIndex = 100
        Me.Label7.Text = "Jenis Kelamin"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.ForeColor = System.Drawing.Color.Black
        Me.Label8.Location = New System.Drawing.Point(13, 360)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(18, 13)
        Me.Label8.TabIndex = 99
        Me.Label8.Text = "ID"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.ForeColor = System.Drawing.Color.Black
        Me.Label9.Location = New System.Drawing.Point(13, 485)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(80, 13)
        Me.Label9.TabIndex = 98
        Me.Label9.Text = "Nomor Telepon"
        '
        'Label10
        '
        Me.Label10.Location = New System.Drawing.Point(13, 518)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(494, 33)
        Me.Label10.TabIndex = 32
        Me.Label10.Text = "4. Masukkan tangan kanan ke dalam alat pengukuran tekanan darah hingga pergelanga" &
    "n tangan berada di dalam manset (cuff). " & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'Label14
        '
        Me.Label14.Location = New System.Drawing.Point(542, 89)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(84, 13)
        Me.Label14.TabIndex = 32
        Me.Label14.Text = "6. Klik periksa."
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(790, 219)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(81, 13)
        Me.Label12.TabIndex = 116
        Me.Label12.Text = "Heartrate (Bpm)"
        '
        'Label15
        '
        Me.Label15.Location = New System.Drawing.Point(13, 556)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(494, 33)
        Me.Label15.TabIndex = 32
        Me.Label15.Text = "5. Posisikan jari telunjuk ke dalam kotak kecil yang tersedia, pastikan ujung jar" &
    "i menyentuh permukaan sensor didalam kotak tersebut."
        '
        'lbl_hr
        '
        Me.lbl_hr.Font = New System.Drawing.Font("Arial Rounded MT Bold", 36.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_hr.Location = New System.Drawing.Point(776, 161)
        Me.lbl_hr.Name = "lbl_hr"
        Me.lbl_hr.Size = New System.Drawing.Size(111, 55)
        Me.lbl_hr.TabIndex = 117
        Me.lbl_hr.Text = "000"
        Me.lbl_hr.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lbl_suhu
        '
        Me.lbl_suhu.Font = New System.Drawing.Font("Arial Rounded MT Bold", 36.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_suhu.Location = New System.Drawing.Point(1023, 161)
        Me.lbl_suhu.Name = "lbl_suhu"
        Me.lbl_suhu.Size = New System.Drawing.Size(168, 55)
        Me.lbl_suhu.TabIndex = 119
        Me.lbl_suhu.Text = "000"
        Me.lbl_suhu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label17
        '
        Me.Label17.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label17.Location = New System.Drawing.Point(1058, 221)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(87, 13)
        Me.Label17.TabIndex = 118
        Me.Label17.Text = "Suhu (°C) "
        Me.Label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lbl_tekanan
        '
        Me.lbl_tekanan.Font = New System.Drawing.Font("Arial Rounded MT Bold", 36.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_tekanan.Location = New System.Drawing.Point(514, 161)
        Me.lbl_tekanan.Name = "lbl_tekanan"
        Me.lbl_tekanan.Size = New System.Drawing.Size(259, 55)
        Me.lbl_tekanan.TabIndex = 121
        Me.lbl_tekanan.Text = "000"
        Me.lbl_tekanan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Location = New System.Drawing.Point(580, 219)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(121, 13)
        Me.Label19.TabIndex = 120
        Me.Label19.Text = "Tekanan Darah (mmHg)"
        '
        'Label20
        '
        Me.Label20.Location = New System.Drawing.Point(540, 273)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(348, 13)
        Me.Label20.TabIndex = 32
        Me.Label20.Text = "7. Jika data sudah ditampilkan pada layar, klik simpan lalu Selanjutnya."
        '
        'btn_periksa_1
        '
        Me.btn_periksa_1.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_periksa_1.Font = New System.Drawing.Font("Arial Rounded MT Bold", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_periksa_1.Location = New System.Drawing.Point(622, 77)
        Me.btn_periksa_1.Name = "btn_periksa_1"
        Me.btn_periksa_1.Size = New System.Drawing.Size(79, 35)
        Me.btn_periksa_1.TabIndex = 122
        Me.btn_periksa_1.Text = "Periksa 1"
        Me.btn_periksa_1.UseVisualStyleBackColor = True
        '
        'btn_simpan
        '
        Me.btn_simpan.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_simpan.Location = New System.Drawing.Point(885, 263)
        Me.btn_simpan.Name = "btn_simpan"
        Me.btn_simpan.Size = New System.Drawing.Size(75, 23)
        Me.btn_simpan.TabIndex = 123
        Me.btn_simpan.Text = "Simpan"
        Me.btn_simpan.UseVisualStyleBackColor = True
        '
        'btn_selanjutnya
        '
        Me.btn_selanjutnya.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_selanjutnya.Location = New System.Drawing.Point(966, 263)
        Me.btn_selanjutnya.Name = "btn_selanjutnya"
        Me.btn_selanjutnya.Size = New System.Drawing.Size(75, 23)
        Me.btn_selanjutnya.TabIndex = 124
        Me.btn_selanjutnya.Text = "Selanjutnya"
        Me.btn_selanjutnya.UseVisualStyleBackColor = True
        '
        'btn_periksa_2
        '
        Me.btn_periksa_2.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_periksa_2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_periksa_2.Location = New System.Drawing.Point(620, 327)
        Me.btn_periksa_2.Name = "btn_periksa_2"
        Me.btn_periksa_2.Size = New System.Drawing.Size(75, 32)
        Me.btn_periksa_2.TabIndex = 125
        Me.btn_periksa_2.Text = "Periksa 2"
        Me.btn_periksa_2.UseVisualStyleBackColor = True
        '
        'btn_simpan_2
        '
        Me.btn_simpan_2.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_simpan_2.Location = New System.Drawing.Point(869, 463)
        Me.btn_simpan_2.Name = "btn_simpan_2"
        Me.btn_simpan_2.Size = New System.Drawing.Size(75, 23)
        Me.btn_simpan_2.TabIndex = 126
        Me.btn_simpan_2.Text = "Simpan"
        Me.btn_simpan_2.UseVisualStyleBackColor = True
        '
        'btn_selesai
        '
        Me.btn_selesai.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btn_selesai.Location = New System.Drawing.Point(950, 463)
        Me.btn_selesai.Name = "btn_selesai"
        Me.btn_selesai.Size = New System.Drawing.Size(75, 23)
        Me.btn_selesai.TabIndex = 127
        Me.btn_selesai.Text = "Selesai"
        Me.btn_selesai.UseVisualStyleBackColor = True
        '
        'Label21
        '
        Me.Label21.Location = New System.Drawing.Point(540, 300)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(547, 17)
        Me.Label21.TabIndex = 32
        Me.Label21.Text = "8. Untuk pemeriksaan berat dan tinggi badan, pastikan pasien berdiri pada tanda d" &
    "an dengan postur tubuh tegak." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'Label22
        '
        Me.Label22.Location = New System.Drawing.Point(540, 330)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(84, 13)
        Me.Label22.TabIndex = 32
        Me.Label22.Text = "9. Klik periksa."
        '
        'lbl_berat
        '
        Me.lbl_berat.Font = New System.Drawing.Font("Arial Rounded MT Bold", 36.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_berat.Location = New System.Drawing.Point(846, 362)
        Me.lbl_berat.Name = "lbl_berat"
        Me.lbl_berat.Size = New System.Drawing.Size(195, 55)
        Me.lbl_berat.TabIndex = 131
        Me.lbl_berat.Text = "000"
        Me.lbl_berat.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Location = New System.Drawing.Point(899, 420)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(88, 13)
        Me.Label24.TabIndex = 130
        Me.Label24.Text = "Berat Badan (Kg)"
        '
        'lbl_tinggi
        '
        Me.lbl_tinggi.Font = New System.Drawing.Font("Arial Rounded MT Bold", 36.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_tinggi.Location = New System.Drawing.Point(667, 362)
        Me.lbl_tinggi.Name = "lbl_tinggi"
        Me.lbl_tinggi.Size = New System.Drawing.Size(173, 55)
        Me.lbl_tinggi.TabIndex = 129
        Me.lbl_tinggi.Text = "000"
        Me.lbl_tinggi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Location = New System.Drawing.Point(704, 420)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(94, 13)
        Me.Label26.TabIndex = 128
        Me.Label26.Text = "Tinggi Badan (Cm)"
        '
        'Label27
        '
        Me.Label27.Location = New System.Drawing.Point(540, 473)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(348, 13)
        Me.Label27.TabIndex = 32
        Me.Label27.Text = "10. Jika data sudah ditampilkan pada layar, klik simpan lalu Selesai."
        '
        'btn_restart
        '
        Me.btn_restart.Location = New System.Drawing.Point(241, 79)
        Me.btn_restart.Name = "btn_restart"
        Me.btn_restart.Size = New System.Drawing.Size(75, 23)
        Me.btn_restart.TabIndex = 132
        Me.btn_restart.Text = "Restart"
        Me.btn_restart.UseVisualStyleBackColor = True
        '
        'lbl_saturasi
        '
        Me.lbl_saturasi.Font = New System.Drawing.Font("Arial Rounded MT Bold", 36.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_saturasi.Location = New System.Drawing.Point(906, 161)
        Me.lbl_saturasi.Name = "lbl_saturasi"
        Me.lbl_saturasi.Size = New System.Drawing.Size(111, 55)
        Me.lbl_saturasi.TabIndex = 133
        Me.lbl_saturasi.Text = "000"
        Me.lbl_saturasi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label16
        '
        Me.Label16.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label16.Location = New System.Drawing.Point(916, 219)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(87, 13)
        Me.Label16.TabIndex = 118
        Me.Label16.Text = "Saturasi (%)"
        Me.Label16.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'simpan_tekanan
        '
        Me.simpan_tekanan.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.simpan_tekanan.Location = New System.Drawing.Point(545, 135)
        Me.simpan_tekanan.Name = "simpan_tekanan"
        Me.simpan_tekanan.Size = New System.Drawing.Size(75, 23)
        Me.simpan_tekanan.TabIndex = 134
        Me.simpan_tekanan.Text = "Cek"
        Me.simpan_tekanan.UseVisualStyleBackColor = True
        '
        'pemeriksaan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.Controls.Add(Me.simpan_tekanan)
        Me.Controls.Add(Me.Label26)
        Me.Controls.Add(Me.Label17)
        Me.Controls.Add(Me.lbl_saturasi)
        Me.Controls.Add(Me.btn_restart)
        Me.Controls.Add(Me.lbl_berat)
        Me.Controls.Add(Me.Label24)
        Me.Controls.Add(Me.lbl_tinggi)
        Me.Controls.Add(Me.btn_selesai)
        Me.Controls.Add(Me.btn_simpan_2)
        Me.Controls.Add(Me.btn_periksa_2)
        Me.Controls.Add(Me.btn_selanjutnya)
        Me.Controls.Add(Me.btn_simpan)
        Me.Controls.Add(Me.btn_periksa_1)
        Me.Controls.Add(Me.lbl_tekanan)
        Me.Controls.Add(Me.Label19)
        Me.Controls.Add(Me.lbl_suhu)
        Me.Controls.Add(Me.Label16)
        Me.Controls.Add(Me.lbl_hr)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.lbl_kelamin)
        Me.Controls.Add(Me.lbl_tgl)
        Me.Controls.Add(Me.lbl_alamat)
        Me.Controls.Add(Me.lbl_nama)
        Me.Controls.Add(Me.lbl_telp)
        Me.Controls.Add(Me.lbl_id)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.dtg_pasien)
        Me.Controls.Add(Me.search)
        Me.Controls.Add(Me.btn_connect)
        Me.Controls.Add(Me.cmb_com)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label21)
        Me.Controls.Add(Me.Label27)
        Me.Controls.Add(Me.Label20)
        Me.Controls.Add(Me.Label22)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.lbl_title)
        Me.Name = "pemeriksaan"
        Me.Size = New System.Drawing.Size(1200, 603)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtg_pasien, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lbl_title As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents btn_connect As Button
    Friend WithEvents cmb_com As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents search As Bunifu.Framework.UI.BunifuTextbox
    Friend WithEvents dtg_pasien As DataGridView
    Friend WithEvents SerialPort1 As IO.Ports.SerialPort
    Friend WithEvents Timer1 As Timer
    Friend WithEvents Label5 As Label
    Friend WithEvents lbl_kelamin As ComboBox
    Friend WithEvents lbl_tgl As DateTimePicker
    Friend WithEvents lbl_alamat As TextBox
    Friend WithEvents lbl_nama As TextBox
    Friend WithEvents lbl_telp As TextBox
    Friend WithEvents lbl_id As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents lbl_hr As Label
    Friend WithEvents lbl_suhu As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents lbl_tekanan As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents btn_periksa_1 As Button
    Friend WithEvents btn_simpan As Button
    Friend WithEvents btn_selanjutnya As Button
    Friend WithEvents btn_periksa_2 As Button
    Friend WithEvents btn_simpan_2 As Button
    Friend WithEvents btn_selesai As Button
    Friend WithEvents Label21 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents lbl_berat As Label
    Friend WithEvents Label24 As Label
    Friend WithEvents lbl_tinggi As Label
    Friend WithEvents Label26 As Label
    Friend WithEvents Label27 As Label
    Friend WithEvents btn_restart As Button
    Friend WithEvents lbl_saturasi As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents simpan_tekanan As Button
End Class
