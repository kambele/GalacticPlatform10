Public Class DonutChart
    Public status As String
    Public icon As String
    Public color As String
    Public value As String

    Public Sub New(ByVal s, ByVal i, ByVal c, ByVal v)
        status = s
        icon = i
        value = v

        color = c
    End Sub

    Public Sub New()

    End Sub
End Class
