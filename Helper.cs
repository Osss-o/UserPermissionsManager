
namespace UserPermissionsManager
{
    public static class Helper
    {
       private static int IdCount = 1000;
       public static int GenerateId()
       {
          return IdCount++;
       }
        
    }
    
}
