using Microsoft.AspNetCore.Mvc;
using SchoolManagementSystem2.Models;
using SchoolManagementSystem2.Repository;

namespace SchoolManagementSystem2.Controllers
{
    public class BaseController : Controller
    {
        public IBroadCastRepository _broadCastRepository;
        public BaseController(IBroadCastRepository broadCastRepository)
        {
            _broadCastRepository = broadCastRepository;
            var broadCast = _broadCastRepository.GetBroadCastMessage();
            ViewBag.BroadMessage = broadCast;
        }

        
        

    }
}
