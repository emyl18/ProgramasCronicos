using ProgramasCronicos.Areas.ActividadesEducativas.Models;
using ProgramasCronicos.Controllers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProgramasCronicos.Areas.ActividadesEducativas.Controllers
{
    [Authorize]
    [VerifyUserAttribute]
    public class ResumenActividadController : Controller
    {
        // GET: ResumenActividad
        public string usuario = System.Web.HttpContext.Current.User.Identity.Name;
        DataManagerActividadesEducativas dm = new DataManagerActividadesEducativas();


        public JsonResult LoadData()
        {
            try
            {
                var allowedStatus = new[] { "VALIDADA", "PROCESANDO RECLAMACIONES", "CERRADA COMPLETADA", "CERRADA CON ERRORES" };
                var data = dm.SELECT_ACTIVIDADES_EDUCATIVAS(0, Convert.ToInt32(Session["EmpresaCodigo"])).Where(x => allowedStatus.Contains(x.Estatus.ToUpper())).OrderBy(x => x.FechaActividad);

                return Json(data, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public JsonResult procesarActividad(int id)
        {

            dm.CREAR_AUTORIZACION_AE(id);
            var r = dm.SELECT_ACTIVIDADES_EDUCATIVAS(id, Convert.ToInt32(Session["EmpresaCodigo"]))[0];
            try
            {
                string body = System.IO.File.ReadAllText(ConfigurationManager.AppSettings["Correoshtml"] + @"\ActividadProcesada.html").ToString();
                string url = ConfigurationManager.AppSettings["urlAplication"];
                body = body.Replace("{id}", id.ToString());
                body = body.Replace("{url}", url + "/Participantes/create/" + id.ToString());

                dm.sendmailhtml(r.Correos, "Actividad Educativa Completada " + id.ToString(), body);
            }
            catch { }

            return Json(true, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UpdateParticipantes(int id, string cdperson)
        {
            dm.UPDATE_PARTICIPANTES(cdperson, id);
            return Json("", JsonRequestBehavior.AllowGet);
        }
        
        [AccessDeniedAuthorizeAttribute("Administrador", "AutorizadorPalic", "Autorizador", "AdministradorPalic")]
        public ActionResult Index()
        {
            return View();
        }

        // GET: ResumenActividad/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ResumenActividad/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ResumenActividad/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        public ActionResult PirntResumenActidad(int id)
        {
            var actividad = dm.SELECT_ACTIVIDADES_EDUCATIVAS(id, Convert.ToInt32(Session["EmpresaCodigo"]));
            var participantes = dm.SELECT_PARTICIPANTES(id, Convert.ToInt32(Session["EmpresaCodigo"])).Where(t => t.Estatus.ToUpper() == "ASISTIO").ToList();

            var x = new ResumenActividad();
            x.Header = actividad[0];
            x.Partipante = participantes;

            x.ParticipantesConfigurados = participantes.Where(q => q.Servicio == "0" | q.TipoCobertura == "0" | q.Cobertura == "" | q.Diagnostico == "").Count() > 0;

            return View(x);
        }

        // GET: ResumenActividad/Edit/5
        [AccessDeniedAuthorizeAttribute("Administrador", "AutorizadorPalic", "Autorizador", "AdministradorPalic")]
        public ActionResult Edit(int id)
        {
            var actividad = dm.SELECT_ACTIVIDADES_EDUCATIVAS(id, Convert.ToInt32(Session["EmpresaCodigo"]));
            var participantes = dm.SELECT_PARTICIPANTES(id, Convert.ToInt32(Session["EmpresaCodigo"])).Where(t => t.Estatus.ToUpper() == "ASISTIO").ToList();

            var x = new ResumenActividad();
            x.Header = actividad[0];
            x.Partipante = participantes;

            x.ParticipantesConfigurados = participantes.Where(q => q.Servicio == "0" | q.TipoCobertura == "0" | q.Cobertura == "" | q.Diagnostico == "").Count() > 0;

            return View(x);
        }

        public JsonResult LoadDataParticipantes(int id)
        {
            try
            {
                
                var dm = new DataManagerActividadesEducativas();
                var actividad = dm.SELECT_ACTIVIDADES_EDUCATIVAS(id, Convert.ToInt32(Session["EmpresaCodigo"]));
                var participantes = dm.SELECT_PARTICIPANTES(id, Convert.ToInt32(Session["EmpresaCodigo"])).Where(t => t.Estatus.ToUpper() == "ASISTIO").ToList();

                var x = new ResumenActividad();
                x.Header = actividad[0];
                x.Partipante = participantes;

                x.ParticipantesConfigurados = participantes.Where(q => q.Servicio == "0" | q.TipoCobertura == "0" | q.Cobertura == "" | q.Diagnostico == "").Count() > 0;

                return Json(participantes, JsonRequestBehavior.AllowGet);
                //return Json(new Models.Charlas() { Id= 1, Descripcion="prueba", Estatus="Activo", ProgramaId= 1 }, JsonRequestBehavior.AllowGet);
                //  }
            }
            catch (Exception)
            {
                throw;
            }

        }

        // POST: ResumenActividad/Edit/5
        [HttpPost]
        [AccessDeniedAuthorizeAttribute("Administrador", "AutorizadorPalic","Autorizador", "AdministradorPalic")]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: ResumenActividad/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ResumenActividad/Delete/5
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