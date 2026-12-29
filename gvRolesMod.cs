using System.Collections.Generic;
using DMF_Lib;
using System.IO;
using UnityEngine;
using GRGLib.Maybe;
using HarmonyLib;
using HarmonyLib;
using System;
using System.Linq;


namespace gvRolesMod;


public class gvRolesMod : IDuperyPlugin
{
    public ID PluginID { get; } = new ID("gv", "gvRolesMod");

    public DMF_Lib.Version PluginVersion { get; } = new DMF_Lib.Version(1, 0, 0);

    public IDictionary<ID, DependencyData> PluginDependencies { get; } = new Dictionary<ID, DependencyData>();

    public string PluginName => "gv's Roles Mod";

    public string Author => "gv";

    public string Description => "A common mod with multiple people (For now, 5KBird, Wingidon, Vitvitcher, 7dni and me (gv) ) where we add roles.";

    private Dictionary<ID,bool> registered_images = new Dictionary<ID,bool>();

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
        RegisterSpriteFromName("Murderer",Murderer.ID,Core,_mod_path);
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
        RegisterSpriteFromName("TimeTraveler",TimeTraveler.ID,Core,_mod_path);
        RegisterSpriteFromName("CocktailServeur",CocktailServeur.ID,Core,_mod_path);
        RegisterSpriteFromName("Hypnotist",Hypnotist.ID,Core,_mod_path);
        RegisterSpriteFromName("Silent",Silent.ID,Core,_mod_path);
        RegisterSpriteFromName("Summoner",Summoner.ID,Core,_mod_path);
        RegisterSpriteFromName("Illiterate",Illiterate.ID,Core,_mod_path);
        RegisterSpriteFromName("Angel",Angel.ID,Core,_mod_path);
        RegisterSpriteFromName("Merfolk",Merfolk.ID,Core,_mod_path);
		RegisterSpriteFromName("Conformist",Conformist.ID,Core,_mod_path);
        RegisterSpriteFromName("Ringleader", Ringleader.ID, Core, _mod_path);
        RegisterSpriteFromName("PoisonPen", PoisonPen.ID, Core, _mod_path);
        RegisterSpriteFromName("Janitor", Janitor.ID, Core, _mod_path);
        RegisterSpriteFromName("Minter", Minter.ID, Core, _mod_path);
        RegisterSpriteFromName("Shuffler", Shuffler.ID, Core, _mod_path);
        RegisterSpriteFromName("Stacker", Stacker.ID, Core, _mod_path);
        RegisterSpriteFromName("Silvertongue", Silvertongue.ID, Core, _mod_path);
        RegisterSpriteFromName("Tracker", Tracker.ID, Core, _mod_path);
        RegisterSpriteFromName("Blackjack",Blackjack.ID,Core,_mod_path);
        RegisterSpriteFromName("Architect",Architect.ID,Core,_mod_path);

        // Register config file or images here.
    }

    public void Init(InitCore Core)
    {
        // Register roles and other role data hee.

        // Register the new role "Instigator" with the framework and save the Roles value
        // for the actual role to use later.

            Instigator.roleValue = RegisterRole(Core, Instigator.ID,new InstigatorFactory(),classification:RoleClassifications.UNDERLING);
            GuiltyClient.roleValue = RegisterRole(Core, GuiltyClient.ID,new GuiltyClientFactory(),classification:RoleClassifications.UNDERLING);
            Contrarian.roleValue = RegisterRole(Core, Contrarian.ID,new ContrarianFactory(),classification:RoleClassifications.MEDDLER);
            TourGuide.roleValue = RegisterRole(Core, TourGuide.ID,new TourGuideFactory());
            Analyst.roleValue = RegisterRole(Core, Analyst.ID,new AnalystFactory());
            Prankster.roleValue = RegisterRole(Core, Prankster.ID,new PranksterFactory(),classification:RoleClassifications.MEDDLER);
            Cartographer.roleValue = RegisterRole(Core, Cartographer.ID,new CartographerFactory());
            Ranger.roleValue = RegisterRole(Core, Ranger.ID,new RangerFactory(),generic:false,office:true);
            Lecturer.roleValue = RegisterRole(Core, Lecturer.ID,new LecturerFactory(),classification:RoleClassifications.MEDDLER,generic:false,office:true);
            Tamer.roleValue = RegisterRole(Core, Tamer.ID,new TamerFactory(),classification:RoleClassifications.MEDDLER,generic:false,docks:true);
            Mistwalker.roleValue = RegisterRole(Core, Mistwalker.ID,new MistwalkerFactory(),classification:RoleClassifications.TRAITOR);
            Raven.roleValue = RegisterRole(Core, Raven.ID,new RavenFactory());
            Spirit.roleValue = RegisterRole(Core, Spirit.ID,new SpiritFactory(),classification:RoleClassifications.MEDDLER);
            Apparition.roleValue = RegisterRole(Core, Apparition.ID,new ApparitionFactory(),classification:RoleClassifications.UNDERLING);
            GrimReaper.roleValue = RegisterRole(Core, GrimReaper.ID,new GrimReaperFactory(),classification:RoleClassifications.TRAITOR);
            Riot.roleValue = RegisterRole(Core, Riot.ID,new RiotFactory(),classification:RoleClassifications.TRAITOR,generic:false,office:true);
            Bodyswapper.roleValue = RegisterRole(Core, Bodyswapper.ID,new BodyswapperFactory(),classification:RoleClassifications.MEDDLER);
            Murderer.roleValue = RegisterRole(Core, Murderer.ID,new MurdererFactory(),classification:RoleClassifications.UNDERLING,generic:false,office:true);
            Forger.roleValue = RegisterRole(Core, Forger.ID,new ForgerFactory(),classification:RoleClassifications.UNDERLING);
            Blackmailer.roleValue = RegisterRole(Core, Blackmailer.ID,new BlackmailerFactory(),classification:RoleClassifications.UNDERLING);
            Newscaster.roleValue = RegisterRole(Core, Newscaster.ID,new NewscasterFactory());
            KnowItAll.roleValue = RegisterRole(Core, KnowItAll.ID,new KnowItAllFactory(),classification:RoleClassifications.MEDDLER);
            Jeweler.roleValue = RegisterRole(Core, Jeweler.ID,new JewelerFactory());
            HorseBetter.roleValue = RegisterRole(Core, HorseBetter.ID,new HorseBetterFactory(),generic:false,casino:true);
            Banco.roleValue = RegisterRole(Core, Banco.ID,new BancoFactory(),generic:false,casino:true);
            DartPlayer.roleValue = RegisterRole(Core, DartPlayer.ID,new DartPlayerFactory(),generic:false,casino:true);
            BingoCaller.roleValue = RegisterRole(Core, BingoCaller.ID,new BingoCallerFactory(),classification:RoleClassifications.TRAITOR,generic:false,casino:true);
            Plumber.roleValue = RegisterRole(Core, Plumber.ID,new PlumberFactory(),classification:RoleClassifications.MEDDLER,generic:false,casino:true);
            Locksmith.roleValue = RegisterRole(Core, Locksmith.ID,new LocksmithFactory(),generic:false,office:true);
            Purist.roleValue = RegisterRole(Core, Purist.ID,new PuristFactory(),classification:RoleClassifications.TRAITOR);
            Star.roleValue = RegisterRole(Core, Star.ID,new StarFactory());
            TimeTraveler.roleValue = RegisterRole(Core, TimeTraveler.ID,new TimeTravelerFactory());
            Scout.roleValue = RegisterRole(Core, Scout.ID,new ScoutFactory());
            CocktailServeur.roleValue = RegisterRole(Core, CocktailServeur.ID,new CocktailServeurFactory(),generic:false,casino:true);
            Hypnotist.roleValue = RegisterRole(Core, Hypnotist.ID,new HypnotistFactory(), classification:RoleClassifications.UNDERLING);
            Silent.roleValue = RegisterRole(Core, Silent.ID,new SilentFactory(), classification:RoleClassifications.TRAITOR);
            Summoner.roleValue = RegisterRole(Core, Summoner.ID,new SummonerFactory(), classification:RoleClassifications.TRAITOR,generic:false,office:true,casino:true);
            Illiterate.roleValue = RegisterRole(Core, Illiterate.ID,new IlliterateFactory(), classification:RoleClassifications.MEDDLER,generic:false,office:true,docks:true);
            Angel.roleValue = RegisterRole(Core, Angel.ID,new AngelFactory());
            Merfolk.roleValue = RegisterRole(Core, Merfolk.ID,new MerfolkFactory(), classification:RoleClassifications.UNDERLING,generic:false,docks:true);
            Conformist.roleValue = RegisterRole(Core, Conformist.ID, new ConformistFactory(), RoleClassifications.UNDERLING, true, false, false, false);
	        Ringleader.roleValue = RegisterRole(Core, Ringleader.ID, new RingleaderFactory(), RoleClassifications.TRAITOR, true, false, false, false);
            Janitor.roleValue = RegisterRole(Core, Janitor.ID, new JanitorFactory(), RoleClassifications.UNDERLING, generic: false, casino: true);
            PoisonPen.roleValue = RegisterRole(Core, PoisonPen.ID, new PoisonPenFactory(), classification: RoleClassifications.UNDERLING);
            Minter.roleValue = RegisterRole(Core, Minter.ID, new MinterFactory(), generic:false, casino:true);
            Shuffler.roleValue = RegisterRole(Core, Shuffler.ID, new ShufflerFactory(), generic:false,casino:true);
            Stacker.roleValue = RegisterRole(Core, Stacker.ID, new StackerFactory(),classification:RoleClassifications.TRAITOR, generic:false,casino:true);
            Silvertongue.roleValue = RegisterRole(Core, Silvertongue.ID, new SilvertongueFactory(), classification: RoleClassifications.UNDERLING);
            Tracker.roleValue = RegisterRole(Core, Tracker.ID, new TrackerFactory());
            Blackjack.roleValue = RegisterRole(Core, Blackjack.ID,new BlackjackFactory(),generic:false,casino:true);
            Architect.roleValue = RegisterRole(Core, Architect.ID, new ArchitectFactory());




        Harmony harmony = new Harmony("gv");
        harmony.PatchAll();
    }

    public void PostInit(PostInitCore Core)
    {
        //Core.GetRoleMetaData(BaseGameIDs.GetBaseGameID(Roles.PRIEST)).RegionTier.Clear();
    }
    
    private void RegisterSpriteFromName(string name, ID id,PreInitCore Core,string _mod_path)
    {
        string text = Path.Combine(_mod_path,"..","mod_images",name+".png");
        if (File.Exists(text))
        {
            Core.RegisterImage(id, text);
            registered_images[id]=true;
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

    private Roles RegisterRole(InitCore Core, ID id, IRoleDataFactory factory, RoleClassifications classification = RoleClassifications.INNOCENT,bool generic=true, bool office=false, bool casino=false,bool docks=false){
			
			Dictionary<ID,int> dict_regions=new Dictionary<ID, int>();
				if (generic || office)
				{dict_regions[BaseGameIDs.RegionClock]=0;}
				if (generic || casino)
				{dict_regions[BaseGameIDs.RegionCasino]=0;}
				if (generic || docks)
				{dict_regions[BaseGameIDs.RegionDocks]=0;}
				if (generic)
				{dict_regions[BaseGameIDs.RegionBackAlley]=0;}
                if (registered_images.GetValueOrDefault(id,false)) {
				return Core.RegisterRole(id, new RoleMetaData(
				id.maybe<ID>(), 
				classification, 
				factory, dict_regions));}
				else
{
			Debug.LogError(string.Format("Could not load image for role {0}!", id));
			return Core.RegisterRole(id, new RoleMetaData(
				new Maybe<ID>(), 
				classification, 
				factory, dict_regions));}
			
}


}
