
Imports System.Web.Http

Namespace AppStart

    Public Class WebApiConfig

        Public Shared Sub Register(configuration As HttpConfiguration)

            '// Web API routes
            configuration.MapHttpAttributeRoutes()

            configuration.
                          Routes.
                          MapHttpRoute(
                                      "API Default",
                                      "api/{controller}/{id}",
                                       New With {Key .id = RouteParameter.Optional}
                          )
        End Sub

    End Class

End Namespace