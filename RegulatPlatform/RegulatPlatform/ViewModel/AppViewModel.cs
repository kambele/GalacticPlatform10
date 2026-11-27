using BSAB_RegulatGen;
using System.Data;
using ThePlatformCore.Models;

namespace ThePlatformCore.ViewModel
{
    public class AppViewModel
    {
        public string Id { get; set; }
        public string dataID { get; set; }
        public string Title { get; set; }
        public string ReturnUrl { get; set; }
        public string Description { get; set; }
        public string Author { get; set; }  
        public module Module { get; set; }
        public app App { get; set; }
        public AppMenu Menu { get; set; }   
        public AppModel AppModel { get; set; }   
        public List<AppViewType> ViewTypes { get; set; }   
        public module_pages Page { get; set; }
        public DataTable DataTable { get; set; }
        public Dictionary<string,object> Session { get; set; }
        public Dictionary<string,string> Form { get; set; }
        public BSABEntities Db { get; set; }
        public BSAB_RegulatGen.user AppUser { get; set; }
        public List<BSAB_RegulatGen.FormValue> Hiddens { get; set; }
        public AppViewModel() {
            ViewTypes = new List<AppViewType>();

            //Default Value
            var booleanOptions = new Dictionary<string, object>();
            booleanOptions.Add("false", "false");
            booleanOptions.Add("true", "true");


            //ListView
            AppViewType appViewTypeListView = new AppViewType();
            appViewTypeListView.Name = "ListView";
            appViewTypeListView.Properties.Add(new AppViewProperty() { Name = "HeaderContainer", Description = "", ControlType = ControlType.LONG_TEXT });
            appViewTypeListView.Properties.Add(new AppViewProperty() { Name = "FooterContainer", Description = "", ControlType = ControlType.LONG_TEXT });
            appViewTypeListView.Properties.Add(new AppViewProperty() { Name = "RowContainer", Description = "", ControlType = ControlType.LONG_TEXT });
            appViewTypeListView.Properties.Add(new AppViewProperty() { Name = "Query", Description = "", ControlType = ControlType.LONG_TEXT });


            AppViewType appViewTypeScrollView = new AppViewType();
            appViewTypeScrollView.Name = "ScrollView";
            appViewTypeScrollView.Properties.Add(new AppViewProperty() { Name = "ViewContainer", Description = "", ControlType = ControlType.LONG_TEXT });
            appViewTypeScrollView.Properties.Add(new AppViewProperty() { Name = "Query", Description = "", ControlType = ControlType.LONG_TEXT });


            AppViewType appViewTypeGridView = new AppViewType();
            appViewTypeGridView.Name = "GridView";
            appViewTypeGridView.Properties.Add(new AppViewProperty() { Name = "Columns", Description = "Number of Column", ControlType = ControlType.SHORT_TEXT });
            appViewTypeGridView.Properties.Add(new AppViewProperty() { Name = "GridContainer", Description = "Grid Container", ControlType = ControlType.SHORT_TEXT });
            appViewTypeGridView.Properties.Add(new AppViewProperty() { Name = "Query", Description = "Query", ControlType = ControlType.SHORT_TEXT });

            AppViewType appViewTypeIFrameView = new AppViewType();
            appViewTypeIFrameView.Name = "IFrameView";
            appViewTypeIFrameView.Properties.Add(new AppViewProperty() { Name = "URL", Description = "URL Source of the Frame", ControlType = ControlType.SHORT_TEXT });
            appViewTypeIFrameView.Properties.Add(new AppViewProperty() { Name = "FrameHeight", Description = "Frame Height", ControlType = ControlType.SHORT_TEXT, DefaultVaule = "100%" });
            appViewTypeIFrameView.Properties.Add(new AppViewProperty() { Name = "FrameBorder", Description = "Frame Boarder", ControlType = ControlType.SHORT_TEXT, DefaultVaule = "0" });
            appViewTypeIFrameView.Properties.Add(new AppViewProperty() { Name = "AllowFullscreen", Description = "Allow Fullscreen", ControlType = ControlType.DROPDOWN, DefaultVaule = "false", Options = booleanOptions });

            AppViewType appViewTable = new AppViewType();
            appViewTable.Name = "TableView";
            appViewTable.Properties.Add(new AppViewProperty() { Name = "Css", Description = "", ControlType = ControlType.SHORT_TEXT  });           
            appViewTable.Properties.Add(new AppViewProperty() { Name = "THead", Description = "<th></th>", ControlType = ControlType.LONG_TEXT });           
            appViewTable.Properties.Add(new AppViewProperty() { Name = "TRow", Description = "<td></td>", ControlType = ControlType.LONG_TEXT });
            appViewTable.Properties.Add(new AppViewProperty() { Name = "TFoot", Description = "<th></th>", ControlType = ControlType.LONG_TEXT });
            appViewTable.Properties.Add(new AppViewProperty() { Name = "Query", Description = "SELECT * FROM table1", ControlType = ControlType.LONG_TEXT });


            ViewTypes.Add(appViewTypeListView);
            ViewTypes.Add(appViewTypeScrollView);
            ViewTypes.Add(appViewTypeGridView);
            ViewTypes.Add(appViewTypeIFrameView);
            ViewTypes.Add(appViewTable);

        }
    }
}
