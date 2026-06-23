using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WMSLogic.Observers
{
    public static class DataChangeNotifier
    {
        public static event Action<string>? OnDataChanged;

        public static void Notify(string message)
        {
            OnDataChanged?.Invoke(message);
        }
    }
}
