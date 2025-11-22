

using System.Security;
using System.Xml.Linq;

namespace UserPermissionsManager
{
    public abstract class User
    {
        public int Id
        {
            get
            {
                return Helper.GenerateId();
            }
        }
        private string _Name { get; set; }
        public string Name
        {
            get
            {
                return _Name;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    _Name = "InvalidName";
                }
                else
                {
                    _Name = value;
                }
            }

        }
        private string _PhoneNumber { get; set; }
        public string PhoneNumber
        {
            get
            {
                return _PhoneNumber;
            }
            set
            {
                if (value.Length == 10)
                {
                    _PhoneNumber = value;
                }
                else
                {
                    _PhoneNumber = "InvalidNumber";
                }
            }
        }
        private string _Email { get; set; }
        public string Email
        {
            get
            {
                return _Email;
            }
            set
            {
                if (value.Contains("@") && value.Contains("."))
                {
                    _Email = value;

                }
                else
                {
                    _Email = "InvalidEmail";

                }
            }

        }
        public bool IsHold { get; private set; } = false;
        public List<Permissions> _permission  = new List<Permissions>();
        public void AddPermission(Permissions permission)
        {
            _permission.Add(permission);
        }
        public void AddPermission(List<Permissions> permissions)
        {
            _permission.AddRange(permissions);
        }
        public void RemovePermission(Permissions permission)
        {
            _permission.Remove(permission);
        }
        public virtual string ShowInfoUser()
        {
            return $"Id{Id},Name{Name},PhoneNumber{PhoneNumber}Email{Email}";
        }
        public virtual string ShowInfoPer()

        {
            return $"Id{Id},_Name{Name}";
        }
        public List<Permissions> SearchPermissions(string? name, bool? isHold)
        {
            var results = _permission.Where(p =>(string.IsNullOrEmpty(name) ||
                    ( p.Name.Trim().ToLower().Contains(name.ToLower()))) ||
                    (isHold.HasValue || p.IsHold == isHold.Value)) .ToList();
            return results;
        }
    
    } 
}
