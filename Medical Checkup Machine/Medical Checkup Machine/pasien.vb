Imports MySql.Data.MySqlClient
Imports ClosedXML.Excel
Imports System.IO
Public Class pasien
    Dim start_search As Boolean = False
    Dim halaman_now As Integer = 1
    Dim halaman_total As Integer = 10
    Private Sub download_Click(sender As Object, e As EventArgs) Handles download.Click
        add_pasien.Show()
    End Sub

    Private Sub pasien_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        totalBaris()
        readDB()

        Timer1.Start()
        globalVar.refresh_data_pasien = True ' langsung di refresh supaya index kolom di datagrid kembali ke awal, jika tidak index 0 ada di button edit
    End Sub

    Sub totalBaris()
        Dim conn As MySqlConnection
        conn = New MySqlConnection()
        conn.ConnectionString = "server=localhost; user id=root; password=; database=medcheck"

        Dim myCommand As New MySqlCommand
        Dim myAdapter As New MySqlDataAdapter
        Dim myData As New DataTable
        Dim SQL As String

        Try
            conn.Open()
            SQL = "Select id FROM " + globalVar.pasien_table + ""
            myCommand.Connection = conn
            myCommand.CommandText = SQL

            myAdapter.SelectCommand = myCommand
            myAdapter.Fill(myData)

            halaman_total = myData.Rows.Count / 100
            'lbl_halaman.Text = halaman_total

            conn.Close()
        Catch myerror As MySqlException
            MessageBox.Show("Error: " & myerror.Message)
        Finally
            conn.Dispose()
        End Try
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
            SQL = "Select id, nama, identitas_id, gender, lahir, alamat, telp, id From " + globalVar.pasien_table + " ORDER BY id DESC LIMIT " + ((halaman_now - 1) * 100).ToString + ", 100"

            myCommand.Connection = conn
            myCommand.CommandText = SQL

            myAdapter.SelectCommand = myCommand
            myAdapter.Fill(myData)

            dtg_pasien.DataSource = myData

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
                .Columns.Add(btn_edit)
                .Columns.Add(btn_hapus)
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
                    dtg_pasien.Rows(index).Cells(0).Value = (((halaman_now - 1) * 100) + index + 1).ToString
                Next
            End If

            dtg_pasien.Columns(7).Visible = False 'kolom ID di sembunyikan
        Catch myerror As MySqlException
            MessageBox.Show("Error: " & myerror.Message)
        Finally
            conn.Dispose()
        End Try
    End Sub

    Dim indexKolomID As Integer = 7
    Private Sub dtg_pasien_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dtg_pasien.CellContentClick
        'MsgBox("Kolom ke: " & e.ColumnIndex.ToString)
        If e.ColumnIndex = 8 Then
            globalVar.id_edit = dtg_pasien.Rows(e.RowIndex).Cells(indexKolomID).Value.ToString
            edit_pasien.Show()
        ElseIf e.ColumnIndex = 9 Then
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
                    SQL = "DELETE FROM " + globalVar.pasien_table + " WHERE id= '" & dtg_pasien.Rows(e.RowIndex).Cells(indexKolomID).Value.ToString & "'"

                    myCommand.Connection = conn
                    myCommand.CommandText = SQL
                    myCommand.ExecuteNonQuery()

                    globalVar.refresh_data_pasien = True
                    MessageBox.Show("Pasien dengan ID " & dtg_pasien.Rows(e.RowIndex).Cells(2).Value.ToString & " telah terhapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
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

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If globalVar.refresh_data_pasien = True Then
            Dim del As New DataTable
            del.Clear()
            dtg_pasien.DataSource = del
            dtg_pasien.DataSource = Nothing
            dtg_pasien.Columns.Clear()

            totalBaris()
            readDB()

            globalVar.refresh_data_pasien = False
            start_search = True
        End If
    End Sub

    Private Sub selanjutnya_Click(sender As Object, e As EventArgs) Handles selanjutnya.Click
        halaman_now += 1
        If halaman_now > halaman_total + 1 Then
            halaman_now = halaman_total + 1
        End If
        lbl_halaman.Text = halaman_now

        Dim del As New DataTable
        del.Clear()
        dtg_pasien.DataSource = del
        dtg_pasien.DataSource = Nothing
        dtg_pasien.Columns.Clear()
        readDB()
    End Sub

    Private Sub sebelumnya_Click(sender As Object, e As EventArgs) Handles sebelumnya.Click
        halaman_now -= 1
        If halaman_now < 1 Then
            halaman_now = 1
        End If
        lbl_halaman.Text = halaman_now

        Dim del As New DataTable
        del.Clear()
        dtg_pasien.DataSource = del
        dtg_pasien.DataSource = Nothing
        dtg_pasien.Columns.Clear()
        readDB()
    End Sub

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
                    .Columns.Add(btn_edit)
                    .Columns.Add(btn_hapus)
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
                        dtg_pasien.Rows(index).Cells(0).Value = (((halaman_now - 1) * 100) + index + 1).ToString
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

    Private Sub all_Click(sender As Object, e As EventArgs) Handles all.Click
        Dim del As New DataTable
        del.Clear()
        dtg_pasien.DataSource = del
        dtg_pasien.DataSource = Nothing
        dtg_pasien.Columns.Clear()
        readDBAll()
    End Sub

    Sub readDBAll()
        Dim conn As MySqlConnection
        conn = New MySqlConnection()
        conn.ConnectionString = "server=localhost; user id=root; password=; database=medcheck"

        Dim myCommand As New MySqlCommand
        Dim myAdapter As New MySqlDataAdapter
        Dim myData As New DataTable
        Dim SQL As String
        Try
            conn.Open()
            SQL = "Select id, nama, identitas_id, gender, lahir, alamat, telp, id From " + globalVar.pasien_table + " ORDER BY id DESC"

            myCommand.Connection = conn
            myCommand.CommandText = SQL

            myAdapter.SelectCommand = myCommand
            myAdapter.Fill(myData)

            dtg_pasien.DataSource = myData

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
                .Columns.Add(btn_edit)
                .Columns.Add(btn_hapus)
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
                    dtg_pasien.Rows(index).Cells(0).Value = (((halaman_now - 1) * 100) + index + 1).ToString
                Next
            End If

            dtg_pasien.Columns(7).Visible = False 'kolom ID di sembunyikan
        Catch myerror As MySqlException
            MessageBox.Show("Error: " & myerror.Message)
        Finally
            conn.Dispose()
        End Try
    End Sub

    Private Sub btn_print_Click(sender As Object, e As EventArgs) Handles btn_print.Click
        ' Sembunyikan dua kolom terakhir
        Dim totalKolom As Integer = dtg_pasien.Columns.Count

        If totalKolom >= 2 Then
            dtg_pasien.Columns(totalKolom - 1).Visible = False
            dtg_pasien.Columns(totalKolom - 2).Visible = False
        End If

        ' Cetak pakai PrintPreviewDialog (atau langsung Print)
        PrintDocument1.DefaultPageSettings.Landscape = True
        PrintPreviewDialog1.Document = PrintDocument1
        PrintPreviewDialog1.ShowDialog()

        ' Tampilkan kembali kolom yang disembunyikan
        If totalKolom >= 2 Then
            dtg_pasien.Columns(totalKolom - 1).Visible = True
            dtg_pasien.Columns(totalKolom - 2).Visible = True
        End If
    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage
        ' --- Pengaturan awal ---
        Dim y As Integer = e.MarginBounds.Top
        Dim x As Integer = e.MarginBounds.Left
        Dim headerFont As New Font("Arial", 10, FontStyle.Bold)
        Dim cellFont As New Font("Arial", 10)

        ' Format untuk merapikan teks di dalam sel
        Dim format As New StringFormat()
        format.LineAlignment = StringAlignment.Center
        format.Trimming = StringTrimming.EllipsisCharacter
        ' PENTING: Mencegah teks turun baris di dalam sel
        format.FormatFlags = StringFormatFlags.NoWrap

        ' --- Cetak Header ---
        Dim currentX As Integer = x
        Dim headerHeight As Integer = dtg_pasien.ColumnHeadersHeight
        For Each col As DataGridViewColumn In dtg_pasien.Columns
            If col.Visible Then
                Dim headerRect As New Rectangle(currentX, y, col.Width, headerHeight)
                e.Graphics.DrawString(col.HeaderText, headerFont, Brushes.Black, headerRect, format)
                currentX += col.Width
            End If
        Next
        y += headerHeight

        ' --- Cetak Isi Baris ---
        For Each row As DataGridViewRow In dtg_pasien.Rows
            If Not row.IsNewRow Then
                currentX = x
                Dim cellHeight As Integer = row.Height

                For Each cell As DataGridViewCell In row.Cells
                    If cell.Visible Then
                        Dim cellRect As New Rectangle(currentX, y, cell.OwningColumn.Width, cellHeight)
                        Dim textToPrint As String = ""

                        If cell.Value IsNot Nothing Then
                            ' --- PERBAIKAN UTAMA ADA DI SINI ---
                            ' Jika ini adalah kolom "Tanggal Lahir", format nilainya
                            If cell.OwningColumn.HeaderText = "Tanggal Lahir" Then
                                textToPrint = Convert.ToDateTime(cell.Value).ToString("dd/MM/yyyy")
                            Else
                                ' Untuk kolom lain, cukup jadikan string biasa
                                textToPrint = cell.Value.ToString()
                            End If
                        End If

                        ' Gambar teks yang sudah diformat
                        e.Graphics.DrawString(textToPrint, cellFont, Brushes.Black, cellRect, format)
                        currentX += cell.OwningColumn.Width
                    End If
                Next
                y += cellHeight
            End If
        Next
    End Sub

    Private Sub btn_excell_Click(sender As Object, e As EventArgs) Handles btn_excell.Click
        SaveAs_ClosedXML()
    End Sub

    'untuk menggunakan library ClosedXML, terlebih dahulu install/download ClosedXML dari 
    'Project -> Manage Nuget Package -> Browse CLosedXML -> Install
    Private Sub SaveAs_ClosedXML()
        Dim saveFileDialog As New SaveFileDialog()
        saveFileDialog.Filter = "(*.xlsx)|*.xlsx|(*.xls)|*.xls|All files (*.*)|*.*"
        saveFileDialog.FilterIndex = 0
        saveFileDialog.RestoreDirectory = True
        saveFileDialog.CreatePrompt = True
        saveFileDialog.Title = "Export Excel File To"
        If saveFileDialog.ShowDialog() = DialogResult.OK Then
            Dim fileandlocateFIle As Stream
            fileandlocateFIle = saveFileDialog.OpenFile()

            Dim dt As New DataTable()
            Dim col As Integer
            'Adding the Columns.
            For Each column As DataGridViewColumn In dtg_pasien.Columns
                If col < 7 Then 'header tanpa tombol edit dan hapus
                    dt.Columns.Add(column.HeaderText, column.ValueType)
                End If

                col += 1
            Next

            'Adding the Rows.
            For Each row As DataGridViewRow In dtg_pasien.Rows
                dt.Rows.Add()
                For Each cell As DataGridViewCell In row.Cells
                    If cell.ColumnIndex < 7 Then 'kolom tanpa tombol edit dan hapus
                        dt.Rows(dt.Rows.Count - 1)(cell.ColumnIndex) = cell.Value.ToString()
                    End If
                Next
            Next

            'Exporting to Excel.
            Using wb As New XLWorkbook()
                wb.Worksheets.Add(dt, "Data Pasien")

                'wb.Cell("A1").Value = "Excelasoft Solutions"
                'wb.Cell("A1").Style.Font.Bold = True
                'wb.Cell("A2").Value = "G-110, Shagun Arcade,Near Oberoi Mall,Malad (East),Mumbai 400097"

                'Set the color of Header Row.
                'A resembles First Column while C resembles Third column.
                'wb.Worksheet(1).Cells("A1:C1").Style.Fill.BackgroundColor = XLColor.DarkGreen
                For i As Integer = 1 To dt.Rows.Count

                    'A resembles First Column while C resembles Third column.
                    'Header row is at Position 1 and hence First row starts from Index 2.
                    Dim cellRange As String = String.Format("A{0}:C{0}", i + 1)

                    'If i Mod 2 <> 0 Then
                    '    wb.Worksheet(1).Cells(cellRange).Style.Fill.BackgroundColor = XLColor.GreenYellow
                    'Else
                    '    wb.Worksheet(1).Cells(cellRange).Style.Fill.BackgroundColor = XLColor.Yellow
                    'End If
                Next
                'Adjust widths of Columns.
                wb.Worksheet(1).Columns().AdjustToContents()

                'Save the Excel file.
                wb.SaveAs(fileandlocateFIle)
            End Using
        End If
    End Sub

    Private Sub dtg_pasien_CellMouseDoubleClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dtg_pasien.CellMouseDoubleClick
        If e.RowIndex = -1 Then
            Return
        End If
        globalVar.id_lihat_pasien = dtg_pasien.Rows(e.RowIndex).Cells(2).Value.ToString
        lihat_data_pasien.Show()
    End Sub

    Private Sub PrintPreviewDialog1_Load(sender As Object, e As EventArgs) Handles PrintPreviewDialog1.Load

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub lbl_title_Click(sender As Object, e As EventArgs) Handles lbl_title.Click

    End Sub
End Class
