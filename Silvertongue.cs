using DMF_Lib;
using GRGLib.Extensions.Random;
using GRGLib.Maybe;
using GRGLib.Serializable;
using Leads;
using Save;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using Random = System.Random;

namespace WingPlugin;

public class Silvertongue : RoleData
{
    public static ID ID { get; } = new ID("gvRolesMod", "Silvertongue");

    public Silvertongue(Random _random) : base(_random) { }

    public Silvertongue(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Silvertongue(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

    public Silvertongue(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save)
    {
    }


    public static Roles roleValue;
    public override Roles role => roleValue;

    public override string english_name => "Silvertongue";

    public override string english_description => $"I {Keywords.PRETEND.toString()} to be a {Keywords.SELF_CONFIRM.toString()} {Keywords.ROLE.toString()}.";

    public override string credits => "Wingidon";

    public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
    {
        get
        {
            return new List<ValueTuple<DescriptionType, string>>
            {
                new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, string.Concat(new string[]
                {
                    $"When I am {TextHelper.tainted} I will {Keywords.LIE.toString()} but my behaviour will otherwise not change."
                })),

                new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, "Unlike most other " + TextHelper.underlingRoles + ", I do not " + Keywords.LIE.toString())
            };
        }
    }

    // public override List<KeywordInfo> keywords_used { get; } = new List<KeywordInfo>();
    protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref)
    {
        DisguiseTarget target = DisguiseTarget.CUSTOM_SUSPECTED;

        List<RoleClassifications> list = new List<RoleClassifications>();
        list.Add(RoleClassifications.INNOCENT);
        list.Add(RoleClassifications.MEDDLER);

        return new DisguiseCharacteristics(target, list, (RoleData _r) => _r.generation_constraint.isOfMarker(RoleGenerationMarkers.SELF_CONFIRM), new List<Roles>(), true);
    }
    public override bool has_truth_hover_focus
    {
        get
        {
            return false;
        }
    }
    // Token: 0x06001920 RID: 6432 RVA: 0x000597F1 File Offset: 0x000579F1
    public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
    {
        return false;
    }

    public override bool hasInfo => false;

    public override string generateInfoString(CaseSnapshot _snap)
    {
        return "";
    }

    public override string getUniqueSaveData()
    {
        return "";
    }


    protected override Alignments getStartingAlignment()
    {
        return Alignments.EVIL;
    }

    protected override bool isLiar()
    {
        return false;
    }

    protected override RoleClassifications getStartingClassification()
    {
        return RoleClassifications.UNDERLING;
    }

    // Has the same generation constraints as the Priest role.
    public override RoleGenerationConstraints getGenerationConstraints()
    {
        return new RoleGenerationConstraints(RoleGenerationMarkers.SELF_CONFIRM, new List<AdvancedGenerationConstraint>
        {
            new SuspectRequireRoleGC(RoleGenerationMarkers.SELF_CONFIRM, 2, true)
        });
    }
}

public class SilvertongueFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Silvertongue(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Silvertongue(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }

    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Silvertongue(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Silvertongue(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
