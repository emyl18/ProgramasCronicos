using ProgramasCronicos.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ProgramasCronicos.Models.RegistroEncuentro;

namespace ProgramasCronicos.Controllers
{
    [Authorize]
    [VerifyUser]
    public class ProgramasController : Controller
    {
        DataManager dm = new DataManager();

        // GET: Programas
        public ActionResult Index()
        {
            return View();
        }

        [AccessDeniedAuthorizeAttribute("AsignarProgramas", "Administrador", "Autorizador", "AutorizadorPalic", "AdministradorPalic", "Enfermeria", "Medico", "Psicologo", "TabajadorSocial", "ConsejeroEspiritual")]
        public ActionResult ComprobacionDerecho(string plastico)
        {
            TempData["ltProgramasHijos"] = new List<SelectListItem>();
            if (plastico != null)
            {
                if (plastico.Length == 11)
                {
                    plastico = dm.BuscaPlastico(plastico);
                }
            }
            else
            {
                return RedirectToAction("index", "Home");
            }

            string cod_prod = Session["EmpresaCodigo"].ToString();
            string paliativo = Session["paliativo"].ToString();
            var r = dm.ComprobacionDerecho(plastico.ToString(), cod_prod, paliativo);
            var listaDiagnosticos = dm.ListaDiagnosticos(cod_prod);
            TempData["ltDiagnosticos"] = listaDiagnosticos;


            if (r.CdPerson != null)
            {
                r.Programas = dm.Programas(cod_prod, r.ramo, r.CdPerson);

                var diag = dm.SELECT_CLIENTE_CRONICO_DIAG(r.CdPerson);

                if (diag != null)
                {
                    r.Diagnosticos = diag;
                }
                if (Session["paliativo"].ToString() == "S" && r.Paliativo == "") //si el prestador es paliativo y el paciente no entonces arroga el error
                {
                    r = new Resultado();
                    r.CodigoRespuesta = "1";
                    r.DescripcionRespuesta = "El afiliado no esta marcado como paliativo";
                }
            }

            r.Pluripatologico = r.Pluripatologico == null ? "N" : r.Pluripatologico;
            if(r.Programas.Count>0)
            TempData["ltProgramasHijos"] = BuscarProgramasHijos(r.CdPerson,r.ramo,r.Programas[0].CodigoPrograma);


            return View(r);
        }

        [AccessDeniedAuthorizeAttribute("RegistroEncuentro", "Administrador", "AdministradorPalic", "Enfermeria", "Medico", "Psicologo", "TabajadorSocial", "ConsejeroEspiritual")]
        public ActionResult RegistroEncuentro(string plastico)
        {

            if (plastico != null)
            {
                if (plastico.Length >= 11)
                {
                    plastico = plastico.Replace("'", "").Trim();
                    plastico = dm.BuscaPlastico(plastico);
                }
            }
            else
            {
                return RedirectToAction("index", "Home");
            }

            plastico = plastico.Replace("'", "").Trim();
            string cod_prod = Session["EmpresaCodigo"].ToString();
            string paliativo = Session["paliativo"].ToString();
            string requiere_reclamacion = Session["req_reclamacion"].ToString();
            var r = dm.ComprobacionDerecho(plastico.ToString(), cod_prod, paliativo);
            var listaDiagnosticos = dm.ListaDiagnosticos(cod_prod);
            r.CodigoPre = cod_prod;
            r.Requiere_reclamacion = requiere_reclamacion;
            TempData["ltDiagnosticos"] = listaDiagnosticos;

            if (r.CdPerson != null)
            {
                r.Programas = dm.Programas(cod_prod, r.ramo, r.CdPerson);

                var diag = dm.SELECT_CLIENTE_CRONICO_DIAG(r.CdPerson);

                if (diag != null)
                {
                    r.Diagnosticos = diag;
                }
            }

            r.Pluripatologico = r.Pluripatologico == null ? "N" : r.Pluripatologico;

            return View(r);
        }

        //prefactura



        //fin prefactura

        [AccessDeniedAuthorizeAttribute("RegistroEncuentro", "Administrador", "AdministradorPalic", "SeguimientoTel", "Enfermeria", "Medico", "Psicologo", "TabajadorSocial", "ConsejeroEspiritual")]
        public ActionResult Telefonico(string plastico)
        {
            if (plastico != null)
            {
                if (plastico.Length >= 11)
                {
                    plastico = plastico.Replace("'", "").Trim();

                    plastico = dm.BuscaPlastico(plastico);
                }
            }
            else
            {
                return RedirectToAction("index", "Home");
            }

            string cod_prod = Session["EmpresaCodigo"].ToString();
            string paliativo = Session["paliativo"].ToString();
            string requiere_reclamacion = Session["req_reclamacion"].ToString();
            var r = dm.ComprobacionDerecho(plastico.ToString(), cod_prod, paliativo);
            var listaDiagnosticos = dm.ListaActividadFisica(cod_prod);
            var listaAlimentos = dm.ListaAlimentos(cod_prod);
            var listaSituacionesMedicas = dm.ListaSituaciones(cod_prod);
            var listaMedicamentos = dm.ListaMedicamentos(cod_prod);
            r.CodigoPre = cod_prod;
            r.Requiere_reclamacion = requiere_reclamacion;
            TempData["ltDiagnosticos"] = listaDiagnosticos;
            var listaDiagnosticosPaliativo = dm.ListaDiagnosticos(cod_prod);
            TempData["ltDiagnosticos2"] = listaDiagnosticosPaliativo;
            TempData["ltAlimentos"] = listaAlimentos;
            TempData["ltSituacionesMedicas"] = listaSituacionesMedicas;
            TempData["ltMedicamentos"] = listaMedicamentos;
            if (r.CdPerson != null)
            {
                r.Programas = dm.Programas(cod_prod, r.ramo, r.CdPerson);

                var diag = dm.SELECT_CLIENTE_CRONICO_DIAG(r.CdPerson);

                if (diag != null)
                {
                    r.Diagnosticos = diag;
                }
            }

            r.Pluripatologico = r.Pluripatologico == null ? "N" : r.Pluripatologico;

            return View(r);
        }


        [AccessDeniedAuthorizeAttribute("Administrador", "Autorizador", "AutorizadorPalic", "AdministradorPalic", "Enfermeria", "Medico", "Psicologo", "TabajadorSocial", "ConsejeroEspiritual")]
        public JsonResult BuscarPrestadorPadre(string plastico)
        {


            if (plastico != null)
            {
                if (plastico.Length == 11)
                {
                    plastico = dm.BuscaPlastico(plastico);
                }
            }
            var lista = new List<PrestadorPadre>();
            Session["Plastico"] = plastico;
            lista = dm.BuscarPrestadorPadre(plastico, Session["EmpresaCodigo"].ToString());
            if (lista.Count > 0)
            {
                TempData["ltPrestadoresPadres"] = lista;
                ViewBag.ltPrestadoresPadres = lista;

            }

            return Json(lista, JsonRequestBehavior.AllowGet);
        }

        public JsonResult BuscarProgramasHijos(string cdperson, string ramo, string programa)
        {
            TempData["ltProgramasHijos"] = new List<SelectListItem>();
            var lista = dm.ProgramasHijos(Session["EmpresaCodigo"].ToString(), ramo, cdperson, programa);
            return Json(lista, JsonRequestBehavior.AllowGet);
        }


        [AccessDeniedAuthorizeAttribute("Administrador", "Autorizador", "AutorizadorPalic", "AdministradorPalic", "Enfermeria", "Medico", "Psicologo", "TabajadorSocial", "ConsejeroEspiritual")]
        public ActionResult AutorizarProgramasPadre(string plastico, string prestador)
        {


            if (plastico != null)
            {
                if (plastico.Length == 11)
                {
                    plastico = dm.BuscaPlastico(plastico);
                }
                // aqui mostrar la lista de prestadores si existe

                string cod_prod = prestador;
                Session["EmpresaCodigoPadre"] = prestador;
                string paliativo = Session["paliativo"].ToString();
                var r = dm.ComprobacionDerechoPadre(plastico.ToString(), cod_prod, paliativo);

                if (r.CodigoRespuesta == "0")
                {
                    var listaDiagnosticos = dm.ListaDiagnosticos(cod_prod);
                    TempData["ltDiagnosticos"] = listaDiagnosticos;
                    var listaAspectoActividades = dm.listaAspectoActividades();
                    TempData["ltAspectoActividad"] = listaAspectoActividades;


                    if (r.ProgramasAsignados.Count > 0)
                        return View("AutorizarProgramas", r);
                    else
                    {
                        //return RedirectToAction("ComprobacionDerecho", "Programas", new { plastico = plastico });
                        return RedirectToAction("index", "Home", new { mensaje = "Afiliado no esta registrado a un programa." });
                    }
                }
                else
                {
                    return RedirectToAction("index", "Home", new { mensaje = r.DescripcionRespuesta });
                }
            }
            else
            {
                return RedirectToAction("index", "Home");
            }
        }


        [AccessDeniedAuthorizeAttribute("Administrador", "Autorizador", "AutorizadorPalic", "AdministradorPalic", "Enfermeria", "Medico", "Psicologo", "TabajadorSocial", "ConsejeroEspiritual")]
        public ActionResult AutorizarProgramas(string plastico)
        {


            if (plastico != null)
            {
                if (plastico.Length == 11)
                {
                    plastico = dm.BuscaPlastico(plastico);
                }
                // aqui mostrar la lista de prestadores si existe

                string cod_prod = Session["EmpresaCodigo"].ToString();
                Session["EmpresaCodigoPadre"] = null;
                string paliativo = Session["paliativo"].ToString();
                var r = dm.ComprobacionDerecho(plastico.ToString(), cod_prod, paliativo);

                if (r.CodigoRespuesta == "0")
                {
                    var listaDiagnosticos = dm.ListaDiagnosticos(cod_prod);
                    TempData["ltDiagnosticos"] = listaDiagnosticos;
                    var listaAspectoActividades = dm.listaAspectoActividades();
                    TempData["ltAspectoActividad"] = listaAspectoActividades;
                    r.cambia_precio = Session["cambia_precio"].ToString();
                    if (r.ProgramasAsignados.Count > 0)
                    {
                        if (r.Preexistencias.Count > 0)
                        {
                            var result = dm.VALIDA_PREEXISTENCIA(r.ProgramasAsignados[0].CodigoPrograma, r.CdPerson, r.ramo);
                            if (result.Length > 0)
                            {
                                return RedirectToAction("index", "Home", new { mensaje = result });
                            }
                        }
                        return View(r);
                    }

                    else
                    {
                        //return RedirectToAction("ComprobacionDerecho", "Programas", new { plastico = plastico });
                        return RedirectToAction("index", "Home", new { mensaje = "Afiliado no esta registrado a un programa." });
                    }
                }
                else
                {
                    return RedirectToAction("index", "Home", new { mensaje = r.DescripcionRespuesta });
                }
            }
            else
            {
                return RedirectToAction("index", "Home");
            }
        }

        [AccessDeniedAuthorizeAttribute("Administrador", "RegistroEncuentro", "AdministradorPalic","Medico")]
        public ActionResult RecetaProgramas(string plastico, string ID_Receta)
        {
                if (plastico != null)
            {
                if (plastico.Length == 11)
                {
                    plastico = dm.BuscaPlastico(plastico);
                }
                string cod_prod = Session["EmpresaCodigo"].ToString();
                string paliativo = Session["paliativo"].ToString();
                string rol = Session["ROL"].ToString();
                var r = dm.ComprobacionDerecho(plastico.ToString(), cod_prod, paliativo);
                r.Receta = new Receta();
             
                if (r.CodigoRespuesta == "0")
                {
                    var listaDiagnosticos = dm.ListaDiagnosticos(cod_prod);

                    TempData["ltDiagnosticos"] = listaDiagnosticos;

                    if (ID_Receta != null)
                    {
                        var listaEstatus = dm.ListaEstatus();
                        TempData["estatus"] = listaEstatus;
                        var listaReceta = dm.GetReceta(ID_Receta, plastico);
                        r.Medicamentos = listaReceta.Detalle;
                        r.IDReceta = Convert.ToInt32(ID_Receta);
                        r.Receta = listaReceta;
                    }
                    if (r.Medicamento != "S")
                    {
                        return RedirectToAction("index", "Home", new { mensaje = "Este prestador no puede dispensar receta por esta vía." });
                    }
                    if (dm.Validar_plan_PDSS(r.CdPerson) == false)
                    {
                        return RedirectToAction("index", "Home", new { mensaje = "Este afiliado no posee el beneficio de medicamentos por programa." });
                    }
                    //hacer validacion de recetas para paliativos: solo pueden dar recetas a paliativos que existieron en programas cronicos o pluris ( direrentes a 63 y 64)
                    if (paliativo == "S")
                    {
                        if (dm.Validar_programasNoPaliativos(r.CdPerson) == false)
                        {
                            //comentado para que se pueda hacer las recetas 
                            //return RedirectToAction("index", "Home", new { mensaje = "Este afiliado no posee el beneficio de receta de medicamentos." });
                        }
                    }
                    //hacer validacion del reistro de encuentro si el indicador es igual a S
                    if(Session["req_reg_enc"].ToString() == "S")
                    { string meses="";
                        if (dm.Validar_reg_enc(r.CdPerson,ref meses) == false && rol!="AdministradorPalic" )
                        {
                             return RedirectToAction("index", "Home", new { mensaje = $"El afiliado no tiene consulta en los últimos {meses} meses para poder crearle una receta." });
                        }
                        //if (rol == "AdministradorPalic" && ID_Receta == null)
                        //{
                        //    return RedirectToAction("index", "Home", new { mensaje = "Administrador MAPRE no puede crear recetas solo editarlas." });
                        //}

                    }

                    if (r.ProgramasAsignados.Count > 0)
                        return View(r);
                    else
                    {
                        //return RedirectToAction("ComprobacionDerecho", "Programas", new { plastico = plastico });
                        return RedirectToAction("index", "Home", new { mensaje = "Afiliado no esta registrado a un programa." });
                    }

                }
                else
                {
                    return RedirectToAction("index", "Home", new { mensaje = r.DescripcionRespuesta });
                }
            }
            else
            {
                return RedirectToAction("index", "Home");
            }
        }

        [AccessDeniedAuthorizeAttribute("Administrador", "RegistroEncuentro", "AdministradorPalic","Medico")]
        public ActionResult EditRecetaProgramas(string plastico, string ID_Receta)
        {

            if (plastico != null)
            {
                if (plastico.Length == 11)
                {
                    plastico = dm.BuscaPlastico(plastico);
                }


                string cod_prod = Session["EmpresaCodigo"].ToString();
                string paliativo = Session["paliativo"].ToString();
                var r = dm.ComprobacionDerecho(plastico.ToString(), cod_prod, paliativo);
                //r.NumeroPlastico = plastico;
                if (r.CodigoRespuesta == "0")
                {
                    var listaDiagnosticos = dm.ListaDiagnosticos(cod_prod);
                    TempData["ltDiagnosticos"] = listaDiagnosticos;
                    if (ID_Receta != null)
                    {
                        var listaReceta = dm.GetReceta(ID_Receta, plastico);
                        r.Medicamentos = listaReceta.Detalle;
                        r.IDReceta = Convert.ToInt32(ID_Receta);
                    }
                    if (r.Medicamento != "S")
                    {
                        return RedirectToAction("index", "Home", new { mensaje = "Este prestador no puede dispensar receta por esta vía." });
                    }
                    if (dm.Validar_plan_PDSS(r.CdPerson) == false)
                    {
                        return RedirectToAction("index", "Home", new { mensaje = "Este afiliado no posee el beneficio de medicamentos por programa." });
                    }
                    if (r.ProgramasAsignados.Count > 0)
                        return View(r);
                    else
                    {
                        //return RedirectToAction("ComprobacionDerecho", "Programas", new { plastico = plastico });
                        return RedirectToAction("index", "Home", new { mensaje = "Afiliado no esta registrado a un programa." });
                    }


                }
                else
                {
                    return RedirectToAction("index", "Home", new { mensaje = r.DescripcionRespuesta });
                }
            }
            else
            {
                return RedirectToAction("index", "Home");
            }
        }

        [AccessDeniedAuthorizeAttribute("AsignarProgramas", "Administrador", "AutorizadorPalic", "AdministradorPalic", "Enfermeria", "Medico", "Psicologo", "TabajadorSocial", "ConsejeroEspiritual")]
        public JsonResult insertDiagnosticos(string diag, string cdperson)
        {
            List<Diagnostico> Ldiag = new List<Diagnostico>();

            foreach (var d in diag.Split(new char[] { ';' }))
            {
                Ldiag.Add(new Models.Diagnostico() { codigo = d });
            }

            var r = dm.INGRESAR_DIAGNOSTICO(Ldiag, cdperson);
            return Json(r, JsonRequestBehavior.AllowGet);
        }

        [AccessDeniedAuthorizeAttribute("AsignarProgramas", "Administrador", "AutorizadorPalic", "AdministradorPalic", "Enfermeria", "Medico", "Psicologo", "TabajadorSocial", "ConsejeroEspiritual")]
        public JsonResult anularDiagnostico(string diag, string cdperson, string comentario)
        {
            var r = dm.ANULAR_DIAGNOSTICO(diag, cdperson, comentario);
            return Json(r, JsonRequestBehavior.AllowGet);
        }

        [AccessDeniedAuthorizeAttribute("AsignarProgramas", "Administrador", "AutorizadorPalic", "AdministradorPalic", "Enfermeria", "Medico", "Psicologo", "TabajadorSocial", "ConsejeroEspiritual")]
        public JsonResult afiliadoDiagnostico(string cdperson)
        {
            var r = dm.SELECT_CLIENTE_CRONICO_DIAG(cdperson);
            return Json(r, JsonRequestBehavior.AllowGet);
        }

        public JsonResult AsignarProgramas(string plastico, string programa)
        {
            string cod_prod = Session["EmpresaCodigo"].ToString();
            var r = dm.IngresaPrograma(plastico, cod_prod, programa);

            return Json(r, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ListaCobertura(string ramo, string programa, string cdperson, string paliativo)
        {
            var r = new List<Coberturas>();
            string cod_prod = Session["EmpresaCodigo"].ToString();
            if (Session["EmpresaCodigoPadre"] != null)
            {
                //llamar las coberturas para empresas relacionadas
                r = dm.LISTA_COBERTURASPADRE(Session["EmpresaCodigoPadre"].ToString(), Session["Plastico"].ToString(), Session["EmpresaCodigo"].ToString());
            }
            else
            {
                r = dm.LISTA_COBERTURAS(cod_prod, ramo, programa,cdperson);
                if (paliativo != "")
                {
                    var listapaliactivo = dm.LISTA_COBERTURASAdicionales(cod_prod, ramo, programa, cdperson);

                    foreach (Coberturas lista in listapaliactivo)
                    {
                        var existe = false;
                        foreach (Coberturas c in r)
                        {
                            if (lista.codigo == c.codigo)
                            {
                                existe = true;
                                break;
                            }
                        }
                        if (existe == false)
                        {
                            r.Add(lista);
                        }
                    }


                }
            }


            return Json(r, JsonRequestBehavior.AllowGet);

        }

        public JsonResult ListaMedicamento(string cdperson)
        {
            string cod_prod = Session["EmpresaCodigo"].ToString();
            var r = dm.LISTA_MEDICAMENTOS(cod_prod, cdperson);

            return Json(r, JsonRequestBehavior.AllowGet);

        }

        public JsonResult ListaFarmacia()
        {
            string cod_prod = Session["EmpresaCodigo"].ToString();
            var r = dm.LISTA_FARMACIAS(cod_prod);

            return Json(r, JsonRequestBehavior.AllowGet);

        }

        public JsonResult VALIDA_REQ_RECLAMACION_SEG_TEL(string cdperson, string cobertura, string periodo)
        {
            var r = 1;
            cobertura = "9093279";
            if (cobertura != "0")
            {
                r = dm.validaRequiereReclamacionSegTel(cdperson, cobertura, periodo, Session["EmpresaCodigo"].ToString());
            }

            var errCode = "00";
            var errMsg = "";
            if (r == 0)
            {
                errCode = "1";
                errMsg = "Esta especialidad requiere una autorización";

            }
            return Json(new { errCode = errCode, errMsg = errMsg }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult VALIDA_REQ_RECLAMACION(string cdperson, string cobertura, string periodo)
        {
            var r = 1;
            if (cobertura != "0")
            {
                r = dm.validaRequiereReclamacion(cdperson, cobertura, periodo, Session["EmpresaCodigo"].ToString());
            }

            var errCode = "00";
            var errMsg = "";
            if (r == 0)
            {
                errCode = "1";
                errMsg = "Esta especialidad requiere una autorización";

            }
            return Json(new { errCode = errCode, errMsg = errMsg }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult VALIDA_AFILIADO_DIAGNOSTICO(string plastico, string diagnostico)
        {
            var r = dm.validaDiagnosticoPlastico(plastico, diagnostico);
            return Json(new { errCode = r.errCode, errMsg = r.errMsg }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult VALIDA_AFILIADO_COBERTURA(string plastico, string programa, string cobertura, int ind_capitado, string es_adicional)
        {

            string prestador = Session["EmpresaCodigo"].ToString();
            string descripcion = "";
            string esCapitado = "N";
            if (ind_capitado > 0)
            {
                esCapitado = "S";
            }
            //if(Session["EmpresaCodigoPadre"]!=null)
            //{
            //    prestador = Session["EmpresaCodigoPadre"].ToString();
            //}

            var ind_telemedicina = "N";
            if (Session["Telemedicina"].ToString() == "S")
            {
                if (dm.ValidarCobertura(cobertura) == "CONSULTAS")
                {
                    ind_telemedicina = "S";
                }
            }



            decimal tarifa = 0;
            var r = 0;
            if (Session["EmpresaCodigoPadre"] != null)
            {
                //  prestador = Session["EmpresaCodigoPadre"].ToString();
                esCapitado = "N";
                r = dm.VALIDA_AFILIADO_COBERTURA(Session["EmpresaCodigoPadre"].ToString(), plastico, programa, cobertura, out descripcion, out tarifa, esCapitado, es_adicional, prestador);
            }
            else
            {
                r = dm.VALIDA_AFILIADO_COBERTURA(prestador, plastico, programa, cobertura, out descripcion, out tarifa, esCapitado, es_adicional, "");

            }

            if (cobertura == "9093279")
            {
                var valseg = dm.ValidaSeguimientoTel(Convert.ToInt32(plastico));
                if (valseg != null)
                {
                    r = 11;
                    descripcion = valseg;
                }
            }


            return Json(new { errCode = r, errMsg = descripcion, tarifa = tarifa, ind_telemedicina = ind_telemedicina }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult VALIDA_AFILIADO_MEDICAMENTO(string plastico, string programa, string cobertura)
        {
            string prestador = Session["EmpresaCodigo"].ToString();
            //var c = dm.ComprobacionDerecho(plastico.ToString(), prestador);
            var r = dm.VALIDA_RTS_RECETA(cobertura, plastico.ToString());
            return Json(new { errCode = 0, errMsg = r }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult CREAR_RECLAMACION_PROG(string Plastico, string Programa, string ListaCoberturas, string ListaFrecuencias, string ListaTelemedicinas, string Diagnostico, string DiagnosticoPrincipal, string Telefono, int ind_pluri, int ind_capitado, string tema, string aspecto, string coberturaEducativa, string ListaPrecios)
        {
            string prestador = Session["EmpresaCodigo"].ToString();
            string reclamo = "";
            string respuesta = "";
            string esPluri = "N";
            string esCapitado = "N";

            var coberturas = ListaCoberturas.Split(';');
            var frecuencias = ListaFrecuencias.Split(';');

            var precios= ListaPrecios.Split(';');

            var CoberturaFrecuenciasList = new List<CoberturaFrecuencia>();

            for (int i = 0; i < coberturas.Length; i++)
            {
                CoberturaFrecuenciasList.Add(new CoberturaFrecuencia
                {
                    cobertura = coberturas[i].ToString(),
                    frecuencia = frecuencias[i].ToString(),
                    precio= precios[i].ToString()

                });
            }

            var descendente = CoberturaFrecuenciasList.OrderByDescending(o => o.cobertura).ToList();

            var acendente = CoberturaFrecuenciasList.OrderBy(o => o.cobertura).ToList();

            var nuavalistCobertura = "";
            var nuavalistFrecuencia = "";
            var nuavalistPrecio = "";

            foreach (CoberturaFrecuencia co in acendente)
            {
                if (nuavalistCobertura == "")
                {
                    nuavalistCobertura += co.cobertura;
                    nuavalistFrecuencia += co.frecuencia;
                    nuavalistPrecio +=co.precio;
                }
                else
                {
                    nuavalistCobertura += ';' + co.cobertura;
                    nuavalistFrecuencia += ';' + co.frecuencia;
                    nuavalistPrecio += ';' + co.precio;
                }

            }

            var telemedi = ListaTelemedicinas.Split(';');
            var Telemedicinaslist = new List<Telemedicinas>();
            for (int i = 0; i <= coberturas.Length - 1; i++)
            {
                Telemedicinaslist.Add(new Telemedicinas
                {
                    cobertura = coberturas[i].ToString(),
                    telemedicina = telemedi[i].ToString()

                });
            }


            if (ind_pluri > 0)
            {
                esPluri = "S";

            }
            if (ind_capitado > 0)
            {
                esCapitado = "S";
            }
            List<Diagnostico> d = new List<Diagnostico>();

            if (Diagnostico != null)
            {
                foreach (var s in Diagnostico.Split(new char[] { ';' }))
                {
                    d.Add(new Models.Diagnostico() { codigo = s, principal = s == DiagnosticoPrincipal ? DiagnosticoPrincipal : "" });
                }

                Diagnostico = "";
                foreach (var diag in d.OrderByDescending(x => x.principal))
                {
                    if (Diagnostico == "")
                        Diagnostico = diag.codigo;
                    else
                        Diagnostico += ";" + diag.codigo;
                }
            }

            if (Telefono != null)
            {
                Telefono = Telefono.Replace("-", "").Replace("(", "").Replace(")", "").Replace("(", "").Replace(" ", "");
            }
            else
                Telefono = "0";
            var r = 0;
            if (Session["EmpresaCodigoPadre"] != null)
            {
                r = dm.CREAR_RECLAMACIONPrograma(Plastico, prestador, Programa, "WEB", nuavalistCobertura, nuavalistFrecuencia, System.Web.HttpContext.Current.User.Identity.Name, Diagnostico, DiagnosticoPrincipal, Telefono, out reclamo, out respuesta, esPluri, esCapitado, Telemedicinaslist, tema, aspecto, coberturaEducativa, Session["EmpresaCodigoPadre"].ToString(),nuavalistPrecio);

            }
            else
            {
                r = dm.CREAR_RECLAMACIONPrograma(Plastico, prestador, Programa, "WEB", nuavalistCobertura, nuavalistFrecuencia, System.Web.HttpContext.Current.User.Identity.Name, Diagnostico, DiagnosticoPrincipal, Telefono, out reclamo, out respuesta, esPluri, esCapitado, Telemedicinaslist, tema, aspecto, coberturaEducativa, "", nuavalistPrecio);

            }
            return Json(new { errCode = r, errMsg = respuesta, codigo_autorizacion = reclamo }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GuardarRegistroEncuentro(RegistroEncuentro formulario)
        {
            //formulario.periodo = formulario.periodo + DateTime.Now.Year.ToString();
            formulario.usuario = System.Web.HttpContext.Current.User.Identity.Name;
            formulario.prestador = Convert.ToInt32(Session["EmpresaCodigo"].ToString());
            dm.GuardarRegistroEncuentro(formulario);
            return null;
        }
        public JsonResult GuardarSeguimientoTelefonico(SeguimientoTelefonico formulario)
        {

            //formulario.periodo = formulario.periodo + DateTime.Now.Year.ToString();
            formulario.usuario = System.Web.HttpContext.Current.User.Identity.Name;
            formulario.prestador = Convert.ToInt32(Session["EmpresaCodigo"].ToString());
            dm.GuardarSeguimientoTelefonico(formulario);
            return null;
        }

        public JsonResult GuardarRegistroPluripatologico(Pluripatologico formulario)
        {
            //formulario.periodo = formulario.periodo + DateTime.Now.Year.ToString();
            formulario.prestador = Convert.ToInt32(Session["EmpresaCodigo"].ToString());

            // formulario.fecha_servicio = Convert.ToDateTime(formulario.periodo).ToShortDateString();
            formulario.usuario = System.Web.HttpContext.Current.User.Identity.Name;
            dm.GuardarRegistroPluripatologico(formulario);
            return null;
        }
        public JsonResult Datos_diag_alert(string plastico, string diagnostico)
        {

            var result = dm.ConsultaDatosDiagAlert(diagnostico, plastico, Session["EmpresaCodigo"].ToString(), System.Web.HttpContext.Current.User.Identity.Name);

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ConsultaRegistroEncuentro(string idRegistro)
        {
            var result = dm.ConsultaRegistroEncuentro(int.Parse(idRegistro));

            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ConsultaSeguimentoTelefonico(string idRegistro)
        {
            var result = dm.ConsultaSegumientoTelefonico(int.Parse(idRegistro));
            ViewBag.Medicamento = result.Medicamento;
            //foreach(SelectListItem i in ( List<SelectListItem>) TempData["ltMedicamentos"])
            //{
            //    if(result.Medicamento==i.Text)
            //    {
            //        i.Selected = true;
            //    }
            //    else
            //    {
            //        i.Selected = false;
            //    }
            //}
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult CONSULTA_REG_ENCUENTRO_ULT(string cedula)
        {
            var result = dm.CONSULTA_REG_ENCUENTRO_ULT(cedula);

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult CONSULTA_SEG_Telefonico_ULT(string cedula)
        {
            var result = dm.CONSULTA_SEG_TEL_ULT(cedula);

            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public JsonResult ConsultaPluripatologico(string idRegistro)
        {
            var result = dm.ConsultaPluripatologico(int.Parse(idRegistro));

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ConsultaDiagnosticoAlert(string codDiagnostico)
        {
            var result = dm.ValidaDiagnosticoAlert(codDiagnostico);

            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public JsonResult CONSULTA_PLURI_AFI_MES(string idAfiliado, string mes)
        {
            var result = dm.CONSULTA_PLURI_AFI_MES(int.Parse(idAfiliado), mes, Session["EmpresaCodigo"].ToString());

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ValidaSeguimientoTelefonico(string idAfiliado)
        {
            var result = dm.ValidaSeguimientoTel(int.Parse(idAfiliado));

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ConsultaPluripatologicoUlt(string cedula)
        {
            var result = dm.CONSULTA_PLURIPATOLOGICO_ULT(cedula);

            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult DetallesMedicamento(string categoria)
        {
            var result = dm.detalles_Medicamentos(categoria);
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public JsonResult CargarMesesLineaDeTiempo(string plastico, string anio)
        {
            System.Threading.Thread.Sleep(500);
            var meses = dm.ConsultaLineaDeTiempo(plastico, anio, Session["EmpresaCodigo"].ToString());
            return Json(meses, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CargarMesesLineaDeTiempoPendiente(string plastico, string anio, string mes)
        {
            //  System.Threading.Thread.Sleep(500);
            var meses = dm.ConsultaLineaDeTiempoPendiente(plastico, anio, mes, Session["EmpresaCodigo"].ToString());
            return Json(meses, JsonRequestBehavior.AllowGet);
        }

        public JsonResult CargarMesesLineaDeTiempoSegTel(string plastico, string anio)
        {
            System.Threading.Thread.Sleep(500);
            var meses = dm.ConsultaLineaDeTiempoSegTel(plastico, anio, Session["EmpresaCodigo"].ToString());
            return Json(meses, JsonRequestBehavior.AllowGet);
        }
        public JsonResult CargarMesesLineaDeTiempoPendienteSegTel(string plastico, string anio, string mes)
        {
            //  System.Threading.Thread.Sleep(500);
            var meses = dm.ConsultaLineaDeTiempoPendienteSegTel(plastico, anio, mes, Session["EmpresaCodigo"].ToString());
            return Json(meses, JsonRequestBehavior.AllowGet);
        }



        [HttpPost]
        public ActionResult GuardarReceta(Receta obj)
        {
            try
            {

                foreach (RecetaDetalle d in obj.Detalle)
                {
                    if (d.Dosis == 0)
                    {
                        throw new Exception("La dosis del articulo " + d.MedicamentoNombre + " debe ser mayor a 0");
                    }
                    if (d.Dia == 0)
                    {
                        throw new Exception("El dia del  " + d.MedicamentoNombre + " debe ser mayor a 0");
                    }
                    if (d.Frecuencia == "")
                    {
                        throw new Exception("La frecuancia del articulo " + d.MedicamentoNombre + " debe ser seleccionada");
                    }

                    if (d.UsoContinuo == "")
                    {
                        throw new Exception("El uso continuo del articulo " + d.MedicamentoNombre + " debe ser seleccionado");
                    }

                }
                var result = 0;
                if (obj.ID == 0)
                {  //inserta
                    obj.REMITENTE = Session["EmpresaCodigo"].ToString();
                    result = dm.GuardarReceta(obj, System.Web.HttpContext.Current.User.Identity.Name);
                }
                else
                {
                    obj.REMITENTE = Session["EmpresaCodigo"].ToString();
                    result = dm.ActualizarReceta(obj, System.Web.HttpContext.Current.User.Identity.Name);
                }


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
                return Json(e.Message, JsonRequestBehavior.AllowGet);
            }
        }


        public ActionResult printReceta(string ID)
        {


            // string[] v = ID.Split(new char[] { '-' });

            //       var data = dm.ListaRemitentes(Session["EmpresaCodigo"].ToString());


            var receta = dm.GetReceta2(ID);
            //var l = new List<Receta>
            //{
            //    receta
            //};
            return View(receta);
        }


        [AccessDeniedAuthorizeAttribute("AdministradorPalic")]
        public JsonResult LiberarRegistroEncuentro(string num_autorizacion)
        {
            var r = dm.LiberarRegistro(num_autorizacion, Session["EmpresaCodigo"].ToString());
            return Json(r, JsonRequestBehavior.AllowGet);
        }

    }
}