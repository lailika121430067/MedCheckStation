Imports MySql.Data.MySqlClient
Public Class edit_pasien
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
    Private Sub edit_pasien_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        roundCorners(Me)

        readDB()
    End Sub

    Sub readDB()
        Dim tgl As String = Date.Now.ToString("yyyy-MM-dd")
        Dim conn As MySqlConnection
        conn = New MySqlConnection()
        conn.ConnectionString = "server=localhost; user id=root; password=; database=medcheck"

        Dim myCommand As New MySqlCommand
        Dim myAdapter As New MySqlDataAdapter
        Dim myData As New DataTable
        Dim SQL As String
        Try
            conn.Open()
            'SQL = "Select id, nopol, aset, merk, tipe, cc, bahan, tgl_perolehan, tgl_pencatatan, no_bpkb, rangka, mesin, asal, kondisi, harga, opd, status From " + globalVar.bpkb_table + " WHERE no_bpkb='" & globalVar.bpkb_edit & "'"
            SQL = "Select id, nama, identitas_id, gender, lahir, alamat, telp From " + globalVar.pasien_table + " WHERE id='" & globalVar.id_edit & "'"

            myCommand.Connection = conn
            myCommand.CommandText = SQL

            myAdapter.SelectCommand = myCommand
            myAdapter.Fill(myData)

            lbl_nama.Text = myData.Rows(0)("nama").ToString
            lbl_id.Text = myData.Rows(0)("identitas_id").ToString
            lbl_kelamin.Text = myData.Rows(0)("gender").ToString
            lbl_tgl.Text = myData.Rows(0)("lahir").ToString
            lbl_alamat.Text = myData.Rows(0)("alamat").ToString
            lbl_telp.Text = myData.Rows(0)("telp").ToString

            conn.Close()
        Catch myerror As MySqlException
            MessageBox.Show("Error: " & myerror.Message)
        Finally
            conn.Dispose()
        End Try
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
        Dim data As MySqlDataReader

        Dim n_nama As String = lbl_nama.Text
        Dim n_id As String = lbl_id.Text
        Dim n_kelamin As String = lbl_kelamin.Text
        Dim n_tgl As String = lbl_tgl.Text
        Dim n_alamat As String = lbl_alamat.Text
        Dim n_telp As String = lbl_telp.Text

        If n_nama.Trim() = "" Or n_id.Trim() = "" Or n_kelamin.Trim() = "" Or n_tgl.Trim() = "" Or n_alamat.Trim() = "" Or n_telp.Trim() = "" Then
            MessageBox.Show("Kolom informasi harus terisi semua.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        Else
            Try
                conn.Open()
                SQL = "UPDATE " + globalVar.pasien_table + " SET nama=@nama, identitas_id=@identitas, gender=@kelamin, lahir=@lahir, alamat=@alamat, telp=@telp WHERE id='" & globalVar.id_edit & "'"
                myCommand.Parameters.Add("@nama", MySqlDbType.VarChar).Value = n_nama
                myCommand.Parameters.Add("@identitas", MySqlDbType.VarChar).Value = n_id
                myCommand.Parameters.Add("@kelamin", MySqlDbType.VarChar).Value = n_kelamin
                myCommand.Parameters.Add("@lahir", MySqlDbType.VarChar).Value = n_tgl
                myCommand.Parameters.Add("@alamat", MySqlDbType.VarChar).Value = n_alamat
                myCommand.Parameters.Add("@telp", MySqlDbType.VarChar).Value = n_telp

                myCommand.Connection = conn
                myCommand.CommandText = Sql
                myCommand.ExecuteNonQuery()

                globalVar.refresh_data_pasien = True
                conn.Close()

                MessageBox.Show("Data pasien berhasil diedit.", "Result.", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch myerror As MySqlException
                MessageBox.Show("Error: " & myerror.Message)
            Finally
                conn.Dispose()
            End Try
        End If
    End Sub

    Private Sub lbl_kelamin_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lbl_kelamin.SelectedIndexChanged

    End Sub
End Class