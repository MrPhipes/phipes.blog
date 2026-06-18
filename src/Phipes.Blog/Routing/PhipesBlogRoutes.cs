namespace Phipes.Blog.Routing;

/// <summary>
/// Rutas del motor de blog, configurables por el host. Los valores por defecto son los de
/// phipes.cl, de modo que un host que no las toque (preset por defecto) conserva exactamente
/// las mismas URLs. Un host con colisiones (ej. pacificdev.cl ya tiene <c>/contacto</c>) solo
/// reescribe las bases que choquen.
/// </summary>
/// <remarks>
/// Solo se exponen las rutas <i>base</i> (Blog, Projects, Contact, About, Admin); las demás
/// cuelgan de ellas (detalle de post, edición, etc.). Esta instancia es la única fuente de
/// verdad: alimenta tanto la convención que reescribe los <c>@page</c> como
/// <see cref="IPhipesBlogLinks"/>, que arma los enlaces de las vistas.
/// </remarks>
public sealed class PhipesBlogRoutes
{
    /// <summary>Listado público del blog. Por defecto <c>/blog</c>.</summary>
    public string Blog { get; set; } = "/blog";

    /// <summary>Listado público de proyectos (portafolio). Por defecto <c>/proyectos</c>.</summary>
    public string Projects { get; set; } = "/proyectos";

    /// <summary>Página de contacto. Por defecto <c>/contacto</c>.</summary>
    public string Contact { get; set; } = "/contacto";

    /// <summary>Página "acerca de". Por defecto <c>/sobre-mi</c>.</summary>
    public string About { get; set; } = "/sobre-mi";

    /// <summary>Raíz del panel de administración. Por defecto <c>/admin</c>.</summary>
    public string Admin { get; set; } = "/admin";

    /// <summary>
    /// Si se exponen las páginas públicas (blog, proyectos, contacto, sobre-mí). Un host que solo
    /// aloja el panel (ej. el back office de pacificdev.cl) las apaga para no publicarlas.
    /// </summary>
    public bool PublicPagesEnabled { get; set; } = true;

    /// <summary>
    /// Si se expone el panel de administración (<c>/admin/*</c>). Un host público (ej. pacificdev.cl)
    /// lo apaga: la administración vive en el back office, no en el sitio público.
    /// </summary>
    public bool AdminPagesEnabled { get; set; } = true;

    /// <summary>Detalle de un post: <c>{Blog}/{slug}</c>.</summary>
    public string BlogPost => Under(Blog, "{slug}");

    /// <summary>Detalle de un proyecto: <c>{Projects}/{slug}</c>.</summary>
    public string ProjectDetail => Under(Projects, "{slug}");

    /// <summary>Listado de posts del admin: <c>{Admin}/posts</c>.</summary>
    public string AdminPosts => Under(Admin, "posts");

    /// <summary>Edición de post: <c>{Admin}/posts/edit</c>.</summary>
    public string AdminPostEdit => Under(Admin, "posts/edit");

    /// <summary>Listado de proyectos del admin: <c>{Admin}/projects</c>.</summary>
    public string AdminProjects => Under(Admin, "projects");

    /// <summary>Edición de proyecto: <c>{Admin}/projects/edit</c>.</summary>
    public string AdminProjectEdit => Under(Admin, "projects/edit");

    /// <summary>Biografía del admin: <c>{Admin}/bio</c>.</summary>
    public string AdminBio => Under(Admin, "bio");

    /// <summary>Currículum del admin: <c>{Admin}/resume</c>.</summary>
    public string AdminResume => Under(Admin, "resume");

    /// <summary>Moderación de comentarios: <c>{Admin}/comments</c>.</summary>
    public string AdminComments => Under(Admin, "comments");

    /// <summary>Mensajes de contacto del admin: <c>{Admin}/messages</c>.</summary>
    public string AdminMessages => Under(Admin, "messages");

    /// <summary>Une una ruta base con un segmento, normalizando las barras.</summary>
    internal static string Under(string baseRoute, string segment) =>
        $"{baseRoute.TrimEnd('/')}/{segment.TrimStart('/')}";
}
