namespace GreenSite.Data
{
    public class SeedUsers
    {
        public static async Task SeedUser(UserManager<User> userManager)
        {
            string email = "haniazipser2004@gmail.com";
            string password = "123456";

            if (await userManager.FindByEmailAsync(email) == null)
            {
                var user = new User { UserName = email, Email = email };
                var result = await userManager.CreateAsync(user, password);
            
                if (result.Succeeded)
                {
                    Console.WriteLine("Użytkownik utworzony!");
                }
                else
                {
                    Console.WriteLine("Nie udało się utworzyć użytkownika:");
                    foreach (var error in result.Errors)
                        Console.WriteLine(error.Description);
                }
            }
        }
    }
}
