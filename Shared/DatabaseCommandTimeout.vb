Imports System.Data.OleDb
Imports System.Data.SqlClient

Namespace Global.RetailData
    Friend Module DatabaseCommandTimeout
        Friend Const Unlimited As Integer = 0

        ' Adapter constructors that take SQL text create a command with the provider's default timeout.
        Friend Function CreateOleDbSelectCommand(selectCommandText As String, selectConnection As OleDbConnection) As OleDbCommand
            Return New OleDbCommand(selectCommandText, selectConnection) With {.CommandTimeout = Unlimited}
        End Function

        Friend Function CreateOleDbSelectCommand(selectCommandText As String, selectConnectionString As String) As OleDbCommand
            Return CreateOleDbSelectCommand(selectCommandText, New OleDbConnection(selectConnectionString))
        End Function

        Friend Function CreateSqlSelectCommand(selectCommandText As String, selectConnection As SqlConnection) As SqlCommand
            Return New SqlCommand(selectCommandText, selectConnection) With {.CommandTimeout = Unlimited}
        End Function

        Friend Function CreateSqlSelectCommand(selectCommandText As String, selectConnectionString As String) As SqlCommand
            Return CreateSqlSelectCommand(selectCommandText, New SqlConnection(selectConnectionString))
        End Function
    End Module
End Namespace
