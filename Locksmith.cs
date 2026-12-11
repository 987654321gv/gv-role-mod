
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
public class Locksmith : RoleData, IHaveSpecialSpecificAbility, IHaveSpecialAbility, IHaveAbility
{

    public static ID ID { get; } = new ID("gvRolesMod", "Locksmith");

    public Locksmith(Random _random) : base(_random) { }

    public Locksmith(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Locksmith(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Locksmith(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { 
		if (_save.unique_data != "")
		{
			try
			{
				this.suspect_picked = ((Roles)int.Parse(_save.unique_data)).maybe<Roles>();
			}
			catch (Exception arg)
			{
				Debug.LogError(string.Format("Could not parse the save data ({0} | '{1}')!\nError: {2}", this.role, _save.unique_data, arg));
				this.suspect_picked = new Maybe<Roles>();
			}
		} }

    public static Roles roleValue;
    public override Roles role => roleValue;

    
	public override string english_name
	{
		get
		{
			return "Locksmith";
		}
	}

	// Token: 0x17000E26 RID: 3622
	// (get) Token: 0x06003CB6 RID: 15542 RVA: 0x000C259C File Offset: 0x000C079C
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				Keywords.ABILITY.toStringCap(),
				": Pick a ",
				Keywords.ROLE.toString(),
				" from the ",
				Keywords.SUSPECT_LIST.toString(),
				". if they are ",
				Keywords.IN_PLAY.toString(),
				" they can no longer be ",
				TextHelper.investigated,
				".\nStarts ",
				TextHelper.investigated,
				"."
			});
		}
	}

	// Token: 0x17000E27 RID: 3623
	// (get) Token: 0x06003CB7 RID: 15543 RVA: 0x000C2624 File Offset: 0x000C0824
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, string.Concat(new string[]
				{
					TextHelper.whenIAmLyingOrTainted,
					", I will never prevent you from ",
					TextHelper.investigating,
					" anyone."
				}))
			};
		}
	}

	// Token: 0x17000E28 RID: 3624
	// (get) Token: 0x06003CB8 RID: 15544 RVA: 0x0003D6C3 File Offset: 0x0003B8C3
	public override bool hasInfo
	{
		get
		{
			return this.ability_exhausted && this.suspect_picked.is_some;
		}
	}

	// Token: 0x17000E29 RID: 3625
	// (get) Token: 0x06003CB9 RID: 15545 RVA: 0x0001691C File Offset: 0x00014B1C
	public SpecialAbilityType ability_type
	{
		get
		{
			return SpecialAbilityType.SUSPECT;
		}
	}

	// Token: 0x17000E2A RID: 3626
	// (get) Token: 0x06003CBA RID: 15546 RVA: 0x00020A8B File Offset: 0x0001EC8B
	public bool abilityExhausted
	{
		get
		{
			return this.ability_exhausted;
		}
	}

	// Token: 0x17000E2B RID: 3627
	// (get) Token: 0x06003CBB RID: 15547 RVA: 0x0001691C File Offset: 0x00014B1C
	public int numberTargets
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x06003CBC RID: 15548 RVA: 0x00021586 File Offset: 0x0001F786
	public string getAbilityPrompt()
	{
		return TextHelper.ab_selectASuspectLocalised;
	}

	// Token: 0x06003CBD RID: 15549 RVA: 0x0003D6DA File Offset: 0x0003B8DA
	public bool validateSelectedSpecialData(AbilityData _data)
	{
		return _data is SuspectAbilityData;
	}

	// Token: 0x06003CBE RID: 15550 RVA: 0x000C2670 File Offset: 0x000C0870
	public void onSpecialAbility(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, int _user_address, List<AbilityData> _data)
	{
		if (_user_address != base.address || (base.is_true_self && this.disguise.is_some))
		{
			return;
		}
		if (_data.Count != 0)
		{
			SuspectAbilityData suspectAbilityData = _data[0] as SuspectAbilityData;
			if (suspectAbilityData != null)
			{
				this.ability_result = suspectAbilityData.role.maybe<Roles>();
				this.suspect_picked = this.ability_result;
				return;
			}
		}
		Debug.LogError(string.Format("{0} special ability data list is empty or not of correct type!", this.role));
	}

	// Token: 0x06003CBF RID: 15551 RVA: 0x000C26F0 File Offset: 0x000C08F0
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onAbilityUsedAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, int _ability_user_address, List<int> _target_addresses)
	{
		if (_ability_user_address != base.address || !this.ability_result.is_some || base.has_bad_info)
		{
			return _board;
		}
		List<RoleData> list = (from _r in _board.getRolesInPlay().Values
		where _r.role == this.ability_result.value
		select _r).ToList<RoleData>();
		if (list.Count > 0)
		{
			list.First<RoleData>().setCanBeInvestigated(string.Format("#R_{0}", this.role), false, false);
		}
		this.ability_result = new Maybe<Roles>();
		return base.onAbilityUsedAction(_board, _payload, _ability_user_address, _target_addresses);
	}

	// Token: 0x06003CC0 RID: 15552 RVA: 0x0003D6E5 File Offset: 0x0003B8E5
	public override string generateInfoString(CaseSnapshot _snap)
	{
		return "I installed a new lock for the " + this.suspect_picked.value.toString();
	}

	// Token: 0x06003CC1 RID: 15553 RVA: 0x000C2780 File Offset: 0x000C0980
	public override string getUniqueSaveData()
	{
		if (!this.suspect_picked.is_some)
		{
			return "";
		}
		return ((int)this.suspect_picked.value).ToString();
	}

	// Token: 0x06003CC2 RID: 15554 RVA: 0x000277C8 File Offset: 0x000259C8
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, List<RoleData> _suspects)
	{
		base.setInvestigatedOuter(false);
		return _board;
	}

	// Token: 0x17000E2C RID: 3628
	// (get) Token: 0x06003CC3 RID: 15555 RVA: 0x0002181F File Offset: 0x0001FA1F
	public override string credits
	{
		get
		{
			return "Rsvdark";
		}
	}

	// Token: 0x06003CC4 RID: 15556 RVA: 0x00029317 File Offset: 0x00027517
	public override RoleGenerationConstraints getGenerationConstraints()
	{
		return new RoleGenerationConstraints(new RoleGenerationMarkers[]
		{
			RoleGenerationMarkers.INVESTIGATION_BLOCKER
		});
	}

	// Token: 0x17000E2D RID: 3629
	// (get) Token: 0x06003CC5 RID: 15557 RVA: 0x0003D701 File Offset: 0x0003B901
	public override bool has_end_info_hover_focus
	{
		get
		{
			return this.suspect_picked.is_some;
		}
	}

	// Token: 0x06003CC6 RID: 15558 RVA: 0x0003D70E File Offset: 0x0003B90E
	public override bool checkEndInfoHoverFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && _occupent.maybe_a.value.role == this.suspect_picked.value;
	}

	// Token: 0x04001F4B RID: 8011
	private Maybe<Roles> ability_result = new Maybe<Roles>();

	// Token: 0x04001F4C RID: 8012
	private Maybe<Roles> suspect_picked = new Maybe<Roles>();

}
public class LocksmithFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Locksmith(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Locksmith(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Locksmith(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Locksmith(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
