using System.Collections.Generic;
using DMF_Lib;
using System.IO;
using UnityEngine;
using GRGLib.Maybe;
using HarmonyLib;
using HarmonyLib;

namespace gvRolesMod;


public class gvRolesMod : IDuperyPlugin
{
    public ID PluginID { get; } = new ID("gv", "gvRolesMod");

    public Version PluginVersion { get; } = new Version(1, 0, 0);

    public IDictionary<ID, DependencyData> PluginDependencies { get; } = new Dictionary<ID, DependencyData>();

    public string PluginName => "gv's Roles Mod";

    public string Author => "gv";

    public string Description => "A common mod with multiple people (For now, 5KBird, Wingidon, Vitvitcher, 7dni and me (gv) ) where we add roles.";

    public void PreInit(PreInitCore Core, string _mod_path)
    {
        RegisterSpriteFromName("Instigator",Instigator.ID,Core,_mod_path);
        RegisterSpriteFromName("GuiltyClient",GuiltyClient.ID,Core,_mod_path);
        RegisterSpriteFromName("Contrarian",Contrarian.ID,Core,_mod_path);
        RegisterSpriteFromName("TourGuide",TourGuide.ID,Core,_mod_path);
        RegisterSpriteFromName("Analyst",Analyst.ID,Core,_mod_path);
        RegisterSpriteFromName("Prankster",Prankster.ID,Core,_mod_path);
        RegisterSpriteFromName("Cartographer",Cartographer.ID,Core,_mod_path);


                RegisterSpriteFromName("Ranger",Ranger.ID,Core,_mod_path);
        RegisterSpriteFromName("Lecturer",Lecturer.ID,Core,_mod_path);
        RegisterSpriteFromName("Tamer",Tamer.ID,Core,_mod_path);
        RegisterSpriteFromName("Mistwalker",Mistwalker.ID,Core,_mod_path);
        RegisterSpriteFromName("Raven",Raven.ID,Core,_mod_path);
        RegisterSpriteFromName("Spirit",Spirit.ID,Core,_mod_path);
        RegisterSpriteFromName("Apparition",Apparition.ID,Core,_mod_path);
        RegisterSpriteFromName("GrimReaper",GrimReaper.ID,Core,_mod_path);
        RegisterSpriteFromName("Riot",Riot.ID,Core,_mod_path);
        RegisterSpriteFromName("Bodyswapper",Bodyswapper.ID,Core,_mod_path);
        //RegisterSpriteFromName("Murderer",Murderer.ID,Core,_mod_path);
        RegisterSpriteFromName("Forger",Forger.ID,Core,_mod_path);
        RegisterSpriteFromName("Blackmailer",Blackmailer.ID,Core,_mod_path);
        RegisterSpriteFromName("Newscaster",Newscaster.ID,Core,_mod_path);
        RegisterSpriteFromName("KnowItAll",KnowItAll.ID,Core,_mod_path);
        RegisterSpriteFromName("Jeweler",Jeweler.ID,Core,_mod_path);
        RegisterSpriteFromName("HorseBetter",HorseBetter.ID,Core,_mod_path);
        RegisterSpriteFromName("Banco",Banco.ID,Core,_mod_path);
        RegisterSpriteFromName("DartPlayer",DartPlayer.ID,Core,_mod_path);
        RegisterSpriteFromName("BingoCaller",BingoCaller.ID,Core,_mod_path);
        RegisterSpriteFromName("Plumber",Plumber.ID,Core,_mod_path);
        RegisterSpriteFromName("Locksmith",Locksmith.ID,Core,_mod_path);
        RegisterSpriteFromName("Purist",Purist.ID,Core,_mod_path);
        RegisterSpriteFromName("Star",Star.ID,Core,_mod_path);
        RegisterSpriteFromName("Scout",Scout.ID,Core,_mod_path);

        // Register config file or images here.
    }

    public void Init(InitCore Core)
    {
        // Register roles and other role data hee.

        // Register the new role "Instigator" with the framework and save the Roles value
        // for the actual role to use later.
        Instigator.roleValue = Core.RegisterRole(Instigator.ID, new RoleMetaData(
            Instigator.ID.maybe(),
            RoleClassifications.UNDERLING,
            new InstigatorFactory(),
            new Dictionary<ID, int>()
            {
                { BaseGameIDs.RegionClock, 0 },
                { BaseGameIDs.RegionBackAlley, 0 },
                { BaseGameIDs.RegionCasino, 0 },
                { BaseGameIDs.RegionDocks, 0 }
            }
        ));
        GuiltyClient.roleValue = Core.RegisterRole(GuiltyClient.ID, new RoleMetaData(
            GuiltyClient.ID.maybe(),
            RoleClassifications.UNDERLING,
            new GuiltyClientFactory(),
            new Dictionary<ID, int>()
            {
                { BaseGameIDs.RegionClock, 0 },
                { BaseGameIDs.RegionBackAlley, 0 },
                { BaseGameIDs.RegionCasino, 0 },
                { BaseGameIDs.RegionDocks, 0 }
            }
        ));
        Contrarian.roleValue = Core.RegisterRole(Contrarian.ID, new RoleMetaData(
            Contrarian.ID.maybe(),
            RoleClassifications.MEDDLER,
            new ContrarianFactory(),
            new Dictionary<ID, int>()
            {
                { BaseGameIDs.RegionClock, 0 },
                { BaseGameIDs.RegionBackAlley, 0 },
                { BaseGameIDs.RegionCasino, 0 },
                { BaseGameIDs.RegionDocks, 0 }
            }
        ));
        TourGuide.roleValue = Core.RegisterRole(TourGuide.ID, new RoleMetaData(
            TourGuide.ID.maybe(),
            RoleClassifications.INNOCENT,
            new TourGuideFactory(),
            new Dictionary<ID, int>()
            {
                { BaseGameIDs.RegionClock, 0 },
                { BaseGameIDs.RegionBackAlley, 0 },
                { BaseGameIDs.RegionCasino, 0 },
                { BaseGameIDs.RegionDocks, 0 }
            }
        ));
        Analyst.roleValue = Core.RegisterRole(Analyst.ID, new RoleMetaData(
            Analyst.ID.maybe(),
            RoleClassifications.INNOCENT,
            new AnalystFactory(),
            new Dictionary<ID, int>()
            {
                { BaseGameIDs.RegionClock, 0 },
                { BaseGameIDs.RegionBackAlley, 0 },
                { BaseGameIDs.RegionCasino, 0 },
                { BaseGameIDs.RegionDocks, 0 }
            }
        ));
        Prankster.roleValue = Core.RegisterRole(Prankster.ID, new RoleMetaData(
            Prankster.ID.maybe(),
            RoleClassifications.MEDDLER,
            new PranksterFactory(),
            new Dictionary<ID, int>()
            {
                { BaseGameIDs.RegionClock, 0 },
                { BaseGameIDs.RegionBackAlley, 0 },
                { BaseGameIDs.RegionCasino, 0 },
                { BaseGameIDs.RegionDocks, 0 }
            }
        ));
        Cartographer.roleValue = Core.RegisterRole(Cartographer.ID, new RoleMetaData(
            Cartographer.ID.maybe(),
            RoleClassifications.INNOCENT,
            new CartographerFactory(),
            new Dictionary<ID, int>()
            {
                { BaseGameIDs.RegionClock, 0 },
                { BaseGameIDs.RegionBackAlley, 0 },
                { BaseGameIDs.RegionCasino, 0 },
                { BaseGameIDs.RegionDocks, 0 }
            }
        ));



        Ranger.roleValue = Core.RegisterRole(Ranger.ID, new RoleMetaData(
            Ranger.ID.maybe(),
            RoleClassifications.INNOCENT,
            new RangerFactory(),
            new Dictionary<ID, int>()
            {
                { BaseGameIDs.RegionClock, 0 }
            }
        ));
        Lecturer.roleValue = Core.RegisterRole(Lecturer.ID, new RoleMetaData(
            Lecturer.ID.maybe(),
            RoleClassifications.MEDDLER,
            new LecturerFactory(),
            new Dictionary<ID, int>()
            {
                { BaseGameIDs.RegionClock, 0 }
            }
        ));
        Tamer.roleValue = Core.RegisterRole(Tamer.ID, new RoleMetaData(
            Tamer.ID.maybe(),
            RoleClassifications.MEDDLER,
            new TamerFactory(),
            new Dictionary<ID, int>()
            {
                { BaseGameIDs.RegionDocks, 0 }
            }
        ));
        Mistwalker.roleValue = Core.RegisterRole(Mistwalker.ID, new RoleMetaData(
            Mistwalker.ID.maybe(),
            RoleClassifications.TRAITOR,
            new MistwalkerFactory(),
            new Dictionary<ID, int>()
            {
                { BaseGameIDs.RegionClock, 0 }
            }
        ));
        Raven.roleValue = Core.RegisterRole(Raven.ID, new RoleMetaData(
            Raven.ID.maybe(),
            RoleClassifications.INNOCENT,
            new RavenFactory(),
            new Dictionary<ID, int>()
            {
                { BaseGameIDs.RegionClock, 0 }
            }
        ));
        Spirit.roleValue = Core.RegisterRole(Spirit.ID, new RoleMetaData(
            Spirit.ID.maybe(),
            RoleClassifications.MEDDLER,
            new SpiritFactory(),
            new Dictionary<ID, int>()
            {
                { BaseGameIDs.RegionClock, 0 }
            }
        ));
        Apparition.roleValue = Core.RegisterRole(Apparition.ID, new RoleMetaData(
            Apparition.ID.maybe(),
            RoleClassifications.UNDERLING,
            new ApparitionFactory(),
            new Dictionary<ID, int>()
            {
                { BaseGameIDs.RegionClock, 0 }
            }
        ));
        GrimReaper.roleValue = Core.RegisterRole(GrimReaper.ID, new RoleMetaData(
            GrimReaper.ID.maybe(),
            RoleClassifications.TRAITOR,
            new GrimReaperFactory(),
            new Dictionary<ID, int>()
            {
                { BaseGameIDs.RegionClock, 0 }
            }
        ));
        Riot.roleValue = Core.RegisterRole(Riot.ID, new RoleMetaData(
            Riot.ID.maybe(),
            RoleClassifications.TRAITOR,
            new RiotFactory(),
            new Dictionary<ID, int>()
            {
                { BaseGameIDs.RegionClock, 0 }
            }
        ));
        Bodyswapper.roleValue = Core.RegisterRole(Bodyswapper.ID, new RoleMetaData(
            Bodyswapper.ID.maybe(),
            RoleClassifications.MEDDLER,
            new BodyswapperFactory(),
            new Dictionary<ID, int>()
            {
                { BaseGameIDs.RegionClock, 0 },
                { BaseGameIDs.RegionBackAlley, 0 },
                { BaseGameIDs.RegionCasino, 0 },
                { BaseGameIDs.RegionDocks, 0 }
            }
        ));

        //Murderer.roleValue = Core.RegisterRole(Murderer.ID, new RoleMetaData(
        //            Murderer.ID.maybe(),
        //            RoleClassifications.UNDERLING,
        //            new MurdererFactory(),
        //            new Dictionary<ID, int>()
        //            {
        //                { BaseGameIDs.RegionClock, 0 }
        //            }
        //        ));
//
        //
//
Forger.roleValue = Core.RegisterRole(Forger.ID, new RoleMetaData(
            Forger.ID.maybe(),
            RoleClassifications.UNDERLING,
            new ForgerFactory(),
            new Dictionary<ID, int>()
            {
                { BaseGameIDs.RegionClock, 0 },
                { BaseGameIDs.RegionBackAlley, 0 },
                { BaseGameIDs.RegionCasino, 0 },
                { BaseGameIDs.RegionDocks, 0 }
            }
        ));
Blackmailer.roleValue = Core.RegisterRole(Blackmailer.ID, new RoleMetaData(
            Blackmailer.ID.maybe(),
            RoleClassifications.UNDERLING,
            new BlackmailerFactory(),
            new Dictionary<ID, int>()
            {
                { BaseGameIDs.RegionClock, 0 },
                { BaseGameIDs.RegionBackAlley, 0 },
                { BaseGameIDs.RegionCasino, 0 },
                { BaseGameIDs.RegionDocks, 0 }
            }
        ));
        Newscaster.roleValue = Core.RegisterRole(Newscaster.ID, new RoleMetaData(
            Newscaster.ID.maybe(),
            RoleClassifications.INNOCENT,
            new NewscasterFactory(),
            new Dictionary<ID, int>()
            {
                { BaseGameIDs.RegionClock, 0 },
                { BaseGameIDs.RegionBackAlley, 0 },
                { BaseGameIDs.RegionCasino, 0 },
                { BaseGameIDs.RegionDocks, 0 }
            }
        ));
        KnowItAll.roleValue = Core.RegisterRole(KnowItAll.ID, new RoleMetaData(
            KnowItAll.ID.maybe(),
            RoleClassifications.MEDDLER,
            new KnowItAllFactory(),
            new Dictionary<ID, int>()
            {
                { BaseGameIDs.RegionClock, 0 },
                { BaseGameIDs.RegionBackAlley, 0 },
                { BaseGameIDs.RegionCasino, 0 },
                { BaseGameIDs.RegionDocks, 0 }
            }
        ));
        Jeweler.roleValue = Core.RegisterRole(Jeweler.ID, new RoleMetaData(
            Jeweler.ID.maybe(),
            RoleClassifications.INNOCENT,
            new JewelerFactory(),
            new Dictionary<ID, int>()
            {
                { BaseGameIDs.RegionClock, 0 },
                { BaseGameIDs.RegionBackAlley, 0 },
                { BaseGameIDs.RegionCasino, 0 },
                { BaseGameIDs.RegionDocks, 0 }
            }
        ));
        HorseBetter.roleValue = Core.RegisterRole(HorseBetter.ID, new RoleMetaData(
            HorseBetter.ID.maybe(),
            RoleClassifications.INNOCENT,
            new HorseBetterFactory(),
            new Dictionary<ID, int>()
            {
                { BaseGameIDs.RegionCasino, 0 }
            }
        ));
        Banco.roleValue = Core.RegisterRole(Banco.ID, new RoleMetaData(
            Banco.ID.maybe(),
            RoleClassifications.INNOCENT,
            new BancoFactory(),
            new Dictionary<ID, int>()
            {
                { BaseGameIDs.RegionCasino, 0 }
            }
        ));
        DartPlayer.roleValue = Core.RegisterRole(DartPlayer.ID, new RoleMetaData(
            DartPlayer.ID.maybe(),
            RoleClassifications.INNOCENT,
            new DartPlayerFactory(),
            new Dictionary<ID, int>()
            {
               { BaseGameIDs.RegionCasino, 0 }
            }
        ));
        BingoCaller.roleValue = Core.RegisterRole(BingoCaller.ID, new RoleMetaData(
            BingoCaller.ID.maybe(),
            RoleClassifications.TRAITOR,
            new BingoCallerFactory(),
            new Dictionary<ID, int>()
            {
               { BaseGameIDs.RegionCasino, 0 }
            }
        ));
        Plumber.roleValue = Core.RegisterRole(Plumber.ID, new RoleMetaData(
            Plumber.ID.maybe(),
            RoleClassifications.MEDDLER,
            new PlumberFactory(),
            new Dictionary<ID, int>()
            {
                { BaseGameIDs.RegionCasino, 0 }
            }
        ));
        Locksmith.roleValue = Core.RegisterRole(Locksmith.ID, new RoleMetaData(
            Locksmith.ID.maybe(),
            RoleClassifications.INNOCENT,
            new LocksmithFactory(),
            new Dictionary<ID, int>()
            {
                { BaseGameIDs.RegionClock, 0 }
            }
        ));

        Purist.roleValue = Core.RegisterRole(Purist.ID, new RoleMetaData(
            Purist.ID.maybe(),
            RoleClassifications.TRAITOR,
            new PuristFactory(),
            new Dictionary<ID, int>()
            {
                { BaseGameIDs.RegionClock, 0 },
               { BaseGameIDs.RegionBackAlley, 0 },
               { BaseGameIDs.RegionCasino, 0 },
               { BaseGameIDs.RegionDocks, 0 }
            }
        ));
        Star.roleValue = Core.RegisterRole(Star.ID, new RoleMetaData(
            Star.ID.maybe(),
            RoleClassifications.INNOCENT,
            new StarFactory(),
            new Dictionary<ID, int>()
            {
                { BaseGameIDs.RegionClock, 0 },
               { BaseGameIDs.RegionBackAlley, 0 },
               { BaseGameIDs.RegionCasino, 0 },
               { BaseGameIDs.RegionDocks, 0 }
            }
        ));
			TimeTraveler.roleValue = Core.RegisterRole(TimeTraveler.ID, new RoleMetaData(
                new Maybe<ID>(), 
                RoleClassifications.INNOCENT, 
                new TimeTravelerFactory(), 
                new Dictionary<ID, int>
			{
				{
					BaseGameIDs.RegionClock,
					0
				},
				{
					BaseGameIDs.RegionBackAlley,
					0
				},
				{
					BaseGameIDs.RegionCasino,
					0
				},
				{
					BaseGameIDs.RegionDocks,
					0
				}
			}));
            
			Scout.roleValue = Core.RegisterRole(Scout.ID, new RoleMetaData(
            Scout.ID.maybe(),
                RoleClassifications.INNOCENT, 
                new ScoutFactory(), 
                new Dictionary<ID, int>
			{
				{
					BaseGameIDs.RegionClock,
					0
				},
				{
					BaseGameIDs.RegionBackAlley,
					0
				},
				{
					BaseGameIDs.RegionCasino,
					0
				},
				{
					BaseGameIDs.RegionDocks,
					0
				}
			}));







        Harmony harmony = new Harmony("gv");
        harmony.PatchAll();
    }

    public void PostInit(PostInitCore Core)
    {
        Core.GetRoleMetaData(BaseGameIDs.GetBaseGameID(Roles.PRIEST)).RegionTier.Clear();
    }
    
    private void RegisterSpriteFromName(string name, ID id,PreInitCore Core,string _mod_path)
    {
        string text = Path.Combine(_mod_path,"..","mod_images",name+".png");
        if (File.Exists(text))
        {
            Core.RegisterImage(id, text);
            return;
        }
        Debug.LogError(string.Concat(new string[]
        {
            "File does not exist : ",
            text,
            " (complete path : ",
            Path.GetFullPath(text),
            ")"
        }));
    }
}
