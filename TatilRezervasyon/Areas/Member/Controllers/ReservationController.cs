using BusinessLayer.Concrete;
using DataAccessLayer.Abstract;
using DataAccessLayer.EntityFramework;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TatilRezervasyon.Areas.Member.Controllers
{
	[Area("Member")]
    [Route("Member/[controller]/[action]")]
    [Authorize(Roles = "Admin, Member")]
    public class ReservationController : Controller
	{
		DestinationManager destinationManager = new DestinationManager(new EFDestinationDal());
		ReservationManager reservationManager = new ReservationManager(new EFReservationDal());

        private readonly UserManager<AppUser> _userManager;

        public ReservationController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> ActiveReservation()
		{
            var values = await _userManager.FindByNameAsync(User.Identity.Name);
            var valuesList = reservationManager.GetListWithReservationByAccepted(values.Id);
            return View(valuesList);
        }

		public async Task<IActionResult> OldReservation()
		{
            var values = await _userManager.FindByNameAsync(User.Identity.Name);
            var valuesList = reservationManager.GetListWithReservationByPrevious(values.Id);
            return View(valuesList);
        }

        public async Task<IActionResult> ApprovalReservation()
        {
            var values = await _userManager.FindByNameAsync(User.Identity.Name);
            var valuesList = reservationManager.GetListWithReservationByWaitApproval(values.Id);
            return View(valuesList);
        }


        [HttpGet]
		public IActionResult NewReservation()
		{
			List<SelectListItem> values = (from x in destinationManager.TGetList()
										   select new SelectListItem
										   {
											   Text = x.City,
											   Value = x.DestinationID.ToString()
										   }).ToList();
			ViewBag.v = values;
			return View();
		}

		[HttpPost]
		public async Task<IActionResult> NewReservation(Reservation p)
		{
            var userName = await _userManager.FindByNameAsync(User.Identity.Name);
            p.AppUserID = userName.Id;
			p.Status = "Onay Bekliyor";
			reservationManager.TAdd(p);
			return RedirectToAction("ApprovalReservation");
		}
	}
}
