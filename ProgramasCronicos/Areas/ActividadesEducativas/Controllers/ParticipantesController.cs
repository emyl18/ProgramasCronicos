using ProgramasCronicos.Areas.ActividadesEducativas.Models;
using ProgramasCronicos.Controllers;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace ProgramasCronicos.Areas.ActividadesEducativas.Controllers
{
    [Authorize]
    [VerifyUserAttribute]
    public class ParticipantesController : Controller
    {

        DataManagerActividadesEducativas dm = new DataManagerActividadesEducativas();
        public string usuario = System.Web.HttpContext.Current.User.Identity.Name;
        public JsonResult LoadData()
        {
            try
            {
                var data = dm.SELECT_ACTIVIDADES_EDUCATIVAS(0, Convert.ToInt32(Session["EmpresaCodigo"])).Where(x => x.Estatus.ToUpper() == "CARGADA");
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<Dictionary<string, object>> GetTableRows(DataTable dtData)
        {
            List<Dictionary<string, object>>
            lstRows = new List<Dictionary<string, object>>();
            Dictionary<string, object> dictRow = null;

            foreach (DataRow dr in dtData.Rows)
            {
                dictRow = new Dictionary<string, object>();
                foreach (DataColumn col in dtData.Columns)
                {
                    dictRow.Add(col.ColumnName, dr[col].ToString());
                }
                lstRows.Add(dictRow);
            }
            return lstRows;
        }

        [VerifyUserAttribute]
        [AccessDeniedAuthorizeAttribute("Administrador", "AutorizadorPalic", "Autorizador", "AdministradorPalic")]
        public JsonResult LoadDataReport(string fechaDesde, string fechaHasta)
        {
            try
            {
                var prestador = Convert.ToInt32(Session["EmpresaCodigo"]);
                var data = dm.SELECT_ACTIVIDADES_EDUCATIVAS(Convert.ToDateTime(fechaDesde), Convert.ToDateTime(fechaHasta), prestador);
                List<Dictionary<string, object>> lstdata = GetTableRows(data);
                if (data.Rows.Count == 0 && prestador > 1)
                {
                    ViewBag.ErrorMensaje = "No existen registro con estos filtros.";
                }
                else
                    ViewBag.ErrorMensaje = "";
                return Json(lstdata, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [VerifyUserAttribute]
        [AccessDeniedAuthorizeAttribute("Administrador", "AutorizadorPalic", "Autorizador", "AdministradorPalic")]
        public ActionResult Report()
        {
            Prestadores prestador = new Prestadores();
            var p = dm.SELECT_PRESTADORES_ACT_EDU();

            foreach (var r in p)
            {
                prestador.ListaPrestadores.Add(new SelectListItem() { Text = r.Prestador, Value = r.CodigoPrestador.ToString() });
            }

            return View(prestador);
        }

        public JsonResult Reportes(DateTime FechaDesde, DateTime FechaHaAsta, int p_prestador)
        {
            try
            {
                var data = dm.SELECT_ACTIVIDADES_EDUCATIVAS(FechaDesde, FechaHaAsta, p_prestador);
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public JsonResult UPDATE_ACTIVIDADES_EDUCATIVAS(int id)
        {
            try
            {
                var data = dm.UPDATE_ACTIVIDADES_EDUCATIVAS(id, "VALIDADA",usuario);
                try
                {
                    string body = System.IO.File.ReadAllText(ConfigurationManager.AppSettings["Correoshtml"] + @"\ParticipantesValidados.html").ToString();
                    string url = ConfigurationManager.AppSettings["urlAplication"];

                    body = body.Replace("{url}", url + "/ResumenActividad/edit/" + id.ToString());
                    dm.sendmailhtml(ConfigurationManager.AppSettings["emailProcesa"], "Actividad Educativa Procesar " + id.ToString(), body);
                }
                catch { }

                return Json(data, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public JsonResult UPDATE_ESTATUS_PARTICIPANTES(int id, int idevento, string estatus)
        {
            // List<Participantes> collection = null;
            try
            {
                var data = dm.UPDATE_ESTATUS_PARTICIPANTES(id, idevento, estatus);
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                throw;
            }

            //if (idevento != 0)
            //{
            //    ViewBag.evento = idevento;
            //    collection = dm.SELECT_PARTICIPANTES(Convert.ToInt32(idevento));
            //}
            //return Json(data, JsonRequestBehavior.AllowGet);
            // return RedirectToAction("ValidaData", new { id = idevento });
        }

        public JsonResult LoadDataParticipantes(int id)
        {
            try
            {
                var data = dm.SELECT_PARTICIPANTES(Convert.ToInt32(id), Convert.ToInt32(Session["EmpresaCodigo"]));
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public JsonResult ValidaAfiliado(string Identificacion, int id)
        {
            Participantes afiliado = new Participantes();
            afiliado.Identificacion = Identificacion;
            int prestador = Convert.ToInt32(Session["EmpresaCodigo"]);
            dm.VALIDA_AFILIADOS(afiliado, Convert.ToInt32(id), prestador);

            return Json(afiliado, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Upload(FormCollection formCollection)
        {
            //if (ViewBag.evento == null)
            //    return View("index");
            var eventoid = "";
            var participantesList = new List<Participantes>();
            var totalregistro = 0;
            var totalregistrados = 0;
            var totalduplicado = 0;
            var duplicado = 0;
            var noRegistrados = 0;
            var afiliadoEnEvento = 0;
            var afiliadoParicipacion = 0;
            var afiliadosEnEventoId = new List<string>();

            if (Request != null)
            {
                try
                {
                    //var dm = new DataManager();
                    HttpPostedFileBase file = Request.Files["UploadedFile"];
                    eventoid = Request["eventoId"].ToString();
                    int prestador = Convert.ToInt32(Session["EmpresaCodigo"]);
                    if ((file != null) && (file.ContentLength > 0) && !string.IsNullOrEmpty(file.FileName))
                    {
                        string fileName = file.FileName;
                        string fileContentType = file.ContentType;
                        byte[] fileBytes = new byte[file.ContentLength];
                        var data = file.InputStream.Read(fileBytes, 0, Convert.ToInt32(file.ContentLength));
                        //  file.SaveAs("c:\\temp\\demo.xls");

                       // ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                        ExcelPackage.License.SetNonCommercialPersonal("excel");
                       
                        using (var package = new ExcelPackage(file.InputStream))
                        {


                            var currentSheet = package.Workbook.Worksheets;
                            var workSheet = currentSheet.First();
                            var noOfCol = workSheet.Dimension.End.Column;
                            var noOfRow = workSheet.Dimension.End.Row;
                            totalregistro = noOfRow;
                            for (int rowIterator = 2; rowIterator <= noOfRow; rowIterator++)
                            {
                                if (workSheet.Cells[rowIterator, 1].Value != null)
                                {
                                    var user = new Participantes();
                                    user.Identificacion = workSheet.Cells[rowIterator, 1].Value.ToString();
                                    if (workSheet.Cells[rowIterator, 2].Value != null)
                                    {
                                        user.Correo = workSheet.Cells[rowIterator, 2].Value.ToString();
                                    }
                                    else
                                    {
                                        user.Correo = "";
                                    }

                                    user.Telefono = workSheet.Cells[rowIterator, 3].Value.ToString().Trim().Replace("-", "").Replace(" ","");
                                    user.EventoId = eventoid;
                                    dm.VALIDA_AFILIADOS(user, Convert.ToInt32(eventoid), prestador);
                                    participantesList.Add(user);
                                }

                            }
                        }

                        foreach (var r in participantesList.Where(x => x.Estatus == "PDSS" || x.Estatus == "PREP"))
                        {
                            totalregistrados += dm.INSERT_PARTICIPANTES(r, out duplicado);
                            if (duplicado == 2)
                            {
                                afiliadoEnEvento = afiliadoEnEvento + 1;
                                afiliadosEnEventoId.Add(r.Identificacion);
                            }
                            else if (duplicado == 3)
                            {
                                afiliadoParicipacion += 1;
                              
                            }
                            else
                            {
                                totalduplicado += duplicado;
                            }

                        }
                        foreach (var r in participantesList.Where(x => x.Estatus == "NO SE ENCUENTRA"))
                        {
                            noRegistrados = noRegistrados + 1;
                        }
                        if (noRegistrados > 0)
                        {
                            TempData["WarningMensaje"] = "Total de afiliados no registrados porque no pertenecen al prestador: " + noRegistrados.ToString() + "  \n";
                            foreach (var r in participantesList.Where(x => x.Estatus == "NO SE ENCUENTRA"))
                            {
                                TempData["WarningMensaje"] += "Identificación: " + r.Identificacion + " \n";
                            }

                        }

                        if (afiliadoEnEvento > 0)
                        {
                            TempData["WarningMensaje"] += "Total de afiliados no registrados porque ya estan participando en otro evento con el mismo horario: " + afiliadoEnEvento.ToString() + "  \n";
                            foreach (var r in afiliadosEnEventoId)
                            {
                                TempData["WarningMensaje"] += "Identificación: " + r + " \n";
                            }

                        }
                        if(afiliadoParicipacion > 0)
                        {
                            TempData["WarningMensaje"] += "Total de afiliados no registrados porque ya han participado 3 veces el mismo año: " + afiliadoParicipacion.ToString() + "  \n";
                            foreach (var rr in participantesList.Where(x => x.participacion >=3))
                            {
                                TempData["WarningMensaje"] += "Identificación: " + rr.Identificacion + " \n";
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMensaje"] = "Error en la carga. Plantilla seleccionada no es correcta";
                    return RedirectToAction("create", new { id = eventoid });
                }
            }

            // string mensaje = new JavaScriptSerializer().Serialize(new { totalregistrados = totalregistrados, totalregistro = totalregistro, totalduplicado = totalduplicado });

            TempData["Mensaje"] = Json(new { totalregistrados = totalregistrados, totalregistro = participantesList.Count(), totalduplicado = totalduplicado, totalRechazados = participantesList.Where(x => x.Estatus != "PDSS").Count() });
            return RedirectToAction("create", new { id = eventoid });
        }

        [VerifyUser]
        public ActionResult Index()
        {

            return View();
        }

        [VerifyUser]
        public ActionResult ValidaData(int id)
        {
            List<Participantes> collection = null;

            if (id != 0)
            {
                ViewBag.evento = id;
                collection = dm.SELECT_PARTICIPANTES(Convert.ToInt32(id), Convert.ToInt32(Session["EmpresaCodigo"]));
            }
            return View(collection);
        }

        // GET: Participantes/Details/5
        public ActionResult Details(int id)
        {
            var actividad = dm.SELECT_ACTIVIDADES_EDUCATIVAS(id, Convert.ToInt32(Session["EmpresaCodigo"]));
            var participantes = dm.SELECT_PARTICIPANTES(id, Convert.ToInt32(Session["EmpresaCodigo"])).Where(t => t.Estatus.ToUpper() == "ASISTIO").ToList();

            if (actividad.Count > 0)
            {
                var x = new ResumenActividad();
                x.Header = actividad[0];
                x.Partipante = participantes;

                x.ParticipantesConfigurados = participantes.Where(q => q.Servicio == "0" | q.TipoCobertura == "0" | q.Cobertura == "").Count() > 0;

                return View(x);
            }
            else
                return RedirectToAction("index", "home");
        }

        public ActionResult Completado(int id)
        {

            var p = dm.SELECT_PARTICIPANTES(id, Convert.ToInt32(Session["EmpresaCodigo"]));

            if (p.Count > 0)
            {
                dm.UPDATE_ACTIVIDADES_EDUCATIVAS(id, "VALIDADA",usuario);

                try
                {
                    string body = System.IO.File.ReadAllText(ConfigurationManager.AppSettings["Correoshtml"] + @"\NuevaActividadEducativa.html").ToString();
                    string url = ConfigurationManager.AppSettings["urlAplication"];
                    body = body.Replace("{url}", url + "/Participantes/validadata/" + id.ToString());

                    dm.sendmailhtml(ConfigurationManager.AppSettings["emailValida"], "Nueva Actividad Educativa " + id.ToString(), body);
                }
                catch { }

                return RedirectToAction("Index", "Actividades");
            }
            else
            {
                TempData["ErrorMensaje"] = "Debe tener participantes para marcar como completada.";
                return RedirectToAction("Create", new RouteValueDictionary(new { controller = "Participantes", action = "Create", id = id }));

            }
        }

        public ActionResult ActualizarAperturada(int id)
        {

            var p = dm.SELECT_PARTICIPANTES(id, Convert.ToInt32(Session["EmpresaCodigo"]));

           
                dm.UPDATE_ACTIVIDADES_EDUCATIVAS(id, "Aperturada", usuario);


               return RedirectToAction("Index", "Actividades");
            
           
        }
        public ActionResult ActualizarAperturadaR(int id)
        {

            var p = dm.SELECT_PARTICIPANTES(id, Convert.ToInt32(Session["EmpresaCodigo"]));


            dm.UPDATE_ACTIVIDADES_EDUCATIVAS(id, "Aperturada", usuario);


            return RedirectToAction("Index", "ResumenActividad");


        }

        // GET: Participantes/Create
        public ActionResult Create(int id)
        {
            if (id != 0)
            {
                ViewBag.evento = id;
                ViewBag.MarcarCompletado = false;
                ViewBag.Tema = "";
                ViewBag.Estatus = "";

                var a = dm.SELECT_ACTIVIDADES_EDUCATIVAS(id, Convert.ToInt32(Session["EmpresaCodigo"]));
                if (a.Count > 0)
                {
                    if (a[0].Estatus.ToUpper() == "APERTURADA")
                        ViewBag.MarcarCompletado = true;
                    else
                        ViewBag.MarcarCompletado = false;

                    ViewBag.Estatus = a[0].Estatus.ToUpper();
                    ViewBag.Tema = a[0].Tema;
                }
                else
                {
                    RedirectToAction("index", "Actividades");
                }
            }

            return View();
        }

        // POST: Participantes/Create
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

        // GET: Participantes/Edit/5
        public ActionResult Edit(int id, int idp)
        {
            if (id != 0)
                ViewBag.evento = id;

            Participantes p = new Participantes();
            var dm = new DataManagerActividadesEducativas();
            p = dm.SELECT_PARTICIPANTE(idp);
            if (p == null)
            {
                p = new Participantes();
                p.Id = 0;
                p.EventoId = id.ToString();
            }
            return View(p);
        }

        // POST: Participantes/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, Participantes collection, int idp)
        {
            try
            {
                // TODO: Add update logic here
                int duplicado = 0;
                collection.EventoId = id.ToString();
                @ViewBag.evento = id.ToString();
                int prestador = Convert.ToInt32(Session["EmpresaCodigo"]);

                dm.VALIDA_AFILIADOS(collection, Convert.ToInt32(id), prestador);
                if (idp != 0)
                {
                    dm.UPDATE_PARTICIPANTE(idp, collection.Correo, collection.Telefono.Trim().Replace(" ",""));
                    TempData["Mensaje2"] = "Registro actualizado satisfactoriamente.";
                    return RedirectToAction("Create", new { id = id });
                }
                else
                {
                    if (collection.Mensaje != "NO SE ENCUENTRA" && dm.INSERT_PARTICIPANTES(collection, out duplicado) > 0)
                    {
                        TempData["Mensaje2"] = "Registro creado satisfactoriamente.";
                        return RedirectToAction("Create", new { id = id });
                    }
                    else if (duplicado == 1)
                    {
                        TempData["ErrorMensaje"] = "Este Afilido ya esta registrado en esta actividad.";
                        return View(collection);
                    }
                    else if (duplicado == 2)
                    {
                        TempData["ErrorMensaje"] = "Este Afilido ya esta registrado en una actividad diferente.";
                        return View(collection);
                    }
                    else if (duplicado == 3)
                    {
                        TempData["ErrorMensaje"] = "Este Afilido ya ha participado en 3 actividades este año.";
                        return View(collection);
                    }
                    else
                    {
                        TempData["ErrorMensaje"] = "Afilido no se pudo registrar.";
                        return View(collection);
                    }
                }


            }
            catch (Exception ex)
            {
                TempData["ErrorMensaje"] = ex.Message.ToString();
                collection.Mensaje = ex.Message.ToString();
                //return Json(collection);
                return View(collection);
            }
            //return View(collection);
        }

        // GET: Participantes/Delete/5
        public ActionResult Delete(int id, int idp)
        {
            try
            {
                dm.BORRAR_PARTICIPANTE(idp);
                TempData["Mensaje2"] = "Registro eliminado satisfactoriamente.";
                return RedirectToAction("Create", new { id = id });
            }
            catch (Exception ex)
            {

                TempData["ErrorMensaje"] = ex.Message.ToString();
                return RedirectToAction("Create", new { id = id });
            }

        }

        // POST: Participantes/Delete/5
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