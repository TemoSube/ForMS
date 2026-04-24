Imports System.Net
Imports Microsoft.Data.SqlClient

Public Class CrudService


    Private ReadOnly _connectionString As String =
        "Server=TEMURI7VALERI1\SQLEXPRESS;Database=MedsoftDB;Integrated Security=True;TrustServerCertificate=True;"


    Public Function GetAllPatients() As DataTable
        Dim dt As New DataTable()

        Using conn As New SqlConnection(_connectionString)
            Using cmd As New SqlCommand("SELECT * from PatientsInformation", conn) 'just query'
                Using da As New SqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
        End Using

        Return dt
    End Function



    Public Sub DeletePatient(id As Integer)
        Using conn As New SqlConnection(_connectionString)
            Using cmd As New SqlCommand("DELETE FROM dbo.Patients WHERE ID = @ID", conn)
                cmd.Parameters.AddWithValue("@ID", id)
                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub



    Public Sub InsertPatient(firstName As String, lastName As String, dob As Date, phone As String, address As String, gender As Integer)


        Using conn As New SqlConnection(_connectionString)
            Using cmd As New SqlCommand("
                INSERT INTO dbo.Patients (FullName,Dob,GenderId,Phone,Address)
                VALUES (@FullName, @Dob,@GenderId,@Phone,@Address)", conn)

                cmd.Parameters.AddWithValue("@FullName", firstName + "" + lastName)
                cmd.Parameters.AddWithValue("@Dob", dob)
                cmd.Parameters.AddWithValue("@GenderId", gender)
                cmd.Parameters.AddWithValue("@Phone", phone)
                cmd.Parameters.AddWithValue("@Address", address)


                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub




    Public Sub UpdatePatient(id As Integer, fullName As String, dob As Date, gender As Integer, phone As String, address As String)



        Using conn As New SqlConnection(_connectionString)
            Using cmd As New SqlCommand("updatePatientsInformation", conn)
                cmd.CommandType = CommandType.StoredProcedure

                cmd.Parameters.AddWithValue("@ID", id)
                cmd.Parameters.AddWithValue("@FullName", fullName)
                cmd.Parameters.AddWithValue("@Dob", dob)
                cmd.Parameters.AddWithValue("@GenderId", gender)
                cmd.Parameters.AddWithValue("@Phone", phone)
                cmd.Parameters.AddWithValue("@Address", address)

                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub



    Public Sub getById(id As Integer)
        Using conn As New SqlConnection(_connectionString)
            Using cmd As New SqlCommand("
                select * from PatientsInformation", conn)

                cmd.Parameters.AddWithValue("@ID", id)

                conn.Open()
                cmd.ExecuteNonQuery()
            End Using
        End Using

    End Sub


End Class
