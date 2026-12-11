
using System;
using System.Collections.Generic;
using DMF_Lib;
using GRGLib.Maybe;
using Save;
using UnityEngine;
using Random = System.Random;
using GRGLib.Serializable;
using System.Linq;
using GRGLib.Extensions.Random;

// Token: 0x0200082A RID: 2090
public class Mistwalker : RoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "Mistwalker");

    public Mistwalker(Random _random) : base(_random) { }

    public Mistwalker(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Mistwalker(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Mistwalker(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) {  }

    public static Roles roleValue;
    public override Roles role => roleValue;

    public override string english_name
	{
		get
		{
			return "Mistwalker";
		}
	}

	// Token: 0x17000EAE RID: 3758
	// (get) Token: 0x06003E63 RID: 15971 RVA: 0x000C59C8 File Offset: 0x000C3BC8
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"I add many additional ",
				RoleClassifications.MEDDLER.toString(),
				" and ",
				TextHelper.underlingRoles,
				" to your ",
				Keywords.SUSPECT_LIST.toString(),
				" when I am ",
				Keywords.SUSPECTED.toString(),
				", even if I am ",
				Keywords.NOT_IN_PLAY.toString(),
				". ",
				TextHelper.iLieAndPretendNotInPlay,
				"."
			});
		}
	}

	// Token: 0x17000EAF RID: 3759
	// (get) Token: 0x06003E64 RID: 15972 RVA: 0x0003E598 File Offset: 0x0003C798
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, TextHelper.whenIAmTaintedMyBehaviourRemains)
			};
		}
	}

	// Token: 0x06003E65 RID: 15973 RVA: 0x0002288F File Offset: 0x00020A8F
	protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref)
	{
		return CaseHelper.getGoodDisguise(DisguiseTarget.NOT_IN_PLAY);
	}

	// Token: 0x17000EB0 RID: 3760
	// (get) Token: 0x06003E66 RID: 15974 RVA: 0x00016890 File Offset: 0x00014A90
	public override bool hasInfo
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003E67 RID: 15975 RVA: 0x0003E5B0 File Offset: 0x0003C7B0
	public override string getTruthString()
	{
		return base.getTruthString() ?? "";
	}

	// Token: 0x17000EB1 RID: 3761
	// (get) Token: 0x06003E68 RID: 15976 RVA: 0x00016890 File Offset: 0x00014A90
	public override bool has_truth_hover_focus
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003E69 RID: 15977 RVA: 0x00016890 File Offset: 0x00014A90
	public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return false;
	}

	// Token: 0x06003E6A RID: 15978 RVA: 0x00016E3B File Offset: 0x0001503B
	public override string getUniqueSaveData()
	{
		return "";
	}

	// Token: 0x06003E6B RID: 15979 RVA: 0x0002723B File Offset: 0x0002543B
	public override string generateInfoString(CaseSnapshot _snap)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003E6C RID: 15980 RVA: 0x0003E5C1 File Offset: 0x0003C7C1
	public override RoleGenerationConstraints getGenerationConstraints()
	{
		return new RoleGenerationConstraints(new List<AdvancedGenerationConstraint>
		{
			new SuspectRequireRoleGC(RoleClassifications.MEDDLER, 4, false, true),
			new SuspectRequireRoleGC(RoleClassifications.UNDERLING, 6, false, true)
		});
	}

	// Token: 0x17000EB2 RID: 3762
	// (get) Token: 0x06003E6D RID: 15981 RVA: 0x00029AA0 File Offset: 0x00027CA0
	public override string credits
	{
		get
		{
			return "Wingidon";
		}
	}
}
public class MistwalkerFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Mistwalker(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Mistwalker(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Mistwalker(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Mistwalker(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
