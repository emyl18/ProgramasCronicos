using ProgramasCronicos.Areas.ActividadesEducativas.Models;
using ProgramasCronicos.Controllers;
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
    public class PrestadoresController : Controller
    {
        // GET: Prestadores
        [AccessDeniedAuthorizeAttribute]
        public ActionResult Index()
        {
            var data = new DataManagerActividadesEducativas().SELECT_PRESTADORES_ACT_EDU();

            return View(data.AsEnumerable());
        }

        public JsonResult LoadData()
        {
            try
            {

                //Creating instance of DatabaseContext class  
                // using (DatabaseContext _context = new DatabaseContext()){
                var data = new DataManagerActividadesEducativas().SELECT_PRESTADORES_ACT_EDU();
                // data.Add(new Models.Charlas() { Id = 1, Descripcion = "prueba", Estatus = "Activo", ProgramaId = 1 });
                //Returning Json Data    
                return Json(data, JsonRequestBehavior.AllowGet);
                //return Json(new Models.Charlas() { Id= 1, Descripcion="prueba", Estatus="Activo", ProgramaId= 1 }, JsonRequestBehavior.AllowGet);
                //  }
            }
            catch (Exception)
            {
                throw;
            }

        }



        // GET: Prestadores/Create
        [AccessDeniedAuthorizeAttribute]
        public ActionResult Create()
        {

            var prestador = new Prestadores();

            DataTable dt = new DataManagerActividadesEducativas().SELECT_PRESTADORES();

            foreach (DataRow r in dt.Rows)
            {
                prestador.ListaPrestadores.Add(new SelectListItem() { Text = r["NOM_COM"].ToString(), Value = r["CODIGO"].ToString() });
            }

            return View(prestador);

        }

        // POST: Prestadores/Create
        [AccessDeniedAuthorizeAttribute]
        [HttpPost]
        public ActionResult Create(Prestadores collection)
        {
            try
            {
                var prestador = new List<SelectListItem>();

                DataTable dt = new DataManagerActividadesEducativas().SELECT_PRESTADORES();

                foreach (DataRow r in dt.Rows)
                {
                    prestador.Add(new SelectListItem() { Text = r["NOM_COM"].ToString(), Value = r["CODIGO"].ToString() });
                }

                collection.ListaPrestadores = prestador;

                if (ModelState.IsValid)
                {
                    // TODO: Add insert logic here
                    collection.CodigoPrestador = Convert.ToInt32(Session["EmpresaCodigo"]);
                    int id = new DataManagerActividadesEducativas().INSERT_PRESTADORES_ACT_EDU(collection);

                    if (collection.Id == 0)
                        TempData["Mensaje"] = "Registo Creado Satisfactoriamente.";
                    else
                        TempData["Mensaje"] = "Registo Actualizado Satisfactoriamente.";

                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMensaje"] = "Error Insertando registro";//ex.Message;
                return View(collection);
            }
            return View(collection);
        }

        // GET: Prestadores/Edit/5
        [AccessDeniedAuthorizeAttribute]
        public ActionResult Edit(int id)
        {
            var data = new DataManagerActividadesEducativas().SELECT_PRESTADORES_ACT_EDU(id)[0];
            return View(data);
        }

        // POST: Prestadores/Edit/5
        [AccessDeniedAuthorizeAttribute]
        [HttpPost]
        public ActionResult Edit(int id, Prestadores collection)
        {
            try
            {
                // TODO: Add update logic here
                if (ModelState.IsValid)
                {

                    new DataManagerActividadesEducativas().INSERT_PRESTADORES_ACT_EDU(collection);

                    if (collection.Id == 0)
                        TempData["Mensaje"] = "Registo Creado Satisfactoriamente.";
                    else
                        TempData["Mensaje"] = "Registo Actualizado Satisfactoriamente.";

                    return RedirectToAction("Index");
                }
            }
            catch
            {
                TempData["ErrorMensaje"] = "Error Actualizando registro";//ex.Message;                
            }
            return View(collection);
        }

        // GET: Prestadores/Delete/5
        //public ActionResult Delete(int id)
        //{
        //    return View();
        //}

        // POST: Prestadores/Delete/5

        public ActionResult Delete(int id)
        {
            try
            {
                // TODO: Add delete logic here

                new DataManagerActividadesEducativas().DELETE_PRESTADORES_ACT_EDU(id);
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