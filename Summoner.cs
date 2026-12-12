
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
public class Summoner : RoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "Summoner");

    public Summoner(Random _random) : base(_random) { }

    public Summoner(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Summoner(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Summoner(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { 
		try
		{
			string[] array = _save.unique_data.Split(',', StringSplitOptions.None);
			if (array[0] == "f")
			{
				this.estimated_transformation = new Maybe<ValueTuple<int, Roles>>();
			}
			else
			{
				this.estimated_transformation = new ValueTuple<int, Roles>(int.Parse(array[0]), (Roles)int.Parse(array[1])).maybe<ValueTuple<int, Roles>>();
			}
		}
		catch (Exception arg)
		{
			Debug.LogError(string.Format("Failed to load {0}!\nSave: {1}\nError: {2}", this.role, _save.unique_data, arg));
			this.estimated_transformation = new Maybe<ValueTuple<int, Roles>>();
		} }

    public static Roles roleValue;
    public override Roles role => roleValue;

    
// Token: 0x06003EDC RID: 16092 RVA: 0x0002288F File Offset: 0x00020A8F
	protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref)
	{
		return CaseHelper.getGoodDisguise(DisguiseTarget.NOT_IN_PLAY);
	}

	// Token: 0x06003EDD RID: 16093 RVA: 0x0002723B File Offset: 0x0002543B
	public override string generateInfoString(CaseSnapshot _snap)
	{
		throw new NotImplementedException();
	}



	// Token: 0x17000EDC RID: 3804
	// (get) Token: 0x06003EDF RID: 16095 RVA: 0x0003EA9D File Offset: 0x0003CC9D
	public override string english_name
	{
		get
		{
			return "Summoner";
		}
	}

	// Token: 0x17000EDD RID: 3805
	// (get) Token: 0x06003EE0 RID: 16096 RVA: 0x000C6624 File Offset: 0x000C4824
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"I ",
				Keywords.TRANSFORM.toString(),
				" an ",
				TextHelper.innocentRole,
				" into a ",
				Keywords.NOT_IN_PLAY.toString(),
				" ",
				TextHelper.traitorRole,
				" and make them ",
				Alignments.GOOD.toString(),
				".\n",
				TextHelper.iLieAndPretendNotInPlay,
				"."
			});
		}
	}

	// Token: 0x17000EDE RID: 3806
	// (get) Token: 0x06003EE1 RID: 16097 RVA: 0x000C66B4 File Offset: 0x000C48B4
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, string.Concat(new string[]
				{
					"I ",
					Keywords.TRANSFORM.toString(),
					" a ",
					Keywords.ROLE.toString(),
					" even if I am ",
					TextHelper.tainted,
					"."
				}))
			};
		}
	}

	// Token: 0x17000EDF RID: 3807
	// (get) Token: 0x06003EE2 RID: 16098 RVA: 0x0003EAA4 File Offset: 0x0003CCA4
	public override string credits
	{
		get
		{
			return "1zaiah";
		}
	}

	// Token: 0x06003EE3 RID: 16099 RVA: 0x000C671C File Offset: 0x000C491C
	public override RoleGenerationConstraints getGenerationConstraints()
	{
		return new RoleGenerationConstraints(new List<AdvancedGenerationConstraint>
		{
			new SuspectRequireRoleGC(RoleClassifications.TRAITOR, 3, false, true),
			new TransformToClassPositionedWithBlacklist(this.role, RoleClassifications.INNOCENT, RoleClassifications.TRAITOR, GCPositionPatches.ALL_POSITIONS,new List<Roles>()),
			new AvoidSuspectRoleGC(new Roles[]
			{
				Roles.BARKEEP,
				Silent.roleValue,
				Hypnotist.roleValue,
				Roles.DIRECTOR,
				Roles.FEARMONGER,
				Roles.DEVIL
			})
		});
	}

	// Token: 0x17000EE0 RID: 3808
	// (get) Token: 0x06003EE4 RID: 16100 RVA: 0x00016890 File Offset: 0x00014A90
	public override bool hasInfo
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000EE1 RID: 3809
	// (get) Token: 0x06003EE5 RID: 16101 RVA: 0x00016890 File Offset: 0x00014A90
	public override bool has_hover_focus
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003EE6 RID: 16102 RVA: 0x000C6778 File Offset: 0x000C4978
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, List<RoleData> _suspects)
	{
		if (!base.is_true_self)
		{
			return _board;
		}
		List<RoleData> list = (from _r in _board.getRolesInPlay().Values
		where _r.getTrueClassification() == RoleClassifications.TRAITOR && _r.getAddress() != base.address
		select _r).ToList<RoleData>();
		if (list.Count == 0)
		{
			return _board;
		}
		RoleData randomElementFromList = list.getRandomElementFromList(this.random);
		this.estimated_transformation = new ValueTuple<int, Roles>(randomElementFromList.getAddress(), randomElementFromList.role).maybe<ValueTuple<int, Roles>>();
		randomElementFromList.setAlignment(Alignments.GOOD);
		return base.onRoundStartAction(_board, _payload, _suspects);
	}

	// Token: 0x06003EE7 RID: 16103 RVA: 0x000C67F4 File Offset: 0x000C49F4
	public override string getTruthString()
	{
		if (!this.estimated_transformation.is_some)
		{
			return base.getTruthString();
		}
		return TextHelper.transformedLocalised(this.estimated_transformation.value.Item1, this.estimated_transformation.value.Item2) + "\n" + base.getTruthString();
	}

	// Token: 0x17000EE2 RID: 3810
	// (get) Token: 0x06003EE8 RID: 16104 RVA: 0x0003EAAB File Offset: 0x0003CCAB
	public override bool has_truth_hover_focus
	{
		get
		{
			return this.estimated_transformation.is_some;
		}
	}

	// Token: 0x06003EE9 RID: 16105 RVA: 0x0003EAB8 File Offset: 0x0003CCB8
	public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && _occupent.maybe_a.value.getAddress() == this.estimated_transformation.value.Item1;
	}

	// Token: 0x06003EEA RID: 16106 RVA: 0x000C684C File Offset: 0x000C4A4C
	public override string getUniqueSaveData()
	{
		return string.Format("{0}", this.estimated_transformation.is_some ? string.Format("{0},{1}", this.estimated_transformation.value.Item1, (int)this.estimated_transformation.value.Item2) : "f");
	}

	// Token: 0x17000EE3 RID: 3811
	// (get) Token: 0x06003EEB RID: 16107 RVA: 0x0003DD1C File Offset: 0x0003BF1C
	private string loc_no_info_key
	{
		get
		{
			return string.Format("{0} [info_no]", this.role);
		}
	}

	// Token: 0x04001FD6 RID: 8150
	private Maybe<ValueTuple<int, Roles>> estimated_transformation = new Maybe<ValueTuple<int, Roles>>();
}
public class SummonerFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Summoner(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Summoner(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Summoner(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Summoner(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
