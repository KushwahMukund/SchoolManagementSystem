using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Helpers;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;

namespace SchoolManagementSystem2.Controllers
{
    public class BroadCastController : Controller
    {
        private readonly IBroadCastRepository _broadCastRepository;
        public BroadCastController(IBroadCastRepository broadCastRepository)
        {
            _broadCastRepository = broadCastRepository; 
        }
        public IActionResult Index(int pageNo=1)
        {
            ViewBag.SelectedMenu = "BroadCast";
            return View(_broadCastRepository.GetBroadCastList(pageNo, ConstantHelper.PageSize));
        }

       


        [HttpGet]
        public IActionResult Create(int? id)
        {
            ViewBag.SelectedMenu = "BroadCast";
            if(id.HasValue)
            {
                var broadCast = _broadCastRepository.GetBroadById(id);
                return View(broadCast);
            }
            
            return View();
        }

        [HttpPost]
        public IActionResult Create(BroadCast Bc)
        {
            _broadCastRepository.InsertUpdateBroadCast(Bc);
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int? id)
        {
            _broadCastRepository.DeleteBroadCast(id);
            return RedirectToAction("Index");
        }
    }
}
