using System.Web;
using System.Web.Optimization;

namespace Marcacion_MVC
{
    public class BundleConfig

    {
        // Para obtener más información sobre las uniones, visite https://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js",
                        "~/Scripts/jquery.dataTables.min.js",
                        "~/Scripts/popper.min.js",
                        "~/Scripts/dataTables.responsive.min.js",
                        "~/Scripts/responsive.bootstrap4.min.js",
                        "~/Scripts/js_jquery.dataTables.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            // Utilice la versión de desarrollo de Modernizr para desarrollar y obtener información sobre los formularios.  De esta manera estará
            // para la producción, use la herramienta de compilación disponible en https://modernizr.com para seleccionar solo las pruebas que necesite.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new Bundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.js"));

            bundles.Add(new StyleBundle("~/Content/css").Include(
                      "~/Content/bootstrap.css",
                      "~/Content/Site.css",
                      "~/Content/navbar-fixed.css",
                      "~/Content/dataTables.bootstrap4.min.css",
                      "~/Content/responsive.bootstrap4.min.css",
                      "~/Content/jquery.dataTables.css",
                      "~/Content/ChatCss.css",
                      "~/Content/DatatableCss.css"));
        }
    }
}
