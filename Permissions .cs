

using System.Diagnostics.Metrics;
using System.Security;

namespace UserPermissionsManager
{
    public class Permissions : User
    {
       
        public bool IsHold { get; private set; } = false;
        public void HoldPermission()
        {
            IsHold = true;
        }
        public override string ShowInfoPer()
        {
            return $"{base.ShowInfoPer}+IsHold:{IsHold}";
        }

    }
 
}
