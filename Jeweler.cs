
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
public class Jeweler : RoleData, IHaveRoleAbility, IHaveAbility
{

    public static ID ID { get; } = new ID("gvRolesMod", "Jeweler");

    public Jeweler(Random _random) : base(_random) { }

    public Jeweler(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Jeweler(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Jeweler(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { 
		try
		{
			this.target = int.Parse(_save.unique_data);
		}
		catch (Exception arg)
		{
			Debug.LogError(string.Format("Loading failed! {0}. Error: {1}", this.role, arg));
			this.target = -1;
		} }

    public static Roles roleValue;
    public override Roles role => roleValue;



	// Token: 0x17000ECB RID: 3787
	// (get) Token: 0x06003EAF RID: 16047 RVA: 0x0003E912 File Offset: 0x0003CB12
	public override string english_name
	{
		get
		{
			return "Jeweler";
		}
	}

	// Token: 0x06003EB0 RID: 16048 RVA: 0x00016890 File Offset: 0x00014A90
	protected override bool getEnglishNamePrefixOption()
	{
		return false;
	}

	// Token: 0x17000ECC RID: 3788
	// (get) Token: 0x06003EB1 RID: 16049 RVA: 0x000C62B0 File Offset: 0x000C44B0
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				Keywords.ABILITY.toStringCap(),
				": Pick a ",
				Keywords.ROLE.toString(),
				". I ",
				Keywords.ANNOUNCE.toString(),
				" if they are ",
				TextHelper.pretending,
				"."
			});
		}
	}

	// Token: 0x17000ECD RID: 3789
	// (get) Token: 0x06003EB2 RID: 16050 RVA: 0x0003E919 File Offset: 0x0003CB19
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, TextHelper.whenIAmLyingOrTaintIAnnounceOppositeOfTrue)
			};
		}
	}

	// Token: 0x17000ECE RID: 3790
	// (get) Token: 0x06003EB3 RID: 16051 RVA: 0x0003E931 File Offset: 0x0003CB31
	public override string credits
	{
		get
		{
			return "KittyFireSt0rm";
		}
	}

	// Token: 0x17000ECF RID: 3791
	// (get) Token: 0x06003EB4 RID: 16052 RVA: 0x00020A8B File Offset: 0x0001EC8B
	bool IHaveAbility.abilityExhausted
	{
		get
		{
			return this.ability_exhausted;
		}
	}

	// Token: 0x17000ED0 RID: 3792
	// (get) Token: 0x06003EB5 RID: 16053 RVA: 0x0001691C File Offset: 0x00014B1C
	int IHaveAbility.numberTargets
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x17000ED1 RID: 3793
	// (get) Token: 0x06003EB6 RID: 16054 RVA: 0x0001691C File Offset: 0x00014B1C
	bool IHaveRoleAbility.allowSelfTarget
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003EB7 RID: 16055 RVA: 0x0001691C File Offset: 0x00014B1C
	bool IHaveRoleAbility.validateTarget(RoleData _roll_candidate)
	{
		return true;
	}

	// Token: 0x06003EB8 RID: 16056 RVA: 0x00020DC3 File Offset: 0x0001EFC3
	string IHaveAbility.getAbilityPrompt()
	{
		return TextHelper.ab_selectRolesLocalised(1);
	}

	// Token: 0x06003EB9 RID: 16057 RVA: 0x0003E938 File Offset: 0x0003CB38
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onAbilityUsedAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, int _ability_user_address, List<int> _target_addresses)
	{
		if (_ability_user_address != base.address)
		{
			return _board;
		}
		this.target = _target_addresses[0];
		return base.onAbilityUsedAction(_board, _payload, _ability_user_address, _target_addresses);
	}

	// Token: 0x17000ED2 RID: 3794
	// (get) Token: 0x06003EBA RID: 16058 RVA: 0x0003E95E File Offset: 0x0003CB5E
	public override bool has_hover_focus
	{
		get
		{
			return this.ability_exhausted && this.target != -1;
		}
	}

	// Token: 0x06003EBB RID: 16059 RVA: 0x0003E976 File Offset: 0x0003CB76
	public override bool checkHoverFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && _occupent.maybe_a.value.getAddress() == this.target;
	}

	// Token: 0x17000ED3 RID: 3795
	// (get) Token: 0x06003EBC RID: 16060 RVA: 0x00020A8B File Offset: 0x0001EC8B
	public override bool hasInfo
	{
		get
		{
			return this.ability_exhausted;
		}
	}

	// Token: 0x06003EBD RID: 16061 RVA: 0x000C6310 File Offset: 0x000C4510
	public override string generateInfoString(CaseSnapshot _snap)
	{
		if (this.target == -1)
		{
			Debug.LogError(string.Format("Trying to get info string before target is selected!!! {0}.", this.role));
			return "";
		}
		RoleData roleData = _snap.address_occupents[this.target];
		bool flag = roleData.getIsDisguised();
		if (base.has_bad_info)
		{
			flag = !flag;
		}
		if (flag)
		{
			return string.Format("#{0} isn't a real {1}.", this.target, roleData.getVisualRole().role.toString());
		}
		return string.Format("#{0}'s shine is genuine.", this.target);
	}

	// Token: 0x06003EBE RID: 16062 RVA: 0x0003E99A File Offset: 0x0003CB9A
	public override string getUniqueSaveData()
	{
		return this.target.ToString();
	}

	// Token: 0x04001FD0 RID: 8144
	private int target = -1;

}
public class JewelerFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Jeweler(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Jeweler(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Jeweler(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Jeweler(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
