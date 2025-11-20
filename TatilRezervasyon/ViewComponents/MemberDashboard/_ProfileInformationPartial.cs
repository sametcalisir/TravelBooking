using EntityLayer.Concrete;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace TatilRezervasyon.ViewComponents.MemberDashboard
{
    public class _ProfileInformationPartial : ViewComponent
    {
        private readonly UserManager<AppUser> _userManager;

        public _ProfileInformationPartial(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            ViewBag.userName = user.Name + " " + user.Surname;
            ViewBag.memberPhone = user.PhoneNumber;
            ViewBag.memberMail = user.Email;
            return View();
        }
    }
}
