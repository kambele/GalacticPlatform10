Imports System.Net
Imports System.Web.Http

Public Class PlatformController
    Inherits ApiController

    ' GET api/<controller>
    Public Function GetPlatform() As IEnumerable(Of String)
        Return New String() {"value1", "value2"}
    End Function

    ' GET api/<controller>/5
    Public Function GetPlatform(ByVal id As Integer) As String
        Return "value"
    End Function

    ' POST api/<controller>
    Public Sub PostPlatform(<FromBody()> ByVal value As String)

    End Sub

    ' PUT api/<controller>/5
    Public Sub PutPlatform(ByVal id As Integer, <FromBody()> ByVal value As String)

    End Sub

    ' DELETE api/<controller>/5
    Public Sub DeletePlatform(ByVal id As Integer)

    End Sub
End Class
