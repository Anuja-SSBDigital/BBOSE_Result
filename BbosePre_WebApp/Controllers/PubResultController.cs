using BbosePre_WebApp.DTO;
using BbosePre_WebApp.EntityModels;
using BbosePre_WebApp.ServiceContracts;
using BbosePre_WebApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace BbosePre_WebApp.Controllers
{
    public class PubResultController : Controller
    {
        private readonly IPublishedResultService _repo;
        public PubResultController(IPublishedResultService repo)
        {
            _repo = repo;
        }
        [HttpGet]
        public IActionResult FetchResult()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> FetchResult(ResultFetchViewModel model)
        {
            try
            {
                // validation
                if (string.IsNullOrWhiteSpace(model.ExamrollNumber))
                {
                    ModelState.AddModelError("", "Roll number is required.");
                    return View(model);
                }

                if (model.DateOfBirth == null)
                {
                    ModelState.AddModelError("", "Date of birth is required.");
                    return View(model);
                }

                // call repo
                var result = await _repo.GetByRollAsync(model.ExamrollNumber, model.DateOfBirth);

                if (result == null || result.Count == 0)
                {
                    ModelState.AddModelError("", "No result found   given data.");
                    return View(model);
                }

                // store data in TempData as JSON
                TempData["ResultObject"] = JsonSerializer.Serialize(result);

                // redirect to BBoseResult
                return RedirectToAction("Bboseresult");
            }
            catch (Exception ex)
            {
                // your optional logger
                //_logger.LogError(ex, "FetchResult error");

                ModelState.AddModelError("", "Something went wrong. Please try again.");
                return View(model);
            }
        }

        public IActionResult Bboseresult()
        {
            if (TempData["ResultObject"] == null)
                return RedirectToAction("FetchResult");

            var json = TempData["ResultObject"].ToString();
            var model = JsonSerializer.Deserialize<List<PublishedResultData>>(json);

            return View(model);
        }
    }
}
