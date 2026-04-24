<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PatientForm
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
        DateTimePicker1 = New DateTimePicker()
        TextBoxLastName = New TextBox()
        TextBoxFirstName = New TextBox()
        TextBoxAddress = New TextBox()
        TextBoxPhone = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        save = New Button()
        female = New RadioButton()
        Male = New RadioButton()
        Label6 = New Label()
        SuspendLayout()
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.Location = New Point(131, 360)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(200, 23)
        DateTimePicker1.TabIndex = 9
        ' 
        ' TextBoxLastName
        ' 
        TextBoxLastName.Location = New Point(131, 110)
        TextBoxLastName.Name = "TextBoxLastName"
        TextBoxLastName.Size = New Size(154, 23)
        TextBoxLastName.TabIndex = 8
        ' 
        ' TextBoxFirstName
        ' 
        TextBoxFirstName.Location = New Point(131, 56)
        TextBoxFirstName.Name = "TextBoxFirstName"
        TextBoxFirstName.Size = New Size(154, 23)
        TextBoxFirstName.TabIndex = 7
        ' 
        ' TextBoxAddress
        ' 
        TextBoxAddress.Location = New Point(131, 288)
        TextBoxAddress.Name = "TextBoxAddress"
        TextBoxAddress.Size = New Size(154, 23)
        TextBoxAddress.TabIndex = 10
        ' 
        ' TextBoxPhone
        ' 
        TextBoxPhone.Location = New Point(131, 221)
        TextBoxPhone.MaxLength = 9
        TextBoxPhone.Name = "TextBoxPhone"
        TextBoxPhone.Size = New Size(154, 23)
        TextBoxPhone.TabIndex = 11
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(22, 64)
        Label1.Name = "Label1"
        Label1.Size = New Size(56, 15)
        Label1.TabIndex = 12
        Label1.Text = " სახელი"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(22, 118)
        Label2.Name = "Label2"
        Label2.Size = New Size(42, 15)
        Label2.TabIndex = 13
        Label2.Text = "გვარი"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(22, 229)
        Label3.Name = "Label3"
        Label3.Size = New Size(78, 15)
        Label3.TabIndex = 14
        Label3.Text = "მობ ნომერი"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(22, 296)
        Label4.Name = "Label4"
        Label4.Size = New Size(74, 15)
        Label4.TabIndex = 15
        Label4.Text = "მისამართი"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(22, 360)
        Label5.Name = "Label5"
        Label5.Size = New Size(83, 15)
        Label5.TabIndex = 16
        Label5.Text = "დაბ თარიღი"
        ' 
        ' save
        ' 
        save.Location = New Point(12, 406)
        save.Name = "save"
        save.Size = New Size(336, 23)
        save.TabIndex = 17
        save.Text = "შენახვა"
        save.UseVisualStyleBackColor = True
        ' 
        ' female
        ' 
        female.AutoSize = True
        female.Location = New Point(238, 179)
        female.Name = "female"
        female.Size = New Size(110, 19)
        female.TabIndex = 18
        female.TabStop = True
        female.Text = "მდედრობითი"
        female.UseVisualStyleBackColor = True
        ' 
        ' Male
        ' 
        Male.AutoSize = True
        Male.Location = New Point(131, 177)
        Male.Name = "Male"
        Male.Size = New Size(95, 19)
        Male.TabIndex = 19
        Male.TabStop = True
        Male.Text = "მამრობითი"
        Male.UseVisualStyleBackColor = True
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(22, 179)
        Label6.Name = "Label6"
        Label6.Size = New Size(40, 15)
        Label6.TabIndex = 20
        Label6.Text = "სქესი"
        ' 
        ' PatientForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(360, 450)
        Controls.Add(Label6)
        Controls.Add(Male)
        Controls.Add(female)
        Controls.Add(save)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(TextBoxPhone)
        Controls.Add(TextBoxAddress)
        Controls.Add(DateTimePicker1)
        Controls.Add(TextBoxLastName)
        Controls.Add(TextBoxFirstName)
        Name = "PatientForm"
        Text = "PatientForm"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents TextBoxLastName As TextBox
    Friend WithEvents TextBoxFirstName As TextBox
    Friend WithEvents TextBoxAddress As TextBox
    Friend WithEvents TextBoxPhone As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents save As Button
    Friend WithEvents female As RadioButton
    Friend WithEvents Male As RadioButton
    Friend WithEvents Label6 As Label
End Class
