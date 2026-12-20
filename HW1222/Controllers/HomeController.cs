using Microsoft.AspNetCore.Mvc;
using HW1222.Models;

namespace HW1222.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult CheckPwd()
        {
            string inputPwd = Convert.ToString(Request.Form["X"]);
            string UserName= Convert.ToString(Request.Form["Y"]);
            string Response = "登入失敗";
            if ((UserName=="s123" && inputPwd == "3838")||(UserName=="s124" && inputPwd=="5566") || (UserName == "s125" && inputPwd == "1106")) { 
                Response = UserName+"登入成功";
                TempData["isLogin"] = true;
                TempData["user"] = UserName;
            }
            else { 
                Response = UserName+"登入失敗";
                TempData["isLogin"] = false;
            }
            TempData["result"] = Response;
            return RedirectToAction("Index");
        }
        public IActionResult Index()
        {
            ViewBag.school = "星星";
            TeaOrder Order1, Order2, Order3, Order4, Order5;
            Order1=new TeaOrder();
            Order1 = Order1.InputData();
            Order1 = Order1.calmoney(Order1);
            Order2 = new TeaOrder();
            Order2 = Order2.InputData2();
            Order2 = Order2.calmoney(Order2);
            Order3 = new TeaOrder();
            Order3 = Order3.InputData3();
            Order3 = Order3.calmoney(Order3);
            Order4 = new TeaOrder();
            Order4 = Order4.InputData4();
            Order4 = Order4.calmoney(Order4);
            Order5 = new TeaOrder();
            Order5 = Order5.InputData5();
            Order5 = Order5.calmoney(Order5);
            List<TeaOrder> TeaOrders=new List<TeaOrder>();
            string currentUser = Convert.ToString(TempData["user"]);
            if (currentUser == "s123")
            {
                TeaOrders.Add(Order3);
                TeaOrders.Add(Order5);
            }
            else if (currentUser == "s124")
            {
                TeaOrders.Add(Order2);
                TeaOrders.Add(Order3);
            }
            else if (currentUser == "s125")
            {
                TeaOrders.Add(Order1);
                TeaOrders.Add(Order4);
            }
            return View(TeaOrders);
        }
    }
}
