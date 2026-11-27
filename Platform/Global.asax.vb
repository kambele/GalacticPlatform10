Imports System.Web.Http
Imports System.Web.Optimization

Public Class Global_asax
    Inherits HttpApplication



    Sub Application_Start(sender As Object, e As EventArgs)
        ' Fires when the application is started
        RouteConfig.RegisterRoutes(RouteTable.Routes)
        BundleConfig.RegisterBundles(BundleTable.Bundles)

        RouteTable.Routes.
                      MapHttpRoute(
                                  "API Default",
                                  "api/{controller}/{id}",
                                   New With {Key .id = RouteParameter.Optional}
                      )



    End Sub
End Class