using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Phipes.Blog.Routing;
using Phipes.Blog.Services;

namespace Phipes.Blog.DependencyInjection;

/// <summary>
/// Endpoints de SEO técnico (<c>/sitemap.xml</c> y <c>/robots.txt</c>) generados a partir
/// del contenido publicado. Identity-agnóstico y reutilizable por cualquier consumidor del paquete.
/// </summary>
public static class PhipesBlogSeoEndpoints
{
    /// <summary>Mapea <c>/sitemap.xml</c> y <c>/robots.txt</c>. Llamar después de <c>MapRazorPages()</c>.</summary>
    public static IEndpointRouteBuilder MapPhipesBlogSeo(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/sitemap.xml", async (HttpContext ctx) =>
        {
            var blog = ctx.RequestServices.GetRequiredService<IBlogService>();
            var projects = ctx.RequestServices.GetRequiredService<IProjectService>();
            var links = ctx.RequestServices.GetRequiredService<IPhipesBlogLinks>();
            var baseUrl = $"{ctx.Request.Scheme}://{ctx.Request.Host}";

            var sb = new StringBuilder();
            sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
            sb.AppendLine("<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\">");

            void Url(string loc, DateTimeOffset? lastmod = null, string? freq = null, string? prio = null)
            {
                sb.Append("  <url><loc>").Append(Esc(baseUrl + loc)).Append("</loc>");
                if (lastmod is not null) sb.Append("<lastmod>").Append(lastmod.Value.ToString("yyyy-MM-dd")).Append("</lastmod>");
                if (freq is not null) sb.Append("<changefreq>").Append(freq).Append("</changefreq>");
                if (prio is not null) sb.Append("<priority>").Append(prio).Append("</priority>");
                sb.AppendLine("</url>");
            }

            Url("/", null, "weekly", "1.0");
            Url(links.Projects, null, "weekly", "0.8");
            Url(links.Blog, null, "weekly", "0.8");
            Url(links.Contact, null, "monthly", "0.5");

            var posts = await blog.GetPublishedAsync(1, 1000, ct: ctx.RequestAborted);
            foreach (var p in posts.Items)
                Url(links.BlogPost(p.Slug), p.PublishedAt, "monthly", "0.7");

            var projs = await projects.GetPublishedAsync(1, 1000, ct: ctx.RequestAborted);
            foreach (var p in projs.Items)
                Url(links.ProjectDetail(p.Slug), null, "monthly", "0.7");

            sb.AppendLine("</urlset>");
            return Results.Content(sb.ToString(), "application/xml; charset=utf-8");
        });

        endpoints.MapGet("/robots.txt", (HttpContext ctx) =>
        {
            var links = ctx.RequestServices.GetRequiredService<IPhipesBlogLinks>();
            var baseUrl = $"{ctx.Request.Scheme}://{ctx.Request.Host}";
            var body = string.Join('\n',
                "User-agent: *",
                "Allow: /",
                $"Disallow: {links.Admin}",
                "Disallow: /ingresar",
                "Disallow: /registro",
                "",
                $"Sitemap: {baseUrl}/sitemap.xml",
                "");
            return Results.Text(body, "text/plain; charset=utf-8");
        });

        return endpoints;
    }

    private static string Esc(string s) =>
        s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
}
