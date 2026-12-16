namespace Kupido.Api.Options;

/// <summary>Einstellungen für den Import der Demo-Vorlage (Abschnitt "DemoData", REQ-NF-04).</summary>
public sealed class DemoDataOptions
{
    /// <summary>Import bewusst einschalten (docker compose: KUPIDO_SEED_DEMO=true).</summary>
    public bool Enabled { get; set; }

    /// <summary>Gemeinsames Passwort aller Demo-Konten, nur aus der lokalen Konfiguration (KUPIDO_DEMO_PASSWORD).</summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>Pfad zur Vorlage; relativ zum Content-Root oder absolut.</summary>
    public string Path { get; set; } = "demo/kupido-demo.json";
}
