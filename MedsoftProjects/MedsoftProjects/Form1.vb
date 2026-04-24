Imports System.ComponentModel.DataAnnotations
Imports System.Diagnostics.Eventing.Reader
Imports System.Drawing.Text
Imports System.Linq.Expressions
Imports System.Reflection.Metadata.Ecma335
Imports System.Runtime.CompilerServices
Imports System.Text.RegularExpressions
Imports Microsoft.Data.SqlClient
Imports Windows.Win32.UI.Input

Public Class Form1
    Private PatientService As New CrudService()
    Private WithEvents dtp As New DateTimePicker()

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        DataGridView1.DataSource = PatientService.GetAllPatients()
        DataGridView1.AllowUserToAddRows = False

        DataGridView1.Columns("FullName").HeaderText = "პაციენტის გვარი სახელი"
        DataGridView1.Columns("Dob").HeaderText = "დაბ თარიღი"
        DataGridView1.Columns("GenderID").HeaderText = "სქესი"
        DataGridView1.Columns("Phone").HeaderText = "მობ ნომერი"
        DataGridView1.Columns("Address").HeaderText = "მისამართი"
        DataGridView1.Columns("ID").ReadOnly = True
        DataGridView1.Columns("Dob").ReadOnly = True
        CType(DataGridView1.Columns("Phone"), DataGridViewTextBoxColumn).MaxInputLength = 9

        DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGridView1.MultiSelect = False

        dtp.Format = DateTimePickerFormat.Custom
        dtp.CustomFormat = "dd/MM/yyyy"
        dtp.Visible = False

        Me.Controls.Add(dtp)

    End Sub



    Private Sub Delete_Click(sender As Object, e As EventArgs) Handles Delete.Click

        If DataGridView1.Rows.Count = 0 Then
            MessageBox.Show("ჯერ დაამატეთ მონაცემი რათა შეძლოთ წაშლის ოპერაციის შესრულება")
            Exit Sub
        End If

        If DataGridView1.CurrentRow Is Nothing Then
            MessageBox.Show("გთხოვთ მონიშნოთ ჩანაწერი")
            Exit Sub
        End If

        Dim id As Integer = CInt(DataGridView1.CurrentRow.Cells("ID").Value)

        Dim result As DialogResult =
            MessageBox.Show("ნამდვილად გსურთ წაშლა?", "დადასტურება",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            PatientService.DeletePatient(id)
            DataGridView1.DataSource = PatientService.GetAllPatients()
        End If

    End Sub



    Private Sub Edit_Click(sender As Object, e As EventArgs) Handles Edit.Click

        DataGridView1.EndEdit()



        If DataGridView1.Rows.Count = 0 Then
            MessageBox.Show("ჯერ დაამატეთ მონაცემი რათა შეძლოთ რედაქტირების ოპერაციის შესრულება")
            Exit Sub
        End If

        If DataGridView1.CurrentRow Is Nothing Then
            MessageBox.Show("გთხოვთ მონიშნოთ ჩანაწერი")
            Exit Sub
        End If

        DataGridView1.EndEdit()
        DataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit)
        Dim row As DataGridViewRow = DataGridView1.CurrentRow

        Dim gender2 As String = row.Cells("GenderID").Value.ToString()


        Dim id As Integer = CInt(row.Cells("ID").Value)
        Dim fullName As String = row.Cells("FullName").Value.ToString()
        Dim dob As DateTime = Convert.ToDateTime(row.Cells("Dob").Value)
        Dim phone As String = row.Cells("Phone").Value.ToString()
        Dim address As String = row.Cells("Address").Value.ToString()
        Dim gender As String = row.Cells("GenderID").Value.ToString()
        Dim GenderValue As Integer
        Select Case gender
            Case "მამრობითი"
                GenderValue = 1
            Case "მდედრობითი"
                GenderValue = 2
        End Select


        If gender <> "მამრობითი" AndAlso gender <> "მდედრობითი" Then
            MessageBox.Show("სქესი უნდა იყოს: მამრობითი ან მდედრობითი")
            Exit Sub
        End If

        PatientService.UpdatePatient(id, fullName, dob, GenderValue, phone, address)

        dtp.Visible = False

        DataGridView1.DataSource = PatientService.GetAllPatients()
    End Sub



    Private Sub Add_Click(sender As Object, e As EventArgs) Handles Add.Click

        Dim frm As New PatientForm()

        If frm.ShowDialog() = DialogResult.OK Then
            DataGridView1.DataSource = PatientService.GetAllPatients()
        End If

    End Sub



    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick

        If e.RowIndex < 0 Then Return

        If DataGridView1.Columns(e.ColumnIndex).Name = "Dob" Then

            DataGridView1.BeginEdit(True)

            Dim rect = DataGridView1.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, True)

            dtp.Location = rect.Location
            dtp.Size = rect.Size
            dtp.Visible = True

            If DataGridView1.CurrentCell.Value IsNot Nothing Then
                dtp.Value = Convert.ToDateTime(DataGridView1.CurrentCell.Value)
            End If

            dtp.BringToFront()

        Else
            dtp.Visible = False
        End If

    End Sub



    Private Sub dtp_CloseUp(sender As Object, e As EventArgs) Handles dtp.CloseUp

        If DataGridView1.CurrentCell Is Nothing Then Return


        DataGridView1.CurrentCell.Value = dtp.Value
        DataGridView1.EndEdit()

        dtp.Visible = False

    End Sub



    Private Sub DataGridView1_Scroll(sender As Object, e As ScrollEventArgs) Handles DataGridView1.Scroll
        dtp.Visible = False
    End Sub

    Private Sub DataGridView1_ColumnWidthChanged(sender As Object, e As DataGridViewColumnEventArgs) Handles DataGridView1.ColumnWidthChanged
        dtp.Visible = False
    End Sub

End Class