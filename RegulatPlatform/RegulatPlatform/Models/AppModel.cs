using BSAB_RegulatGen;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using ThePlatformCore.Utils;
using Helper = ThePlatformCore.Utils.Helper;

namespace ThePlatformCore.Models
{
    public class AppModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public IList<AppMenu> appMenus { get; set; }

        public IList<AppViewType> viewTypes { get; set; }

        public AppModel() {


        }

        public void init()
        {
            


            
        }

    }
    public class AppMenu
    {
        public string Key { get; set; }
        public string Title { get; set; }
        public bool Expanded { get; set; }
        public bool Active { get; set; }
        public bool Focused { get; set; }
        public bool Folder { get; set; }
        public string ExtraClasses { get; set; }
        public string Tooltip { get; set; }
        public bool? Selected { get; set; }
        public IList<AppMenu> Children { get; set; }
        public AppMenuDefinition AppMenuDefinition { get; set; }

    }

    public class AppMenuDefinition
    {

        public AppMenuDefinition()
        {
            appViewProperties = new Dictionary<string, object>();
        }

        public string Key { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Sort_Order { get; set; }
        public string ViewType { get; set; }
        public bool IsDebug { get; set; }
        public Dictionary<string, object> appViewProperties { get; set; }
    }

    public class AppViewType
    {

        public const string LIST_VIEW = "ListView";
        public const string GRID_VIEW = "GridView";
        public const string SCROLLABLE_VIEW = "ScrollView";
        public const string IFRAME_VIEW = "IFrameView";
        public const string TABLE_VIEW = "TableView";
        public string Name { get; set; }
        
        public IList<AppViewProperty> Properties { get; set; }
        public AppViewType() {
           
            Properties = new List<AppViewProperty>();
        }
    }

    public class AppViewProperty
    {

        public string Name { get; set; }
        public string Description { get; set; }
        public int ControlType { get; set; }
        public string DefaultVaule { get; set; }
        public Dictionary<string, object> Options { get; set; }
    }
    public class ControlType
    {
        public const int SHORT_TEXT = 1;
        public const int LONG_TEXT = 2;
        public const int DROPDOWN = 3;
        public const int CHECKBOX = 4;
        public const int HTML = 5;
    }
    




}


