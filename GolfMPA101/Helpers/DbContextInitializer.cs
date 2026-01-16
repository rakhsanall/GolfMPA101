using GolfMPA101.Models;
using GolfMPA101.ViewModels.Admin;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GolfMPA101.Helpers
{
    public class DbContextInitializer
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _congifuration;
        private readonly AdminVM _admin;


     
        public DbContextInitializer(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager, IConfiguration congifuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _congifuration = congifuration;
            _admin = _congifuration.GetSection("AdminSettings").Get<AdminVM>() ?? new();
        }
        public async Task InitializeDbAsync()
        {
            await CreateRoles();
            await CreateAdmin();
        }

        public async Task CreateRoles()
        {
            await _roleManager.CreateAsync(new()
            {
                Name = "Admin"
            });
            await _roleManager.CreateAsync(new()
            {
                Name = "Member"
            });
           
        }

        public async Task CreateAdmin()
        {
            AppUser user = new()
            {
                UserName = _admin.Username,
                Email = _admin.Email,

            };
            var result = await _userManager.CreateAsync(user, _admin.Password);
            if (result.Succeeded)
            {
               await _userManager.AddToRoleAsync(user, "Admin");
            }
        }
    }
}
