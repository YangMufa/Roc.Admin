namespace Roc.Admin.Infrastructure;

using Roc.Admin.Application.Services;

class Program {
    public static void Main(string[] args) {
        PasswordHasherService passwordHasherService = new PasswordHasherService();
        string password = "RocAdmin";
        string hspw = passwordHasherService.Hash(password);
        Console.WriteLine(hspw);
        Console.WriteLine(passwordHasherService.Verify(hspw,password));
    }
}