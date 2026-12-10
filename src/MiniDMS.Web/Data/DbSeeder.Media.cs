using Microsoft.EntityFrameworkCore;
using MiniDMS.Models.Entities;

namespace MiniDMS.Data;

public partial class DbSeeder
{
    private static string CarSvg(string name, string color, bool tall) =>
        $"<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 240 120'><rect width='240' height='120' rx='10' fill='#f1f5f9'/>" +
        (tall
            ? $"<path d='M30 84 L40 52 Q46 36 66 34 L170 34 Q192 36 200 54 L212 84 Z' fill='{color}'/><path d='M62 40 L176 40 L190 60 L52 60 Z' fill='#cfe8ff'/>"
            : $"<path d='M24 84 L44 62 Q60 44 84 44 L150 44 Q176 46 192 64 L216 84 Z' fill='{color}'/><path d='M74 50 L146 50 L172 64 L58 64 Z' fill='#cfe8ff'/>") +
        $"<rect x='20' y='80' width='200' height='12' rx='5' fill='{color}'/><circle cx='64' cy='94' r='14' fill='#1e293b'/><circle cx='64' cy='94' r='6' fill='#cbd5e1'/><circle cx='176' cy='94' r='14' fill='#1e293b'/><circle cx='176' cy='94' r='6' fill='#cbd5e1'/>" +
        $"<text x='120' y='16' text-anchor='middle' font-family='Arial' font-size='11' font-weight='700' fill='#334155'>{System.Security.SecurityElement.Escape(name)}</text></svg>";

    /// <summary>Gán ảnh SVG mẫu cho Model chưa có ImageUrl (idempotent).</summary>
    private async Task SeedCarModelImagesAsync()
    {
        var palette = new[] { "#00703c", "#1d4ed8", "#b91c1c", "#475569", "#7c3aed", "#0e7490", "#c2410c" };
        var models = await db.MstCarModels.IgnoreQueryFilters().Where(x => x.ImageUrl == null || x.ImageUrl == "").ToListAsync();
        var i = 0;
        foreach (var m in models)
        {
            var id = "seed-" + m.ModelCode.ToLowerInvariant();
            if (!await db.MediaAssets.AnyAsync(x => x.Id == id))
            {
                var tall = (m.SegmentType ?? "").Contains("SUV", StringComparison.OrdinalIgnoreCase) || (m.SegmentType ?? "").Contains("MPV", StringComparison.OrdinalIgnoreCase);
                db.MediaAssets.Add(new MediaAsset
                {
                    Id = id, OwnerType = "vehicle", OwnerId = m.ModelCode, ContentType = "image/svg+xml",
                    Base64Data = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(CarSvg(m.ModelName, palette[i % palette.Length], tall))),
                    UpdatedAtUtc = DateTime.UtcNow
                });
            }
            m.ImageUrl = "/api/v1/media/" + id;
            i++;
        }
        if (models.Count > 0) await db.SaveChangesAsync();
    }
}
