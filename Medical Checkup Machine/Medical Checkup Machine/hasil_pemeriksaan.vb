Imports MySql.Data.MySqlClient

Public Class hasil_pemeriksaan
    Private Sub roundCorners(obj As Form)
        obj.FormBorderStyle = FormBorderStyle.None
        obj.BackColor = Color.MidnightBlue


        Dim DGP As New Drawing2D.GraphicsPath
        DGP.StartFigure()
        'top left corner
        DGP.AddArc(New Rectangle(0, 0, 25, 25), 180, 90)
        DGP.AddLine(25, 0, obj.Width - 25, 0)

        'top right corner
        DGP.AddArc(New Rectangle(obj.Width - 25, 0, 25, 25), -90, 90)
        DGP.AddLine(obj.Width, 25, obj.Width, obj.Height - 25)

        'buttom right corner
        DGP.AddArc(New Rectangle(obj.Width - 25, obj.Height - 25, 25, 25), 0, 90)
        DGP.AddLine(obj.Width - 25, obj.Height, 25, obj.Height)

        'buttom left corner
        DGP.AddArc(New Rectangle(0, obj.Height - 25, 25, 25), 90, 90)
        DGP.CloseFigure()

        obj.Region = New Region(DGP)
    End Sub

    Dim imt As Double
    Dim z_score As Double
    Dim lemak As Double
    Dim status As String = "Belum Tahu"

    ' Umur dari 5 hingga 18 tahun
    Dim umur_anak_laki() As Integer = {5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18}
    ' Nilai -1 SD untuk setiap umur
    Dim sdMin_anak_laki() As Double = {14.1, 14.1, 14.2, 14.4, 14.6, 14.9, 15.3, 15.8, 16.4, 17.0, 17.6, 18.2, 18.8, 19.2}
    ' Nilai Median untuk setiap umur
    Dim median_anak_laki() As Double = {15.3, 15.3, 15.5, 15.7, 16.0, 16.4, 16.9, 17.5, 18.2, 19.0, 19.8, 20.5, 21.1, 21.7}
    ' Nilai +1 SD untuk setiap umur
    Dim sdPlus_anak_laki() As Double = {16.6, 16.8, 17.0, 17.4, 17.9, 18.5, 19.2, 19.9, 20.8, 21.8, 22.7, 23.5, 24.3, 24.9}

    ' Umur anak perempuan (5–18 tahun)
    Dim umur_anak_perempuan() As Integer = {5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18}
    ' Nilai -1 SD IMT
    Dim sdMin_anak_perempuan() As Double = {13.9, 13.9, 13.9, 14.1, 14.4, 14.8, 15.3, 16.0, 16.6, 17.2, 17.8, 18.2, 18.4, 18.6}
    ' Nilai Median IMT
    Dim median_anak_perempuan() As Double = {15.2, 15.3, 15.4, 15.7, 16.1, 16.6, 17.2, 18.0, 18.6, 19.6, 20.2, 20.7, 21.0, 21.3}
    ' Nilai +1 SD IMT
    Dim sdPlus_anak_perempuan() As Double = {16.9, 17.0, 17.3, 17.7, 18.3, 19.0, 19.9, 20.8, 21.5, 22.7, 23.5, 24.1, 24.5, 24.8}


    Private Sub hasil_pemeriksaan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        roundCorners(Me)

        lbl_hr.Text = globalVar.data_heartrate
        lbl_saturasi.Text = globalVar.data_saturasi
        lbl_suhu.Text = globalVar.data_suhu
        lbl_tekanan.Text = globalVar.data_tekanan
        lbl_tinggi.Text = globalVar.data_tinggi
        lbl_berat.Text = globalVar.data_berat

        imt = CSng(lbl_berat.Text) / ((CSng(lbl_tinggi.Text) / 100) * (CSng(lbl_tinggi.Text) / 100))
        If globalVar.data_kelamin_pasien = "Pria" Then
            lemak = (1.2 * imt) + (0.23 * CSng(globalVar.data_umur_pasien)) - 10.8 - 5.4
        ElseIf globalVar.data_kelamin_pasien = "Wanita" Then
            lemak = (1.2 * imt) + (0.23 * CSng(globalVar.data_umur_pasien)) - 5.4
        End If


        If globalVar.data_umur_pasien > 18 Then
            If imt < 16 Then
                status = "Sangat Kekurangan Berat Badan"
            ElseIf imt >= 16 AndAlso imt < 18.5 Then
                status = "Berat Badan Kurang"
            ElseIf imt >= 18.5 AndAlso imt < 25 Then
                status = "Normal"
            ElseIf imt >= 25.0 AndAlso imt < 30 Then
                status = "Kelebihan Berat Badan"
            ElseIf imt >= 30.0 AndAlso imt < 35 Then
                status = "Obesitas Sedang"
            ElseIf imt >= 35.0 AndAlso imt < 40 Then
                status = "Obesitas Berat"
            ElseIf imt >= 40.0 Then
                status = "Obesitas Morbid"
            End If
        Else
            If globalVar.data_kelamin_pasien = "Pria" Then
                For i As Integer = 0 To umur_anak_laki.Length - 1
                    If umur_anak_laki(i) = globalVar.data_umur_pasien Then
                        If imt < median_anak_laki(i) Then
                            z_score = (imt - median_anak_laki(i)) / (median_anak_laki(i) - sdMin_anak_laki(i))
                        ElseIf imt > median_anak_laki(i) Then
                            z_score = (imt - median_anak_laki(i)) / (sdPlus_anak_laki(i) - median_anak_laki(i))
                        End If
                    End If
                Next
            ElseIf globalVar.data_kelamin_pasien = "Wanita" Then
                For i As Integer = 0 To umur_anak_perempuan.Length - 1
                    If umur_anak_perempuan(i) = globalVar.data_umur_pasien Then
                        If imt < median_anak_perempuan(i) Then
                            z_score = (imt - median_anak_perempuan(i)) / (median_anak_perempuan(i) - sdMin_anak_perempuan(i))
                        ElseIf imt > median_anak_perempuan(i) Then
                            z_score = (imt - median_anak_perempuan(i)) / (sdPlus_anak_perempuan(i) - median_anak_perempuan(i))
                        End If
                    End If
                Next
            End If

            If z_score >= -3 AndAlso z_score <= -2 Then
                status = "Gizi Kurang"
            ElseIf z_score > -2 AndAlso z_score <= 1 Then
                status = "Gizi Baik"
            ElseIf z_score > 1 AndAlso z_score <= 2 Then
                status = "Gizi Lebih"
            ElseIf z_score > 2 Then
                status = "Obesitas"
            End If
        End If

        lbl_imt.Text = imt
        lbl_lemak.Text = lemak
        lbl_status.Text = "Status Gizi: " + status

    End Sub

    Private Sub btn_close_Click(sender As Object, e As EventArgs) Handles btn_close.Click
        Me.Close()
    End Sub

    Private Sub btn_simpan_Click(sender As Object, e As EventArgs) Handles btn_simpan.Click
        Dim conn As MySqlConnection
        conn = New MySqlConnection()
        conn.ConnectionString = "server=localhost; user id=root; password=; database=medcheck"

        Dim myAdapter As New MySqlDataAdapter
        Dim myCommand As New MySqlCommand
        Dim SQL As String
        Dim checkPasien As Boolean = False 'true pasien sudah ada, false pasien belum ada (bisa ditambahkan)
        Dim data As MySqlDataReader

        Dim n_heartrate As String = lbl_hr.Text
        Dim n_saturasi As String = lbl_saturasi.Text
        Dim n_suhu As String = lbl_suhu.Text
        Dim n_tekanan As String = lbl_tekanan.Text
        Dim n_tinggi As String = lbl_tinggi.Text
        Dim n_berat As String = lbl_berat.Text
        Dim n_imt As String = lbl_imt.Text
        Dim n_lemak As String = lbl_lemak.Text
        Dim n_status As String = status

        Try
            conn.Open()
            SQL = "INSERT INTO " + globalVar.data_table + " (identitas_id, heartrate, saturasi, suhu, tekanan, tinggi, berat, imt, kadar_lemak,status_gizi) VALUES (@identitas_id, @heartrate, @saturasi, @suhu, @tekanan, @tinggi, @berat, @imt, @kadar_lemak, @status_gizi)"
            myCommand.Parameters.Add("@identitas_id", MySqlDbType.VarChar).Value = globalVar.id_periksa__pasien
            myCommand.Parameters.Add("@heartrate", MySqlDbType.VarChar).Value = n_heartrate
            myCommand.Parameters.Add("@saturasi", MySqlDbType.VarChar).Value = n_saturasi
            myCommand.Parameters.Add("@suhu", MySqlDbType.VarChar).Value = n_suhu
            myCommand.Parameters.Add("@tekanan", MySqlDbType.VarChar).Value = n_tekanan
            myCommand.Parameters.Add("@tinggi", MySqlDbType.VarChar).Value = n_tinggi
            myCommand.Parameters.Add("@berat", MySqlDbType.VarChar).Value = n_berat
            myCommand.Parameters.Add("@imt", MySqlDbType.VarChar).Value = n_imt
            myCommand.Parameters.Add("@kadar_lemak", MySqlDbType.VarChar).Value = n_lemak
            myCommand.Parameters.Add("@status_gizi", MySqlDbType.VarChar).Value = n_status

            myCommand.Connection = conn
            myCommand.CommandText = SQL
            myCommand.ExecuteNonQuery()

            MessageBox.Show("Data Pemeriksaan ditambahkan.", "Berhasil.", MessageBoxButtons.OK, MessageBoxIcon.Information)
            conn.Close()
        Catch myerror As MySqlException
            MessageBox.Show("Error: " & myerror.Message)
        Finally
            conn.Dispose()
        End Try
    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub

    Private Sub Label26_Click(sender As Object, e As EventArgs) Handles Label26.Click

    End Sub

    Private Sub Label24_Click(sender As Object, e As EventArgs) Handles Label24.Click

    End Sub

    Private Sub Label17_Click(sender As Object, e As EventArgs) Handles Label17.Click

    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click

    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click

    End Sub

    Private Sub lbl_tekanan_Click(sender As Object, e As EventArgs) Handles lbl_tekanan.Click

    End Sub

    Private Sub lbl_imt_Click(sender As Object, e As EventArgs) Handles lbl_imt.Click

    End Sub

    Private Sub lbl_tinggi_Click(sender As Object, e As EventArgs) Handles lbl_tinggi.Click

    End Sub

    Private Sub lbl_hr_Click(sender As Object, e As EventArgs) Handles lbl_hr.Click

    End Sub

    Private Sub lbl_suhu_Click(sender As Object, e As EventArgs) Handles lbl_suhu.Click

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Label10_Click(sender As Object, e As EventArgs) Handles Label10.Click

    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click

    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click

    End Sub

    Private Sub Label14_Click(sender As Object, e As EventArgs) Handles Label14.Click

    End Sub

    Private Sub Label11_Click(sender As Object, e As EventArgs) Handles Label11.Click

    End Sub

    Private Sub Label19_Click(sender As Object, e As EventArgs) Handles Label19.Click

    End Sub

    Private Sub lbl_berat_Click(sender As Object, e As EventArgs) Handles lbl_berat.Click

    End Sub

    Private Sub Label15_Click(sender As Object, e As EventArgs) Handles Label15.Click
        Me.Close()
    End Sub

    Private Sub Label7_Click(sender As Object, e As EventArgs) Handles Label7.Click

    End Sub
End Class