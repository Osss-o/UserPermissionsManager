using Microsoft.VisualBasic;
using System;
using System.Security;
using UserPermissionsManager;


var Person = new PersonUser()
{

    Name = "Osama",
    Email = "dsfs@fsds.com",
    Birthdate = new DateTime(2005,6,10),
    PhoneNumber = "1234567890",
    Status =StatusPer.Married,
};
Console.WriteLine($"{Person.Id},{Person.Name},{Person.Email},{Person.Status},");
Console.WriteLine($"{Person.PhoneNumber},{Person.Birthdate.ToString("dd-MM-yyyy")},{Person.Age}, ");
var Company = new CompanyUser() 
{
    UnifiedNumber = ("254888"),
    Name = ("Coderz"),
    PhoneNumber = "12345",
    Email = "coderz@gmailcom",
    ExpirDate = new DateTime(2016,9,12)

};
Console.WriteLine($"{Company.Id},{Company.UnifiedNumber},{Company.Name},{Company.PhoneNumber}");
Console.WriteLine($"{Company.Email},{Company.ExpirDate.Year},{Company.IsExpired},");

var p1 = new Permissions { Name = "Administrative Privileges" };
var p2 = new Permissions { Name = "Role-Based Privileges" };
var p3 = new Permissions { Name = "Object-Level Permissions" };
var p4 = new Permissions { Name = "Explicit / Implicit Permissions" };
var p5 = new Permissions { Name = "Administrator" };

Person.AddPermission(new List<Permissions> { p1, p2, p3,});

  foreach (var p in Person._permission)
    Console.WriteLine($"Permission Id: {p.Id}, Name: {p.Name}, IsHold: {p.IsHold}");

Company.AddPermission(new List<Permissions> { p4, p5 });
      foreach (var p in Company._permission)
        Console.WriteLine($"Permission Id: {p.Id}, Name: {p.Name}, IsHold: {p.IsHold}");

Person.RemovePermission(p3);