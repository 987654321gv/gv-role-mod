using System;
using System.Collections.Generic;
using DMF_Lib;
using GRGLib.Maybe;
using GRGLib.Serializable;
using Save;
using UnityEngine;

// Token: 0x020000ED RID: 237
public class Shuffler : ModdedCasinoRoleData, IHaveAbility, IHaveRoleAbility
{
	// Token: 0x17000171 RID: 369
	// (get) Token: 0x060005DB RID: 1499 RVA: 0x00003F40 File Offset: 0x00002140
	public static ID ID { get; } = new ID("gvRolesMod", "Shuffler");

	// Token: 0x060005DC RID: 1500 RVA: 0x00003F47 File Offset: 0x00002147
	public Shuffler(global::System.Random _random)
		: base(_random)
	{
	}

	// Token: 0x060005DD RID: 1501 RVA: 0x00003F50 File Offset: 0x00002150
	public Shuffler(global::System.Random _random, RoleData _true_self)
		: base(_random, _true_self)
	{
	}

	// Token: 0x060005DE RID: 1502 RVA: 0x00003F5A File Offset: 0x0000215A
	public Shuffler(int _address, Vector2Int _board_position, global::System.Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
		: base(_address, _board_position, _random, _true_self, _special_flags)
	{
	}

	// Token: 0x060005DF RID: 1503 RVA: 0x00012B5C File Offset: 0x00010D5C
	public Shuffler(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, global::System.Random _random, Func<RoleDataSave, RoleData> _from_save)
		: base(_save, _info, _disguise, _random, _from_save)
	{
		if (_save.unique_data != "")
		{
			try
			{
				this.numberdiscarded = int.Parse(_save.unique_data);
			}
			catch (Exception ex)
			{
				Debug.LogError(string.Format("Could not parse the save data ({0} | '{1}')!\nError: {2}", this.role, _save.unique_data, ex));
				this.numberdiscarded = 0;
			}
		}
	}

	// Token: 0x17000172 RID: 370
	// (get) Token: 0x060005E0 RID: 1504 RVA: 0x00003F69 File Offset: 0x00002169
	public override Roles role
	{
		get
		{
			return Shuffler.roleValue;
		}
	}

	// Token: 0x17000173 RID: 371
	// (get) Token: 0x060005E1 RID: 1505 RVA: 0x00003F70 File Offset: 0x00002170
	public override string english_name
	{
		get
		{
			return "Shuffler";
		}
	}

	// Token: 0x17000174 RID: 372
	// (get) Token: 0x060005E2 RID: 1506 RVA: 0x00012BD8 File Offset: 0x00010DD8
	public override string english_description
	{
		get
		{
			return string.Concat(new string[] { string.Format("{0}: I discard both {1}. If any of the 2 {2} discarded are a {3}, I restore my {4}.", new object[]
			{
				TextHelper.ability_with_cost_marker,
				TextHelper.cards,
				TextHelper.cards,
				Keywords.FACE_CARD.toString(),
				Keywords.ABILITY.toString()
			}) });
		}
	}

	// Token: 0x17000175 RID: 373
	// (get) Token: 0x060005E3 RID: 1507 RVA: 0x00012C38 File Offset: 0x00010E38
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, string.Concat(new string[]
				{
					TextHelper.whenIAmLyingOrTainted,
					", I only restore my ",
					Keywords.ABILITY.toString(),
					" when a ",
					Keywords.FACE_CARD.toString(),
					" is not discarded."
				}))
			};
		}
	}

	// Token: 0x17000176 RID: 374
	// (get) Token: 0x060005E4 RID: 1508 RVA: 0x00003F77 File Offset: 0x00002177
	public override bool hasInfo
	{
		get
		{
			return this.numberdiscarded > 0;
		}
	}

	// Token: 0x17000177 RID: 375
	// (get) Token: 0x060005E5 RID: 1509 RVA: 0x00003F82 File Offset: 0x00002182
	public bool abilityExhausted
	{
		get
		{
			return this.ability_exhausted;
		}
	}

	// Token: 0x17000178 RID: 376
	// (get) Token: 0x060005E6 RID: 1510 RVA: 0x00002FE1 File Offset: 0x000011E1
	public int numberTargets
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x060005E7 RID: 1511 RVA: 0x00003F8A File Offset: 0x0000218A
	public string getAbilityPrompt()
	{
		return TextHelper.ab_reselectToConfirmLocalised;
	}

	// Token: 0x060005E8 RID: 1512 RVA: 0x00012CA0 File Offset: 0x00010EA0
	public override string generateInfoString(CaseSnapshot _snap)
	{
		if (this.numberdiscarded < 2)
		{
			Debug.LogError(string.Format("{0} | Trying to grab cards that don't exist (less than 2 cards)!", this.role));
			return "";
		}
		Dictionary<int, RoleData> address_occupents = _snap.address_occupents;
		return base.checkTranslationWithData(new Func<string, string>(this.CasinoInfoString), this.numberdiscarded);
	}

	// Token: 0x060005E9 RID: 1513 RVA: 0x00003F91 File Offset: 0x00002191
	public override string getUniqueSaveData()
	{
		return string.Format("{0}", this.numberdiscarded);
	}

	// Token: 0x060005EB RID: 1515 RVA: 0x00003FBE File Offset: 0x000021BE
	private string CasinoInfoString(string _data)
	{
		return "I have discarded a total of " + _data + " cards." + ((!this.ability_exhausted) ? " You may use my services again." : "");
	}

	// Token: 0x17000179 RID: 377
	// (get) Token: 0x060005EC RID: 1516 RVA: 0x00002FE1 File Offset: 0x000011E1
	public bool allowSelfTarget
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060005ED RID: 1517 RVA: 0x00003FE4 File Offset: 0x000021E4
	public bool validateTarget(RoleData _roll_candidate)
	{
		return _roll_candidate.getAddress() == base.address;
	}

	// Token: 0x060005EE RID: 1518 RVA: 0x00012CF8 File Offset: 0x00010EF8
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onAbilityUsedAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, int _ability_user_address, List<int> _target_addresses)
	{
		if (_ability_user_address != base.address)
		{
			return base.onAbilityUsedAction(_board, _payload, _ability_user_address, _target_addresses);
		}
		CasinoCaseActionPayload casinoCaseActionPayload = _payload as CasinoCaseActionPayload;
		if (casinoCaseActionPayload == null)
		{
			Debug.LogError("Payload is not casino payload! This is not allowed!");
			return base.onAbilityUsedAction(_board, _payload, _ability_user_address, _target_addresses);
		}
		base.casino_case.spendChips(ability_cost);
		CasinoCard left_card = casinoCaseActionPayload.left_card;
		CasinoCard right_card = casinoCaseActionPayload.right_card;
		this.numberdiscarded += 2;
		base.casino_case.drawNewCards(true, true);
		if ((left_card.value >= 11 || right_card.value >= 11) == !base.has_bad_info)
		{
			base.restoreAbility();
		}
		return base.onAbilityUsedAction(_board, _payload, _ability_user_address, _target_addresses);
	}

	// Token: 0x060005EF RID: 1519 RVA: 0x00012DA8 File Offset: 0x00010FA8
	protected override string defaultFillDescription(string _description)
	{
		return _description.Replace(RoleData.loc_marker_1, 4.ToString());
	}

	// Token: 0x1700017A RID: 378
	// (get) Token: 0x060005F0 RID: 1520 RVA: 0x00003D21 File Offset: 0x00001F21
	public override string credits
	{
		get
		{
			return "5KBird [+] Code by 5KBird";
		}
	}

	// Token: 0x04000177 RID: 375
	public static Roles roleValue;

	// Token: 0x04000178 RID: 376
	private const int royalty_card = 20;

	// Token: 0x04000179 RID: 377
	private const int ability_cost = 2;

	// Token: 0x0400017A RID: 378
	private int numberdiscarded;
}
public class ShufflerFactory : IRoleDataFactory
{
	// Token: 0x060005F1 RID: 1521 RVA: 0x00003FF4 File Offset: 0x000021F4
	public RoleData CreateEmpty()
	{
		return new Shuffler(new global::System.Random());
	}

	// Token: 0x060005F2 RID: 1522 RVA: 0x00004000 File Offset: 0x00002200
	public RoleData CreateSetRole(int address, ValueTuple<int, int> boardPos, global::System.Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
	{
		return new Shuffler(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
	}

	// Token: 0x060005F3 RID: 1523 RVA: 0x00012DCC File Offset: 0x00010FCC
	public RoleData disguiseFromSave(RoleDataSave _save, global::System.Random _rand)
	{
		return new Shuffler(_save, new Maybe<RoleInfoSave>(), new Maybe<RoleDataSave>(), _rand, (RoleDataSave _rs) => _rs.disguiseFromSave(_rand));
	}

	// Token: 0x060005F4 RID: 1524 RVA: 0x00012E08 File Offset: 0x00011008
	public RoleData fromSave(RoleSave _save, global::System.Random _rand)
	{
		return new Shuffler(_save.data, _save.info.maybe<RoleInfoSave>(), _save.disguise, _rand, (RoleDataSave _rs) => _rs.disguiseFromSave(_rand));
	}
}
