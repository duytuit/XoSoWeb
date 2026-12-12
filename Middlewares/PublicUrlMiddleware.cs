using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using XoSoWeb.Services;

namespace XoSoWeb.Middlewares
{
    public sealed class PublicUrlMiddleware
    {
        private readonly RequestDelegate next;
        public PublicUrlMiddleware(RequestDelegate next) { this.next = next; }
        private static readonly Dictionary<string, string> aliases = new Dictionary<string, string> {
            ["/home"] = "/", ["/home/index"] = "/", ["/home/xosomienbac"] = "/xo-so-mien-bac",
            ["/home/xosomientrung"] = "/xo-so-mien-trung", ["/home/xosomiennam"] = "/xo-so-mien-nam",
            ["/home/vietlott"] = "/vietlott", ["/home/statistics"] = "/thong-ke", ["/home/lotofrequency"] = "/thong-ke-tan-suat-loto",
            ["/home/about"] = "/lien-he-quang-cao", ["/home/privacy"] = "/privacy", ["/home/terms"] = "/terms", ["/home/support"] = "/support",
            ["/thong-ke/nhip-so-mien-bac"] = "/thong-ke/tong-hop-mien-bac",
            ["/thong-ke/nhip-so-mien-bac/phong-to"] = "/thong-ke/tong-hop-mien-bac/phong-to" };
        public async Task InvokeAsync(HttpContext context, SiteSettings site)
        {
            if (!site.AllowIndexing) context.Response.Headers["X-Robots-Tag"] = "noindex, nofollow";
            var path = context.Request.Path.Value ?? "/";
            if ((HttpMethods.IsGet(context.Request.Method) || HttpMethods.IsHead(context.Request.Method)) && !path.Contains('.')
                && !path.StartsWith("/api/", StringComparison.OrdinalIgnoreCase) && !context.WebSockets.IsWebSocketRequest)
            {
                var normalized = path.ToLowerInvariant().TrimEnd('/');
                var drawMarker = path.IndexOf("/ky/", StringComparison.OrdinalIgnoreCase);
                if (drawMarker >= 0) normalized = path.Substring(0, drawMarker).ToLowerInvariant() + "/ky/" + path.Substring(drawMarker + 4).TrimEnd('/');
                if (normalized == "") normalized = "/";
                if (aliases.TryGetValue(normalized, out var target)) normalized = target;
                if (PublicQueryPolicy.Applies(normalized) && !PublicQueryPolicy.IsValid(normalized, context.Request.Query))
                {
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    context.Response.Headers["X-Robots-Tag"] = "noindex, follow";
                    return;
                }
                if (normalized != path)
                {
                    context.Response.StatusCode = 301;
                    // An absolute origin keeps a //path from becoming a foreign-host redirect.
                    context.Response.Headers.Location = site.Absolute(normalized) + context.Request.QueryString;
                    return;
                }
            }
            await next(context);
        }
    }
}
