using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace Phipes.Blog.Routing;

/// <summary>
/// Reescribe las rutas de las páginas del área <c>PhipesBlog</c> según <see cref="PhipesBlogRoutes"/>.
/// Las páginas declaran rutas absolutas con <c>@page "/blog"</c>, etc.; esta convención sustituye la
/// plantilla por la que el host configuró (o deja la misma si usa los valores por defecto). Así un host
/// con colisiones puede mover, p. ej., <c>/contacto</c> sin tocar las vistas ni el paquete.
/// </summary>
/// <remarks>
/// Captura la instancia de <see cref="PhipesBlogRoutes"/> por referencia: el host la termina de
/// configurar (vía <c>PhipesBlogBuilder.UseRoutes</c>) antes de que el modelo de páginas se construya,
/// de modo que al ejecutarse <see cref="Apply"/> ya tiene los valores finales.
/// </remarks>
internal sealed class PhipesBlogRouteConvention(PhipesBlogRoutes routes) : IPageRouteModelConvention
{
    public void Apply(PageRouteModel model)
    {
        if (!string.Equals(model.AreaName, "PhipesBlog", StringComparison.Ordinal))
            return;

        // El panel vive bajo /Admin; el resto son páginas públicas. Un host puede apagar cualquiera
        // de los dos grupos (back office = solo admin; sitio público = solo público): se quitan los
        // selectores y la página deja de tener ruta (404), sin tocar las vistas.
        var isAdminPage = model.ViewEnginePath.StartsWith("/Admin", StringComparison.Ordinal);
        if ((isAdminPage && !routes.AdminPagesEnabled) || (!isAdminPage && !routes.PublicPagesEnabled))
        {
            model.Selectors.Clear();
            return;
        }

        // ViewEnginePath es la ruta de la página dentro de Areas/PhipesBlog/Pages (ej. "/Blog/Index").
        var template = model.ViewEnginePath switch
        {
            "/Blog/Index" => routes.Blog,
            "/Blog/Post" => routes.BlogPost,
            "/Projects/Index" => routes.Projects,
            "/Projects/Detail" => routes.ProjectDetail,
            "/Contact" => routes.Contact,
            "/About" => routes.About,
            "/Admin/Index" => routes.Admin,
            "/Admin/Posts/Index" => routes.AdminPosts,
            "/Admin/Posts/Edit" => routes.AdminPostEdit,
            "/Admin/Projects/Index" => routes.AdminProjects,
            "/Admin/Projects/Edit" => routes.AdminProjectEdit,
            "/Admin/Bio" => routes.AdminBio,
            "/Admin/Resume" => routes.AdminResume,
            "/Admin/Comments" => routes.AdminComments,
            "/Admin/Messages" => routes.AdminMessages,
            _ => null
        };

        if (template is null)
            return;

        // Las plantillas de ruta de página van sin barra inicial (la convención las ancla en la raíz).
        var normalized = template.TrimStart('/');
        foreach (var selector in model.Selectors)
            if (selector.AttributeRouteModel is not null)
                selector.AttributeRouteModel.Template = normalized;
    }
}
