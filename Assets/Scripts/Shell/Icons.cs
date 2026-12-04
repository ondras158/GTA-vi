using static Bublinky.G;

namespace Bublinky
{
    /// <summary>The small icons of the corner buttons (drawn from the original SVG paths, in a 24-unit box).</summary>
    public static class Icons
    {
        public static void Draw(string kind, double cx, double cy, double half)
        {
            double k = half / 12;
            ctx.save(); ctx.translate(cx - 12 * k, cy - 12 * k); ctx.scale(k, k);
            ctx.fillStyle = INK; ctx.strokeStyle = INK; ctx.lineWidth = 2.2; ctx.lineCap = "round"; ctx.lineJoin = "round";
            switch (kind)
            {
                case "home":
                    ctx.beginPath();
                    foreach (var (x, y) in new[] { (12, 3.2), (2.8, 11), (3.5, 12.8), (5, 12.8), (5, 20), (6, 21), (10, 21), (10, 15.5), (14, 15.5), (14, 21), (18, 21), (19, 20), (19, 12.8), (20.5, 12.8), (21.2, 11) }) ctx.lineTo(x, y);
                    ctx.closePath(); ctx.fill();
                    break;
                case "sound":
                    ctx.beginPath(); ctx.moveTo(4, 9); ctx.lineTo(4, 15); ctx.lineTo(8, 15); ctx.lineTo(13, 19); ctx.lineTo(13, 5); ctx.lineTo(8, 9); ctx.closePath(); ctx.fill(); ctx.stroke();
                    ctx.beginPath(); ctx.arc(12.95, 12, 4.95, -Math.PI / 4, Math.PI / 4); ctx.stroke();
                    ctx.beginPath(); ctx.arc(12.98, 12, 8.5, -Math.PI / 4, Math.PI / 4); ctx.stroke();
                    break;
                case "music":
                    ctx.beginPath(); ctx.arc(6, 17.5, 3, 0, Math.PI * 2); ctx.fill();
                    ctx.beginPath(); ctx.arc(15, 14.5, 3, 0, Math.PI * 2); ctx.fill();
                    ctx.fillRect(7, 5.5, 2, 12); ctx.fillRect(16, 3, 2, 11.5);
                    ctx.beginPath(); ctx.moveTo(7, 5.5); ctx.lineTo(18, 3); ctx.lineTo(18, 6.6); ctx.lineTo(9, 8.2); ctx.lineTo(7, 8.6); ctx.closePath(); ctx.fill();
                    break;
                case "clear":
                    ctx.beginPath(); ctx.moveTo(6, 3); ctx.lineTo(15, 3); ctx.lineTo(19, 7); ctx.lineTo(19, 21); ctx.lineTo(6, 21); ctx.closePath(); ctx.fillStyle = "#fff"; ctx.fill(); ctx.stroke();
                    ctx.beginPath(); ctx.moveTo(15, 3); ctx.lineTo(15, 7); ctx.lineTo(19, 7); ctx.stroke();
                    ctx.beginPath(); ctx.moveTo(12, 10); ctx.lineTo(12, 17); ctx.moveTo(8.5, 13.5); ctx.lineTo(15.5, 13.5); ctx.stroke();
                    break;
            }
            ctx.restore();
        }
    }
}
