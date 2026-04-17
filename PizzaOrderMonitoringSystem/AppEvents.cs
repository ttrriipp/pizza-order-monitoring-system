using System;

namespace PizzaOrderMonitoringSystem
{
    public static class AppEvents
    {
        public static event EventHandler DataChanged;

        public static void RaiseDataChanged()
        {
            EventHandler handler = DataChanged;
            if (handler != null)
            {
                handler(null, EventArgs.Empty);
            }
        }
    }
}
