using BusinessLayer.Abstract;
using DataAccessLayer.Concrete;
using EntityLayer.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace TatilRezervasyon.Areas.Member.Controllers
{
	[Area("Member")]
    [Authorize(Roles = "Admin, Member")]
    public class CommentController : Controller
	{
        private readonly ICommentService _commentService;

        public CommentController(ICommentService commentService)
        {
            _commentService = commentService;
        }
        public IActionResult Index()
		{
            var context = new Context();
            var userName = User.Identity.Name;
            var userID = context.Users.Where(x => x.UserName == userName).Select(y => y.Id).FirstOrDefault();
            var userComments = _commentService.TGetListUserComments(userID);

            return View(userComments);
        }

        public IActionResult PasifComment(int id)
        {
            _commentService.TPasifTheComment(id);
            return RedirectToAction("Comment", "Member");
        }
        public IActionResult ActiveComment(int id)
        {
            _commentService.TActiveTheComment(id);
            return RedirectToAction("Comment", "Member");
        }

    }
}
