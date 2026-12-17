using iTextSharp.text.pdf.qrcode;
using iTextSharp.xmp.impl;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using ProgramasCronicos.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.util;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.Security;
using System.Web.Services.Description;
using System.Web.WebPages;

namespace ProgramasCronicos.Controllers
{
    [Authorize]

    public class AccountController : Controller
    {
        private ApplicationSignInManager _signInManager;
        private ApplicationUserManager _userManager;

        public AccountController()
        {
        }

        //public JsonResult VerificarSession()
        //{

        //    HttpContext ctx = System.Web.HttpContext.Current;
        //    var valor = false;
        //    //  check if session is supported
        //    if (ctx.Request.IsAuthenticated)
        //    {


        //        if (ctx.Session != null)
        //        {

        //            // check if a new session id was generated
        //            if (ctx.Session.IsNewSession)
        //            {

        //                // If it says it is a new session, but an existing cookie exists, then it must
        //                // have timed out
        //                string sessionCookie = ctx.Request.Headers["Cookie"];
        //                if (null != sessionCookie)
        //                {
        //                    FormsAuthentication.SignOut();
        //                  //  const string loginUrl = @"~/Login/Login";
        //                    valor = true;
        //                  //  var rr = new RedirectResult(loginUrl);

        //                }
        //            }
        //        }

        //    }

        //    return Json(new { caducada = valor }, JsonRequestBehavior.AllowGet);
        //}

        public AccountController(ApplicationUserManager userManager, ApplicationSignInManager signInManager)
        {
            UserManager = userManager;
            SignInManager = signInManager;
        }

        public ApplicationSignInManager SignInManager
        {
            get
            {
                return _signInManager ?? HttpContext.GetOwinContext().Get<ApplicationSignInManager>();
            }
            private set
            {
                _signInManager = value;
            }
        }

        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }

        //
        // GET: /Account/Login
        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            LoginViewModel m = new LoginViewModel();
            m.errorMensaje = "";
            m.dobleAuth = ConfigurationManager.AppSettings["DobleAuth"] == "S";
           
            if (Session["IND_DOBLE_AUTH"] != null && m.dobleAuth)
            {
                if (Session["IND_DOBLE_AUTH"].ToString() == "S")
                {
                    m.correo = Session["email"].ToString();
                    m.ind_doble_auth = Session["IND_DOBLE_AUTH"].ToString();

                    Session["IND_DOBLE_AUTH"] = null;
                }
            }

            return View(m);
        }

        private void SignInUser(Usuarios user, bool isPersistent)
        {
            // Initialization.    
            var claims = new List<Claim>();
            try
            {
                // Setting    
                claims.Add(new Claim(ClaimTypes.Name, user.usuarioID));
                claims.Add(new Claim(ClaimTypes.Email, user.usuarioID));
                claims.Add(new Claim(ClaimTypes.Role, user.rol));//Administrador , Autorizador
                claims.Add(new Claim(ClaimTypes.SerialNumber, user.prestador));
                claims.Add(new Claim(ClaimTypes.NameIdentifier, user.tipo));
                claims.Add(new Claim(ClaimTypes.Actor, user.prestador + " - " + user.nombre_proveedor));

                var claimIdenties = new ClaimsIdentity(claims, DefaultAuthenticationTypes.ApplicationCookie, ClaimTypes.Email, ClaimTypes.Role);
                var ctx = Request.GetOwinContext();
                var authenticationManager = ctx.Authentication;
                // claimIdenties.AddClaim(new Claim(ClaimTypes.Role, "Administrador"));

                // Sign In.    
                authenticationManager.SignIn(new AuthenticationProperties() { IsPersistent = true }, claimIdenties);


            }
            catch (Exception ex)
            {
                // Info    
                throw ex;
            }
        }

        private  string EnmascararCorreo(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo) || !correo.Contains("@"))
                return correo;

            var partes = correo.Split('@');
            var usuario = partes[0];
            var dominio = partes[1];

            // Usuario: mostrar solo la segunda letra
            var usuarioMascarado = string.Empty;

            for (int i = 0; i < usuario.Length; i++)
            {
                usuarioMascarado += i <= 3 ? usuario[i].ToString() : "*";
            }

            // Dominio
            var dominioPartes = dominio.Split('.');
            var nombreDominio = dominioPartes[0];
            var extension = dominioPartes.Length > 1 ? dominioPartes[1] : "";

            var dominioMascarado =
                "*" +
                (nombreDominio.Length > 1
                    ? nombreDominio.Substring(1)
                    : "");

            var extensionMascarada =
                extension.Length > 2
                    ? "**" + extension[1]
                    : new string('*', extension.Length);

            return $"{usuarioMascarado}@{dominioMascarado}.{extensionMascarada}";
        }
        //
        // POST: /Account/Login
        [HttpPost]
        [AllowAnonymous]
        //[ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginViewModel model, string returnUrl)
        {
            if (!ModelState.IsValid)
            {

                return View(model);
            }
            DataManager dm = new DataManager();

            var loginInfo = dm.login(model.Email, model.Password);
            model.errorMensaje = "";
            // Verification.    
            if (loginInfo != null && loginInfo.errCode == "00")
            {
                // Initialization.    

                // Login In.    
                this.SignInUser(loginInfo, false);
                // Info.    
                Session["Prestador"] = loginInfo.prestador;
                Session["NombrePrestador"] = loginInfo.nombre_proveedor;
                Session["TipoPrestador"] = loginInfo.tipo;
                Session["CambiaEmpresa"] = loginInfo.CambiaEmpresa;
                Session["TipoImpresora"] = loginInfo.tipo_print;
                Session["paliativo"] = loginInfo.paliativo;
                Session["req_reclamacion"] = loginInfo.requiere_reclamacion;
                Session["pre_factura"] = loginInfo.pre_factura;
                Session["ACT_EDU"] = loginInfo.act_educativa;
                Session["req_reg_enc"] = loginInfo.requiere_reg_enc;
                Session["cambia_precio"] = loginInfo.cambia_precio;
                Session["restriccion_rec_enc"] = loginInfo.restricciones_rec_enc;
                Session["validarPrograma"] = loginInfo.validaPrograma;
                Session["IND_DOBLE_AUTH"] = loginInfo.ind_doble_auth;
                Session["email"] = loginInfo.email;
              
                //model.dobleAuth = ConfigurationManager.AppSettings["DobleAuth"] == "S";
                if (loginInfo.ind_doble_auth == "S" && ConfigurationManager.AppSettings["DobleAuth"] == "S")
                {

                    if (string.IsNullOrEmpty(loginInfo.email))
                    {
                        ModelState.AddModelError("", "Email del usuario no configurado");
                        model.errorMensaje = "Email del usuario no esta configurado para la doble autenticación. Favor comunicarse con el administrador para la configuración del mismo";
                        return View("Login",model);
                    }
                    else
                    {
                        model.correo = EnmascararCorreo( loginInfo.email);
                        model.ind_doble_auth = loginInfo.ind_doble_auth;
                        model.dobleAuth = true;
                        await SendMailToken(model.Email);
                        model.errorMensaje = "";
                        return View("Login", model);
                    }

                  
                }


                return this.RedirectToLocal(returnUrl);
            }
            else
            {
                ModelState.AddModelError("", "Invalid login attempt.");
                model.errorMensaje = loginInfo.errMsg;
                return View(model);
            }
            // This doesn't count login failures towards account lockout
            // To enable password failures to trigger account lockout, change to shouldLockout: true
            //var result = await SignInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, shouldLockout: false);
            //switch (result)
            //{
            //    case SignInStatus.Success:
            //        return RedirectToLocal(returnUrl);
            //    case SignInStatus.LockedOut:
            //        return View("Lockout");
            //    case SignInStatus.RequiresVerification:
            //        return RedirectToAction("SendCode", new { ReturnUrl = returnUrl, RememberMe = model.RememberMe });
            //    case SignInStatus.Failure:
            //    default:
            //        ModelState.AddModelError("", "Invalid login attempt.");
            //        return View(model);
            //}
        }

        [HttpPost]
        [AllowAnonymous]
        public JsonResult OlvidoContrasena(Credenciales Collection)
        {
            String mensaje;

            DataManager dm = new DataManager();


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

        [HttpGet]
        [AllowAnonymous]
        public async Task<JsonResult> ValidaToken(string token, string usuario)
        {
            

            DataManager dm = new DataManager();


            var userinfo = dm.ValidarDobleAuth(usuario, token);
            var result = new ValidaToken();
            result.esValido = true;
            result.mensaje = "Código valido";

            if (userinfo.estatus == null)
            {
                result.mensaje = "El código de verificación es incorrecto";
                result.esValido = false;

                //throw new Exception(result.mensaje);
                return Json(result, JsonRequestBehavior.AllowGet);
            }

            if (userinfo.estatus.ToUpper() != "NUEVO")
            {
                result.mensaje = "El código de verificación ya fue utilizado";
                result.esValido = false;
                //throw new Exception(result.mensaje);
                return Json(result, JsonRequestBehavior.AllowGet);
            }

            if (DateTime.Now > userinfo.fechaExpira)
            {
                result.mensaje = "El código de verificación ha expirado";
                result.esValido = false;
                dm.ActualizaEsatusDoubleAuth(userinfo.id, "EXPIRADO");
                //return Request.CreateResponse(HttpStatusCode.Unauthorized, result);
                //throw new Exception(result.mensaje);
                return Json(result, JsonRequestBehavior.AllowGet);
            }

            dm.ActualizaEsatusDoubleAuth(userinfo.id, "UTILIZADO");

                 this.RedirectToLocal("/");

            return  Json(result, JsonRequestBehavior.AllowGet);

        }

        //[HttpGet]
        //[AllowAnonymous]
        private async Task<JsonResult> SendMailToken(string usuario)
        {
            DataManager dm = new DataManager();

            UserDobleAuth user = new UserDobleAuth();
            try
            {

                ARSPalicDll.ARSPalicDll encry = new ARSPalicDll.ARSPalicDll();
                string body = System.IO.File.ReadAllText(ConfigurationManager.AppSettings["Correoshtml"] + @"\token-MAPFRESERVICES.html").ToString();

                DataTable dt = dm.SELECT_TBL_USER(usuario);

                user.origen = "ProgramasCronicos";
                user.email = dt.Rows[0]["EMAIL"].ToString();
                user.token = GenerateRandomNo();
                user.userName = usuario;
                user.fechaExpira = DateTime.Now.AddMinutes(5);
                user.TFA = dt.Rows[0]["IND_DOBLE_AUTH"].ToString() == "S" ? true : false;

                dm.GuardarDobleAuth(user);


                body = body.Replace("{CLIENTE}", dt.Rows[0]["NOMBRE"].ToString() );
                body = body.Replace("{FECHA_EXPIRA}", user.fechaExpira.ToString("dd/MM/yyyy hh:mm:ss tt"));
                body = body.Replace("{TOKEN}", user.token);

                await dm.SendMailHtmlAsync(user.email, "Código verificador " + user.token, body, true);

                return Json(new MessageToken() { message = "El código a sido enviado correctamente", reconfirmationToken = user.token, email = user.email, TFA = user.TFA }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                //util.SendMail(ConfigurationManager.AppSettings["to"], "ApiPromotores Error HttpResponseMessage post(" + user.email + ")", ex.Message, "");
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }


        }

        private string GenerateRandomNo()
        {
            int _min = 1000;
            int _max = 9999;
            Random _rdm = new Random();
            return _rdm.Next(_min, _max).ToString();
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
        //
        // GET: /Account/VerifyCode
        [AllowAnonymous]
        public async Task<ActionResult> VerifyCode(string provider, string returnUrl, bool rememberMe)
        {
            // Require that the user has already logged in via username/password or external login
            if (!await SignInManager.HasBeenVerifiedAsync())
            {
                return View("Error");
            }
            return View(new VerifyCodeViewModel { Provider = provider, ReturnUrl = returnUrl, RememberMe = rememberMe });
        }

        //
        // POST: /Account/VerifyCode
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> VerifyCode(VerifyCodeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // The following code protects for brute force attacks against the two factor codes. 
            // If a user enters incorrect codes for a specified amount of time then the user account 
            // will be locked out for a specified amount of time. 
            // You can configure the account lockout settings in IdentityConfig
            var result = await SignInManager.TwoFactorSignInAsync(model.Provider, model.Code, isPersistent: model.RememberMe, rememberBrowser: model.RememberBrowser);
            switch (result)
            {
                case SignInStatus.Success:
                    return RedirectToLocal(model.ReturnUrl);
                case SignInStatus.LockedOut:
                    return View("Lockout");
                case SignInStatus.Failure:
                default:
                    ModelState.AddModelError("", "Invalid code.");
                    return View(model);
            }
        }

        //
        // GET: /Account/Register
        [AllowAnonymous]
        public ActionResult Register()
        {
            return View();
        }

        //
        // POST: /Account/Register
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser { UserName = model.Email, Email = model.Email };
                var result = await UserManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    await SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);

                    // For more information on how to enable account confirmation and password reset please visit http://go.microsoft.com/fwlink/?LinkID=320771
                    // Send an email with this link
                    // string code = await UserManager.GenerateEmailConfirmationTokenAsync(user.Id);
                    // var callbackUrl = Url.Action("ConfirmEmail", "Account", new { userId = user.Id, code = code }, protocol: Request.Url.Scheme);
                    // await UserManager.SendEmailAsync(user.Id, "Confirm your account", "Please confirm your account by clicking <a href=\"" + callbackUrl + "\">here</a>");

                    return RedirectToAction("Index", "Home");
                }
                AddErrors(result);
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        //
        // GET: /Account/ConfirmEmail
        [AllowAnonymous]
        public async Task<ActionResult> ConfirmEmail(string userId, string code)
        {
            if (userId == null || code == null)
            {
                return View("Error");
            }
            var result = await UserManager.ConfirmEmailAsync(userId, code);
            return View(result.Succeeded ? "ConfirmEmail" : "Error");
        }

        //
        // GET: /Account/ForgotPassword
        [AllowAnonymous]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        //
        // POST: /Account/ForgotPassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await UserManager.FindByNameAsync(model.Email);
                if (user == null || !(await UserManager.IsEmailConfirmedAsync(user.Id)))
                {
                    // Don't reveal that the user does not exist or is not confirmed
                    return View("ForgotPasswordConfirmation");
                }

                // For more information on how to enable account confirmation and password reset please visit http://go.microsoft.com/fwlink/?LinkID=320771
                // Send an email with this link
                // string code = await UserManager.GeneratePasswordResetTokenAsync(user.Id);
                // var callbackUrl = Url.Action("ResetPassword", "Account", new { userId = user.Id, code = code }, protocol: Request.Url.Scheme);		
                // await UserManager.SendEmailAsync(user.Id, "Reset Password", "Please reset your password by clicking <a href=\"" + callbackUrl + "\">here</a>");
                // return RedirectToAction("ForgotPasswordConfirmation", "Account");
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        //
        // GET: /Account/ForgotPasswordConfirmation
        [AllowAnonymous]
        public ActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        //
        // GET: /Account/ResetPassword
        [AllowAnonymous]
        public ActionResult ResetPassword(string code)
        {
            return code == null ? View("Error") : View();
        }

        //
        // POST: /Account/ResetPassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user = await UserManager.FindByNameAsync(model.Email);
            if (user == null)
            {
                // Don't reveal that the user does not exist
                return RedirectToAction("ResetPasswordConfirmation", "Account");
            }
            var result = await UserManager.ResetPasswordAsync(user.Id, model.Code, model.Password);
            if (result.Succeeded)
            {
                return RedirectToAction("ResetPasswordConfirmation", "Account");
            }
            AddErrors(result);
            return View();
        }

        //
        // GET: /Account/ResetPasswordConfirmation
        [AllowAnonymous]
        public ActionResult ResetPasswordConfirmation()
        {
            return View();
        }

        //
        // POST: /Account/ExternalLogin
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult ExternalLogin(string provider, string returnUrl)
        {
            // Request a redirect to the external login provider
            return new ChallengeResult(provider, Url.Action("ExternalLoginCallback", "Account", new { ReturnUrl = returnUrl }));
        }

        //
        // GET: /Account/SendCode
        [AllowAnonymous]
        public async Task<ActionResult> SendCode(string returnUrl, bool rememberMe)
        {
            var userId = await SignInManager.GetVerifiedUserIdAsync();
            if (userId == null)
            {
                return View("Error");
            }
            var userFactors = await UserManager.GetValidTwoFactorProvidersAsync(userId);
            var factorOptions = userFactors.Select(purpose => new SelectListItem { Text = purpose, Value = purpose }).ToList();
            return View(new SendCodeViewModel { Providers = factorOptions, ReturnUrl = returnUrl, RememberMe = rememberMe });
        }

        //
        // POST: /Account/SendCode
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SendCode(SendCodeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            // Generate the token and send it
            if (!await SignInManager.SendTwoFactorCodeAsync(model.SelectedProvider))
            {
                return View("Error");
            }
            return RedirectToAction("VerifyCode", new { Provider = model.SelectedProvider, ReturnUrl = model.ReturnUrl, RememberMe = model.RememberMe });
        }

        //
        // GET: /Account/ExternalLoginCallback
        [AllowAnonymous]
        public async Task<ActionResult> ExternalLoginCallback(string returnUrl)
        {
            var loginInfo = await AuthenticationManager.GetExternalLoginInfoAsync();
            if (loginInfo == null)
            {
                return RedirectToAction("Login");
            }

            // Sign in the user with this external login provider if the user already has a login
            var result = await SignInManager.ExternalSignInAsync(loginInfo, isPersistent: false);
            switch (result)
            {
                case SignInStatus.Success:
                    return RedirectToLocal(returnUrl);
                case SignInStatus.LockedOut:
                    return View("Lockout");
                case SignInStatus.RequiresVerification:
                    return RedirectToAction("SendCode", new { ReturnUrl = returnUrl, RememberMe = false });
                case SignInStatus.Failure:
                default:
                    // If the user does not have an account, then prompt the user to create an account
                    ViewBag.ReturnUrl = returnUrl;
                    ViewBag.LoginProvider = loginInfo.Login.LoginProvider;
                    return View("ExternalLoginConfirmation", new ExternalLoginConfirmationViewModel { Email = loginInfo.Email });
            }
        }

        //
        // POST: /Account/ExternalLoginConfirmation
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ExternalLoginConfirmation(ExternalLoginConfirmationViewModel model, string returnUrl)
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Manage");
            }

            if (ModelState.IsValid)
            {
                // Get the information about the user from the external login provider
                var info = await AuthenticationManager.GetExternalLoginInfoAsync();
                if (info == null)
                {
                    return View("ExternalLoginFailure");
                }
                var user = new ApplicationUser { UserName = model.Email, Email = model.Email };
                var result = await UserManager.CreateAsync(user);
                if (result.Succeeded)
                {
                    result = await UserManager.AddLoginAsync(user.Id, info.Login);
                    if (result.Succeeded)
                    {
                        await SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);
                        return RedirectToLocal(returnUrl);
                    }
                }
                AddErrors(result);
            }

            ViewBag.ReturnUrl = returnUrl;
            return View(model);
        }

        //
        // POST: /Account/LogOff
        [HttpGet]
        // [ValidateAntiForgeryToken]
        public ActionResult LogOff()
        {
            AuthenticationManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
            //return View("Login", new LoginViewModel());
            Session["IND_DOBLE_AUTH"] = null;
            return RedirectToAction("Login", "Account");
        }

        //
        // GET: /Account/ExternalLoginFailure
        [AllowAnonymous]
        public ActionResult ExternalLoginFailure()
        {
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_userManager != null)
                {
                    _userManager.Dispose();
                    _userManager = null;
                }

                if (_signInManager != null)
                {
                    _signInManager.Dispose();
                    _signInManager = null;
                }
            }

            base.Dispose(disposing);
        }

        #region Helpers
        // Used for XSRF protection when adding external logins
        private const string XsrfKey = "XsrfId";

        private IAuthenticationManager AuthenticationManager
        {
            get
            {
                return HttpContext.GetOwinContext().Authentication;
            }
        }

        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error);
            }
        }

        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "Home");
        }

        internal class ChallengeResult : HttpUnauthorizedResult
        {
            public ChallengeResult(string provider, string redirectUri)
                : this(provider, redirectUri, null)
            {
            }

            public ChallengeResult(string provider, string redirectUri, string userId)
            {
                LoginProvider = provider;
                RedirectUri = redirectUri;
                UserId = userId;
            }

            public string LoginProvider { get; set; }
            public string RedirectUri { get; set; }
            public string UserId { get; set; }

            public override void ExecuteResult(ControllerContext context)
            {
                var properties = new AuthenticationProperties { RedirectUri = RedirectUri };
                if (UserId != null)
                {
                    properties.Dictionary[XsrfKey] = UserId;
                }
                context.HttpContext.GetOwinContext().Authentication.Challenge(properties, LoginProvider);
            }
        }
        #endregion
    }
}