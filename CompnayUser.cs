

using System.Security;

namespace UserPermissionsManager
{
    public class CompanyUser : User
    {
        public string UnifiedNumber { get; set; }
        public DateTime ExpirDate { get; set; }
        public bool IsExpired => DateTime.Now > ExpirDate;
        public void HoldPermission(Permissions permission)
        {
            permission.HoldPermission();
        }
        public override string ShowInfoUser()
        {
            return $"{base.ShowInfoUser()}+UnifiedNumber{UnifiedNumber},ExpirDate{ExpirDate}IsExpired{IsExpired}";
        }
        
    }
}
