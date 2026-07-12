<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        Button1 = New Button()
        Button2 = New Button()
        Button3 = New Button()
        Button4 = New Button()
        Label1 = New Label()
        SuspendLayout()
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.White
        Button1.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        Button1.ForeColor = Color.Maroon
        Button1.Location = New Point(304, 261)
        Button1.Name = "Button1"
        Button1.Size = New Size(348, 80)
        Button1.TabIndex = 0
        Button1.Text = "Dr. Azzahra Nur Amalia Maharani, S.Ak., M.T.I., CPA, CA, CISA, CRISC"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.White
        Button2.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        Button2.ForeColor = Color.Maroon
        Button2.Location = New Point(304, 495)
        Button2.Name = "Button2"
        Button2.Size = New Size(348, 80)
        Button2.TabIndex = 1
        Button2.Text = "Dr. Keisha Melva, S.E., M.Ak., Ak., CFRS" & vbCrLf
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Button3
        ' 
        Button3.BackColor = Color.White
        Button3.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        Button3.ForeColor = Color.Maroon
        Button3.Location = New Point(1118, 261)
        Button3.Name = "Button3"
        Button3.Size = New Size(348, 80)
        Button3.TabIndex = 2
        Button3.Text = "Dr. Della Nuraini Assyifa, S.Ak., Ak., CA, CPA, CMA, CFE, ACCA, CIA" & vbLf
        Button3.UseVisualStyleBackColor = False
        ' 
        ' Button4
        ' 
        Button4.BackColor = Color.White
        Button4.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        Button4.ForeColor = Color.Maroon
        Button4.Location = New Point(1118, 495)
        Button4.Name = "Button4"
        Button4.Size = New Size(348, 80)
        Button4.TabIndex = 3
        Button4.Text = "Dr. Nanda Febrianti, S.Ak., M.Ak., Ak., CРА, ВКР(C)"
        Button4.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Gold
        Label1.Font = New Font("Garamond", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(699, 124)
        Label1.Name = "Label1"
        Label1.Size = New Size(347, 40)
        Label1.TabIndex = 4
        Label1.Text = "OUR TIM PROFILE"
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Maroon
        ClientSize = New Size(1764, 811)
        Controls.Add(Label1)
        Controls.Add(Button4)
        Controls.Add(Button3)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Name = "Form2"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form2"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Label1 As Label
End Class
