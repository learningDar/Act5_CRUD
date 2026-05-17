using Act5_CRUD.Data;
using Act5_CRUD.Models;
using Act5_CRUD.Models.Entities;    
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Act5_CRUD.Controllers
{
    public class AccountsController : Controller
    {
        private readonly ApplicationDbContext dbContext;

        public AccountsController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var accountId = HttpContext.Session.GetString("AccountId");

            if (accountId == null)
                return RedirectToAction("Login");

            var id = Guid.Parse(accountId);
            var account = await dbContext.Accounts.FindAsync(id);

            return View(account);
        }

        [HttpGet]
        public async Task<IActionResult> CustomerEdit()
        {
            var accountId = HttpContext.Session.GetString("AccountId");

            if (accountId == null)
                return RedirectToAction("Login");

            var id = Guid.Parse(accountId);
            var account = await dbContext.Accounts.FindAsync(id);

            return View(account);
        }

        [HttpPost]
        public async Task<IActionResult> CustomerEdit(Account viewModel)
        {
            var accountId = HttpContext.Session.GetString("AccountId");

            if (accountId == null)
                return RedirectToAction("Login");

            var id = Guid.Parse(accountId);
            var account = await dbContext.Accounts.FindAsync(id);

            if (account is not null)
            {
                account.FullName = viewModel.FullName;
                account.Email = viewModel.Email;
                account.Phone = viewModel.Phone;

                HttpContext.Session.SetString("AccountName", account.FullName);

                await dbContext.SaveChangesAsync();
            }

            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public async Task<IActionResult> CustomerDelete()
        {
            var accountId = HttpContext.Session.GetString("AccountId");

            if (accountId == null)
                return RedirectToAction("Login");

            var id = Guid.Parse(accountId);
            var account = await dbContext.Accounts.FindAsync(id);

            if (account is not null)
            {
                dbContext.Accounts.Remove(account);
                await dbContext.SaveChangesAsync();
            }

            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(AddAccountViewModel viewModel)
        {
            var exists = await dbContext.Accounts
                .AnyAsync(a => a.Email == viewModel.Email);

            if (exists)
            {
                ViewBag.Error = "An account with that email already exists.";
                return View(viewModel);
            }

            var account = new Account
            {
                FullName = viewModel.FullName,
                Email = viewModel.Email,
                Phone = viewModel.Phone,
                Password = viewModel.Password,
                IsAdmin = false
            };

            await dbContext.Accounts.AddAsync(account);
            await dbContext.SaveChangesAsync();

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel viewModel)
        {
            var account = await dbContext.Accounts
                .FirstOrDefaultAsync(a => a.Email == viewModel.Email
                                       && a.Password == viewModel.Password);

            if (account is null)
            {
                ViewBag.Error = "Invalid email or password.";
                return View(viewModel);
            }

            HttpContext.Session.SetString("AccountId", account.Id.ToString());
            HttpContext.Session.SetString("AccountName", account.FullName);
            HttpContext.Session.SetString("IsAdmin", account.IsAdmin.ToString());

            if (account.IsAdmin)
                return RedirectToAction("List");

            return RedirectToAction("Dashboard"); 
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        [HttpGet]
        public async Task<IActionResult> List()
        {
            if (HttpContext.Session.GetString("IsAdmin") != "True")
                return RedirectToAction("Login");

            var accounts = await dbContext.Accounts.ToListAsync();
            return View(accounts);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            if (HttpContext.Session.GetString("IsAdmin") != "True")
                return RedirectToAction("Login");

            var account = await dbContext.Accounts.FindAsync(id);
            return View(account);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Account viewModel)
        {
            if (HttpContext.Session.GetString("IsAdmin") != "True")
                return RedirectToAction("Login");

            var account = await dbContext.Accounts.FindAsync(viewModel.Id);

            if (account is not null)
            {
                account.FullName = viewModel.FullName;
                account.Email = viewModel.Email;
                account.Phone = viewModel.Phone;
                account.IsAdmin = viewModel.IsAdmin;

                await dbContext.SaveChangesAsync();
            }

            return RedirectToAction("List");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Account viewModel)
        {
            if (HttpContext.Session.GetString("IsAdmin") != "True")
                return RedirectToAction("Login");

            var account = await dbContext.Accounts
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == viewModel.Id);

            if (account is not null)
            {
                dbContext.Accounts.Remove(viewModel);
                await dbContext.SaveChangesAsync();
            }

            return RedirectToAction("List");
        }
    }
}
