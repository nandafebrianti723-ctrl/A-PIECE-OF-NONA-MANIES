<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        PictureBox1 = New PictureBox()
        lblNama = New Label()
        lblProfesi = New Label()
        lnkInstagram = New LinkLabel()
        lnkWhatsApp = New LinkLabel()
        lblDescription = New Label()
        lblTugas = New Label()
        Back = New Button()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BorderStyle = BorderStyle.Fixed3D
        PictureBox1.Location = New Point(80, 73)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(599, 643)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' lblNama
        ' 
        lblNama.AutoSize = True
        lblNama.Font = New Font("Georgia", 16F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblNama.ForeColor = Color.Gold
        lblNama.Location = New Point(849, 73)
        lblNama.Name = "lblNama"
        lblNama.Size = New Size(158, 38)
        lblNama.TabIndex = 1
        lblNama.Text = "lblNama"
        ' 
        ' lblProfesi
        ' 
        lblProfesi.AutoSize = True
        lblProfesi.Font = New Font("Segoe UI", 11F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lblProfesi.ForeColor = Color.White
        lblProfesi.Location = New Point(849, 136)
        lblProfesi.Name = "lblProfesi"
        lblProfesi.Size = New Size(102, 30)
        lblProfesi.TabIndex = 2
        lblProfesi.Text = "lblProfesi"
        ' 
        ' lnkInstagram
        ' 
        lnkInstagram.AutoSize = True
        lnkInstagram.LinkColor = Color.Gold
        lnkInstagram.Location = New Point(979, 188)
        lnkInstagram.Name = "lnkInstagram"
        lnkInstagram.Size = New Size(166, 25)
        lnkInstagram.TabIndex = 3
        lnkInstagram.TabStop = True
        lnkInstagram.Text = "Kunjungi Instagram"
        ' 
        ' lnkWhatsApp
        ' 
        lnkWhatsApp.AutoSize = True
        lnkWhatsApp.LinkColor = Color.Gold
        lnkWhatsApp.Location = New Point(1319, 188)
        lnkWhatsApp.Name = "lnkWhatsApp"
        lnkWhatsApp.Size = New Size(170, 25)
        lnkWhatsApp.TabIndex = 4
        lnkWhatsApp.TabStop = True
        lnkWhatsApp.Text = "Kunjungi WhatsApp"
        ' 
        ' lblDescription
        ' 
        lblDescription.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblDescription.ForeColor = Color.White
        lblDescription.Location = New Point(849, 258)
        lblDescription.Name = "lblDescription"
        lblDescription.Size = New Size(640, 137)
        lblDescription.TabIndex = 5
        lblDescription.Text = "lblDescription"
        ' 
        ' lblTugas
        ' 
        lblTugas.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblTugas.ForeColor = Color.White
        lblTugas.Location = New Point(849, 488)
        lblTugas.Name = "lblTugas"
        lblTugas.Size = New Size(640, 228)
        lblTugas.TabIndex = 6
        lblTugas.Text = "lblTugas"
        ' 
        ' Back
        ' 
        Back.BackColor = Color.DimGray
        Back.ForeColor = Color.White
        Back.Location = New Point(1584, 682)
        Back.Name = "Back"
        Back.Size = New Size(112, 34)
        Back.TabIndex = 7
        Back.Text = "Back"
        Back.UseVisualStyleBackColor = False
        ' 
        ' Form3
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Maroon
        ClientSize = New Size(1763, 794)
        Controls.Add(Back)
        Controls.Add(lblTugas)
        Controls.Add(lblDescription)
        Controls.Add(lnkWhatsApp)
        Controls.Add(lnkInstagram)
        Controls.Add(lblProfesi)
        Controls.Add(lblNama)
        Controls.Add(PictureBox1)
        Name = "Form3"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form3"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lblNama As Label
    Friend WithEvents lblProfesi As Label
    Friend WithEvents lnkInstagram As LinkLabel
    Friend WithEvents lnkWhatsApp As LinkLabel
    Friend WithEvents lblDescription As Label
    Friend WithEvents lblTugas As Label
    Friend WithEvents Back As Button
End Class
