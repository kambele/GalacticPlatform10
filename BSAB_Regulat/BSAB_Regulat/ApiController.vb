Imports System.Net
Imports System.Web.Http
Imports System.Web.Http.Description
Imports Microsoft.Owin
Imports BSAB
Imports BSAB.Helper
Imports System.Web.Mvc
Imports System.Text.Json
Imports Newtonsoft.Json.Linq
Imports System.Configuration
Imports Newtonsoft.Json
Imports System.IO
Imports System.Text
Imports System.Data.Entity.Core.Mapping
Imports BSAB_Regulat.Helper
Imports System.Security.Cryptography

Public Class BSABApi
    Inherits ApiController

    ' POST: api/payments
    <Web.Http.HttpPost>
    <ResponseType(GetType(ResponseAPI))>
    Function PostData(ByVal data As JObject) As IHttpActionResult
        Dim res As New ResponseAPI
        Dim moduleName As String = ""
        Dim pageName As String = ""
        Dim actionName As String = ""
        Dim dataID As String = ""
        Dim m As [module]
        Dim db As New BSABEntities
        Dim values As New List(Of FormValue)
        Dim values1 As New List(Of FormValue)
        Dim dick As New Dictionary(Of String, Object)
        Dim IsControl = False
        For Each f In data
            IsControl = False
            If f.Key = "moduleName" Then
                moduleName = f.Value.ToString
                IsControl = True
            End If
            If f.Key = "pageName" Then
                pageName = f.Value.ToString
                IsControl = True
            End If
            If f.Key = "actionName" Then
                actionName = f.Value.ToString
                IsControl = True
            End If
            If f.Key = "dataID" Then
                dataID = f.Value.ToString
                IsControl = True
            End If

        Next

        Try
            m = db.modules.Single(Function(f) f.slug = moduleName)


            For Each f In data
                For Each i In m.module_items
                    If i.database_column = f.Key Then
                        values.Add(New FormValue(f.Key, f.Value))

                    End If
                Next

                dick.Add(f.Key, f.Value)
            Next
            Dim id As Integer = 0

            If Not pageName Is Nothing Then
                Dim p = db.module_pages.First(Function(f) f.name = pageName)
                Dim forms As New Dictionary(Of String, String)
                For Each f In values
                    forms.Add(f.Name, f.Value)
                Next
                If p.page_types.name = "Add" Then
                    Dim iid = Helper.CreateModulePageDataAPI(p, 0, "", forms, Nothing, Nothing, "")
                    id = CInt(iid)
                End If
                If p.page_types.name = "Edit" Then
                    Dim iid = Helper.UpdateModulePageDataAPI(p, id, "", forms, Nothing, "")
                    id = CInt(iid)
                End If
            ElseIf Not moduleName Is Nothing Then
                If actionName = "create" Then
                    id = CreateModuleData(m, 0, "", values)
                    res.message = m.name & " created."
                End If

                If actionName = "update" Then
                    id = UpdateModuleData(m, dataID, "", values)
                    res.message = m.name & " update."
                End If
            End If






            Dim resultData As New Dictionary(Of String, Object)

            If id > 0 Then
                Dim dataSet = DatabaseHelp.GetModuleData(m, id)
                If Not dataSet Is Nothing Then
                    Dim row = dataSet.Rows
                    If Not row Is Nothing Then
                        If row.Count > 0 Then
                            Dim r = row(0)
                            For Each c As DataColumn In r.Table.Columns
                                resultData.Add(c.ColumnName, r(c.ColumnName))
                            Next
                        End If
                    End If
                End If
            End If

            res.status = "SUCCESS"
            res.data = resultData
            Helper.log("Success: " & JsonConvert.SerializeObject(res))
            'Try
            '    If m.slug = "transactions" Then
            '        Helper.log("Transaction Incoming...")
            '        If dick.ContainsKey("account") Then
            '            Helper.log("Transaction Incoming: Account: " & dick("account").ToString)

            '            For Each a In ConfigurationManager.AppSettings.Get("MarisAccount").ToString.Split(",")
            '                If dick("account").ToString.Contains(a) Then
            '                    Try
            '                        Helper.log("Transaction Incoming: Maris Account: " & dick("account").ToString)
            '                        Dim marisDick As New Dictionary(Of String, Object)
            '                        marisDick.Add("amount", dick("transaction_amount"))
            '                        Dim mobileNumber = dick("reference")
            '                        Dim mb = mobileNumber.ToString
            '                        If mb.StartsWith("81") And mb.Length = 9 Then
            '                            mb = "264" & mb
            '                        End If
            '                        If mb.StartsWith("+264") Then
            '                            mb = mb.Replace("+264", "264")
            '                        End If
            '                        ''Remove zeros at the beginning of the reference
            '                        If mb.StartsWith("081") Then
            '                            mb = "264" & mb.Substring(1)
            '                        End If
            '                        If mb.StartsWith("0081") Then
            '                            mb = "264" & mb.Substring(2)
            '                        End If
            '                        If mb.StartsWith("00081") Then
            '                            mb = "264" & mb.Substring(3)
            '                        End If
            '                        If mb.StartsWith("000081") Then
            '                            mb = "264" & mb.Substring(4)
            '                        End If
            '                        If mb.StartsWith("0000081") Then
            '                            mb = "264" & mb.Substring(5)
            '                        End If
            '                        If mb.StartsWith("00000081") Then
            '                            mb = "264" & mb.Substring(6)
            '                        End If
            '                        If mb.StartsWith("000000081") Then
            '                            mb = "264" & mb.Substring(7)
            '                        End If

            '                        If mb.StartsWith("026481") Then
            '                            mb = mb.Substring(1)
            '                        End If
            '                        If mb.StartsWith("0026481") Then
            '                            mb = mb.Substring(2)
            '                        End If
            '                        If mb.StartsWith("00026481") Then
            '                            mb = mb.Substring(3)
            '                        End If
            '                        If mb.StartsWith("000026481") Then
            '                            mb = mb.Substring(4)
            '                        End If
            '                        If mb.StartsWith("0000026481") Then
            '                            mb = mb.Substring(5)
            '                        End If
            '                        If mb.StartsWith("00000026481") Then
            '                            mb = mb.Substring(6)
            '                        End If
            '                        If mb.StartsWith("000000026481") Then
            '                            mb = mb.Substring(7)
            '                        End If

            '                        ''Check if final number is not greater than 12 digits
            '                        If mb.StartsWith("26481") And mb.Length > 12 Then
            '                            mb = mb.Substring(0, 12)
            '                        End If

            '                        If Not mb.StartsWith("26481") Then
            '                            If mb.StartsWith("02") Then
            '                                mb = mb.Substring(1)
            '                            End If
            '                            If mb.StartsWith("002") Then
            '                                mb = mb.Substring(2)
            '                            End If
            '                            If mb.StartsWith("0002") Then
            '                                mb = mb.Substring(3)
            '                            End If
            '                            If mb.StartsWith("00002") Then
            '                                mb = mb.Substring(4)
            '                            End If
            '                            If mb.StartsWith("000002") Then
            '                                mb = mb.Substring(5)
            '                            End If
            '                            If mb.StartsWith("0000002") Then
            '                                mb = mb.Substring(6)
            '                            End If
            '                            If mb.StartsWith("00000002") Then
            '                                mb = mb.Substring(7)
            '                            End If

            '                            If mb.StartsWith("2") And mb.Length > 9 Then
            '                                mb = mb.Substring(0, 9)
            '                            End If
            '                            Helper.log("ID: Agent")
            '                        Else
            '                            Helper.log("ID: MSISDN")
            '                        End If


            '                        Helper.log("Transaction Incoming: Maris Reference: " & mb)
            '                        marisDick.Add("mobileNumber", mb)
            '                        marisDick.Add("senderAccountNumber", dick("account"))
            '                        marisDick.Add("senderTransactionNumber", dick("trace_identifier"))
            '                        marisDick.Add("senderCode", ConfigurationManager.AppSettings.Get("MarisSenderCode"))
            '                        marisDick.Add("senderName", ConfigurationManager.AppSettings.Get("MarisSenderName"))
            '                        marisDick.Add("senderDescription", "Maris Account Credit")

            '                        Helper.log("Maris Account Credit")
            '                        Helper.log(Newtonsoft.Json.JsonConvert.SerializeObject(marisDick))
            '                        Dim marisApiUrl = ConfigurationManager.AppSettings.Get("MarisAPIUrl")
            '                        Helper.log(marisApiUrl)
            '                        Dim endpoint = marisApiUrl
            '                        Log("Initiate Broadcast: " & endpoint)
            '                        Try
            '                            Dim myReq As HttpWebRequest = HttpWebRequest.Create(endpoint)
            '                            myReq.Method = "POST"
            '                            myReq.ContentType = "application/json"



            '                            Dim PostString As String = JsonConvert.SerializeObject(marisDick)
            '                            Dim byteArray As Byte() = Encoding.UTF8.GetBytes(PostString)
            '                            myReq.ContentLength = byteArray.Length

            '                            Dim dataStream As Stream = myReq.GetRequestStream()
            '                            dataStream.Write(byteArray, 0, byteArray.Length)
            '                            dataStream.Close() 'sends request

            '                            Dim myResp As HttpWebResponse = myReq.GetResponse()
            '                            Dim responsestream As Stream = myResp.GetResponseStream
            '                            Dim responsereader As New StreamReader(responsestream)
            '                            Dim responsereadstring As String = responsereader.ReadToEnd

            '                            Log("Broadcast Success: " & responsereadstring)
            '                            Dim marisHandShake = JsonConvert.DeserializeObject(Of MarisResponse)(responsereadstring)
            '                            Dim updates As New List(Of FormValue)
            '                            updates.Add(New FormValue("maris_response", responsereadstring))
            '                            updates.Add(New FormValue("maris_response_code", marisHandShake.response.code))
            '                            updates.Add(New FormValue("maris_response_message", marisHandShake.response.message))
            '                            updates.Add(New FormValue("maris_response_transaction_date", Date.Parse(marisHandShake.response.transactionDate).ToString("yyyy-MM-dd HH:mm")))
            '                            updates.Add(New FormValue("maris_transaction_number", marisHandShake.response.transactionNumber))
            '                            updates.Add(New FormValue("maris_mobile_number", marisHandShake.mobileNumber))
            '                            updates.Add(New FormValue("maris_amount", marisHandShake.amount))
            '                            If marisHandShake.response.code = "0000" Then
            '                                updates.Add(New FormValue("process_status", "Success"))
            '                            Else
            '                                updates.Add(New FormValue("process_status", "Failed"))
            '                            End If

            '                            updates.Add(New FormValue("process_date", Date.Now.ToString("yyyy-MM-dd HH:mm")))

            '                            ''Update Transaction 
            '                            id = UpdateModuleData(m, id, "", updates)
            '                        Catch ex As Exception

            '                            Dim updates As New List(Of FormValue)
            '                            updates.Add(New FormValue("maris_response", ex.Message))
            '                            updates.Add(New FormValue("process_status", "Failed"))
            '                            updates.Add(New FormValue("process_date", Date.Now.ToString("yyyy-MM-dd HH:mm")))
            '                            ''Update Transaction 
            '                            id = UpdateModuleData(m, id, "", updates)


            '                            Log("Broadcast Error: " & ex.Message)
            '                            Log("Broadcast Error: " & ex.StackTrace)
            '                        End Try
            '                    Catch ex As Exception
            '                        Helper.log(ex.Message)
            '                        Helper.log(ex.StackTrace)
            '                    End Try

            '                End If


            '            Next



            '        End If
            '    End If



            'Catch ex As Exception
            '    Helper.log(ex.Message)
            '    Helper.log(ex.StackTrace)
            'End Try


        Catch ex As Exception
            res.status = "FAILED"
            res.message = ex.Message
            res.data = ex
        End Try







        Return Ok(res)


    End Function

End Class

Public Class MarisResponseData
    Public Property code As String
    Public Property message As String
    Public Property transactionDate As String
    Public Property transactionNumber As Long
End Class

Public Class MarisResponse
    Public Property additionalData As Object()
    Public Property amount As Decimal
    Public Property mobileNumber As String
    Public Property response As MarisResponseData
    Public Property senderAccountNumber As String
    Public Property senderTransactionNumber As String
End Class