Imports System.Linq.Expressions
Imports Microsoft.IdentityModel.Tokens

Public Class PatientForm



    Private crudservice As New CrudService()


    Public Property FirstName As String
    Public Property LastName As String
    Public Property Dob As Date
    Public Property Phone As String
    Public Property address As String


    Private Sub save_Click(sender As Object, e As EventArgs) Handles save.Click

        'FirstName ველის ვალიდაცია'
        If String.IsNullOrEmpty(TextBoxFirstName.Text) Then
            MessageBox.Show("სახელის ველი არუნდა იყოს ცარიელი")
            Return
        End If

        'lastname ველის ვალიდაცია'
        If String.IsNullOrEmpty(TextBoxLastName.Text) Then
            MessageBox.Show("გვარის ველი არუნდა იყოს ცარიელი")
            Return
        End If

        If String.IsNullOrEmpty(TextBoxPhone.Text) Then
            MessageBox.Show("მობილური ნომერის ველი არუნდა იყოს ცარიელი")
            Return
        End If


        'Phone ველის ვალიდაცია'
        Dim myChar As Char = TextBoxPhone.Text(0)
        If Not myChar = "5"c Or Not TextBoxPhone.TextLength = 9 Then
            MessageBox.Show("აუცილებელია მობილურის ნომერი იწყებოდეს 5-ით და შედგებოდეს 9 ციფრისგან")
            Return
        End If

        'Gender radio ვალიდაცია'
        Dim GenderIndex As Integer
        If Not Male.Checked And Not female.Checked Then

            MessageBox.Show("აუცილებელია რომ აირჩიოთ სქესი")
            Exit Sub
        End If




        Select Case True
            Case Male.Checked
                GenderIndex = 1
            Case female.Checked
                GenderIndex = 2
        End Select

        FirstName = TextBoxFirstName.Text
        LastName = TextBoxLastName.Text
        Dob = DateTimePicker1.Value.Date
        Phone = TextBoxPhone.Text
        address = TextBoxAddress.Text

        crudservice.InsertPatient(FirstName, LastName, Dob, Phone, address, GenderIndex)


        Me.DialogResult = DialogResult.OK
        Me.Close()

        crudservice.GetAllPatients()

    End Sub

    Private Sub PatientForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        DateTimePicker1.Format = DateTimePickerFormat.Custom
        DateTimePicker1.CustomFormat = "dd/MM/yyyy"


    End Sub
End Class