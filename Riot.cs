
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
public class Riot : RoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "Riot");

    public Riot(Random _random) : base(_random) { }

    public Riot(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Riot(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Riot(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) {  }

    public static Roles roleValue;
    public override Roles role => roleValue;

    public override string english_name
	{
		get
		{
			return "Riot";
		}
	}

	// Token: 0x17000F0C RID: 3852
	// (get) Token: 0x06003F5B RID: 16219 RVA: 0x000C79A0 File Offset: 0x000C5BA0
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"At the start of the ",
				Keywords.CASE.toString(),
				", I turn all ",
				TextHelper.innocentRoles,
				" ",
				Alignments.EVIL.toString(),
				" and all ",
				TextHelper.underlingRoles,
				" ",
				Alignments.GOOD.toString(),
				". ",
				TextHelper.innocentRoles,
				", when ",
				TextHelper.arrested,
				", ",
				Keywords.REVEAL.toString(),
				" as ",
				Riot.roleValue.toString(),
				". ",
				TextHelper.ipretendNotInPlayInnocent,
				"."
			});
		}
	}

	// Token: 0x06003F5C RID: 16220 RVA: 0x00016890 File Offset: 0x00014A90
	protected override bool isLiar()
	{
		return false;
	}

	// Token: 0x17000F0D RID: 3853
	// (get) Token: 0x06003F5D RID: 16221 RVA: 0x000C7A78 File Offset: 0x000C5C78
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, "My ability works while " + TextHelper.deadOrArrested + "."),
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, TextHelper.whenIAmTaintedMyBehaviourRemains + ".")
			};
		}
	}

	// Token: 0x17000F0E RID: 3854
	// (get) Token: 0x06003F5E RID: 16222 RVA: 0x00029AA0 File Offset: 0x00027CA0
	public override string credits
	{
		get
		{
			return "Wingidon";
		}
	}

	// Token: 0x06003F5F RID: 16223 RVA: 0x00020B0C File Offset: 0x0001ED0C
	protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref)
	{
		return CaseHelper.getInnocentDisguise(DisguiseTarget.NOT_IN_PLAY);
	}

	// Token: 0x06003F60 RID: 16224 RVA: 0x000C7AC8 File Offset: 0x000C5CC8
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, List<RoleData> _suspects)
	{
		if (!base.is_true_self)
		{
			return _board;
		}
		foreach (RoleData roleData in _board.getRolesInPlay().Values)
		{
			if (roleData.getTrueClassification() == RoleClassifications.INNOCENT)
			{
				roleData.setAlignment(Alignments.EVIL);
			}
			if (roleData.getTrueClassification() == RoleClassifications.UNDERLING)
			{
				roleData.setAlignment(Alignments.GOOD);
			}
		}
		return base.onRoundStartAction(_board, _payload, _suspects);
	}

	// Token: 0x06003F61 RID: 16225 RVA: 0x000C7B4C File Offset: 0x000C5D4C
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onArrestAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, int _arrested_address)
	{
		if (!base.is_true_self)
		{
			return base.onArrestAction(_board, _payload, _arrested_address);
		}
		RoleData roleData = _board.getRolesInPlay()[_arrested_address];
		if (roleData.getVisualClassification() == RoleClassifications.INNOCENT)
		{
			roleData.setOverrideRevealRole(Riot.roleValue);
		}
		return base.onArrestAction(_board, _payload, _arrested_address);
	}

	// Token: 0x17000F0F RID: 3855
	// (get) Token: 0x06003F62 RID: 16226 RVA: 0x00016890 File Offset: 0x00014A90
	public override bool hasInfo
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003F63 RID: 16227 RVA: 0x0002723B File Offset: 0x0002543B
	public override string generateInfoString(CaseSnapshot _snap)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003F64 RID: 16228 RVA: 0x00016E3B File Offset: 0x0001503B
	public override string getUniqueSaveData()
	{
		return "";
	}

	// Token: 0x06003F65 RID: 16229 RVA: 0x000C7B94 File Offset: 0x000C5D94
	public override string getTruthString()
	{
		return string.Concat(new string[]
		{
			"I made all ",
			TextHelper.innocents,
			" ",
			Alignments.EVIL.toString(),
			" and all ",
			TextHelper.underlings,
			" ",
			Alignments.GOOD.toString(),
			".\n",
			base.getTruthString()
		});
	}
}
public class RiotFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Riot(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Riot(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Riot(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Riot(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
