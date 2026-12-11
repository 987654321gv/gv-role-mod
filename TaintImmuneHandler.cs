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


class TaintImmunePatches
{
    [HarmonyPatch]
    internal class RoleDataPatch
    {
    
        [HarmonyPatch(typeof(RoleData),"forceTruth")]
        [HarmonyPrefix]
       static bool forceTruthPatch(RoleData __instance)
        {
            Debug.Log("okok");
            __instance.SetTaintImmune(true);
            return true;
        }
        
    [HarmonyPatch(typeof(RoleData),"tainted",MethodType.Getter)]
       [HarmonyPrefix]
       static bool getTaintedPatch(ref bool __result,RoleData __instance)
        {
            if (__instance.GetTaintImmune())
            {__result=false;
            return false;}
            return true;
        }
        [HarmonyPatch(typeof(RoleData),"tainted",MethodType.Setter)]
        [HarmonyPrefix]
       static bool setTaintedPatch(bool value,RoleData __instance)
        {
            if (__instance.GetTaintImmune() && value)
            {return false;}
            return true;
        }
    }
}
public static class TaintImmuneHelper{
    const string flag_key = "Taint Immune";
    public static void SetTaintImmune(this RoleData _role, bool _new)
    {
		_role.setSpecialFlagState(flag_key, new SpecialFlagData(new List<string>(), new List<int>
		{
			_new ? 1 : 0
		}));
    }
    public static bool GetTaintImmune(this RoleData _role)
    {
		Maybe<SpecialFlagData> flag_data=_role.getSpecialFlagState(flag_key);
		if (!flag_data.is_some)
		{
            return false;
		}
        Maybe<int> first_int = flag_data.value.int_fields.firstIfSome((int _x) => true);

        if (!first_int.is_some)
        {
            return false;
        }
        return first_int.value==1;
    }}