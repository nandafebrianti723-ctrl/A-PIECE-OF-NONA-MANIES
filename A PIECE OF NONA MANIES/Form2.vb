Public Class Form2
    ' =========================================================================
    ' FUNGSI PUSAT: Mengambil foto langsung dari folder Downloads laptop
    ' =========================================================================
    Private Sub TampilkanDetail(nama As String, profesi As String, telp As String, ig As String, layanan As String, tugas As String, namaFileFoto As String)
        ' Alamat ini sudah otomatis diarahkan ke folder Downloads laptop kamu
        Dim folderUtama As String = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) & "\Downloads\"
        Dim pathLengkap As String = folderUtama & namaFileFoto

        Dim fotoFinal As Image = Nothing
        ' Cek apakah file fotonya ada di folder Downloads, kalau ada langsung dimuat
        If System.IO.File.Exists(pathLengkap) Then
            fotoFinal = Image.FromFile(pathLengkap)
        End If

        Form3.MenerimaData(nama, profesi, telp, ig, layanan, tugas, fotoFinal)
        Form3.Show()
        Me.Hide()
    End Sub

    ' =========================================================================
    ' TOMBOL 1: Dr. Azzahra
    ' =========================================================================
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        TampilkanDetail(
            "Dr. Azzahra Nur Amalia Maharani, S.Ak., M.T.I., CPA, CA, CISA, CRISC",
            "IT Auditor",
            "6289604134771",
            "zararure",
            "IT Auditor adalah profesi yang bertugas memeriksa dan mengevaluasi sistem teknologi informasi untuk memastikan sistem berjalan aman, efektif, efisien, serta sesuai dengan standar dan kebijakan yang berlaku.",
            "1. Melakukan audit terhadap sistem informasi untuk menilai keamanan, keandalan, dan efektivitasnya." & vbCrLf &
            "2. Mengidentifikasi risiko serta kelemahan sistem, kemudian memberikan rekomendasi perbaikan." & vbCrLf &
            "3. Memastikan sistem dan pengelolaan TI telah mematuhi kebijakan, prosedur, dan peraturan yang berlaku.",
            "Azzahra.jpeg"
        )
    End Sub

    ' =========================================================================
    ' TOMBOL 2: Dr. Keisha
    ' =========================================================================
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        TampilkanDetail(
            "Dr. Keisha Melva, S.E., M.Ak., Ak., CFRS",
            "Financial Reporting Specialist",
            "6285779666765",
            "keishamelvaa",
            "Konsultasi ini berfokus pada penyusunan, analisis, dan peninjauan laporan keuangan perusahaan agar sesuai dengan standar akuntansi yang berlaku serta memastikan transparansi informasi keuangan.",
            "1. Menyusun dan menyajikan laporan keuangan berkala secara akurat." & vbCrLf &
            "2. Menganalisis data keuangan untuk mendukung pengambilan keputusan strategis." & vbCrLf &
            "3. Memastikan kepatuhan pelaporan keuangan terhadap standar akuntansi (SAK/IFRS) dan regulasi yang berlaku.",
            "Keisha.jpeg"
        )
    End Sub

    ' =========================================================================
    ' TOMBOL 3: Dr. Della
    ' =========================================================================
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        TampilkanDetail(
            "Dr. Della Nuraini Assyifa, S.Ak., Ak., CA, CPA, CMA, CFE, ACCA, CIA",
            "Financial Forensic Consultant",
            "6285733401689",
            "dellassyf_",
            "Konsultasi ini berfokus pada audit forensik keuangan, investigasi kecurangan (fraud), analisis transaksi mencurigakan, serta membantu perusahaan menemukan bukti dan solusi atas permasalahan keuangan secara profesional.",
            "1. Melakukan audit forensik untuk mendeteksi dan menyelidiki indikasi fraud." & vbCrLf &
            "2. Menganalisis laporan keuangan serta transaksi yang mencurigakan." & vbCrLf &
            "3. Memberikan rekomendasi untuk mencegah kecurangan dan memperkuat sistem pengendalian internal.",
            "Della.jpeg"
        )
    End Sub

    ' =========================================================================
    ' TOMBOL 4: Dr. Nanda
    ' =========================================================================
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        TampilkanDetail(
            "Dr. Nanda Febrianti, S.Ak., M.Ak., Ak., CPA, BKP(C)",
            "Chief Financial Officer / Tax Auditor",
            "6285892387225",
            "nndfbrntt",
            "Layanan ini berfokus pada manajemen keuangan strategis, perencanaan anggaran perusahaan, pengawasan kepatuhan audit global, serta optimalisasi perencanaan pajak jangka panjang.",
            "1. Merumuskan strategi dan perencanaan keuangan jangka panjang perusahaan." & vbCrLf &
            "2. Mengawasi kepatuhan laporan keuangan terhadap standar audit dan pajak." & vbCrLf &
            "3. Mengelola risiko finansial serta efisiensi alokasi modal bisnis.",
            "Nanda.jpeg"
        )
    End Sub
End Class