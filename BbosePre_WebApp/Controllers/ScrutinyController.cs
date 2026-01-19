using BbosePre_WebApp.ServiceContracts;
using BbosePre_WebApp.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BbosePre_WebApp.Controllers
{
    public class ScrutinyController : Controller
    {
        private readonly IStudentLoginService _StudentLoginService;
        private readonly IDocumentDetails _documentDetails;
        private readonly IStudentDetailsService _studentDetailsService;
        public ScrutinyController(IStudentLoginService studentLoginService, IStudentDetailsService studentDetailsService, IDocumentDetails documentDetails)
        {
            _StudentLoginService = studentLoginService;
            _studentDetailsService = studentDetailsService;
            _documentDetails = documentDetails;
        }
        

        [HttpGet]
        public IActionResult ScrLogin()
        {
            var notifications = _documentDetails.GetActiveNotificationAsync().Result;
            CandidateLoginViewModel candidateLoginViewModel = new CandidateLoginViewModel
            {
                notifications = notifications
            };
            return View(candidateLoginViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> ScrLogin(CandidateLoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            var result = await _StudentLoginService.ValidateCandidateAsync(model.RegistrationNo, model.DateOfBirth);

            if (result.IsValid)
            {
                return RedirectToAction("StudentDashboard");
            }

            return View(model);
        }
    }
}
