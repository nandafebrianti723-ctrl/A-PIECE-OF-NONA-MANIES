Public Class Form3
    Private nomorWAAktif As String = ""
    Private namaIGAktif As String = ""

    Public Sub MenerimaData(nama As String, profesi As String, telp As String, ig As String, layanan As String, tugas As String, foto As Image)
        lblNama.Text = nama
        lblProfesi.Text = "✧ " & profesi & " ✧"
        nomorWAAktif = telp
        namaIGAktif = ig
        lblDescription.Text = "Description:" & vbCrLf & layanan
        lblTugas.Text = "Main functions and tasks:" & vbCrLf & tugas
        PictureBox1.Image = foto
    End Sub

    Private Sub lnkWhatsApp_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkWhatsApp.LinkClicked
        Try
            If Not String.IsNullOrEmpty(nomorWAAktif) Then
                Process.Start(New ProcessStartInfo("https://wa.me/" & nomorWAAktif) With {.UseShellExecute = True})
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal membuka WhatsApp: " & ex.Message)
        End Try
    End Sub

    Private Sub lnkInstagram_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkInstagram.LinkClicked
        Try
            If Not String.IsNullOrEmpty(namaIGAktif) Then
                Process.Start(New ProcessStartInfo("https://instagram.com/" & namaIGAktif) With {.UseShellExecute = True})
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal membuka Instagram: " & ex.Message)
        End Try
    End Sub

    Private Sub Back_Click(sender As Object, e As EventArgs) Handles Back.Click
        Form2.Show()
        Me.Close()
    End Sub
End Class