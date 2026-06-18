using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Phipes.Blog.Abstractions;
using Phipes.Blog.Data;
using Phipes.Blog.Routing;

namespace Phipes.Blog.DependencyInjection;

/// <summary>
/// Builder fluido para configurar el motor de blog y enchufar los <i>seams</i> del host
/// (resolución de tenant, contexto de usuario, notificador de contacto, base de datos).
/// </summary>
public sealed class PhipesBlogBuilder(IServiceCollection services, PhipesBlogRoutes routes)
{
    public IServiceCollection Services { get; } = services;

    /// <summary>
    /// Reescribe las rutas del motor (preset por defecto = las de phipes.cl). Útil cuando el host ya
    /// usa alguna de esas URLs (ej. pacificdev.cl ya tiene <c>/contacto</c>): se mueve solo la que choque.
    /// Las rutas derivadas (detalle, edición) cuelgan de las base, así que basta cambiar la base.
    /// </summary>
    public PhipesBlogBuilder UseRoutes(Action<PhipesBlogRoutes> configure)
    {
        configure(routes);
        return this;
    }

    /// <summary>Reemplaza el resolver de tenant por uno del host (ej. lee el claim tenantId).</summary>
    public PhipesBlogBuilder AddTenantResolver<T>() where T : class, IBlogTenantResolver
    {
        Services.AddScoped<IBlogTenantResolver, T>();
        return this;
    }

    /// <summary>Reemplaza el contexto de usuario por uno del host (sobre su ClaimsPrincipal/identidad).</summary>
    public PhipesBlogBuilder AddUserContext<T>() where T : class, IBlogUserContext
    {
        Services.AddScoped<IBlogUserContext, T>();
        return this;
    }

    /// <summary>Enchufa el notificador de mensajes de contacto del host (ej. correo vía Graph).</summary>
    public PhipesBlogBuilder AddContactNotifier<T>() where T : class, IContactNotifier
    {
        Services.RemoveAll<IContactNotifier>();
        Services.AddScoped<IContactNotifier, T>();
        return this;
    }

    /// <summary>Enchufa el almacenamiento de imágenes del host (ej. PacificDev.Storage, blob, CDN).</summary>
    public PhipesBlogBuilder AddImageStorage<T>() where T : class, IImageStorage
    {
        Services.RemoveAll<IImageStorage>();
        Services.AddScoped<IImageStorage, T>();
        return this;
    }

    /// <summary>
    /// Registra el <see cref="PhipesBlogDbContext"/> autónomo con el provider del host
    /// (ej. <c>o =&gt; o.UseSqlServer(connString)</c>) y lo expone como <see cref="IPhipesBlogDbContext"/>.
    /// Para sitios SIN identidad unificada (samples, pruebas).
    /// </summary>
    public PhipesBlogBuilder UseDatabase(Action<DbContextOptionsBuilder> configure)
    {
        Services.AddDbContext<PhipesBlogDbContext>(configure);
        Services.AddScoped<IPhipesBlogDbContext>(sp => sp.GetRequiredService<PhipesBlogDbContext>());
        return this;
    }

    /// <summary>
    /// Usa un <c>DbContext</c> del host (típicamente uno que herede de <c>IdentityDbContext</c> e
    /// implemente <see cref="IPhipesBlogDbContext"/>) como almacén del blog: <b>una sola base</b>
    /// con Identity y el blog juntos. El host registra ese contexto por su cuenta.
    /// </summary>
    public PhipesBlogBuilder UseDbContext<TContext>()
        where TContext : DbContext, IPhipesBlogDbContext
    {
        Services.AddScoped<IPhipesBlogDbContext>(sp => sp.GetRequiredService<TContext>());
        return this;
    }
}
