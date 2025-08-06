Imports MySql.Data.MySqlClient
Public Class add_pasien
    Private Sub bt_Click(sender As Object, e As EventArgs) Handles bt.Click
        Dim conn As MySqlConnection
        conn = New MySqlConnection()
        conn.ConnectionString = "server=localhost; user id=root; password=; database=medcheck"

        Dim myAdapter As New MySqlDataAdapter
        Dim myCommand As New MySqlCommand
        Dim SQL As String
        Dim checkPasien As Boolean = False 'true pasien sudah ada, false pasien belum ada (bisa ditambahkan)
        Dim data As MySqlDataReader
        Try
            conn.Open()
            SQL = "Select * From " + globalVar.pasien_table + " WHERE telp='" & lbl_telp.Text & "'"

            myCommand.Connection = conn
            myCommand.CommandText = SQL

            myAdapter.SelectCommand = myCommand
            data = myCommand.ExecuteReader
            While data.Read()
                If data.HasRows() = True Then
                    checkPasien = True
                Else
                    checkPasien = False
                End If
            End While
            conn.Close()
        Catch myerror As MySqlException
            MessageBox.Show("Error: " & myerror.Message)
        Finally
            conn.Dispose()
        End Try

        If checkPasien = False Then
            Dim n_nama As String = lbl_nama.Text
            Dim n_id As String = lbl_id.Text
            Dim n_gender As String = lbl_gender.Text
            Dim n_tgl As String = lbl_tgl.Text
            Dim n_alamat As String = lbl_alamat.Text
            Dim n_telp As String = lbl_telp.Text

            If n_nama.Trim() = "" Or n_id.Trim() = "" Or n_gender.Trim() = "" Or n_tgl.Trim() = "" Or n_alamat.Trim() = "" Or n_telp.Trim() = "" Then
                MessageBox.Show("Kolom informasi harus terisi semua.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Else
                Try
                    conn.Open()
                    SQL = "INSERT INTO " + globalVar.pasien_table + " (nama, identitas_id, gender, lahir, alamat, telp) VALUES (@nama, @identitas, @gender, @lahir, @alamat, @telp)"
                    myCommand.Parameters.Add("@nama", MySqlDbType.VarChar).Value = n_nama
                    myCommand.Parameters.Add("@identitas", MySqlDbType.VarChar).Value = n_id
                    myCommand.Parameters.Add("@gender", MySqlDbType.VarChar).Value = n_gender
                    myCommand.Parameters.Add("@lahir", MySqlDbType.VarChar).Value = n_tgl
                    myCommand.Parameters.Add("@alamat", MySqlDbType.VarChar).Value = n_alamat
                    myCommand.Parameters.Add("@telp", MySqlDbType.VarChar).Value = n_telp

                    myCommand.Connection = conn
                    myCommand.CommandText = SQL
                    myCommand.ExecuteNonQuery()

                    globalVar.refresh_data_pasien = True
                    MessageBox.Show("PASIEN ditambahkan.", "Berhasil.", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    lbl_nama.Text = ""
                    lbl_id.Text = GenerateID()
                    lbl_gender.Text = ""
                    lbl_tgl.Text = ""
                    lbl_alamat.Text = ""
                    lbl_telp.Text = ""
                    conn.Close()
                Catch myerror As MySqlException
                    MessageBox.Show("Error: " & myerror.Message)
                Finally
                    conn.Dispose()
                End Try
            End If
        Else
            MessageBox.Show("Nomor pasien sudah terinput.", "Peringatan!", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Function GenerateID() As String
        Dim now As DateTime = Date.Now
        Dim baseID As String = now.ToString("yyMMddHHmmssfff") '15 digit
        Dim rnd As New Random()
        Dim extraDigit As String = rnd.Next(0, 10).ToString() '1 digit tambahan
        Return baseID & extraDigit 'Total 16 digit
    End Function

    Private Sub add_pasien_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        roundCorners(Me)
        lbl_id.Text = GenerateID()

        lbl_tgl.Value = DateTime.Now
    End Sub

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

    Private Sub btn_close_Click(sender As Object, e As EventArgs) Handles btn_close.Click
        Me.Close()
    End Sub

    Private Sub lbl_id_TextChanged(sender As Object, e As EventArgs) Handles lbl_id.TextChanged

    End Sub
End Class