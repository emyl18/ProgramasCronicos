using OfficeOpenXml;
using ProgramasCronicos.Areas.ActividadesEducativas.Controllers;
using ProgramasCronicos.Areas.ActividadesEducativas.Models;
using ProgramasCronicos.Areas.GestionAfiliados.Models;
using ProgramasCronicos.Controllers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace ProgramasCronicos.Areas.GestionAfiliados.Controllers
{
    public class AfiliadosController : Controller
    {
        // GET: GestionAfiliados/Afiliados
        GestionDatamanager dm = new GestionDatamanager();
        public string usuario = System.Web.HttpContext.Current.User.Identity.Name;
        public ActionResult Index()
        {
            return View();
        }
        [AccessDeniedAuthorizeAttribute("Administrador", "AutorizadorPalic", "Autorizador", "AdministradorPalic")]
        public ActionResult Create(int id)
        {
            if (id != 0)
            {
                ViewBag.evento = id;
                ViewBag.MarcarCompletado = false;
                ViewBag.Tema = "";
                ViewBag.Estatus = "";

                var a = new GestionDatamanager().BUSCAR_CANDIDATOSbyID(id.ToString(), Session["EmpresaCodigo"].ToString());
                if (a.id > 0)
                {
                    if (a.estatus.ToUpper() == "PENDIENTE")
                        ViewBag.MarcarCompletado = true;
                    else
                        ViewBag.MarcarCompletado = false;
                    ViewBag.Estatus = a.estatus.ToUpper();
                    ViewBag.Tema = a.descripcion;
                }
                else
                {
                    RedirectToAction("index", "Getstion");
                }
            }

            return View();
        }


        public JsonResult LoadDataParticipantes(int id)
        {
            try
            {
                var data = dm.SELECT_Afiliados(id, Session["EmpresaCodigo"].ToString());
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
            CandidatoDetalle afiliado = new CandidatoDetalle();
            afiliado.identificacion = Identificacion;
            int prestador = Convert.ToInt32(Session["EmpresaCodigo"]);
            dm.VALIDA_AFILIADOS(afiliado, Convert.ToInt32(id), prestador);

            return Json(afiliado, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Upload(FormCollection formCollection)
        {
            //if (ViewBag.evento == null)
            //    return View("index");
            var eventoid = "";
            var participantesList = new List<CandidatoDetalle>();
            var totalregistro = 0;
            var totalregistrados = 0;
            var totalduplicado = 0;
            var duplicado = 0;
            var noRegistrados = 0;
            var afiliadoEnEvento = 0;
            var afiliadoEnPrograma = 0;
            var afiliadosEnEventoId = new List<string>();
            var afiliadosEnProgramaId = new List<string>();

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

                        //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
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
                                    var user = new CandidatoDetalle();
                                    user.identificacion = workSheet.Cells[rowIterator, 1].Value.ToString();
                                    //if (workSheet.Cells[rowIterator, 2].Value != null)
                                    //{
                                    //    user.diagnostico = workSheet.Cells[rowIterator, 2].Value.ToString();
                                    //}
                                    //else
                                    //{
                                    //    user.diagnostico = "";
                                    //}
                                    user.diagnostico = workSheet.Cells[rowIterator, 2].Value.ToString().ToUpper();
                                    user.telefono = workSheet.Cells[rowIterator, 3].Value.ToString().Trim().Replace("-", "").Replace(" ", "");
                                    user.id_candidato_programa = Convert.ToInt32(eventoid);
                                    user.usuario = usuario;
                                    dm.VALIDA_AFILIADOS(user, Convert.ToInt32(eventoid), prestador);
                                    participantesList.Add(user);
                                }

                            }
                        }

                        foreach (var r in participantesList.Where (x => x.estatus == "PDSS" || x.estatus == "PREP"))
                        {
                            r.estatus = "PENDIENTE";
                            totalregistrados += dm.INSERT_Afiliados(r, out duplicado);
                            if (duplicado == 2)
                            {
                                afiliadoEnEvento = afiliadoEnEvento + 1;
                                afiliadosEnEventoId.Add(r.identificacion);
                            }
                           else if (duplicado == 1)
                            {
                                afiliadoEnPrograma = afiliadoEnPrograma + 1;
                                afiliadosEnProgramaId.Add(r.identificacion);
                            }
                            else
                            {
                                totalduplicado += duplicado;
                            }

                        }
                        foreach (var r in participantesList.Where(x => x.estatus == "NO SE ENCUENTRA"))
                        {
                            noRegistrados = noRegistrados + 1;
                        }
                        if (noRegistrados > 0)
                        {
                            TempData["WarningMensaje"] = "Total de registros no registrados porque no son afiliados activos: " + noRegistrados.ToString() + "  \n";
                            foreach (var r in participantesList.Where(x => x.estatus == "NO SE ENCUENTRA"))
                            {
                                TempData["WarningMensaje"] += "Identificación: " + r.identificacion + " \n";
                            }

                        }

                        if (afiliadoEnEvento > 0)
                        {
                            TempData["WarningMensaje"] += "Total de registros no registrados porque ya estan participando en una gestión pendiente: " + afiliadoEnEvento.ToString() + "  \n";
                            foreach (var r in afiliadosEnEventoId)
                            {
                                TempData["WarningMensaje"] += "Identificación: " + r + " \n";
                            }

                        }
                        if (afiliadoEnPrograma > 0)
                        {
                            TempData["WarningMensaje"] += "Total de registros no registrados porque ya estan activos en programa: " + afiliadoEnPrograma.ToString() + "  \n";
                            foreach (var r in afiliadosEnProgramaId)
                            {
                                TempData["WarningMensaje"] += "Identificación: " + r + " \n";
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

            TempData["Mensaje"] = Json(new { totalregistrados = totalregistrados, totalregistro = participantesList.Count(), totalduplicado = totalduplicado, totalRechazados = participantesList.Count() });
            return RedirectToAction("create", new { id = eventoid });
        }


        [VerifyUser]
        public ActionResult ValidaData(int id)
        {
            List<CandidatoDetalle> collection = null;

            if (id != 0)
            {
                ViewBag.evento = id;
                collection = dm.BUSCAR_DETALLE_CANDIDATOSbyIDGestion(id.ToString(), Session["EmpresaCodigo"].ToString());
            }
            return View(collection);
        }
        // GET: Participantes/Edit/5
        public ActionResult Edit(int id, int idp)
        {
            if (id != 0)
                ViewBag.evento = id;

            CandidatoDetalle p = new CandidatoDetalle();
          
            p = dm.SELECT_Afiliado(idp, Session["EmpresaCodigo"].ToString());
            if (p == null)
            {
                p = new CandidatoDetalle();
                p.id = 0;
                p.id_candidato_programa = id;
            }
            return View(p);
        }

        // POST: Participantes/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, CandidatoDetalle collection, int idp)
        {
            try
            {
                // TODO: Add update logic here
                int duplicado = 0;
                collection.id = idp;
                collection.id_candidato_programa=id;
                collection.usuario = usuario;
                @ViewBag.evento = id.ToString();
                int prestador = Convert.ToInt32(Session["EmpresaCodigo"]);

                dm.VALIDA_AFILIADOS(collection, Convert.ToInt32(id), prestador);
                if (idp != 0)
                {
                    collection.estatus = "PENDIENTE";
                    dm.INSERT_Afiliados(collection, out duplicado);
                    TempData["Mensaje2"] = "Registro actualizado satisfactoriamente.";
                    return RedirectToAction("Create", new { id = id });
                }
                else
                {
                    collection.estatus = "PENDIENTE";
                    if (dm.INSERT_Afiliados(collection, out duplicado) > 0)
                    {
                        TempData["Mensaje2"] = "Registro creado satisfactoriamente.";
                        return RedirectToAction("Create", new { id = id });
                    }
                    else if (duplicado == 1)
                    {
                        TempData["ErrorMensaje"] = "Este afilido ya se encuentra activo en un programa.";
                        return View(collection);
                    }
                    else if (duplicado == 2)
                    {
                        TempData["ErrorMensaje"] = "Este afilido ya fue gestionado.";
                        return View(collection);
                    }
                    else
                    {
                        TempData["ErrorMensaje"] = "El afilido no se pudo registrar.";
                        return View(collection);
                    }
                }


            }
            catch (Exception ex)
            {
                TempData["ErrorMensaje"] = ex.Message.ToString();
                
                //return Json(collection);
                return View(collection);
            }
            //return View(collection);
        }

        // GET: Participantes/Delete/5
        public ActionResult Delete(int id,int idp)
        {
            try
            {
                dm.BORRAR_CANDIDATO_D(idp);
                TempData["Mensaje2"] = "Registro eliminado satisfactoriamente.";
                return RedirectToAction("Create", new { id = id });
            }
            catch (Exception ex)
            {

                TempData["ErrorMensaje"] = ex.Message.ToString();
                return RedirectToAction("Create", new { id = id });
            }

        }
        [HttpGet]
        public JsonResult Historico(int id, string cdperson)
        {
            try
            {
              var data=  dm.Select_Historico(id,cdperson);
              
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

               return Json("{id:0}");
            }

        }

        [HttpGet]
        public JsonResult GuardarGestion(string id, string comentario, string estatus,string cdperson,string idevento)
        {
            try
            {
                var data = dm.GESTIONAR(estatus, usuario, id, comentario,idevento,cdperson);
                TempData["Mensaje2"] = "Registro guardado satisfactoriamente.";
                //return RedirectToAction("Create", new { id = idevento });
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                TempData["ErrorMensaje"] = ex.Message.ToString();
                return Json("{id:0}");
            }

        }



        public ActionResult Completado(int id)
        {

            var p = dm.BUSCAR_DETALLE_CANDIDATOSbyIDGestion(id.ToString(), Session["EmpresaCodigo"].ToString());

            if (p.Count > 0)
            {
               

                try
                {
                 dm.ACTUALIZAR_ESTATUS("COMPLETADA", usuario,id.ToString());
                }
                catch { }

                return RedirectToAction("Index", "Getstion",id=id);
            }
            else
            {
                TempData["ErrorMensaje"] = "Debe tener afiliados para marcar como completada.";
                return RedirectToAction("Create", new RouteValueDictionary(new { controller = "Participantes", action = "Create", id = id }));

            }
        }

       
    }
}