

using System.Security;

namespace UserPermissionsManager
{
    public class PersonUser:User
    {
        public DateTime Birthdate {  get; set; }
        public int Age
        {
            get
            {
                int currentYear= DateTime.Now.Year;
                int birthday = Birthdate.Year;
                int age = currentYear - birthday;
                return age;
            }
        }
        public StatusPer Status { get; set; }
       
        public override string ShowInfoUser()
        {
            return $"{base.ShowInfoUser()},Birthdate{Birthdate},Age{Age},Status{Status}";
        }
        
    } 
}
