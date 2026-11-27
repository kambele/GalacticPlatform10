
Public Class ModuleBuilder
    Inherits System.Web.UI.Page




    Public db As New BSABEntities
    Public m As [module]
    Public builder As [module]
    Public builder_item As [module]
    Public add As module_pages
    Public edit_page As module_pages
    Public edit_module_page As module_pages
    Public edit As Boolean
    Public id As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load



        edit = False
        builder = db.modules.Single(Function(f) f.id = 1)


        If IsPostBack Then
            Response.Write("Post back..")
        Else
            Try




                If Not Request.QueryString("id") Is Nothing Then

                    Try
                        id = CInt(Request.QueryString("id"))
                        m = db.modules.Single(Function(f) f.id = id)
                        edit = True
                    Catch ex As Exception

                    End Try

                End If

            Catch ex As Exception

            End Try
        End If
    End Sub

End Class