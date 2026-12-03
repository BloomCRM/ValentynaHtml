namespace ValentynaWeb.Pages;

/// <summary>
/// Онлайн-запис WLaunch: Booking:ExternalUrl з конфігу, інакше — запасна адреса.
/// Одне місце для головної і сторінок послуг, щоб адреси не розійшлися.
/// </summary>
public static class BookingLink
{
    private const string Fallback =
        "https://w.wlaunch.net/i/valentyna_perukarnia?src=4_googlemaps";

    public static string From(IConfiguration config)
    {
        var url = config["Booking:ExternalUrl"];
        return string.IsNullOrWhiteSpace(url) ? Fallback : url;
    }
}
