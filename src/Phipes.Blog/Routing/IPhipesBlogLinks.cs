namespace Phipes.Blog.Routing;

/// <summary>
/// Arma los enlaces internos del motor de blog a partir de <see cref="PhipesBlogRoutes"/>. Las vistas
/// lo inyectan (<c>@@inject IPhipesBlogLinks Links</c>) en lugar de codificar rutas a mano, de modo que
/// cuando el host reescribe una ruta base los enlaces la siguen automáticamente.
/// </summary>
public interface IPhipesBlogLinks
{
    /// <summary>Listado público del blog.</summary>
    string Blog { get; }

    /// <summary>Detalle de un post por su slug.</summary>
    string BlogPost(string slug);

    /// <summary>Listado público de proyectos.</summary>
    string Projects { get; }

    /// <summary>Detalle de un proyecto por su slug.</summary>
    string ProjectDetail(string slug);

    /// <summary>Página de contacto.</summary>
    string Contact { get; }

    /// <summary>Página "acerca de".</summary>
    string About { get; }

    /// <summary>Inicio del panel de administración.</summary>
    string Admin { get; }

    /// <summary>Listado de posts del admin.</summary>
    string AdminPosts { get; }

    /// <summary>Edición de post (nuevo si <paramref name="id"/> es nulo).</summary>
    string AdminPostEdit(int? id = null);

    /// <summary>Listado de proyectos del admin.</summary>
    string AdminProjects { get; }

    /// <summary>Edición de proyecto (nuevo si <paramref name="id"/> es nulo).</summary>
    string AdminProjectEdit(int? id = null);

    /// <summary>Biografía del admin.</summary>
    string AdminBio { get; }

    /// <summary>Currículum del admin.</summary>
    string AdminResume { get; }

    /// <summary>Moderación de comentarios.</summary>
    string AdminComments { get; }

    /// <summary>Mensajes de contacto del admin (filtro opcional por estado).</summary>
    string AdminMessages(string? filter = null);
}

/// <summary>Implementación por defecto: lee las rutas configuradas y las completa con slugs/ids.</summary>
internal sealed class PhipesBlogLinks(PhipesBlogRoutes routes) : IPhipesBlogLinks
{
    public string Blog => routes.Blog;
    public string BlogPost(string slug) => $"{routes.Blog.TrimEnd('/')}/{slug}";
    public string Projects => routes.Projects;
    public string ProjectDetail(string slug) => $"{routes.Projects.TrimEnd('/')}/{slug}";
    public string Contact => routes.Contact;
    public string About => routes.About;
    public string Admin => routes.Admin;
    public string AdminPosts => routes.AdminPosts;
    public string AdminPostEdit(int? id = null) => id is null ? routes.AdminPostEdit : $"{routes.AdminPostEdit}?id={id}";
    public string AdminProjects => routes.AdminProjects;
    public string AdminProjectEdit(int? id = null) => id is null ? routes.AdminProjectEdit : $"{routes.AdminProjectEdit}?id={id}";
    public string AdminBio => routes.AdminBio;
    public string AdminResume => routes.AdminResume;
    public string AdminComments => routes.AdminComments;
    public string AdminMessages(string? filter = null) => filter is null ? routes.AdminMessages : $"{routes.AdminMessages}?f={filter}";
}
