using ProgramasCronicos.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;
using System.Web.WebPages;

namespace ProgramasCronicos.Controllers
{
    [Authorize]
    [VerifyUser]
    public class ConfiguracionController : Controller
    {
        DataManager dm = new DataManager();

        //    string prestador = ((ClaimsIdentity)System.Web.HttpContext.Current.User.Identity).FindFirst(ClaimTypes.SerialNumber).Value.ToString();
        //string prestador = ;
        string usuario = System.Web.HttpContext.Current.User.Identity.Name;
        public JsonResult ListaUsuarios()
        {
            var data = dm.ListaUsuarios(Session["EmpresaCodigo"].ToString());

            return Json(data, JsonRequestBehavior.AllowGet);
        }
        // GET: Configuracion
        public ActionResult Index()
        {
            TempData["ltPrestadores"] = dm.GetPrestadores();
            return View();
        }
        public string ValidaPassword(string password)
        {
            Regex passwordRegExp = new Regex(@"(?![.\n])(?=.*[A-Z])(?=.*[a-z]).*$");
            //Regex passwordRegExp = new Regex(@"(?:(?=.*\d)|(?=.*\W+))(?![.\n])(?=.*[A-Z])(?=.*[a-z]).*$");

            if (!passwordRegExp.IsMatch(password))
            {

                return "La contraseña debe de tener mayúscula y minuscula";
            }
            else
            {
                if (password.Length < 8)
                    return "La contraseña debe de tener 8 caracters mínimo";
            }
            return "";
        }
        public JsonResult CambioContrasena(Credenciales Collection)
        {
            String mensaje;


            mensaje = dm.validaPassUsuario(usuario, Collection.passActual);
            if (mensaje.ToUpper() == "OK")
            {
                if (Collection.passNuevo != Collection.passRepetir)
                {
                    mensaje = "*La clave actual no coincide, favor verificar";
                    return Json(mensaje, JsonRequestBehavior.AllowGet);
                }

                if (Collection.passActual == Collection.passNuevo)
                {
                    mensaje = "*La clave anterior no puede ser igual a la actual";
                    return Json(mensaje, JsonRequestBehavior.AllowGet);
                }
                mensaje = ValidaPassword(Collection.passNuevo);
                if (mensaje != "" || !mensaje.IsEmpty())
                {
                    return Json(mensaje, JsonRequestBehavior.AllowGet);
                }

                mensaje = dm.cambiar_pass(Collection, usuario);

                if (mensaje.Contains("Correctamente"))
                {
                    mensaje = "OK";
                }
            }
            else { mensaje = "*Password Actual Invalido!"; }

            return Json(mensaje, JsonRequestBehavior.AllowGet);
        }


        public JsonResult OlvidoContrasena(Credenciales Collection)
        {
            String mensaje;


           
           
                if (Collection.passNuevo != Collection.passRepetir)
                {
                    mensaje = "*La clave actual no coincide, favor verificar";
                    return Json(mensaje, JsonRequestBehavior.AllowGet);
                }

               
                mensaje = ValidaPassword(Collection.passNuevo);
                if (mensaje != "" || !mensaje.IsEmpty())
                {
                    return Json(mensaje, JsonRequestBehavior.AllowGet);
                }

                mensaje = dm.olvido_pass(Collection);

                if (mensaje.Contains("Correctamente"))
                {
                    mensaje = "OK";
                }
            

            return Json(mensaje, JsonRequestBehavior.AllowGet);
        }


        [AccessDeniedAuthorizeAttribute("Administrador", "ConsultaReceta", "AutorizadorPalic", "AdministradorPalic", "Consultas")]
        public JsonResult UpdateUsuarioPrestador(string NuevoPrestador)
        {

            var data = dm.UpdateUsuarioPrestador(NuevoPrestador, "", usuario, Session["EmpresaCodigo"].ToString());
            if (data)
            {
                Session["EmpresaCodigo"] = NuevoPrestador;
                var r = dm.GetPrestadores().Where(x => x.Value == NuevoPrestador).First();
                Session["NombrePrestador"] = r.Text;
            }
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        // GET: Configuracion/Details/5

        [AccessDeniedAuthorizeAttribute("Administrador", "AdministradorPalic")]
        public ActionResult Usuarios()
        {
            return View();
        }

        [AccessDeniedAuthorizeAttribute("Administrador", "AdministradorPalic")]
        public ActionResult UsuarioNew()
        {
            Usuarios collection = new Models.Usuarios();
            collection.prestador = Session["EmpresaCodigo"].ToString();
            collection.sucursales = dm.ListaSucursales(Session["EmpresaCodigo"].ToString());
            collection.roles = dm.listado_de_objetos_roles(Session["EmpresaCodigo"].ToString());
            return View(collection);
        }



        [HttpPost]
        public ActionResult UsuarioNew(Usuarios collection)
        {
            try
            {
                collection.sucursales = dm.ListaSucursales(Session["EmpresaCodigo"].ToString());
                collection.roles = dm.listado_de_objetos_roles(Session["EmpresaCodigo"].ToString());
                collection.prestador = Session["EmpresaCodigo"].ToString();
                if (ModelState.IsValid)
                {
                    var mensaje = ValidaPassword(collection.contrasena);
                    if (mensaje != "" || !mensaje.IsEmpty())
                    {
                        TempData["ErrorMensaje"] = mensaje;
                        return View(collection);
                    }

                    var result = dm.agregaUsuario(collection);
                    if (result == "ok")
                    {
                        TempData["Mensaje"] = "Registo Creado Satisfactoriamente.";
                        return RedirectToAction("Usuarios");
                    }
                    else
                    {
                        TempData["ErrorMensaje"] = result;
                    }
                }

                //if (collection.codigo == "0")
                //    TempData["Mensaje"] = "Registo Creado Satisfactoriamente.";
                //else
                //    TempData["Mensaje"] = "Registo Actualizado Satisfactoriamente.";                
            }
            catch (Exception)
            {
                TempData["ErrorMensaje"] = "Error Insertando registro";//ex.Message;                
            }
            return View(collection);
        }

        [AccessDeniedAuthorizeAttribute("Administrador", "AdministradorPalic")]
        public ActionResult UsuarioEdit(int id)
        {
            try
            {
                var collection = dm.ListaUsuarios(Session["EmpresaCodigo"].ToString()).Where(m => m.codigo == id.ToString()).ToList()[0];
                collection.prestador = Session["EmpresaCodigo"].ToString();
                collection.sucursales = dm.ListaSucursales(Session["EmpresaCodigo"].ToString());
                collection.roles = dm.listado_de_objetos_roles(Session["EmpresaCodigo"].ToString());
                return View(collection);
            }
            catch
            {
                return RedirectToAction("Usuarios", "Configuracion");
            }

        }
        [HttpPost]
        [AccessDeniedAuthorizeAttribute("Administrador", "AdministradorPalic")]
        public ActionResult UsuarioEdit(Usuarios collection)
        {
            try
            {
                collection.sucursales = dm.ListaSucursales(Session["EmpresaCodigo"].ToString());
                collection.roles = dm.listado_de_objetos_roles(Session["EmpresaCodigo"].ToString());
                collection.prestador = Session["EmpresaCodigo"].ToString();
                if (ModelState.IsValid)
                {
                    var mensaje = "";
                    if (collection.contrasena != null)
                    {
                        mensaje = ValidaPassword(collection.contrasena);
                    }

                    if (mensaje.Trim() != "")
                    {
                        TempData["ErrorMensaje"] = mensaje;
                        return View(collection);
                    }
                    var result = dm.editUsuario(collection);
                    //collection.errCode = result;
                    if (result == "ok")
                    {
                        TempData["Mensaje"] = "Registo Creado Satisfactoriamente.";
                        collection.errMsg = "Registo Creado Satisfactoriamente.";
                        return RedirectToAction("Usuarios");
                    }
                    else
                    {
                        //collection.errMsg = result;
                        TempData["ErrorMensaje"] = result;
                        //  return RedirectToAction("Usuarios");
                    }
                }
            }
            catch (Exception ex)
            {
                // collection.errMsg = ex.Message;
                TempData["ErrorMensaje"] = "Error Insertando registro";//ex.Message;           
                throw ex;
            }
            return View(collection);
        }

        // GET: Configuracion/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Configuracion/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Configuracion/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Configuracion/Edit/5
        [HttpPost]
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

        // GET: Configuracion/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Configuracion/Delete/5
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
