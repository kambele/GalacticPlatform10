Imports System.Configuration

Public Class Utils

    Public Shared Sub log(ByVal text As String)
        If ConfigurationManager.AppSettings.Get("DEBUG") = "1" Then
            System.IO.File.AppendAllText("C:/Debug/BS.txt", text & vbCrLf & vbCrLf)
        End If



    End Sub



End Class


