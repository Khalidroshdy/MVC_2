using Microsoft.AspNetCore.Mvc;

namespace MVC_2.Controllers
{
    public class MemberController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet ("Test/id")]// it is Case insenstive if we Put ID instead of id will work succesfully
                              //if we put Member ID as example paramter wonot be sent as argument and we use 0 as default value
        public IActionResult GetMemberById(int id)
        {
return View();
        }

    }
}
