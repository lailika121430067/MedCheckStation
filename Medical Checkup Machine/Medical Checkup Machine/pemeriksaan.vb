Imports System.IO.Ports
Imports MySql.Data.MySqlClient
Public Class pemeriksaan
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        instruksi.Show()
    End Sub

    Private Sub pemeriksaan_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        comPORT = ""
        cmb_com.Text = "-Select ComPort-"
        For Each sp As String In My.Computer.Ports.SerialPortNames
            cmb_com.Items.Add(sp)
        Next

        search.Enabled = False
        dtg_pasien.Enabled = False

        btn_periksa_1.Enabled = False
        btn_periksa_2.Enabled = False
        simpan_tekanan.Enabled = False
        btn_simpan.Enabled = False
        btn_simpan_2.Enabled = False
        btn_selanjutnya.Enabled = False
        btn_selesai.Enabled = False
    End Sub

    Dim comPORT As String
    Private Sub btn_connect_Click(sender As Object, e As EventArgs) Handles btn_connect.Click
        If (btn_connect.Text = "Connect") Then
            If (comPORT <> "") Then
                SerialPort1.Close()
                SerialPort1.PortName = comPORT
                SerialPort1.BaudRate = 9600
                SerialPort1.DataBits = 8
                SerialPort1.Parity = Parity.None
                SerialPort1.StopBits = StopBits.One
                SerialPort1.Handshake = Handshake.None
                SerialPort1.Encoding = System.Text.Encoding.Default 'very important!
                SerialPort1.ReadTimeout = 10000

                SerialPort1.Open()
                btn_connect.Text = "Disconnect"
                Timer1.Start()

                search.Enabled = True
                dtg_pasien.Enabled = True

                start_search = True
                btn_restart.Enabled = False
            Else
                MsgBox("Pilih ComPort terlebih dahulu !")
            End If
        Else
            Timer1.Stop()
            SerialPort1.Close()
            btn_connect.Text = "Connect"
            btn_restart.Enabled = True
        End If
    End Sub

    Private Sub cmb_com_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmb_com.SelectedIndexChanged
        If (cmb_com.SelectedItem <> "") Then
            comPORT = cmb_com.SelectedItem
        End If
    End Sub

    Function ReceiveSerialData() As String
        Dim Incoming As String
        Try
            Incoming = SerialPort1.ReadExisting()
            If Incoming Is Nothing Then
                Return "nothing" & vbCrLf
            Else
                Return Incoming
            End If
        Catch ex As TimeoutException
            Return "Error: Serial Port read timed out."
        End Try
    End Function

    Dim receivedData As String
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Dim dataInConfirm As Boolean = False
        receivedData = ""
        receivedData = ReceiveSerialData()
        If receivedData.Length > 5 Then
            If receivedData(0) = "*" And receivedData(receivedData.Length - 1) = "#" Then
                Dim realData As String = ""
                For i As Integer = 1 To receivedData.Length - 2 'menghilangkan header * dan footer #
                    realData += receivedData(i)
                Next
                Dim parse() As String
                parse = realData.Split(":")

                If periksa = 1 Then
                    lbl_hr.Text = CDbl(Val(parse(0))) / 100
                    lbl_saturasi.Text = CDbl(Val(parse(1))) / 100
                    lbl_suhu.Text = CDbl(Val(parse(2))) / 100
                    lbl_tekanan.Text = parse(3).ToString
                ElseIf periksa = 2 Then
                    lbl_tinggi.Text = CDbl(Val(parse(0))) / 100
                    lbl_berat.Text = CDbl(Val(parse(1))) / 100
                End If
            End If
        End If
    End Sub

    Dim start_search As Boolean = False
    Private Sub search_OnTextChange(sender As Object, e As EventArgs) Handles search.OnTextChange
        If start_search = True Then
            Dim del As New DataTable
            del.Clear()
            dtg_pasien.DataSource = del
            dtg_pasien.DataSource = Nothing
            dtg_pasien.Columns.Clear()

            Dim conn As MySqlConnection
            conn = New MySqlConnection()
            conn.ConnectionString = "server=localhost; user id=root; password=; database=medcheck"

            Dim myCommand As New MySqlCommand
            Dim myAdapter As New MySqlDataAdapter
            Dim myData As New DataTable
            Dim SQL As String
            Try
                conn.Open()
                SQL = "Select id, nama, identitas_id, gender, lahir, alamat, telp, id From " + globalVar.pasien_table + " WHERE CONCAT(nama, identitas_id, gender, lahir, alamat, telp) like '%" & search.text & "%'  ORDER BY id DESC"

                myCommand.Connection = conn
                myCommand.CommandText = SQL

                myAdapter.SelectCommand = myCommand
                myAdapter.Fill(myData)

                dtg_pasien.DataSource = myData

                Dim btn_pilih As New DataGridViewButtonColumn()
                btn_pilih.HeaderText = ""
                btn_pilih.Text = "Pilih"
                btn_pilih.Name = "btn_pilih"
                btn_pilih.UseColumnTextForButtonValue = True
                With dtg_pasien
                    .RowHeadersVisible = False
                    .Columns(0).HeaderCell.Value = "No."
                    .Columns(1).HeaderCell.Value = "Nama"
                    .Columns(2).HeaderCell.Value = "ID"
                    .Columns(3).HeaderCell.Value = "Jenis Kelamin"
                    .Columns(4).HeaderCell.Value = "Tanggal Lahir"
                    .Columns(5).HeaderCell.Value = "Alamat"
                    .Columns(6).HeaderCell.Value = "No. Telepon"
                    .Columns(7).HeaderCell.Value = "ID"
                    .Columns.Add(btn_pilih)
                End With

                With dtg_pasien.ColumnHeadersDefaultCellStyle
                    .Alignment = DataGridViewContentAlignment.MiddleCenter
                    .BackColor = Color.MidnightBlue
                    .ForeColor = Color.White
                End With

                dtg_pasien.Columns(0).Width = 40
                dtg_pasien.Columns(1).Width = 250
                dtg_pasien.Columns(2).Width = 150
                dtg_pasien.Columns(3).Width = 120
                dtg_pasien.Columns(4).Width = 120
                dtg_pasien.Columns(5).Width = 500
                dtg_pasien.Columns(6).Width = 120
                dtg_pasien.Columns(7).Width = 60

                dtg_pasien.Columns(4).DefaultCellStyle.Format = "dd-MM-yyyy"

                conn.Close()

                If dtg_pasien.RowCount - 1 >= 0 Then
                    For index As Integer = 0 To dtg_pasien.RowCount - 1
                        dtg_pasien.Rows(index).Cells(0).Value = index + 1.ToString
                    Next
                End If

                dtg_pasien.Columns(7).Visible = False 'kolom ID di sembunyikan
            Catch myerror As MySqlException
                MessageBox.Show("Error: " & myerror.Message)
            Finally
                conn.Dispose()
            End Try
        End If
    End Sub

    Dim indexKolomID As Integer = 2
    Dim tanggalLahir As Date
    Dim umur As Integer
    Private Sub dtg_pasien_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dtg_pasien.CellContentClick
        If e.ColumnIndex = 8 Then
            globalVar.id_periksa__pasien = dtg_pasien.Rows(e.RowIndex).Cells(indexKolomID).Value.ToString

            lbl_nama.Text = dtg_pasien.Rows(e.RowIndex).Cells(1).Value.ToString
            lbl_id.Text = dtg_pasien.Rows(e.RowIndex).Cells(2).Value.ToString
            lbl_kelamin.Text = dtg_pasien.Rows(e.RowIndex).Cells(3).Value.ToString
            lbl_tgl.Text = dtg_pasien.Rows(e.RowIndex).Cells(4).Value.ToString
            lbl_alamat.Text = dtg_pasien.Rows(e.RowIndex).Cells(5).Value.ToString
            lbl_telp.Text = dtg_pasien.Rows(e.RowIndex).Cells(6).Value.ToString

            btn_periksa_1.Enabled = True

            globalVar.data_kelamin_pasien = lbl_kelamin.Text

            If Date.TryParse(lbl_tgl.Text, tanggalLahir) Then
                Dim hariIni As Date = Date.Today
                umur = hariIni.Year - tanggalLahir.Year
                If hariIni < tanggalLahir.AddYears(umur) Then
                    umur -= 1
                End If
                globalVar.data_umur_pasien = umur.ToString()
            Else
                MessageBox.Show("Format tanggal tidak valid (harus yyyy-MM-dd)")
            End If
        End If
    End Sub

    Private Sub dtg_pasien_CellMouseDoubleClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dtg_pasien.CellMouseDoubleClick
        If e.RowIndex = -1 Then
            Return
        End If
        globalVar.id_periksa__pasien = dtg_pasien.Rows(e.RowIndex).Cells(indexKolomID).Value.ToString

        lbl_nama.Text = dtg_pasien.Rows(e.RowIndex).Cells(1).Value.ToString
        lbl_id.Text = dtg_pasien.Rows(e.RowIndex).Cells(2).Value.ToString
        lbl_kelamin.Text = dtg_pasien.Rows(e.RowIndex).Cells(3).Value.ToString
        lbl_tgl.Text = dtg_pasien.Rows(e.RowIndex).Cells(4).Value.ToString
        lbl_alamat.Text = dtg_pasien.Rows(e.RowIndex).Cells(5).Value.ToString
        lbl_telp.Text = dtg_pasien.Rows(e.RowIndex).Cells(6).Value.ToString

        btn_periksa_1.Enabled = True

        globalVar.data_kelamin_pasien = lbl_kelamin.Text

        If Date.TryParse(lbl_tgl.Text, tanggalLahir) Then
            Dim hariIni As Date = Date.Today
            umur = hariIni.Year - tanggalLahir.Year
            If hariIni < tanggalLahir.AddYears(umur) Then
                umur -= 1
            End If
            globalVar.data_umur_pasien = umur.ToString()
        Else
            MessageBox.Show("Format tanggal tidak valid (harus yyyy-MM-dd)")
        End If
    End Sub

    Dim periksa As Integer = 0
    Private Sub btn_periksa_1_Click(sender As Object, e As EventArgs) Handles btn_periksa_1.Click
        btn_simpan.Enabled = True
        simpan_tekanan.Enabled = True
        SerialPort1.Write("X")
        periksa = 1
    End Sub

    Dim simpan1 As Boolean = False
    Private Sub btn_simpan_Click(sender As Object, e As EventArgs) Handles btn_simpan.Click
        If simpan1 = False Then
            btn_selanjutnya.Enabled = True
            globalVar.data_heartrate = lbl_hr.Text
            globalVar.data_saturasi = lbl_saturasi.Text
            globalVar.data_suhu = lbl_suhu.Text
            globalVar.data_tekanan = lbl_tekanan.Text
            periksa = 0
            btn_simpan.Text = "Ulang"
            simpan1 = True
        Else
            btn_selanjutnya.Enabled = False
            periksa = 1
            btn_simpan.Text = "Simpan"
            simpan1 = False
        End If
    End Sub

    Private Sub simpan_tekanan_Click(sender As Object, e As EventArgs) Handles simpan_tekanan.Click
        SerialPort1.Write("T")
    End Sub

    Private Sub btn_selanjutnya_Click(sender As Object, e As EventArgs) Handles btn_selanjutnya.Click
        btn_periksa_2.Enabled = True
        periksa = 0
    End Sub

    Private Sub btn_periksa_2_Click(sender As Object, e As EventArgs) Handles btn_periksa_2.Click
        btn_periksa_1.Enabled = False
        simpan_tekanan.Enabled = False
        btn_simpan.Enabled = False
        btn_selanjutnya.Enabled = False
        btn_simpan_2.Enabled = True
        SerialPort1.Write("Y")
        periksa = 2
    End Sub

    Dim simpan2 As Boolean = False
    Private Sub btn_simpan_2_Click(sender As Object, e As EventArgs) Handles btn_simpan_2.Click
        If simpan2 = False Then
            btn_selesai.Enabled = True
            globalVar.data_tinggi = lbl_tinggi.Text
            globalVar.data_berat = lbl_berat.Text
            periksa = 0
            btn_simpan_2.Text = "Ulang"
            simpan2 = True
        Else
            btn_selesai.Enabled = False
            periksa = 2
            btn_simpan_2.Text = "Simpan"
            simpan2 = False
        End If
    End Sub

    Private Sub btn_selesai_Click(sender As Object, e As EventArgs) Handles btn_selesai.Click
        btn_periksa_1.Enabled = False
        btn_periksa_2.Enabled = False
        btn_simpan.Enabled = False
        btn_simpan_2.Enabled = False
        btn_selanjutnya.Enabled = False
        btn_selesai.Enabled = False
        SerialPort1.Write("Z")
        periksa = 0

        lbl_hr.Text = "000"
        lbl_suhu.Text = "000"
        lbl_tekanan.Text = "000"
        lbl_tinggi.Text = "000"
        lbl_berat.Text = "000"

        btn_simpan.Text = "Simpan"
        simpan1 = False
        btn_simpan_2.Text = "Simpan"
        simpan2 = False

        hasil_pemeriksaan.Show()
    End Sub

    Private Sub btn_restart_Click(sender As Object, e As EventArgs) Handles btn_restart.Click
        cmb_com.Items.Clear()
        comPORT = ""
        cmb_com.Text = "-Select ComPort-"
        For Each sp As String In My.Computer.Ports.SerialPortNames
            cmb_com.Items.Add(sp)
        Next

    End Sub

    Private Sub Label17_Click(sender As Object, e As EventArgs) Handles Label17.Click

    End Sub

    Private Sub Label19_Click(sender As Object, e As EventArgs) Handles Label19.Click

    End Sub

    Private Sub lbl_suhu_Click(sender As Object, e As EventArgs) Handles lbl_suhu.Click

    End Sub

    Private Sub lbl_tekanan_Click(sender As Object, e As EventArgs) Handles lbl_tekanan.Click

    End Sub

    Private Sub lbl_hr_Click(sender As Object, e As EventArgs) Handles lbl_hr.Click

    End Sub
End Class
