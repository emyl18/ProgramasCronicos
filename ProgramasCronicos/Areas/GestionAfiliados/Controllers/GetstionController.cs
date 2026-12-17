using ProgramasCronicos.Areas.ActividadesEducativas.Controllers;
using ProgramasCronicos.Areas.ActividadesEducativas.Models;
using ProgramasCronicos.Areas.GestionAfiliados.Models;
using ProgramasCronicos.Controllers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProgramasCronicos.Areas.GestionAfiliados.Controllers
{
    [Authorize]
    [VerifyUserAttribute]
    public class GetstionController : Controller
    {
        // GET: GestionAfiliados/Getstion
        string usuario = System.Web.HttpContext.Current.User.Identity.Name;
        [AccessDeniedAuthorizeAttribute("Administrador", "AutorizadorPalic", "Autorizador", "AdministradorPalic")]
        public ActionResult Index()
        {
            int prestador = Convert.ToInt32(Session["EmpresaCodigo"]);
            var data = new GestionDatamanager().BUSCAR_CANDIDATOSbyPRESTADOR(prestador.ToString());
            return View(data);
        }
        public JsonResult LoadData()
        {
            try
            {                int prestador = Convert.ToInt32(Session["EmpresaCodigo"]);
                               var data = new GestionDatamanager().BUSCAR_CANDIDATOSbyPRESTADOR(prestador.ToString());
              
                return Json(data, JsonRequestBehavior.AllowGet);
                           }
            catch (Exception)
            {
                throw;
            }

        }

        // GET: GestionAfiliados/Getstion/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: GestionAfiliados/Getstion/Create
        [AccessDeniedAuthorizeAttribute("Administrador", "AutorizadorPalic", "Autorizador", "AdministradorPalic")]
        public ActionResult Create()
        {
            var candidato = new CandidatoPrograma();
            candidato.descripcion = "PACIENTES A CAPTAR";
            return View(candidato);
        }

        // POST: GestionAfiliados/Getstion/Create
        [HttpPost]
        [AccessDeniedAuthorizeAttribute("Administrador", "AutorizadorPalic", "Autorizador", "AdministradorPalic")]
        public ActionResult Create(CandidatoPrograma collection)
        {
            try
            {
                if (collection.descripcion != null)
                {
                    // TODO: Add insert logic here
                    collection.estatus = "Pendiente";
                    int prestador = Convert.ToInt32(Session["EmpresaCodigo"]);
                    collection.prestador = prestador.ToString();
                    collection.usuario = usuario;

                    int id = new GestionDatamanager().Guardar_gestion_candidato(collection);

                    if (collection.id == 0)
                        TempData["Mensaje"] = "Registo Creado Satisfactoriamente.";
                    else
                        TempData["Mensaje"] = "Registo Actualizado Satisfactoriamente.";

                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["ErrorMensaje"] = "Todos los campos son requeridos";

                    return RedirectToAction("Index");
                }
            }
            catch
            {
                return View();
            }
        }

     


        // GET: GestionAfiliados/Getstion/Edit/5
        public ActionResult Edit(int id)
        {
           
            var result= new GestionDatamanager().BUSCAR_CANDIDATOSbyID(id.ToString(), Session["EmpresaCodigo"].ToString());
            return View(result);
        }

        // POST: GestionAfiliados/Getstion/Edit/5
        [HttpPost]
        [AccessDeniedAuthorizeAttribute("Administrador", "AutorizadorPalic", "Autorizador", "AdministradorPalic")]
        public ActionResult Edit(int id, CandidatoPrograma collection)
        {
            try
            {
                if (collection.descripcion != null)
                {
                    // TODO: Add insert logic here
                   
                    int prestador = Convert.ToInt32(Session["EmpresaCodigo"]);
                    collection.prestador = prestador.ToString();
                    collection.usuario = usuario;

                    int result = new GestionDatamanager().Guardar_gestion_candidato(collection);

                    if (collection.id == 0)
                        TempData["Mensaje"] = "Registo Creado Satisfactoriamente.";
                    else
                        TempData["Mensaje"] = "Registo Actualizado Satisfactoriamente.";

                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["ErrorMensaje"] = "Todos los campos son requeridos";

                    return RedirectToAction("Index");
                }
            }
            catch
            {
                return View();
            }

        }

        // GET: GestionAfiliados/Getstion/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: GestionAfiliados/Getstion/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
