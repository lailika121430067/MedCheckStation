Imports System.IO
Imports ClosedXML.Excel
Imports MySql.Data.MySqlClient
Public Class lihat_data_pasien
    Private Sub btn_close_Click(sender As Object, e As EventArgs) Handles btn_close.Click
        Me.Close()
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

    Private Sub lihat_data_pasien_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        roundCorners(Me)

        readDB()
    End Sub

    'Private Sub lihat_data_pasien_Deactivate(sender As Object, e As EventArgs) Handles Me.Deactivate
    '    Me.Close()
    'End Sub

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
            SQL = "Select id, identitas_id, dt, heartrate, saturasi, suhu, tekanan, tinggi, berat, imt, kadar_lemak, status_gizi, id From " + globalVar.data_table + " WHERE identitas_id='" & globalVar.id_lihat_pasien & "' ORDER BY id DESC"

            myCommand.Connection = conn
            myCommand.CommandText = SQL

            myAdapter.SelectCommand = myCommand
            myAdapter.Fill(myData)

            dtg_riwayat.DataSource = myData

            ' --- SETUP CHART ---
            Chart1.Series.Clear()
            Chart1.Titles.Clear()
            Chart1.ChartAreas.Clear()
            Chart1.Legends.Clear()

            ' Tambahkan Area Utama
            Chart1.ChartAreas.Add("Utama")

            ' Smooth rendering
            Chart1.AntiAliasing = DataVisualization.Charting.AntiAliasingStyles.All
            Chart1.TextAntiAliasingQuality = Drawing.Text.TextRenderingHint.AntiAlias

            ' Atur zoom, scroll, dan format
            With Chart1.ChartAreas("Utama")
                .AxisX.MajorGrid.LineColor = Color.LightGray
                .AxisY.MajorGrid.LineColor = Color.LightGray
                .AxisX.LabelStyle.Format = "dd-MM"
                .CursorX.IsUserEnabled = True
                .CursorX.IsUserSelectionEnabled = True
                .AxisX.ScaleView.Zoomable = True
                .AxisX.ScrollBar.IsPositionedInside = True
                .CursorY.IsUserEnabled = True
                .CursorY.IsUserSelectionEnabled = True
                .AxisY.ScaleView.Zoomable = True
                .AxisY.ScrollBar.IsPositionedInside = True
                .AxisX.Title = "Tanggal Pemeriksaan"
                .AxisY.Title = "Nilai Sensor"
            End With

            ' Tambahkan Judul Chart
            Chart1.Titles.Add("Grafik Pemeriksaan Pasien")

            ' Tambahkan Legend di bawah
            Dim legend As New DataVisualization.Charting.Legend()
            legend.Docking = DataVisualization.Charting.Docking.Bottom
            legend.Alignment = StringAlignment.Center
            legend.LegendStyle = DataVisualization.Charting.LegendStyle.Row
            Chart1.Legends.Add(legend)

            ' --- KOLOM SENSOR YANG DITAMPILKAN (Kecuali ID dan Identitas) ---
            Dim kolomSensor As String() = {"heartrate", "saturasi", "suhu", "tekanan", "tinggi", "berat", "imt", "kadar_lemak"}

            ' --- LOOP TIAP SENSOR UNTUK BUAT SERIES ---
            For Each namaSensor As String In kolomSensor
                Dim seri As New DataVisualization.Charting.Series(namaSensor)
                seri.ChartType = DataVisualization.Charting.SeriesChartType.Point ' Lebih halus dari Line
                seri.BorderWidth = 2
                seri.XValueType = DataVisualization.Charting.ChartValueType.DateTime
                seri.LegendText = namaSensor
                seri.IsVisibleInLegend = True
                seri.ToolTip = "#SERIESNAME pada #VALX: #VALY" ' Tooltip saat hover

                ' Tambahkan titik-titik datanya
                For Each row As DataGridViewRow In dtg_riwayat.Rows
                    If Not row.IsNewRow Then
                        Try
                            ' Kolom ke-2 = dt (tanggal pemeriksaan)
                            Dim tgl_ As Date = Convert.ToDateTime(row.Cells(2).Value)
                            Dim nilai As Double = Convert.ToDouble(row.Cells(namaSensor).Value)

                            ' Tambahkan ke series
                            Dim pIndex As Integer = seri.Points.AddXY(tgl_, nilai)
                            seri.Points(pIndex).ToolTip = $"{namaSensor}: {nilai} pada {tgl_:dd-MM-yyyy}"
                        Catch ex As Exception
                            ' Skip error parsing
                        End Try
                    End If
                Next

                Chart1.Series.Add(seri)
            Next



            Dim btn_hapus As New DataGridViewButtonColumn()
            btn_hapus.HeaderText = ""
            btn_hapus.Text = "Hapus"
            btn_hapus.Name = "btn_hapus"
            btn_hapus.UseColumnTextForButtonValue = True
            With dtg_riwayat
                .RowHeadersVisible = False
                .Columns(0).HeaderCell.Value = "No."
                .Columns(1).HeaderCell.Value = "ID"
                .Columns(2).HeaderCell.Value = "Tanggal Pemeriksaan"
                .Columns(3).HeaderCell.Value = "Detak"
                .Columns(4).HeaderCell.Value = "Saturasi"
                .Columns(5).HeaderCell.Value = "Suhu"
                .Columns(6).HeaderCell.Value = "Tekanan Darah"
                .Columns(7).HeaderCell.Value = "Tinggi"
                .Columns(8).HeaderCell.Value = "Berat Badan"
                .Columns(9).HeaderCell.Value = "IMT"
                .Columns(10).HeaderCell.Value = "Kadar Lemak"
                .Columns(11).HeaderCell.Value = "Status Gizi"
                .Columns(12).HeaderCell.Value = "id"
                '.Columns.Add(btn_hapus)
            End With

            With dtg_riwayat.ColumnHeadersDefaultCellStyle
                .Alignment = DataGridViewContentAlignment.MiddleCenter
                .BackColor = Color.MidnightBlue
                .ForeColor = Color.White
            End With

            dtg_riwayat.Columns(0).Width = 40
            dtg_riwayat.Columns(1).Width = 150
            dtg_riwayat.Columns(2).Width = 150
            dtg_riwayat.Columns(3).Width = 100
            dtg_riwayat.Columns(4).Width = 100
            dtg_riwayat.Columns(5).Width = 100
            dtg_riwayat.Columns(6).Width = 110
            dtg_riwayat.Columns(7).Width = 100
            dtg_riwayat.Columns(8).Width = 100
            dtg_riwayat.Columns(9).Width = 100
            dtg_riwayat.Columns(10).Width = 100
            dtg_riwayat.Columns(11).Width = 100
            dtg_riwayat.Columns(12).Width = 100

            'dtg_riwayat.Columns(4).DefaultCellStyle.Format = "dd-MM-yyyy"

            conn.Close()

            If dtg_riwayat.RowCount - 1 >= 0 Then
                For index As Integer = 0 To dtg_riwayat.RowCount - 1
                    dtg_riwayat.Rows(index).Cells(0).Value = (index + 1).ToString
                Next
            End If

            dtg_riwayat.Columns(12).Visible = False 'kolom ID di sembunyikan
        Catch myerror As MySqlException
            MessageBox.Show("Error: " & myerror.Message)
        Finally
            conn.Dispose()
        End Try

        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

        Dim tgl As String = Date.Now.ToString("yyyy-MM-dd")
        Dim conn2 As MySqlConnection
        conn2 = New MySqlConnection()
        conn2.ConnectionString = "server=localhost; user id=root; password=; database=medcheck"

        Dim myCommand2 As New MySqlCommand
        Dim myAdapter2 As New MySqlDataAdapter
        Dim myData2 As New DataTable
        Dim SQL2 As String
        Try
            conn2.Open()
            SQL2 = "Select id, nama, identitas_id, gender, lahir, alamat, telp From " + globalVar.pasien_table + " WHERE identitas_id='" & globalVar.id_lihat_pasien & "'"

            myCommand2.Connection = conn2
            myCommand2.CommandText = SQL2

            myAdapter2.SelectCommand = myCommand2
            myAdapter2.Fill(myData2)

            lbl_nama.Text = myData2.Rows(0)("nama").ToString
            lbl_id.Text = myData2.Rows(0)("identitas_id").ToString
            lbl_kelamin.Text = myData2.Rows(0)("gender").ToString
            lbl_tgl.Text = myData2.Rows(0)("lahir").ToString
            lbl_alamat.Text = myData2.Rows(0)("alamat").ToString
            lbl_telp.Text = myData2.Rows(0)("telp").ToString

            conn2.Close()
        Catch myerror As MySqlException
            MessageBox.Show("Error: " & myerror.Message)
        Finally
            conn2.Dispose()
        End Try
    End Sub

    Private Sub btn_print_Click(sender As Object, e As EventArgs) Handles btn_print.Click
        ' Cetak pakai PrintPreviewDialog (atau langsung Print)
        PrintDocument1.DefaultPageSettings.Landscape = True
        PrintPreviewDialog1.Document = PrintDocument1
        PrintPreviewDialog1.ShowDialog()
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
            For Each column As DataGridViewColumn In dtg_riwayat.Columns
                If col < 12 Then 'header tanpa tombol edit dan hapus
                    dt.Columns.Add(column.HeaderText, column.ValueType)
                End If

                col += 1
            Next

            'Adding the Rows.
            For Each row As DataGridViewRow In dtg_riwayat.Rows
                dt.Rows.Add()
                For Each cell As DataGridViewCell In row.Cells
                    If cell.ColumnIndex < 12 Then 'kolom tanpa tombol edit dan hapus
                        dt.Rows(dt.Rows.Count - 1)(cell.ColumnIndex) = cell.Value.ToString()
                    End If
                Next
            Next

            'Exporting to Excel.
            Using wb As New XLWorkbook()
                wb.Worksheets.Add(dt, "Riwayat Data Pasien")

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

    Private Sub PrintPreviewDialog1_Load(sender As Object, e As EventArgs) Handles PrintPreviewDialog1.Load

    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage
        ' --- Pengaturan Font dan Posisi Awal ---
        Dim y As Integer = e.MarginBounds.Top
        Dim x As Integer = e.MarginBounds.Left
        Dim headerFont As New Font("Arial", 10, FontStyle.Bold)
        Dim cellFont As New Font("Arial", 10)

        ' --- Format untuk Header (Mengizinkan word wrap) ---
        Dim headerFormat As New StringFormat()
        headerFormat.LineAlignment = StringAlignment.Center
        headerFormat.Trimming = StringTrimming.Word

        ' --- Format untuk Sel Data (Memotong teks dengan "...") ---
        Dim cellFormat As New StringFormat()
        cellFormat.LineAlignment = StringAlignment.Center
        cellFormat.Trimming = StringTrimming.EllipsisCharacter

        ' --- Persentase Lebar Kolom (Total = 1.0F atau 100%) ---
        ' Disesuaikan ulang agar ID, IMT, dan Kadar Lemak lebih lebar.
        Dim columnWidthsPercentage As Single() = {
        0.03F,  ' No
        0.16F,  ' ID (Diperbesar)
        0.15F,  ' Tanggal
        0.04F,  ' Detak
        0.06F,  ' Saturasi
        0.06F,  ' Suhu
        0.08F,  ' Tekanan Darah
        0.06F,  ' Tinggi
        0.07F,  ' Berat Badan
        0.15F,  ' IMT (Diperbesar)
        0.14F   ' Kadar Lemak
    }

        ' --- Cetak Header ---
        ' PERBAIKAN: Gandakan tinggi header untuk memberi ruang bagi 2 baris teks.
        Dim headerHeight As Integer = dtg_riwayat.ColumnHeadersHeight * 2
        Dim currentX As Single = x
        Dim visibleColumnIndex As Integer = 0
        For i As Integer = 0 To dtg_riwayat.Columns.Count - 1
            If dtg_riwayat.Columns(i).Visible Then
                If visibleColumnIndex < columnWidthsPercentage.Length Then
                    Dim currentColumnWidth As Single = e.MarginBounds.Width * columnWidthsPercentage(visibleColumnIndex)
                    Dim headerRect As New Rectangle(CInt(currentX), y, CInt(currentColumnWidth), headerHeight)
                    ' Gunakan headerFormat agar teks bisa turun baris (word wrap)
                    e.Graphics.DrawString(dtg_riwayat.Columns(i).HeaderText, headerFont, Brushes.Black, headerRect, headerFormat)

                    currentX += currentColumnWidth
                    visibleColumnIndex += 1
                End If
            End If
        Next
        y += headerHeight

        ' --- Cetak Isi Baris ---
        For Each row As DataGridViewRow In dtg_riwayat.Rows
            If Not row.IsNewRow Then
                Dim cellHeight As Integer = row.Height
                currentX = x
                visibleColumnIndex = 0

                For i As Integer = 0 To dtg_riwayat.Columns.Count - 1
                    If dtg_riwayat.Columns(i).Visible Then
                        If visibleColumnIndex < columnWidthsPercentage.Length Then
                            Dim currentColumnWidth As Single = e.MarginBounds.Width * columnWidthsPercentage(visibleColumnIndex)
                            Dim cellRect As New Rectangle(CInt(currentX), y, CInt(currentColumnWidth), cellHeight)
                            ' Gunakan cellFormat untuk memotong teks data yang terlalu panjang
                            e.Graphics.DrawString(Convert.ToString(row.Cells(i).Value), cellFont, Brushes.Black, cellRect, cellFormat)

                            currentX += currentColumnWidth
                            visibleColumnIndex += 1
                        End If
                    End If
                Next
                y += cellHeight
            End If
        Next
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Chart1_Click(sender As Object, e As EventArgs) Handles Chart1.Click

    End Sub

    Private Sub lbl_alamat_TextChanged(sender As Object, e As EventArgs) Handles lbl_alamat.TextChanged

    End Sub
End Class