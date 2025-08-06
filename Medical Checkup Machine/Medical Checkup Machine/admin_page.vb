Imports MySql.Data.MySqlClient

Public Class admin_page
    ' [ Move Form ]
    '
    ' // Drag and Drop

    Public MoveForm As Boolean
    Public MoveForm_MousePosition As Point

    Public Sub admin_page_MouseDown(sender As Object, e As MouseEventArgs) Handles _
    MyBase.MouseDown ' Add more handles here (Example: PictureBox1.MouseDown)

        If e.Button = MouseButtons.Left Then
            MoveForm = True
            Me.Cursor = Cursors.NoMove2D
            MoveForm_MousePosition = e.Location
        End If

    End Sub

    Public Sub admin_page_MouseMove(sender As Object, e As MouseEventArgs) Handles _
    MyBase.MouseMove ' Add more handles here (Example: PictureBox1.MouseMove)

        If MoveForm Then
            Me.Location = Me.Location + (e.Location - MoveForm_MousePosition)
        End If

    End Sub

    Public Sub admin_page_MouseUp(sender As Object, e As MouseEventArgs) Handles _
    MyBase.MouseUp ' Add more handles here (Example: PictureBox1.MouseUp)

        If e.Button = MouseButtons.Left Then
            MoveForm = False
            Me.Cursor = Cursors.Default
        End If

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

    Dim start_search As Boolean = False
    Private Sub admin_page_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        roundCorners(Me)
        readDB()

        Timer1.Start()
        globalVar.refresh_data_operator = True ' langsung di refresh supaya index kolom di datagrid kembali ke awal, jika tidak index 0 ada di button edit
    End Sub

    Sub readDB()
        Dim conn As MySqlConnection
        conn = New MySqlConnection()
        conn.ConnectionString = "server=localhost; user id=root; password=; database=medcheck"

        Dim myCommand As New MySqlCommand
        Dim myAdapter As New MySqlDataAdapter
        Dim myData As New DataTable
        Dim SQL As String
        Try
            conn.Open()
            SQL = "Select id, user, pass, id From " + globalVar.user_table + " WHERE user <> 'top_admin' ORDER BY id DESC"

            myCommand.Connection = conn
            myCommand.CommandText = SQL

            myAdapter.SelectCommand = myCommand
            myAdapter.Fill(myData)

            dtg_operator.DataSource = myData

            Dim btn_hapus As New DataGridViewButtonColumn()
            btn_hapus.HeaderText = ""
            btn_hapus.Text = "Hapus"
            btn_hapus.Name = "btn_hapus"
            btn_hapus.UseColumnTextForButtonValue = True

            Dim btn_edit As New DataGridViewButtonColumn()
            btn_edit.HeaderText = ""
            btn_edit.Text = "Edit"
            btn_edit.Name = "btn_edit"
            btn_edit.UseColumnTextForButtonValue = True
            With dtg_operator
                .RowHeadersVisible = False
                .Columns(0).HeaderCell.Value = "No."
                .Columns(1).HeaderCell.Value = "Username"
                .Columns(2).HeaderCell.Value = "Password"
                .Columns(3).HeaderCell.Value = "ID"
                .Columns.Add(btn_edit)
                .Columns.Add(btn_hapus)
            End With

            With dtg_operator.ColumnHeadersDefaultCellStyle
                .Alignment = DataGridViewContentAlignment.MiddleCenter
                .BackColor = Color.MidnightBlue
                .ForeColor = Color.White
            End With

            dtg_operator.Columns(0).Width = 40
            dtg_operator.Columns(1).Width = 200
            dtg_operator.Columns(2).Width = 250
            dtg_operator.Columns(3).Width = 40

            conn.Close()

            If dtg_operator.RowCount - 1 >= 0 Then
                For index As Integer = 0 To dtg_operator.RowCount - 1
                    dtg_operator.Rows(index).Cells(0).Value = (index + 1).ToString
                Next
            End If

            dtg_operator.Columns(3).Visible = False 'kolom ID di sembunyikan
        Catch myerror As MySqlException
            MessageBox.Show("Error: " & myerror.Message)
        Finally
            conn.Dispose()
        End Try
    End Sub

    Private Sub btn_close_Click(sender As Object, e As EventArgs) Handles btn_close.Click
        Me.Close()
    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim y As Integer = 20
        Dim x As Integer = 20

        ' Cetak header
        For Each col As DataGridViewColumn In dtg_operator.Columns
            If col.Visible Then
                e.Graphics.DrawString(col.HeaderText, New Font("Arial", 10, FontStyle.Bold), Brushes.Black, x, y)
                x += col.Width
            End If
        Next

        y += 30
        x = 20

        ' Cetak isi baris
        For Each row As DataGridViewRow In dtg_operator.Rows
            If Not row.IsNewRow Then
                For Each cell As DataGridViewCell In row.Cells
                    If cell.Visible Then
                        e.Graphics.DrawString(cell.Value?.ToString(), New Font("Arial", 10), Brushes.Black, x, y)
                        x += cell.OwningColumn.Width
                    End If
                Next
                y += 25
                x = 20
            End If
        Next
    End Sub

    Private Sub PrintPreviewDialog1_Load(sender As Object, e As EventArgs) Handles PrintPreviewDialog1.Load

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If globalVar.refresh_data_operator = True Then
            Dim del As New DataTable
            del.Clear()
            dtg_operator.DataSource = del
            dtg_operator.DataSource = Nothing
            dtg_operator.Columns.Clear()

            readDB()

            globalVar.refresh_data_operator = False
            start_search = True
        End If
    End Sub

    Private Sub search_OnTextChange(sender As Object, e As EventArgs) Handles search.OnTextChange
        If start_search = True Then
            Dim del As New DataTable
            del.Clear()
            dtg_operator.DataSource = del
            dtg_operator.DataSource = Nothing
            dtg_operator.Columns.Clear()

            Dim conn As MySqlConnection
            conn = New MySqlConnection()
            conn.ConnectionString = "server=localhost; user id=root; password=; database=medcheck"

            Dim myCommand As New MySqlCommand
            Dim myAdapter As New MySqlDataAdapter
            Dim myData As New DataTable
            Dim SQL As String
            Try
                conn.Open()
                SQL = "Select id, user, pass, id From " + globalVar.user_table + " WHERE user <> 'top_admin' AND CONCAT(user, pass) like '%" & search.text & "%'  ORDER BY id DESC"

                myCommand.Connection = conn
                myCommand.CommandText = SQL

                myAdapter.SelectCommand = myCommand
                myAdapter.Fill(myData)

                dtg_operator.DataSource = myData

                Dim btn_hapus As New DataGridViewButtonColumn()
                btn_hapus.HeaderText = ""
                btn_hapus.Text = "Hapus"
                btn_hapus.Name = "btn_hapus"
                btn_hapus.UseColumnTextForButtonValue = True

                Dim btn_edit As New DataGridViewButtonColumn()
                btn_edit.HeaderText = ""
                btn_edit.Text = "Edit"
                btn_edit.Name = "btn_edit"
                btn_edit.UseColumnTextForButtonValue = True
                With dtg_operator
                    .RowHeadersVisible = False
                    .Columns(0).HeaderCell.Value = "No."
                    .Columns(1).HeaderCell.Value = "Username"
                    .Columns(2).HeaderCell.Value = "Password"
                    .Columns(3).HeaderCell.Value = "ID"
                    .Columns.Add(btn_edit)
                    .Columns.Add(btn_hapus)
                End With

                With dtg_operator.ColumnHeadersDefaultCellStyle
                    .Alignment = DataGridViewContentAlignment.MiddleCenter
                    .BackColor = Color.MidnightBlue
                    .ForeColor = Color.White
                End With

                dtg_operator.Columns(0).Width = 40
                dtg_operator.Columns(1).Width = 200
                dtg_operator.Columns(2).Width = 250
                dtg_operator.Columns(3).Width = 40

                conn.Close()

                If dtg_operator.RowCount - 1 >= 0 Then
                    For index As Integer = 0 To dtg_operator.RowCount - 1
                        dtg_operator.Rows(index).Cells(0).Value = (index + 1).ToString
                    Next
                End If

                dtg_operator.Columns(3).Visible = False 'kolom ID di sembunyikan
            Catch myerror As MySqlException
                MessageBox.Show("Error: " & myerror.Message)
            Finally
                conn.Dispose()
            End Try
        End If
    End Sub

    Private Sub btn_logout_Click(sender As Object, e As EventArgs) Handles btn_logout.Click
        welcome_page.Show()
        Me.Close()
    End Sub

    Dim edit_id As Integer = 0
    Private Sub dtg_operator_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dtg_operator.CellContentClick
        'MsgBox("Kolom ke: " & e.ColumnIndex.ToString)
        If e.ColumnIndex = 4 Then
            edit_id = dtg_operator.Rows(e.RowIndex).Cells(3).Value.ToString
            lbl_user_edit.Enabled = True
            lbl_pass_edit.Enabled = True
            btn_edit.Enabled = True
            lbl_user_edit.Text = dtg_operator.Rows(e.RowIndex).Cells(1).Value.ToString
            lbl_pass_edit.Text = dtg_operator.Rows(e.RowIndex).Cells(2).Value.ToString
        ElseIf e.ColumnIndex = 5 Then
            Dim result = MessageBox.Show("Anda yakin akan menghapus data ini?", "Konfirmasi!", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.No Then
                MessageBox.Show("Hapus data dibatalkan.", "Peringatan!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ElseIf result = DialogResult.Yes Then
                Dim conn As MySqlConnection
                conn = New MySqlConnection()
                conn.ConnectionString = "server=localhost; user id=root; password=; database=medcheck"

                Dim myCommand As New MySqlCommand
                Dim SQL As String

                Try
                    conn.Open()
                    SQL = "DELETE FROM " + globalVar.user_table + " WHERE id= '" & dtg_operator.Rows(e.RowIndex).Cells(3).Value.ToString & "'"

                    myCommand.Connection = conn
                    myCommand.CommandText = SQL
                    myCommand.ExecuteNonQuery()

                    globalVar.refresh_data_operator = True
                    MessageBox.Show("Operator dengan User " & dtg_operator.Rows(e.RowIndex).Cells(1).Value.ToString & " telah terhapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    'MsgBox("Data terhapus!")
                    conn.Close()

                Catch myerror As MySqlException
                    MessageBox.Show("Error: " & myerror.Message)
                Finally
                    conn.Dispose()
                End Try
            End If
        End If
    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub

    Private Sub lbl_id_TextChanged(sender As Object, e As EventArgs) Handles lbl_pass.TextChanged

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
        Try
            conn.Open()
            SQL = "Select * From " + globalVar.user_table + " WHERE user='" & lbl_user.Text & "'"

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
            Dim n_user As String = lbl_user.Text
            Dim n_pass As String = lbl_pass.Text

            If n_user.Trim() = "" Or n_pass.Trim() = "" Then
                MessageBox.Show("Kolom informasi harus terisi semua.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            Else
                Try
                    conn.Open()
                    SQL = "INSERT INTO " + globalVar.user_table + " (user, pass) VALUES (@user, @pass)"
                    myCommand.Parameters.Add("@user", MySqlDbType.VarChar).Value = n_user
                    myCommand.Parameters.Add("@pass", MySqlDbType.VarChar).Value = n_pass

                    myCommand.Connection = conn
                    myCommand.CommandText = SQL
                    myCommand.ExecuteNonQuery()

                    globalVar.refresh_data_operator = True
                    MessageBox.Show("Operator ditambahkan.", "Berhasil.", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    lbl_user.Text = ""
                    lbl_pass.Text = ""
                    conn.Close()
                Catch myerror As MySqlException
                    MessageBox.Show("Error: " & myerror.Message)
                Finally
                    conn.Dispose()
                End Try
            End If
        Else
            MessageBox.Show("User Operator sudah terinput.", "Peringatan!", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub btn_edit_Click(sender As Object, e As EventArgs) Handles btn_edit.Click
        Dim conn As MySqlConnection
        conn = New MySqlConnection()
        conn.ConnectionString = "server=localhost; user id=root; password=; database=medcheck"

        Dim myAdapter As New MySqlDataAdapter
        Dim myCommand As New MySqlCommand
        Dim SQL As String
        Dim data As MySqlDataReader

        Dim n_user As String = lbl_user_edit.Text
        Dim n_pass As String = lbl_pass_edit.Text

        If n_user.Trim() = "" Or n_pass.Trim() = "" Then
            MessageBox.Show("Kolom informasi harus terisi semua.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        Else
            Try
                conn.Open()
                SQL = "UPDATE " + globalVar.user_table + " SET user=@user, pass=@pass WHERE id='" & edit_id & "'"
                myCommand.Parameters.Add("@user", MySqlDbType.VarChar).Value = n_user
                myCommand.Parameters.Add("@pass", MySqlDbType.VarChar).Value = n_pass

                myCommand.Connection = conn
                myCommand.CommandText = SQL
                myCommand.ExecuteNonQuery()

                globalVar.refresh_data_operator = True
                MessageBox.Show("Operator berhasil di edit.", "Berhasil.", MessageBoxButtons.OK, MessageBoxIcon.Information)
                lbl_user.Text = ""
                lbl_pass.Text = ""
                lbl_user_edit.Enabled = False
                lbl_pass_edit.Enabled = False
                btn_edit.Enabled = False
                edit_id = 0
                conn.Close()
            Catch myerror As MySqlException
                MessageBox.Show("Error: " & myerror.Message)
            Finally
                conn.Dispose()
            End Try
        End If
    End Sub

    Private Sub TabPage2_Click(sender As Object, e As EventArgs) Handles TabPage2.Click

    End Sub
End Class