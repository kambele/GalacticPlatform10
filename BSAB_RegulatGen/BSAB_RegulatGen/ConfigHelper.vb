Imports System.Configuration

Public Class ConfigHelper
    Public Shared Function GetConfig(ByVal name As String) As String
        Return ConfigurationManager.AppSettings.Get(name)
    End Function
End Class
