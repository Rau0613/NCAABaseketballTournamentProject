using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrackerUI
{
    public static class UIHelpers
    {
        public static void BindList(ListControl control, object dataSource, string displayMember)
        {
            control.DataSource = null;
            control.DataSource = dataSource;
            control.DisplayMember = displayMember;
        }
    }
}
