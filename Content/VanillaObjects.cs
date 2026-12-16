using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using Architect.Behaviour.Custom;
using Architect.Behaviour.Fixers;
using Architect.Content.Custom;
using Architect.Content.Preloads;
using Architect.Objects.Categories;
using Architect.Objects.Groups;
using Architect.Objects.Placeable;
using Architect.Storage;
using Architect.Utils;
using GlobalEnums;
using GlobalSettings;
using HutongGames.PlayMaker.Actions;
using JetBrains.Annotations;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Architect.Content;

public static class VanillaObjects
{
    public static void Init()
    {
        AddMossObjects();
        AddMarrowObjects();
        AddDocksObjects();
        AddFieldsObjects();
        AddWormwaysObjects();
        AddMarchObjects();
        AddMoorObjects();
        AddRoadObjects();
        AddWispObjects();
        AddBellObjects();
        AddShellwoodObjects();
        AddStepsObjects();
        AddVoltObjects();
        AddSandsObjects();
        AddMemoriumObjects();
        AddCogworksObjects();
        AddUnderworksObjects();
        AddVaultsObjects();
        AddCitadelObjects();
        AddWhitewardObjects();
        AddSlabObjects();
        AddPeakObjects();
        AddBileObjects();
        AddMistObjects();
        AddDuctObjects();
        AddAbyssObjects();
        AddMemoryObjects();
        AddFleaObjects();
        AddCradleObjects();
        AddSurfaceObjects();
        AddMiscObjects();
        AddToolObjects();
        AddSpikeObjects();
        AddSorrowObjects();
    }

    private static void AddSorrowObjects()
    {
        Categories.Platforming.Add(new PreloadObject("Net Pod S", "net_pod", 
            ("Bay_Island_Twins", "Barnacle_Bounce_Pod_Net Variant"))
            .WithConfigGroup(ConfigGroup.Bell));
        Categories.Platforming.Add(new PreloadObject("Net Pod L", "net_pod_l", 
            ("Bay_Island_Twins", "Barnacle_Bounce_Pod_Net Large Variant"))
            .WithConfigGroup(ConfigGroup.Bell));

        AddEnemy("Squib", "squib", ("Bay_Island_Twins", "Bay Prawn (5)"));
        AddEnemy("Kuttler", "kuttler", ("Bay_Island_Twins", "Bay Squid (2)"));
        
        AddEnemy("Groll", "groll", ("Bay_Island_Twins", "Bay Gull Small (4)"));
        AddEnemy("Heavy Groll", "heavy_groll", ("Bay_Island_Twins", "Bay Gull Large"));
        
        AddEnemy("Gust Clam (Ground)", "gust_clam_ground", ("Bay_Island_Clam", "Clam Ground"));
        AddEnemy("Gust Clam (Air)", "gust_clam_air", ("Bay_Island_Clam", "Clam Air"));
        AddEnemy("Clambeast", "clambeast", ("Bay_Island_Clam", "Clam Goomba (5)"),
            postSpawnAction: o => 
                o.LocateMyFSM("Control").GetState("Death").AddAction(() => o.BroadcastEvent("OnDeath")));
        
        AddEnemy("Hook Hermit", "hook_hermit", ("Bay_Island_Test", "Bay Fisher Tall"),
            preloadAction: o => o.GetComponent<tk2dSpriteAnimator>().defaultClipId = 17);
        AddEnemy("Harpoon Hermit", "harpoon_hermit", ("Bay_Island_Test", "Bay Fisher Long"));
        AddEnemy("Winged Hermit", "winged_hermit", ("Bay_Island_Test", "Bay Fisher Fly"));
        
        AddEnemy("Creeping Tokk", "creeping_tokk", 
            ("Bay_Island_Basement", "blue_basement_states/regular/Enemies/Woodtock Child"),
            preloadAction: EnemyFixers.RemoveConstrainPosition);
        AddEnemy("Stalking Tokk", "stalking_tokk", 
            ("Bay_Island_Basement", "blue_basement_states/regular/Enemies/Woodtock Adult (1)"),
            preloadAction: EnemyFixers.RemoveConstrainPosition);
        
        AddEnemy("Plasmified Groll", "plasmified_groll", ("Bay_Island", "Bay Gull Small Blue Variant (1)"));
        AddEnemy("Plasmified Kuttler", "plasmified_kuttler", 
            ("Bay_Island", "Bay Squid BlueBlood"));

        AddEnemy("Scourer Hookswain", "scourer_hookswain", 
            ("Bay_Fort_02", "Fort States/Post Invasion/Bay Pirate Hookshot (3)"));
        AddEnemy("Scourer Rigfly", "scourer_rigfly", 
            ("Bay_Fort_02", "Fort States/Post Invasion/Bay Pirate Hook Fly Variant"));
        AddEnemy("Scourer Cannoneer", "scourer_cannoneer", 
            ("Bay_Fort_02", "Fort States/Post Invasion/Bay Pirate Cannon"));
        AddEnemy("Scourer Breacher", "scourer_breacher",
            ("Bay_Fort_03", "Fort States/Final/Bay Pirate Bomber"),
            preloadAction: o => o.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic);
        AddEnemy("Scourer Pinchclaw", "scourer_pinchclaw", 
            ("Bay_Fort_02", "Fort States/Post Invasion/Bay Pirate Crab"),
            preloadAction: MiscFixers.FixRotation);

        AddEnemy("Scourer Bosun", "scourerer_bosun",
            ("Bay_Fort_08", "Battle Scene/Wave 3/Bay Pirate Hulk"),
            preloadAction: o => o.GetComponent<tk2dSpriteAnimator>().defaultClipId = 6);

        AddEnemy("Dreadclaw", "dreadclaw",
            ("Bay_Cave_11", "Battle Scene/Wave Final/Bay Pirate Hulk Kelp Variant"),
            preloadAction: o =>
            {
                o.transform.Find("Pickup Dummy").gameObject.SetActive(false);
                o.transform.Find("Inspect Region").gameObject.SetActive(false);
            },
            postSpawnAction: EnemyFixers.FixDreadclaw);

        AddEnemy("Greensquib", "greensquib", ("Bay_Cave_06", "Bay Prawn Kelp (1)"));
        AddEnemy("Laola", "laola", ("Bay_Cave_06", "Bay Jelly Tiny (8)"));
        AddEnemy("Laomuu", "laomuu", ("Bay_Cave_06", "Bay Jelly Giant (4)"));

        Categories.Platforming.Add(new PreloadObject("Cart Cannon", "cannon_cart",
            ("Bay_Fort_11", "Pirate_Cannon_Cart Variant"),
            preloadAction: EnemyFixers.RemoveConstrainPosition));
        
        Categories.Platforming.Add(new PreloadObject("Mounted Cannon", "cannon_mounted",
            ("Bay_Fort_06", "Pirate_Cannon_Mounted")));
        
        Categories.Platforming.Add(new PreloadObject("Pirate Ring", "pirate_ring",
            ("Bay_Fort_06", "Bay Fort Rigging Group_Mid/Harpoon Ring Bay"),
            postSpawnAction: MiscFixers.FixRing)
            .WithBroadcasterGroup(BroadcasterGroup.HarpoonRings));
        
        Categories.Platforming.Add(new PreloadObject("Hanging Pirate Ring", "hang_pirate_ring",
            ("Bay_Fort_10", "Harpoon Ring Bay Rope"),
            postSpawnAction: MiscFixers.FixRing)
            .WithBroadcasterGroup(BroadcasterGroup.HarpoonRings));
        
        Categories.Platforming.Add(new PreloadObject("Lure", "fort_lure",
            ("Bay_Fort_10", "Group/Bay Fort Lure Basic")));
        Categories.Platforming.Add(new PreloadObject("Spiked Lure", "fort_lure_spiked",
            ("Bay_Fort_10", "Group/Bay Fort Lure Spiked Variant (2)")));

        Categories.Attacks.Add(new PreloadObject("Plasmalax Dart", "plasmalax_dart",
            ("localpoolprefabspatch_assets_areabay", "Assets/Prefabs/Hornet Enemies/BlueWhale Heatseeker New.prefab"),
            notSceneBundle: true));

        Categories.Attacks.Add(new PreloadObject("Glowing Plasmalax Dart", "plasmalax_dart_glow",
            ("localpoolprefabspatch_assets_areabay", "Assets/Prefabs/Hornet Enemies/BlueWhale Heatseeker New White Variant.prefab"),
            notSceneBundle: true));

        Categories.Attacks.Add(new PreloadObject("Plasmalax Bullet", "plasmalax_bullet",
            ("localpoolprefabspatch_assets_areabay", "Assets/Prefabs/Hornet Enemies/Lifeblood Projectile BlueWhaleBody.prefab"),
            notSceneBundle: true));

        Categories.Attacks.Add(new PreloadObject("Plasmalax Vine Bullet", "plasmalax_vine_bullet",
            ("localpoolprefabspatch_assets_areabay", "Assets/Prefabs/Hornet Enemies/Lifeblood Projectile BlueWhaleVine.prefab"),
            notSceneBundle: true));

        Categories.Attacks.Add(new PreloadObject("Kelp Jelly Bomb", "kelp_jelly_bomb",
            ("localpoolprefabspatch_assets_areabay", "Assets/Prefabs/Hornet Enemies/Bay Kelp Jelly Bomb.prefab"),
            notSceneBundle: true));

        Categories.Attacks.Add(new PreloadObject("Plasmidia Bullet", "plasmidia_bullet",
            ("localpoolprefabspatch_assets_areabay", "Assets/Prefabs/Hornet Enemies/BlueAngel Heatseeker.prefab"),
            preloadAction: o => o.GetComponent<tk2dSpriteAnimator>().defaultClipId = 15,
            notSceneBundle: true));

        Categories.Platforming.Add(new PreloadObject("Barnacle Pod", "barnacle_bounce_pod",
            ("Bay_Island_Pillars", "Barnacle Bounce Pod Appear (7)")));

        Categories.Platforming.Add(new PreloadObject("Bubble Lily", "bubble_plant",
            ("Bay_Cave_06", "bay_bubble_plant (1)")));

        Categories.Attacks.Add(new PreloadObject("Groll Glob", "groll_glob",
            ("localpoolprefabspatch_assets_areabay", "Assets/Prefabs/Hornet Enemies/Bay Gull Glob.prefab"),
            notSceneBundle: true));
        
        Categories.Hazards.Add(new PreloadObject("Saltspore (Single)", "saltspore",
            ("Bay_Island_Twins", "Saltspore_set_duo/Bay_Saltspore0000"))
            .WithRotationGroup(RotationGroup.All));
        Categories.Hazards.Add(new PreloadObject("Saltspore (Duo)", "saltspore_duo",
            ("Bay_Island_Twins", "Saltspore_set_duo"))
            .WithRotationGroup(RotationGroup.All));
        
        var sphere = new GameObject("Gamorga Lightning");
        sphere.SetActive(false);
        Object.DontDestroyOnLoad(sphere);
        PreloadManager.RegisterPreload(new BasicPreload("Bay_Island", "ground lightning blasts/blue island ground lightning",
            o =>
            {
                var vr = Object.Instantiate(o, sphere.transform);
                vr.SetActive(false);
                var constrain = vr.AddComponent<ConstrainPosition>();
                constrain.localSpace = true;
                constrain.constrainX = true;
                constrain.constrainY = true;
                vr.transform.localPosition = Vector3.zero;
            }));
        Categories.Hazards.Add(new CustomObject("Lightning Blast", "gamorga_lightning", sphere,
                sprite: ResourceUtils.LoadSpriteResource("bluering", ppu:22))
            .WithReceiverGroup(ReceiverGroup.Burst));
        
        Categories.Effects.Add(new PreloadObject("Clam Lamp (Side)", "clam_lamp_side",
            ("Bay_Island_Clam", "clam_lamp_side"))
            .WithRotationGroup(RotationGroup.All));
        Categories.Effects.Add(new PreloadObject("Clam Lamp (Front)", "clam_lamp_front",
            ("Bay_Island_Clam", "clam_lamp_front"))
            .WithRotationGroup(RotationGroup.All));
        
        Categories.Effects.Add(new PreloadObject("Lifeblood Butterfly", "lifeblood_butterflies_1",
            ("Bay_Island", "health plant 01 break"))
            .WithRotationGroup(RotationGroup.All));
        Categories.Effects.Add(new PreloadObject("Lifeblood Butterfly Cluster", "lifeblood_butterflies_2",
            ("Bay_Island", "health plant 02 break"))
            .WithRotationGroup(RotationGroup.All));

        AddSolid("Barnacle Platform 1", "barnacle_plat_1",
            ("Bay_Island_Twins", "barnacle_plat_float_small"));
        AddSolid("Barnacle Platform 2", "barnacle_plat_2",
            ("Bay_Island_Twins", "barnacle_plat_float_mid"));
        
        AddSolid("Barnacle Net Platform 1", "barnacle_net_1",
            ("Bay_01", "barncale_net_mini"), uiSprite: ResourceUtils.LoadSpriteResource("barnacle_plat_1"));
        AddSolid("Barnacle Net Platform 2", "barnacle_net_2",
            ("Bay_01", "barncale_net_sway_open"), uiSprite: ResourceUtils.LoadSpriteResource("barnacle_plat_2"));
        AddSolid("Barnacle Net Platform 3", "barnacle_net_3",
            ("Bay_01", "barncale_net_sway_sideopen Variant"),
            preloadAction: o =>
            {
                o.transform.DisableChild(0, 0, 3);
                o.transform.DisableChild(0, 0, 4);
            }, uiSprite: ResourceUtils.LoadSpriteResource("barnacle_plat_3"));

        Categories.Effects.Add(new PreloadObject("Ocean Waves Effect", "ocean_waves",
            ("Bay_Island_Test", "Ocean Parent/Ocean Set Parent/ocean waves"),
            description: "Horizontally infinite",
            uiSprite: ResourceUtils.LoadSpriteResource("ocean_waves"))
            .WithConfigGroup(ConfigGroup.Waves));
        
        AddSolid("Gamorga Platform 1", "gamorga_plat_1", ("Bay_Island", "plat_float_05 (1)"));
        AddSolid("Gamorga Platform 2", "gamorga_plat_2", ("Bay_Island", "plat_float_08"));
        AddSolid("Gamorga Platform 3", "plat_float_06", ("Abandoned_town", "plat_float_06"));
        
        AddSolid("Depths Platform 1", "depths_plat_1", 
            ("Bay_Cave_06", "float plats/barnacle_ship__0030_barnacle_roof (116)"),
            preloadAction: o => o.transform.SetPositionZ(0));
        AddSolid("Depths Platform 2", "depths_plat_2", 
            ("Bay_Cave_06", "float plats/barnacle_ship__0030_barnacle_roof (115)"));
        AddSolid("Depths Platform 3", "depths_plat_3", 
            ("Bay_Cave_06", "float plats/barnacle_ship__0030_barnacle_roof (124)"),
            preloadAction: o => o.transform.SetPositionZ(0));
        
        AddEnemy("Captain Blueblood", "captain_blueblood",
            ("Bay_Treasure_Island", "Boss Scene Control/Boss Scene/Bay Pirate Boss"),
            preloadAction: o => o.GetComponent<tk2dSpriteAnimator>().defaultClipId = 3,
            postSpawnAction: EnemyFixers.FixBlueblood)
            .WithConfigGroup(ConfigGroup.Blueblood);
    }

    private static void AddSpikeObjects()
    {
        SpikeSlashReactionProfile cloverThornsProfile = null;
        PreloadManager.RegisterPreload(new BasicPreload("Clover_18", "Spike Collider",
            o => cloverThornsProfile = o.GetComponent<SpikeSlashReaction>().profile));
        Categories.Hazards.Add(new PreloadObject("Clover Thorns", "clover_spikes",
            ("Clover_18", "Group/Grove_Spike (44)"),
            preloadAction: o =>
            {
                HazardFixers.FixSpikes(o, 
                    new Vector2(0, 2), 
                    new Vector2(0.75f, 2.75f), 
                    new Vector2(2.75f, 1.25f), 
                    new Vector2(2, 0.75f),
                    new Vector2(0, 2));
                o.transform.SetPositionZ(0.6f);
            }, postSpawnAction: o => 
                o.AddComponent<SpikeSlashReaction>().profile = cloverThornsProfile)
            .WithConfigGroup(ConfigGroup.Vines)
            .WithRotationGroup(RotationGroup.All));
        
        Categories.Hazards.Add(new PreloadObject("Coral Spikes", "coral_spikes",
            ("Coral_26", "Coral_Spikes_pin (10)/Coral_extras_01_0005_s3"),
            preloadAction: o =>
            {
                HazardFixers.FixSpikes(o, 
                    new Vector2(0.5f, -1.3f), 
                    new Vector2(-0.5f, -1), 
                    new Vector2(-0.3f, 0.8f), 
                    new Vector2(1.3f, 0.6f), 
                    new Vector2(1.2f, -0.7f),
                    new Vector2(0.5f, -1.3f));
                o.transform.SetPositionZ(0.006f);
            }).WithConfigGroup(ConfigGroup.Vines)
            .WithRotationGroup(RotationGroup.All));
        
        SpikeSlashReactionProfile swampFernProfile = null;
        PreloadManager.RegisterPreload(new BasicPreload("Shadow_02", "Spike Collider (2)",
            o => swampFernProfile = o.GetComponent<SpikeSlashReaction>().profile));
        Categories.Hazards.Add(new PreloadObject("Razor Fern", "bile_spikes",
            ("Shadow_02", "large_red_clump (6)/gloom_red_vines_0013_grass_01 (4)"),
            preloadAction: o =>
            {
                HazardFixers.FixSpikes(o, 
                    new Vector2(-1.1f, 1.5f), 
                    new Vector2(0, 3), 
                    new Vector2(1.3f, 1.8f), 
                    new Vector2(0.9f, 1), 
                    new Vector2(0, 0.5f),
                    new Vector2(-1.1f, 1.5f));
                o.transform.SetPositionZ(0.006f);
            }, postSpawnAction: o =>
            {
                var cc2d = o.AddComponent<CircleCollider2D>();
                o.layer = (int)PhysLayers.SOFT_TERRAIN;
                cc2d.isTrigger = true;
                cc2d.offset = new Vector2(0, 1.5f);
                cc2d.radius = 1;
                o.AddComponent<SpikeSlashReaction>().profile = swampFernProfile;
            }).WithConfigGroup(ConfigGroup.Vines)
            .WithRotationGroup(RotationGroup.All));
        
        SpikeSlashReactionProfile antSpikeProfile = null;
        PreloadManager.RegisterPreload(new BasicPreload("Ant_04", "Spike Collider",
            o => antSpikeProfile = o.GetComponent<SpikeSlashReaction>().profile));
        Categories.Hazards.Add(new PreloadObject("Ant Thorns", "ant_spikes",
            ("Ant_04", "ant_spikes_collected (50)"),
            preloadAction: o =>
            {
                HazardFixers.FixSpikes(o, 
                    new Vector2(-2.8f, 0), 
                    new Vector2(-1.5f, 0.5f), 
                    new Vector2(0, 0), 
                    new Vector2(1.5f, 0.5f),
                    new Vector2(3, 0),
                    new Vector2(3, -1),
                    new Vector2(2, -1.5f),
                    new Vector2(-1.5f, -1.5f),
                    new Vector2(-2.8f, -1),
                    new Vector2(-2.8f, 0));
                o.transform.SetPositionZ(0.006f);
            }, postSpawnAction: o =>
            {
                var bc2d = o.AddComponent<BoxCollider2D>();
                o.layer = (int)PhysLayers.SOFT_TERRAIN;
                bc2d.isTrigger = true;
                bc2d.offset = new Vector2(0, -0.5f);
                bc2d.size = new Vector2(5.8f, 2);
                o.AddComponent<SpikeSlashReaction>().profile = antSpikeProfile;
            }).WithConfigGroup(ConfigGroup.Vines)
            .WithRotationGroup(RotationGroup.All));
        
        SpikeSlashReactionProfile abyssSpikeProfile = null;
        PreloadManager.RegisterPreload(new BasicPreload("Abyss_13", "Abyss_thorn_clump/Spike Collider Vine",
            o => abyssSpikeProfile = o.GetComponent<SpikeSlashReaction>().profile));
        Categories.Hazards.Add(new PreloadObject("Abyss Vines", "abyss_vibes",
            ("Abyss_13", "spike_vine (240)"),
            preloadAction: o =>
            {
                HazardFixers.FixSpikes(o, 
                    new Vector2(-2, 2),
                    new Vector2(0, 2), 
                    new Vector2(1, 1), 
                    new Vector2(2, 0.8f), 
                    new Vector2(3.3f, 0.2f),
                    new Vector2(3.1f, -0.5f),
                    new Vector2(2, -1.8f),
                    new Vector2(0.8f, -2.3f),
                    new Vector2(-0.8f, -1.9f),
                    new Vector2(-1.3f, -1.3f),
                    new Vector2(-3, -0.7f),
                    new Vector2(-3.3f, -0.2f),
                    new Vector2(-3.2f, 0.9f),
                    new Vector2(-2, 2));
                o.transform.SetPositionZ(0.006f);
            }, postSpawnAction: o =>
            {
                var cc2d = o.AddComponent<CircleCollider2D>();
                o.layer = (int)PhysLayers.SOFT_TERRAIN;
                cc2d.isTrigger = true;
                cc2d.radius = 2.75f;
                o.AddComponent<SpikeSlashReaction>().profile = abyssSpikeProfile;
            }).WithConfigGroup(ConfigGroup.Vines)
            .WithRotationGroup(RotationGroup.All));
        
        SpikeSlashReactionProfile shellwoodThornsProfile = null;
        PreloadManager.RegisterPreload(new BasicPreload("Shellwood_26", "Spike Collider (8)",
            o => shellwoodThornsProfile = o.GetComponent<SpikeSlashReaction>().profile));
        Categories.Hazards.Add(MiscObjects.CreateCustomHazard("Shellwood Brambles", "shellwood_thorns",
        [
            new Vector2(-3.272f, -1.265f),
            new Vector2(-3.011f, 0.066f),
            new Vector2(-1.269f, 0.777f),
            new Vector2(0.474f, 1.182f),
            new Vector2(2.553f, 1.113f),
            new Vector2(3.554f, -0.694f),
            new Vector2(0.474f, -1.382f),
            new Vector2(-1.399f, -0.882f),
            new Vector2(-3.272f, -1.265f)
        ], postSpawnAction: o => o.AddComponent<SpikeSlashReaction>().profile = shellwoodThornsProfile)
        .WithRotationGroup(RotationGroup.All));
        
        SpikeSlashReactionProfile surfaceThornsProfile = null;
        PreloadManager.RegisterPreload(new BasicPreload("Cradle_Destroyed_Challenge_01", "Spike Collider (3)",
            o => surfaceThornsProfile = o.GetComponent<SpikeSlashReaction>().profile));
        Categories.Hazards.Add(MiscObjects.CreateCustomHazard("Surface Thorns", "brown_vines",
        [
            new Vector2(-3.672f, -1.265f),
            new Vector2(-2.4f, 0),
            new Vector2(-1.089f, 0.077f),
            new Vector2(0.874f, 1.282f),
            new Vector2(2.353f, 0.813f),
            new Vector2(3.454f, -1.574f)
        ], postSpawnAction: o => o.AddComponent<SpikeSlashReaction>().profile = surfaceThornsProfile)
        .WithRotationGroup(RotationGroup.All));
    }

    private static void AddToolObjects()
    {
        Categories.Attacks.Add(new PreloadObject("Ally Wisp", "hero_wisp_fireball",
            ("localpoolprefabs_assets_shared", "Assets/Prefabs/Heroes/Tools/Hero Wisp Fireball.prefab"),
            notSceneBundle: true,
            postSpawnAction: MiscFixers.FixAllyWisp)
            .WithConfigGroup(ConfigGroup.AllyWisp));
    }

    private static void AddVoltObjects()
    {
        Categories.Hazards.Add(new PreloadObject("Voltbeam", "coral_lightning_rock",
                ("Coral_29", "Zap Worm Lightning (2)"),
                sprite: ResourceUtils.LoadSpriteResource("voltbeam", ppu: 10.75f),
                uiSprite: ResourceUtils.LoadSpriteResource("voltbeam_ui", ppu: 10.75f),
                preloadAction: MiscFixers.FixRotation,
                postSpawnAction: HazardFixers.FixZaprock,
                description: "Works best in small spaces, hitbox is very tall and pink glow extends much further.")
            .WithConfigGroup(ConfigGroup.Zaprock)
            .WithRotationGroup(RotationGroup.All));

        var sphere = new GameObject("Voltring");
        sphere.SetActive(false);
        Object.DontDestroyOnLoad(sphere);
        PreloadManager.RegisterPreload(new BasicPreload("Coral_29", "Boss Scene/Zap Clusters/Cluster 1/Mega Jelly Zap",
            o =>
            {
                var vr = Object.Instantiate(o, sphere.transform);
                var constrain = vr.AddComponent<ConstrainPosition>();
                constrain.localSpace = true;
                constrain.constrainX = true;
                constrain.constrainY = true;
                vr.transform.localPosition = Vector3.zero;
            }));
        Categories.Hazards.Add(new CustomObject("Voltring", "coral_lightning_orb", sphere,
            sprite: ResourceUtils.LoadSpriteResource("voltring", ppu:64))
            .WithReceiverGroup(ReceiverGroup.Burst));
        
        Categories.Hazards.Add(new PreloadObject("Voltgrass", "voltgrass",
            ("Coral_29", "coral_zap_mounds_shortest (10)"),
            uiSprite: ResourceUtils.LoadSpriteResource("voltgrass", ppu:64),
            postSpawnAction: HazardFixers.FixVoltgrass)
            .WithRotationGroup(RotationGroup.All)
            .WithFlipAction((o, f) =>
            {
                if (!f) return;
                o.transform.SetScaleY(-o.transform.GetScaleY());
                o.transform.SetRotation2D(180 - o.transform.GetRotation2D());
            })
            .WithConfigGroup(ConfigGroup.PlayerHazards)).Offset = new Vector3(0.5723f, 1);

        Categories.Attacks.Add(new PreloadObject("Voltbola", "voltvessel_ball",
                ("localpoolprefabs_assets_areaarborium.bundle",
                    "Assets/Prefabs/Hornet Enemies/Lightning Bola Ball Enemy.prefab"),
                description:"Usually already landed by the time the room finishes loading.\n" +
                            "Best used with the Object Spawner.",
                notSceneBundle: true)
            .WithConfigGroup(ConfigGroup.Velocity)
            .WithInputGroup(InputGroup.Velocity)
            .WithReceiverGroup(ReceiverGroup.Velocity));
    }

    private static void AddSandsObjects()
    {
        AddEnemy("Coral Furm", "coral_spike_goomba", ("Coral_24", "Coral Spike Goomba"),
            preloadAction: MiscFixers.AddComponent<EnemyFixers.CoralFurm>)
            .WithConfigGroup(ConfigGroup.Wakeable);
        AddEnemy("Driznit", "coral_conch_shooter", ("Coral_32", "Coral Conch Shooter (1)"),
                preloadAction: EnemyFixers.FixDriznit)
            .WithConfigGroup(ConfigGroup.Wakeable)
            .WithReceiverGroup(ReceiverGroup.Wakeable);
        AddEnemy("Driznarga", "coral_conch_shooter_heavy", ("Coral_24", "Coral Conch Shooter Heavy (1)"));

        Categories.Attacks.Add(new PreloadObject("Conch Bullet", "conch_bullet",
            ("localpoolprefabs_assets_areacoral", "Assets/Prefabs/Conch Projectile.prefab"),
            notSceneBundle: true)
            .WithConfigGroup(ConfigGroup.ConchBullet)
            .WithReceiverGroup(ReceiverGroup.ConchBullet));
        
        Categories.Attacks.Add(new PreloadObject("Heavy Conch Bullet", "heavy_conch_bullet",
            ("localpoolprefabs_assets_areaarboriumareacoralareamemory", "Assets/Prefabs/Conch Projectile Heavy.prefab"),
            notSceneBundle: true)
            .WithConfigGroup(ConfigGroup.ConchBullet)
            .WithReceiverGroup(ReceiverGroup.ConchBullet));

        AddEnemy("Pokenabbin", "pokenabbin", ("Coral_24", "Coral Conch Stabber (1)"),
                preloadAction: EnemyFixers.FixPatroller)
            .WithConfigGroup(ConfigGroup.Patroller);

        AddEnemy("Conchfly", "coral_conch_driller",
            ("Memory_Coral_Tower", "Battle Scenes/Battle Scene Chamber 2/Wave 9/Coral Conch Driller"),
            preloadAction: EnemyFixers.ClearRotation,
            postSpawnAction: EnemyFixers.FixDriller);

        /*AddEnemy("Raging Conchfly", "raging_conchfly",
            ("Coral_27", "Battle Scene/Wave 1/Coral Conch Driller Giant Solo"),
            postSpawnAction: EnemyFixers.FixRagingConchfly);*/

        AddEnemy("Crustcrawler A", "coral_goomba_m",
            ("Memory_Coral_Tower", "Enemy Activator Groups/Enemy Activator Low/Enemy Folder/Coral Goomba M (2)"),
            preloadAction: EnemyFixers.RemoveConstrainPosition).WithRotationGroup(RotationGroup.Four);
        AddEnemy("Crustcrawler B", "coral_goomba_l",
            ("Memory_Coral_Tower", "Enemy Activator Groups/Enemy Activator Low/Enemy Folder/Coral Goomba L"),
            preloadAction: EnemyFixers.RemoveConstrainPosition).WithRotationGroup(RotationGroup.Four);
        AddEnemy("Crustcrag", "coral_goomba_xl",
            ("Arborium_06", "Coral Goomba Large (1)"), postSpawnAction: o =>
            {
                var fsm = o.LocateMyFSM("Behaviour");
                var patrol = fsm.FsmVariables.FindFsmBool("In Patrol Range");
                fsm.GetState("Walk").AddAction(() => { patrol.value = true; }, 5);
            });

        Categories.Interactable.Add(new PreloadObject("Falling Coral Spike",
            "coral_spike_fall", ("Memory_Coral_Tower", "Stalactite Group"),
            preloadAction: o =>
            {
                o.AddComponent<MiscFixers.TriggerActivator>();
                o.transform.GetChild(0).GetChild(4).GetChild(1).gameObject.layer = LayerMask.NameToLayer("Particle");
                for (var i = 1; i <= 7; i++) Object.Destroy(o.transform.GetChild(i).gameObject);
            }).WithConfigGroup(ConfigGroup.CoralSpike));

        Categories.Hazards.Add(new PreloadObject("Coral Crust S", "coral_crust_s",
                ("Arborium_06", "Coral Crust Wall Small"),
                postSpawnAction: o =>
                {
                    foreach (Transform child in o.transform.GetChild(1)) child.gameObject.SetActive(false);
                    HazardFixers.FixCoralCrust(o);
                })
            .WithConfigGroup(ConfigGroup.PersistentBreakable)
            .WithRotationGroup(RotationGroup.All)
            .WithBroadcasterGroup(BroadcasterGroup.PersistentBreakable));
        Categories.Hazards.Add(new PreloadObject("Coral Crust M", "coral_crust_m",
                ("Arborium_06", "Coral Crust Wall Mid (1)"),
                postSpawnAction: o =>
                {
                    foreach (Transform child in o.transform.GetChild(0)) child.gameObject.SetActive(false);
                    HazardFixers.FixCoralCrust(o);
                })
            .WithConfigGroup(ConfigGroup.PersistentBreakable)
            .WithRotationGroup(RotationGroup.All)
            .WithBroadcasterGroup(BroadcasterGroup.PersistentBreakable));
        Categories.Hazards.Add(new PreloadObject("Coral Crust L", "coral_crust_l",
                ("Arborium_06", "Coral Crust Wall Tall (3)"),
                postSpawnAction: o =>
                {
                    o.transform.GetChild(1).gameObject.SetActive(true);
                    foreach (Transform child in o.transform.GetChild(0)) child.gameObject.SetActive(false);
                    HazardFixers.FixCoralCrust(o);
                })
            .WithConfigGroup(ConfigGroup.PersistentBreakable)
            .WithRotationGroup(RotationGroup.All)
            .WithBroadcasterGroup(BroadcasterGroup.PersistentBreakable));

        AddEnemy("Kai", "coral_swimmer_fat",
            ("Memory_Coral_Tower", "Battle Scenes/Battle Scene Chamber 3/Wave 5 - fish1/Coral Swimmer Fat (1)"),
            postSpawnAction: EnemyFixers.FixSpearSpawned);
        AddEnemy("Spinebeak Kai", "coral_poke_swimmer",
            ("Memory_Coral_Tower", "Battle Scenes/Battle Scene Chamber 3/Wave 5 - fish1/Coral Poke Swimmer"),
            postSpawnAction: EnemyFixers.FixSpearSpawned);
        AddEnemy("Steelspine Kai", "coral_spike_swimmer",
            ("Memory_Coral_Tower", "Battle Scenes/Battle Scene Chamber 2/Wave 7b - Fish/Coral Spike Swimmer (1)"),
            postSpawnAction: EnemyFixers.FixSpearSpawned);

        AddEnemy("Karaka", "coral_warrior",
                ("Memory_Coral_Tower", "Battle Scenes/Battle Scene Chamber 2/Wave 2/Coral Warrior (1)"),
                postSpawnAction: EnemyFixers.FixKaraka)
            .WithConfigGroup(ConfigGroup.Karaka).SpritePreview = true;

        AddEnemy("Corrcrust Karaka", "corrcrust_karaka",
            ("Memory_Coral_Tower", "Battle Scenes/Battle Scene Chamber 4/Wave 3/Coral Bubble Brute"),
            postSpawnAction: EnemyFixers.FixCorrcrustKaraka);

        Categories.Attacks.Add(new PreloadObject("Coral Bubble", "coral_bubble",
                ("localpoolprefabs_assets_areacoralareamemory",
                    "Assets/Prefabs/Hornet Enemies/Coral Bubble.prefab"),
                preloadAction: MiscFixers.FixBubble,
                postSpawnAction: o =>
                {
                    var init = o.LocateMyFSM("Control").GetState("Init");
                    init.DisableAction(3);
                    init.DisableAction(4);
                    init.DisableAction(6);
                },
                notSceneBundle: true)
            .WithConfigGroup(ConfigGroup.Bubble)
            .WithInputGroup(InputGroup.Velocity)
            .WithReceiverGroup(ReceiverGroup.Velocity));

        AddEnemy("Karak Gor", "karak_gor",
            ("Memory_Coral_Tower", "Battle Scenes/Battle Scene Chamber 2/Wave 10/Coral Brawler (1)"),
            preloadAction: EnemyFixers.FixKarakGor);

        AddEnemy("Alita", "alita",
            ("Memory_Coral_Tower", "Battle Scenes/Battle Scene Chamber 2/Wave 1/Coral Hunter"),
            postSpawnAction: EnemyFixers.FixAlita);

        AddEnemy("Yuma", "coral_swimmer_small",
            ("Memory_Coral_Tower", "Enemy Activator Groups/Enemy Activator Low/Enemy Folder/Coral Swimmer Small"));
        AddEnemy("Yumama", "coral_big_jellyfish",
            ("Memory_Coral_Tower",
                "Battle Scenes/Battle Scene Chamber 3/Wave 15b - double jellyfish/Coral Big Jellyfish"),
            postSpawnAction: EnemyFixers.FixYumama)
            .WithConfigGroup(ConfigGroup.Yumama);

        AddEnemy("Kakri", "coral_flyer",
            ("Memory_Coral_Tower", "Battle Scenes/Battle Scene Chamber 1/Wave 5/Coral Flyer"),
            postSpawnAction: EnemyFixers.FixSpearSpawned);
        AddEnemy("Yago", "coral_flyer_throw",
            ("Memory_Coral_Tower", "Battle Scenes/Battle Scene Chamber 3/Wave 2b/Coral Flyer Throw"),
            postSpawnAction: EnemyFixers.FixSpearSpawned);

        Categories.Interactable.Add(new PreloadObject("Coral Nut", "coral_crust_tree_activator",
                ("Coral_24", "coral_crust_tree (5)/Coral Crust Tree Activator"),
                preloadAction: InteractableFixers.FixCoralNut,
                postSpawnAction: InteractableFixers.FixActivator)
            .WithBroadcasterGroup(BroadcasterGroup.ActiveDeactivatable)
            .WithConfigGroup(ConfigGroup.CoralNut)
            .WithRotationGroup(RotationGroup.Eight));

        Categories.Effects.Add(new PreloadObject("Coral Branch", "coral_crust_tree_branch",
                ("Coral_24", "coral_crust_tree (9)/BG Activate Parent/Branch 1/Coral Crust Tree Branch"))
            .WithReceiverGroup(ReceiverGroup.Activatable)
            .WithConfigGroup(ConfigGroup.CoralBranch)
            .WithRotationGroup(RotationGroup.All)).SpritePreview = true;

        Categories.Hazards.Add(new PreloadObject("Coral Spike S", "stomp_spire",
                ("Memory_Coral_Tower", "Battle Scenes/Battle Scene Chamber 2/Wave 10/Coral Brawler (1)/Stomp Spire L"),
                description: "This spike starts hidden, the 'Activate' trigger will\n" +
                             "cause the spike to come out of the ground.",
                postSpawnAction: HazardFixers.FixCoralSpike)
            .WithReceiverGroup(ReceiverGroup.CoralSpike)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable)
            .WithRotationGroup(RotationGroup.Eight)).SpritePreview = true;

        Categories.Hazards.Add(new PreloadObject("Coral Spike L", "coral_spike",
                ("Memory_Coral_Tower", "Boss Scene/Roar Spikes/Spike Holder 1/Coral Spike"),
                description: "This spike starts hidden, the 'Activate' trigger will\n" +
                             "cause the spike to come out of the ground.",
                postSpawnAction: HazardFixers.FixCoralSpike)
            .WithReceiverGroup(ReceiverGroup.CoralSpike)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable)
            .WithRotationGroup(RotationGroup.Eight)).SpritePreview = true;

        Categories.Platforming.Add(new PreloadObject("Red Coral Spike", "red_coral_spike",
                ("Coral_24", "coral_crust_tree (5)/Interactive Activate Parent/Branch 1/Coral Crust Tree Spike Red"),
                preloadAction: MiscFixers.FixCoral).WithConfigGroup(ConfigGroup.Coral))
            .WithReceiverGroup(ReceiverGroup.Activatable).WithRotationGroup(RotationGroup.All);
        Categories.Platforming.Add(new PreloadObject("Grey Coral Spike", "grey_coral_spike",
                ("Coral_24", "coral_crust_tree (10)/Interactive Activate Parent/Branch 1/Coral Crust Tree Spike Grey"),
                preloadAction: MiscFixers.FixCoral).WithConfigGroup(ConfigGroup.Coral)
            .WithReceiverGroup(ReceiverGroup.Activatable).WithRotationGroup(RotationGroup.All));
        Categories.Platforming.Add(new PreloadObject("Growing Coral Platform 1", "small_grey_coral_plat",
                ("Coral_24",
                    "coral_crust_tree (5)/Interactive Activate Parent/Branch 1/Coral Crust Tree Plat Small Grey"),
                preloadAction: MiscFixers.FixCoral).WithConfigGroup(ConfigGroup.Coral)
            .WithReceiverGroup(ReceiverGroup.Activatable).WithRotationGroup(RotationGroup.Four));
        Categories.Platforming.Add(new PreloadObject("Growing Coral Platform 2", "small_red_coral_plat",
                ("Coral_24",
                    "coral_crust_tree (7)/Interactive Activate Parent/Branch 1/Coral Crust Tree Plat Small Red"),
                preloadAction: MiscFixers.FixCoral).WithConfigGroup(ConfigGroup.Coral)
            .WithReceiverGroup(ReceiverGroup.Activatable).WithRotationGroup(RotationGroup.Four));
        Categories.Platforming.Add(new PreloadObject("Growing Coral Platform 3", "mid_red_coral_plat",
                ("Coral_24", "coral_crust_tree (5)/Interactive Activate Parent/Branch 1/Coral Crust Tree Plat Mid Red"),
                preloadAction: MiscFixers.FixCoral).WithConfigGroup(ConfigGroup.Coral)
            .WithReceiverGroup(ReceiverGroup.Activatable).WithRotationGroup(RotationGroup.Four));
        Categories.Platforming.Add(new PreloadObject("Growing Coral Platform 4", "large_red_coral_plat",
                ("Memory_Coral_Tower",
                    "Battle Scenes/Battle Scene Chamber 4/Platform Set B/Interactive Activate Parent/Branch 1/Coral Crust Tree Plat Large"),
                preloadAction: MiscFixers.FixCoral).WithConfigGroup(ConfigGroup.Coral)
            .WithReceiverGroup(ReceiverGroup.Activatable).WithRotationGroup(RotationGroup.Four));

        Categories.Interactable.Add(new PreloadObject("Coral Gate", "coral_gate",
            ("Memory_Coral_Tower", "Battle Scenes/Battle Scene Chamber 4/Gates/Battle Gate Coral"),
            preloadAction: o =>
            {
                o.transform.GetChild(4).gameObject.RemoveComponent<BoxCollider2D>();
                var bc2d = o.GetComponent<BoxCollider2D>();
                bc2d.offset = new Vector2(-0.7f, 0.32f);
                bc2d.size = new Vector2(3.25f, 6.5f);
            }, postSpawnAction: o =>
            {
                var fsm = o.GetComponent<PlayMakerFSM>(); 
                fsm.FsmVariables.FindFsmBool("Stay Closed").Value = false;
                fsm.GetState("Blast Open").AddAction(() => fsm.SetState("Opened"));
                fsm.GetState("Open Antic").AddAction(() => o.transform.GetChild(5).gameObject.SetActive(false), 0);
            })
            .WithRotationGroup(RotationGroup.Four)
            .WithConfigGroup(ConfigGroup.CloseableGates)
            .WithReceiverGroup(ReceiverGroup.BattleGate));

        AddSolid("Coral Platform 1", "coral_plat_float", ("Coral_24", "Coral_plat_float_green_medium (1)"));

        AddEnemy("Watcher at the Edge", "watcher", ("Coral_39", "Coral Warrior Grey"),
                postSpawnAction: EnemyFixers.FixWatcher)
            .WithConfigGroup(ConfigGroup.Watcher)
            .WithReceiverGroup(ReceiverGroup.Wakeable)
            .WithBroadcasterGroup(BroadcasterGroup.Bosses);

        AddEnemy("Crust King Khann", "crust_king", ("Memory_Coral_Tower", "Boss Scene/Coral King"),
                preloadAction: o => o.GetComponent<MeshRenderer>().enabled = true,
                postSpawnAction: EnemyFixers.FixKhann)
            .WithConfigGroup(ConfigGroup.Bosses)
            .WithBroadcasterGroup(BroadcasterGroup.Bosses);

        Categories.Misc.Add(new PreloadObject("Karaka Statue", "karaka_statue",
                ("Coral_Tower_01", "Coral_Warrior_break"), postSpawnAction: MiscFixers.FixBreakable)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));
    }

    private static void AddRoadObjects()
    {
        Categories.Interactable.Add(new PreloadObject("One Way Wall", "one_way_sinners",
            ("Dust_11", "One Way Wall (1)"))
            .WithConfigGroup(ConfigGroup.PersistentBreakable)
            .WithRotationGroup(RotationGroup.Four));
        
        AddEnemy("Muckroach", "dustroach", ("Dust_05", "Dustroach"));
        AddEnemy("Slubberlug", "dustroach_pollywog",
            ("Shadow_13", "Dustroach Pollywog Control/Dustroach Pollywog Pool/Dustroach Pollywog"),
            postSpawnAction: EnemyFixers.FixSlubberlug);
        
        Categories.Attacks.Add(new PreloadObject("Caltrop", "caltrop",
                ("localpoolprefabs_assets_areadust.bundle", 
                    "Assets/Prefabs/Hornet Enemies/Caltrop.prefab"),
                description:"Usually already landed by the time the room finishes loading.\n" +
                            "Best used with the Object Spawner.",
                notSceneBundle: true)
            .WithConfigGroup(ConfigGroup.Velocity)
            .WithInputGroup(InputGroup.Velocity)
            .WithReceiverGroup(ReceiverGroup.Velocity));
        
        Categories.Attacks.Add(new PreloadObject("Caltrop Bola", "caltrop_ball",
                ("localpoolprefabs_assets_areadust.bundle", 
                    "Assets/Prefabs/Hornet Enemies/Caltrop Ball.prefab"),
                description:"Usually already landed by the time the room finishes loading.\n" +
                            "Best used with the Object Spawner.",
                notSceneBundle: true)
            .WithConfigGroup(ConfigGroup.Velocity)
            .WithInputGroup(InputGroup.Velocity)
            .WithReceiverGroup(ReceiverGroup.Velocity));
        
        AddEnemy("Roachcatcher", "roachcatcher", ("Dust_02", "Roachfeeder Short"));
        AddEnemy("Roachfeeder", "roachfeeder",
            ("Dust_02", "Black Thread States Thread Only Variant/Normal World/Roachfeeder Tall"),
            preloadAction: o => o.LocateMyFSM("FSM").enabled = false)
            ;
        AddEnemy("Roachkeeper", "roachkeeper",
            ("Dust_05", "Roachkeeper"));

        AddSolid("Swinging Cage 1", "sinner_cage_1",
            ("Dust_02", "cage_mid_small_longer_sway (3)"),
            uiSprite: ResourceUtils.LoadSpriteResource("cage_plat_1"));
        AddSolid("Swinging Cage 2", "sinner_cage_2",
            ("Dust_Maze_01", "Mist Maze Controller/Level Set/Safe/cage_mid_small_long_sway (2)"),
            uiSprite: ResourceUtils.LoadSpriteResource("cage_plat_2"));
        AddSolid("Swinging Cage 3", "sinner_cage_3",
            ("Dust_02", "cage_mid_small_sway"),
            uiSprite: ResourceUtils.LoadSpriteResource("cage_plat_3"));
        
        Categories.Platforming.Add(new PreloadObject("Falling Cage", "sinner_cage_fall",
            ("Dust_Maze_01", "Mist Maze Controller/Level Set/Break L/cage_mid_small_long_sway drop"),
            uiSprite: ResourceUtils.LoadSpriteResource("cage_plat_fall")));

        Categories.Hazards.Add(new PreloadObject("Spike Pendulum", "spike_pendulum",
            ("Dust_Maze_01", "Spike Pendulum Hanging (8)")));

        Categories.Interactable.Add(new PreloadObject("Temporary Gate", "greymoor_flip_bridge",
                ("Dust_02", "greymoor_flip_bridge (1)"),
                postSpawnAction: o =>
                {
                    var trapdoor = o.GetComponent<Trapdoor>();
                    trapdoor.OnOpen.AddListener(() => o.BroadcastEvent("OnOpen"));
                    trapdoor.OnClose.AddListener(() => o.BroadcastEvent("OnClose"));
                })
            .WithRotationGroup(RotationGroup.Four)
            .WithBroadcasterGroup(BroadcasterGroup.TempGate));

        Categories.Interactable.Add(new PreloadObject("Gong", "gong",
                ("Dust_Chef", "Battle Parent/Kitchen Pipe Gong/kitchen_string_offset/kitchen_string"), 
                postSpawnAction: InteractableFixers.FixGong)
            .WithBroadcasterGroup(BroadcasterGroup.Activatable)).SpritePreview = true;
        
        AddEnemy("Roachserver", "roachserver",
            ("Dust_Chef", "Battle Parent/Battle Scene/Wave 1/Roachkeeper Chef Tiny"),
            preloadAction: o => o.transform.SetPositionZ(0.006f),
            postSpawnAction: EnemyFixers.FixRoachserver);

        Categories.Attacks.Add(new PreloadObject("Maggot Blob", "chef_blob",
                ("localpoolprefabs_assets_areadust.bundle", "Assets/Prefabs/Hornet Enemies/Chef Maggot Blob.prefab"),
                description:"Usually already landed by the time the room finishes loading.\n" +
                            "Best used with the Object Spawner.",
                notSceneBundle: true, postSpawnAction: HazardFixers.FixMaggotBlob)
            .WithConfigGroup(ConfigGroup.Velocity)
            .WithInputGroup(InputGroup.Velocity)
            .WithReceiverGroup(ReceiverGroup.Velocity));

        Categories.Misc.Add(new PreloadObject("Silkeater Cocoon", "silkeater",
            ("Dust_11", "Steel Soul States/Regular/NPC Control/Large Cocoon 1"),
            preloadAction: MiscFixers.FixSilkeaterCocoon)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));

        Categories.Misc.Add(new PreloadObject("Hanging Silkeater Cocoon", "silkeater_hang",
            ("Coral_37", "Room_States/Normal/Silk Grub Large Cocoon"),
            preloadAction: MiscFixers.FixSilkeaterCocoon)
            .WithBroadcasterGroup(BroadcasterGroup.PersistentBreakable)
            .WithConfigGroup(ConfigGroup.PersistentBreakable));

        Categories.Misc.Add(new PreloadObject("Tiny Hanging Silkeater Cocoon", "silkeater_s_hang",
            ("Coral_37", "Room_States/Normal/Silk Grub Small Cocoon 2"),
            preloadAction: MiscFixers.FixSilkeaterCocoon)
            .WithBroadcasterGroup(BroadcasterGroup.PersistentBreakable)
            .WithConfigGroup(ConfigGroup.PersistentBreakable));

        AddEnemy("Disgraced Chef Lugoli", "disgraced_chef",
            ("Dust_Chef", "Battle Parent/Battle Scene/Wave 2/Roachkeeper Chef (1)"),
            postSpawnAction: EnemyFixers.FixLugoli)
            .WithBroadcasterGroup(BroadcasterGroup.Lugoli)
            .WithConfigGroup(ConfigGroup.Bosses);
    }

    private static void AddUnderworksObjects()
    {
        Categories.Npcs.Add(new PreloadObject("Twelfth Architect NPC", "twelfth_architect",
                ("Under_17", "Architect Scene/Chair/pillar E/pillar D/pillar C/pillar B/pillar A/seat/Architect NPC"),
                preloadAction: MiscFixers.FixArchitect)
            .WithConfigGroup(ConfigGroup.Npcs)
            .WithBroadcasterGroup(BroadcasterGroup.Npcs));
        
        Categories.Platforming.Add(new PreloadObject("Crumbling Rocks 2", "lava_crumble_plat_b",
            ("Under_19", "lava_crumble_plat"))
            .WithConfigGroup(ConfigGroup.CrumblePlat)).SpritePreview = true;

        AddEnemy("Cogwork Underfly", "understore_auto", ("Under_19", "Understore Automaton"),
            postSpawnAction: o =>
            {
                o.GetComponent<HealthManager>().hasSpecialDeath = false;
                o.LocateMyFSM("Control").fsm.globalTransitions = [];
            });
        AddEnemy("Cogwork Hauler", "understore_auto_ex", 
            ("Under_19", "Understore Automaton EX (9)"));
        
        AddEnemy("Undersweep", "undersweep", ("Under_19", "Pilgrim Staff Understore"));
        AddEnemy("Underscrub", "underscrub", ("Under_19", "Pilgrim 03 Understore (1)"),
            postSpawnAction: o =>
            {
                var fsm = o.LocateMyFSM("pilgrim_behaviour").fsm;
                fsm.globalTransitions = fsm.globalTransitions.Where(i => i.EventName != "DORMANT").ToArray();
            });
        AddEnemy("Underloft", "undercrank", ("Under_19b", "Understore Thrower"));
        
        AddEnemy("Underworker", "underworker", ("Under_10", "Battle Scene/Wave 1/Understore Small"));
        
        AddEnemy("Underpoke", "underpoke", ("Under_10", "Battle Scene/Wave 2/Understore Poker"),
            preloadAction: EnemyFixers.FixUnderworksArenaEnemy);
        AddEnemy("Undercrank", "understore_heavy", ("Under_10", "Battle Scene/Wave 6/Understore Heavy (1)"),
            preloadAction: EnemyFixers.FixUndercrank);

        AddEnemy("Drapemite", "drapemite", ("Slab_15", "Mite Heavy (1)"));
        AddEnemy("Giant Drapemite", "giant_drapemite", ("Hang_10", "Understore Mite Giant"),
            preloadAction: EnemyFixers.RemoveConstrainPosition);
        
        AddEnemy("Drapefly", "drapefly", ("Hang_10", "Citadel Bat"));
        AddEnemy("Drapelord", "drapelord",
            ("Arborium_11", "Merchant Quest Parent/Quest Active/Battle Scene/Wave 1/Citadel Bat Large"));

        Categories.Hazards.Add(new PreloadObject("Steam Vent", "steam_vent",
                ("Under_07", "steam_vent_short (3)"))
            .WithRotationGroup(RotationGroup.Four));
        
        Categories.Interactable.Add(new PreloadObject("Steam Gate", "steam_gate",
            ("Under_07", "Battle Scene/Gates/steam_vent_short (2)"),
            preloadAction: o => o.transform.GetChild(11).gameObject.SetActive(false))
            .WithConfigGroup(ConfigGroup.CloseableGates)
            .WithReceiverGroup(ReceiverGroup.BattleGate));

        Categories.Hazards.Add(new PreloadObject("Spiked Grey Cog", "spike_cog_4",
                ("Under_05", "cog_05_shortcut/before/blocking cogs/Spike Cog 3"), 
                preloadAction: HazardFixers.FixUnderworksCog)
            .WithConfigGroup(ConfigGroup.Cogs));
        Categories.Hazards.Add(new PreloadObject("Spiked Gold Cog", "spike_cog_5", 
                ("Under_05", "cog_05_shortcut/before/blocking cogs/Spike Cog 2"), 
                preloadAction: HazardFixers.FixUnderworksCog)
            .WithConfigGroup(ConfigGroup.Cogs));

        Categories.Platforming.Add(new PreloadObject("Grind Platform", "grind_plat",
            ("Under_06", "Grind Plat Control/Understore Grind Plat (1)"),
            postSpawnAction: MiscFixers.FixGrindPlat)
            .WithConfigGroup(ConfigGroup.GrindPlat));

        Categories.Hazards.Add(new PreloadObject("Junk Pipe", "junk_pipe",
            ("Under_06", "understore_junk_pipe"),
            preloadAction: HazardFixers.FixJunkPipe,
            postSpawnAction: HazardFixers.FixJunkPipePostSpawn)
            .WithConfigGroup(ConfigGroup.JunkPipe));

        Categories.Npcs.Add(new PreloadObject("Loam NPC", "loam_npc",
            ("Under_03d", "Black Thread States/Normal World/Understore Large Worker"),
            preloadAction: MiscFixers.FixLoam)
            .WithConfigGroup(ConfigGroup.Npcs)
            .WithBroadcasterGroup(BroadcasterGroup.Npcs)
            .WithFlipAction(MiscFixers.FlipBasicNpc));
        
        typeof(HeroTreadmill).Hook(nameof(HeroTreadmill.OnBeforeHeroConveyor),
            (Action<HeroTreadmill, Vector2> orig, HeroTreadmill self, Vector2 velocity) =>
            {
                if (!self) return;
                orig(self, velocity);
            });
        Categories.Platforming.Add(new PreloadObject("Treadmill", "treadmill",
            ("Under_03d", "Black Thread States/Normal World/Hero Treadmill"),
            preloadAction: o => o.transform.GetChild(0).gameObject.SetActive(false),
            uiSprite: ResourceUtils.LoadSpriteResource("treadmill", ppu: 56),
            description: "If the Override Speed is set, the Treadmill will move at a\n" +
                         "constant speed instead of matching the player.")
            .WithFlipAction((o, f) =>
            {
                if (f)
                {
                    o.transform.SetScaleX(-o.transform.GetScaleX());
                    var ht = o.GetComponent<HeroTreadmill>();
                    var iht = o.AddComponent<InverseHeroTreadmill>();
                    foreach (var field in typeof(HeroTreadmill)
                                 .GetFields(BindingFlags.NonPublic | BindingFlags.Instance))
                    {
                        typeof(InverseHeroTreadmill)
                            .GetField(field.Name, BindingFlags.NonPublic | BindingFlags.Instance)!
                            .SetValue(iht, field.GetValue(ht));
                    }
                    Object.Destroy(ht);
                }
            })
            .WithRotationGroup(RotationGroup.Three)
            .WithRotateAction((o, r) =>
            {
                o.transform.SetRotation2D(r);
                o.GetComponentInChildren<ConveyorBelt>().vertical = r % 180 != 0;
            })
            .WithConfigGroup(ConfigGroup.Treadmill));
        AddSolid("Underworks Platform 1", "under_plat_1", ("Under_05", "dock_metal_grate_floor_set (1)"),
            preloadAction: MiscFixers.FocusFirstChild);

        AddSolid("Underworks Platform 2", "under_plat_2",
            ("Under_05", "Barrel Plat Lift"), 
            uiSprite: ResourceUtils.LoadSpriteResource("under_plat_2"),
            preloadAction: MiscFixers.DisableLift);

        AddSolid("Underworks Platform 3", "under_plat_3",
            ("Under_05", "Barrel Plat Lift Thin"), 
            uiSprite: ResourceUtils.LoadSpriteResource("under_plat_3"),
            preloadAction: MiscFixers.DisableLift);
    }
    
    private static void AddCitadelObjects()
    {
        AddEnemy("Choir Pouncer", "pilgrim_01_song",
            ("Song_11", "Black Thread States Thread Only Variant/Normal World/Pilgrim 01 Song"));
        AddEnemy("Choir Hornhead", "pilgrim_02_song", ("Song_11", "Pilgrim 02 Song"));
        AddEnemy("Choristor", "choristor", 
            ("localpoolprefabs_assets_areasong.bundle", "Assets/Prefabs/Hornet Enemies/Song Pilgrim 03.prefab"),
            notSceneBundle: true,
            preloadAction: EnemyFixers.FixChoristor);
        
        AddEnemy("Envoy", "envoy", ("Song_17", "March Group Control/March Group R/Song Pilgrim 01"),
            preloadAction: o => o.LocateMyFSM("call_handmaiden").enabled = false);
        AddEnemy("Choir Flyer", "choir_flyer", ("Song_11", "Pilgrim 04 Song (2)"),
                preloadAction:EnemyFixers.FixPatroller)
            .WithConfigGroup(ConfigGroup.Patroller);
        
        AddEnemy("Choir Bellbearer", "pilgrim_03_song", ("Hang_04_boss", "Battle Scene/Wave 3/Pilgrim 03 Song"),
            postSpawnAction: EnemyFixers.FixForumEnemy);
        
        AddEnemy("Choir Clapper", "heavy_sentry", 
            ("Hang_04_boss", "Battle Scene/Wave 8 - Heavy Sentry/Song Heavy Sentry"),
            postSpawnAction: MiscFixers.FixChoirClapper);
        
        var choirBombS = new GameObject("[Architect] Choir Bomb S");
        choirBombS.SetActive(false);
        Object.DontDestroyOnLoad(choirBombS);
        var bombS = Categories.Attacks.Add(new CustomObject("Rune Bomb S", "choir_bomb_s", choirBombS,
                description:"Appears when the 'Activate' trigger is run.",
            sprite: ResourceUtils.LoadSpriteResource("rune_bomb_small", ppu:64))
            .WithReceiverGroup(ReceiverGroup.RuneBomb)
            .WithFlipAction((o, f) =>
            {
                if (!f) return;
                if (o.GetComponent<MiscFixers.PreviewState>()) o.transform.SetScaleX(-o.transform.GetScaleX());
                else o.transform.SetScaleY(-o.transform.GetScaleY());
            })
            .WithRotationGroup(RotationGroup.All));

        var choirBombL = new GameObject("[Architect] Choir Bomb L");
        choirBombL.SetActive(false);
        Object.DontDestroyOnLoad(choirBombL);
        var bombL = Categories.Attacks.Add(new CustomObject("Rune Bomb L", "choir_bomb_l", choirBombL,
                description:"Appears when the 'Activate' trigger is run.",
            sprite: ResourceUtils.LoadSpriteResource("rune_slam_large", ppu:50))
            .WithReceiverGroup(ReceiverGroup.RuneBomb)
            .WithFlipAction((o, f) =>
            {
                if (!f) return;
                if (o.GetComponent<MiscFixers.PreviewState>()) o.transform.SetScaleX(-o.transform.GetScaleX());
                else o.transform.SetScaleY(-o.transform.GetScaleY());
            })
            .WithRotationGroup(RotationGroup.All));
        
        Categories.Attacks.Add(new PreloadObject("Trobbinado", "trobbio_tornado",
            ("localpoolprefabs_assets_trobbio", "Assets/Prefabs/Hornet Bosses/Trobbio Tornado.prefab"), 
            notSceneBundle: true));
        
        Categories.Attacks.Add(new PreloadObject("Tormented Trobbinado", "t_trobbio_tornado",
            ("localpoolprefabs_assets_arealibrary", "Assets/Prefabs/Hornet Bosses/Tormented Trobbio Tornado.prefab"),
            preloadAction: o =>
            {
                var anim = o.GetComponent<tk2dSpriteAnimator>();
                anim.defaultClipId = anim.GetClipIdByName("Tornado Projectile");
            },
        notSceneBundle: true));

        /*
        Categories.Attacks.Add(new PreloadObject("Trobbiflare", "trobbio_flare",
            ("Library_13", "Grand Stage Scene/Boss Scene Trobbio/Flare Glitter/Flare Glitter 1")));

        Categories.Attacks.Add(new PreloadObject("Tormented Trobbiflare", "t_trobbio_flare",
            ("Library_13", "Grand Stage Scene/Boss Scene TormentedTrobbio/Flare Glitter/Flare Glitter 1")));
*/
        Categories.Attacks.Add(new PreloadObject("Trobbiwork", "trobbio_firework",
            ("Library_13", "Grand Stage Scene/Boss Scene Trobbio/Trapdoor Bursts/Bursts/Burst A"),
            preloadAction: MiscFixers.FixTrobbiwork,
            uiSprite: ResourceUtils.LoadSpriteResource("trapdoor", ppu:80))
            .WithReceiverGroup(ReceiverGroup.Trobbiwork));

        Categories.Attacks.Add(new PreloadObject("Tormented Trobbiwork", "t_trobbio_firework",
            ("Library_13", "Grand Stage Scene/Boss Scene TormentedTrobbio/Trapdoor Bursts/Bursts/Burst A"),
            preloadAction: MiscFixers.FixTrobbiwork,
            uiSprite: ResourceUtils.LoadSpriteResource("trapdoor", ppu:80))
            .WithReceiverGroup(ReceiverGroup.Trobbiwork));
        
        Categories.Attacks.Add(new PreloadObject("Trobbibomb", "trobbio_bomb",
            ("localpoolprefabs_assets_trobbio", "Assets/Prefabs/Hornet Bosses/Trobbio Bomb.prefab"),
            description: "Usually already landed by the time the room finishes loading.\n" +
                         "Best used with the Object Spawner.",
            notSceneBundle: true, 
            postSpawnAction: HazardFixers.FixTrobbioBomb)
            .WithRotateAction((o, r) => 
                o.LocateMyFSM("Control").FsmVariables.FindFsmFloat("Rotation").Value = r)
            .WithConfigGroup(ConfigGroup.Velocity)
            .WithInputGroup(InputGroup.Velocity)
            .WithReceiverGroup(ReceiverGroup.Velocity));
        
        Categories.Attacks.Add(new PreloadObject("Tormented Trobbibomb", "t_trobbio_bomb",
            ("localpoolprefabs_assets_arealibrary", "Assets/Prefabs/Hornet Bosses/Trobbio Cross Bomb.prefab"), 
            description: "Usually already landed by the time the room finishes loading.\n" +
                         "Best used with the Object Spawner.",
            notSceneBundle: true, 
            postSpawnAction: HazardFixers.FixTrobbioCrossBomb)
            .WithRotateAction((o, r) => 
                o.LocateMyFSM("Control").FsmVariables.FindFsmFloat("Rotation").Value = r)
            .WithConfigGroup(ConfigGroup.Velocity)
            .WithInputGroup(InputGroup.Velocity)
            .WithReceiverGroup(ReceiverGroup.Velocity));
        
        AddEnemy("Trobbio", "trobbio",
            ("Library_13", "Grand Stage Scene/Boss Scene Trobbio/Trobbio"),
            postSpawnAction: EnemyFixers.FixRegularTrobbio)
            .WithConfigGroup(ConfigGroup.Slowdown);

        AddEnemy("Tormented Trobbio", "tormented_trobbio",
            ("Library_13", "Grand Stage Scene/Boss Scene TormentedTrobbio/Tormented Trobbio"),
            postSpawnAction: EnemyFixers.FixTormentedTrobbio)
            .WithConfigGroup(ConfigGroup.Slowdown);
        
        PreloadManager.RegisterPreload(new BasicPreload(
            "localpoolprefabs_assets_areahang.bundle", 
            "Assets/Prefabs/Hornet Enemies/rune bomb small.prefab", o =>
            {
                var was = o.activeSelf;
                o.SetActive(false);
                var o2 = Object.Instantiate(o, choirBombS.transform);
                if (was) o.SetActive(true);
                bombS.Offset = o2.transform.GetChild(1).transform.localPosition;
        }, notSceneBundle: true));
        PreloadManager.RegisterPreload(new BasicPreload(
            "localpoolprefabs_assets_areahang.bundle", 
            "Assets/Prefabs/Hornet Enemies/rune slam.prefab", o =>
        {
            var was = o.activeSelf;
            o.SetActive(false);
            var o2 = Object.Instantiate(o, choirBombL.transform);
            if (was) o.SetActive(true);
            bombL.Offset = o2.transform.GetChild(1).transform.localPosition;
        }, notSceneBundle: true));

        AddEnemy("Minister", "song_admin", 
            ("Hang_04_boss", "Battle Scene/Wave 5 - Song Admins/Song Administrator"), 
            postSpawnAction:EnemyFixers.FixMinister);
        
        AddEnemy("Maestro", "song_maestro", 
            ("Hang_04_boss", "Battle Scene/Wave 13 - Maestro/Song Pilgrim Maestro"),
            postSpawnAction: MiscFixers.AddComponent<EnemyFixers.Maestro>)
            .WithConfigGroup(ConfigGroup.FlyIn);
        
        AddEnemy("Choir Elder", "pilgrim_stomper_song", ("Song_11", "Pilgrim Stomper Song"));

        AddEnemy("Reed", "song_reed",
            ("Hang_04_boss", "Battle Scene/Wave 1/Song Reed"),
            postSpawnAction: EnemyFixers.FixForumEnemy);
        AddEnemy("Grand Reed", "song_reed_grand",
            ("Hang_07", "Black Thread States/Normal World/Unscaler/Song Reed Grand (1)"),
            preloadAction: EnemyFixers.FixGrandReed,
            postSpawnAction: o => o.LocateMyFSM("Control").GetState("Init").DisableAction(3))
            .WithConfigGroup(ConfigGroup.Wakeable)
            .WithReceiverGroup(ReceiverGroup.Wakeable);
        
        var sphere = new GameObject("Thread Storm");
        sphere.SetActive(false);
        Object.DontDestroyOnLoad(sphere);
        PreloadManager.RegisterPreload(new BasicPreload("Song_25", 
            "Black Thread States/Normal World/Song Reed Grand (2)/grand_reed_spell_sphere",
            o =>
            {
                Object.Instantiate(o, sphere.transform).transform.localPosition = new Vector3(0, 2);
            }));
        Categories.Attacks.Add(new CustomObject("Thread Storm", "thread_storm", sphere,
                sprite: ResourceUtils.LoadSpriteResource("thread_storm", ppu:40))
            .WithReceiverGroup(ReceiverGroup.Burst));

        AddEnemy("Clawmaiden", "clawmaiden",
            ("localpoolprefabs_assets_areahangareasong.bundle", "Assets/Prefabs/Hornet Enemies/Song Handmaiden.prefab"),
            postSpawnAction: EnemyFixers.FixClawmaiden,
            notSceneBundle: true)
            .WithConfigGroup(ConfigGroup.Clawmaiden)
            .Offset = Vector3.zero;
        
        /*Categories.Interactable.Add(new PreloadObject("Docks Lift", "bone_carriage",
                ("Bone_16", "lift"),
                preloadAction: InteractableFixers.FixBoneCarriage,
                postSpawnAction: o =>
                {
                    var bc = o.GetComponentInChildren<InteractableFixers.BoneCarriage>(true);
                    if (bc.isAPreview)
                    {
                        Object.Destroy(bc.ml);
                        Object.Destroy(bc);
                    }
                    else
                    {
                        bc.startPos = o.transform.position;
                        o.transform.GetChild(0).name = o.name + " Lift";
                    }
                })
            .WithConfigGroup(ConfigGroup.DocksLift));*/
        
        Categories.Interactable.Add(new PreloadObject("Dial Door", "dial_door",
                ("Song_20b", "Dial Door Bridge"),
                uiSprite: ResourceUtils.LoadSpriteResource("cog_door", ppu:64),
                preloadAction: InteractableFixers.FixDialDoor)
            .WithRotateAction(InteractableFixers.FixDialDoorRot)
            .WithReceiverGroup(ReceiverGroup.DialDoor)
            .WithRotationGroup(RotationGroup.Four));

        Categories.Interactable.Add(new PreloadObject("Citadel Button S", "citadel_button",
                ("Song_09", "Hornet_pressure_plate_small_persistent"),
                preloadAction: InteractableFixers.FixButtonPreload,
                postSpawnAction: InteractableFixers.FixButton)
            .WithBroadcasterGroup(BroadcasterGroup.Buttons)
            .WithConfigGroup(ConfigGroup.Buttons));

        Categories.Interactable.Add(new PreloadObject("Citadel Button L", "citadel_button_big",
                ("Coral_10", "Hornet_pressure_plate/Plate"),
                postSpawnAction: InteractableFixers.FixButton)
            .WithBroadcasterGroup(BroadcasterGroup.Buttons)
            .WithConfigGroup(ConfigGroup.Buttons));
        
        Categories.Interactable.Add(new PreloadObject("Citadel Gate S", "citadel_gate",
                ("Song_09", "Citadel Switch Gate"))
            .WithReceiverGroup(ReceiverGroup.Gates));
        Categories.Interactable.Add(new PreloadObject("Citadel Gate L", "citadel_gate_big",
                ("Coral_10", "Song Gate Entrance Right"),
                preloadAction: o => o.transform.GetChild(2).gameObject.SetActive(false))
            .WithReceiverGroup(ReceiverGroup.Gates));

        Categories.Platforming.Add(new PreloadObject("Metronome Platform", "metronome_plat",
                ("Song_11", "metronome_plat (11)"),
                preloadAction: MiscFixers.FixMetronome)
            .WithConfigGroup(ConfigGroup.Metronome));
        
        AddSolid("Citadel Platform 1", "citadel_plat_1", ("Song_Enclave", "sc_plat_float_fat"));
        AddSolid("Citadel Platform 2", "citadel_plat_2", ("Song_11", "sc_plat_float_mid (5)"));
        AddSolid("Citadel Platform 3", "citadel_plat_3",
            ("Song_12", "Black Thread States/Normal World/sc_plat_float_fat (1)"));
        AddSolid("Citadel Platform 4", "citadel_plat_4",
            ("Song_01", "sc_plat_float_tall"));
        AddSolid("Citadel Platform 5", "citadel_plat_5",
            ("Song_20b", "Black Thread States/Normal World/sc_outside_floating_plat (3)"));
        AddSolid("Citadel Platform 5 (Broken)", "citadel_plat_5_broken",
            ("Song_20b", "Black Thread States/Black Thread World/sc_outside_floating_plat (4)"));
        
        AddSolid("High Halls Platform 1", "halls_plat_1", ("Hang_08", "hanging_gardens_plat_float_filled_small"));
        AddSolid("High Halls Platform 2", "halls_plat_2", ("Hang_08", "hanging_garden_big_plat (4)"),
            uiSprite: ResourceUtils.LoadSpriteResource("halls_plat_2"));
        AddSolid("High Halls Platform 3", "halls_plat_3", ("Hang_03", "hanging_garden_big_plat (2)"),
            uiSprite: ResourceUtils.LoadSpriteResource("halls_plat_3"));
        
        Categories.Interactable.Add(new PreloadObject("Ring Switch A", "harpoon_gate", 
            ("Cog_Dancers", "Black Thread States/Normal World/harpoon_ring_gate"), 
            preloadAction: o =>
            {
                o.transform.GetChild(0).gameObject.SetActive(false);
                o.transform.GetChild(1).gameObject.SetActive(false);
                o.transform.GetChild(3).gameObject.SetActive(false);
                o.transform.GetChild(4).gameObject.AddComponent<PlaceableObject.SpriteSource>();

                o.transform.GetChild(2).position -= new Vector3(7.6233f, -6.6127f);
                o.transform.GetChild(4).position -= new Vector3(7.6233f, -6.6127f);
                o.transform.GetChild(5).position -= new Vector3(7.6233f, -6.6127f);
            }, postSpawnAction: o =>
            {
                var l = o.GetComponentInChildren<HarpoonRingSlideLock>();
                o.transform.GetChild(5).name = o.name + " Switch";
                l.Dropped.AddListener(() =>
                {
                    o.BroadcastEvent("OnPull");
                    o.BroadcastEvent("FirstPull");
                });
                o.GetComponentInChildren<PersistentBoolItem>().OnSetSaveState += value =>
                {
                    if (!value) return;
                    o.BroadcastEvent("OnPull");
                    o.BroadcastEvent("LoadedPulled");
                };
            }))
            .WithConfigGroup(ConfigGroup.Levers)
            .WithBroadcasterGroup(BroadcasterGroup.Levers);
        
        Categories.Interactable.Add(new PreloadObject("Ring Switch B", "harpoon_gate", 
            ("Hang_08", "slide_gate_ring (2)"), postSpawnAction: o =>
            {
                var l = o.GetComponent<HarpoonRingSlideLock>();
                l.Dropped.AddListener(() =>
                {
                    o.BroadcastEvent("OnPull");
                    o.BroadcastEvent("FirstPull");
                });
                o.GetComponent<PersistentBoolItem>().OnSetSaveState += value =>
                {
                    if (!value) return;
                    o.BroadcastEvent("OnPull");
                    o.BroadcastEvent("LoadedPulled");
                };
            }))
            .WithConfigGroup(ConfigGroup.Levers)
            .WithBroadcasterGroup(BroadcasterGroup.Levers);

        Categories.Interactable.Add(new PreloadObject("Memory Enter Zone", "memory_zone",
            ("Coral_Tower_01", "Memory Group/before/thread_memory"),
            preloadAction: o =>
        {
            o.transform.GetChild(1).gameObject.SetActive(false);
            o.transform.GetChild(2).gameObject.SetActive(false);
            o.transform.GetChild(4).localPosition = Vector3.zero;
            o.transform.GetChild(5).localPosition = Vector3.zero;
            var bc1 = o.transform.GetChild(4).GetComponent<BoxCollider2D>();
            var bc2 = o.transform.GetChild(5).GetComponent<BoxCollider2D>();
            bc1.size = Vector2.one;
            bc2.size = Vector2.one;
            bc1.offset = Vector2.zero;
            bc2.offset = Vector2.zero;
            o.transform.SetScale2D(new Vector2(4, 4));
            o.AddComponent<MiscFixers.MemoryZone>();
        },
            sprite: ResourceUtils.LoadSpriteResource("door_sleep")).WithConfigGroup(ConfigGroup.MemoryZone));

        var vt = Categories.Interactable.Add(new PreloadObject("Ventrica Tube", "ventrica_tube",
            ("Bellway_City", "City Travel Tube"), preloadAction: o =>
            {
                for (var i = 2; i <= 7; i++) o.transform.GetChild(3).GetChild(i).gameObject.SetActive(false);
                for (var i = 13; i <= 25; i++) o.transform.GetChild(3).GetChild(i).gameObject.SetActive(false);
                o.transform.GetChild(3).GetChild(12).GetChild(0).gameObject.AddComponent<PlaceableObject.SpriteSource>();
            }, postSpawnAction: o =>
            {
                var unlock = o.transform.GetChild(4).GetComponent<PlayMakerFSM>();
                unlock.GetState("Inert")
                    .AddAction(() => unlock.SendEvent("ACTIVATED"), 0);
                
                var fsm = o.LocateMyFSM("Tube Travel");
                fsm.GetState("Locked?").AddAction(() => fsm.SendEvent("FALSE"), 0);
                var om = fsm.GetState("Open map");
                om.DisableAction(1);
                om.AddAction(() =>
                {
                    o.BroadcastEvent("OnEnter");
                    fsm.StartCoroutine(ExitLater());
                });

                return;

                IEnumerator ExitLater()
                {
                    yield return new WaitUntil(() => !fsm || fsm.ActiveStateName != "Open map" || 
                                                     Settings.ToggleEditor.IsPressed);
                    if (!fsm) yield break;
                    fsm.SendEvent("CONTINUE");
                }
            })
            .WithConfigGroup(ConfigGroup.Ventrica)
            .WithInputGroup(InputGroup.Ventrica)
            .WithBroadcasterGroup(BroadcasterGroup.Ventrica)
            .WithReceiverGroup(ReceiverGroup.Ventrica));
        vt.SpritePreview = true;
        vt.Offset -= new Vector3(0, 1.5f);
    }

    private static void AddVaultsObjects()
    {
        AddEnemy("Vaultborn", "vaultborn", ("Library_04", "Acolyte Control/Song Scholar Acolyte"),
            preloadAction: EnemyFixers.FixVaultborn);
        AddEnemy("Lampbearer", "lampbearer", ("Library_04", "Black Thread States/Normal World/Lightbearer (3)"),
                preloadAction: EnemyFixers.FixPatroller)
            .WithConfigGroup(ConfigGroup.YPatroller);

        Categories.Attacks.Add(new PreloadObject("Lamp", "lamp_attack",
                ("localpoolprefabs_assets_arealibrary",
                    "Assets/Prefabs/Enemies/Fungus 1 + 2/Lightbearer Globe Projectile.prefab"),
                description:"Usually already landed by the time the room finishes loading.\n" +
                            "Best used with the Object Spawner.",
                notSceneBundle: true)
            .WithConfigGroup(ConfigGroup.Velocity)
            .WithInputGroup(InputGroup.Velocity)
            .WithReceiverGroup(ReceiverGroup.Velocity));
        
        AddEnemy("Scrollreader", "scrollreader", ("Library_04", "Black Thread States/Normal World/Scrollkeeper"));
        AddEnemy("Vaultkeeper", "vaultkeeper", ("Library_04", "Scholar"));
    }

    private static void AddCradleObjects()
    {
        Categories.Hazards.Add(new PreloadObject("Rubble Field", "rubble_field",
                ("Cradle_03", "Boss Scene/Rubble Fields/Rubble Field M"),
                postSpawnAction: o => o.transform.GetChild(5).gameObject.SetActive(false),
                sprite: ResourceUtils.LoadSpriteResource("rubble", FilterMode.Point, ppu:10.24f))
            .WithConfigGroup(ConfigGroup.Stretchable)
            .WithReceiverGroup(ReceiverGroup.Trap)).Offset = new Vector3(0, -10);
        
        Categories.Platforming.Add(new PreloadObject("Moving Cradle Platform", "cradle_plat",
                ("Cradle_03", "cradle_plat (7)"))
            .WithConfigGroup(ConfigGroup.CradlePlat)
            .WithReceiverGroup(ReceiverGroup.CrankPlatform)
            .WithRotationGroup(RotationGroup.Four));
        
        Categories.Platforming.Add(new PreloadObject("Spiked Moving Cradle Platform", "cradle_spiked_plat",
            ("Cradle_03", "cradle_spike_plat (10)"))
            .WithConfigGroup(ConfigGroup.CradlePlat)
            .WithReceiverGroup(ReceiverGroup.CrankPlatform));
        
        Categories.Hazards.Add(new PreloadObject("Cradle Spikes", "cradle_spikes",
            ("Cradle_03", "cradle_spike_plat (10)/art/Cradle__0004_moving_plat (9)"),
            postSpawnAction: HazardFixers.FixCradleSpikes)
            .WithRotationGroup(RotationGroup.All));

        /*AddEnemy("Lace 1", "lace_1", ("Bone_East_12", "Boss Scene/Lace Boss1"),
            postSpawnAction: EnemyFixers.FixLace1)
            .WithConfigGroup(ConfigGroup.WakeableBosses)
            .WithBroadcasterGroup(BroadcasterGroup.Bosses)
            .WithReceiverGroup(ReceiverGroup.Wakeable);*/

        /*AddEnemy("Grand Mother Silk", "gms_boss", ("Cradle_03", "Boss Scene/Silk Boss"),
            postSpawnAction: EnemyFixers.FixGms);*/
    }

    private static void AddSurfaceObjects()
    {
        Categories.Platforming.Add(new PreloadObject("Cradle Nut", "cradle_nut",
            ("Cradle_Destroyed_Challenge_01", "Cradle Challenge Pea Break")));
        
        AddSolid("Thorn Platform 1", "thorn_plat_1",
            ("Cradle_Destroyed_Challenge_01", "thorn_plat (1)"),
            uiSprite: ResourceUtils.LoadSpriteResource("thorn_plat_1"));
        AddSolid("Thorn Platform 2", "thorn_plat_2",
            ("Cradle_Destroyed_Challenge_01", "thorn_plat (2)"),
            uiSprite: ResourceUtils.LoadSpriteResource("thorn_plat_2"));
        AddSolid("Thorn Platform 3", "thorn_plat_3",
            ("Cradle_Destroyed_Challenge_01", "thorn_plat (9)"),
            uiSprite: ResourceUtils.LoadSpriteResource("thorn_plat_3"));

        Categories.Npcs.Add(new PreloadObject("Mr Mushroom NPC", "mr_mushroom_npc",
            ("Tut_03", "Mr Mushroom NPC"),
            preloadAction: MiscFixers.AddComponent<MiscFixers.MrMushroom>)
            .WithConfigGroup(ConfigGroup.MrMushroom)
            .WithBroadcasterGroup(BroadcasterGroup.Npcs));
        
        AddEnemy("Pharlid", "pharlid", ("Cradle_Destroyed_Challenge_02", "Blade Spider"));
        AddEnemy("Pharlid Diver", "pharlid_diver", ("Cradle_Destroyed_Challenge_02", "Blade Spider Hang"),
            postSpawnAction: EnemyFixers.FixPharlidDiver);
        
        Categories.Enemies.Add(new PreloadObject("Garpid", "garpid",
                ("Cradle_Destroyed_Challenge_01", "Centipede Trap Control/Centipede Trap"),
                preloadAction: o =>
                {
                    var anim = o.GetComponent<tk2dSpriteAnimator>();
                    anim.defaultClipId = anim.GetClipIdByName("Damage Hero");
                }))
            .WithConfigGroup(ConfigGroup.Garpid)
            .WithRotateAction((o, rot) =>
            {
                o.LocateMyFSM("Control").FsmVariables.FindFsmFloat("Rotation").Value = rot;
            })
            .WithRotationGroup(RotationGroup.All)
            .WithReceiverGroup(ReceiverGroup.Garpid)
            .WithBroadcasterGroup(BroadcasterGroup.Damageable);
        
        AddEnemy("Imoba", "imoba", ("Cradle_Destroyed_Challenge_01", "Spike Lazy Flyer"),
            preloadAction: EnemyFixers.FixPatroller).WithConfigGroup(ConfigGroup.Patroller);
        AddEnemy("Skrill", "surface_scuttler", ("Abandoned_town", "Surface Scuttler"),
            postSpawnAction: EnemyFixers.FixSkrill).WithConfigGroup(ConfigGroup.NonPersistentEnemies);
    }

    private static void AddDuctObjects()
    {
        AddEnemy("Spit Squit", "swamp_mosquito_skinny", ("Aqueduct_03", "Swamp Mosquito Skinny"));
        Categories.Attacks.Add(new PreloadObject("Squit Bullet", "muck_bullet",
            ("localpoolprefabs_assets_areaaqueduct.bundle", 
                "Assets/Prefabs/Hornet Enemies/Skinny Mosquito Bullet.prefab"),
            description:"Usually already landed by the time the room finishes loading.\n" +
                        "Best used with the Object Spawner.",
            notSceneBundle: true)
            .WithConfigGroup(ConfigGroup.Velocity)
            .WithInputGroup(InputGroup.Velocity)
            .WithReceiverGroup(ReceiverGroup.Velocity)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));
        
        AddEnemy("Barnak", "swamp_barnacle", ("Aqueduct_03", "Swamp Barnacle (1)"))
            .WithConfigGroup(ConfigGroup.HideBody);
        AddEnemy("Ductsucker", "swamp_ductsucker", ("Aqueduct_03", "Swamp Ductsucker"),
            postSpawnAction: EnemyFixers.FixDuctsucker);

        Categories.Misc.Add(new PreloadObject("Kratt", "caravan_lech_wounded",
                ("Aqueduct_05_caravan", "Caravan_States/Fleatopia/Caravan Lech/Caravan Lech Wounded"),
                postSpawnAction: MiscFixers.FixKratt)
            .WithBroadcasterGroup(BroadcasterGroup.Hittable)
            .WithConfigGroup(ConfigGroup.Kratt));

        Categories.Platforming.Add(new PreloadObject("Trapped Wardenfly", "swamp_barnacle_slab_fly",
            ("Aqueduct_04", "Swamp Barnacle Slab Fly")));
    }

    private static void AddAbyssObjects()
    {
        AddEnemy("Shadow Creeper", "shadow_creeper", ("Abyss_05", "Abyss Crawler (2)"))
            .WithRotationGroup(RotationGroup.Four);
        AddEnemy("Shadow Charger", "shadow_charger", ("Abyss_05", "Abyss Crawler Large (1)"))
            .WithRotationGroup(RotationGroup.Four);
        
        AddEnemy("Gloomsac", "gloomsac", 
            ("localpoolprefabs_assets_areaabyss.bundle", "Assets/Prefabs/Hornet Enemies/Gloomfly.prefab"), 
            notSceneBundle: true,
            postSpawnAction: EnemyFixers.FixGloomsac);
        
        AddEnemy("Gargant Gloom", "gargant_gloom", ("Abyss_02b", "Gloom Beast"),
            postSpawnAction: EnemyFixers.FixGargantGloom);

        AddSolid("Abyss Platform 1", "abyss_plat_mid",
            ("Abyss_05", "abyss_plat_mid"));
        AddSolid("Abyss Platform 2", "abyss_plat_wide",
            ("Abyss_05", "abyss_plat_wide"), preloadAction: MiscFixers.FocusFirstChild);

        Categories.Hazards.Add(new PreloadObject("Void Tendrils", "abyss_tendrils",
            ("Abyss_07", "Abyss Tendrils (16)"),
            preloadAction: o => o.transform.localScale = new Vector3(1.5f, 1.5f),
            postSpawnAction: HazardFixers.FixTendrils)
            .WithConfigGroup(ConfigGroup.Stretchable));

        Categories.Platforming.Add(new PreloadObject("Abyss Pod", "abyss_pod",
            ("Abyss_05", "Abyss Bounce Pod")));

        GameObject abyssBullet = null;
        PreloadManager.RegisterPreload(new BasicPreload(
            "localpoolprefabs_assets_areaabyss", 
            "Assets/Prefabs/Enemies/Abyss Attacks/Abyss Bullet.prefab", o =>
            {
                abyssBullet = o;
            }, notSceneBundle: true));
        
        var voidBullet = new GameObject("[Architect] Void Shot");
        voidBullet.SetActive(false);
        Object.DontDestroyOnLoad(voidBullet);
        Categories.Attacks.Add(new CustomObject("Void Shot", "void_bullet", voidBullet,
                description:"Appears when the 'Activate' trigger is run.",
                sprite: ResourceUtils.LoadSpriteResource("void_bullet", ppu:64))
            .WithScaleAction((o, s) =>
            {
                var bullet = Object.Instantiate(abyssBullet, o.transform);
                bullet.SetActive(false);
                var eb = bullet.GetComponent<EnemyBullet>();
                eb.scaleMin *= s;
                eb.scaleMax *= s;
                bullet.transform.localScale *= s;
            })
            .WithReceiverGroup(ReceiverGroup.VoidBullet));
        
        PreloadManager.RegisterPreload(new BasicPreload(
            "localpoolprefabs_assets_laceboss", 
            "Assets/Prefabs/Hornet Bosses/Lost Lace/Lost Lace Summon Bullet.prefab", o =>
            {
                var was = o.activeSelf;
                o.SetActive(false);
                Object.Instantiate(o, voidBullet.transform);
                if (was) o.SetActive(true);
            }, notSceneBundle: true));

        Categories.Attacks.Add(new PreloadObject("Void Glob", "void_glob",
            ("localpoolprefabs_assets_areaabyss", "Assets/Prefabs/Enemies/Abyss Attacks/Abyss Vomit Glob.prefab"),
            description:"Usually already landed by the time the room finishes loading.\n" +
                        "Best used with the Object Spawner.",
            notSceneBundle: true)
            .WithConfigGroup(ConfigGroup.Velocity)
            .WithInputGroup(InputGroup.Velocity)
            .WithReceiverGroup(ReceiverGroup.Velocity));

        Categories.Hazards.Add(new PreloadObject("Void Tsunami", "void_wave",
            ("Abyss_Cocoon", "Boss Control/Abyss Wave/Abyss Wave L1"),
            description: "Tsunami ends where the object is placed.\n\n" +
                         "This object activates when enabled, and disables itself when done.\n" +
                         "To use it multiple times, enable it each time. An Object Spawner is not needed.",    
            preloadAction: o =>
            {
                o.transform.DisableChild(0, 5, 5);
                o.transform.DisableChild(0, 5, 6);
                o.transform.DisableChild(0, 10);
                o.transform.DisableChild(0, 17);
                Object.Destroy(o.transform.GetChild(0).GetChild(19).gameObject.LocateMyFSM("Catch Hornet"));
            },
            sprite: ResourceUtils.LoadSpriteResource("voidtsu", ppu: 64))
            
            .WithConfigGroup(ConfigGroup.VoidTsunami)).Offset = new Vector3(7, 1.8f);

        Categories.Effects.Add(new PreloadObject("Surface Water Effect", "abyss_water",
            ("Abyss_Cocoon",
                "Boss Control/Abyss Wave/Abyss Wave L1/abyss_wave/Wave_Antic/abyss_water_top(Clone)"),
            preloadAction: o =>
            {
                o.transform.SetRotation2D(0);
                o.transform.SetPositionZ(0.006f);
                o.transform.localScale *= 1.2f;
            })
            .WithConfigGroup(ConfigGroup.StretchColourDecor));
    }

    private static void AddMemoryObjects()
    {
        Categories.Enemies.Add(new PreloadObject("Wingmould", "white_palace_fly",
            ("Memory_Red", "Scenery Groups/End Scenery/White Palace Fly Red Memory (1)"),
            preloadAction: o => o.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll)
                )
            .WithConfigGroup(ConfigGroup.SimpleEnemies)
            .WithReceiverGroup(ReceiverGroup.Enemies)
            .WithBroadcasterGroup(BroadcasterGroup.Damageable);

        AddSolid("White Palace Platform", "wp_plat_1",
            ("Memory_Red", "Scenery Groups/End Scenery/red_memory_wall_plat"),
            uiSprite: ResourceUtils.LoadSpriteResource("wp_plat"));

        Categories.Interactable.Add(new PreloadObject("Reusable Lever", "reusable_lever",
                ("Memory_Red", "Scenery Groups/Deepnest Scenery/Control Lever"),
                description:"Can be pulled multiple times and does not stay pulled.",
                preloadAction: o => o.transform.SetRotation2D(180),
                postSpawnAction: InteractableFixers.FixReusableLever)
            .WithBroadcasterGroup(BroadcasterGroup.Activatable)
            .WithRotationGroup(RotationGroup.Eight));

        Categories.Effects.Add(new PreloadObject("Water Movement Effect", "water_effect_anim",
                ("Clover_02c", "water_components_moss_short 1/caustic_small_000 (13)"),
                preloadAction: o =>
                {
                    o.transform.SetScale2D(new Vector2(5, 5));
                    o.transform.SetScaleZ(1);
                    o.transform.SetRotation2D(0);
                    o.transform.SetPositionZ(0.06f);
                }).WithConfigGroup(ConfigGroup.StretchDecor));

        Categories.Interactable.Add(new PreloadObject("Clover Plant", "clover_pod_activator",
                ("Clover_02c", "grove_pod (1)/Clover Bounce Pod Activator"),
                postSpawnAction: InteractableFixers.FixActivator)
            .WithBroadcasterGroup(BroadcasterGroup.ActiveDeactivatable));

        Categories.Platforming.Add(new PreloadObject("Clover Pod", "clover_pod",
                ("Clover_02c", "grove_pod (1)/Interactive Parent/Clover Bounce Pod (3)"))
            .WithReceiverGroup(ReceiverGroup.Activatable)
            .WithConfigGroup(ConfigGroup.CloverPod));

        Categories.Effects.Add(new PreloadObject("Clover Vine 1", "clover_vine_1",
                ("Clover_02c", "grove_pod (2)/Vine Parent/Branch R/grove_pod_branch_left"))
            .WithReceiverGroup(ReceiverGroup.Activatable)
            .WithConfigGroup(ConfigGroup.CloverPod));

        Categories.Effects.Add(new PreloadObject("Clover Vine 2", "clover_vine_2",
                ("Clover_02c", "grove_pod (2)/Vine Parent/Branch R/grove_pod_branch_right (5)"),
                preloadAction: o =>
                {
                    o.transform.SetScale2D(Vector2.one);
                    o.transform.SetRotation2D(0);
                })
            .WithReceiverGroup(ReceiverGroup.Activatable)
            .WithConfigGroup(ConfigGroup.CloverPod));

        Categories.Effects.Add(new PreloadObject("Clover Knob", "clover_knob",
                ("Clover_02c", "grove_pod (2)/Vine Parent/Branch R/grove_knob (4)"))
            .WithReceiverGroup(ReceiverGroup.Activatable)
            .WithConfigGroup(ConfigGroup.CloverPod));

        Categories.Platforming.Add(new PreloadObject("Memory Platform", "memory_ground_plat",
            ("Memory_Red", "Scenery Groups/Entry Scenery/memory_ground_plat (6)"),
            preloadAction: MiscFixers.FixMemoryPlat));

        Categories.Effects.Add(new PreloadObject("Web Effect", "web_effect",
                ("Memory_Red", "thread_memory_region/web_particles (1)"), description: "Affects the whole room.",
                preloadAction: MiscFixers.FixWebDecoration,
                sprite: ResourceUtils.LoadSpriteResource("web", ppu: 75.5f)))
            .WithConfigGroup(ConfigGroup.Decorations);

        Categories.Platforming.Add(new PreloadObject("Silk Pod", "silk_pod",
            ("Memory_Red", "Scenery Groups/Entry Scenery/red_memory_silk_pod0007 (15)")));

        Categories.Platforming.Add(new PreloadObject("Honey Pod", "hive_pod",
            ("Memory_Red", "Scenery Groups/Hive Scenery/Hive_Break_01")));

        Categories.Misc.Add(new PreloadObject("Shaman Shell S", "shell_small",
            ("Tut_04", "States/Outro Scene/Snail_Shell_Small"), 
            preloadAction: MiscFixers.FixShamanShell));
        Categories.Misc.Add(new PreloadObject("Shaman Shell M", "shell_mid",
            ("Tut_04", "States/Outro Scene/Snail_Shell_Mid"),
            preloadAction: MiscFixers.FixShamanShell));
        Categories.Misc.Add(new PreloadObject("Shaman Shell L", "shell_large",
            ("Tut_04", "States/Outro Scene/Snail_Shell_Large"),
            preloadAction: MiscFixers.FixShamanShell));


        AddSolid("Deepnest Platform 1", "deepnest_platform_01",
            ("Memory_Red", "Scenery Groups/Deepnest Scenery/plat_float_07"));
        AddSolid("Deepnest Platform 2", "deepnest_platform_02",
            ("Memory_Red", "Scenery Groups/Deepnest Scenery/deepnest_platform_05"));
        AddSolid("Deepnest Platform 3", "deepnest_platform_03",
            ("Memory_Red", "Scenery Groups/Deepnest Scenery/deepnest_platform_03"));
        AddSolid("Deepnest Platform 4", "deepnest_platform_04",
            ("Memory_Red", "Scenery Groups/Deepnest Scenery/deepnest_platform_04"));
        AddSolid("Deepnest Platform 5", "deepnest_platform_05",
            ("Memory_Red", "Scenery Groups/Deepnest Scenery/deepnest_platform_01"));

        AddSolid("Hive Platform 1", "hive_platform_03",
            ("Memory_Red", "Scenery Groups/Hive Scenery/hive_plat_04 (1)"));
        AddSolid("Hive Platform 2", "hive_platform_02",
            ("Memory_Red", "Scenery Groups/Hive Scenery/hive_plat_02"));
        AddSolid("Hive Platform 3", "hive_platform_01",
            ("Memory_Red", "Scenery Groups/Hive Scenery/hive_plat_01"));

        Categories.Interactable.Add(new PreloadObject("Clover Statue", "clover_statue",
                ("Clover_02c", "Memory Orb Group/Clover_Statue_Break Orb"),
                postSpawnAction: InteractableFixers.FixCloverStatue)
            .WithBroadcasterGroup(BroadcasterGroup.Activatable));

        Categories.Npcs.Add(new PreloadObject("Green Prince NPC", "green_prince",
            ("Song_04", "Black Thread States/Normal World/Scene States/Green Prince Stand Song_04"), 
            postSpawnAction: MiscFixers.FixBasicNpc)
            .WithConfigGroup(ConfigGroup.Npcs)
            .WithBroadcasterGroup(BroadcasterGroup.Npcs));

        Categories.Misc.Add(new PreloadObject("Lily Pad / Nuphar", "lilypad",
            ("Clover_04b", "Lilypad Trap Setter/Lilypad Plat (1)"),
            postSpawnAction: o =>
            {
                var fsm = o.LocateMyFSM("Control");
                fsm.GetState("Trap Antic 1").AddAction(() => o.BroadcastEvent("OnActivate"), 0);
                fsm.GetState("Activate").AddAction(() => o.BroadcastEvent("OnDeactivate"));
            })
            .WithConfigGroup(ConfigGroup.Lilypad)
            .WithBroadcasterGroup(BroadcasterGroup.ActiveDeactivatable));

        AddEnemy("Leaf Roller", "leaf_roller", ("Clover_02c", "Grass Goomba"))
            .WithConfigGroup(ConfigGroup.LeafRoller);
        AddEnemy("Leaf Glider", "leaf_glider", ("Clover_02c", "Lilypad Plat/Lilypad Fly"));

        AddEnemy("Cloverstag", "cloverstag", ("Clover_06", "Cloverstag (2)"));

        AddEnemy("Kindanir", "kindanir", ("Clover_04b", "Battle Scene/Wave 3/Grasshopper Child (1)"),
            preloadAction: EnemyFixers.FixFlyin);
        AddEnemy("Verdanir", "verdanir", ("Clover_04b", "Battle Scene/Return Scene/Grasshopper Slasher"));
        AddEnemy("Escalion", "escalion", ("Clover_04b", "Grasshopper Fly"));
        
        AddSolid("Verdania Platform 1", "verdania_plat_1", ("Clover_21", "Group/clover_gate_outer_0000_1 (53)"),
            preloadAction: o =>
            {
                o.transform.SetPositionZ(0.006f);
            });
        AddSolid("Verdania Platform 2", "verdania_plat_2", ("Clover_21", "Group/clover_gate_outer_0000_1 (54)"),
            preloadAction: o =>
            {
                o.transform.SetPositionZ(0.006f);
            });
        AddSolid("Verdania Platform 3", "verdania_plat_3", ("Clover_21", "clover___0019_roof2_plat (5)"));
        
        Categories.Interactable.Add(new PreloadObject("Verdania Button", "verdania_button",
                ("Clover_05c", "Hornet_pressure_plate_small_persistent"),
                postSpawnAction: InteractableFixers.FixButton,
                preloadAction: o => o.transform.GetChild(0).gameObject.SetActive(false))
            .WithBroadcasterGroup(BroadcasterGroup.Buttons)
            .WithConfigGroup(ConfigGroup.Buttons));
        
        Categories.Interactable.Add(new PreloadObject("Verdania Gate", "verdania_gate",
                ("Clover_05c", "Clover Gate (1)"),
                preloadAction: o =>
                    {
                        o.transform.GetChild(3).gameObject.SetActive(false);
                        o.RemoveComponent<PersistentBoolItem>();
                    })
            .WithReceiverGroup(ReceiverGroup.Gates));
        
        Categories.Effects.Add(new PreloadObject("Background Pendra", "pendra_bg",
            ("Tut_02", "Tiny Dragonfly (3)"))
            .WithConfigGroup(ConfigGroup.Decorations));

        AddEnemy("Pendra", "pendra", ("Clover_05c", "Hornet Dragonfly"),
            postSpawnAction: EnemyFixers.FixPendra);
        AddEnemy("Pendragor", "pendragor", ("Clover_18", "Dragonfly Large"),
            postSpawnAction: EnemyFixers.FixPendra);
    }

    private static void AddMoorObjects()
    {
        AddEnemy("Silk Snipper", "silk_snipper", ("Greymoor_06", "Farmer Scissors"));
        AddEnemy("Dreg Catcher", "dreg_catcher",
            ("Greymoor_05", "Scene Control/Farmer Enemies/Roosting Enemies/Farmer Catcher (2)"),
            preloadAction: EnemyFixers.KeepActive);
        AddEnemy("Thread Raker", "thread_raker",
            ("Greymoor_05", "Scene Control/Farmer Enemies/Farmer Centipede (1)"),
            preloadAction: EnemyFixers.KeepActiveRemoveConstrainPos,
            postSpawnAction: o =>
            {
                o.AddComponent<EnemyFixers.Teleplane>();
                o.LocateMyFSM("Control").GetState("Init").DisableAction(2);
            }).WithConfigGroup(ConfigGroup.HorizontalTeleplane);

        Categories.Attacks.Add(new PreloadObject("Pitchfork", "pitchfork",
            ("localpoolprefabs_assets_areagreymoor", "Assets/Prefabs/Hornet Enemies/Centipede Farmer Projectile.prefab"), 
            notSceneBundle: true)
            .WithConfigGroup(ConfigGroup.Velocity)
            .WithReceiverGroup(ReceiverGroup.Velocity)
            .WithInputGroup(InputGroup.Velocity));
        
        AddEnemy("Mite", "mite", ("Greymoor_06", "Mite"))
            .WithRotationGroup(RotationGroup.Three)
            .WithRotateAction((o, f) =>
            {
                o.LocateMyFSM("Control").FsmVariables.FindFsmBool("Eating").Value = f % 180 != 0;
                o.transform.SetRotation2D(f);
            });
        AddEnemy("Mitemother", "mitemother", ("Greymoor_16", "Gnat Giant"));
        AddEnemy("Fluttermite", "mitefly", ("Greymoor_03", "Mitefly (1)"),
            preloadAction: EnemyFixers.FixPatroller)
            .WithConfigGroup(ConfigGroup.YPatroller);
        
        AddEnemy("Craw", "crow", ("localpoolprefabs_assets_areagreymoor",
                "Assets/Prefabs/Hornet Enemies/Crow.prefab"),
            notSceneBundle: true);
        AddEnemy("Tallcraw", "crowman", ("Greymoor_15b", "Crowman"),
            preloadAction:EnemyFixers.KeepActive);
        AddEnemy("Squatcraw", "crowman_dagger", ("Greymoor_15b", "Crowman Dagger (1)"),
            preloadAction:EnemyFixers.KeepActive);
        
        AddEnemy("Craw Juror", "craw_juror",
            ("Room_CrowCourt_02", "Battle Scene/Wave 2/Crowman Juror Tiny"),
            preloadAction: EnemyFixers.FixCrawJurorPreload,
            postSpawnAction: EnemyFixers.FixTinyCrawJuror);
        AddEnemy("Tallcraw Juror", "tallcraw_juror",
            ("Room_CrowCourt_02", "Battle Scene/Wave 1/Crowman Juror"),
            preloadAction: EnemyFixers.FixCrawJurorPreload,
            postSpawnAction: EnemyFixers.FixTallcrawJuror);
        AddEnemy("Squatcraw Juror", "squatcraw_juror", 
            ("Room_CrowCourt_02", "Battle Scene/Wave 1/Crowman Dagger Juror"),
            preloadAction: EnemyFixers.FixCrawJurorPreload,
            postSpawnAction: EnemyFixers.FixCrawJuror);

        AddEnemy("Crawfather", "crawfather", ("Room_CrowCourt_02", "Battle Scene/Wave 6/Crawfather"),
                preloadAction: o => o.transform.SetPositionZ(0.006f),
                postSpawnAction: EnemyFixers.FixCrawfather)
            .WithConfigGroup(ConfigGroup.WakeableBosses)
            .WithReceiverGroup(ReceiverGroup.Crawfather)
            .WithBroadcasterGroup(BroadcasterGroup.SummonerBosses)
            .SpritePreview = true;

        Categories.Hazards.Add(new PreloadObject("Craw Chain", "craw_chain",
                ("Room_CrowCourt_02", "Battle Scene/Wave 6/Crawfather/Chains/Crawfather Attack Chain"),
                description: "Starts hidden, the 'Activate' trigger will activate the chain.",
                preloadAction: o =>
                {
                    o.transform.SetPositionZ(0.006f);
                    var anim = o.GetComponent<tk2dSpriteAnimator>();
                    anim.defaultClipId = anim.GetClipIdByName("Chain Spike");
                }, postSpawnAction: o => o.LocateMyFSM("Control").GetState("Emerge Pause").DisableAction(2))
            .WithReceiverGroup(ReceiverGroup.Trap)
            .WithRotationGroup(RotationGroup.All));
        
        AddEnemy("Moorwing", "moorwing", ("Greymoor_05_boss", "Vampire Gnat Boss Scene/Vampire Gnat"),
            postSpawnAction:EnemyFixers.FixMoorwing)
            .WithConfigGroup(ConfigGroup.Moorwing)
            .WithBroadcasterGroup(BroadcasterGroup.Bosses);
        
        Categories.Hazards.Add(new PreloadObject("Greymoor Mill", "grey_mill",
                ("Greymoor_06", "Greymoor_windmill_cog"),
                uiSprite: ResourceUtils.LoadSpriteResource("grey_mill"))
            .WithRotationGroup(RotationGroup.All));

        Categories.Hazards.Add(new PreloadObject("Mill Spike", "mill_trap",
                ("Greymoor_06", "Greymoor_windmill_cog (1)/GameObject/dustpen_trap_shine0000"),
                preloadAction: HazardFixers.FixMillTrap).WithConfigGroup(ConfigGroup.Hazards)
            .WithRotationGroup(RotationGroup.All));

        Categories.Platforming.Add(new PreloadObject("Scarecraw", "scarecraw",
            ("Greymoor_03", "Weathervane States/Post Quest/Scarecraw")));

        Categories.Platforming.Add(new PreloadObject("Rag Balloon S", "greymoor_balloon_small",
            ("Greymoor_03", "greymoor_balloon_small (2)")));
        Categories.Platforming.Add(new PreloadObject("Rag Balloon M", "greymoor_balloon_mid",
            ("Greymoor_03", "greymoor_balloon_mid (1)")));
        Categories.Platforming.Add(new PreloadObject("Rag Balloon L", "greymoor_balloon_large",
            ("Greymoor_03", "greymoor_balloon_large")));

        Categories.Interactable.Add(new PreloadObject("Grey Gate", "grey_lever_gate",
                ("Greymoor_07", "grey_lever_gate (1)"))
            .WithReceiverGroup(ReceiverGroup.CloseableGates)
            .WithConfigGroup(ConfigGroup.CloseableGates));

        Categories.Effects.Add(new PreloadObject("Rain Effect", "rain_effect",
                ("Greymoor_07", "Greymoor_Rain_Tiled_Set"), description: "Affects a large area.",
                preloadAction: MiscFixers.FixDecoration,
                sprite: ResourceUtils.LoadSpriteResource("rain", ppu: 75.5f)))
            .WithConfigGroup(ConfigGroup.Decorations);
        
        AddSolid("Greymoor Platform 1", "moor_plat_1",
            ("Greymoor_03", "Black Thread States Thread Only Variant/Normal World/Strut Structure/Tilt Plat"),
            preloadAction: o =>
            {
                for (var i = 4; i <= 6; i++) o.transform.GetChild(1).GetChild(i).gameObject.SetActive(false);
            });
        
        AddSolid("Greymoor Platform 2", "moor_plat_2",
            ("Greymoor_03", "Black Thread States Thread Only Variant/Normal World/Strut Structure/Tilt Platupper"),
            preloadAction: o =>
            {
                o.transform.GetChild(1).GetChild(8).gameObject.SetActive(false);
            }, uiSprite: ResourceUtils.LoadSpriteResource("grey_plat_2"));
        
        AddSolid("Greymoor Platform 3", "moor_plat_3",
            ("Greymoor_08", "drop plat group/grey_wood_chain_plat_mid (1)"));
    }

    private static void AddWhitewardObjects()
    {
        AddEnemy("Surgeon", "surgeon",
                ("Ward_09", "Sherma Rescue Scene/Activation Folder/Battle Scene/Wave 1/Song Pilgrim 02"),
                preloadAction:EnemyFixers.FixSurgeon).WithConfigGroup(ConfigGroup.Surgeon);
        AddEnemy("Mortician", "mortician",
            ("Ward_03", "Song Creeper (2)"));
        AddEnemy("Dreg Husk", "slasher",
            ("Ward_02", "Boss Scene Parent/Respawn Scene/Husks/Slasher 1"), preloadAction:EnemyFixers.FixDregHusk)
            ;
        AddEnemy("Dregwheel", "slammer",
            ("Ward_02", "Boss Scene Parent/Respawn Scene/Husks/Slammer 1"), postSpawnAction:EnemyFixers.FixDregwheel)
            ;
        Categories.Misc.Add(new PreloadObject("Coal Bucket", "barrel_03_opencoal",
            ("Ward_03", "brk_barrel_03_opencoal")));
        
        Categories.Abilities.Add(new PreloadObject("Silk Heart", "silk_heart",
            ("Ward_02", "Boss Scene Parent/Silk Heart"),
            sprite: ResourceUtils.LoadSpriteResource("silk_heart", ppu:64),
            postSpawnAction: o =>
            {
                var fsm = o.LocateMyFSM("Control");
                fsm.GetState("Memory?").AddAction(() =>
                {
                    o.BroadcastEvent("OnActivate");
                    fsm.SendEvent("FINISHED");
                }, 0);
            })
            .WithConfigGroup(ConfigGroup.SilkHeart)
            .WithBroadcasterGroup(BroadcasterGroup.Activatable));
        
        Categories.Abilities.Add(new PreloadObject("Mask Shard", "mask_shard",
            ("Bone_East_LavaChallenge", "Heart Piece (1)"),
            postSpawnAction: o =>
            {
                iTween.Init(o);
                var fsm = o.LocateMyFSM("Heart Container Control");
                fsm.GetState("Pickup Disabled?").AddAction(() =>
                {
                    PlayerData.instance.heartPieces = Math.Clamp(PlayerData.instance.heartPieces, 0, 3);
                }, 0);
                fsm.GetState("Save Collected").AddAction(() => o.BroadcastEvent("OnActivate"));
            })
            .WithConfigGroup(ConfigGroup.MaskAndSpool)
            .WithReceiverGroup(ReceiverGroup.MaskAndSpool)
            .WithBroadcasterGroup(BroadcasterGroup.Activatable));
        
        Categories.Abilities.Add(new PreloadObject("Spool Fragment", "spool_fragment",
            ("Bone_11b", "Silk Spool"),
            postSpawnAction: o =>
            {
                iTween.Init(o);
                var fsm = o.LocateMyFSM("Control");
                fsm.GetState("Pickup Disabled?").AddAction(() =>
                {
                    PlayerData.instance.silkSpoolParts = Math.Clamp(PlayerData.instance.silkSpoolParts, 0, 1);
                }, 0);
                fsm.GetState("Save")
                    .AddAction(() => o.BroadcastEvent("OnActivate"));
            })
            .WithConfigGroup(ConfigGroup.MaskAndSpool)
            .WithReceiverGroup(ReceiverGroup.MaskAndSpool)
            .WithBroadcasterGroup(BroadcasterGroup.Activatable));
        
        /*AddEnemy("The Unravelled", "the_unravelled",
            ("Ward_02_boss", "Boss Scene/Conductor Boss"),
            postSpawnAction: EnemyFixers.FixUnravelled)
            .WithConfigGroup(ConfigGroup.Wakeable);*/
    }

    private static void AddSlabObjects()
    {
        AddEnemy("Penitent", "penitent", ("Slab_15", "Slab Prisoner Leaper New"));
        AddEnemy("Puny Penitent", "puny_penitent", ("Slab_15", "Slab Prisoner Fly New"));
        AddEnemy("Scabfly", "scabfly", ("Slab_05", "Slab Fly Small"));
        
        AddEnemy("Guardfly", "guardfly", ("Slab_04", "Slab Fly Mid (2)"));
        AddEnemy("Wardenfly", "wardenfly", ("Slab_22", "Slab Fly Large"));
        
        Categories.Attacks.Add(new PreloadObject("Fly Spit", "fly_spit",
            ("localpoolprefabs_assets_areaslab", "Assets/Prefabs/Hornet Enemies/Slab Fly Glob.prefab"),
            description:"Usually already landed by the time the room finishes loading.\n" +
                        "Best used with the Object Spawner.",
            notSceneBundle: true)
            .WithConfigGroup(ConfigGroup.Velocity)
            .WithInputGroup(InputGroup.Velocity)
            .WithReceiverGroup(ReceiverGroup.Velocity));

        AddEnemy("Freshfly", "freshfly",
            ("Slab_16b",
                "Broodmother Scene Control/Broodmother Scene/Battle Scene Broodmother/Spawner Flies/Slab Fly Small Fresh"),
            postSpawnAction: EnemyFixers.FixFreshfly)
            .WithConfigGroup(ConfigGroup.Freshfly)
            .WithReceiverGroup(ReceiverGroup.Wakeable);
        
        AddEnemy("Broodmother", "broodmother",
            ("Slab_16b",
                "Broodmother Scene Control/Broodmother Scene/Battle Scene Broodmother/Wave 4/Slab Fly Broodmother"),
            postSpawnAction: EnemyFixers.FixBroodmother)
            .WithConfigGroup(ConfigGroup.Bosses)
            .WithBroadcasterGroup(BroadcasterGroup.Bosses);
        
        AddEnemy("Wardenfly Jailer", "slab_jailer",
                ("Bone_East_04c", "Scene Control/Slab Jailer Scene/Slab Fly Large Cage"),
                preloadAction: EnemyFixers.KeepActive, postSpawnAction: EnemyFixers.FixJailer)
            .WithConfigGroup(ConfigGroup.Jailer);

        AddEnemy("First Sinner", "first_sinner", ("Slab_10b", "Boss Scene/First Weaver"),
            preloadAction: o =>
            {
                var anim = o.GetComponent<tk2dSpriteAnimator>();
                anim.defaultClipId = anim.GetClipIdByName("Idle");
            },
            postSpawnAction: EnemyFixers.FixFirstSinner)
            .WithConfigGroup(ConfigGroup.Bosses)
            .WithBroadcasterGroup(BroadcasterGroup.Bosses)
            .SpritePreview = true;
        
        var runeRage = new GameObject("[Architect] Rune Rage");
        runeRage.SetActive(false);
        Object.DontDestroyOnLoad(runeRage);
        Categories.Attacks.Add(new CustomObject("Rune Rage", "rune_rage", runeRage,
                description:"Appears when the 'Activate' trigger is run.",
                sprite: ResourceUtils.LoadSpriteResource("rune_rage", ppu: 100))
            .WithReceiverGroup(ReceiverGroup.RuneBomb));
        
        PreloadManager.RegisterPreload(new BasicPreload(
            "localpoolprefabs_assets_areaslab", 
            "Assets/Prefabs/Heroes/Tools/First Weaver Bomb Blast.prefab", o =>
            {
                var was = o.activeSelf;
                o.SetActive(false);
                Object.Instantiate(o, runeRage.transform);
                if (was) o.SetActive(true);
            }, notSceneBundle: true));

        Categories.Interactable.Add(new PreloadObject("Slab Pressure Plate", "slab_pressure_plate",
                ("Slab_05", "spike_trap_slab_jail/pressure_plate"), postSpawnAction: InteractableFixers.FixSlabPlate)
            .WithBroadcasterGroup(BroadcasterGroup.Activatable));

        Categories.Hazards.Add(new PreloadObject("Slab Trap", "slab_trap",
                ("Slab_05", "spike_trap_slab_jail"),
                preloadAction: o => 
                    o.transform.GetChild(1).gameObject.AddComponent<PlaceableObject.SpriteSource>())
            .WithRotationGroup(RotationGroup.Four));

        Categories.Interactable.Add(new PreloadObject("Slab Lever", "jail_lever",
                ("Slab_22", "slab_jail_lever"), postSpawnAction: InteractableFixers.FixLever)
            .WithBroadcasterGroup(BroadcasterGroup.Levers)
            .WithConfigGroup(ConfigGroup.Levers)
            .WithRotationGroup(RotationGroup.Eight));

        Categories.Interactable.Add(new PreloadObject("Slab Gate", "jail_gate_door",
                ("Slab_05", "Jail Gate Door (2)"), preloadAction: EnemyFixers.KeepActive, 
                postSpawnAction: o =>
                {
                    var g = o.GetComponent<Gate>();
                    g.closeAnim = "Close";
                    g.isClosed = true;
                    g.ForceClose();
                })
            .WithReceiverGroup(ReceiverGroup.CloseableGates)
            .WithConfigGroup(ConfigGroup.CloseableGates));

        Categories.Hazards.Add(new PreloadObject("Slab Spike Ball", "slab_spike_ball",
            ("Slab_21", "slab_spike_ball"), description:"Hangs from a chain.",
            preloadAction: InteractableFixers.FixSpikeBall));
        Categories.Hazards.Add(new PreloadObject("Slab Spinning Blade", "slab_prob_blade",
            ("Slab_21", "trap_spinning_blade_S_bend_slab_jail (4)/prop_blade"),
            preloadAction: InteractableFixers.FixSlabBlade));
    }

    private static void AddPeakObjects()
    {
        AddEnemy("Mnemonid", "crystal_drifter", ("Peak_06", "Crystal Drifter"));
        AddEnemy("Mnemonord", "crystal_drifter_giant", ("Peak_06", "Crystal Drifter Giant"));
        
        Categories.Attacks.Add(new PreloadObject("Mnemonord Spike", "mnemonord_spike",
                ("localpoolprefabs_assets_areapeak", "Assets/Prefabs/Hornet Enemies/Crystal Drifter Giant Spike.prefab"),
                notSceneBundle: true));
        
        AddEnemy("Driftlin", "peaks_drifter", ("Peak_05", "Peaks Drifter"));

        Categories.Platforming.Add(new PreloadObject("Gold Ring", "harpoon_ring",
                ("Peak_05", "chair_lift_ring/Harpoon Ring Citadel"),
                preloadAction: o => o.transform.SetLocalPositionZ(0.01f),
                postSpawnAction: MiscFixers.FixRing)
            .WithBroadcasterGroup(BroadcasterGroup.HarpoonRings));

        Categories.Platforming.Add(new PreloadObject("Vertical Moving Ring", "harpoon_ring_v",
                ("Hang_08", "Harpoon Ring VerticalRide"),
                uiSprite: ResourceUtils.LoadSpriteResource("ring_side"),
                preloadAction: MiscFixers.FixRotation,
                postSpawnAction: MiscFixers.FixRing)
            .WithConfigGroup(ConfigGroup.VerticalRing)
            .WithBroadcasterGroup(BroadcasterGroup.HarpoonRings));

        Categories.Platforming.Add(new PreloadObject("Horizontal Moving Ring", "harpoon_ring_h",
                ("Cog_08", "Harpoon Ring Rail Slider"),
                uiSprite: ResourceUtils.LoadSpriteResource("ring_up"),
                preloadAction: MiscFixers.FixRotation,
                postSpawnAction: MiscFixers.FixRing))
            .WithBroadcasterGroup(BroadcasterGroup.HarpoonRings);

        Categories.Platforming.Add(new PreloadObject("Water Wheel", "harpoon_water_wheel",
                ("Hang_08", "hanging_garden_waterwheel (4)"),
                uiSprite: ResourceUtils.LoadSpriteResource("water_wheel"))
            .WithRotationGroup(RotationGroup.All));
        
        Categories.Misc.Add(new PreloadObject("Coldshard", "snow_chunk",
                ("Bellway_Peak_02", "Snowflake Chunk (82)"),
                preloadAction: o =>
                {
                    o.transform.GetChild(3).GetChild(0).gameObject.SetActive(false);
                    o.RemoveComponent<RandomlyFlipScale>();
                    o.LocateMyFSM("Control").enabled = true;
                })
            .WithRotationGroup(RotationGroup.All));
        Categories.Misc.Add(new PreloadObject("Floating Coldshard", "float_crystal",
                ("Peak_06", "Float Crystal (13)"),
                preloadAction: o =>
                {
                    o.transform.GetChild(0).GetChild(0).gameObject.SetActive(false);
                    o.RemoveComponent<RandomlyFlipScale>();
                })
            .WithRotationGroup(RotationGroup.All));

        Categories.Misc.Add(new PreloadObject("Weaver Heat Lamp S", "weaver_heat_lamp",
                ("Peak_05", "weaver_heat_lamp (2)/Lamp"), preloadAction: MiscFixers.FixLamp)
            .WithRotationGroup(RotationGroup.Four)
            .WithConfigGroup(ConfigGroup.BreakableDecor)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));
        Categories.Misc.Add(new PreloadObject("Weaver Heat Lamp L", "weaver_heat_lamp_l",
                ("Bellway_Peak_02", "weaver lamp_roof heat large"), preloadAction: MiscFixers.FixBigLamp)
            .WithRotationGroup(RotationGroup.Four)
            .WithConfigGroup(ConfigGroup.BreakableDecor)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));
        Categories.Misc.Add(new PreloadObject("Coal Lamp", "coal_lamp",
            ("Peak_05", "coal_lantern_jail_wall_mount/string_cap"))
            .WithConfigGroup(ConfigGroup.Decorations));

        Categories.Platforming.Add(new PreloadObject("Slope Area", "slope_area",
                ("Peak_05", "Slide Surface (2)"),
                sprite: ResourceUtils.LoadSpriteResource("slope", FilterMode.Point, ppu: 25.6f),
                preloadAction: o =>
                {
                    o.GetComponent<PolygonCollider2D>().points =
                    [
                        new Vector2(-2.5f, -2.5f),
                        new Vector2(-2.5f, 2.5f),
                        new Vector2(2.5f, 2.5f),
                        new Vector2(2.5f, -2.5f)
                    ];
                }).WithConfigGroup(ConfigGroup.Slope)
            .WithRotationGroup(RotationGroup.All));

        /*
        AddEnemy("Pinstress", "pinstress_boss",
            ("Peak_07", "Pinstress Control/Pinstress Scene/Pinstress Boss"),
            postSpawnAction: EnemyFixers.FixPinstress);*/

        Categories.Npcs.Add(new PreloadObject("Mask Maker NPC", "mask_maker_npc",
                ("Peak_Mask_Maker", "Peak Mask Maker"),
                postSpawnAction: MiscFixers.FixMaskMaker)
            .WithConfigGroup(ConfigGroup.MaskMaker)
            .WithBroadcasterGroup(BroadcasterGroup.Npcs)
            .WithFlipAction(MiscFixers.FlipBasicNpc));

        Categories.Misc.Add(new PreloadObject("Fayforn (Ground)", "fayforn_npc",
                ("Peak_08b", "DJ Get Sequence/Fayforn Ground Sit NPC"),
                uiSprite: ResourceUtils.LoadSpriteResource("fayforn_preview", ppu: 64))
            .WithConfigGroup(ConfigGroup.Fayforn));

        AddSolid("Cable Car Platform", "cable_car_plat",
            ("Peak_05", "chair_lift (1)"),
            uiSprite: ResourceUtils.LoadSpriteResource("cable_car"));
    }

    private static void AddBileObjects()
    {
        AddEnemy("Bloatroach", "bloat_roach", ("Shadow_02", "Bloat Roach"),
            preloadAction: EnemyFixers.FixBloatroachPreload,
            postSpawnAction: EnemyFixers.FixBloatroach);
        AddEnemy("Miremite", "swamp_goomba",
            ("Shadow_02", "Black Thread States Thread Only Variant/Normal World/Swamp Goomba"));
        AddEnemy("Swamp Squit", "swamp_mosquito",
            ("Shadow_04", "Swamp Mosquito (3)"));
        
        Categories.Platforming.Add(new PreloadObject("Water Area", "water_area",
                ("Shadow_04", "GameObject/Surface Water Region"), 
                sprite: ResourceUtils.LoadSpriteResource("water", FilterMode.Point, ppu:25.6f),
                preloadAction: MiscFixers.FixWater)
            .WithRotationGroup(RotationGroup.All)
            .WithConfigGroup(ConfigGroup.Water));
        
        Categories.Misc.Add(new PreloadObject("Spa Area", "spa_area",
                ("Song_10", "Spa Region (1)"), 
                sprite: ResourceUtils.LoadSpriteResource("spa", FilterMode.Point, ppu:25.6f),
                preloadAction: MiscFixers.FixSpaArea)
            .WithRotationGroup(RotationGroup.All)
            .WithConfigGroup(ConfigGroup.Stretchable));

        Categories.Effects.Add(new PreloadObject("Splash Area", "splash_effect",
            ("Hang_09", "Soft Waterfall Region"),
            sprite: ResourceUtils.LoadSpriteResource("splash", FilterMode.Point, ppu:25.6f),
            preloadAction: o =>
            {
                var col = o.GetComponent<BoxCollider2D>();
                col.size = new Vector2(5, 5);
                col.offset = Vector2.zero;
            }));

        Categories.Effects.Add(new PreloadObject("Flowing Water", "flowing_water_effect",
            ("Hang_09", "coral_river_chunk/river_top/Base"),
            uiSprite: ResourceUtils.LoadSpriteResource("water_flow", FilterMode.Point, ppu:215),
            preloadAction: o =>
            {
                o.transform.SetRotation2D(0);
                o.transform.SetScale2D(new Vector2(3, 3));
            })
            .WithConfigGroup(ConfigGroup.FlowingWater)
            .WithRotationGroup(RotationGroup.All));

        Categories.Effects.Add(new PreloadObject("Lavafall", "lavafall_effect",
            ("Abyss_09", "lava_waterfall_single (27)"),
            uiSprite: ResourceUtils.LoadSpriteResource("lava_fall"),
            preloadAction: o =>
            {
                o.transform.SetScale2D(Vector2.one);
            })
            .WithConfigGroup(ConfigGroup.FlowingLava));

        Categories.Effects.Add(new PreloadObject("Waterfall A", "waterfall_effect",
            ("Hang_09", "coral_river_chunk/waterfall/Base"),
            uiSprite: ResourceUtils.LoadSpriteResource("water_fall", FilterMode.Point, ppu:215),
            preloadAction: o =>
            {
                o.transform.GetChild(1).gameObject.SetActive(false);
                o.transform.GetChild(2).gameObject.SetActive(false);
                o.transform.GetChild(3).gameObject.SetActive(false);
                o.transform.SetScale2D(new Vector2(3, 3));
            })
            .WithConfigGroup(ConfigGroup.FlowingWater));
        
        Categories.Effects.Add(new PreloadObject("Waterfall B", "waterfall_top",
                ("Memory_Coral_Tower", "Top (39)"),
                preloadAction: o =>
                {
                    o.transform.SetPositionZ(0.01f);
                    o.transform.localScale = new Vector3(6, 6, 1);
                },
                uiSprite: ResourceUtils.LoadSpriteResource("water_fall_b", FilterMode.Point, ppu:215))
            .WithConfigGroup(ConfigGroup.FlowingWater));
        
        Categories.Effects.Add(new PreloadObject("Waterfall C", "water_waterfall_tiled",
            ("Memory_Coral_Tower", "water_waterfall_tiled (2)"),
            preloadAction: o =>
            {
                o.transform.localScale = Vector3.one;
                o.transform.SetPositionZ(0.01f);
                o.transform.GetChild(0).SetLocalPositionY(0);
                o.transform.GetChild(1).SetLocalPositionX(0);
                o.transform.GetChild(0).localScale = new Vector3(6, 6, 1);
            },
            uiSprite: ResourceUtils.LoadSpriteResource("water_fall_c", FilterMode.Point, ppu:35.83f))
            .WithConfigGroup(ConfigGroup.FlowingWater));
        
        Categories.Effects.Add(new PreloadObject("Waterfall D", "coral_river_tiled_thin_waterfall",
            ("Memory_Coral_Tower", "coral_river_tiled_thin_waterfall (13)"),
            preloadAction: o =>
            {
                o.transform.localScale = new Vector3(2, 4, 1);
                o.transform.GetChild(0).localScale = Vector3.one;
                o.transform.SetPositionZ(0.01f);
            },
            uiSprite: ResourceUtils.LoadSpriteResource("water_fall_d", FilterMode.Point, ppu:215))
            .WithConfigGroup(ConfigGroup.FlowingWater));
        
        AddEnemy("Stilkin", "stilkin",
            ("Shadow_12", "Swamp Muckman All Control/Swamp Muckman (4)"),
            postSpawnAction: EnemyFixers.FixStilkin)
            .WithBroadcasterGroup(BroadcasterGroup.Ambushers);
        AddEnemy("Stilkin Trapper", "stilkin_trapper",
            ("Shadow_12", "Swamp Muckman All Control/Swamp Muckman Tall Control/Activation Folder/Swamp Muckman Tall"),
            postSpawnAction: EnemyFixers.FixStilkinTrapper)
            .WithBroadcasterGroup(BroadcasterGroup.Ambushers);

        Categories.Attacks.Add(new PreloadObject("Stilkin Dart", "stilkin_dart",
            ("localpoolprefabs_assets_areaswamp", "Assets/Prefabs/Hornet Enemies/Swamp Muckman Dart.prefab"),
            notSceneBundle: true)
            .WithConfigGroup(ConfigGroup.Velocity)
            .WithInputGroup(InputGroup.Velocity)
            .WithReceiverGroup(ReceiverGroup.Velocity));

        AddEnemy("Mothleaf Lagnia", "mothleaf", ("Shadow_26", "Swamp Drifter"));

        AddEnemy("Groal the Great", "groal", ("Shadow_18", "Battle Scene/Wave 6 - Boss/Swamp Shaman"),
                preloadAction: EnemyFixers.RemoveConstrainPosition,
                postSpawnAction: EnemyFixers.FixGroal)
            .WithConfigGroup(ConfigGroup.Bosses).WithBroadcasterGroup(BroadcasterGroup.Groal);

        AddSolid("Bilewater Platform 1", "swamp_plat_1",
            ("Shadow_02", "plank_plat (4)"), preloadAction: MiscFixers.FixBilePlat);
        AddSolid("Bilewater Platform 2", "swamp_plat_2",
            ("Shadow_26", "gloom_lift_destroy/gloom_lift_set/gloom_plat_lift destroy"));
        AddSolid("Bilewater Platform 3", "swamp_plat_3",
            ("Shadow_02", "plank_plat_spiked_swamp (1)"));
        
        Categories.Platforming.Add(new PreloadObject("Muck Pod", "swap_bounce_pod",
            ("Shadow_02", "Swamp Bounce Pod")));
        Categories.Platforming.Add(new PreloadObject("Crumbling Moss", "moss_crumble_plat",
                ("Shadow_02", "moss_crumble_plat"))
            .WithConfigGroup(ConfigGroup.CrumblePlat)).SpritePreview = true;

        Categories.Misc.Add(new PreloadObject("Maggot Sack", "maggot_sack",
            ("Shadow_18", "maggot_sack_break (1)"),
            postSpawnAction: MiscFixers.FixBreakable)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable)
            .WithConfigGroup(ConfigGroup.BreakableDecor));

        Categories.Hazards.Add(new PreloadObject("Stake Trap", "bilewater_trap",
                ("Shadow_10", "Swamp Stake Shooter Folder (1)/Swamp Stake Shooter"),
                preloadAction: o => o.transform.SetPositionZ(0.006f),
                postSpawnAction: o =>
                {
                    var fsm = o.LocateMyFSM("Control");
                    fsm.GetState("Fire").AddAction(() => fsm.SetState("Idle"));
                }).WithRotationGroup(RotationGroup.All)
            .WithReceiverGroup(ReceiverGroup.Trap));

        var terrainMask = LayerMask.GetMask("Terrain");
        Categories.Hazards.Add(new PreloadObject("Falling Spike Ball", "falling_spike_ball",
                ("Shadow_11", "stake_trap_spikeball_loose Scene/stake_trap_spikeball_loose"),
                preloadAction: o => o.RemoveComponent<PersistentBoolItem>(),
                postSpawnAction: o =>
                {
                    var fsm = o.LocateMyFSM("Control");
                    
                    var ro = fsm.GetState("Roll Out");
                    ro.DisableAction(6);
                    ro.AddAction(() => fsm.SendEvent("NEXT"), 6);
                    
                    var falling = fsm.GetState("Falling");
                    falling.DisableAction(0);
                    falling.AddAction(() =>
                    {
                        if (Physics2D.Raycast(
                                o.transform.position, 
                                Vector2.down, 
                                1.5f * o.transform.localScale.y, 
                                terrainMask))
                        {
                            fsm.SendEvent("NEXT");
                        }
                    }, 0, true);
                })
            .WithReceiverGroup(ReceiverGroup.Trap)
            .WithConfigGroup(ConfigGroup.Hazards));

        Categories.Hazards.Add(new PreloadObject("Spike Ball", "swing_trap_small",
                ("Shadow_10", "Spike Ball Folder/stake_trap_swing"), preloadAction: o =>
                {
                    o.transform.SetPositionZ(3.65f);
                    o.transform.GetChild(0).GetChild(1).gameObject.SetActive(false);
                    o.transform.GetChild(1).GetChild(0).GetChild(1).gameObject.SetActive(false);
                    o.transform.GetChild(1).GetChild(0).GetChild(2).gameObject.SetActive(false);
                    o.transform.GetChild(1).GetChild(1).GetChild(1).gameObject.SetActive(false);
                    o.transform.GetChild(1).GetChild(1).GetChild(2).gameObject.SetActive(false);
                    o.transform.GetChild(1).GetChild(1).gameObject.AddComponent<PlaceableObject.SpriteSource>();
                }).WithRotationGroup(RotationGroup.All).WithReceiverGroup(ReceiverGroup.Trap)
            .WithConfigGroup(ConfigGroup.Hazards));

        Categories.Hazards.Add(new PreloadObject("Groal's Spike Ball", "swing_trap_spike",
                ("Shadow_18", "Battle Scene/stake_trap_swing_repeater"),
                description: "Only has collision when swinging.",
                preloadAction: HazardFixers.FixSpikeBall)
            .WithConfigGroup(ConfigGroup.Hazards)
            .WithReceiverGroup(ReceiverGroup.SpikeBall));

        Categories.Attacks.Add(new PreloadObject("Groal's Vengeful Spirit", "groal_fireball",
            ("localpoolprefabs_assets_areaswamp.bundle", "Assets/Prefabs/Hornet Enemies/Swamp Shaman Fireball.prefab"),
            notSceneBundle: true,
            postSpawnAction: o =>
            {
                o.transform.SetScaleX(-o.transform.GetScaleX());
                var rb2d = o.GetComponent<Rigidbody2D>();
                var fly = o.LocateMyFSM("Control").GetState("Fly");
                fly.DisableAction(2);
                fly.AddAction(() =>
                {
                    rb2d.linearVelocity = o.transform.rotation * (new Vector3(-28, 0, 0) * o.transform.GetScaleX());
                }, 0, true);
            }).WithRotationGroup(RotationGroup.All));

        Categories.Interactable.Add(new PreloadObject("Wooden Gate", "bile_gate",
                ("Shadow_18", "Battle Scene/Gates/Battle Gate Swamp"))
            .WithConfigGroup(ConfigGroup.CloseableGates)
            .WithReceiverGroup(ReceiverGroup.BattleGate)
            .WithRotationGroup(RotationGroup.Four));

        Categories.Misc.Add(new PreloadObject("Body Sack", "body_sack",
            ("Shadow_27", "Breakable Hang Sack 2"),
            postSpawnAction: MiscFixers.FixBreakable)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable)
            .WithConfigGroup(ConfigGroup.BodySack));
    }

    private static void AddMistObjects()
    {
        AddSolid("Mist Platform 1", "mist_plat_1",
            ("Dust_Maze_01", "grey_metal_floor_plat_float_thin (1)"),
            uiSprite: ResourceUtils.LoadSpriteResource("mist_plat_1"));
        
        AddSolid("Mist Platform 2", "mist_plat_2",
            ("Dust_Maze_01", "grey_metal_floor_plat_float (3)"),
            uiSprite: ResourceUtils.LoadSpriteResource("mist_plat_2"));
        
        AddEnemy("Wraith", "wraith", ("Dust_Maze_01", "Wraith"),
            preloadAction: EnemyFixers.RemoveConstrainPosition,
            postSpawnAction: o =>
            {
                o.LocateMyFSM("Control").GetState("Init").DisableAction(2);
            });
        AddEnemy("Phantom", "phantom", ("Organ_01", "Boss Scene/Phantom"),
            postSpawnAction: EnemyFixers.FixPhantom)
            .WithBroadcasterGroup(BroadcasterGroup.SlamEnemies)
            .WithConfigGroup(ConfigGroup.Slowdown);

        Categories.Hazards.Add(new PreloadObject("Pressure Plate Trap", "dust_trap_spike_plate",
            ("Dust_Maze_01", "Mist Maze Controller/Trap Sets/Trap Set/Dust Trap Spike Plate")));
        Categories.Hazards.Add(new PreloadObject("Falling Spike Trap", "dust_trap_spike_dropper",
            ("Dust_Maze_01", "Mist Maze Controller/Trap Sets/Trap Set/Dust Trap Spike Dropper")));
        Categories.Hazards.Add(new PreloadObject("Mite Trap", "mite_trap",
            ("Dust_Maze_01", "Mist Maze Controller/Trap Sets/Trap Set/Mite Trap")));
        
        Categories.Hazards.Add(new PreloadObject("Organ Spikes", "organ_spikes",
            ("Organ_01", "Spike (7)"))
            .WithRotationGroup(RotationGroup.Four));
        AddSolid("Organ Platform 1", "organ_plat_1", ("Organ_01", "Organ_outer__0012_balcony_side_plat"));
        AddSolid("Organ Platform 2", "organ_plat_2", ("Organ_01", "GameObject (58)/metal_bridge (2)"),
            preloadAction: o =>
            {
                for (var i = 1; i <= 4; i++) o.transform.GetChild(i).gameObject.SetActive(false);
            });
        AddSolid("Organ Platform 3", "organ_plat_3", ("Organ_01", "organ_lift_broken_drop/lift_bottom_broken"),
            preloadAction: o => o.transform.GetChild(3).gameObject.SetActive(false));

        Categories.Interactable.Add(new PreloadObject("Ambient Silkfly", "silkfly_ambient",
            ("Mosstown_02", "Silkfly Ambient")));

        Categories.Interactable.Add(new PreloadObject("Mist Silkfly", "silkfly",
            ("localpoolprefabs_assets_areadustmaze", "Assets/Prefabs/Hornet Enemies/Silkfly Mistmaze.prefab"),
            notSceneBundle: true,
            postSpawnAction: MiscFixers.FixSilkfly)
            .WithBroadcasterGroup(BroadcasterGroup.Activatable)
            .WithConfigGroup(ConfigGroup.Silkfly)
            .WithReceiverGroup(ReceiverGroup.Silkfly));
    }

    private static void AddStepsObjects()
    {
        Categories.Platforming.Add(new PreloadObject("Grey Ring", "harpoon_ring_pinstress",
                ("Coral_34", "Harpoon Ring Pinstress Rope (4)"), postSpawnAction: MiscFixers.FixRing)
            .WithBroadcasterGroup(BroadcasterGroup.HarpoonRings));

        Categories.Platforming.Add(new PreloadObject("Bell of Judgement", "hang_bell",
            ("Coral_32", "shell_plat_hang_bell (4)"), preloadAction: MiscFixers.FixBellSprite)
            .WithConfigGroup(ConfigGroup.Bell));

        Categories.Platforming.Add(new PreloadObject("Bell of the Judged", "hang_bell_citadel",
            ("Song_20b", "sc_plat_hang_bell (5)"), preloadAction: MiscFixers.FixBellSprite)
            .WithConfigGroup(ConfigGroup.Bell));

        AddEnemy("Squirrm", "squirm", ("Coral_36", "Judge Child (1)"),
            postSpawnAction: EnemyFixers.FixSquirrm)
            .WithConfigGroup(ConfigGroup.Squirrm).SpritePreview = true;

        AddEnemy("Judge", "judge", ("Coral_32", "Black Thread States/Normal World/Coral Judge (3)"),
                preloadAction: MiscFixers.AddComponent<EnemyFixers.Judge>,
                postSpawnAction: o => o.LocateMyFSM("Control").GetState("Shield Block")
                    .AddAction(() => o.BroadcastEvent("OnBlock"), 0))
            .WithConfigGroup(ConfigGroup.Judge)
            .WithBroadcasterGroup(BroadcasterGroup.Judge)
            .WithReceiverGroup(ReceiverGroup.Wakeable);

        Categories.Attacks.Add(new PreloadObject("Fire Pillar", "fire_pillar",
            ("localpoolprefabs_assets_areacoral", "Assets/Prefabs/Hornet Bosses/Last Judge Charge Bomb.prefab"),
            notSceneBundle: true,
            sprite: ResourceUtils.LoadSpriteResource("flame_pillar", pivot: new Vector2(0.5f, 0), ppu: 128),
            postSpawnAction: o => o.LocateMyFSM("Control").GetState("Antic").DisableAction(2))
            .WithRotationGroup(RotationGroup.Eight));

        AddEnemy("Last Judge", "last_judge", ("Coral_Judge_Arena", "Boss Scene/Last Judge"),
            postSpawnAction: EnemyFixers.FixLastJudge)
            .WithConfigGroup(ConfigGroup.LastJudge)
            .WithBroadcasterGroup(BroadcasterGroup.LastJudge)
            .WithOutputGroup(OutputGroup.LastJudge);

        Categories.Misc.Add(new PreloadObject("Judge Statue", "judge_statue",
                ("Coral_32", "fossil_judge_break_leanRight"), postSpawnAction: MiscFixers.FixBreakable)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));
        
        Categories.Effects.Add(new PreloadObject("Sandstorm Effect", "sand_effect",
                ("Coral_32", "blown_sand_tiled_set"),
                preloadAction: MiscFixers.FixDecoration,
                sprite: ResourceUtils.LoadSpriteResource("sand", ppu: 75.5f)))
            .WithConfigGroup(ConfigGroup.Decorations);

        Categories.Hazards.Add(new PreloadObject("Sandcarvers", "sandcarver_group",
            ("Coral_11", "Sand Centipede Attacker (10)"), preloadAction: o =>
            {
                o.GetComponent<SpriteRenderer>().color = Color.white;
                o.transform.SetPositionZ(-0.0054f);
                o.transform.SetRotation2D(0);
            }, postSpawnAction: HazardFixers.FixCarvers)
            .WithConfigGroup(ConfigGroup.Sandcarver))
            .SpritePreview = true;

        Categories.Npcs.Add(new PreloadObject("Steel Seer Zi", "steel_seer",
            ("Coral_37", "Room_States/Steel/Steel Sentinel"),
            preloadAction: MiscFixers.FixZi)
            .WithConfigGroup(ConfigGroup.SeerZi)
            .WithBroadcasterGroup(BroadcasterGroup.Npcs));
        
        AddSolid("Blasted Steps Cage", "steps_cage_1",
            ("Coral_32", "Black Thread States/Normal World/Hornet_cage_rect (1)/Holder"));
    }

    private static void AddMiscObjects()
    {
        Categories.Effects.Add(new PreloadObject("Blur Plane", "blur_plane",
            ("Belltown", "BlurPlane"), 
            sprite: ResourceUtils.LoadSpriteResource("blur", ppu: 37.75f),
            description: "Having multiple blur planes together can cause issues.\n" +
                         "It is recommended to disable the vanilla BlurPlane when using a custom one.\n\n" +
                         "Blur Planes can sometimes cause unusual distortion,\n" +
                         "if this happens try adjusting the Blur Plane's scale.",
            preloadAction: MiscFixers.FollowCam)
            .WithScaleAction((_, _) => {})
            .WithConfigGroup(ConfigGroup.BlurPlane))
            .DoIgnoreScale();
        
        var threadEffect = new GameObject("[Architect] Thread Effect");
        threadEffect.SetActive(false);
        Object.DontDestroyOnLoad(threadEffect);
        Categories.Effects.Add(new CustomObject("Thread Effect", "thread_effect", threadEffect,
                description:"Appears when the 'Activate' trigger is run.",
                postSpawnAction: MiscFixers.FixThreadEffect,
                sprite: ResourceUtils.LoadSpriteResource("thread", ppu:64))
            .WithReceiverGroup(ReceiverGroup.ThreadEffect));
        
        PreloadManager.RegisterPreload(new BasicPreload(
            "globalpoolprefabs_assets_all", 
            "Assets/Prefabs/Silk Possession Obj.prefab", o =>
            {
                var effect = Object.Instantiate(o, threadEffect.transform);
                effect.RemoveComponent<DeactivateIfPlayerdataTrue>();
                effect.transform.GetChild(0).gameObject.AddComponent<MiscFixers.KeepInactive>();
                effect.SetActive(true);
            }, notSceneBundle: true));
        
        var blackThreadEffect = new GameObject("[Architect] Black Thread Effect");
        blackThreadEffect.SetActive(false);
        Object.DontDestroyOnLoad(blackThreadEffect);
        Categories.Effects.Add(new CustomObject("Black Thread Effect", "black_thread_effect", blackThreadEffect,
                description:"Appears when the 'Activate' trigger is run.",
                sprite: ResourceUtils.LoadSpriteResource("black_thread", ppu:64))
            .WithReceiverGroup(ReceiverGroup.RuneBomb));
        Object.Instantiate(Effects.BlackThreadEnemyStartEffect, blackThreadEffect.transform)
            .transform.localPosition = Vector3.zero;
        
        Categories.Misc.Add(new PreloadObject("Bone Chest", "bone_chest",
                ("Bone_19", "Bone Chest"),
                postSpawnAction: MiscFixers.FixChest)
            .WithConfigGroup(ConfigGroup.Chest)
            .WithRotationGroup(RotationGroup.Four)
            );
        
        Categories.Misc.Add(new PreloadObject("Citadel Chest", "song_chest",
                ("Song_03", "Chest Scene/Chest"),
                postSpawnAction: MiscFixers.FixChest)
            .WithConfigGroup(ConfigGroup.Chest)
            .WithRotationGroup(RotationGroup.Four)
            );
        
        Categories.Misc.Add(new PreloadObject("Large Citadel Chest", "docks_chest",
                ("Dock_06_Church", "Black Thread States Thread Only Variant/Normal World/City Shard Chest"),
                postSpawnAction: MiscFixers.FixChest)
            .WithConfigGroup(ConfigGroup.Chest)
            .WithRotationGroup(RotationGroup.Four)
            );
        
        Categories.Misc.Add(new PreloadObject("Breakable Wall A", "breakable_wall_2",
            ("Bone_19", "Breakable Wall"),
            preloadAction: o =>
            {
                o.transform.GetChild(0).gameObject.SetActive(false);
                o.transform.GetChild(1).gameObject.SetActive(false);
            },
            postSpawnAction: MiscFixers.FixBreakableWall)
            .WithRotationGroup(RotationGroup.Four)
            .WithConfigGroup(ConfigGroup.BreakableWall)
            .WithBroadcasterGroup(BroadcasterGroup.PersistentBreakable));

        Categories.Misc.Add(new PreloadObject("Breakable Wall B", "breakable_wall",
                ("Aqueduct_03", "Breakable Wall"),
                preloadAction: o =>
                {
                    o.transform.GetChild(0).gameObject.SetActive(false);
                    o.transform.GetChild(1).gameObject.SetActive(false);
                    var col2d = o.GetComponent<BoxCollider2D>();
                    col2d.offset = Vector2.zero;
                    col2d.size = new Vector2(2.25f, 4.25f);
                }, postSpawnAction: MiscFixers.FixBreakableWall)
            .WithRotationGroup(RotationGroup.Four)
            .WithConfigGroup(ConfigGroup.BreakableWall)
            .WithBroadcasterGroup(BroadcasterGroup.PersistentBreakable));

        Categories.Misc.Add(new PreloadObject("Breakable Window", "breakable_window",
                ("Song_20", "Breakable Window"),
                preloadAction: o =>
                {
                    o.transform.GetChild(2).GetChild(2).gameObject.AddComponent<PlaceableObject.SpriteSource>();
                }, postSpawnAction: MiscFixers.FixSimpleBreakableWall,
                uiSprite: ResourceUtils.LoadSpriteResource("window", ppu:70))
            .WithConfigGroup(ConfigGroup.PersistentBreakable)
            .WithBroadcasterGroup(BroadcasterGroup.PersistentBreakable)
            .WithRotationGroup(RotationGroup.Four));
        
        Categories.Misc.Add(new PreloadObject("Rosary Shrine", "rosary_shrine_small",
            ("Bonetown", "rosary_shrine_small"),
            preloadAction: MiscFixers.FocusFirstChild));
        
        Categories.Misc.Add(new PreloadObject("Rosary Bell", "rosary_bell",
            ("Belltown_basement_03", "rosary_cache_bell_ground"),
            preloadAction: o => o.transform.GetChild(1).GetChild(3).SetAsFirstSibling()));

        Categories.Misc.Add(new PreloadObject("Rosary Basket", "rosary_basket",
            ("Bay_Island_Twins", "barnacle_shell_net_break Small Rosary Variant (3)")));

        Categories.Misc.AddStart(new PreloadObject("Toll Bench", "toll_bench",
                ("Under_08", "Understore Toll Bench (2)"),
                preloadAction: MiscFixers.FixTollBench,
                postSpawnAction: MiscFixers.AddBenchEvent)
            .WithConfigGroup(ConfigGroup.Benches)
            .WithBroadcasterGroup(BroadcasterGroup.Benches));

        Categories.Misc.AddStart(new PreloadObject("Full Bell Bench", "bell_bench_full",
            ("Bone_East_15", "bell_bench"),
            preloadAction: o =>
            {
                foreach (var r in o.GetComponentsInChildren<SpriteRenderer>())
                    r.maskInteraction = SpriteMaskInteraction.None;
                o.transform.Find("frame").gameObject.AddComponent<PlaceableObject.SpriteSource>();
            },
            postSpawnAction: o =>
            {
                MiscFixers.AddBenchEvent(o);
                o.transform.Find("bell_toll_machine").name += o.name;
            })
            .WithConfigGroup(ConfigGroup.FullBellBench)
            .WithBroadcasterGroup(BroadcasterGroup.Benches));
        
        Categories.Misc.AddStart(new PreloadObject("Bell Bench", "bell_bench",
                ("Bone_East_15", "bell_bench/RestBench"),
                preloadAction: MiscFixers.FixBench,
                postSpawnAction: MiscFixers.AddBenchEvent)
            .WithConfigGroup(ConfigGroup.BellBench)
            .WithBroadcasterGroup(BroadcasterGroup.Benches));

        Categories.Effects.Add(new PreloadObject("Environment Region", "enviro_region",
            ("Bone_East_15", "bell_bench/Enviro Region Simple"),
            preloadAction: o =>
            {
                o.transform.localScale = new Vector3(2, 2, 2);
                var box = o.GetComponent<BoxCollider2D>();
                box.offset = Vector2.zero;
                box.size = Vector2.one;
            },
            sprite: ResourceUtils.LoadSpriteResource("environment_region", ppu: 200),
            description: "Determines the environment,\n" +
                         "which controls things like ground particles and walking sounds.")
            .WithConfigGroup(ConfigGroup.EnviroRegion));
        
        /*Categories.Misc.AddStart(new PreloadObject("Sack Bench", "sack_bench",
                ("Wisp_04", "Fall Bench Group/Breakable Hang Sack 3"),
                preloadAction: MiscFixers.FixSackBench,
                postSpawnAction: MiscFixers.AddBenchEvent,
                preview: true)
            .WithConfigGroup(ConfigGroup.Benches)
            .WithBroadcasterGroup(BroadcasterGroup.Benches));*/
        
        Categories.Misc.AddStart(new PreloadObject("Bed", "bellhome_bed",
                ("Belltown_Room_Spare", "furnishings/bed"),
                preloadAction: MiscFixers.FixBed,
                postSpawnAction: MiscFixers.FixBedSpawn)
            .WithConfigGroup(ConfigGroup.Benches)
            .WithBroadcasterGroup(BroadcasterGroup.Benches));

        Categories.Interactable.Add(new PreloadObject("Toll Machine", "rosary_toll",
                ("Hang_06_bank", "rosary_cannon/Art/Rosary Cannon Scene/rosary_string_machine"),
                postSpawnAction: MiscFixers.FixToll)
            .WithBroadcasterGroup(BroadcasterGroup.Toll)
            .WithConfigGroup(ConfigGroup.Toll));

        Categories.Effects.Add(new PreloadObject("Reflection Effect", "mirror_effect",
                ("Hang_06b", "new_scene/Reflection_surface"),
                description: "Reflects objects above itself, can be configured\n" +
                             "in the same way as the Custom PNG for custom mirror shapes.",
                preloadAction: MiscFixers.FixSpecialPngs,
                sprite: ResourceUtils.LoadSpriteResource("reflection", ppu: 155))
            .WithConfigGroup(ConfigGroup.Mirror)
            .WithRotationGroup(RotationGroup.All));

        Categories.Effects.Add(new PreloadObject("Silhouette Effect", "silhouette_effect",
                ("Shadow_02", "Shakra Trail Quest Parent/Active/Tracking Trail (2)/Silhouettes Parent/Silhoutte"),
                description: "Silhouette effect from tracking, can be configured\n" +
                             "in the same way as the Custom PNG for custom shapes.",
                preloadAction: MiscFixers.FixSpecialPngs,
                sprite: ResourceUtils.LoadSpriteResource("silhouette", ppu: 155))
            .WithConfigGroup(ConfigGroup.PhysicalPng)
            .WithRotationGroup(RotationGroup.All));

        Categories.Effects.Add(new PreloadObject("Vignette Cutout Effect", "vignette_cutout_effect",
                ("Belltown", "Vignette Cutout (3)"),
                description: "Cuts out part of the vignette, can be used to make areas visible in darkness.",
                preloadAction: MiscFixers.FixSpecialPngs)
            .WithConfigGroup(ConfigGroup.Png)
            .WithRotationGroup(RotationGroup.All)).SpritePreview = true;

        Categories.Effects.Add(new PreloadObject("Memory Silk Effect", "memory_silk_effect",
                ("Coral_Tower_01", "Memory Group/before/thread_memory/thread_memory_starter/strand1/strandbacking (1)"),
                description: "Memory Silk effect from memory entrances, can be configured\n" +
                             "in the same way as the Custom PNG for custom shapes.",
                preloadAction: MiscFixers.FixSpecialPngs,
                sprite: ResourceUtils.LoadSpriteResource("memory", ppu: 155))
            .WithConfigGroup(ConfigGroup.PhysicalPng)
            .WithRotationGroup(RotationGroup.All));
        
        Categories.Effects.Add(new PreloadObject("Sway Effect", "sway_effect",
                ("Tut_02", "green_grass_tri (6)"),
                preloadAction: o =>
                {
                    o.RemoveComponent<GrassCut>();
                    o.transform.GetChild(0).gameObject.AddComponent<PngObject>().ignoreGlow = true;
                    o.transform.GetChild(0).localPosition = Vector3.zero;
                    o.transform.SetPositionZ(-0.1f);
                    o.transform.SetRotation2D(0);
                })
            .WithConfigGroup(ConfigGroup.Sway)
            .WithRotationGroup(RotationGroup.All)).SpritePreview = true;

        Categories.Npcs.Add(new PreloadObject("Gilly NPC", "gilly_npc",
                ("Ant_17", "Gilly"), 
                postSpawnAction: MiscFixers.FixGilly)
            .WithConfigGroup(ConfigGroup.Npcs)
            .WithBroadcasterGroup(BroadcasterGroup.Npcs));

        Categories.Npcs.Add(new PreloadObject("Wandering Seth NPC", "seth_npc",
                ("Coral_10", "Seth Stand NPC"), 
                postSpawnAction: MiscFixers.FixSeth)
            .WithConfigGroup(ConfigGroup.Npcs)
            .WithBroadcasterGroup(BroadcasterGroup.Npcs));

        Categories.Npcs.Add(new PreloadObject("Garmond and Zaza NPC (Ally)", "garmond_zaza",
                ("Song_17", "Garmond Fight Scene/Garmond Fighter"),
                postSpawnAction: MiscFixers.FixGarmond)
            .WithConfigGroup(ConfigGroup.Npcs)
            .WithBroadcasterGroup(BroadcasterGroup.Npcs));

        AddEnemy("Garmond and Zaza (Boss)", "garmond_zaza_boss",
            ("Library_09", "Black Thread States/Normal World/Scene Control/Garmond Scene/Garmond Fighter"),
            preloadAction: o =>
            {
                var anim = o.GetComponent<tk2dSpriteAnimator>();
                anim.defaultClipId = anim.GetClipIdByName("Roar");
            },
            postSpawnAction: MiscFixers.FixGarmondBoss)
            .WithConfigGroup(ConfigGroup.GarmondBoss)
            .WithBroadcasterGroup(BroadcasterGroup.Bosses);

        AddEnemy("Lost Garmond", "lost_garmond",
            ("Coral_33", "Black Thread States/Black Thread World/Garmond Scenes/Garmond Black Threaded Scene/Garmond Black Threaded Fighter"),
            preloadAction: EnemyFixers.FixLostGarmondPreload,
            postSpawnAction: EnemyFixers.FixLostGarmond)
            .WithConfigGroup(ConfigGroup.Bosses)
            .WithBroadcasterGroup(BroadcasterGroup.Bosses);

        Categories.Misc.Add(new PreloadObject("Shakra Ring", "mapper_ring",
                ("Shadow_02",
                    "Mapper/Mapper_ambient_rings/rings/mapper extra rings/mapper rings/Mapper_Ring_world (3)"),
                preloadAction: MiscFixers.MarkRing)
            .WithConfigGroup(ConfigGroup.MapperRing)
            .WithBroadcasterGroup(BroadcasterGroup.MapperRing)
            .WithReceiverGroup(ReceiverGroup.MapperRing)
            .WithInputGroup(InputGroup.Velocity));

        Categories.Attacks.Add(new PreloadObject("Shakra Ring Projectile", "shakra_ring_projectile",
            ("localpoolprefabs_assets_mapper", "Assets/Prefabs/Hornet Bosses/Shakra Ring Friendly.prefab"), 
            postSpawnAction: o => o.LocateMyFSM("Control").GetState("Fly").DisableAction(3),
            notSceneBundle: true)
            .WithConfigGroup(ConfigGroup.ShakraRing)
            .WithInputGroup(InputGroup.Velocity)
            .WithReceiverGroup(ReceiverGroup.Velocity));
        
        Categories.Misc.Add(new PreloadObject("Partial Silk Spool", "silk_spool_take_partial",
            ("Dust_Maze_01", "break_spool_upright (2)")).WithConfigGroup(ConfigGroup.PersistentUsable));
        
        Categories.Misc.Add(new PreloadObject("Silk Spool", "silk_spool_take",
            ("Hang_01", "Thread Spinner")).WithConfigGroup(ConfigGroup.SilkSpool));
        
        Categories.Misc.Add(new PreloadObject("Reaper Silk Bundle", "reaper_silk_chunk",
            ("globalpoolprefabs_assets_all", "Assets/Prefabs/Items/Reaper Silk Bundle.prefab"),
            notSceneBundle: true));

        Categories.Interactable.Add(new PreloadObject("Needolin Gate", "weaver_gate",
            ("Weave_04", "top set/Song_Gate_set (2)"),
            preloadAction: o =>
            {
                o.transform.SetLocalPositionZ(3.7316f);
                
                for (var i = 3; i <= 16; i++) o.transform.GetChild(i).gameObject.SetActive(false);
                o.transform.GetChild(18).gameObject.SetActive(false);
                for (var i = 20; i <= 24; i++) o.transform.GetChild(i).gameObject.SetActive(false);
                o.transform.GetChild(31).gameObject.SetActive(false);
                o.transform.GetChild(32).gameObject.SetActive(false);

                o.transform.GetChild(19).gameObject.AddComponent<PlaceableObject.SpriteSource>();
            }).WithConfigGroup(ConfigGroup.NeedolinGate));

        Categories.Interactable.Add(new PreloadObject("Weaver Lift", "weaver_teleporter", 
            ("Weave_02", "Group/weaver_lift_mid"),
            preloadAction: MiscFixers.FixWeaverLift)
            .WithConfigGroup(ConfigGroup.Teleporter)
            .WithBroadcasterGroup(BroadcasterGroup.Activatable));
        
        AddEnemy("Servitor Ignim", "servitor_small", ("Weave_04", "Weaver Servitor (2)"),
            preloadAction: EnemyFixers.FixServitorIgnim);

        AddEnemy("Servitor Boran", "servitor_large", ("Peak_04d", "Weaver Servitor Large"),
            preloadAction: EnemyFixers.FixServitorBoran,
            postSpawnAction: o =>
            {
                var valid = false;
                var rb2d = o.GetComponent<Rigidbody2D>();
                var fsm = o.LocateMyFSM("Control");
                fsm.GetState("Roll Away").AddAction(Mark); 
                fsm.GetState("Roll Away").AddAction(Correct, everyFrame:true); 
                fsm.GetState("Roll Toward").AddAction(Mark);
                fsm.GetState("Roll Toward").AddAction(Correct, everyFrame:true);
                return;

                void Mark()
                {
                    valid = true;
                }

                void Correct()
                {
                    if (valid)
                    {
                        valid = false;
                        return;
                    }
                    if (rb2d.linearVelocityX == 0) fsm.SendEvent("END");
                }
            })
            .WithConfigGroup(ConfigGroup.Boran);

        Categories.Attacks.Add(new PreloadObject("Servitor Blast", "servitor_blast",
            ("Peak_04d", "Weaver Servitor Large"), postSpawnAction: o =>
            {
                o.RemoveComponent<HealthManager>();
                o.RemoveComponentsInChildren<tk2dSpriteAnimator>();
                o.RemoveComponentsInChildren<tk2dSprite>();
                o.RemoveComponentsInChildren<MeshRenderer>();
                o.RemoveComponentsInChildren<Rigidbody2D>();
                o.RemoveComponent<BoxCollider2D>();
                o.transform.Find("Head Collider").gameObject.RemoveComponent<CircleCollider2D>();
                var fsm = o.LocateMyFSM("Control");
                var shoot = fsm.GetState("Shoot");
                shoot.DisableAction(8);
                shoot.DisableAction(9);
                fsm.fsm.startState = "Shoot Recover";
                var sr = fsm.GetState("Shoot Recover");
                for (var i = 0; i <= 19; i++) sr.DisableAction(i);
                sr.transitions = [];
            }, description: "Activates when the 'Fire' trigger is run, just the blast effect")
            .WithRotationGroup(RotationGroup.All)
            .WithReceiverGroup(ReceiverGroup.Blast)
            .WithConfigGroup(ConfigGroup.Damager)).SpritePreview = true;

        Categories.Interactable.Add(new PreloadObject("Silk Lever", "silk_lever",
            ("Weave_12", "weaver_lift_power_chamber/switches/Lever_Left"), 
            preloadAction: InteractableFixers.FixSilkLever)
            .WithConfigGroup(ConfigGroup.SilkLever)
            .WithBroadcasterGroup(BroadcasterGroup.Levers)
            .WithRotationGroup(RotationGroup.Eight));

        Categories.Misc.Add(new PreloadObject("Physics Bell 1", "physics_bell_1",
            ("Belltown", "pushable_bell_set/Small_Bell_push"))).SpritePreview = true;

        Categories.Misc.Add(new PreloadObject("Physics Bell 2", "physics_bell_2",
            ("Belltown", "pushable_bell_set/Small_Bell_push (2)"))).SpritePreview = true;

        Categories.Misc.Add(new PreloadObject("Physics Bell 3", "physics_bell_3",
            ("Belltown", "pushable_bell_set/Small_Bell_push (4)"))).SpritePreview = true;

        Categories.Misc.Add(new PreloadObject("Silkcatcher", "silkcatcher_plant",
            ("Ant_04", "Silkcatcher Plant")));

        /*
        Categories.Misc.Add(new PreloadObject("Ant Region", "ant_region",
            ("Ant_04", "Ant Region (10)")));*/
        
        Categories.Misc.Add(new PreloadObject("Silkdew", "silkcatcher_dew",
            ("Clover_06", "Group/Clover_Silk_Pod")));

        Categories.Interactable.Add(new PreloadObject("Shakra Summon Pole", "mapper_pole",
                ("Greymoor_08_mapper", "Mapper Call Pole"),
                postSpawnAction: InteractableFixers.FixShakraPole)
            .WithBroadcasterGroup(BroadcasterGroup.Activatable));

        AddEnemy("Shakra (Boss)", "shakra_boss",
                ("Greymoor_08_mapper", "Mapper Spar NPC"),
                postSpawnAction: EnemyFixers.FixShakra)
            .WithConfigGroup(ConfigGroup.ShakraBoss);

        Categories.Npcs.Add(new PreloadObject("Shakra NPC (Ally)", "shakra",
                ("Shellwood_01",
                    "Black Thread States/Black Thread World/Shakra Guard Scene/Scene Folder/Mapper StandGuard NPC"),
                postSpawnAction: MiscFixers.FixShakra)
            .WithConfigGroup(ConfigGroup.Shakra)
            .WithBroadcasterGroup(BroadcasterGroup.Npcs));

        Categories.Misc.Add(new PreloadObject("Shakra Lamp", "shakra_lamp",
            ("Belltown", "Mapper Control/Mapper Scenery/Mapper_lamp"),
            preloadAction: o =>
            {
                o.transform.GetChild(0).GetChild(0).GetChild(0).name = "[Architect] Lamp Part";
                EnemyFixers.KeepActive(o);
            })).SpritePreview = true;

        Categories.Npcs.Add(new PreloadObject("Second Sentinel NPC (Ally)", "second_sentinel_ally",
            ("Song_25", "Song Knight Control/Song Knight Present/Song Knight BattleEncounter"),
            postSpawnAction: MiscFixers.FixSecondSentinelAlly));

        AddEnemy("Second Sentinel (Boss)", "second_sentinel_boss",
            ("Hang_17b", "Boss Scene - To Additive Load/Song Knight"),
            postSpawnAction: EnemyFixers.FixSecondSentinelBoss)
            .WithConfigGroup(ConfigGroup.Bosses);

        Categories.Npcs.Add(new PreloadObject("Pilgrim Preacher", "pilgrim_preacher",
                ("Song_Enclave",
                    "Black Thread States/Normal World/Enclave States/States/Level 1/Enclave Simple NPC Tall"),
                preloadAction: MiscFixers.FixSongclavePilgrim)
            .WithConfigGroup(ConfigGroup.Npcs)
            .WithBroadcasterGroup(BroadcasterGroup.Npcs));

        Categories.Npcs.Add(new PreloadObject("Humble Pilgrim", "humble_pilgrim",
                ("Song_Enclave",
                    "Black Thread States/Normal World/Enclave States/States/Level 2/Enclave Simple NPC Short Horned"),
                preloadAction: MiscFixers.FixSongclavePilgrim)
            .WithConfigGroup(ConfigGroup.Npcs)
            .WithBroadcasterGroup(BroadcasterGroup.Npcs));

        Categories.Npcs.Add(new PreloadObject("Dejected Pilgrim", "dejected_pilgrim",
                ("Song_Enclave",
                    "Black Thread States/Black Thread World/Enclave Act 3 basic talk NPC/Present/Enclave Simple NPC Standard"),
                preloadAction: o =>
                {
                    o.transform.SetPositionZ(0.005f);
                    o.transform.GetChild(4).gameObject.SetActive(false);
                    MiscFixers.FixSongclavePilgrim(o);
                })
            .WithConfigGroup(ConfigGroup.Npcs)
            .WithBroadcasterGroup(BroadcasterGroup.Npcs));

        Categories.Npcs.Add(new PreloadObject("Worried Pilgrim", "worried_pilgrim",
                ("Song_Enclave",
                    "Black Thread States/Black Thread World/Enclave Simple NPC Large"),
                preloadAction: o =>
                {
                    o.transform.GetChild(2).gameObject.SetActive(false);
                    MiscFixers.FixSongclavePilgrim(o);
                })
            .WithConfigGroup(ConfigGroup.Npcs)
            .WithBroadcasterGroup(BroadcasterGroup.Npcs));

        Categories.Npcs.Add(new PreloadObject("Scared Pilgrim", "scared_pilgrim",
                ("Song_Enclave",
                    "Black Thread States/Normal World/Enclave States/States/Level 1/Enclave Pilgrim Small"),
                preloadAction: o =>
                {
                    o.transform.GetChild(4).gameObject.SetActive(false);
                    o.transform.GetChild(5).gameObject.SetActive(false);
                    MiscFixers.FixSongclavePilgrim(o);
                })
            .WithConfigGroup(ConfigGroup.Npcs)
            .WithBroadcasterGroup(BroadcasterGroup.Npcs));

        Categories.Npcs.Add(new PreloadObject("Quiet Pilgrim", "quiet_pilgrim",
                ("Bonetown", "Black Thread States/Normal World/Generic Pilgrim Control/Generic Pilgrim Round"),
                postSpawnAction: MiscFixers.FixQuietPilgrim)
            .WithConfigGroup(ConfigGroup.Npcs)
            .WithBroadcasterGroup(BroadcasterGroup.Npcs));

        Categories.Npcs.Add(new PreloadObject("Caretaker NPC", "caretaker",
                ("Song_Enclave",
                    "Black Thread States/Normal World/Enclave States/States/Level 1/Enclave Caretaker"),
                preloadAction: MiscFixers.FixCaretaker)
            .WithConfigGroup(ConfigGroup.Caretaker)
            .WithBroadcasterGroup(BroadcasterGroup.Npcs));

        Categories.Npcs.Add(new PreloadObject("Sherma NPC", "sherma_1",
                ("Song_Enclave",
                    "Black Thread States/Normal World/Enclave States/States/Level 2/Sherma Enclave NPC"),
                preloadAction: MiscFixers.FixSherma)
            .WithConfigGroup(ConfigGroup.Sherma)
            .WithBroadcasterGroup(BroadcasterGroup.Npcs));

        Categories.Npcs.Add(new PreloadObject("Caretaker Sherma NPC", "sherma_2",
                ("Song_Enclave",
                    "Black Thread States/Black Thread World/Enclave Act 3/Sherma Caretaker"),
                preloadAction: MiscFixers.FixShermaCaretaker)
            .WithConfigGroup(ConfigGroup.Npcs)
            .WithBroadcasterGroup(BroadcasterGroup.Npcs));

        Categories.Platforming.Add(new PreloadObject("Updraft", "updraft_region",
                ("Ant_19", "Updraft Region (1)"),
                preloadAction: MiscFixers.FixUpdraft,
                sprite: ResourceUtils.LoadSpriteResource("updraft", ppu: 112),
                uiSprite: ResourceUtils.LoadSpriteResource("updraft_ui"))
            .WithConfigGroup(ConfigGroup.Updraft)
            .WithRotateAction(MiscFixers.DelayRotation));

        AddEnemy("Snitchfly", "snitchfly",
                ("Bonetown", "Black Thread States/Black Thread World/Thief Scene/Rosary Thief Group/Rosary Thief"),
                postSpawnAction: o =>
                {
                    o.LocateMyFSM("Rummage Voice").enabled = false;
                    o.LocateMyFSM("Control").GetState("Left").AddAction(() => o.BroadcastEvent("OnFlee"), 0);
                }).WithBroadcasterGroup(BroadcasterGroup.Snitchfly)
            ;

        AddEnemy("Summoned Saviour", "summoned_saviour",
            ("Bone_Steel_Servant", "Steel Servant Scene/Battle Scene/Wave 1/Abyss Mass"),
            postSpawnAction: EnemyFixers.FixSummonedSaviour)
            .WithBroadcasterGroup(BroadcasterGroup.Bosses)
            .WithConfigGroup(ConfigGroup.Bosses);

        Categories.Effects.Add(new PreloadObject("Black Thread Strand", "black_thread_strand",
                ("Song_19_entrance", "Black Thread States/Black Thread World/black_thread_strand"),
                preloadAction: MiscFixers.FixBlackStrand,
                sprite: ResourceUtils.LoadSpriteResource("black_thread_strand", ppu: 75.5f)))
            .DoIgnoreScale()
            .WithRotationGroup(RotationGroup.All)
            .WithConfigGroup(ConfigGroup.BlackStrand);

        Categories.Platforming.Add(new PreloadObject("Scales of Judgement", "scales_platforms",
            ("Song_19_entrance", "Scales Plat (2)"),
            uiSprite: ResourceUtils.LoadSpriteResource("scales"))
            .WithConfigGroup(ConfigGroup.Scales)
            .WithReceiverGroup(ReceiverGroup.Scales));
        
        Categories.Misc.Add(new PreloadObject("Greymoor Lamp", "greymoor_lamp",
                ("Greymoor_03", "break_grey_lamp_dual_twist (1)"), postSpawnAction: MiscFixers.FixBreakable)
            .WithConfigGroup(ConfigGroup.BreakableDecor)
            .WithRotationGroup(RotationGroup.Four)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));
        Categories.Misc.Add(new PreloadObject("Vaults Lamp", "vault_lamp",
                ("Library_04", "library_lamp_stand (1)"), postSpawnAction: MiscFixers.FixBreakable)
            .WithConfigGroup(ConfigGroup.BreakableDecor)
            .WithRotationGroup(RotationGroup.Four)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));
        Categories.Misc.Add(new PreloadObject("Vaults Wall Lamp", "vault_w_lamp",
                ("Library_04", "library_lamp_wall (2)"), postSpawnAction: MiscFixers.FixBreakable)
            .WithConfigGroup(ConfigGroup.BreakableDecor)
            .WithRotationGroup(RotationGroup.Four)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));
        Categories.Misc.Add(new PreloadObject("Citadel Lamp", "citadel_lamp",
                ("Coral_10", "Black Thread States/Normal World/Hornet_way_pole_harp (9)"),
                postSpawnAction: MiscFixers.FixBreakable)
            .WithConfigGroup(ConfigGroup.BreakableDecor)
            .WithRotationGroup(RotationGroup.Four)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));
        Categories.Misc.Add(new PreloadObject("Verdania Lamp", "verdania_lamp",
                ("Clover_04b", "break_grey_lamp_harp"),
                postSpawnAction: MiscFixers.FixBreakable)
            .WithConfigGroup(ConfigGroup.BreakableDecor)
            .WithRotationGroup(RotationGroup.Four)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));
        Categories.Misc.Add(new PreloadObject("Ducts Lamp", "ducts_lamp",
                ("Aqueduct_03", "organ lamp (4)"),
                preloadAction: o =>
                {
                    o.transform.SetPositionZ(0.009f);
                    var bc2d = o.AddComponent<BoxCollider2D>();
                    bc2d.size = new Vector2(1.64f, 2.5f);
                    bc2d.offset = new Vector2(0, 0.95f);
                    o.GetComponent<SpriteRenderer>().color = Color.white;
                },
                postSpawnAction: MiscFixers.FixBreakable)
            .WithConfigGroup(ConfigGroup.BreakableDecor)
            .WithRotationGroup(RotationGroup.Four)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));
        Categories.Misc.Add(new PreloadObject("Ducts Wall Lamp", "ducts_wall_lamp",
                ("Aqueduct_03", "organ lamp_mounted"),
                postSpawnAction: MiscFixers.FixBreakable)
            .WithConfigGroup(ConfigGroup.BreakableDecor)
            .WithRotationGroup(RotationGroup.Four)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));

        Categories.Misc.Add(new PreloadObject("Petrified Pilgrim 1", "pilgrim_petrified_1", 
            ("Coral_10", "pilgrim_fossil_break_larvae (4)"),
            postSpawnAction: MiscFixers.FixBreakable)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));

        Categories.Misc.Add(new PreloadObject("Petrified Pilgrim 2", "pilgrim_petrified_2", 
            ("Coral_10", "pilgrim_fossil_break_curved_horn"),
            postSpawnAction: MiscFixers.FixBreakable)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));
        
        var explosion = new GameObject("[Architect] Explosion");
        explosion.SetActive(false);
        Object.DontDestroyOnLoad(explosion);
        Categories.Attacks.Add(new CustomObject("Explosion", "explosion", explosion,
                description:"Appears when the 'Activate' trigger is run.",
                sprite: ResourceUtils.LoadSpriteResource("explosion", ppu:82))
            .WithReceiverGroup(ReceiverGroup.RuneBomb)
            .WithRotationGroup(RotationGroup.All)
            .WithConfigGroup(ConfigGroup.EnemyDamager));
        
        PreloadManager.RegisterPreload(new BasicPreload(
            "localpoolprefabs_assets_shared.bundle", 
            "Assets/Prefabs/Enemies/Generic Attacks/Gas Explosion Recycle M.prefab", o =>
            {
                var was = o.activeSelf;
                o.SetActive(false);
                Object.Instantiate(o, explosion.transform);
                if (was) o.SetActive(true);
            }, notSceneBundle: true));
        
        Categories.Interactable.Add(new PreloadObject("Bind Source (Stab)", "bind_source",
                ("Greymoor_20c", "Crest Get Shrine"), postSpawnAction: InteractableFixers.FixBindSource,
                sprite: ResourceUtils.LoadSpriteResource("bind_source", ppu:33))
            .WithConfigGroup(ConfigGroup.BindSource)
            .WithReceiverGroup(ReceiverGroup.BindSource)
            .WithBroadcasterGroup(BroadcasterGroup.BindSourceStab));
        
        Categories.Interactable.Add(new PreloadObject("Bind Source (Stand)", "bind_source_stand",
                ("Shellwood_10", "Ability Scene (1)/Shrine Weaver Ability"),
                postSpawnAction: InteractableFixers.FixBindSourceStand,
                sprite: ResourceUtils.LoadSpriteResource("bind_source", ppu:33))
            .WithConfigGroup(ConfigGroup.Dialogue)
            .WithBroadcasterGroup(BroadcasterGroup.BindSourceStand));
        
        Categories.Enemies.Add(new PreloadObject("Void Mass", "void_mass_citadel",
                ("Song_15", "Black Thread States/Black Thread World/Black_Thread_Core_Citadel"),
                preloadAction: o => o.transform.rotation = Quaternion.Euler(0, 0, -15),
                postSpawnAction: EnemyFixers.KeepActive,
                uiSprite: ResourceUtils.LoadSpriteResource("void_mass", ppu: 64))
            .WithReceiverGroup(ReceiverGroup.Enemies)
            .WithBroadcasterGroup(BroadcasterGroup.Enemies)
            .WithConfigGroup(ConfigGroup.Enemies)
            .WithOutputGroup(OutputGroup.Enemies)
            .WithRotationGroup(RotationGroup.All));

        Categories.Platforming.Add(new PreloadObject("Small Bell", "bell_s",
                ("Bone_01c", "bell_bench/frame/small_bell Parent"),
                preloadAction: o =>
                {
                    o.transform.SetPositionZ(-0.114f);
                    foreach (var sr in o.GetComponentsInChildren<SpriteRenderer>()) 
                        sr.maskInteraction = SpriteMaskInteraction.None;
                }, postSpawnAction: o =>
                {
                    var fsm = o.transform.GetChild(1).gameObject.LocateMyFSM("interactive_bell");
                    fsm.fsmTemplate = null;
                    fsm.GetState("Apply Force").AddAction(() => o.BroadcastEvent("OnHit"), 0);
                }))
            .WithConfigGroup(ConfigGroup.Decorations)
            .WithBroadcasterGroup(BroadcasterGroup.Hittable);

        Categories.Platforming.Add(new PreloadObject("Large Bell", "bell_l",
            ("Bone_01c", "bell_bench/frame/Bell Main Parent"),
            preloadAction: o =>
            {
                o.transform.SetPositionZ(-0.004f);
                o.transform.GetChild(2).gameObject.AddComponent<PlaceableObject.SpriteSource>();
                o.transform.GetChild(2).GetChild(1).GetComponent<SpriteRenderer>().enabled = false;
                o.transform.GetChild(2).GetChild(3).gameObject.SetActive(false);
                foreach (var sr in o.GetComponentsInChildren<SpriteRenderer>()) 
                    sr.maskInteraction = SpriteMaskInteraction.None;
            }, postSpawnAction: o =>
            {
                var fsm = o.transform.GetChild(2).gameObject.LocateMyFSM("interactive_bell");
                fsm.fsmTemplate = null;
                fsm.GetState("Apply Force").AddAction(() => o.BroadcastEvent("OnHit"), 0);
            }))
            .WithConfigGroup(ConfigGroup.Decorations)
            .WithBroadcasterGroup(BroadcasterGroup.Hittable);

        Categories.Misc.Add(new PreloadObject("Hornet Cocoon", "hornet_cocoon",
            ("herodynamic_assets_all", "Assets/Prefabs/Heroes/Hornet Cocoon Corpse.prefab"),
            preloadAction: o => 
                o.transform.GetChild(0).GetChild(1).GetChild(0).gameObject.AddComponent<PlaceableObject.SpriteSource>(),
            postSpawnAction: o =>
            {
                o.GetComponent<HitResponse>().OnHit.AddListener(() => o.BroadcastEvent("OnHit"));
                o.GetComponent<PlayMakerFSM>().GetState("Break").AddAction(() => o.BroadcastEvent("OnHit"));
            },
            notSceneBundle: true)
            .WithRotationGroup(RotationGroup.All)
            .WithConfigGroup(ConfigGroup.Cocoon)
            .WithBroadcasterGroup(BroadcasterGroup.Hittable)).SpritePreview = true;

        Categories.Misc.Add(new PreloadObject("Double Harp Tablet", "weaver_harp_sign_double",
                ("Mosstown_02", "lore_tablet"),
                description: "Use <br> for a new line, <page> for a new page,\n" +
                             "and <hpage> for one where Hornet speaks.\n\n" +
                             "Use <color>, <b>, <i>, <s> and <u> to format text.\n" +
                             "For example: '<b><color=#FF0000>YOU</color></b>'",
                preloadAction: o =>
                    o.transform.GetChild(1).GetChild(1).gameObject.AddComponent<PlaceableObject.SpriteSource>(),
                postSpawnAction: o => o.transform.GetChild(0).name = o.name + " Bone Sign")
            .WithConfigGroup(ConfigGroup.DoubleLoreTablet));

        Categories.Misc.Add(new PreloadObject("Harp Tablet", "weaver_harp_sign",
                ("Shellwood_10", "weaver_harp_sign"),
                description: "Use <br> for a new line, <page> for a new page,\n" +
                             "and <hpage> for one where Hornet speaks.\n\n" +
                             "Use <color>, <b>, <i>, <s> and <u> to format text.\n" +
                             "For example: '<b><color=#FF0000>YOU</color></b>'",
                preloadAction: o =>
                    o.transform.GetChild(1).gameObject.AddComponent<PlaceableObject.SpriteSource>())
            .WithConfigGroup(ConfigGroup.LoreTablets));

        Categories.Misc.Add(new PreloadObject("Coral Tablet", "coral_tablet",
                ("Coral_Tower_01", "Coral Crust Lore Tablet"),
                preloadAction: InteractableFixers.FixCoralNut,
                postSpawnAction: InteractableFixers.FixActivator)
            .WithBroadcasterGroup(BroadcasterGroup.ActiveDeactivatable)
            .WithConfigGroup(ConfigGroup.LoreTablets));

        Categories.Misc.Add(new PreloadObject("Trobbio Sign", "trobbio_sign",
            ("Library_13", "Grand Stage Scene/First_Stage/Post_defeat_set/trobbio_signpost"),
            preloadAction: o =>
            {
                EnemyFixers.RemoveConstrainPosition(o);
                o.transform.SetPositionZ(0);
            }, postSpawnAction: o => o.GetComponent<HitResponse>().enabled = true).WithConfigGroup(ConfigGroup.LoreTablets));

        Categories.Misc.Add(new PreloadObject("Mushroom Tablet", "mushroom_tablet",
            ("Aqueduct_05", "Mr_Mush_Tablet_St/Mr Mushroom Tablet"),
            preloadAction: o =>
            {
                o.transform.SetPositionZ(0);
                o.AddComponent<MiscFixers.MushroomTablet>();
            }).WithConfigGroup(ConfigGroup.Dialogue)
        .WithReceiverGroup(ReceiverGroup.MushTablet)
        .WithBroadcasterGroup(BroadcasterGroup.Finishable)
        .WithFlipAction(MiscFixers.FlipBasicNpc));

        Categories.Misc.Add(new PreloadObject("Abyss Tablet", "abyss_tablet",
            ("Abyss_02b", "Abyss_lore_stone")
        ).WithConfigGroup(ConfigGroup.LoreTablets)
        .WithFlipAction(MiscFixers.FlipBasicNpc));
    }

    private static void AddMemoriumObjects()
    {
        AddSolid("Memorium Platform 1", "memorium_plat_2", 
            ("Arborium_03", "hanging_gardens_plat_float_metal_small (3)"));
        AddSolid("Memorium Platform 2", "memorium_plat_1", ("Arborium_03", "Arborium Plat Mid"));
        
        AddEnemy("Memoria", "memoria", ("Arborium_03", "Arborium Keeper"),
            preloadAction: EnemyFixers.FixFlyin);

        AddEnemy("Huge Flea", "huge_flea", ("Arborium_08", "Giant Flea Scene/Giant Flea"),
            postSpawnAction: EnemyFixers.FixGiantFlea)
            .WithBroadcasterGroup(BroadcasterGroup.Bosses)
            .WithConfigGroup(ConfigGroup.HugeFlea);
    }
    
    private static void AddCogworksObjects()
    {
        Categories.Hazards.Add(new PreloadObject("Fan", "fan_hazard", ("Under_03", "fan_hazard"), 
                preloadAction: HazardFixers.FixFan).WithConfigGroup(ConfigGroup.Hazards));

        Categories.Hazards.Add(new PreloadObject("Small Cog", "spike_cog_1",
                ("Cog_04", "cog_rail_hazard (9)/cog"), preloadAction: HazardFixers.FixCog)
            .WithConfigGroup(ConfigGroup.Cogs));

        Categories.Hazards.Add(new PreloadObject("Large Grey Cog", "spike_cog_2",
                ("Cog_04", "Spike_cog_set_core (5)/Spike Cog 2"), 
                preloadAction: HazardFixers.FixLargeCog,
                postSpawnAction: HazardFixers.FixLargeCogAfterSpawn)
            .WithConfigGroup(ConfigGroup.Cogs));
        
        Categories.Hazards.Add(new PreloadObject("Large Gold Cog", "spike_cog_3",
                ("Cog_04", "Spike_cog_set_core (5)/Spike Cog 3 (1)"), 
                preloadAction: HazardFixers.FixLargeCog,
                postSpawnAction: HazardFixers.FixLargeCogAfterSpawn)
            .WithConfigGroup(ConfigGroup.Cogs));

        Categories.Interactable.Add(new PreloadObject("Cog Lever", "harpoon_ring_citadel",
                ("Cog_04", "cog_lever"), preloadAction: InteractableFixers.FixCogLeverPreload,
                postSpawnAction: InteractableFixers.FixCogLever)
            .WithBroadcasterGroup(BroadcasterGroup.Levers)
            .WithConfigGroup(ConfigGroup.Levers));

        Categories.Interactable.Add(new PreloadObject("Reusable Cog Lever", "reusable_cog_lever",
                ("Cog_09", "puzzle cylinders/Cog_Choir_Cylinder/Anim Offset/Cog 1/puzzle cog lever"),
                preloadAction: o =>
                {
                    o.transform.GetChild(3).SetAsFirstSibling();
                    o.transform.SetPositionZ(-0.46f);
                },
                postSpawnAction: InteractableFixers.FixReusableCogLever)
            .WithBroadcasterGroup(BroadcasterGroup.Activatable));

        AddEnemy("Cogwork Choirbug", "song_auto_1",
            ("Cog_04", "Black Thread States Thread Only Variant/Normal World/Song Automaton 01"));
        
        AddEnemy("Cogwork Defender", "cogwork_defender",
            ("Cog_06", "Song Automaton Shield"),
            postSpawnAction: o => o.LocateMyFSM("Control").GetState("Init").DisableAction(1));

        AddEnemy("Cogwork Spine", "cogwork_spine",
            ("Cog_05", "Battle Scene/Wave 2/Song Automaton Fly Spike"),
            preloadAction: EnemyFixers.FixCogworkSpine).WithConfigGroup(ConfigGroup.Patroller);
        
        AddEnemy("Cogwork Cleanser", "song_auto_2",
            ("Cog_04", "Black Thread States Thread Only Variant/Black Thread World/Group (1)/Song Automaton 02"));
        AddEnemy("Cogwork Crawler", "song_auto_crawl",
            ("Cog_04", "Song Automaton Goomba"), preloadAction:EnemyFixers.RemoveConstrainPosition)
            .WithRotateAction((obj, rot) =>
            {
                if (Mathf.RoundToInt(rot / 180) != 1) return;
                obj.transform.SetScaleY(-obj.transform.GetScaleY());
                obj.transform.SetRotation2D(obj.transform.GetRotation2D() + rot - 180);
            }).WithRotationGroup(RotationGroup.Vertical);
        
        AddEnemy("Cogworker", "cogworker",
            ("Cog_07", "Black Thread States/Normal World/Song Automaton Fly (3)"),
            preloadAction: o =>
            {
                var anim = o.GetComponent<tk2dSpriteAnimator>();
                anim.defaultClipId = anim.GetClipIdByName("Battler");
            },
            postSpawnAction: EnemyFixers.FixCogworker)
            .WithConfigGroup(ConfigGroup.Cogworker);

        Categories.Utility.Add(new PreloadObject("Cogworker Site", "cogworker_site",
            ("Cog_07", "Black Thread States/Normal World/Song Automaton Fly Spot"),
            preloadAction: MiscFixers.FixRotation)
            .WithRotationGroup(RotationGroup.All));
        
        AddEnemy("Cogwork Clapper", "cog_clapper",
            ("Cog_07", "Black Thread States/Normal World/Repairable Scene/Song Automaton Ball (1)"),
            preloadAction: EnemyFixers.FixCogworkClapperAnim,
            postSpawnAction: EnemyFixers.FixCogworkClapper);
        
        AddSolid("Cogworks Platform 1", "cog_plat_1", 
            ("Cog_04", "cog_plat_float_tiny (1)"),
            preloadAction: MiscFixers.FocusFirstChild);
        AddSolid("Cogworks Platform 2", "cog_plat_2", 
            ("Cog_04", "cog_plat_float (2)"),
            preloadAction: MiscFixers.FocusFirstChild);

        GameObject cogPlatSpike = null;
        PreloadManager.RegisterPreload(new BasicPreload("Cog_04", "Spike Collider (6)", 
            o => cogPlatSpike = o));
        AddSolid("Cogworks Platform 3", "cog_plat_3", 
            ("Cog_04", "cog_plat_side_type (1)"),
            postSpawnAction: o =>
            {
                o.transform.GetChild(0).gameObject.AddComponent<NoClamberRegion>();
                Object.Instantiate(cogPlatSpike, o.transform)
                    .transform.localPosition = new Vector3(0.78f, 5.26f, 0.1317f);
            });

        Categories.Interactable.Add(new PreloadObject("Bell Lock", "bell_lock",
            ("Arborium_10", "Music Box Sequence - EDITED/bells/music_box_support"),
            preloadAction: o =>
            {
                o.GetComponentInChildren<Rigidbody2D>(true).constraints = RigidbodyConstraints2D.FreezeAll;
                o.transform.SetPositionZ(0.1237f);
            },
            postSpawnAction: o =>
            {
                var bp = o.GetComponentInChildren<BouncePod>();
                bp.InertHit += () => o.BroadcastEvent("OnHit");
                bp.BounceHit += () => o.BroadcastEvent("OnHit");
            })
            .WithConfigGroup(ConfigGroup.BellPod)
            .WithReceiverGroup(ReceiverGroup.BellPod)
            .WithBroadcasterGroup(BroadcasterGroup.Hittable));
    }

    private static void AddBellObjects()
    {
        AddEnemy("Furm", "furm", ("Belltown_basement_03", "Bell Goomba"),
            postSpawnAction: EnemyFixers.FixFurm)
            .WithConfigGroup(ConfigGroup.Furm)
            .WithRotationGroup(RotationGroup.Four);
        AddEnemy("Winged Furm", "winged_furm", ("Belltown_basement_03", "Bell Fly"),
            preloadAction: EnemyFixers.RemoveConstrainPosition,
            postSpawnAction: EnemyFixers.FixWingedFurm)
            .WithConfigGroup(ConfigGroup.WingedFurm);
        
        Categories.Hazards.Add(new PreloadObject("Falling Bell", "falling_bell",
                ("Belltown_04", "Drop Bell (1)"))
            .WithConfigGroup(ConfigGroup.FallingBell)
            .WithReceiverGroup(ReceiverGroup.Dropper));
        
        AddSolid("Bell Platform 1", "bell_plat_1", 
            ("Belltown", "hanging_bell_house 2/plat_float_07"),
            preloadAction: o =>
            {
                o.transform.SetPositionZ(-0.1174f);
            });
        AddSolid("Bell Platform 2", "bell_plat_2", 
            ("Belltown", "Hornet House States/Full/plat_float_07 (1)"),
            preloadAction: o =>
            {
                o.transform.SetPositionZ(-0.1174f);
                o.transform.GetChild(0).SetLocalPositionZ(0.001f);
            });
        AddSolid("Bell Platform 3", "bell_plat_3",
            ("Belltown", "Black Thread States Thread Only Variant/Normal World/shop_sign"),
            preloadAction: o =>
            {
                o.transform.SetPositionZ(-0.1174f);
                o.transform.SetRotation2D(0);
                for (var i = 2; i <= 5; i++) o.transform.GetChild(i).gameObject.SetActive(false);
                o.transform.GetChild(1).GetChild(3).gameObject
                    .AddComponent<PlaceableObject.SpriteSource>();
            }).WithConfigGroup(ConfigGroup.BellPlat3);

        Categories.Attacks.Add(new PreloadObject("Throwing Bell", "throwing_bell",
            ("localpoolprefabs_assets_areasong", "Assets/Prefabs/Enemies/Fungus 1 + 2/Throwing Bell.prefab"),
            notSceneBundle: true)
            .WithConfigGroup(ConfigGroup.Velocity)
            .WithInputGroup(InputGroup.Velocity)
            .WithReceiverGroup(ReceiverGroup.Velocity));

        Categories.Npcs.Add(new PreloadObject("Pin Pilgrim NPC", "pin_pilgrim_npc",
            ("Belltown", "Pin Pilgrim"),
            preloadAction: MiscFixers.FixPinPilgrim)
            .WithConfigGroup(ConfigGroup.Npcs)
            .WithBroadcasterGroup(BroadcasterGroup.Npcs)
            .WithFlipAction(MiscFixers.FlipBasicNpc));

        Categories.Npcs.Add(new PreloadObject("Pavo NPC", "pavo_normal",
            ("Belltown", "Town States/Spinner Defeated/Bagpipers Not Here/Belltown Greeter NPC"),
            postSpawnAction: MiscFixers.FixPavo)
            .WithConfigGroup(ConfigGroup.Pavo)
            .WithBroadcasterGroup(BroadcasterGroup.Npcs));
            
        Categories.Npcs.Add(new PreloadObject("Sad Pavo NPC", "pavo_sad",
            ("Belltown", "Town States/Spinner Defeated/Bagpipers Not Here/Belltown Greeter Act3"),
            postSpawnAction: MiscFixers.FixSadPavo)
            .WithConfigGroup(ConfigGroup.Npcs)
            .WithBroadcasterGroup(BroadcasterGroup.Npcs));

        /*AddEnemy("Widow", "widow",
            ("Belltown_Shrine", "Black Thread States Thread Only Variant/Normal World/Boss Scene/Spinner Boss"),
            postSpawnAction: EnemyFixers.FixWidow);*/

        Categories.Attacks.Add(new PreloadObject("Bell Eater Bullet", "bell_bullet",
                ("localpoolprefabs_assets_areabellway", "Assets/Prefabs/Enemies/Projectiles/Shot Giant Centipede.prefab"),
                description:"Usually already landed by the time the room finishes loading.\n" +
                            "Best used with the Object Spawner.",
                notSceneBundle: true)
            .WithConfigGroup(ConfigGroup.Velocity)
            .WithInputGroup(InputGroup.Velocity)
            .WithReceiverGroup(ReceiverGroup.Velocity)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));

        Categories.Attacks.Add(new PreloadObject("Bell Eater Bomb", "bell_bomb",
                ("localpoolprefabs_assets_areabellway", "Assets/Prefabs/Hornet Bosses/Giant Centipede Bomb.prefab"),
                description:"Usually already landed by the time the room finishes loading.\n" +
                            "Best used with the Object Spawner.",
                notSceneBundle: true)
            .WithConfigGroup(ConfigGroup.Velocity)
            .WithInputGroup(InputGroup.Velocity)
            .WithReceiverGroup(ReceiverGroup.Velocity));
    }

    private static void AddWispObjects()
    {
        Categories.Platforming.Add(new PreloadObject("Sprintmaster Bounce Pod", "sprintmaster_pod",
            ("Sprintmaster_Cave", "Race Group/Tracks/Track 2/Sprintmaster Bounce Pod (4)"))
            .WithConfigGroup(ConfigGroup.Bell));
        
        Categories.Platforming.Add(new PreloadObject("Wisp Bounce Pod", "wisp_bounce_pod",
            ("Wisp_02", "Wisp Bounce Pod"))
            .WithConfigGroup(ConfigGroup.Bell));
        
        Categories.Platforming.Add(new PreloadObject("Barnacle Bounce Pod", "barnacle_bounce_pod",
            ("Bay_02", "Barnacle_Bounce_Pod"))
            .WithConfigGroup(ConfigGroup.Bell));

        Categories.Hazards.Add(new PreloadObject("Wispfire Lantern", "wisp_flame_lantern",
                ("Wisp_02", "Wisp Farmers/Wisp Flame Lantern"), 
                preloadAction: HazardFixers.FixWispLantern,
                postSpawnAction: MiscFixers.FixBreakable)
            .WithConfigGroup(ConfigGroup.WispLanterns)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));
        
        Categories.Attacks.Add(new PreloadObject("Wisp", "wisp",
                ("localpoolprefabs_assets_areawisp.bundle", "Assets/Prefabs/Hornet Enemies/Wisp Fireball.prefab"), 
                postSpawnAction: HazardFixers.FixWisp, notSceneBundle: true)
            .WithConfigGroup(ConfigGroup.Wisp)
            .WithReceiverGroup(ReceiverGroup.Wisp));
        
        AddEnemy("Burning Bug", "farmer_wisp", 
            ("Wisp_02", "Wisp Farmers/Farmer Wisp"), preloadAction: o =>
            {
                EnemyFixers.KeepActive(o);
                var anim = o.GetComponent<tk2dSpriteAnimator>();
                anim.defaultClipId = anim.GetClipIdByName("Idle");

                var choice = o.LocateMyFSM("Control").GetState("Choice");
                choice.transitions = choice.transitions
                    .Where(trans => trans.EventName != "HORNET DEAD").ToArray();
            })
            .WithConfigGroup(ConfigGroup.BurningBug);
    }

    private static void AddShellwoodObjects()
    {
        AddSolid("Shellwood Platform 1", "wood_plat_1", 
            ("Shellwood_01", "shellwood_plat_float_thin"));
        AddSolid("Shellwood Platform 2", "wood_plat_2", 
            ("Shellwood_01", "shellwood_plat_float_wide"));

        Categories.Platforming.Add(new PreloadObject("Bouncebloom", "bounce_bloom",
            ("Arborium_05", "Shellwood Bounce Bloom")));

        AddEnemy("Pond Skipper", "pond_skater", ("Arborium_05", "Pond Skater"),
            postSpawnAction: o => o.LocateMyFSM("Control").GetState("Init").DisableAction(0));
        AddEnemy("Pondcatcher", "pilgrim_fisher",
            ("Shellwood_01", "Black Thread States/Normal World/Pilgrim Fisher Enemy (1)"));
        AddEnemy("Gahlia", "bloom_puncher", ("Arborium_05", "Bloom Puncher"),
                preloadAction: EnemyFixers.RotateCorpse)
            .WithRotationGroup(RotationGroup.Four);
        AddEnemy("Phacia", "flower_drifter", ("Shellwood_10", "Flower Drifter"));
        AddEnemy("Disguised Phacia", "flower_drifter_hidden", ("Arborium_03", "Flower Drifter (3)"));
        
        var sphere = new GameObject("Pollen Flare");
        sphere.SetActive(false);
        Object.DontDestroyOnLoad(sphere);
        PreloadManager.RegisterPreload(new BasicPreload("Arborium_03", "Flower Drifter (4)/pollen_flare_attack",
            o =>
            {
                Object.Instantiate(o, sphere.transform).transform.localPosition = Vector3.zero;
            }));
        Categories.Attacks.Add(new CustomObject("Pollen Flare", "pollen_flare", sphere,
                sprite: ResourceUtils.LoadSpriteResource("pollen_ring", ppu:24))
            .WithReceiverGroup(ReceiverGroup.Burst));
        
        AddEnemy("Pollenica", "bloom_shooter", ("Arborium_03", "Bloom Shooter"),
                preloadAction: EnemyFixers.RotateCorpse)
            .WithRotationGroup(RotationGroup.Eight);
        
        Categories.Attacks.Add(new PreloadObject("Thornbloom", "nyleth_spike",
            ("Shellwood_11b_Memory", "Boss Scene/Spike Balls/Flower Queen Spike"),
            postSpawnAction: o =>
            {
                var fsm = o.LocateMyFSM("Control");
                var t2d1 = (Trigger2dEventLayer)fsm.GetState("Decel").actions[3];
                t2d1.collideTag = "Untagged";
                t2d1.collideLayer = (int)PhysLayers.TERRAIN;

                var drop = fsm.GetState("Drop");
                drop.DisableAction(3);
                var t2d2 = (Trigger2dEventLayer)drop.actions[2];
                t2d2.collideTag = "Untagged";
                t2d2.collideLayer = (int)PhysLayers.TERRAIN;
            })
            .WithInputGroup(InputGroup.Thornbloom)
            .WithReceiverGroup(ReceiverGroup.Thornbloom));
        
        AddEnemy("Wood Wasp", "wood_wasp", ("Shellwood_02", "Shellwood Wasp"));
        AddEnemy("Splinter", "splinter", ("Shellwood_02", "Stick Insect"),
            preloadAction: EnemyFixers.FixSplinter,
            postSpawnAction: EnemyFixers.FinishSplinterFix);
        AddEnemy("Splinterhorn", "splinterhorn", ("Shellwood_02", "Stick Insect Charger"),
            preloadAction: EnemyFixers.FixSplinter,
            postSpawnAction: EnemyFixers.FinishSplinterFix);
        AddEnemy("Splinterbark", "splinterbark", 
            ("Shellwood_26", "Black Thread States/Normal World/Stick Insect Flyer (1)"));
        
        AddEnemy("Crawling Shellwood Gnat", "shellwood_gnat", 
            ("Shellwood_01", "Shellwood Goomba"));
        
        AddEnemy("Flying Shellwood Gnat", "shellwood_gnat_fly",
            ("Shellwood_01", "Shellwood Goomba Flyer (1)"));
        
        AddEnemy("Shellwood Gnat Core", "shellwood_gnat_core", 
            ("localpoolprefabs_assets_areashellwood.bundle", "Assets/Prefabs/Hornet Enemies/Shellwood Gnat.prefab"), 
            notSceneBundle: true);

        Categories.Misc.Add(new PreloadObject("Pond Skipper Body", "pond_skipper_body",
            ("Belltown_Room_shellwood", "shell_hang_rope"),
            preloadAction: MiscFixers.FixDisabledBreakable)
            .WithConfigGroup(ConfigGroup.Bell)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));

        /*AddEnemy("Sister Splinter", "sister_splinter",
            ("Shellwood_18", "Boss Scene Parent/Boss Scene/Splinter Queen"),
            postSpawnAction: EnemyFixers.FixSisterSplinter)
            .WithBroadcasterGroup(BroadcasterGroup.SisterSplinter)
            .WithConfigGroup(ConfigGroup.Bosses);*/

        /*AddEnemy("Shrine Guardian Seth", "seth_boss", ("Shellwood_22", "Boss Scene/Seth"),
            postSpawnAction: EnemyFixers.FixSeth)
            .WithConfigGroup(ConfigGroup.Bosses)
            .WithBroadcasterGroup(BroadcasterGroup.Bosses);*/
    }

    private static void AddMarchObjects()
    {
        AddSolid("Hunter's March Platform 1", "march_plat_1",
            ("Ant_04", "Black Thread States Thread Only Variant/Normal World/ant_plat_wide_mid"),
            uiSprite: ResourceUtils.LoadSpriteResource("march_plat_1"),
            preloadAction: MiscFixers.FixRotation);
        
        AddEnemy("Skarrlid", "bone_hunter_tiny",
            ("Ant_04", "Black Thread States Thread Only Variant/Normal World/Bone Hunter Tiny"),
            preloadAction: MiscFixers.FixRotation);

        AddEnemy("Skarrwing", "bone_hunter_buzzer",
                ("Ant_04", "Black Thread States Thread Only Variant/Normal World/Bone Hunter Buzzer"),
                preloadAction: MiscFixers.FixRotation)
            .WithConfigGroup(ConfigGroup.Skarrwing);

        AddEnemy("Skarr Scout", "bone_hunter_child",
            ("Ant_04", "Black Thread States Thread Only Variant/Normal World/Bone Hunter Child"),
            preloadAction: EnemyFixers.FixSkarr);

        AddEnemy("Skarr Stalker", "bone_hunter",
            ("Ant_04", "Black Thread States Thread Only Variant/Normal World/Bone Hunter"),
            preloadAction: EnemyFixers.FixSkarr,
            postSpawnAction: o =>
            {
                o.LocateMyFSM("Detect Offscreen").GetState("Idle").transitions = [];
            });

        AddEnemy("Spear Skarr", "bone_hunter_fly",
                ("Ant_21", "Enemy Control/Ant Merchant Killed/Big Guard Dead/Bone Hunter Fly"),
                preloadAction: MiscFixers.AddComponent<EnemyFixers.SpearSkarr>)
            .WithConfigGroup(ConfigGroup.SpearSkarr)
            .WithReceiverGroup(ReceiverGroup.Wakeable);

        AddEnemy("Skarrgard", "bone_hunter_throw",
            ("Ant_21", "Enemy Control/Normal/Bone Hunter Throw"),
            preloadAction: EnemyFixers.KeepActiveRemoveConstrainPos);

        Categories.Misc.Add(new PreloadObject("Skarr String Shard", "ant_string_shard",
            ("Ant_04", "Black Thread States Thread Only Variant/Normal World/ant_shell_shard_string (2)"),
            preloadAction: o =>
            {
                o.transform.SetPositionZ(0.01f);
                MiscFixers.FixRotation(o);
            })
            .WithRotationGroup(RotationGroup.All)
            .WithConfigGroup(ConfigGroup.PersistentBreakable));
        Categories.Misc.Add(new PreloadObject("Skarr String S", "ros_str_s",
            ("Ant_21", "ant_rosary_string"),
            preloadAction: MiscFixers.FixRotation)
            .WithRotationGroup(RotationGroup.All)
            .WithConfigGroup(ConfigGroup.PersistentBreakable));
        Categories.Misc.Add(new PreloadObject("Skarr String M", "ros_str_m",
            ("Ant_21", "ant_rosary_string_medium (1)"),
            preloadAction: MiscFixers.FixRotation)
            .WithRotationGroup(RotationGroup.All)
            .WithConfigGroup(ConfigGroup.PersistentBreakable));
        Categories.Misc.Add(new PreloadObject("Skarr String L", "ros_str_l",
            ("Ant_21", "ant_rosary_string_large"),
            preloadAction: MiscFixers.FixRotation)
            .WithRotationGroup(RotationGroup.All)
            .WithConfigGroup(ConfigGroup.PersistentBreakable));

        AddEnemy("Last Claw", "last_claw",
            ("Memory_Ant_Queen", "Boss Scene/Battle Scene/Wave 4/Bone Hunter Fly Chief"),
            preloadAction: EnemyFixers.FixLastClawPreload,
            postSpawnAction: EnemyFixers.FixLastClaw)
            .WithScaleAction(EnemyFixers.ScaleLastClaw)
            .WithConfigGroup(ConfigGroup.LastClaw);
        
        AddEnemy("Skarrsinger Karmelita", "karmelita",
            ("Memory_Ant_Queen", "Boss Scene/Hunter Queen Boss"),
            preloadAction: EnemyFixers.FixKarmelitaPreload,
            postSpawnAction: EnemyFixers.FixKarmelita)
            .WithBroadcasterGroup(BroadcasterGroup.Karmelita)
            .WithConfigGroup(ConfigGroup.Bosses);
        
        Categories.Platforming.Add(new PreloadObject("Hunterfruit", "march_pogo",
            ("Ant_04", "White Palace Fly")));

        Categories.Platforming.Add(new PreloadObject("Bending Pole Ring", "march_ring",
                ("Ant_09", "Fields Harpoon Ring Pole"), preloadAction: MiscFixers.FixPoleRing)
            .WithConfigGroup(ConfigGroup.PoleRing));

        Categories.Hazards.Add(new PreloadObject("Sickle Trap", "hunter_sickle_trap",
                ("Ant_04", "Hunter Sickle Trap"))
            .WithConfigGroup(ConfigGroup.Hazards)
            .WithReceiverGroup(ReceiverGroup.Trap));

        Categories.Hazards.Add(new PreloadObject("Gurr Trap", "hunter_landmine",
                ("Bone_East_24", "Ant Trapper Quest Scene (3)/Tracking Scene/Trapper Barb Trap Landmine"))
            .WithReceiverGroup(ReceiverGroup.Trap)
            .WithConfigGroup(ConfigGroup.Hazards)
            .WithRotationGroup(RotationGroup.All));

        Categories.Interactable.Add(new PreloadObject("Skarr Pressure Plate", "hunter_trap_plate",
                ("Ant_04", "Hunter Trap Plate"), postSpawnAction: InteractableFixers.FixMarchPlate)
            .WithBroadcasterGroup(BroadcasterGroup.Activatable));
        
        Categories.Interactable.Add(new PreloadObject("Skarr Cage", "ant_trap_cage", 
            ("Ant_04", "Hunter Trap Cage (1)"),
            preloadAction: o =>
            {
                o.transform.GetChild(0).GetComponent<MeshRenderer>().enabled = false;
                o.transform.GetChild(1).GetComponent<MeshRenderer>().enabled = false;
            })
            .WithReceiverGroup(ReceiverGroup.Trap)
            .WithConfigGroup(ConfigGroup.PersistentBreakable));

        Categories.Attacks.Add(new PreloadObject("Skarr Sickle", "sickle_attack_s",
                ("localpoolprefabs_assets_areaant", "Assets/Prefabs/Hornet Enemies/Hunter Child Sickle.prefab"),
                description:"Usually already landed by the time the room finishes loading.\n" +
                            "Best used with the Object Spawner.",
                notSceneBundle: true)
            .WithConfigGroup(ConfigGroup.VelocityDamager)
            .WithInputGroup(InputGroup.Velocity)
            .WithReceiverGroup(ReceiverGroup.Velocity));

        Categories.Attacks.Add(new PreloadObject("Skarr Javelin", "javelin_attack",
                ("localpoolprefabs_assets_areaant", "Assets/Prefabs/Hornet Enemies/Bone Hunter Javelin.prefab"),
                description:"Usually already landed by the time the room finishes loading.\n" +
                            "Best used with the Object Spawner.",
                notSceneBundle: true)
            .WithConfigGroup(ConfigGroup.Velocity)
            .WithInputGroup(InputGroup.Velocity)
            .WithReceiverGroup(ReceiverGroup.Velocity));

        Categories.Attacks.Add(new PreloadObject("Large Skarr Javelin", "sickle_attack_l",
                ("localpoolprefabs_assets_areaantareamemory", "Assets/Prefabs/Hornet Enemies/Bone Hunter Chief Javelin.prefab"),
                description:"Usually already landed by the time the room finishes loading.\n" +
                            "Best used with the Object Spawner.",
                notSceneBundle: true)
            .WithConfigGroup(ConfigGroup.Velocity)
            .WithInputGroup(InputGroup.Velocity)
            .WithReceiverGroup(ReceiverGroup.Velocity));
    }

    private static void AddMarrowObjects()
    {
        AddEnemy("Skull Scuttler", "bone_goomba",
            ("Bone_East_03", "Black Thread States Thread Only Variant/Normal World/Bone Goomba"),
            preloadAction: MiscFixers.FixRotation)
            .SpritePreview = true;

        AddEnemy("Skullwing", "bone_goomba_bounce_fly",
            ("Weave_05b", "Bone Goomba Bounce Fly (11)"),
            preloadAction: MiscFixers.FixRotation);

        AddEnemy("Skull Brute", "bone_goomba_l",
            ("Bone_East_03", "Black Thread States Thread Only Variant/Normal World/Bone Goomba Large"),
            preloadAction: MiscFixers.FixRotation);

        AddEnemy("Skull Tyrant", "skull_tyrant", ("Bonetown_boss", "Boss Scene/Skull King"),
            postSpawnAction: EnemyFixers.FixSkullTyrant)
            .WithConfigGroup(ConfigGroup.Bosses)
            .WithBroadcasterGroup(BroadcasterGroup.SkullTyrant).SpritePreview = true;

        Categories.Misc.Add(new PreloadObject("Skull", "bone_goomba_skull",
            ("Bone_East_03", "bone_goomba_skull_break"),
            postSpawnAction: MiscFixers.FixBreakable)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));

        Categories.Misc.Add(new PreloadObject("Large Skull", "bone_goomba_skull_large",
            ("Bone_East_03", "bone_goomba_skull_break_large)"),
            postSpawnAction: MiscFixers.FixBreakable)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));

        Categories.Misc.Add(new PreloadObject("Pilgrim Dummy 1", "pilgrim_dummy_1",
            ("Bone_12", "Black Thread States/Normal World/Pin Gallery States/Not Here/Hanging Dummy 01")));

        Categories.Misc.Add(new PreloadObject("Pilgrim Dummy 2", "pilgrim_dummy_2",
            ("Bone_12", "Black Thread States/Normal World/Pin Gallery States/Not Here/Hanging Dummy 02")));

        Categories.Misc.Add(new PreloadObject("Pilgrim Dummy 3", "pilgrim_dummy_3",
            ("Bone_12", "Black Thread States/Normal World/Pin Gallery States/Not Here/Hanging Dummy 03")));

        Categories.Interactable.Add(new PreloadObject("Silk Vines", "silk_vines",
            ("Mosstown_02", "Black Thread States Thread Only Variant/Normal World/Thick Silk Vines"),
            preloadAction: InteractableFixers.FixSilkVinesPreload,
            postSpawnAction: InteractableFixers.FixSilkVines)
            .WithRotationGroup(RotationGroup.All)
            .WithConfigGroup(ConfigGroup.PersistentBreakable)
            .WithBroadcasterGroup(BroadcasterGroup.SilkVines));

        Categories.Interactable.Add(new PreloadObject("Collapsing Bone Platform", "collapser_rock",
            ("Bone_01", "Battle Scene/Collapser Small (1)"),
            preloadAction: o =>
            {
                foreach (Transform t in o.transform.GetChild(0)) t.gameObject.SetActive(false);
                o.transform.SetLocalPositionZ(0.006f);
                o.transform.GetChild(0).SetLocalPositionX(2.8f);
                o.transform.GetChild(1).gameObject.SetActive(false);
            })
            .WithConfigGroup(ConfigGroup.PersistentBreakable));

        Categories.Interactable.Add(new PreloadObject("Collapsing Underworks Platform", "collapser_under",
            ("Under_05", "Collapser Small Understore Grate"),
            preloadAction: o =>
            {
                o.transform.GetChild(6).GetChild(0).SetLocalPositionX(3.1f);
            })
            .WithConfigGroup(ConfigGroup.PersistentBreakable));

        AddEnemy("Caranid", "bone_circler",
            ("Bone_East_03", "Black Thread States Thread Only Variant/Normal World/Hunting PreScene/Bone Circler"));

        AddEnemy("Vicious Caranid", "bone_circler_v",
            ("Bone_East_03", "Black Thread States Thread Only Variant/Black Thread World/Bone Circler Vicious (1)"),
            preloadAction: MiscFixers.FixRotation)
            .WithConfigGroup(ConfigGroup.HideBody);

        AddEnemy("Kilik", "bone_crawler", ("Ant_19", "Bone Crawler (2)"),
            preloadAction: EnemyFixers.RemoveConstrainPosition).WithRotationGroup(RotationGroup.Four);

        AddEnemy("Beastfly", "beastfly", ("Ant_19", "Enemy Break Cage (9)/Enemy/Bone Flyer"),
                preloadAction: EnemyFixers.RemoveConstrainPosition);

        AddEnemy("Savage Beastfly", "savage_beastfly", ("Ant_19", "Boss Control/Boss Scene/Bone Flyer Giant"),
            preloadAction: EnemyFixers.RemoveConstrainPosition,
            postSpawnAction: EnemyFixers.FixSavageBeastfly)
            .WithConfigGroup(ConfigGroup.SavageBeastfly)
            .WithBroadcasterGroup(BroadcasterGroup.SavageBeastfly);

        AddEnemy("Mawling", "bone_roller", ("Arborium_03", "Bone Roller"));

        AddEnemy("Marrowmaw", "bone_thumper", ("Arborium_04", "Enemy Respawner/Source Folder/Bone Thumper"),
            preloadAction: EnemyFixers.ApplyGravity);

        AddEnemy("Tarmite", "tarmite", ("Bone_East_LavaChallenge", "Bone Spitter"),
            preloadAction: EnemyFixers.KeepActive);

        AddEnemy("Flintbeetle", "flintbeetle", ("Bone_06", "Rock Roller Scene/Rock Roller"),
            preloadAction: EnemyFixers.FixFlintbeetlePreload,
            postSpawnAction: EnemyFixers.FixFlintbeetle)
            .WithRotationGroup(RotationGroup.Four)
            .WithConfigGroup(ConfigGroup.Flintbeetle)
            .WithReceiverGroup(ReceiverGroup.Wakeable);

        Categories.Attacks.Add(new PreloadObject("Flintrock", "flint_bomb",
            ("localpoolprefabs_assets_areabone.bundle", "Assets/Prefabs/Enemies/Projectiles/Rock Roller Bomb.prefab"),
            description:"Usually already landed by the time the room finishes loading.\n" +
                        "Best used with the Object Spawner.",
            notSceneBundle: true)
            .WithConfigGroup(ConfigGroup.Velocity)
            .WithInputGroup(InputGroup.Velocity)
            .WithReceiverGroup(ReceiverGroup.Velocity));

        AddEnemy("Shardillard", "shardillard", ("Bone_06", "Shell Fossil Mimic AppearVariant"),
            preloadAction: MiscFixers.FixRotation,
            postSpawnAction: EnemyFixers.FixShardillard)
            .WithReceiverGroup(ReceiverGroup.Wakeable)
            .WithConfigGroup(ConfigGroup.Wakeable)
            .WithBroadcasterGroup(BroadcasterGroup.Shardillard);

        Categories.Platforming.Add(new PreloadObject("Magnetite Platform 1", "bone_plat_crumble_1",
            ("Bone_East_LavaChallenge", "bone_plat_01_crumble_small (2)")));

        Categories.Platforming.Add(new PreloadObject("Magnetite Platform 2", "bone_plat_crumble_2",
            ("Bone_East_LavaChallenge", "bone_plat_01_crumble (2)")));

        Categories.Platforming.Add(new PreloadObject("Magnetite Platform 3", "bone_plat_crumble_3",
            ("Bone_East_LavaChallenge", "bone_plat_02_crumble (1)")));

        Categories.Platforming.Add(new PreloadObject("Magnetite Platform 4", "bone_plat_crumble_4",
            ("Bone_East_LavaChallenge", "bone_plat_crumble_tall (4)")));

        Categories.Hazards.Add(new PreloadObject("Bone Boulder", "bone_boulder",
            ("Bone_East_03", "Black Thread States Thread Only Variant/Normal World/Bone_Boulder"),
            preloadAction: MiscFixers.FixRotation,
            postSpawnAction: o =>
            {
                var fsm = o.LocateMyFSM("Control");
                fsm.GetState("Break").AddAction(() => o.BroadcastEvent("OnBreak"), 0);
                fsm.GetState("Deactivate").AddAction(() => o.BroadcastEvent("OnBreak"), 0);
            })
            .WithConfigGroup(ConfigGroup.Hazards)
            .WithReceiverGroup(ReceiverGroup.Dropper)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));
        
        Categories.Interactable.Add(new PreloadObject("Bone Lever", "bone_lever",
                ("Mosstown_01", "Bone Lever"), postSpawnAction: InteractableFixers.FixLever)
            .WithBroadcasterGroup(BroadcasterGroup.Levers)
            .WithConfigGroup(ConfigGroup.Levers)
            .WithRotationGroup(RotationGroup.Eight));

        Categories.Interactable.Add(new PreloadObject("Bone Gate", "bone_gate",
                ("Chapel_Wanderer", "Battle Scene/Gates/Battle Gate Bone"),
                preloadAction: o =>
                {
                    var col = o.GetComponent<BoxCollider2D>();
                    col.offset = Vector2.zero;
                    col.size = new Vector2(1.5f, 6);
                    Object.Destroy(o.transform.Find("Wall Collider").gameObject);
                })
            .WithConfigGroup(ConfigGroup.CloseableGates)
            .WithReceiverGroup(ReceiverGroup.BattleGate)
            .WithRotationGroup(RotationGroup.Four));

        AddSolid("Bone Platform 1", "marrow_plat_01", ("Bone_East_03", "bone_plat_02 (2)"));
        AddSolid("Bone Platform 2", "bone_plat_03", ("Bone_East_03", "bone_plat_03 (2)"));
        AddSolid("Bone Platform 3", "marrow_plat_02", ("Bone_East_03", "bone_plat_03 (6)"));

        /*AddEnemy("Bell Beast (Boss)", "bell_beast_boss",
            ("Bone_05_boss", "Boss Scene/Bone Beast"),
            postSpawnAction: EnemyFixers.FixBellBeast);*/
        
        // Bell beast NPC

        Categories.Misc.Add(new PreloadObject("Beastling", "bellbeast_child",
                ("localpoolprefabs_assets_shared",
                    "Assets/Prefabs/Hornet NPCs/Bellbeast Child.prefab"),
                notSceneBundle: true,
                postSpawnAction: MiscFixers.FixBellBaby)
            .WithConfigGroup(ConfigGroup.TriggerActivator)
            .WithBroadcasterGroup(BroadcasterGroup.Hittable));
    }

    private static void AddDocksObjects()
    {
        AddEnemy("Smelt Shoveller", "dock_worker", ("Bone_East_03", "Dock Worker"));
        AddEnemy("Flintstone Flyer", "dock_flyer",
            ("Bone_East_01", "Black Thread States Thread Only Variant/Normal World/Dock Flyer"),
            postSpawnAction: EnemyFixers.FixFlintFlyer);

        AddEnemy("Lavalug", "tar_slug", ("Dock_02", "Tar Slug"))
            .WithRotationGroup(RotationGroup.Four);
        AddEnemy("Lavalarga", "tar_slug_huge", ("Dock_11", "Tar Slug Huge (1)"))
            .WithRotationGroup(RotationGroup.Four);
        
        AddEnemy("Flintflame Flyer", "dock_bomber", ("Dock_02", "Dock Bomber"),
            postSpawnAction: EnemyFixers.FixFlintFlyer);

        Categories.Platforming.Add(new PreloadObject("Empty Bucket Platform", "bucket_plat",
            ("Dock_02", "Bridge Group/Lift Dropper L/Coal Bucket Plat_multi (2)/Plat (6)"),
            uiSprite: ResourceUtils.LoadSpriteResource("bucket_plat", ppu: 64)));

        Categories.Platforming.Add(new PreloadObject("Coal Bucket Platform", "coal_bucket_plat",
            ("Dock_02", "Bridge Group/Lift Dropper L/Coal Bucket Plat (7)"),
            uiSprite: ResourceUtils.LoadSpriteResource("coal_bucket_plat", ppu: 64),
            preloadAction: MiscFixers.DisableLift));

        Categories.Effects.Add(new PreloadObject("Heat Effect", "heat_plane",
            ("Dock_02", "HeatPlane"), 
            description: "From Fire",
            sprite: ResourceUtils.LoadSpriteResource("heat", ppu:20),
            preloadAction: o => o.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f))
            .WithConfigGroup(ConfigGroup.HeatPlane));
        
        Categories.Effects.Add(new PreloadObject("Water Effect", "water_distort_effect",
            ("Aqueduct_05", "StillWater"), 
            sprite: ResourceUtils.LoadSpriteResource("water_distortion", ppu:200),
            preloadAction: o => o.transform.localScale = new Vector3(5, 5, 5))
            .WithConfigGroup(ConfigGroup.Scroller));
        
        Categories.Attacks.Add(new PreloadObject("Flintbomb", "flintflame_bomb",
                ("localpoolprefabs_assets_areadocks", 
                    "Assets/Prefabs/Enemies/Projectiles/DF Bomb Rock.prefab"),
                description:"Usually already landed by the time the room finishes loading.\n" +
                            "Best used with the Object Spawner.",
                postSpawnAction: HazardFixers.FixFlintbomb,
                notSceneBundle: true)
            .WithConfigGroup(ConfigGroup.Velocity)
            .WithInputGroup(InputGroup.Velocity)
            .WithBroadcasterGroup(BroadcasterGroup.Exploding)
            .WithReceiverGroup(ReceiverGroup.Velocity));
        
        AddEnemy("Smokerock Sifter", "shield_dockworker",
            ("Dock_02", "Shield Dockworker Spawn/Shield Dockworker (2)"));
        AddEnemy("Deep Diver", "dock_charger", ("Dock_02b", "Dock Charger"));

        Categories.Interactable.Add(new PreloadObject("Deep Docks Gate", "song_gate_small",
                ("Bone_East_15", "Song_Gate_small (3)"),
                preloadAction: o => o.RemoveComponent<PersistentBoolItem>())
            .WithReceiverGroup(ReceiverGroup.Gates)
            .WithRotationGroup(RotationGroup.Eight));
        Categories.Interactable.Add(new PreloadObject("Deep Docks Lever", "song_lever_side",
                ("Bone_East_15", "Song_lever_side"), postSpawnAction: InteractableFixers.FixLever)
            .WithBroadcasterGroup(BroadcasterGroup.Levers)
            .WithConfigGroup(ConfigGroup.Levers)
            .WithRotationGroup(RotationGroup.Eight));

        AddSolid("Docks Platform 1", "dock_plat_01", ("Bone_East_01", "dock_plat_float_01 (1)"));
        AddSolid("Docks Platform 2", "dock_plat_02", ("Bone_East_01", "dock_plat_float_01 (9)"));

        Categories.Platforming.Add(new PreloadObject("Crumbling Rocks 1", "lava_crumble_plat",
                ("Dock_02b", "lava_crumble_plat (5)"))
            .WithConfigGroup(ConfigGroup.CrumblePlat)).SpritePreview = true;

        Categories.Hazards.Add(new PreloadObject("Hot Coals", "hot_coal",
            ("Bone_East_03", "lava_rocks_top_glower"),
            preloadAction: o =>
            {
                o.transform.GetChild(0).Translate(-6.6806f, -0.9279f, 0);
                o.transform.GetChild(1).Translate(-6.6806f, -0.9279f, 0);
            },
            postSpawnAction: HazardFixers.FixCoal));

        Categories.Hazards.Add(new PreloadObject("Lava", "lava_area",
            ("Bone_East_09", "lava_set/LavaBase (1)"),
            preloadAction: o =>
            {
                o.transform.localScale = new Vector3(20, 5, 0);
                o.transform.SetPositionZ(-0.002f);
            },
            postSpawnAction: HazardFixers.FixLava,
            uiSprite: ResourceUtils.LoadSpriteResource("lava", FilterMode.Point, ppu: 128))
            .WithConfigGroup(ConfigGroup.StretchableHazards));

        var fl = Categories.Hazards.Add(new PreloadObject("Falling Lava", "falling_lava",
                ("Under_19", "Lava_Waterfall Set (4)"),
                preloadAction: o =>
                    o.transform.GetChild(0).GetChild(0).GetChild(0).gameObject
                        .AddComponent<PlaceableObject.SpriteSource>())
            .WithConfigGroup(ConfigGroup.Hazards));
        fl.Offset -= new Vector3(0, 8, 0);
        fl.SpritePreview = true;

        AddEnemy("Forebrother Signis", "forebrother_signis", ("Dock_09", "Boss Scene/Dock Guard Slasher"),
                postSpawnAction: EnemyFixers.FixSignis)
            .WithConfigGroup(ConfigGroup.Bosses)
            .WithBroadcasterGroup(BroadcasterGroup.SummonerBosses);

        AddEnemy("Forebrother Gron", "forebrother_gron", ("Dock_09", "Boss Scene/Dock Guard Thrower"),
            postSpawnAction: EnemyFixers.FixGron)
            .WithConfigGroup(ConfigGroup.Bosses)
            .WithBroadcasterGroup(BroadcasterGroup.Bosses)
            ;

        Categories.Npcs.Add(new PreloadObject("Forge Daughter", "forge_daughter_npc",
            ("Room_Forge", "_NPCs/Forge Daughter"),
            preloadAction: MiscFixers.FixForgeDaughter)
            .WithBroadcasterGroup(BroadcasterGroup.Npcs)
            .WithConfigGroup(ConfigGroup.Npcs));
    }

    private static void AddFieldsObjects()
    {
        AddSolid("Far Fields Platform 1", "fung_plat_float_01", ("Bone_East_15", "fung_plat_float_06"));
        AddSolid("Far Fields Platform 2", "fung_plat_float_02", ("Bone_East_14", "bone_plat_03"));

        Categories.Interactable.Add(new PreloadObject("Falling Exploding Rock", "boom_rock_fall",
            ("Bone_East_14", "Explode Floor Scene/DropBomb Rock (2)"),
            preloadAction: o => o.transform.SetPositionZ(0),
            postSpawnAction: InteractableFixers.FixFallingRock)
            .WithConfigGroup(ConfigGroup.PersistentBreakable)
            .WithBroadcasterGroup(BroadcasterGroup.PersistentBreakable)
            .WithReceiverGroup(ReceiverGroup.FallingRock));

        AddEnemy("Brushflit", "brushflit", ("Bone_East_15", "Fields Flock Flyer"),
            preloadAction: EnemyFixers.FixBrushflit)
            .WithScaleAction(EnemyFixers.ScaleBrushflit);
        AddEnemy("Fertid", "fertid", ("Bone_East_15", "Fields Goomba"));
        AddEnemy("Flapping Fertid", "flapping_fertid", ("Bone_East_15", "Fields Flyer"),
            preloadAction: EnemyFixers.FixPatroller)
            .WithConfigGroup(ConfigGroup.Patroller);

        AddEnemy("Hardbone Hopper", "hardbone_hopper", ("Bone_East_24", "Bone Hopper Group/Bone Hopper Simple"));
        AddEnemy("Hardbone Elder", "hardbone_elder", ("Bone_East_24", "Bone Hopper Group/Bone Hopper Giant"));
        
        AddEnemy("Hoker", "spine_floater", ("Bone_East_14", "Spine Floater (9)"),
                postSpawnAction: MiscFixers.FixHoker)
            .WithConfigGroup(ConfigGroup.Hoker).SpritePreview = true;

        Categories.Interactable.Add(new PreloadObject("Exploding Wall", "exploding_wall",
            ("Bone_East_14", "explode_wall (4)"),
            preloadAction: InteractableFixers.FixExplodingWallPreload,
            postSpawnAction: InteractableFixers.FixExplodingWall)
            .WithConfigGroup(ConfigGroup.ExplodingWall)
            .WithBroadcasterGroup(BroadcasterGroup.PersistentBreakable));

        Categories.Attacks.Add(new PreloadObject("Spine", "hoker_spine",
            ("localpoolprefabs_assets_areawilds", "Assets/Prefabs/Hornet Enemies/Spine Floater Spine.prefab"), 
            notSceneBundle: true)
            .WithRotationGroup(RotationGroup.All)
            .WithReceiverGroup(ReceiverGroup.Spine));

        AddEnemy("Rhinogrund", "rhino", ("Bone_East_10_Church", "Rhino Scene/Rhino"),
            preloadAction:EnemyFixers.KeepActive);

        Categories.Misc.Add(new PreloadObject("Sleeping Flea", "flea_1",
            ("Bone_East_10_Church", "Black Thread States Thread Only Variant/Normal World/Flea Rescue Sleeping"),
            description:"Fluffy.\nDoes not add to collected fleas.",
            postSpawnAction:MiscFixers.FixFlea,
            preloadAction: MiscFixers.FixRotation)
            .WithConfigGroup(ConfigGroup.Fleas)
            .WithBroadcasterGroup(BroadcasterGroup.Fleas));

        AddEnemy("Fourth Chorus", "fourth_chorus",
            ("Bone_East_08_boss_golem", "Boss Scene"),
            preloadAction: EnemyFixers.FixFourthChorusPreload, 
            postSpawnAction: EnemyFixers.FixFourthChorus)
            .WithConfigGroup(ConfigGroup.FourthChorus)
            .WithReceiverGroup(ReceiverGroup.FourthChorus)
            .WithBroadcasterGroup(BroadcasterGroup.Bosses);

        Categories.Platforming.Add(new PreloadObject("Magma Rocks", "magma_rocks",
            ("Bone_East_08", "Boss Scene/Pre Activation Floor/Song Golem Floor (8)"))
            .WithReceiverGroup(ReceiverGroup.MagmaRocks));
    }

    private static void AddWormwaysObjects()
    {
        AddEnemy("Cragglite", "cragglite", ("Crawl_04", "Little Crabs/Crabs/Small Crab"))
            .WithRotationGroup(RotationGroup.Four)
            ;
        AddEnemy("Craggler", "craggler", ("Crawl_04", "Roof Crab"),
            postSpawnAction: EnemyFixers.FixCraggler)
            .WithConfigGroup(ConfigGroup.Slowdown);

        AddEnemy("Gromling", "gromling", ("Crawl_01", "Crypt Worms/GameObject/Crypt Worm (9)"),
                postSpawnAction: o =>
                {
                    var range = o.transform.Find("Ambush Range");
                    range.localPosition = Vector3.zero;
                    var rangeCol = range.GetComponent<BoxCollider2D>();
                    rangeCol.offset = Vector2.zero;
                    rangeCol.size = new Vector2(8, 5);

                    var fsm = o.LocateMyFSM("Control");
                    fsm.GetState("Wall?").AddAction(() => o.BroadcastEvent("OnAmbush"), 0);
                })
            .WithConfigGroup(ConfigGroup.Gromling)
            .WithBroadcasterGroup(BroadcasterGroup.Ambushers);
        
        AddEnemy("Grom", "grom", ("Crawl_01", "Bone Worm Nests/Worm Pool/Bone Worm (2)"),
            postSpawnAction: EnemyFixers.FixGrom)
            .WithConfigGroup(ConfigGroup.Grom);
        
        Categories.Attacks.Add(new PreloadObject("Lifeblood Bullet", "lifeblood_shot",
                ("localpoolprefabs_assets_lifeblood", "Assets/Prefabs/Hornet Enemies/Lifeblood Projectile.prefab"),
                description:"Usually already landed by the time the room finishes loading.\n" +
                            "Best used with the Object Spawner.",
                notSceneBundle: true)
            .WithConfigGroup(ConfigGroup.Velocity)
            .WithInputGroup(InputGroup.Velocity)
            .WithReceiverGroup(ReceiverGroup.Velocity)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));
        
        Categories.Misc.Add(new PreloadObject("Winged Lifeseed", "winged_lifeseed",
            ("localpoolprefabs_assets_lifeblood", "Assets/Prefabs/Items/Health Flyer.prefab"), notSceneBundle: true)
            .WithBroadcasterGroup(BroadcasterGroup.Killable));
        
        AddEnemy("Plasmid", "plasmid",
            ("Crawl_03", "Area_States/Infected/Bone Worm BlueBlood (1)"),
            postSpawnAction: EnemyFixers.FixPlasmified);
        AddEnemy("Plasmidas", "plasmidas",
            ("Crawl_03", "Area_States/Infected/Bone Worm BlueTurret"),
            preloadAction: o => o.transform.Find("blueblood_worm_growths").gameObject.SetActive(false),
            postSpawnAction: EnemyFixers.FixPlasmidas);

        AddEnemy("Plasmified Zango", "zango_boss", ("Crawl_10", "Area_States/Infected/Blue Assistant"),
                postSpawnAction: EnemyFixers.FixZango)
            .WithBroadcasterGroup(BroadcasterGroup.Bosses)
            .WithConfigGroup(ConfigGroup.Bosses);

        Categories.Misc.Add(new PreloadObject("Lifeblood Pustule", "life_pustule",
                ("Crawl_03", "PUSTULE_States/Active/pustule_set_small (1)/PUSTULE"))
            .WithRotateAction((o, f) =>
            {
                o.transform.GetChild(0).SetLocalRotation2D(f);
            }).WithFlipAction((o, f) =>
            {
                if (!f) return;
                o.transform.GetChild(0).SetScaleX(-o.transform.GetChild(0).GetScaleX());
                o.transform.GetChild(0).SetLocalPositionX(-o.transform.GetChild(0).localPosition.x);
            }).WithScaleAction((o, s) =>
            {
                o.transform.GetChild(0).localScale *= s;
                o.transform.GetChild(0).localPosition *= s;
                o.GetComponent<CircleCollider2D>().radius *= s;
            }));
        
        Categories.Misc.Add(new PreloadObject("Lifeblood Cocoon", "health_cocoon",
                ("Crawl_09", "Area_States/Infected/Health Cocoon"))
            .WithRotateAction(MiscFixers.RotateCocoon)
            .WithConfigGroup(ConfigGroup.LifebloodCocoons)
            .WithReceiverGroup(ReceiverGroup.LifebloodCocoons));

        AddSolid("Wormways Platform 1", "worm_plat_1", ("Crawl_03", "bone_plat_02 (4)"));
        
        AddSolid("Weavenest Platform 1", "weave_plat_1", ("Crawl_05", "Group/bone_plat_01 (3)"),
            preloadAction: o => o.transform.SetPositionZ(0.006f));
        AddSolid("Weavenest Platform 2", "weave_plat_2", ("Crawl_05", "Crest_shrine_corner_plat (2)"),
            preloadAction: o => o.transform.SetPositionZ(0));
        AddSolid("Weavenest Platform 3", "weave_plat_3", ("Weave_02", "Group/Crest_Shrine_thin_plat_spiked (1)"),
            preloadAction: o => o.transform.SetPositionZ(-0.04f));
    }

    private static void AddFleaObjects()
    {
        Categories.Misc.AddStart(new PreloadObject("Score Counter", "flea_counter",
            ("Aqueduct_05_festival", "Flea Games Counter"), preloadAction: MiscFixers.FixFleaCounter, 
            description:"If the mode is 'Highest', the score changes colour above each milestone.\n" +
                        "If the mode is 'Lowest', the score changes colour below each milestone.",
            sprite: ResourceUtils.LoadSpriteResource("flea_counter", ppu:64))
            .WithConfigGroup(ConfigGroup.FleaCounter)
            .WithReceiverGroup(ReceiverGroup.FleaCounter)
            .WithInputGroup(InputGroup.FleaCounter)
            .WithOutputGroup(OutputGroup.FleaCounter)
            .WithBroadcasterGroup(BroadcasterGroup.FleaCounter));
        
        Categories.Npcs.Add(new PreloadObject("Fleamaster NPC", "fleamaster_npc",
            ("Aqueduct_05_festival", "Caravan_States/Flea Festival/Flea Game - Juggling/Flea Games Host NPC"),
            preloadAction: MiscFixers.FixFleamaster)
            .WithConfigGroup(ConfigGroup.Npcs)
            .WithBroadcasterGroup(BroadcasterGroup.Npcs)
            .WithFlipAction(MiscFixers.FlipBasicNpc));
        
        /*Categories.Misc.Add(new PreloadObject("Juggle Flea", "juggle_flea",
            ("Aqueduct_05_festival", "Caravan_States/Flea Festival/Flea Game - Juggling/Bellfleas/Bellflea Juggler"),
            postSpawnAction: MiscFixers.FixJuggleFlea));
        
        Categories.Misc.Add(new PreloadObject("Dodge Flea", "dodge_flea",
            ("Aqueduct_05_festival", "Caravan_States/Flea Festival/Flea Game - Dodging/Bellfleas/Bellflea Swooper")));*/
        
        Categories.Misc.Add(new PreloadObject("Bounce Flea", "bounce_flea",
            ("Aqueduct_05_festival", "Caravan_States/Flea Festival/Flea Game - Bouncing/Bellfleas/Bellflea Bouncer"),
            description: "Only appears when the FlyStraight or FlyWave trigger is run.",
            postSpawnAction: MiscFixers.AddComponent<MiscFixers.BounceFlea>)
            .WithConfigGroup(ConfigGroup.BounceFlea)
            .WithReceiverGroup(ReceiverGroup.BounceFlea)
            .WithInputGroup(InputGroup.BounceFlea)
            .WithBroadcasterGroup(BroadcasterGroup.Hittable));
        
        Categories.Misc.Add(new PreloadObject("Dodge Flea", "dodge_flea",
            ("Aqueduct_05_festival", "Caravan_States/Flea Festival/Flea Game - Dodging/Bellfleas/Bellflea Swooper"),
            description: "Only appears when the Fly trigger is run.",
            postSpawnAction: MiscFixers.AddComponent<MiscFixers.DodgeFlea>)
            .WithConfigGroup(ConfigGroup.DodgeFlea)
            .WithReceiverGroup(ReceiverGroup.DodgeFlea)
            .WithInputGroup(InputGroup.DodgeFlea)
            .WithBroadcasterGroup(BroadcasterGroup.Hittable));

        Categories.Platforming.Add(new PreloadObject("Flea Boat", "flea_boat",
            ("Aqueduct_05_festival",
                "Caravan_States/Flea Festival/Flea Game - Bouncing/Inactive While Playing/pontoon_notplaying"),
            preloadAction: o => o.LocateMyFSM("Reset Pos On Enable").enabled = false));

        /*Categories.Platforming.Add(new PreloadObject("Flea Dodge Platform", "dodge_plat",
            ("Aqueduct_05_festival",
                "Caravan_States/Flea Festival/Flea Game - Dodging/Active While Playing/Dodge Plat L")));*/
    }

    private static void AddMossObjects()
    {
        AddEnemy("Mossgrub", "mossbone_crawler", ("Arborium_09", "MossBone Crawler (1)"),
                preloadAction: MiscFixers.AddComponent<EnemyFixers.Mossgrub>)
            .WithReceiverGroup(ReceiverGroup.Wakeable)
            .WithRotationGroup(RotationGroup.Four)
            .WithConfigGroup(ConfigGroup.Wakeable);
        AddEnemy("Falling Mossgrub", "mossbone_crawler_summon", 
            ("Weave_03", "Boss Scene/MossBone Crawler Summon"),
            preloadAction: o =>
            {
                o.GetComponent<HealthManager>().hasSpecialDeath = false;
                var anim = o.GetComponent<tk2dSpriteAnimator>();
                anim.defaultClipId = anim.GetClipIdByName("SummonFall");
            },
            postSpawnAction: o =>
            {
                var fsm = o.LocateMyFSM("Summon Control");
                fsm.GetState("Dormant").AddAction(() => fsm.SendEvent("SPAWN"), 0);
                fsm.GetState("Position").AddAction(() => fsm.SendEvent("FINISHED"), 0);
                fsm.GetState("Corpse Away").DisableAction(11);
            }).SpritePreview = true;
        AddEnemy("Massive Mossgrub", "mossbone_crawler_fat",
            ("Arborium_09", "MossBone Crawler Fat"));

        AddEnemy("Mossmir", "mossbone_fly",
            ("Arborium_04", "MossBone Fly (1)"));

        AddEnemy("Moss Mother", "moss_mother",
            ("Tut_03", "Black Thread States/Normal World/Battle Scene/Wave 1/Mossbone Mother"), 
            postSpawnAction: EnemyFixers.FixMossMother)
            .WithConfigGroup(ConfigGroup.MossMother)
            .WithBroadcasterGroup(BroadcasterGroup.SlamBosses);

        Categories.Misc.Add(new PreloadObject("Shell String", "shell_string",
            ("Tut_05", "shaman_hang_string_short"),
            uiSprite: ResourceUtils.LoadSpriteResource("shell_string")));
        Categories.Misc.Add(new PreloadObject("Shell Wall", "shell_wall",
            ("Tut_05", "Snail_Collapse_wall (2)"),
            preloadAction: o =>
            {
                o.transform.DisableChild(0);
                o.transform.DisableChild(1, 0);
                o.transform.DisableChild(3);
                o.transform.DisableChild(7);
                o.transform.DisableChild(12);
                o.transform.DisableChild(13);
                o.transform.DisableChild(15);
                o.transform.DisableChild(17);
                o.transform.DisableChild(19);
                o.transform.DisableChild(21);
                o.transform.DisableChild(22);
                o.transform.DisableChild(28);
            },
            postSpawnAction: MiscFixers.FixSimpleBreakableWall,
            uiSprite: ResourceUtils.LoadSpriteResource("shell_wall"))
            .WithConfigGroup(ConfigGroup.PersistentBreakable)
            .WithBroadcasterGroup(BroadcasterGroup.PersistentBreakable));

        Categories.Misc.Add(new PreloadObject("Moss Cocoon", "moss_cocoon",
            ("Tut_03", "Black Thread States/Normal World/Battle Scene/Trap Cocoons/MossBone Cocoon (7)"),
            preloadAction: o =>
            {
                o.transform.SetScale2D(Vector2.one);
                o.transform.SetRotation2D(0);
            }).WithBroadcasterGroup(BroadcasterGroup.Killable));

        Categories.Misc.Add(new PreloadObject("Moss Ball", "moss_ball_break",
                ("Tut_02", "moss_ball_break (11)"),
                preloadAction: MiscFixers.FixRotation,
                postSpawnAction: MiscFixers.FixBreakable)
            .WithConfigGroup(ConfigGroup.BreakableDecor)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));

        AddEnemy("Aknid Hatchling", "grove_pilgrim_hatchling",
            ("localpoolprefabs_assets_areaclover.bundle", "Assets/Prefabs/Hornet Enemies/Aspid Hatchling.prefab"),
            notSceneBundle: true,
            postSpawnAction: EnemyFixers.FixHatchling)
            .WithConfigGroup(ConfigGroup.Aknids);
        AddEnemy("Aknid", "aspid_collector",
            ("Mosstown_01", "Black Thread States Thread Only Variant/Black Thread World/Aspid Collector"),
            postSpawnAction: EnemyFixers.FixAknid)
            .WithConfigGroup(ConfigGroup.Aknid);
        AddEnemy("Aknid Mother", "grove_pilgrim",
            ("localpoolprefabs_assets_areadust.bundle", "Assets/Prefabs/Hornet Enemies/Grove Pilgrim Fly.prefab"),
            notSceneBundle: true,
            preloadAction: EnemyFixers.FixAknidMother)
            .WithConfigGroup(ConfigGroup.AknidMother);
        
        var silkAcidCloud = new GameObject("[Architect] Silk Acid Cloud");
        silkAcidCloud.SetActive(false);
        Object.DontDestroyOnLoad(silkAcidCloud);
        var silkAcid = Categories.Attacks.Add(new CustomObject("Silk Acid Cloud", "silk_acid", 
                silkAcidCloud,
                description:"Appears when the 'Activate' trigger is run.",
                sprite: ResourceUtils.LoadSpriteResource("silk_acid", ppu:128))
            .WithReceiverGroup(ReceiverGroup.SilkAcid)
            .WithRotationGroup(RotationGroup.All)
            .WithScaleAction((o, s) =>
            {
                o.transform.GetChild(0).localScale *= s;
            }));
        
        PreloadManager.RegisterPreload(new BasicPreload(
            "localpoolprefabs_assets_areacloverareamoss", 
            "Assets/Prefabs/Hornet Enemies/SilkAcid BurstCloud.prefab", o =>
            {
                var was = o.activeSelf;
                o.SetActive(false);
                var o2 = Object.Instantiate(o, silkAcidCloud.transform);
                if (was) o.SetActive(true);
                silkAcid.Offset = o2.transform.GetChild(1).transform.localPosition;
            }, notSceneBundle: true));

        Categories.Effects.Add(new PreloadObject("Dust Effect", "emerge_dust",
            ("Greymoor_13", "Pilgrim 03/Drop Dust"),
            description:"Appears when the 'Emit' trigger is run.",
            sprite: ResourceUtils.LoadSpriteResource("dust", ppu:64),
            preloadAction: MiscFixers.FixDust)
            .WithReceiverGroup(ReceiverGroup.Dust)
            .WithConfigGroup(ConfigGroup.Dust)
            .WithBroadcasterGroup(BroadcasterGroup.Finishable));
        
        AddEnemy("Overgrown Pilgrim", "pilgrim_moss_spitter",
            ("Mosstown_01", "Black Thread States Thread Only Variant/Normal World/Pilgrim Moss Spitter"),
            preloadAction: MiscFixers.FixRotation);

        Categories.Attacks.Add(new PreloadObject("Moss Ball", "moss_ball",
                ("localpoolprefabs_assets_areamoss",
                    "Assets/Prefabs/Enemies/Fungus 1 + 2/Grass Ball.prefab"),
                description:"Usually already landed by the time the room finishes loading.\n" +
                            "Best used with the Object Spawner.",
                notSceneBundle: true)
            .WithConfigGroup(ConfigGroup.Velocity)
            .WithInputGroup(InputGroup.Velocity)
            .WithReceiverGroup(ReceiverGroup.Velocity));

        Categories.Attacks.Add(new PreloadObject("Aknid Glob", "aspid_glob",
                ("localpoolprefabs_assets_areamoss",
                    "Assets/Prefabs/Hornet Enemies/Aspid Collector Glob.prefab"),
                description:"Usually already landed by the time the room finishes loading.\n" +
                            "Best used with the Object Spawner.",
                notSceneBundle: true)
            .WithConfigGroup(ConfigGroup.Velocity)
            .WithInputGroup(InputGroup.Velocity)
            .WithReceiverGroup(ReceiverGroup.Velocity));
        
        Categories.Attacks.Add(new PreloadObject("Aknid Bullet", "aspid_bullet",
                ("localpoolprefabs_assets_areacrawl", 
                    "Assets/Prefabs/Hornet Enemies/Aspid Bullet.prefab"),
                description:"Usually already landed by the time the room finishes loading.\n" +
                            "Best used with the Object Spawner.",
                notSceneBundle: true)
            .WithConfigGroup(ConfigGroup.Velocity)
            .WithInputGroup(InputGroup.Velocity)
            .WithReceiverGroup(ReceiverGroup.Velocity)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));
        
        AddEnemy("Pilgrim Groveller", "pilgrim_03",
            ("Mosstown_01", "Pilgrim 03 (1)"));

        AddEnemy("Pilgrim Pouncer", "pilgrim_01",
            ("Mosstown_01", "Pilgrim 01"));

        AddEnemy("Pilgrim Hornfly", "pilgrim_hornfly",
            ("Bone_East_14b", "Pilgrim 04"),
            preloadAction: MiscFixers.AddComponent<EnemyFixers.Hornfly>)
            .WithConfigGroup(ConfigGroup.Hornfly)
            ;

        AddEnemy("Pilgrim Hulk", "pilgrim_hulk",
            ("Bone_East_14b", "Pilgrim 02 (1)"));

        AddEnemy("Winged Pilgrim", "pilgrim_fly",
            ("Coral_32", "Black Thread States/Black Thread World/Black_Thread_Core/Enemy Group/Pilgrim Fly"));

        AddEnemy("Elder Pilgrim", "elder_pilgrim",
            ("Bonegrave", "Pilgrim Groups/Group 1/Act3 Pilgrim 05"), 
            preloadAction: EnemyFixers.FixElderPilgrim,
            postSpawnAction: EnemyFixers.FixBonegravePilgrim);
        AddEnemy("Pilgrim Guide", "pilgrim_guide",
            ("Bonegrave", "Pilgrim Groups/Group 2/Pilgrim StaffWielder"), 
            preloadAction: EnemyFixers.KeepActive,
            postSpawnAction: EnemyFixers.FixBonegravePilgrim);
        
        AddEnemy("Covetous Pilgrim", "covetous_pilgrim",
            ("Bonegrave", "Pilgrim Groups/Rosary Pilgrim Scene/Rosary Pilgrim"),
            postSpawnAction: EnemyFixers.FixCovetousPilgrim);
        
        Categories.Misc.Add(new PreloadObject("Rosary Bead", "rosary",
            ("Bonegrave", "Pilgrim Groups/Rosary Pilgrim Scene/Geo Small Persistent (4)"),
            preloadAction: o => o.AddComponent<PngObject>(),
            description:"Can be configured to be worth any number of rosaries\n" +
                        "and to use a Custom PNG texture.")
            .WithConfigGroup(ConfigGroup.RosaryBead));

        AddEnemy("Pilgrim Hiker", "pilgrim_hiker",
            ("Coral_32", "Black Thread States/Black Thread World/Black_Thread_Core/Enemy Group/Pilgrim Hiker"));

        AddEnemy("Pilgrim Bellbearer", "pilgrim_bell",
            ("Greymoor_13", "Black Thread States Thread Only Variant/Normal World/Pilgrim BellThrower"),
            preloadAction: MiscFixers.FixRotation);
        AddEnemy("Winged Pilgrim Bellbearer", "pilgrim_wingbell",
            ("Greymoor_13", "Black Thread States Thread Only Variant/Black Thread World/Pilgrim Bellthrower Fly"),
            preloadAction: MiscFixers.FixRotation)
            ;

        AddSolid("Moss Grotto Platform 1", "moss_plat_01",
            ("Weave_03", "bone_plat_01 (6)"));
        AddSolid("Moss Grotto Platform 2", "bone_plat_01",
            ("Tut_02", "bone_plat_01"));
        AddSolid("Moss Grotto Platform 3", "bone_plat_02",
            ("Tut_02", "bone_plat_02"));

        Categories.Interactable.Add(new PreloadObject("Pilgrim Trap Wire", "pilgrim_trap_wire",
                ("Mosstown_02", "Pilgrim Trap Wire"), postSpawnAction: InteractableFixers.FixTrapWire)
            .WithBroadcasterGroup(BroadcasterGroup.Activatable)
            .WithRotationGroup(RotationGroup.All));

        Categories.Hazards.Add(new PreloadObject("Pilgrim Trap Spike", "pilgrim_trap_spike",
                ("Mosstown_02", "traps_left/Pilgrim Trap Spike"),
                description: "This spike starts hidden, the 'Activate' trigger will\n" +
                             "cause the spike to come out of the ground.")
            .WithReceiverGroup(ReceiverGroup.Trap)
            .WithConfigGroup(ConfigGroup.Hazards));

        Categories.Npcs.Add(new PreloadObject("Pilby NPC", "pilby_death",
            ("Bonetown", "Black Thread States/Normal World/Bonetown Resident"),
            preloadAction: EnemyFixers.KeepActive,
            postSpawnAction: MiscFixers.FixPilby))
            .WithConfigGroup(ConfigGroup.Npcs)
            .WithBroadcasterGroup(BroadcasterGroup.Npcs)
            .WithReceiverGroup(ReceiverGroup.Pilby);

        Categories.Npcs.Add(new PreloadObject("Flick NPC", "flick_npc",
            ("Bonetown", 
                "Black Thread States/Normal World/RestBench Control/Bench Getting Repaired/Fixer Pilgrim Bench Repair"),
            postSpawnAction: MiscFixers.AddComponent<MiscFixers.Flick>))
            .WithConfigGroup(ConfigGroup.Npcs)
            .WithBroadcasterGroup(BroadcasterGroup.Npcs)
            .WithFlipAction(MiscFixers.FlipBasicNpc);

        Categories.Misc.Add(new PreloadObject("Front Egg Statue", "shard_statue_4", 
            ("Tut_01b", "Shell Shard Fossil Tiny Front"),
            preloadAction: MiscFixers.FixRotation,
            postSpawnAction: MiscFixers.FixStatue)
            .WithRotationGroup(RotationGroup.Eight)
            .WithConfigGroup(ConfigGroup.Statue)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));

        Categories.Misc.Add(new PreloadObject("Side Egg Statue", "shard_statue_2", 
            ("Coral_36", "Shell Shard Fossil Tiny Egg"),
            preloadAction: MiscFixers.FixRotation,
            postSpawnAction: MiscFixers.FixStatue)
            .WithRotationGroup(RotationGroup.Eight)
            .WithConfigGroup(ConfigGroup.Statue)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));

        Categories.Misc.Add(new PreloadObject("Conch Statue", "shard_statue_6", 
            ("Coral_40", "Shell Shard Fossil Coral Conch"),
            preloadAction: MiscFixers.FixRotation,
            postSpawnAction: MiscFixers.FixStatue)
            .WithRotationGroup(RotationGroup.Eight)
            .WithConfigGroup(ConfigGroup.Statue)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));

        Categories.Misc.Add(new PreloadObject("Pilgrim Statue", "shard_statue_5", 
            ("Tut_01b", "Shell Shard Fossil Mid (1)"),
            preloadAction: MiscFixers.FixRotation,
            postSpawnAction: MiscFixers.FixStatue)
            .WithRotationGroup(RotationGroup.Eight)
            .WithConfigGroup(ConfigGroup.Statue)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));

        Categories.Misc.Add(new PreloadObject("Spiral Statue", "shard_statue_3", 
            ("Bone_East_LavaChallenge", "Shell Shard Fossil Mid"),
            preloadAction: MiscFixers.FixRotation,
            postSpawnAction: MiscFixers.FixStatue)
            .WithRotationGroup(RotationGroup.Eight)
            .WithConfigGroup(ConfigGroup.Statue)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));

        Categories.Misc.Add(new PreloadObject("Marrowmaw Statue", "shard_statue_1", 
            ("Coral_36", "Shell Shard Fossil Beast"),
            postSpawnAction: MiscFixers.FixStatue)
            .WithRotationGroup(RotationGroup.Eight)
            .WithConfigGroup(ConfigGroup.Statue)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));

        Categories.Misc.Add(new PreloadObject("Clam Statue S (Side)", "clam_statue_s_side", 
            ("Bay_Island_Clam", "Shell Shard Fossil Clam Small Variant"),
            postSpawnAction: MiscFixers.FixStatue)
            .WithRotationGroup(RotationGroup.Eight)
            .WithConfigGroup(ConfigGroup.Statue)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));

        Categories.Misc.Add(new PreloadObject("Clam Statue S (Front)", "clam_statue_s_front", 
            ("Bay_Island_Clam", "Shell Shard Fossil Clam Small Front Variant"),
            postSpawnAction: MiscFixers.FixStatue)
            .WithRotationGroup(RotationGroup.Eight)
            .WithConfigGroup(ConfigGroup.Statue)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));
        
        Categories.Misc.Add(new PreloadObject("Clam Statue L", "clam_statue_l", 
            ("Bay_Island_Clam", "Shell Shard Fossil Clam Large Variant"),
            postSpawnAction: MiscFixers.FixStatue)
            .WithRotationGroup(RotationGroup.Eight)
            .WithConfigGroup(ConfigGroup.Statue)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));

        Categories.Misc.Add(new PreloadObject("Fixer Statue", "flick_statue",
                ("Bonetown", "Black Thread States/Normal World/fixer_constructs/fixer_statue/Shell Shard Fossil Big"),
                postSpawnAction: MiscFixers.FixFixerStatue)
            .WithRotationGroup(RotationGroup.Eight)
            .WithConfigGroup(ConfigGroup.Statue)
            .WithBroadcasterGroup(BroadcasterGroup.Breakable));
    }

    private static PlaceableObject AddEnemy(
        string name,
        string id,
        (string, string) path, 
        string description = null, 
        bool notSceneBundle = false,
        [CanBeNull] Action<GameObject> preloadAction = null,
        [CanBeNull] Action<GameObject> postSpawnAction = null)
    {
        return Categories.Enemies.Add(new PreloadObject(name, id,
                path,
                description,
                notSceneBundle: notSceneBundle,
                preloadAction: preloadAction,
                postSpawnAction: postSpawnAction)
            .WithReceiverGroup(ReceiverGroup.Enemies)
            .WithBroadcasterGroup(BroadcasterGroup.Enemies)
            .WithConfigGroup(ConfigGroup.Enemies)
            .WithOutputGroup(OutputGroup.Enemies));
    }

    private static PlaceableObject AddSolid(string name, string id, 
        (string, string) path,
        Sprite uiSprite = null,
        [CanBeNull] Action<GameObject> preloadAction = null,
        [CanBeNull] Action<GameObject> postSpawnAction = null)
    {
        return Categories.Solids.Add(new PreloadObject(name, id, path, preloadAction: preloadAction, 
                uiSprite: uiSprite,
                postSpawnAction: postSpawnAction))
            .WithRotationGroup(RotationGroup.Four)
            .WithConfigGroup(ConfigGroup.Colliders);
    }
}
