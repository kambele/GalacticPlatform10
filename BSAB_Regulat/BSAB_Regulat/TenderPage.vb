

Imports System.Data.SqlClient
Imports System.Web

Public Class TenderPage
    Inherits System.Web.UI.Page

    Public db As New BSABEntities
    Public data As DataRow
    Public m As [module]
    Public userProfile As user_profiles
    Public creator As user
    Public updator As user
    Public modulePages As List(Of module_pages)

    Public UserLoginProfile As UserLoginProfile
    Public tender As tender
    Public IsFree As Boolean
    Public IsPaid As Boolean
    Public IsTenderDocument As Boolean
    Public pp As module_pages
    Public ppdefault As List(Of FormValue)
    Public pphiddens As List(Of FormValue)

    Public payment As bid_payments
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        Dim module_id As Integer
        Dim data_id As String
        Try
            Dim userProfileId = CInt(Session("USER_PROFILE_ID"))
            Dim isbase = False
            If Not Request.QueryString("id") Is Nothing Then
                isbase = True
                Dim b As Byte() = Convert.FromBase64String(Request.QueryString("id"))
                Dim url = System.Text.Encoding.UTF8.GetString(b)
                For Each l In url.Split("&")
                    Dim ll = l.Split("=")
                    If ll(0) = "module" Then
                        module_id = ll(1)
                    End If
                    If ll(0) = "data" Then
                        data_id = ll(1)
                    End If
                Next
            End If

            If Not isbase Then

                If Not Request.QueryString("module") Is Nothing Then
                    module_id = CInt(Request.QueryString("module"))
                End If
                If Not Request.QueryString("data") Is Nothing Then
                    data_id = Request.QueryString("data")
                End If
            End If

            userProfile = db.user_profiles.Single(Function(f) f.id = userProfileId)
            m = db.modules.Single(Function(f) f.name = "Tenders")
            data = Helper.GetModuleData(m, "id = '" & data_id & "'").Rows(0)

            Try
                Dim creatorId = CInt(data("created_by").ToString)
                creator = db.users.Single(Function(f) f.id = creatorId)
            Catch ex As Exception

            End Try

            Try
                Dim updatorId = CInt(data("updated_by").ToString)
                updator = db.users.Single(Function(f) f.id = updatorId)
            Catch ex As Exception

            End Try

            modulePages = New List(Of module_pages)
            For Each p In m.module_pages.Where(Function(f) f.type = "MODAL-ACTION")
                modulePages.Add(p)
            Next

            UserLoginProfile = Helper.GetUserLoginProfile(db)

            tender = db.tenders.Single(Function(f) f.id = data_id)

            If tender.bid_cost > 0 Then
                IsFree = False
                Try
                    payment = db.bid_payments.Single(Function(f) f.tender = tender.id And f.entity = UserLoginProfile.entity.id)
                    If payment.payment_status = "Paid" Then
                        IsPaid = True
                    Else
                        IsPaid = False
                    End If
                Catch ex As Exception

                End Try
            Else
                IsFree = True
            End If

            IsTenderDocument = tender.have_tender_documents

            If payment Is Nothing Then
                pp = db.module_pages.Single(Function(f) f.name = "Make Bid Payment")
            Else
                pp = db.module_pages.Single(Function(f) f.name = "View Bid Payment")
            End If


            ppdefault = New List(Of FormValue)
            ppdefault.Add(New FormValue("payment_amount", tender.bid_cost))


            pphiddens = New List(Of FormValue)
            ppdefault.Add(New FormValue("tender", tender.id.ToString))
            ppdefault.Add(New FormValue("entity", UserLoginProfile.entity.id.ToString))
            ppdefault.Add(New FormValue("bid_cost", tender.bid_cost))
            ppdefault.Add(New FormValue("payment_status", "Not Paid"))


        Catch ex As Exception
            Response.Redirect("AccessDenied")
        End Try


    End Sub

End Class