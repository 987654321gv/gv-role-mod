using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using GRGLib.Extensions.Random;
using GRGLib.Maybe;
using Save;
using BepInEx;
using HarmonyLib;
using UnityEngine;
using BepInEx.Configuration;
using System.Reflection;
using Nodes.Logic;
using GRGLib.Serializable;
using CaseCreation;
using Leads;
using gvRolesMod;


class PrimeSuspectPatches
{
    [HarmonyPatch]
    internal class RegionDataSOPatch
    {
    
        [HarmonyPatch(typeof(RegionDataSO),"getTierSets")]
        [HarmonyPrefix]
       static bool getTierSetsPatch(RegionDataSO __instance,ref List<ListStruct<RoleSetsGraph>> ___tier_up_sets)
        {
            __instance.add_modded_sets(ref ___tier_up_sets);
            return true;
        }
        [HarmonyPatch(typeof(RegionDataSO),"getSetOfTier")]
        [HarmonyPrefix]
       static bool getSetOfTierPatch(RegionDataSO __instance,ref List<ListStruct<RoleSetsGraph>> ___tier_up_sets)
        {
            __instance.add_modded_sets(ref ___tier_up_sets);
            return true;
        }
        
    }
    [HarmonyPatch]
    internal class OtherPatches
    {
        
        [HarmonyPatch(typeof(RoleSetInfoStruct),"orderRoles")]
        [HarmonyPrefix]
        static bool orderRolesPatch(ref RoleSetInfoStruct __instance)
        {
            if (!RolesSetsHelper.secrets.Keys.Contains(__instance.set_name)){return true;}
            List<Roles> set_secrets = RolesSetsHelper.secrets.GetValueOrDefault(__instance.set_name,new List<Roles>());
            __instance.set_roles = __instance.set_roles.OrderBy(delegate(Roles _e)
			{
				if (set_secrets.Contains(_e))
				{
					return 4;
				}
				int result;
				switch (_e.getClassificationFromRoleType())
				{
				case RoleClassifications.INNOCENT:
					result = 0;
					break;
				case RoleClassifications.MEDDLER:
					result = 1;
					break;
				case RoleClassifications.UNDERLING:
					result = 2;
					break;
				case RoleClassifications.TRAITOR:
					result = 3;
					break;
				default:
					result = -1;
					break;
				}
				return result;
			}).ToList<Roles>();
            return false;
        }
        
        
    }
}
public static class RolesSetsHelper{
    public static Dictionary<string,List<Roles>> secrets = new Dictionary<string,List<Roles>>();
    public static void setSetRoles(this RoleSetsGraph _graph, List<Roles> roles)
    {
        roles.ForEach(delegate(Roles _r)
        {
            _graph.AddNode<SetsRoleNode>().setRole(_r);
        });
    }
    public static void setRole(this SetsRoleNode _node, Roles role)
    {
		var rolField = typeof(SetsRoleNode).GetField("role", BindingFlags.Instance | BindingFlags.NonPublic);

        if (rolField is null){
            Debug.LogError("SetsRoleNode.role field not found (via reflection).");} 
        
        rolField.SetValue(_node, role);
    }
    public static void add_modded_sets(this RegionDataSO _regionData, ref  List<ListStruct<RoleSetsGraph>>  tier_up_sets)
    {
        _regionData.register_modded_set(ref tier_up_sets,new List<Roles>{Star.roleValue,Contrarian.roleValue,GuiltyClient.roleValue,gvRolesMod.Instigator.roleValue,Purist.roleValue,Roles.FALL_GUY},"Mistaken Truths");
        _regionData.register_modded_set(ref tier_up_sets,new List<Roles>{TourGuide.roleValue,Analyst.roleValue,Prankster.roleValue,Hypnotist.roleValue,Silent.roleValue},"Ultimate Underlings");
        _regionData.register_modded_set(ref tier_up_sets,new List<Roles>{Cartographer.roleValue,Ranger.roleValue,Roles.WANNABE,Murderer.roleValue,Roles.SMOKER},"Positioning", RoleSetsGraph.SetsType.OFFICE);
        _regionData.register_modded_set(ref tier_up_sets,new List<Roles>{Roles.LIBRARIAN,Roles.RESEARCHER,Roles.TEACHER,Roles.MATHEMATICIAN,Lecturer.roleValue},"Academics", RoleSetsGraph.SetsType.OFFICE);
        _regionData.register_modded_set(ref tier_up_sets,new List<Roles>{Cartographer.roleValue,Roles.SUBMARINE,Roles.SPOTTER,Roles.SQUID,Roles.OCTOPUS},"Curiosity", RoleSetsGraph.SetsType.DOCKS);
        _regionData.register_modded_set(ref tier_up_sets,new List<Roles>{Roles.SURGIN,Roles.SERIAL_KILLER,Roles.SNIPER,Murderer.roleValue,Roles.HITMAN},"Rampage", RoleSetsGraph.SetsType.OFFICE);
        _regionData.register_modded_set(ref tier_up_sets,new List<Roles>{Tamer.roleValue,Roles.SHARK,Roles.ANGLERFISH,Roles.SQUID,Roles.DEEP_ONE},"Beast Taming", RoleSetsGraph.SetsType.DOCKS);
        _regionData.register_modded_set(ref tier_up_sets,new List<Roles>{Roles.DOPPELGANGER,Roles.JINX,Roles.SPECTRE,Mistwalker.roleValue,Roles.SMOKER},"Mist", RoleSetsGraph.SetsType.OFFICE);
        _regionData.register_modded_set(ref tier_up_sets,new List<Roles>{Star.roleValue,Roles.VISIONARY,Roles.JOKER_R,BingoCaller.roleValue,Mistwalker.roleValue},"Sleeper Bets", RoleSetsGraph.SetsType.CASINO);
        _regionData.register_modded_set(ref tier_up_sets,new List<Roles>{Roles.CLAIRVOYANT,Roles.SPOTTER,Roles.GHOST,Roles.SPECTRE,Mistwalker.roleValue},"Cryptic Seas", RoleSetsGraph.SetsType.DOCKS);
        _regionData.register_modded_set(ref tier_up_sets,new List<Roles>{Roles.PRIEST,Roles.RESEARCHER,Roles.CHATTER_BOX,Roles.PREACHER,Summoner.roleValue},"Witch Hunting", RoleSetsGraph.SetsType.OFFICE);
        _regionData.register_modded_set(ref tier_up_sets,new List<Roles>{Angel.roleValue,Raven.roleValue,Spirit.roleValue,Apparition.roleValue,GrimReaper.roleValue},"Bloodbath");
        _regionData.register_modded_set(ref tier_up_sets,new List<Roles>{Roles.GOOD_COP,Roles.EMPATH,Roles.CONMAN,Roles.BAD_COP,Riot.roleValue},"Tipping Scales", RoleSetsGraph.SetsType.OFFICE);
        _regionData.register_modded_set(ref tier_up_sets,new List<Roles>{Roles.DOPPELGANGER,Roles.MYTHOMANIAC,Roles.COPYCAT,Roles.STALKER,Bodyswapper.roleValue},"Identity Theft", RoleSetsGraph.SetsType.OFFICE);
        _regionData.register_modded_set(ref tier_up_sets, new List<Roles>{TourGuide.roleValue,KnowItAll.roleValue,Roles.CONMAN,Blackmailer.roleValue,Silvertongue.roleValue },"False Confirmations");
        _regionData.register_modded_set(ref tier_up_sets, new List<Roles>{Tracker.roleValue,Ranger.roleValue,Forger.roleValue,Roles.SNIPER,PoisonPen.roleValue},"Social Distancing", RoleSetsGraph.SetsType.OFFICE);
		_regionData.register_modded_set(ref tier_up_sets, new List<Roles>{Jeweler.roleValue,Roles.STALKER,Roles.MOBSTER,Conformist.roleValue,Ringleader.roleValue },"Peer Pressure",RoleSetsGraph.SetsType.OFFICE);
		_regionData.register_modded_set(ref tier_up_sets, new List<Roles>{Shuffler.roleValue,Minter.roleValue,Roles.MUTT,Roles.JOKER_R,Stacker.roleValue },"Card Collector", RoleSetsGraph.SetsType.CASINO);
        _regionData.register_modded_set(ref tier_up_sets, new List<Roles>{Architect.roleValue,Roles.CLOCK_MAKER,Locksmith.roleValue,Roles.BELFRY,Roles.FEARMONGER}, "Structural Instability", RoleSetsGraph.SetsType.OFFICE);
    }
    public static RoleSetsGraph get_moded_set(List<Roles> roles, string name, 
    RoleSetsGraph.SetsType type = RoleSetsGraph.SetsType.OFFICE | RoleSetsGraph.SetsType.DOCKS | RoleSetsGraph.SetsType.CASINO,
    string differenciated_lead_name="")
    {
        RoleSetsGraph roleSetsGraph = ScriptableObject.CreateInstance<RoleSetsGraph>();
		roleSetsGraph.setSetRoles(roles);
        var typeField = typeof(RoleSetsGraph).GetField("set_type", BindingFlags.Instance | BindingFlags.NonPublic);

        if (typeField is null){
            Debug.LogError("RoleSetsGraph.set_type field not found (via reflection).");} 
        
        typeField.SetValue(roleSetsGraph, type);
        var prime_suspect_nameField = typeof(RoleSetsGraph).GetField("prime_suspect_name", BindingFlags.Instance | BindingFlags.NonPublic);

        if (prime_suspect_nameField is null){
            Debug.LogError("RoleSetsGraph.prime_suspect_name field not found (via reflection).");} 
        
        prime_suspect_nameField.SetValue(roleSetsGraph, name + " Set");
        var lead_title_suffixField = typeof(RoleSetsGraph).GetField("lead_title_suffix", BindingFlags.Instance | BindingFlags.NonPublic);

        if (lead_title_suffixField is null){
            Debug.LogError("RoleSetsGraph.lead_title_suffix field not found (via reflection).");} 
        
        lead_title_suffixField.SetValue(roleSetsGraph, ((differenciated_lead_name!="")?differenciated_lead_name:name).ToUpper());

		if (roles.Count > 5)
		{
			roleSetsGraph.setSetSecretRoles(roles.GetRange(5, roles.Count - 5));
		}
		return roleSetsGraph;
    }

    public static void register_modded_set(this RegionDataSO _regionData, ref  List<ListStruct<RoleSetsGraph>>  tier_up_sets, List<Roles> roles, string name, 
    RoleSetsGraph.SetsType type = RoleSetsGraph.SetsType.OFFICE | RoleSetsGraph.SetsType.DOCKS | RoleSetsGraph.SetsType.CASINO,
    string differenciated_lead_name="")
    {
		tier_up_sets.Last().list.RemoveAll((RoleSetsGraph _graph) => _graph.getSetName() == name + " Set"&& _graph.getSetRoles().Count<roles.Count);

        if (!tier_up_sets.Last<ListStruct<RoleSetsGraph>>().list.Any(_graph=> _graph.getSetName()==name+" Set" ))
        {
            Regions region = _regionData.region;
            if ((region == Regions.OFFICE && (type & RoleSetsGraph.SetsType.OFFICE) != RoleSetsGraph.SetsType.NONE) || (region == Regions.CASINO && (type & RoleSetsGraph.SetsType.CASINO) != RoleSetsGraph.SetsType.NONE) || (region == Regions.DOCKS && (type & RoleSetsGraph.SetsType.DOCKS) != RoleSetsGraph.SetsType.NONE))
    	    {
		        tier_up_sets.Last<ListStruct<RoleSetsGraph>>().list.Add(get_moded_set(roles,name,type,differenciated_lead_name));
                Debug.Log($"Prime suspect set {name} added to region {region}");
            }
        }
    }
    public static void setSetSecretRoles(this RoleSetsGraph _graph, List<Roles> roles)
    {
        secrets[_graph.getSetName()]=roles;
    }
}
