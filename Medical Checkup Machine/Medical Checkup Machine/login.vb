Imports MySql.Data.MySqlClient
Public Class login
#Region " Move Form "

    ' [ Move Form ]
    '
    ' // Drag and Drop

    Public MoveForm As Boolean
    Public MoveForm_MousePosition As Point

    Public Sub login_MouseDown(sender As Object, e As MouseEventArgs) Handles _
    MyBase.MouseDown ' Add more handles here (Example: PictureBox1.MouseDown)

        If e.Button = MouseButtons.Left Then
            MoveForm = True
            Me.Cursor = Cursors.NoMove2D
            MoveForm_MousePosition = e.Location
        End If

    End Sub

    Public Sub login_MouseMove(sender As Object, e As MouseEventArgs) Handles _
    MyBase.MouseMove ' Add more handles here (Example: PictureBox1.MouseMove)

        If MoveForm Then
            Me.Location = Me.Location + (e.Location - MoveForm_MousePosition)
        End If

    End Sub

    Public Sub login_MouseUp(sender As Object, e As MouseEventArgs) Handles _
    MyBase.MouseUp ' Add more handles here (Example: PictureBox1.MouseUp)

        If e.Button = MouseButtons.Left Then
            MoveForm = False
            Me.Cursor = Cursors.Default
        End If

    End Sub
#End Region

    Private Sub btn_close_Click(sender As Object, e As EventArgs) Handles btn_close.Click
        Me.Close()
    End Sub

    Private Sub login_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub login_Deactivate(sender As Object, e As EventArgs) Handles Me.Deactivate
        'Me.Close()
    End Sub

    Private Sub BunifuCustomLabel1_Click(sender As Object, e As EventArgs) Handles BunifuCustomLabel1.Click

    End Sub

    Private Sub btn_login_Click(sender As Object, e As EventArgs) Handles btn_login.Click
        log_in()
    End Sub

    Sub log_in()
        If username.Text.Length > 0 And password.Text.Length > 0 Then
            Dim conn As MySqlConnection
            conn = New MySqlConnection
            conn.ConnectionString = "server=localhost; user id=root; password= ; database=medcheck"
            Try
                conn.Open()
            Catch ex As Exception
                MsgBox("Ada kesalahan dalam koneksi database")
            End Try
            Dim myAdapter As New MySqlDataAdapter

            Dim sqlQuery = "SELECT * FROM user_table WHERE user='" + username.Text + "' AND pass='" + password.Text + "'"
            Dim myCommand As New MySqlCommand
            myCommand.Connection = conn
            myCommand.CommandText = sqlQuery

            myAdapter.SelectCommand = myCommand
            Dim myData As MySqlDataReader
            myData = myCommand.ExecuteReader()

            If myData.HasRows = 0 Then
                MessageBox.Show("Username atau Password salah!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Error)
                'MsgBox("Username atau Password salah !", MsgBoxStyle.Exclamation, "Error Login")
                username.Text = ""
                password.Text = ""
            Else
                MsgBox("Login berhasil, Selamat datang " & username.Text & "!", MsgBoxStyle.Information, "Login Berhasil")
                If username.Text = "top_admin" Then
                    admin_page.Show()  ' Arahkan ke halaman khusus
                Else
                    dashboard.Show()
                End If
                username.Text = ""
                password.Text = ""
                'dashboard.Show()
                welcome_page.Hide()
                Me.Close()
            End If
        Else
            MessageBox.Show("Username atau Password tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub password_OnValueChanged(sender As Object, e As EventArgs) Handles password.OnValueChanged
        password.isPassword = True
    End Sub

    Private Sub password_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles password.KeyPress
        If e.KeyChar = Chr(13) Then 'Chr(13) is the Enter Key
            log_in()
        End If
    End Sub
End Class