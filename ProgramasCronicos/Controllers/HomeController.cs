using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProgramasCronicos.Controllers
{
    [Authorize]
    [VerifyUserAttribute]
    public class HomeController : Controller
    {
        public ActionResult Index(string mensaje = "")
        {
            ViewBag.Message = mensaje;

            var pres = Session["Prestador"];
            if (pres == null)
            {

                return RedirectToAction("Login", "Account");


            }
            if (Session["EmpresaCodigo"] != null)
            {
                if (Session["EmpresaCodigo"].ToString() != "")
                {
                    pres = Session["EmpresaCodigo"].ToString();
                }
            }
            if (Session["paliativo"] != null)
            {
                if (Session["paliativo"].ToString() != "")
                {
                    ViewBag.PALIATIVO = 'S';
                }
                else
                {
                    ViewBag.PALIATIVO = 'N';
                }
            }
            if (Session["SEG_TELEFONICO"] != null)
            {
                ViewBag.SEG_TEL = Session["SEG_TELEFONICO"];
            }
            else
            {
                ViewBag.SEG_TEL = "N";
            }

            if (Session["ACT_EDU"] != null)
            {
                ViewBag.ACT_EDU = Session["ACT_EDU"];
            }
            else
            {
                ViewBag.ACT_EDU = "N";
            }
          
            TempData["Prestador"] = pres;
            ViewBag.Prestador = pres;


            TempData["ltPrestadoresPadres"]= new List<SelectListItem>();
            ViewBag.ltPrestadoresPadres = new List<SelectListItem>(); 
            return View();
        }
        public ActionResult Consulta(string mensaje = "")
        {
            ViewBag.Message = mensaje;

            var pres = Session["Prestador"];
            if (pres == null)
            {

                return RedirectToAction("Login", "Account");


            }
            if (Session["EmpresaCodigo"] != null)
            {
                if (Session["EmpresaCodigo"].ToString() != "")
                {
                    pres = Session["EmpresaCodigo"].ToString();
                }
            }
            if (Session["paliativo"] != null)
            {
                if (Session["paliativo"].ToString() != "N")
                {
                    ViewBag.PALIATIVO = 'S';
                }
                else
                {
                    ViewBag.PALIATIVO = 'N';
                }
            }
            if (Session["SEG_TELEFONICO"] != null)
            {
                ViewBag.SEG_TEL = Session["SEG_TELEFONICO"];
            }
            else
            {
                ViewBag.SEG_TEL = "N";
            }

            if (Session["pre_factura"] != null)
            {
                ViewBag.PREFACTURA = Session["pre_factura"];
            }
            else
            {
                ViewBag.PREFACTURA = "N";
            }
            if (Session["ACT_EDU"] != null)
            {
                ViewBag.ACT_EDU = Session["ACT_EDU"];
            }
            else
            {
                ViewBag.ACT_EDU = "N";
            }

            TempData["Prestador"] = pres;
            ViewBag.Prestador = pres;
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        public ActionResult AcessDenied()
        {
            ViewBag.Message = "Accedo Denegado.";

            return Redirect("Index?mensaje=Accedo Denegado.");
        }
    }
}