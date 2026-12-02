namespace DoingNow.Models;

internal sealed record OverlayPreferences(bool Visible = false, bool TopMost = true, int? X = null, int? Y = null);
