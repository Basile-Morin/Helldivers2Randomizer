namespace HelldiversRandomizer;

internal sealed record Stratagem(string Id, string Name, string Category, params string[] PreviousNames)
{
    public Uri IconSource { get; } = new($"/HelldiversRandomizer;component/Images/Stratagems/{Id}.png", UriKind.Relative);
}

internal static class StratagemCatalog
{
    public const string SupportWeapon = "Arme de soutien";
    public const string Backpack = "Sac à dos";
    public const string Vehicle = "Véhicule";
    public const string Sentry = "Sentinelle";
    public const string Emplacement = "Emplacement";
    public const string Eagle = "Aigle";
    public const string Orbital = "Frappe orbitale";

    public static IReadOnlyList<Stratagem> All { get; } =
    [
        new("Machinegun", "Mitrailleuse lourde MG-43", SupportWeapon, "Mitrailleuse MG-43"),
        new("LATOneshot", "Charge antichar EAT-17", SupportWeapon, "Lanceur antichar EAT-17"),
        new("LightMachinegun", "Vigoureux M-105", SupportWeapon, "Mitrailleuse Stalwart", "Arme de soutien : Vigoureux"),
        new("LaserCannon", "Canon laser LAS-98", SupportWeapon, "Canon laser"),
        new("Sniper", "Fusil de précision APW-1", SupportWeapon, "Fusil anti-matériel"),
        new("GrenadeLauncher", "Lance-grenades GL-21", SupportWeapon),
        new("Recoilless", "Fusil sans recul GR-8", SupportWeapon, "Fusil sans recul"),
        new("Flamethrower", "Lance-flammes FLAM-40", SupportWeapon, "Lance-flammes"),
        new("HeavyMg", "Mitrailleuse lourde MG-206", SupportWeapon, "Mitrailleuse lourde MG-206"),
        new("AutomaticCannon", "Canon automatique AC-8", SupportWeapon, "Canon automatique"),
        new("ArcThrower", "Canon électrique ARC-3", SupportWeapon, "Lance-éclairs", "Mitrailleuse à arc"),
        new("LaserPulseCannon", "Canon Quasar LAS-99", SupportWeapon, "Canon Quasar"),
        new("AirBurstRocketLauncher", "Lance-roquettes de proximité RL-77", SupportWeapon, "Lance-roquettes Airburst"),
        new("LaserGuidedMissileLauncher", "Commando MLS-4X", SupportWeapon,
            "Lanceur commando", "Lanceur antichar commando"),
        new("FafMissileLauncher", "Lance FAF-14", SupportWeapon),
        new("Railgun", "Fusil électromagnétique RS-422", SupportWeapon),
        new("FafMissileLauncherHelghast", "Lance-roquettes StA-X3 W.A.S.P.", SupportWeapon),
        new("SniperRifleDuo", "Prédateur", SupportWeapon),
        new("MeleeSledgeHammer", "Marteau de siège", SupportWeapon),
        new("PlasmaBlaster", "PLAS-45 Époque", SupportWeapon, "Fusil à plasma"),
        new("ExpendableMachinegun", "Déluge de tirs", SupportWeapon),
        new("ChemGun", "TX-41 Stérilisateur", SupportWeapon),
        new("HarpoonGun", "Fusil harpon S-11", SupportWeapon),
        new("MeleeChainsawGreatsword", "Outil de défoliation", SupportWeapon),
        new("ExpendableMassiveRocketLauncher", "Égalisateur", SupportWeapon),
        new("ExpendableNapalmLauncher", "EAT-700 Napalm jetable", SupportWeapon),
        new("GrenadeLauncherTactical", "GL-52 Quiétude", SupportWeapon),
        new("HeavyFlamethrower", "Crémateur", SupportWeapon),
        new("LaserRifleIon", "Nova", SupportWeapon),
        new("EnergyWeaponShark", "Fuseur", SupportWeapon),
        new("BeltFedGrenadeLauncher", "Lance-grenades auto-alimenté", SupportWeapon),
        new("MiniMissile", "MS-11 Silo solo", SupportWeapon),
        new("Minigun", "Maxigun", SupportWeapon),
        new("C4", "Sac de C4 B/MD", SupportWeapon),
        new("MeleeFlag", "CQC-1 Drapeau unique", SupportWeapon),

        new("AmmoBackpack", "Sac - Ravitaillement B-1", Backpack, "Sac à dos de ravitaillement"),
        new("JumppackBackpack", "Jetpack LIFT-850", Backpack, "Sac à dos propulseur", "Sac à dos réacteur"),
        new("BallisticShield", "Sac - Bouclier balistique SH-20", Backpack, "Sac à dos bouclier balistique"),
        new("DroneMG", "AX/AR-23 Cerbère", Backpack,
            "Sac à dos avec drone Garde-chien", "Sac à dos avec drone Garde-chien AX/AR-23"),
        new("DroneLaserRifle", "AX/LAS-5 Astro-Cerbère", Backpack,
            "Sac à dos avec drone rover", "Sac à dos avec drone Garde-chien Rover"),
        new("EnergyShieldBackpack", "Sac générateur de boucliers SH-32", Backpack, "Sac à dos générateur de bouclier"),
        new("DirectionalEnergyShield", "Bouclier directionnel SH-51", Backpack),
        new("DroneFLAMETHROWER", "Hot Dog", Backpack, "Sac à dos avec drone Garde-chien AX/FLAM-75"),
        new("HellbombBackpack", "Sac à bombe B-100", Backpack),
        new("DroneStun", "AX/ARC-3 K-9", Backpack, "Sac à dos avec drone Garde-chien K-9"),
        new("HoverpackBackpack", "LIFT-860 Hover Pack", Backpack),
        new("DroneGASPROJECTOR", "AX/TX-13 Haleine de cabot", Backpack),
        new("DisplacementBackpack", "Sac de téléportation LIFT-182", Backpack),

        new("DropoffFrvFlamer", "VRR incinérateur", Vehicle),
        new("DropoffTankStorm", "Maelström", Vehicle),
        new("DropoffCombatWalkerAutocannon", "Exosquelette EXO-49 Affranchisseur", Vehicle, "Exosquelette Emancipator"),
        new("DropoffCombatWalker", "Exosquelette EXO-45 Patriote", Vehicle, "Exosquelette Patriot"),
        new("DropoffFrvSupply", "VRR de ravitaillement", Vehicle),
        new("DropoffFrv", "VRR mitrailleur", Vehicle),
        new("DropoffTank", "Bastion Mk XVI", Vehicle),
        new("DropoffCombatWalkerBreacher", "Exosquelette Percée", Vehicle),
        new("DropoffCombatWalkerLumberer", "Exosquelette Bûcheron", Vehicle),

        new("TurretMachinegunGPMG", "Sentinelle mitrailleuse A/MG-43", Sentry, "Tourelle mitrailleuse"),
        new("TurretMachinegun", "Sentinelle Gatling A/G-16", Sentry, "Mitrailleuse Gatling (tourelle)"),
        new("TurretAutocannon", "Sentinelle à canon automatique A/AC-8", Sentry, "Tourelle canon automatique"),
        new("TurretMortar", "Sentinelle mortier A/M-12", Sentry, "Tourelle mortier"),
        new("TurretRocket", "Sentinelle lance-roquettes A/MLS-4X", Sentry, "Tourelle lance-roquettes"),
        new("TurretTesla", "Tour Tesla A/ARC-3", Sentry, "Tourelle Tesla"),
        new("TurretMortarStaticfield", "Sentinelle mortier GCS A/M-23", Sentry, "Tourelle mortier EMS"),
        new("TurretLaserCannon", "Sentinelle laser A/LAS-98", Sentry, "Tourelle laser"),
        new("TurretFlamethrower", "Sentinelle de flammes A/FLAM-40", Sentry, "Tourelle lance-flammes"),
        new("TurretMortarGas", "Sentinelle mortier neurotoxique", Sentry),

        new("MineDeployer", "Dispositif de mines antipersonnel MD-6", Emplacement, "Mine antipersonnel"),
        new("MineDeployerIncendiaryMines", "Mines incendiaires MD-I4", Emplacement, "Mine incendiaire"),
        new("MineDeployerAntiTank", "Mines antichars MD-17", Emplacement, "Mine antichar"),
        new("EnergyShield", "Relais générateur de boucliers FX-12", Emplacement, "Relais générateur de bouclier"),
        new("TurretManned", "Tourelle mitrailleuse lourde E/MG-101", Emplacement,
            "Emplacement de canon HMG", "Tourelle mitrailleuse lourde"),
        new("CoverGrenadeLauncher", "Rempart de grenadiers E/GL-21", Emplacement),
        new("MineDeployerGasMines", "Mines au gaz MD-8", Emplacement, "Mine à gaz"),
        new("TurretMannedAntiTank", "Emplacement antichar E/AT-12", Emplacement),

        new("EagleStrafe", "Aigle - Soutien aérien", Eagle, "Frappe aérienne Eagle (mitraillage)"),
        new("EagleAirstrike", "Aigle - Frappe aérienne", Eagle, "Frappe aérienne Eagle"),
        new("EagleClusterbombs", "Aigle - Bombe à fragmentation", Eagle, "Bombe à fragmentation Eagle"),
        new("EagleAirstrikeSmoke", "Aigle - Frappe fumigène", Eagle, "Frappe Eagle fumigène", "Frappes de fumée Eagle"),
        new("EagleAirstrikeGas", "Aigle - Bombardement au gaz", Eagle, "Frappe Eagle au gaz"),
        new("EagleAirstrikeNapalm", "Aigle - Frappe au napalm", Eagle,
            "Frappe aérienne Eagle (napalm)", "Frappe Eagle au napalm"),
        new("EagleRocket", "Aigle - Missiles air-sol de 110 mm", Eagle),
        new("EagleBomb", "Aigle - Bombe de 500 kg", Eagle, "Bombe Eagle de 500 kg"),

        new("OrbitalShell", "Frappe orbitale précise", Orbital, "Frappe orbitale de précision"),
        new("OrbitalGatlingBarrage", "Barrage de gatling orbitale", Orbital, "Barrage orbital Gatling"),
        new("OrbitalGas", "Frappe chimique orbitale", Orbital, "Frappe orbitale au gaz"),
        new("OrbitalStrike", "Frappe HE orbitale de 120 mm", Orbital, "Barrage orbital HE 120 mm"),
        new("OrbitalShot", "Frappe orbitale fusante", Orbital),
        new("OrbitalSmoke", "Écran de fumée orbital", Orbital, "Barrage orbital de fumée"),
        new("OrbitalStun", "Frappe orbitale GCS", Orbital, "Barrage orbital EMS", "Frappe orbitale EMS"),
        new("OrbitalBarrage", "Barrage HE orbital de 380 mm", Orbital, "Barrage orbital HE 380 mm"),
        new("OrbitalWalkingBarrage", "Barrage mobile orbital", Orbital),
        new("OrbitalLaser", "Laser orbital", Orbital, "Barrage orbital laser"),
        new("OrbitalNapalmBarrage", "Barrage au napalm orbital", Orbital, "Frappe orbitale au napalm"),
        new("OrbitalRailcannon", "Frappe de canon électromagnétique orbital", Orbital)
    ];

    private static readonly Dictionary<string, string> OwnedIds = All
        .SelectMany(item => item.PreviousNames.Prepend(item.Id).Select(key => (Key: key, item.Id)))
        .ToDictionary(entry => entry.Key, entry => entry.Id);

    public static HashSet<string> ResolveOwnedIds(IEnumerable<string> keys)
    {
        var ids = new HashSet<string>();
        foreach (var key in keys)
        {
            if (OwnedIds.TryGetValue(key, out var id))
                ids.Add(id);
        }

        return ids;
    }
}
