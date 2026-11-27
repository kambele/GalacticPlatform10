using ThePlatformCore.Models;

namespace ThePlatformCore.Utils
{
    public class Helper
    {
        public static void AssignSubMenuToMenu(IList<AppMenu> menus, AppMenu appMenu, string id)
        {
            foreach (var menu in menus)
            {
                if (menu.Key == id)
                {
                    menu.Children.Add(appMenu);
                }
                else
                {
                    if (menu.Children.Count > 0)
                    {
                         AssignSubMenuToMenu( menu.Children, appMenu, id);
                    }
                }
            }
        }

        public static void RemoveMenu(IList<AppMenu> menus, string id)
        {
            var index = 0;
            var remove = 0;
            var found = false;
            foreach (var menu in menus)
            {
                if (menu.Key == id)
                {
                    remove = index;
                    found = true;
                }
                else
                {
                    if (menu.Children.Count > 0)
                    {
                        RemoveMenu(menu.Children, id);
                    }
                }

                index++;
            }
            if (found)
            {
                menus.RemoveAt(remove);
            }


        }

        public static void UpdateMenu(IList<AppMenu> menus, AppMenu appMenu, string id, ref AppModel appModel, Dictionary<string, string> values1)
        {
            foreach (var menu in menus)
            {
                if (menu.Key == id)
                {
                    menu.Title = appMenu.Title;
                    menu.Key = appMenu.Key;
                    menu.AppMenuDefinition.Name = appMenu.AppMenuDefinition.Name;
                    menu.AppMenuDefinition.Sort_Order = appMenu.AppMenuDefinition.Sort_Order;
                    menu.AppMenuDefinition.ViewType = appMenu.AppMenuDefinition.ViewType;

                    foreach (var vt in appModel.viewTypes)
                    {
                        if (vt.Name == menu.AppMenuDefinition.ViewType)
                        {
                            foreach (var p in vt.Properties)
                            {
                                if (menu.AppMenuDefinition.appViewProperties.ContainsKey(p.Name))
                                {
                                    menu.AppMenuDefinition.appViewProperties[p.Name] = values1[p.Name];
                                }
                                else
                                {
                                    if (values1.ContainsKey(p.Name))
                                    {
                                        menu.AppMenuDefinition.appViewProperties.Add(p.Name, values1[p.Name]);
                                    }

                                }
                            }
                        }
                    }
                }
                else
                {
                    if (menu.Children.Count > 0)
                    {
                        UpdateMenu(menu.Children, appMenu, id, ref appModel, values1);
                    }
                }
            }

        }

        public static void ExpandMenu(IList<AppMenu> menus)
        {
            foreach (var menu in menus)
            {
                if (menu.Children != null)
                {
                    if (menu.Children.Count > 0)
                    {
                        menu.Expanded = true;

                        ExpandMenu(menu.Children);
                    }
                    else
                    {
                        menu.Expanded = false;
                    }
                }
            }

        }

        public static AppMenu GetMenu(IList<AppMenu> menus, string id)
        {
            var foundqMenu = new AppMenu();
            foreach (var menu in menus)
            {
                if (menu.Key == id)
                {
                    foundqMenu = menu;
                }
                else
                {
                    if (menu.Children.Count > 0)
                    {
                        foundqMenu = GetMenu(menu.Children, id);
                    }
                }
            }
            return foundqMenu;
        }

        public static IList<AppMenu> GetAllMenus(IList<AppMenu> menus, AppMenu appMenu, string id)
        {
            foreach (var menu in menus)
            {
                if (menu.Key == id)
                {
                    menu.Children.Add(appMenu);
                }
                else
                {
                    if (menu.Children.Count > 0)
                    {
                        AssignSubMenuToMenu(menu.Children, appMenu, id);
                    }
                }
            }
            return menus;
        }

    }
}
