Imports System.Globalization
Public Class welcome_page
    Private Sub btn_close_Click(sender As Object, e As EventArgs) Handles btn_close.Click
        Me.Close()
    End Sub

    Private Sub btn_min_Click(sender As Object, e As EventArgs) Handles btn_min.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub

#Region " Move Form "

    ' [ Move Form ]
    '
    ' // Drag and Drop

    Public MoveForm As Boolean
    Public MoveForm_MousePosition As Point

    Public Sub welcome_page_MouseDown(sender As Object, e As MouseEventArgs) Handles _
    MyBase.MouseDown ' Add more handles here (Example: PictureBox1.MouseDown)

        If e.Button = MouseButtons.Left Then
            MoveForm = True
            Me.Cursor = Cursors.NoMove2D
            MoveForm_MousePosition = e.Location
        End If

    End Sub

    Public Sub welcome_page_MouseMove(sender As Object, e As MouseEventArgs) Handles _
    MyBase.MouseMove ' Add more handles here (Example: PictureBox1.MouseMove)

        If MoveForm Then
            Me.Location = Me.Location + (e.Location - MoveForm_MousePosition)
        End If

    End Sub

    Public Sub welcome_page_MouseUp(sender As Object, e As MouseEventArgs) Handles _
    MyBase.MouseUp ' Add more handles here (Example: PictureBox1.MouseUp)

        If e.Button = MouseButtons.Left Then
            MoveForm = False
            Me.Cursor = Cursors.Default
        End If

    End Sub
#End Region

    Private Sub welcome_page_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer_dt.Start()

        uc_home.BringToFront()

        ToolTip1.SetToolTip(btn_home, "Halaman Depan")
        ToolTip1.SetToolTip(btn_login, "Halaman Login")
        ToolTip1.SetToolTip(btn_profil, "Halaman Profil")
    End Sub

    Private Sub Timer_dt_Tick(sender As Object, e As EventArgs) Handles Timer_dt.Tick
        lbl_dt.Text = Date.Now.ToString("dddd, dd MMMM yyyy, HH:mm:ss", New CultureInfo("id-ID"))
    End Sub

    Private Sub btn_login_Click(sender As Object, e As EventArgs) Handles btn_login.Click
        login.Show()
    End Sub

    Private Sub btn_profil_Click(sender As Object, e As EventArgs) Handles btn_profil.Click
        lbl_title.Text = "HALAMAN PROFIL"
        uc_profil.BringToFront()

        btn_home.Image = My.Resources.icons8_dog_house_52px_1
        btn_home.Location = New Point(40, 175)
        btn_home.BackColor = Color.FromArgb(25, 25, 112)

        btn_profil.Image = My.Resources.profil_choose
        btn_profil.Location = New Point(55, 375)
        btn_profil.BackColor = Color.FromArgb(255, 255, 255)

        PictureBox6.Image = My.Resources.about
        PictureBox6.Location = New Point(40, 475)
        PictureBox6.BackColor = Color.FromArgb(25, 25, 112)

        list_focus.Location = New Point(20, 355)
    End Sub

    Private Sub btn_home_Click(sender As Object, e As EventArgs) Handles btn_home.Click
        lbl_title.Text = "HALAMAN DEPAN"
        uc_home.BringToFront()

        btn_home.Image = My.Resources.house_choose
        btn_home.Location = New Point(55, 175)
        btn_home.BackColor = Color.FromArgb(255, 255, 255)

        btn_profil.Image = My.Resources.profil
        btn_profil.Location = New Point(40, 375)
        btn_profil.BackColor = Color.FromArgb(25, 25, 112)

        PictureBox6.Image = My.Resources.about
        PictureBox6.Location = New Point(40, 475)
        PictureBox6.BackColor = Color.FromArgb(25, 25, 112)

        list_focus.Location = New Point(20, 155)
    End Sub

    Private Sub PictureBox6_Click(sender As Object, e As EventArgs) Handles PictureBox6.Click
        lbl_title.Text = "HALAMAN ABOUT US"
        uc_about.BringToFront()

        btn_home.Image = My.Resources.icons8_dog_house_52px_1
        btn_home.Location = New Point(40, 175)
        btn_home.BackColor = Color.FromArgb(25, 25, 112)

        btn_profil.Image = My.Resources.profil
        btn_profil.Location = New Point(40, 375)
        btn_profil.BackColor = Color.FromArgb(25, 25, 112)

        PictureBox6.Image = My.Resources.about_choose
        PictureBox6.Location = New Point(55, 475)
        PictureBox6.BackColor = Color.FromArgb(255, 255, 255)

        list_focus.Location = New Point(20, 455)
    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click

    End Sub

    Private Sub Label8_Click(sender As Object, e As EventArgs) Handles Label8.Click

    End Sub

    Private Sub uc_about_Load(sender As Object, e As EventArgs) Handles uc_about.Load

    End Sub
End Class
