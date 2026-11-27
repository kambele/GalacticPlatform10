Public Class Application

    Protected Shared db As New BSABEntities
    Protected Shared Builder As Builder
    Protected Shared LibName As String = "BSAB"
    Public Shared Sub Init()
        db = New BSABEntities
    End Sub

    Public Shared Function GetDatabase() As BSABEntities
        Return db
    End Function
    Public Shared Function GetBuilder() As Builder
        Return Builder
    End Function
    Public Shared Function ApplicationName() As String
        Try
            Return GetDatabase().system_application_settings.Single(Function(f) f.name = "APPLICATION_NAME").app_value
        Catch ex As Exception
            GetException("Application value 'APPLICATION_NAME' not found: ", ex)
        End Try
    End Function

    Public Shared Function ApplicationLogo() As String
        Try
            Return GetDatabase.system_application_settings.Single(Function(f) f.name = "APPLICATION_LOGO").app_value
        Catch ex As Exception
            GetException("Application value 'APPLICATION_LOGO' not found", ex)
        End Try
    End Function

    Public Shared Function ApplicationDescription() As String
        Try
            Return GetDatabase.system_application_settings.Single(Function(f) f.name = "APPLICATION_DESCRIPTION").app_value
        Catch ex As Exception
            GetException("Application value 'APPLICATION_DESCRIPTION' not found", ex)
        End Try
    End Function

    Public Shared Function ApplicationBaseUrl() As String
        Try
            Return GetDatabase.system_application_settings.Single(Function(f) f.name = "APPLICATION_BASE_URL").app_value
        Catch ex As Exception
            GetException("Application value 'APPLICATION_BASE_URL' not found", ex)
        End Try
    End Function

    Public Shared Function GetException(ByVal subject As String, ByVal ex As Exception) As Exception

        Throw New Exception(LibName & " - " & subject & " : " & ex.Message)
    End Function

    Public Shared Function SystemSetting() As system_setting
        db = New BSABEntities
        Return db.system_setting.First
    End Function


End Class
