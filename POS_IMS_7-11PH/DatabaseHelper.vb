Imports System.Data.SqlClient
Imports Dapper

Public Class DatabaseHelper
    ' No passwords in code. Uses your Windows login by default.
    ' For another server, set the POS_DB_CONNECTION environment variable to a full connection string.
    Private Shared ReadOnly ConnectionString As String = If(
        Environment.GetEnvironmentVariable("POS_DB_CONNECTION"),
        "Server=.\SQLEXPRESS;Database=POS_7Eleven;Integrated Security=True")

    Public Shared Function GetConnection() As SqlConnection
        Return New SqlConnection(ConnectionString)
    End Function

    Public Shared Function Query(Of T)(sql As String, Optional parameters As Object = Nothing) As IEnumerable(Of T)
        Using conn = GetConnection()
            conn.Open()
            Return conn.Query(Of T)(sql, parameters)
        End Using
    End Function

    Public Shared Sub Execute(sql As String, Optional parameters As Object = Nothing)
        Using conn = GetConnection()
            conn.Open()
            conn.Execute(sql, parameters)
        End Using
    End Sub
End Class