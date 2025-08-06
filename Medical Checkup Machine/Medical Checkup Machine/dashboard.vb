Imports System.Globalization
Public Class dashboard
    Private Sub btn_close_Click(sender As Object, e As EventArgs) Handles btn_close.Click
        keluar()
    End Sub

    Private Sub logout_Click(sender As Object, e As EventArgs) Handles logout.Click
        keluar()
    End Sub

    Sub keluar()
        welcome_page.Show()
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

    Public Sub dashboard_MouseDown(sender As Object, e As MouseEventArgs) Handles _
    MyBase.MouseDown ' Add more handles here (Example: PictureBox1.MouseDown)

        If e.Button = MouseButtons.Left Then
            MoveForm = True
            Me.Cursor = Cursors.NoMove2D
            MoveForm_MousePosition = e.Location
        End If

    End Sub

    Public Sub dashboard_MouseMove(sender As Object, e As MouseEventArgs) Handles _
    MyBase.MouseMove ' Add more handles here (Example: PictureBox1.MouseMove)

        If MoveForm Then
            Me.Location = Me.Location + (e.Location - MoveForm_MousePosition)
        End If

    End Sub

    Public Sub dashboard_MouseUp(sender As Object, e As MouseEventArgs) Handles _
    MyBase.MouseUp ' Add more handles here (Example: PictureBox1.MouseUp)

        If e.Button = MouseButtons.Left Then
            MoveForm = False
            Me.Cursor = Cursors.Default
        End If

    End Sub

    Private Sub dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer_dt.Start()
        Pasien1.BringToFront()

        ToolTip1.SetToolTip(btn_pasien, "Data Pasien")
        ToolTip1.SetToolTip(btn_periksa, "Periksa Pasien")
    End Sub

    Private Sub Timer_dt_Tick(sender As Object, e As EventArgs) Handles Timer_dt.Tick
        lbl_dt.Text = Date.Now.ToString("dddd, dd MMMM yyyy, HH:mm:ss", New CultureInfo("id-ID"))
    End Sub

    Private Sub btn_periksa_Click(sender As Object, e As EventArgs) Handles btn_periksa.Click
        Pemeriksaan1.BringToFront()

        btn_pasien.Image = My.Resources.pasien
        btn_pasien.Location = New Point(40, 175)
        btn_pasien.BackColor = Color.FromArgb(25, 25, 112)

        btn_periksa.Image = My.Resources.periksa_choose
        btn_periksa.Location = New Point(55, 275)
        btn_periksa.BackColor = Color.FromArgb(255, 255, 255)

        list_focus.Location = New Point(20, 255)
    End Sub

    Private Sub btn_pasien_Click(sender As Object, e As EventArgs) Handles btn_pasien.Click
        Pasien1.BringToFront()

        btn_pasien.Image = My.Resources.pasien_choose
        btn_pasien.Location = New Point(55, 175)
        btn_pasien.BackColor = Color.FromArgb(255, 255, 255)

        btn_periksa.Image = My.Resources.periksa
        btn_periksa.Location = New Point(40, 275)
        btn_periksa.BackColor = Color.FromArgb(25, 25, 112)

        list_focus.Location = New Point(20, 155)
    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub

    Private Sub Pemeriksaan1_Load(sender As Object, e As EventArgs) Handles Pemeriksaan1.Load

    End Sub
#End Region
End Class