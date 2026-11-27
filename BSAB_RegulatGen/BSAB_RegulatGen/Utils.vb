Imports System.Configuration
Imports System.Text.Json
Imports Newtonsoft.Json

Public Class Utils

    Public Shared Sub log(ByVal text As String)
        If ConfigurationManager.AppSettings.Get("DEBUG") = "1" Then
            System.IO.File.AppendAllText("C:/Debug/BS.txt", text & vbCrLf & vbCrLf)
        End If



    End Sub



End Class
Public Class ResponseAPI
    Public Property status As String
    Public Property message As String
    Public Property data As Object

End Class


Public Module JsonHelper

    Public Function DataTableToJson(dt As DataTable) As String
        If dt Is Nothing OrElse dt.Rows.Count = 0 Then
            Return "[]"
        End If

        Dim rows As New List(Of Dictionary(Of String, Object))()

        For Each dr As DataRow In dt.Rows
            Dim row As New Dictionary(Of String, Object)()

            For Each col As DataColumn In dt.Columns
                Dim value = dr(col)

                If IsDBNull(value) Then
                    row(col.ColumnName) = Nothing
                ElseIf TypeOf value Is DateTime Then
                    ' ISO format for charts/maps compatibility
                    row(col.ColumnName) = CType(value, DateTime).ToString("yyyy-MM-ddTHH:mm:ss")
                Else
                    row(col.ColumnName) = value
                End If
            Next

            rows.Add(row)
        Next

        Dim options As New JsonSerializerOptions With {
            .PropertyNamingPolicy = Nothing,
            .WriteIndented = False
        }

        Return Text.Json.JsonSerializer.Serialize(rows, options)
    End Function

End Module


