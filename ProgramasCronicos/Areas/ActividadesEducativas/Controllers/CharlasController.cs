using ProgramasCronicos.Areas.ActividadesEducativas.Controllers;
using ProgramasCronicos.Areas.ActividadesEducativas.Models;

using ProgramasCronicos.Controllers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProgramasCronicos.Areas.ActividadesEducativas.Controllers
{
    [Authorize]
    [VerifyUserAttribute]
    public class CharlasController : Controller
    {

        [AccessDeniedAuthorizeAttribute]
        public ActionResult Index()
        {
            var data = new DataManagerActividadesEducativas().SELECT_PROGRAMAS_PREVENTIVOS_C();

            return View(data.AsEnumerable());
        }

      //  [AccessDeniedAuthorizeAttribute("188")]
        public JsonResult LoadData()
        {
            try
            {
                var data = new DataManagerActividadesEducativas().SELECT_PROGRAMAS_PREVENTIVOS_C();
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ActionResult GetCharlas(int id)
        {
            List<SelectListItem> saleNumbers = new List<SelectListItem>();

            DataTable dt = new DataManagerActividadesEducativas().PROGRAMAS_PREVENTIVOS_CHARLAS(id);

            foreach (DataRow r in dt.Rows)
            {
                saleNumbers.Add(new SelectListItem() { Text = r["DESCRIPCION"].ToString(), Value = r["ID"].ToString() });
            }

            return Json(saleNumbers, JsonRequestBehavior.AllowGet);
        }

        // GET: Charlas/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        public JsonResult LoadCoberutas(string valor)
        {
            try
            {
                List<SelectListItem> listCoberturas = new List<SelectListItem>();

                return Json(listCoberturas, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                throw;
            }
        }


        // GET: Charlas/Create
        [AccessDeniedAuthorizeAttribute]
        public ActionResult Create()
        {
            var c = new Charlas();

            DataTable dt = new DataManagerActividadesEducativas().SELECT_PROGRAMAS_PREVENTIVOS();
            // DataTable dtTC = new DataManager().SELECT_TBL_ESQUEMA40_SELECT("0","0",1);

            foreach (DataRow r in dt.Rows)
            {
                c.Programas.Add(new SelectListItem() { Text = r["NOMBRE"].ToString(), Value = r["PROGRAMA"].ToString() });
            }

            //foreach (DataRow r in dtTC.Rows)
            //{
            //    c.TipoCobertura.Add(new SelectListItem() { Text = r["DESC_GRUPO"].ToString(), Value = r["SUBGRUPO"].ToString().Replace("/","|") });
            //}

            return View(c);
        }

        // POST: Charlas/Create
        [AccessDeniedAuthorizeAttribute]
        [HttpPost]
        public ActionResult Create(Charlas collection)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int id = new DataManagerActividadesEducativas().INSERT_PROGRAMAS_PREVENTIVOS_C(collection);

                    if (collection.Id == 0)
                        TempData["Mensaje"] = "Registo Creado Satisfactoriamente.";
                    else
                        TempData["Mensaje"] = "Registo Actualizado Satisfactoriamente.";

                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMensaje"] = "Error Insertando.";// ex.Message;
                return View();
            }
            return View();
        }

        // GET: Charlas/Edit/5
        [AccessDeniedAuthorizeAttribute]
        public ActionResult Edit(int id)
        {
            var data = new DataManagerActividadesEducativas().SELECT_PROGRAMAS_PREVENTIVOS_C(id)[0];

            // DataTable dtTC = new DataManager().SELECT_TBL_ESQUEMA40_SELECT("0", "0", 1);
            DataTable dt = new DataManagerActividadesEducativas().SELECT_PROGRAMAS_PREVENTIVOS();

            foreach (DataRow r in dt.Rows)
            {
                data.Programas.Add(new SelectListItem() { Text = r["NOMBRE"].ToString(), Value = r["PROGRAMA"].ToString() });
            }

            //foreach (DataRow r in dtTC.Rows)
            //{
            //    data.TipoCobertura.Add(new SelectListItem() { Text = r["DESC_GRUPO"].ToString(), Value = r["SUBGRUPO"].ToString().Replace("/", "|") });
            //}

            if (data.TipoCoberturaId != "")
            {
                char d = '|';
                var dataC = new DataManagerActividadesEducativas().SELECT_TBL_ESQUEMA40_SELECT(data.TipoCoberturaId.Split(d)[0], data.TipoCoberturaId.Split(d)[1], 2);
                foreach (DataRow r in dataC.Rows)
                {
                    data.Coberturas.Add(new SelectListItem() { Text = r["desc_cobertura"].ToString(), Value = r["cobertura"].ToString() });
                }
            }

            return View(data);
        }

        // POST: Charlas/Edit/5
        [AccessDeniedAuthorizeAttribute]
        [HttpPost]
        public ActionResult Edit(int id, Charlas collection)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    new DataManagerActividadesEducativas().INSERT_PROGRAMAS_PREVENTIVOS_C(collection);

                    if (collection.Id == 0)
                        TempData["Mensaje"] = "Registo Creado Satisfactoriamente.";
                    else
                        TempData["Mensaje"] = "Registo Actualizado Satisfactoriamente.";
                    // TODO: Add update logic here

                    return RedirectToAction("Index");
                }
            }
            catch
            {
                TempData["ErrorMensaje"] = "Error Actualizando.";
                return View(collection);
            }
            return View(collection);
        }

        // GET: Charlas/Delete/5
        //public ActionResult Delete(int id)
        //{
        //    return View();
        //}

        // POST: Charlas/Delete/5
        // [HttpPost]
        public ActionResult Delete(int id)
        {
            try
            {
                new DataManagerActividadesEducativas().DELETE_PROGRAMAS_PREVENTIVOS_C(id);
                // TODO: Add delete logic here
                TempData["Mensaje"] = "Registo Eliminado Satisfactoriamente.";

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}