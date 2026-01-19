
using BbosePre_WebApp.ViewModels;
using DinkToPdf;
using DinkToPdf.Contracts;
using Glimpse.Mvc.AlternateType;
using iText.IO.Source;
using iText.Kernel.Pdf;

using iText.Kernel.Utils;
using iText.Layout;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using System.Reflection.PortableExecutable;


namespace BbosePre_WebApp.Controllers
{
    public class AdmitCardController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConverter _converter;

        public AdmitCardController(IWebHostEnvironment env, IConverter converter)
        {
            _env = env;
            _converter = converter;
        }


       

    }
}
