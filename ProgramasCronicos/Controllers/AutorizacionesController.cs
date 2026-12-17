using ProgramasCronicos.Models;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;

namespace ProgramasCronicos.Controllers
{
    [Authorize]
    [VerifyUser]
    public class AutorizacionesController : Controller
    {
        DataManager dm = new DataManager();
        public AutorizacionesController()
        {
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult ImagenesPendientes()
        {
            return View();
        }
        [AccessDeniedAuthorizeAttribute("AdministradorPalic")]
        public ActionResult ConsultaPaliativo()
        {
            return View();
        }

        public JsonResult ListaReclamacionesImagen(int NoPrestador)
        {
            var result = dm.ListaReclamacionesImagenes(NoPrestador);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult Actualizar_PreReclamacion(string reclamacion, string estatus, string comentario)
        {
            string result = "";
            try
            {


                result = dm.actualizar_PreReclamacion(reclamacion, estatus, comentario);

                if (result != "00" && result != "0")
                    throw new Exception();

                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception)
            {
                Response.StatusCode = (int)System.Net.HttpStatusCode.InternalServerError;
                return Json(result, JsonRequestBehavior.AllowGet);
            }

        }

        [AccessDeniedAuthorizeAttribute("Administrador", "Autorizador", "AutorizadorPalic", "AdministradorPalic", "Enfermeria", "Medico", "Psicologo", "TabajadorSocial", "ConsejeroEspiritual")]
        public JsonResult cancelar_reclamacion(FormCollection parameteres)
        {
            string result = "";
            try
            {
                string cod_prod = Session["EmpresaCodigo"].ToString();
                string afiliado = parameteres["afiliado"].ToString();
                string reclamacion = parameteres["reclamacion"].ToString();
                string numSession = parameteres["numSession"].ToString();
                string comentario = parameteres["comentario"].ToString();
                string usuario = System.Web.HttpContext.Current.User.Identity.Name;
                string autorizacion = parameteres["autorizacion"].ToString();
                result = dm.cancelar_reclamacion(cod_prod, afiliado, reclamacion, numSession, comentario, usuario, autorizacion);

                if (result != "00" && result != "0")
                    throw new Exception();

                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception E)
            {
                Response.StatusCode = (int)System.Net.HttpStatusCode.InternalServerError;
                return Json(result, JsonRequestBehavior.AllowGet);
            }

        }

        public JsonResult consulta_detalles_reclamacion(string autorizacion, int reclamante, string anio, string ramo, string reclamo, string tipo, string usuario, string afiliado)
        {
            string cod_prod = Session["EmpresaCodigo"].ToString();

            var result = dm.ConsultaReclamacion(cod_prod, anio, ramo, reclamo, Session["TipoPrestador"].ToString(), System.Web.HttpContext.Current.User.Identity.Name, afiliado);
            Session["reclamacion_seleccionada"] = autorizacion;
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult consulta_detalles_PreReclamacion(string autorizacion, int reclamante, string anio, string ramo, string reclamo, string tipo, string usuario, string afiliado)
        {
            string cod_prod = Session["EmpresaCodigo"].ToString();

            var result = dm.ConsultaPreReclamacion(cod_prod, reclamo, Session["TipoPrestador"].ToString(), System.Web.HttpContext.Current.User.Identity.Name, afiliado);
            Session["reclamacion_seleccionada"] = autorizacion;
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult consulta_detalles_receta(string ID_Receta, string plastico)
        {
            string cod_prod = Session["EmpresaCodigo"].ToString();
            Receta receta = null;

            if (ID_Receta != null)
            {
                receta = dm.GetReceta(ID_Receta, plastico);
            }
            if (receta.Cedula.Length == 11)
            {
                plastico = dm.BuscaPlastico(receta.Cedula);
            }
            else
            {
                plastico = receta.Plastico;
            }
            string paliativo = Session["paliativo"].ToString();
            var r = dm.ComprobacionDerecho(plastico.ToString(), cod_prod, paliativo);
            if (r.CodigoRespuesta == "0")
            {
                if (ID_Receta != null)
                {
                    r.Medicamentos = receta.Detalle;// listaReceta.Detalle;
                    r.IDReceta = Convert.ToInt32(ID_Receta);
                    r.Receta = receta;// listaReceta;
                }
            }

            return Json(r, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult ProcesarImagenReclamacion(int NoPrestador)
        {
            List<ReclamacionImagen> registrosValidos = new List<ReclamacionImagen>();
            string projectOnBasePath = "\\OnBase\\";
            string onBaseImagePath = projectOnBasePath + "Imagenes\\";

#if DEBUG
            string fileOnbasePath = @"\PruebaOnBase\" + @"Imagenes";
#else
            string fileOnbasePath = System.Configuration.ConfigurationManager.AppSettings["OnBaseTxtPath"] + "Imagenes";
#endif

            try
            {

                string projectPath = System.Configuration.ConfigurationManager.AppSettings["ProjectPath"];

                string txtFile = projectPath + projectOnBasePath;
#if DEBUG

                txtFile = Server.MapPath(fileOnbasePath);
                projectPath = txtFile;
                onBaseImagePath = "";
#else
                txtFile = projectPath + projectOnBasePath;
#endif




                IEnumerable<string> files = System.IO.Directory.EnumerateFiles(txtFile).Where(x => x.Contains(NoPrestador.ToString())).Select(x => Path.GetFileNameWithoutExtension(x));
                int fileCount = files.Count() > 0 ? files.Select(x => int.Parse(x.Split('_')[1])).Max() + 1 : 0;

                //if (System.IO.File.Exists(txtFile + NoPrestador + ".txt"))
                //    throw new Exception();

                var result = dm.ListaReclamacionesImagenes(NoPrestador);
                int ctd = 0;

                List<string> onBaseFileLines = new List<string>();

                foreach (var key in Request.Files.AllKeys)
                {
                    string[] keys = key.Split('-');
                    var secuencial = keys[0];
                    var cobertura = keys[1];

                    HttpPostedFileBase imageFile = Request.Files[key];

                    var reclamacion = result.FirstOrDefault(x => x.secuencial == secuencial && x.cobertura == cobertura);

                    string filename = string.Format("{0}_{1}_{2}{3}", reclamacion.cobertura, secuencial, ctd, Path.GetExtension(imageFile.FileName));
                    string dir = projectPath + onBaseImagePath;
                    string outputDir = dir + filename;

                    if (!Directory.Exists(dir))
                        Directory.CreateDirectory(dir);

                    if (!System.IO.File.Exists(outputDir))
                        imageFile.SaveAs(outputDir);


                    onBaseFileLines.Add(string.Format("{0}|{1}|{2}|158:{3}|166:{4}", reclamacion.anio + reclamacion.ramo + secuencial, 269, fileOnbasePath + @"\" + filename, reclamacion.anio + reclamacion.ramo + secuencial, reclamacion.cobertura));
                    //onBaseFileLines.Add(string.Format("{0}|{1}|{2}|102:{3}|128:{4}|119:{5}|127:{7}", reclamacion.anio + reclamacion.ramo + secuencial, reclamacion.cobertura, fileOnbasePath + @"\" + NoPrestador + @"\" + filename, 269, NoPrestador, DateTime.Now.ToString("MM/dd/yyyy"), reclamacion.ramo, reclamacion.afiliado));

                    registrosValidos.Add(reclamacion);

                    ctd++;

                }

                System.IO.File.AppendAllLines(txtFile + NoPrestador + "_" + fileCount + ".txt", onBaseFileLines);

                foreach (var registro in registrosValidos)
                {
                    dm.procesa_reclamacion_imagen(registro);
                }

                return null;
            }
            catch (Exception e)
            {

                return Json(new ErrorResponse() { Message = e.Message, ErrorCode = 500 }, JsonRequestBehavior.AllowGet);
            }
        }

        //        [HttpPost]
        //        public ActionResult ProcesarImagenReclamacion(int NoPrestador)
        //        {
        //            List<ReclamacionImagen> registrosValidos = new List<ReclamacionImagen>();
        //            string projectOnBasePath = "/OnBase/";
        //            string onBaseImagePath = projectOnBasePath + "Imagenes/";

        //#if DEBUG
        //            string fileOnbasePath = @".\PruebaOnBase\" + @"Imagenes";
        //#else
        //            string fileOnbasePath = System.Configuration.ConfigurationManager.AppSettings["OnBaseTxtPath"] + "Imagenes";
        //#endif
        //            try
        //            {
        //                string txtFile = HttpContext.Request.MapPath(projectOnBasePath);

        //                IEnumerable<string> files = System.IO.Directory.EnumerateFiles(txtFile).Where(x => x.Contains(NoPrestador.ToString())).Select(x => Path.GetFileNameWithoutExtension(x));
        //                int fileCount = files.Count() > 0 ? files.Select(x => int.Parse(x.Split('_')[1])).Max() + 1 : 0;

        //                //if (System.IO.File.Exists(txtFile + NoPrestador + ".txt"))
        //                //    throw new Exception();

        //                var result = dm.ListaReclamacionesImagenes(NoPrestador);
        //                int ctd = 0;

        //                List<string> onBaseFileLines = new List<string>();

        //                foreach (var secuencial in Request.Files.AllKeys)
        //                {
        //                    HttpPostedFileBase imageFile = Request.Files[secuencial];

        //                    var reclamacion = result.FirstOrDefault(x => x.secuencial == secuencial);

        //                    string filename = string.Format("{0}_{1}_{2}{3}", reclamacion.cobertura, secuencial, ctd, Path.GetExtension(imageFile.FileName));
        //                    string dir = HttpContext.Request.MapPath(onBaseImagePath + NoPrestador + "/");
        //                    string outputDir = dir + filename;

        //                    if (!Directory.Exists(dir))
        //                        Directory.CreateDirectory(dir);

        //                    if (!System.IO.File.Exists(outputDir))
        //                        imageFile.SaveAs(outputDir);



        //                    onBaseFileLines.Add(string.Format("{0}|{1}|{2}|102:{3}|128:{4}|119:{5}|127:{7}", secuencial, reclamacion.cobertura, fileOnbasePath + @"\" + NoPrestador + @"\" + filename, 32, NoPrestador, DateTime.Now.ToString("MM/dd/yyyy"), reclamacion.ramo, reclamacion.afiliado));

        //                    registrosValidos.Add(reclamacion);

        //                    ctd++;

        //                }

        //                System.IO.File.AppendAllLines(txtFile + NoPrestador + "_" + fileCount + ".txt", onBaseFileLines);

        //                foreach (var registro in registrosValidos)
        //                {
        //                    dm.procesa_reclamacion_imagen(registro);
        //                }

        //                return null;
        //            }
        //            catch (Exception e)
        //            {
        //                Response.StatusCode = 500;
        //                return Content(e.Message);
        //            }
        //        }

        public JsonResult validaAfiliado(string plastico, string usuario)
        {

            if (plastico.Length == 11)
            {
                plastico = dm.BuscaPlastico(plastico);
            }
            string cod_prod = Session["EmpresaCodigo"].ToString();
            string paliativo = Session["paliativo"].ToString();
            var r = dm.ComprobacionDerecho(plastico.ToString(), cod_prod, paliativo);

            if (r.CdPerson != null)
            {
                if (r.ProgramasAsignados.Count > 0)
                {
                    var data = dm.validaAfiliado(plastico, Session["EmpresaCodigo"].ToString(), Session["TipoPrestador"].ToString(), usuario);
                    return Json(data, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new Afiliado() { errCode = "99", errMsg = "El Afiliado no está asignado a un programa." }, JsonRequestBehavior.AllowGet);
                }
            }
            else
            {
                return Json(new Afiliado() { errCode = "99", errMsg = r.DescripcionRespuesta }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult validaAfiliadoNormal(string plastico, string usuario)
        {

            if (plastico.Length == 11)
            {
                plastico = dm.BuscaPlastico(plastico);
            }
            string cod_prod = Session["EmpresaCodigo"].ToString();
            string paliativo = Session["paliativo"].ToString();
            var r = dm.ComprobacionDerecho(plastico.ToString(), cod_prod, paliativo);

            if (r.CdPerson != null)
            {
                if (Session["validarPrograma"].ToString() == "S")
                {
                    var data = dm.validaAfiliado(plastico, Session["EmpresaCodigo"].ToString(), Session["TipoPrestador"].ToString(), usuario);
                    return Json(data, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    if (r.ProgramasAsignados.Count() == 0)
                    {
                        return Json(new Afiliado() { errCode = "99", errMsg = "El Afiliado no está asignado a un programa." }, JsonRequestBehavior.AllowGet);

                    }
                    var data = dm.validaAfiliado(plastico, Session["EmpresaCodigo"].ToString(), Session["TipoPrestador"].ToString(), usuario);
                    return Json(data, JsonRequestBehavior.AllowGet);
                }
            }
            else
            {
                return Json(new Afiliado() { errCode = "99", errMsg = r.DescripcionRespuesta }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        public ActionResult upload(string session)
        {
            foreach (string item in Request.Files)
            {
                HttpPostedFileBase file = Request.Files[item] as HttpPostedFileBase;
                string fileName = file.FileName;
                string UploadPath = "~/Images/";
                string path = "";
                if (file.ContentLength == 0)
                    continue; ;
                if (file.ContentLength > 0)
                {
                    string extension = Path.GetExtension(file.FileName);
                    var b = true;
                    int x = 1;
                    while (b)
                    {
                        if (System.IO.File.Exists(Path.Combine(HttpContext.Request.MapPath(UploadPath), session + "-" + x.ToString() + extension)))
                        {
                            x++;
                        }
                        else
                        {
                            path = Path.Combine(HttpContext.Request.MapPath(UploadPath), session + "-" + x.ToString() + extension);
                            b = false;
                        }
                    }



                    file.SaveAs(path);
                }
            }

            return Json("");
        }

        public JsonResult ListaReclamacionesCobertura(string fechaDesde, string fechaHasta, string usuario)
        {
            var data = dm.listaConsultaCobertura(Convert.ToDateTime(fechaDesde), Convert.ToDateTime(fechaHasta), Session["EmpresaCodigo"].ToString());
            var r = Json(data, JsonRequestBehavior.AllowGet);
            r.MaxJsonLength = Int32.MaxValue;
            return r;
        }

        public JsonResult ListaReclamaciones(string fechaDesde, string fechaHasta, string usuario)
        {
            var data = dm.listaConsulta(Convert.ToDateTime(fechaDesde), Convert.ToDateTime(fechaHasta), Session["EmpresaCodigo"].ToString(), usuario, 0);
            var r = Json(data, JsonRequestBehavior.AllowGet);
            r.MaxJsonLength = Int32.MaxValue;
            return r;
        }
        public JsonResult ListaRecetas(string fechaDesde, string fechaHasta)
        {
            var data = dm.listaReceta(Convert.ToDateTime(fechaDesde), Convert.ToDateTime(fechaHasta), Session["EmpresaCodigo"].ToString());
            var r = Json(data, JsonRequestBehavior.AllowGet);
            r.MaxJsonLength = Int32.MaxValue;
            return r;
        }
        public JsonResult ListaDatosPaliativo(string cod_empleador)
        {
            var data = dm.listaDatosPaliativos(cod_empleador, Session["EmpresaCodigo"].ToString());
            var r = Json(data, JsonRequestBehavior.AllowGet);
            r.MaxJsonLength = Int32.MaxValue;
            return r;
        }

        public JsonResult EstatisitcaPaliativo()
        {
            var data = dm.estadisticasPaliativos(Session["EmpresaCodigo"].ToString());
            var r = Json(data, JsonRequestBehavior.AllowGet);
            r.MaxJsonLength = Int32.MaxValue;
            return r;
        }
        [HttpPost]
        [AccessDeniedAuthorizeAttribute("Administrador", "RegistroEncuentro", "ConsultaReceta", "AdministradorPalic")]
        public ActionResult CancelarReceta(string ID, string comentario)
        {
            try
            {
                var result = 0;


                result = dm.CancelarReceta(ID, System.Web.HttpContext.Current.User.Identity.Name, comentario);



                //if (result > 0)
                //{

                //    Response.StatusCode = (int)System.Net.HttpStatusCode.OK;
                //    return View("printReceta",obj);
                //}

                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                Response.StatusCode = (int)System.Net.HttpStatusCode.InternalServerError;
                return Json(e, JsonRequestBehavior.AllowGet);
            }
        }


        public JsonResult ListaReclamacionesRegEncuentro(string fechaDesde, string fechaHasta)
        {
            var data = dm.listaConsultaRegEncuentro(Convert.ToDateTime(fechaDesde), Convert.ToDateTime(fechaHasta), Session["EmpresaCodigo"].ToString());
            var r = Json(data, JsonRequestBehavior.AllowGet);
            r.MaxJsonLength = Int32.MaxValue;
            return r;
        }
        public JsonResult ListaPrefactura(string periodo)
        {
            var data = dm.listaConsultaPreFactura(periodo, Session["EmpresaCodigo"].ToString());
            var r = Json(data, JsonRequestBehavior.AllowGet);
            r.MaxJsonLength = Int32.MaxValue;
            return r;
        }

        public JsonResult ListaReclamacionesSegTel(string fechaDesde, string fechaHasta)
        {
            var data = dm.listaConsultaSegTel(Convert.ToDateTime(fechaDesde), Convert.ToDateTime(fechaHasta), Session["EmpresaCodigo"].ToString());
            var r = Json(data, JsonRequestBehavior.AllowGet);
            r.MaxJsonLength = Int32.MaxValue;
            return r;
        }

        public JsonResult ListaPresonasSinPluri()
        {
            var data = dm.listaPersonasSinPluri(Session["EmpresaCodigo"].ToString());
            var r = Json(data, JsonRequestBehavior.AllowGet);
            r.MaxJsonLength = Int32.MaxValue;
            return r;
        }
        public JsonResult ListaPresonasPendientes()
        {
            var data = dm.listaPersonasPendientes(Session["EmpresaCodigo"].ToString());
            var r = Json(data, JsonRequestBehavior.AllowGet);
            r.MaxJsonLength = Int32.MaxValue;
            return r;
        }
        public JsonResult ListaSegTelPendientes()
        {
            var data = dm.listaSegTelPendientes(Session["EmpresaCodigo"].ToString());
            var r = Json(data, JsonRequestBehavior.AllowGet);
            r.MaxJsonLength = Int32.MaxValue;
            return r;
        }

        public JsonResult ListaPresonasPluri()
        {
            var data = dm.listaPersonasPluri(Session["EmpresaCodigo"].ToString());
            var r = Json(data, JsonRequestBehavior.AllowGet);
            r.MaxJsonLength = Int32.MaxValue;
            return r;
        }

        public JsonResult ListaReclamacionesAfiliados()
        {
            var data = dm.listaConsultaAfiliado(Session["EmpresaCodigo"].ToString());
            var r = Json(data, JsonRequestBehavior.AllowGet);
            r.MaxJsonLength = Int32.MaxValue;
            return r;
        }

        public JsonResult ListaCoberturas(string session, string solovoluntario)
        {
            if (solovoluntario == "C")
                solovoluntario = "S";
            else
                solovoluntario = "N";

            var data = dm.ListaCoberturas(session, solovoluntario);
            var r = Json(data, JsonRequestBehavior.AllowGet);
            r.MaxJsonLength = Int32.MaxValue;
            return r;
        }
        public JsonResult ListaCobertura(string session, string solovoluntario)
        {
            var data = dm.SListaCoberturas(session, solovoluntario);
            var r = Json(data, JsonRequestBehavior.AllowGet);
            r.MaxJsonLength = Int32.MaxValue;
            return r;
        }
        public JsonResult DetalleCobertura(string session, string tipoAfiliado, string tipoCobertura, string cobertura, int frecuencia)
        {
            var data = dm.DetalleCobertura(session, tipoAfiliado, tipoCobertura, cobertura, frecuencia);
            if (Session["Telemedicina"].ToString() == "S" && data.tipoCobertura == "CONSULTAS")
            {
                data.ind_telemedicina = "S";
            }
            else
            {
                data.ind_telemedicina = "N";
            }

            data.ind_telemedicina = "N";
            var esCapitado = dm.validaCapitadoSanistas(Session["EmpresaCodigo"].ToString());


            if (esCapitado && Session["validarPrograma"].ToString()=="S")
            {
                data.pagado = 0;
                data.reclamado = 0;
                data.diferencia = 0;
                data.porciento = "";
            }
            

            var r = Json(data, JsonRequestBehavior.AllowGet);
            r.MaxJsonLength = Int32.MaxValue;
            return r;
        }
        public JsonResult ListaRemitentes(string valor)
        {
            var data = dm.ListaRemitentes(valor, "");
            var r = Json(data, JsonRequestBehavior.AllowGet);
            r.MaxJsonLength = Int32.MaxValue;
            return r;
        }

        public JsonResult ListaRemitentesCodigo(string valor)
        {
            var data = dm.ListaRemitentes(valor);
            var r = Json(data, JsonRequestBehavior.AllowGet);
            r.MaxJsonLength = Int32.MaxValue;
            return r;
        }

        public JsonResult ValidaDiagnostico(string session, string diagnostico)
        {
            var result = dm.validaDiagnostico(session, diagnostico);

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult Procesar(ParametrosAutorizacion collection)
        {
            var coberturas = collection.ListaCoberturas.Split(';');
            //var telemedi = collection.ListaTelemedicinas.Split(';');
            collection.Telemedicinaslist = new List<Telemedicinas>();
            //for(int i=0;i<=coberturas.Length-1;i++)
            //{
            //    collection.Telemedicinaslist.Add(new Telemedicinas
            //    {
            //        cobertura = coberturas[i].ToString(),
            //    telemedicina = telemedi[i].ToString()

            //    });
            //}


            var data = dm.procesa_autorizacion(collection);
            var r = Json(data, JsonRequestBehavior.AllowGet);
            r.MaxJsonLength = Int32.MaxValue;
            return r;
        }

        public ActionResult printprefact(string periodo)
        {


            var data = dm.ResumenPrefactura(periodo, Session["EmpresaCodigo"].ToString());

            data.paliativo = Session["paliativo"].ToString();
            return View(data);
        }

        public ActionResult printPaliativoEst()
        {


            var data = dm.estadisticasPaliativos(Session["EmpresaCodigo"].ToString());

            return View(data);
        }
        public ActionResult printfact(string reclamacion)
        {

            if (reclamacion == null)
                reclamacion = Session["reclamacion_seleccionada"].ToString();

            string[] v = reclamacion.Split(new char[] { '-' });
            string nombreReclamante = "";
            var data = dm.ListaRemitentes(Session["EmpresaCodigo"].ToString());
            if (data.Count > 0)
            {
                nombreReclamante = data[0].descripcion;
            }

            var r = dm.ConsultaReclamacion(Session["EmpresaCodigo"].ToString(), v[0], v[1], v[2], Session["TipoPrestador"].ToString(), System.Web.HttpContext.Current.User.Identity.Name, nombreReclamante);
            r.diagnosticos = dm.LISTA_DIGNOSTICO_RECL(v[0].ToString(), v[1].ToString(), v[2].ToString());
            Barcode39 bc39 = new Barcode39();
            bc39.Code = v[0] + v[1].PadLeft(2, '0') + "01" + v[2].PadLeft(8, '0'); //Request["code"];
            //anio + ramo.PadLeft(2, '0') + "01" + secuencia.PadLeft(8, '0');

            System.Drawing.Image bc = bc39.CreateDrawingImage(System.Drawing.Color.Black, System.Drawing.Color.White);


            using (MemoryStream mem = new MemoryStream())
            {
                bc.Save(mem, System.Drawing.Imaging.ImageFormat.Jpeg);
                string arr = "data:image/jpeg;base64," + Convert.ToBase64String(mem.ToArray());

                if (TempData["printFactImage"] != null)
                    TempData.Remove("printFactImage");

                TempData.Add("printFactImage", arr);
            }

            foreach (var i in r.Detail)
            {
                i.porciento = ProgramasHelpers.CalcularPorciento(i.reclamado, i.diferencia);
            }

            return View(r);
        }

        public ActionResult printfactPluri(string reclamacion)
        {

            if (reclamacion == null)
                reclamacion = Session["reclamacion_seleccionada"].ToString();

            string[] v = reclamacion.Split(new char[] { '-' });
            string nombreReclamante = "";
            var data = dm.ListaRemitentes(Session["EmpresaCodigo"].ToString());
            if (data.Count > 0)
            {
                nombreReclamante = data[0].descripcion;
            }

            var r = dm.ConsultaReclamacion(Session["EmpresaCodigo"].ToString(), v[0], v[1], v[2], Session["TipoPrestador"].ToString(), System.Web.HttpContext.Current.User.Identity.Name, nombreReclamante);
            r.diagnosticos = dm.LISTA_DIGNOSTICO_RECL(v[0].ToString(), v[1].ToString(), v[2].ToString());
            Barcode39 bc39 = new Barcode39();
            bc39.Code = v[0] + v[1].PadLeft(2, '0') + "01" + v[2].PadLeft(8, '0'); //Request["code"];
            //anio + ramo.PadLeft(2, '0') + "01" + secuencia.PadLeft(8, '0');

            System.Drawing.Image bc = bc39.CreateDrawingImage(System.Drawing.Color.Black, System.Drawing.Color.White);


            using (MemoryStream mem = new MemoryStream())
            {
                bc.Save(mem, System.Drawing.Imaging.ImageFormat.Jpeg);
                string arr = "data:image/jpeg;base64," + Convert.ToBase64String(mem.ToArray());

                if (TempData["printFactImage"] != null)
                    TempData.Remove("printFactImage");

                TempData.Add("printFactImage", arr);
            }

            foreach (var i in r.Detail)
            {
                i.porciento = ProgramasHelpers.CalcularPorciento(i.reclamado, i.diferencia);
            }

            return View(r);
        }
        public ActionResult printfactCapitado(string reclamacion)
        {

            if (reclamacion == null)
                reclamacion = Session["reclamacion_seleccionada"].ToString();

            string[] v = reclamacion.Split(new char[] { '-' });
            string nombreReclamante = "";
            var data = dm.ListaRemitentes(Session["EmpresaCodigo"].ToString());
            if (data.Count > 0)
            {
                nombreReclamante = data[0].descripcion;
            }

            var r = dm.ConsultaPreReclamacion(Session["EmpresaCodigo"].ToString(), v[0], Session["TipoPrestador"].ToString(), System.Web.HttpContext.Current.User.Identity.Name, nombreReclamante);
            r.diagnosticos = dm.LISTA_DIGNOSTICO_PRE_RECL(v[0].ToString());
            Barcode39 bc39 = new Barcode39();
            bc39.Code = v[0].ToString(); //+ v[1].PadLeft(2, '0') + "01" + v[2].PadLeft(8, '0'); //Request["code"];
            //anio + ramo.PadLeft(2, '0') + "01" + secuencia.PadLeft(8, '0');

            System.Drawing.Image bc = bc39.CreateDrawingImage(System.Drawing.Color.Black, System.Drawing.Color.White);


            using (MemoryStream mem = new MemoryStream())
            {
                bc.Save(mem, System.Drawing.Imaging.ImageFormat.Jpeg);
                string arr = "data:image/jpeg;base64," + Convert.ToBase64String(mem.ToArray());

                if (TempData["printFactImage"] != null)
                    TempData.Remove("printFactImage");

                TempData.Add("printFactImage", arr);
            }

            foreach (var i in r.Detail)
            {
                i.porciento = 0; //ProgramasHelpers.CalcularPorciento(i.reclamado, i.diferencia);
            }

            return View(r);
        }


        [AccessDeniedAuthorizeAttribute("Administrador", "Autorizador", "AutorizadorPalic", "AdministradorPalic", "SeguimientoTel", "Consultas", "Enfermeria", "Medico", "Psicologo", "TabajadorSocial", "ConsejeroEspiritual")]
        public ActionResult Consulta()
        {
            TempData["ltUsuarios"] = dm.ListUsuarios(Session["EmpresaCodigo"].ToString());
            return View();
        }
        [AccessDeniedAuthorizeAttribute("Administrador", "RegistroEncuentro", "AdministradorPalic", "Consultas", "Enfermeria", "Medico", "Psicologo", "TabajadorSocial", "ConsejeroEspiritual")]
        public ActionResult ConsultaRegEncuentro()
        {
            TempData["ltUsuarios"] = dm.ListUsuarios(Session["EmpresaCodigo"].ToString());
            return View();
        }
        [AccessDeniedAuthorizeAttribute("Administrador", "RegistroEncuentro", "AdministradorPalic", "Consultas", "Enfermeria", "Medico", "Psicologo", "TabajadorSocial", "ConsejeroEspiritual")]
        public ActionResult ConsultaPrefactura()
        {
            TempData["ltPeriodos"] = dm.ListPeriodos(Session["EmpresaCodigo"].ToString());
            return View();
        }


        //ConsultaSegTelelefonico
        [AccessDeniedAuthorizeAttribute("Administrador", "RegistroEncuentro", "AdministradorPalic", "SeguimientoTel", "Consultas", "Enfermeria", "Medico", "Psicologo", "TabajadorSocial", "ConsejeroEspiritual")]
        public ActionResult ConsultaSegTelefonico()
        {
            TempData["ltUsuarios"] = dm.ListUsuarios(Session["EmpresaCodigo"].ToString());
            return View();
        }
        [AccessDeniedAuthorizeAttribute("Administrador", "RegistroEncuentro", "ConsultaReceta", "AdministradorPalic", "Consultas", "Medico")]
        public ActionResult ConsultaReceta()
        {
            TempData["ltUsuarios"] = dm.ListUsuarios(Session["EmpresaCodigo"].ToString());
            return View();
        }


        [AccessDeniedAuthorizeAttribute("Administrador", "Autorizador", "AutorizadorPalic", "AdministradorPalic", "SeguimientoTel", "Consultas", "Enfermeria", "Medico", "Psicologo", "TabajadorSocial", "ConsejeroEspiritual")]
        public ActionResult ConsultaAfiliado()
        {
            TempData["ltUsuarios"] = dm.ListUsuarios(Session["EmpresaCodigo"].ToString());
            return View();
        }


        [AccessDeniedAuthorizeAttribute("Administrador", "Autorizador", "AdministradorPalic", "Enfermeria", "Medico", "Psicologo", "TabajadorSocial", "ConsejeroEspiritual")]
        public ActionResult Autorizar()
        {
            var listaDiagnosticos = dm.ListaDiagnosticos(Session["EmpresaCodigo"].ToString());
            TempData["ltDiagnosticos"] = listaDiagnosticos;

            var data = dm.ListaRemitentes(Session["EmpresaCodigo"].ToString());
            if (data.Count > 0)
            {
                TempData["hfsol"] = data[0].codigo;
                TempData["txtRemitente"] = data[0].descripcion;
                TempData["hftipoproveedor"] = data[0].tiporemitente;
            }


            if (Session["validarPrograma"].ToString() == "S")
            {
                TempData["mensajeSanitas"]=dm.mensajeSanistas(Session["EmpresaCodigo"].ToString());
            }

                return View();
        }

        [HttpPost]
        public JsonResult GuardarDentagrama(string reclamacion, IEnumerable<ConfiguracionDentagrama> dataDientes)
        {
            try
            {
                dm.GuardarDentagrama(reclamacion, dataDientes);
                return Json(true, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                return Json(false, JsonRequestBehavior.AllowGet);
            }

        }
        //ConsultaDentagrama
        [HttpPost]
        public JsonResult ConsultaDentagrama(string ano, string ramo, string secuencial)
        {
            var result = dm.ConsultaDentagrama(ano, ramo, secuencial);

            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetConfiguracionDentagrama(string cobertura)
        {
            var result = dm.GetConfiguracionDentagrama(cobertura);

            return Json(((Object)result) ?? 0, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult GuardarObjetoCotizacion(CotizarInstance obj)
        {
            try
            {
                DateTime date = DateTime.Now;
                var result = dm.GuardarObjetoCotizacion(obj, date);

                if (result == 1)
                {

                    Response.StatusCode = (int)System.Net.HttpStatusCode.OK;
                    return View("printCotizacion", obj);
                }

                return null;
            }
            catch (Exception e)
            {
                Response.StatusCode = (int)System.Net.HttpStatusCode.InternalServerError;
                return Json(e, JsonRequestBehavior.AllowGet);
            }
        }

        [AllowAnonymous]
        public ActionResult printCotizacion(string codigo)
        {
            var result = dm.ConsultaCotizacion(codigo);
            return View(result);
        }

    }
}