using AspNetCoreGeneratedDocument;
using Company.BLL.Interfaces;
using Company.DAL.Models;
using Company.PL.DTOS;
using Company.PL.Healper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Company.PL.Controllers
{
    public class RoleController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<AppUser> _userManager;
        public RoleController(RoleManager<IdentityRole> roleManager ,
                               UserManager<AppUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }


        [HttpGet]
        public async Task<IActionResult> Index(string? SearchInput)
        {
            IEnumerable<RoleDTO> Roles;
            if (string.IsNullOrEmpty(SearchInput))
            {
                 Roles = _roleManager.Roles.Select(R => new RoleDTO()
                {
                    Id = R.Id,
                    Name = R.Name
                });
            }
            else
            {
                 Roles = _roleManager.Roles.Select(R => new RoleDTO()
                {
                    Id = R.Id,
                    Name = R.Name
                }).Where(R => R.Name.ToLower().Contains(SearchInput.ToLower()));
            }
            return View(Roles);
        }


        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(RoleDTO model)
        {
            if (ModelState.IsValid)
            {
                var Role = await _roleManager.FindByNameAsync(model.Name);
                if (Role is null)
                {
                    Role = new IdentityRole()
                    {
                        Name = model.Name,
                    };
                    var result = await _roleManager.CreateAsync(Role);
                    if (result.Succeeded)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(string? id, string ViewName = "Details")
        {
            if (id is null) return BadRequest(" Invalid Id!");

            var Role = await _roleManager.FindByIdAsync(id);
            if (Role is null)
            {
                return NotFound(new { StatusCode = 404, Message = $"User with Id: {id} is not found." });
            }
            var dto = new RoleDTO()
            {
                Id = Role.Id,
                Name = Role.Name
            };
            return View(ViewName, dto);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string? id)
        {
            return await Details(id, "Edit");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] string id, RoleDTO model)
        {
            if (ModelState.IsValid)
            {
                if (id != model.Id) return BadRequest("Invalid !");
                var Role = await _roleManager.FindByIdAsync(id);
                {
                    Role.Id = model.Id;
                    Role.Name = model.Name;
                }
                ;
                var result = await _roleManager.UpdateAsync(Role);
                if (result.Succeeded)
                {
                    return RedirectToAction(nameof(Index));
                }
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(string? id)
        {

            return await Details(id, "Delete");
        }

        [HttpPost]
        public async Task<IActionResult> Delete([FromRoute] string id, RoleDTO model)
        {
            if (ModelState.IsValid)
            {
                if (id != model.Id) return BadRequest("Invalid !");
                var Role = await _roleManager.FindByIdAsync(id);
                {
                    Role.Id = model.Id;
                    Role.Name = model.Name;
                }
                ;
                var result = await _roleManager.DeleteAsync(Role);
                if (result.Succeeded)
                {
                    return RedirectToAction(nameof(Index));
                }
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> AddOrRemoveUsers(string roleId)
        {
            var role = await _roleManager.FindByIdAsync(roleId);
            if (role is null) return NotFound();
            ViewData["RoleId"] = roleId;
            var usersInRole = new List<UsersInRoleViewDTO>();
            var users = await _userManager.Users.ToListAsync();
            foreach (var user in users)
            {
                var userInRole = new UsersInRoleViewDTO()
                {
                    UserId = user.Id,
                    UserName = user.UserName
                };
                if(await _userManager.IsInRoleAsync(user, role.Name))
                {
                    userInRole.IsSelected = true;
                }
                else
                {
                    userInRole.IsSelected = false;
                }
                usersInRole.Add(userInRole);
            }
            return View(usersInRole);
        }

        [HttpPost]
        public async Task<IActionResult> AddOrRemoveUsers(string roleId, List<UsersInRoleViewDTO> users)
        {
            var role = await _roleManager.FindByIdAsync(roleId);
            if (role is null) return NotFound();

            if (ModelState.IsValid)
            {
                foreach (var user in users)
                {
                    var appUser = await _userManager.FindByIdAsync(user.UserId);
                    if (appUser is not null)
                    {
                        if (user.IsSelected && !await _userManager.IsInRoleAsync(appUser, role.Name))
                        {
                            await _userManager.AddToRoleAsync(appUser, role.Name);
                        }
                        else if (!user.IsSelected && await _userManager.IsInRoleAsync(appUser, role.Name))
                        {
                            await _userManager.RemoveFromRoleAsync(appUser, role.Name);
                        }
                    }
                }
                return RedirectToAction(nameof(Edit), new { id = roleId });
            }
            return View(users);
        }


    }
}
