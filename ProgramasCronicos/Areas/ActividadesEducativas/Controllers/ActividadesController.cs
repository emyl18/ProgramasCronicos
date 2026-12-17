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
    public class ActividadesController : Controller
    {
       string usuario= System.Web.HttpContext.Current.User.Identity.Name;
        // GET: Actividades
        //int prestador = Session["PrestadorID"] as Int32;
        [AccessDeniedAuthorizeAttribute("Administrador", "AutorizadorPalic", "Autorizador", "AdministradorPalic")]
        public ActionResult Index()
        {
            int prestador = Convert.ToInt32(Session["EmpresaCodigo"]);
            var data = new DataManagerActividadesEducativas().SELECT_ACTIVIDADES_EDUCATIVAS(0, prestador);
            return View(data);
        }

        public JsonResult LoadData()
        {
            try
            {
                int prestador = Convert.ToInt32(Session["EmpresaCodigo"]);
                //Creating instance of DatabaseContext class  
                // using (DatabaseContext _context = new DatabaseContext()){
                var data = new DataManagerActividadesEducativas().SELECT_ACTIVIDADES_EDUCATIVAS(0, prestador);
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



        // GET: Actividades/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Actividades/Create
        [AccessDeniedAuthorizeAttribute("Administrador", "AutorizadorPalic", "Autorizador", "AdministradorPalic")]
        public ActionResult Create()
        {
            Actividades a = new Models.Actividades();
            DataTable dt = new DataManagerActividadesEducativas().SELECT_PRESTADORES2();


            foreach (DataRow r in dt.Rows)
            {
                a.Prestadores.Add(new SelectListItem() { Text = r["NOM_COM"].ToString(), Value = r["CODIGO"].ToString() });
            }

            DataTable dt2 = new DataManagerActividadesEducativas().SELECT_PROGRAMAS_PREVENTIVOS2();
            foreach (DataRow r in dt2.Rows)
            {
                a.Programas.Add(new SelectListItem() { Text = r["NOMBRE"].ToString(), Value = r["PROGRAMA"].ToString() });
            }

            DataTable dtc = new DataManagerActividadesEducativas().PROGRAMAS_PREVENTIVOS_CHARLAS(0);
            a.Charlas.Add(new SelectListItem() { Text = "Seleccione...", Value = "" });

            a.hora = new List<SelectListItem>();
            a.horario = new List<SelectListItem>();
            a.minutos = new List<SelectListItem>();
            a.modalidad = new List<SelectListItem>();

            foreach (DataRow r in dtc.Rows)
            {
                a.Charlas.Add(new SelectListItem() { Text = r["DESCRIPCION"].ToString(), Value = r["ID"].ToString() });
            }
            for (int i = 1; i <= 12; i++) //agrgando las horas
            {
                a.hora.Add(new SelectListItem() { Text = i.ToString(), Value = i.ToString() });
            }

            for (int i = 0; i <= 59; i++) //agrgando los minutos
            {
                if (i < 10)
                {
                    a.minutos.Add(new SelectListItem() { Text = "0" + i.ToString(), Value = "0" + i.ToString() });
                }
                else
                {
                    a.minutos.Add(new SelectListItem() { Text = i.ToString(), Value = i.ToString() });
                }

            }
            a.horario.Add(new SelectListItem() { Text = "AM", Value = "AM" });
            a.horario.Add(new SelectListItem() { Text = "PM", Value = "PM" });

            a.modalidad.Add(new SelectListItem() { Text = "Presencial", Value = "Presencial" });
            a.modalidad.Add(new SelectListItem() { Text = "Virtual", Value = "Virtual" });

            return View(a);
        }





        // POST: Actividades/Create
        [HttpPost]
        [AccessDeniedAuthorizeAttribute("Administrador", "AutorizadorPalic", "Autorizador", "AdministradorPalic")]
        public ActionResult Create(Actividades collection)
        {
            try
            {
                if (collection.CharlaId != 0 && collection.Tema != null && collection.facilitador != null)
                {
                    // TODO: Add insert logic here
                    collection.Estatus = "Aperturada";
                    int prestador = Convert.ToInt32(Session["EmpresaCodigo"]);
                    collection.PrestadorId = prestador;
                    int id = new DataManagerActividadesEducativas().INSERT_ACTIVIDADES_EDUCATIVAS(collection, Convert.ToInt32(Session["UserId"]),usuario);

                    if (collection.Id == 0)
                        TempData["Mensaje"] = "Registo Creado Satisfactoriamente.";
                    else
                        TempData["Mensaje"] = "Registo Actualizado Satisfactoriamente.";

                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["ErrorMensaje"] = "Todos los campos son requeridos";
                    Actividades a = new Models.Actividades();
                    DataTable dt = new DataManagerActividadesEducativas().SELECT_PRESTADORES2();


                    foreach (DataRow r in dt.Rows)
                    {
                        a.Prestadores.Add(new SelectListItem() { Text = r["NOM_COM"].ToString(), Value = r["CODIGO"].ToString() });
                    }

                    DataTable dt2 = new DataManagerActividadesEducativas().SELECT_PROGRAMAS_PREVENTIVOS2();
                    foreach (DataRow r in dt2.Rows)
                    {
                        a.Programas.Add(new SelectListItem() { Text = r["NOMBRE"].ToString(), Value = r["PROGRAMA"].ToString() });
                    }

                    DataTable dtc2 = new DataManagerActividadesEducativas().PROGRAMAS_PREVENTIVOS_CHARLAS(0);
                    a.Charlas.Add(new SelectListItem() { Text = "Seleccione...", Value = "" });

                    a.hora = new List<SelectListItem>();
                    a.horario = new List<SelectListItem>();
                    a.minutos = new List<SelectListItem>();
                    a.modalidad = new List<SelectListItem>();

                    foreach (DataRow r in dtc2.Rows)
                    {
                        a.Charlas.Add(new SelectListItem() { Text = r["DESCRIPCION"].ToString(), Value = r["ID"].ToString() });
                    }
                    for (int i = 1; i <= 12; i++) //agrgando las horas
                    {
                        a.hora.Add(new SelectListItem() { Text = i.ToString(), Value = i.ToString() });
                    }

                    for (int i = 0; i <= 59; i++) //agrgando los minutos
                    {
                        if (i < 10)
                        {
                            a.minutos.Add(new SelectListItem() { Text = "0" + i.ToString(), Value = "0" + i.ToString() });
                        }
                        else
                        {
                            a.minutos.Add(new SelectListItem() { Text = i.ToString(), Value = i.ToString() });
                        }

                    }
                    a.horario.Add(new SelectListItem() { Text = "AM", Value = "AM" });
                    a.horario.Add(new SelectListItem() { Text = "PM", Value = "PM" });

                    a.modalidad.Add(new SelectListItem() { Text = "Presencial", Value = "Presencial" });
                    a.modalidad.Add(new SelectListItem() { Text = "Virtual", Value = "Virtual" });

                    return View(a);
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Existe"))
                {
                    var mensaje = ex.Message.Split('|');
                    TempData["ErrorMensaje"] = mensaje[1];
                    Actividades a = new Models.Actividades();
                    DataTable dt = new DataManagerActividadesEducativas().SELECT_PRESTADORES2();


                    foreach (DataRow r in dt.Rows)
                    {
                        a.Prestadores.Add(new SelectListItem() { Text = r["NOM_COM"].ToString(), Value = r["CODIGO"].ToString() });
                    }

                    DataTable dt2 = new DataManagerActividadesEducativas().SELECT_PROGRAMAS_PREVENTIVOS2();
                    foreach (DataRow r in dt2.Rows)
                    {
                        a.Programas.Add(new SelectListItem() { Text = r["NOMBRE"].ToString(), Value = r["PROGRAMA"].ToString() });
                    }

                    DataTable dtc2 = new DataManagerActividadesEducativas().PROGRAMAS_PREVENTIVOS_CHARLAS(0);
                    a.Charlas.Add(new SelectListItem() { Text = "Seleccione...", Value = "" });

                    a.hora = new List<SelectListItem>();
                    a.horario = new List<SelectListItem>();
                    a.minutos = new List<SelectListItem>();
                    a.modalidad = new List<SelectListItem>();

                    foreach (DataRow r in dtc2.Rows)
                    {
                        a.Charlas.Add(new SelectListItem() { Text = r["DESCRIPCION"].ToString(), Value = r["ID"].ToString() });
                    }
                    for (int i = 1; i <= 12; i++) //agrgando las horas
                    {
                        a.hora.Add(new SelectListItem() { Text = i.ToString(), Value = i.ToString() });
                    }

                    for (int i = 0; i <= 59; i++) //agrgando los minutos
                    {
                        if (i < 10)
                        {
                            a.minutos.Add(new SelectListItem() { Text = "0" + i.ToString(), Value = "0" + i.ToString() });
                        }
                        else
                        {
                            a.minutos.Add(new SelectListItem() { Text = i.ToString(), Value = i.ToString() });
                        }

                    }
                    a.horario.Add(new SelectListItem() { Text = "AM", Value = "AM" });
                    a.horario.Add(new SelectListItem() { Text = "PM", Value = "PM" });

                    a.modalidad.Add(new SelectListItem() { Text = "Presencial", Value = "Presencial" });
                    a.modalidad.Add(new SelectListItem() { Text = "Virtual", Value = "Virtual" });

                    return View(a);
                }
                else
                {
                    TempData["ErrorMensaje"] = "Error Insertando registro";
                }

            }

            DataTable dtc = new DataManagerActividadesEducativas().PROGRAMAS_PREVENTIVOS_CHARLAS(0);

            foreach (DataRow r in dtc.Rows)
            {
                collection.Charlas.Add(new SelectListItem() { Text = r["DESCRIPCION"].ToString(), Value = r["ID"].ToString() });
            }

            return View(collection);
        }

        // GET: Actividades/Edit/5
        [AccessDeniedAuthorizeAttribute("Administrador", "AutorizadorPalic", "Autorizador", "AdministradorPalic")]
        public ActionResult Edit(int id)
        {
            int prestador = Convert.ToInt32(Session["EmpresaCodigo"]);
            Actividades a = new DataManagerActividadesEducativas().SELECT_ACTIVIDADES_EDUCATIVAS(id, prestador)[0];

            DataTable dt = new DataManagerActividadesEducativas().SELECT_PRESTADORES2();

            foreach (DataRow r in dt.Rows)
            {
                a.Prestadores.Add(new SelectListItem() { Text = r["NOM_COM"].ToString(), Value = r["CODIGO"].ToString() });
            }

            DataTable dt2 = new DataManagerActividadesEducativas().SELECT_PROGRAMAS_PREVENTIVOS2();

            foreach (DataRow r in dt2.Rows)
            {
                a.Programas.Add(new SelectListItem() { Text = r["NOMBRE"].ToString(), Value = r["PROGRAMA"].ToString() });
            }

            DataTable dtc = new DataManagerActividadesEducativas().PROGRAMAS_PREVENTIVOS_CHARLAS(a.ProgramaId);

            foreach (DataRow r in dtc.Rows)
            {
                a.Charlas.Add(new SelectListItem() { Text = r["DESCRIPCION"].ToString(), Value = r["ID"].ToString() });
            }

            a.hora = new List<SelectListItem>();
            a.horario = new List<SelectListItem>();
            a.minutos = new List<SelectListItem>();
            a.modalidad = new List<SelectListItem>();

            for (int i = 1; i <= 12; i++) //agrgando las horas
            {
                a.hora.Add(new SelectListItem() { Text = i.ToString(), Value = i.ToString() });
            }

            for (int i = 0; i <= 59; i++) //agrgando los minutos
            {
                if (i < 10)
                {
                    a.minutos.Add(new SelectListItem() { Text = "0" + i.ToString(), Value = "0" + i.ToString() });
                }
                else
                {
                    a.minutos.Add(new SelectListItem() { Text = i.ToString(), Value = i.ToString() });
                }

            }
            a.horario.Add(new SelectListItem() { Text = "AM", Value = "AM" });
            a.horario.Add(new SelectListItem() { Text = "PM", Value = "PM" });

            a.modalidad.Add(new SelectListItem() { Text = "Presencial", Value = "Presencial" });
            a.modalidad.Add(new SelectListItem() { Text = "Virtual", Value = "Virtual" });
            return View(a);
        }

        // POST: Actividades/Edit/5
        [HttpPost]
        [AccessDeniedAuthorizeAttribute("Administrador", "AutorizadorPalic", "Autorizador", "AdministradorPalic")]
        public ActionResult Edit(int id, Actividades collection)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int prestador = Convert.ToInt32(Session["EmpresaCodigo"]);
                    collection.PrestadorId = prestador;
                    // TODO: Add update logic here

                    new DataManagerActividadesEducativas().INSERT_ACTIVIDADES_EDUCATIVAS(collection, Convert.ToInt32(Session["UserId"]),usuario);


                    if (collection.Id == 0)
                        TempData["Mensaje"] = "Registo Creado Satisfactoriamente.";
                    else
                        TempData["Mensaje"] = "Registo Actualizado Satisfactoriamente.";

                    return RedirectToAction("Index");
                }
                DataTable dtc = new DataManagerActividadesEducativas().PROGRAMAS_PREVENTIVOS_CHARLAS(0);

                foreach (DataRow r in dtc.Rows)
                {
                    collection.Charlas.Add(new SelectListItem() { Text = r["DESCRIPCION"].ToString(), Value = r["ID"].ToString() });
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Existe"))
                {
                    var mensaje = ex.Message.Split('|');
                    TempData["ErrorMensaje"] = mensaje[1];
                    int prestador = Convert.ToInt32(Session["EmpresaCodigo"]);
                    Actividades a = new DataManagerActividadesEducativas().SELECT_ACTIVIDADES_EDUCATIVAS(id, prestador)[0];

                    DataTable dt = new DataManagerActividadesEducativas().SELECT_PRESTADORES2();

                    foreach (DataRow r in dt.Rows)
                    {
                        a.Prestadores.Add(new SelectListItem() { Text = r["NOM_COM"].ToString(), Value = r["CODIGO"].ToString() });
                    }

                    DataTable dt2 = new DataManagerActividadesEducativas().SELECT_PROGRAMAS_PREVENTIVOS2();

                    foreach (DataRow r in dt2.Rows)
                    {
                        a.Programas.Add(new SelectListItem() { Text = r["NOMBRE"].ToString(), Value = r["PROGRAMA"].ToString() });
                    }

                    DataTable dtc = new DataManagerActividadesEducativas().PROGRAMAS_PREVENTIVOS_CHARLAS(a.ProgramaId);

                    foreach (DataRow r in dtc.Rows)
                    {
                        a.Charlas.Add(new SelectListItem() { Text = r["DESCRIPCION"].ToString(), Value = r["ID"].ToString() });
                    }

                    a.hora = new List<SelectListItem>();
                    a.horario = new List<SelectListItem>();
                    a.minutos = new List<SelectListItem>();
                    a.modalidad = new List<SelectListItem>();

                    for (int i = 1; i <= 12; i++) //agrgando las horas
                    {
                        a.hora.Add(new SelectListItem() { Text = i.ToString(), Value = i.ToString() });
                    }

                    for (int i = 0; i <= 59; i++) //agrgando los minutos
                    {
                        if (i < 10)
                        {
                            a.minutos.Add(new SelectListItem() { Text = "0" + i.ToString(), Value = "0" + i.ToString() });
                        }
                        else
                        {
                            a.minutos.Add(new SelectListItem() { Text = i.ToString(), Value = i.ToString() });
                        }

                    }
                    a.horario.Add(new SelectListItem() { Text = "AM", Value = "AM" });
                    a.horario.Add(new SelectListItem() { Text = "PM", Value = "PM" });

                    a.modalidad.Add(new SelectListItem() { Text = "Presencial", Value = "Presencial" });
                    a.modalidad.Add(new SelectListItem() { Text = "Virtual", Value = "Virtual" });
                    return RedirectToAction("Index");


                }
                else
                {
                    TempData["ErrorMensaje"] = "Error en la carga. Excepcion[" + ex.Message + "]";
                    return RedirectToAction("Index");
                }
                return RedirectToAction("Index");
            }


        }

        // GET: Actividades/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Actividades/Delete/5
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