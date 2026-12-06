using Microsoft.AspNetCore.Mvc;
using MVC_2.Views;

namespace MVC_2.Controllers
{
    public class MemberController : Controller

    {
        
        // these to lines do the same thing
        //[HttpGet ("Test /{id}/{otherid}")] 
        //public IActionResult search(int  id,int Otherid)
        //{
        //    return View();
        //}

        //public IActionResult search(ProductFilter product) // i used object from Product filter class to impliment model binding
        //{
        //    return View();
        //}
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet ("Test/id")]// it is Case insenstive if we Put ID instead of id will work succesfully
                              //if we put Member ID as example paramter wonot be sent as argument and we
        public IActionResult GetMemberById(int id)
        {
return View();
        }

    }
}
