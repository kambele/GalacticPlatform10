Imports System.Configuration
Imports System.Data.SqlClient

Public Class PostAjaxPage
    Inherits System.Web.UI.Page
    Public db As New BSABEntities
    Public p As BSAB_Regulat.module_pages
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim id As String

        If Request.HttpMethod = "POST" Then

            If Not Request.Form("page_id") Is Nothing Then
                Dim page_id = CInt(Request.Form("page_id"))

                Try
                    p = db.module_pages.Single(Function(f) f.id = page_id)

                    If p.page_type_id = 1 Then
                        id = Helper.CreateModulePageData(p, "", Request.Form("prefix"), Request)





                    ElseIf p.page_type_id = 2 Or p.page_type_id = 5 Then
                        Dim data_id = Request.Form("data_id")
                        id = Helper.UpdateModulePageData(p, data_id, Request.Form("prefix"), Request)

                    End If
                    ' System.IO.File.AppendAllText("C:/Debug/BS.txt", Text & vbCrLf & vbCrLf)

                Catch ex As Exception
                    Response.Write(ex.ToString)

                End Try

                'Response.Redirect(Dim data_id = CInt(Request.Form("return_url")))
            Else
                Response.Write("No Page" & Request.Form.ToString)
            End If

            Dim url = Request.Form("return_url")

            Try
                url = url.Replace("[data]", id)
            Catch ex As Exception

            End Try

            Try
                url = url.Replace("[id]", Helper.Getbase64Url(p.module, id))
            Catch ex As Exception

            End Try



            Response.Write(url)
        Else '
            Response.Write(Request.HttpMethod & " Page" & Request.QueryString.ToString)
        End If





    End Sub



End Class