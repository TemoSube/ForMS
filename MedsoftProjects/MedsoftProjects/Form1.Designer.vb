<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        DataGridView1 = New DataGridView()
        Add = New Button()
        Edit = New Button()
        Delete = New Button()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView1.BackgroundColor = SystemColors.ActiveBorder
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridView1.Location = New Point(12, 100)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.Size = New Size(1465, 593)
        DataGridView1.TabIndex = 0
        ' 
        ' Add
        ' 
        Add.AccessibleRole = AccessibleRole.Grip
        Add.Image = My.Resources.Resources.Add_Icon
        Add.ImageAlign = ContentAlignment.MiddleLeft
        Add.Location = New Point(35, 41)
        Add.Name = "Add"
        Add.Size = New Size(104, 34)
        Add.TabIndex = 1
        Add.Text = " დამატება"
        Add.TextAlign = ContentAlignment.MiddleRight
        Add.UseVisualStyleBackColor = True
        ' 
        ' Edit
        ' 
        Edit.AccessibleRole = AccessibleRole.Grip
        Edit.Image = My.Resources.Resources.Edit_Icon
        Edit.ImageAlign = ContentAlignment.MiddleLeft
        Edit.Location = New Point(231, 41)
        Edit.Name = "Edit"
        Edit.Size = New Size(125, 34)
        Edit.TabIndex = 2
        Edit.Text = "რედაქტირება"
        Edit.TextAlign = ContentAlignment.MiddleRight
        Edit.UseVisualStyleBackColor = True
        ' 
        ' Delete
        ' 
        Delete.AccessibleRole = AccessibleRole.Grip
        Delete.Image = My.Resources.Resources.Delete_Icon
        Delete.ImageAlign = ContentAlignment.MiddleLeft
        Delete.Location = New Point(145, 41)
        Delete.Name = "Delete"
        Delete.Size = New Size(80, 34)
        Delete.TabIndex = 3
        Delete.Text = " წაშლა"
        Delete.TextAlign = ContentAlignment.MiddleRight
        Delete.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1489, 705)
        Controls.Add(Delete)
        Controls.Add(Edit)
        Controls.Add(Add)
        Controls.Add(DataGridView1)
        Name = "Form1"
        Text = "Form1"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Add As Button
    Friend WithEvents Edit As Button
    Friend WithEvents Delete As Button

End Class
