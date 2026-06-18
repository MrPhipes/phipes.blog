using Phipes.Blog.Routing;

namespace UnitTests;

/// <summary>
/// Cubre la fuente de verdad de rutas: las derivadas cuelgan de las base y el helper de enlaces
/// arma las URLs correctas, tanto con el preset por defecto (phipes.cl) como con overrides del host.
/// </summary>
public class RoutingTests
{
    [Fact]
    public void Defaults_match_phipes_cl()
    {
        var r = new PhipesBlogRoutes();

        Assert.Equal("/blog", r.Blog);
        Assert.Equal("/blog/{slug}", r.BlogPost);
        Assert.Equal("/proyectos", r.Projects);
        Assert.Equal("/proyectos/{slug}", r.ProjectDetail);
        Assert.Equal("/contacto", r.Contact);
        Assert.Equal("/sobre-mi", r.About);
        Assert.Equal("/admin", r.Admin);
        Assert.Equal("/admin/posts", r.AdminPosts);
        Assert.Equal("/admin/posts/edit", r.AdminPostEdit);
        Assert.Equal("/admin/messages", r.AdminMessages);
    }

    [Fact]
    public void Derived_routes_follow_overridden_base()
    {
        var r = new PhipesBlogRoutes { Blog = "/bitacora", Admin = "/gestion" };

        Assert.Equal("/bitacora/{slug}", r.BlogPost);
        Assert.Equal("/gestion/posts", r.AdminPosts);
        Assert.Equal("/gestion/posts/edit", r.AdminPostEdit);
        Assert.Equal("/gestion/messages", r.AdminMessages);
    }

    [Fact]
    public void Links_build_urls_from_defaults()
    {
        IPhipesBlogLinks links = new PhipesBlogLinks(new PhipesBlogRoutes());

        Assert.Equal("/blog", links.Blog);
        Assert.Equal("/blog/mi-post", links.BlogPost("mi-post"));
        Assert.Equal("/proyectos/un-caso", links.ProjectDetail("un-caso"));
        Assert.Equal("/admin/posts/edit", links.AdminPostEdit());
        Assert.Equal("/admin/posts/edit?id=42", links.AdminPostEdit(42));
        Assert.Equal("/admin/messages", links.AdminMessages());
        Assert.Equal("/admin/messages?f=archived", links.AdminMessages("archived"));
    }

    [Fact]
    public void Links_follow_host_overrides()
    {
        // El host (ej. pacificdev.cl) mueve la ruta que choca; los enlaces la siguen sin tocar vistas.
        var routes = new PhipesBlogRoutes { Contact = "/blog/escribeme", Blog = "/bitacora" };
        IPhipesBlogLinks links = new PhipesBlogLinks(routes);

        Assert.Equal("/blog/escribeme", links.Contact);
        Assert.Equal("/bitacora", links.Blog);
        Assert.Equal("/bitacora/hola", links.BlogPost("hola"));
    }
}
