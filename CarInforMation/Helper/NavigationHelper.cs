using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarInforMation.Helper
{
    public static class NavigationHelper
    {
        private static readonly Dictionary<string, UserControl> Pages = new();

        public static T Open<T>(Control container)
            where T : UserControl, new()
        {
            string key = typeof(T).Name;

            if (!Pages.ContainsKey(key))
                Pages[key] = new T();

            container.Controls.Clear();

            Pages[key].Dock = DockStyle.Fill;

            container.Controls.Add(Pages[key]);

            Pages[key].BringToFront();

            return (T)Pages[key];
        }
    }
}

/*
 NavigationHelper.Open<DashboardPage>(panelMain);

NavigationHelper.Open<CarsPage>(panelMain);

NavigationHelper.Open<EmployeesPage>(panelMain);
 */