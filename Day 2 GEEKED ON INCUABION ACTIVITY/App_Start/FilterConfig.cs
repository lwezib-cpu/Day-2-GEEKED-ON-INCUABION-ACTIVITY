using System.Web;
using System.Web.Mvc;

namespace Day_2_GEEKED_ON_INCUABION_ACTIVITY
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
