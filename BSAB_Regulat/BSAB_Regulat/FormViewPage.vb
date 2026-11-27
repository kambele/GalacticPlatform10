

Imports System.Data.SqlClient
Imports System.Web

Public Class FormViewPage
    Inherits System.Web.UI.Page


    Public id As Integer
    Public formSubmissionVersion As form_submission_versions
    Public formSubmission As form_submissions
    Public formData As form_submission_data
    Public formStatus As form_status
    Public formType As form
    Public creator As user
    Public entity As entity
    Public entityGroup As entity_groups
    Public db As New BSABEntities
    Public statusStyle As String
    Public statusMessage As String
    Public IsReadOnly As Boolean
    Public UserLogginProfile As UserLoginProfile
    Public mainModule As [module]
    Public mainModuleDataID As String


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Try
                id = CInt(Request.QueryString("id"))
            Catch ex As Exception
                Dim b As Byte() = Convert.FromBase64String(Request.QueryString("id"))
                Dim url = System.Text.Encoding.UTF8.GetString(b)

                id = CInt(url)
            End Try


            formSubmission = db.form_submissions.Single(Function(f) f.id = id)
            formType = db.forms.Single(Function(f) f.id = formSubmission.form)



            formSubmissionVersion = db.form_submission_versions.Where(Function(f) f.form_submission = formSubmission.id).OrderByDescending(Function(f) f.id).First

            creator = db.users.Single(Function(f) f.id = formSubmission.creator)
            entity = db.entities.Single(Function(f) f.id = formSubmission.entity)
            entityGroup = db.entity_groups.Single(Function(f) f.id = entity.entity_group)

            If Not formType.module Is Nothing Then
                Try
                    mainModule = db.modules.Single(Function(f) f.id = formType.module)
                    Dim dd = db.form_submission_data.Where(Function(f) f.form = formType.id And f.form_module = mainModule.id And f.submission_version = formSubmissionVersion.id).First
                    mainModuleDataID = dd.data
                Catch ex As Exception

                End Try

            End If


            Dim countTotal As Integer = 0
            Dim countValid As Integer = 0
            For Each ff In formType.forms.Split(",")
                Dim fmi = Guid.Parse(ff)
                Dim fm = db.forms.Single(Function(f) f.id = fmi)
                For Each fff In fm.form_modules.Split(",")
                    Dim pid = CInt(fff)
                    Dim page = db.module_pages.Single(Function(f) f.id = pid)

                    If page.page_types.name = "Edit" Then

                        Try
                            formData = db.form_submission_data.Single(Function(f) f.form = formType.id And f.form_module_page = page.id And f.submission_version = formSubmissionVersion.id)
                            Dim fData = BSAB_Regulat.DatabaseHelp.GetModuleDataWhere(page.module, "id = " & formData.data)
                            Dim fRows = fData.Rows
                            Dim fRow = fRows(0)
                            For Each i In page.module_page_items.Where(Function(f) f.is_show)
                                If i.is_required Then
                                    If Not IsDBNull(fRow(i.module_items.database_column)) Then
                                        If i.module_items.data_types.name = "Decimal" Or i.module_items.data_types.name = "Integer" Or i.module_items.data_types.name = "Big Integer" Then
                                            If fRow(i.module_items.database_column) > 0 Then
                                                countValid = countValid + 1
                                            End If
                                        ElseIf i.module_items.data_types.name = "Boolean" Then
                                            If Not IsDBNull(fRow(i.module_items.database_column)) Then
                                                countValid = countValid + 1
                                            End If
                                        Else

                                            If fRow(i.module_items.database_column) <> "" Then
                                                countValid = countValid + 1
                                            End If
                                        End If

                                    End If
                                Else
                                    countValid = countValid + 1
                                End If

                                countTotal = countTotal + 1
                            Next

                        Catch ex As Exception
                            If db.form_submission_data.Where(Function(f) f.form = formType.id And f.form_module_page = page.id And f.submission_version = formSubmissionVersion.id).Count = 0 Then
                                Try
                                    Dim sdata = db.form_submission_data.Where(Function(f) f.form = formType.id And f.form_module = page.module_id And f.submission_version = formSubmissionVersion.id)

                                    If Not sdata Is Nothing Then
                                        If sdata.Count = 0 Then
                                            Dim conn As New SqlConnection(Helper.GetConnectionString())

                                            Dim defaultFields = ""
                                            Dim defaultValues = ""
                                            If formSubmission.system_defaults Is Nothing And formSubmission.system_defaults <> "" Then
                                                Try
                                                    Dim df = Newtonsoft.Json.JsonConvert.DeserializeObject(Of List(Of FormValue))(formSubmission.system_defaults)
                                                    If Not df Is Nothing Then
                                                        If df.Count > 0 Then
                                                            For Each ddff In df
                                                                defaultFields = defaultFields & "" & ddff.Name & ","
                                                                defaultValues = defaultValues & "'" & ddff.Value & "',"
                                                            Next
                                                        End If
                                                    End If
                                                Catch ex1 As Exception
                                                    Helper.log("Default: " & ex1.Message)
                                                    Helper.log("" & ex1.StackTrace)
                                                End Try
                                            End If



                                            Dim query = "INSERT INTO  " & page.module.database_table & " (" & defaultFields & "created_by, is_deleted, date_created) VALUES(" & defaultValues & "" & formSubmission.creator & ", 0, GETDATE()); SELECT SCOPE_IDENTITY();"
                                            Helper.log("Inserting: ...")
                                            Helper.log(query)
                                            Dim cmd As SqlCommand = New SqlCommand(query, conn)

                                            conn.Open()
                                            Dim iidentity = cmd.ExecuteScalar()
                                            conn.Close()






                                            Dim formData As New form_submission_data
                                            formData.is_deleted = 0
                                            formData.date_created = Date.Now
                                            formData.form = formType.id
                                            formData.form_module = page.module_id
                                            formData.form_module_page = page.id
                                            formData.data = CInt(iidentity)
                                            formData.submission_version = formSubmissionVersion.id

                                            db.form_submission_data.Add(formData)

                                            db.SaveChanges()
                                        Else
                                            Dim formData As New form_submission_data
                                            formData.is_deleted = 0
                                            formData.date_created = Date.Now
                                            formData.form = formType.id
                                            formData.form_module = page.module_id
                                            formData.form_module_page = page.id
                                            Dim sd = db.form_submission_data.Where(Function(f) f.form = formType.id And f.form_module = page.module_id And f.submission_version = formSubmissionVersion.id).First

                                            formData.data = sd.data
                                            formData.submission_version = formSubmissionVersion.id

                                            db.form_submission_data.Add(formData)

                                            db.SaveChanges()
                                        End If
                                    End If




                                Catch ex1 As Exception
                                    Response.Write(ex1.Message)
                                    Response.Write(ex1.StackTrace)
                                End Try


                            End If
                        End Try

                    End If


                Next



            Next

            If formSubmissionVersion.status <> 4 And formSubmissionVersion.status <> 5 And formSubmissionVersion.status <> 6 Then
                If countTotal = countValid Then
                    formSubmission.status = 3
                    formSubmissionVersion.status = 3
                End If

                If countTotal > 0 And countValid <> countTotal Then
                    formSubmission.status = 2
                    formSubmissionVersion.status = 2
                End If

                If countTotal > 0 And countValid = 0 Then
                    formSubmission.status = 1
                    formSubmissionVersion.status = 1
                End If
                db.SaveChanges()
            End If




            If formSubmissionVersion.status = 1 Then
                statusMessage = "This form is in No Data status, which means nothing has been filled in yet."
            End If

            If formSubmissionVersion.status = 2 Then
                statusMessage = "This form is in In Draft status, which means not all the fields are filled in"
            End If

            If formSubmissionVersion.status = 3 Then
                statusMessage = "This form is in Valid status, which means all required fields are filled in and ready for submission"
            End If

            If formSubmissionVersion.status = 4 Then
                statusMessage = "This form has been submitted and currently under review"
            End If

            If formSubmissionVersion.status = 1 Or formSubmissionVersion.status = 2 Or formSubmissionVersion.status = 3 Then


                If Helper.IsFormDataOwner(formSubmission, db) Then
                    IsReadOnly = False
                Else
                    IsReadOnly = True
                End If
            Else
                IsReadOnly = True
            End If

            If Not Helper.IsFormOwner(formSubmission, db) Then
                '' Response.Redirect("AccessDenied")
            End If

        Catch ex As Exception
            ''Response.Redirect("AccessDenied")
        End Try


    End Sub

End Class