using System;
using System.Collections.Generic;
using DMF_Lib;
using GRGLib.Maybe;
using GRGLib.Serializable;
using Save;
using UnityEngine;

// Token: 0x020000F5 RID: 245
public class Minter : ModdedCasinoRoleData, IHaveAbility, IHaveRoleAbility
{
	// Token: 0x17000182 RID: 386
	// (get) Token: 0x06000614 RID: 1556 RVA: 0x000040D0 File Offset: 0x000022D0
	public static ID ID { get; } = new ID("gvRolesMod", "Minter");

	// Token: 0x06000615 RID: 1557 RVA: 0x00003F47 File Offset: 0x00002147
	public Minter(global::System.Random _random)
		: base(_random)
	{
	}

	// Token: 0x06000616 RID: 1558 RVA: 0x00003F50 File Offset: 0x00002150
	public Minter(global::System.Random _random, RoleData _true_self)
		: base(_random, _true_self)
	{
	}

	// Token: 0x06000617 RID: 1559 RVA: 0x00003F5A File Offset: 0x0000215A
	public Minter(int _address, Vector2Int _board_position, global::System.Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
		: base(_address, _board_position, _random, _true_self, _special_flags)
	{
	}

	// Token: 0x06000618 RID: 1560 RVA: 0x00013040 File Offset: 0x00011240
	public Minter(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, global::System.Random _random, Func<RoleDataSave, RoleData> _from_save)
		: base(_save, _info, _disguise, _random, _from_save)
	{
		if (_save.unique_data != "")
		{
			try
			{
				string[] array = _save.unique_data.Split(",", StringSplitOptions.None);
				this.chips_banked = int.Parse(array[0]);
				this.chips_given = int.Parse(array[1]);
			}
			catch (Exception ex)
			{
				Debug.LogError(string.Format("Could not parse the save data ({0} | '{1}')!\nError: {2}", this.role, _save.unique_data, ex));
				this.chips_banked = 0;
				this.chips_given = 0;
			}
		}
	}

	// Token: 0x17000183 RID: 387
	// (get) Token: 0x06000619 RID: 1561 RVA: 0x000040D7 File Offset: 0x000022D7
	public override Roles role
	{
		get
		{
			return Minter.roleValue;
		}
	}

	// Token: 0x17000184 RID: 388
	// (get) Token: 0x0600061A RID: 1562 RVA: 0x000040DE File Offset: 0x000022DE
	public override string english_name
	{
		get
		{
			return "Minter";
		}
	}

	// Token: 0x17000185 RID: 389
	// (get) Token: 0x0600061B RID: 1563 RVA: 0x000130E0 File Offset: 0x000112E0
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"When a ",
				Keywords.CARD.toString(),
				" is drawn, I add 2 ",
				TextHelper.chips_with_link,
				" to my bank.\n",
				string.Format("{0}: You gain all of the {1} in my bank", new object[]
				{
					TextHelper.ability_with_cost_marker,
					TextHelper.chips_with_link
				})
			});
		}
	}

	// Token: 0x17000186 RID: 390
	// (get) Token: 0x0600061C RID: 1564 RVA: 0x00013148 File Offset: 0x00011348
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, string.Concat(new string[]
				{
					TextHelper.whenIAmLyingOrTainted,
					", you will not gain any ",
					TextHelper.chips_with_link,
					". I am always ",
					Keywords.TRUTHFUL.toString(),
					" about the amount of ",
					TextHelper.chips_with_link,
					" in my bank."
				})),
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					"I can have a maximum of 60 ",
					TextHelper.chips_with_link,
					" in my bank."
				}))
			};
		}
	}

	// Token: 0x17000187 RID: 391
	// (get) Token: 0x0600061D RID: 1565 RVA: 0x00002FE1 File Offset: 0x000011E1
	public override bool hasInfo
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000188 RID: 392
	// (get) Token: 0x0600061E RID: 1566 RVA: 0x00003F82 File Offset: 0x00002182
	public bool abilityExhausted
	{
		get
		{
			return this.ability_exhausted;
		}
	}

	// Token: 0x17000189 RID: 393
	// (get) Token: 0x0600061F RID: 1567 RVA: 0x00002FE1 File Offset: 0x000011E1
	public int numberTargets
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x06000620 RID: 1568 RVA: 0x00003F8A File Offset: 0x0000218A
	public string getAbilityPrompt()
	{
		return TextHelper.ab_reselectToConfirmLocalised;
	}

	// Token: 0x06000621 RID: 1569 RVA: 0x000040E5 File Offset: 0x000022E5
	public override string generateInfoString(CaseSnapshot _snap)
	{
		if (this.ability_exhausted)
		{
			return base.checkTranslationWithData(new Func<string, string>(this.CasinoInfoString), this.chips_given);
		}
		return base.checkTranslationWithData(new Func<string, string>(this.BankInfoString), this.chips_banked);
	}

	// Token: 0x06000622 RID: 1570 RVA: 0x00004120 File Offset: 0x00002320
	public override string getUniqueSaveData()
	{
		return string.Format("{0},{1}", this.chips_banked, this.chips_given);
	}

	// Token: 0x06000623 RID: 1571 RVA: 0x00004142 File Offset: 0x00002342
	private string CasinoInfoString(string _data)
	{
		return string.Concat(new string[]
		{
			"I have given you ",
			_data,
			" ",
			TextHelper.chips_with_link,
			". Spend wisely."
		});
	}

	// Token: 0x1700018A RID: 394
	// (get) Token: 0x06000624 RID: 1572 RVA: 0x00002FE1 File Offset: 0x000011E1
	public bool allowSelfTarget
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06000625 RID: 1573 RVA: 0x00003FE4 File Offset: 0x000021E4
	public bool validateTarget(RoleData _roll_candidate)
	{
		return _roll_candidate.getAddress() == base.address;
	}

	// Token: 0x06000626 RID: 1574 RVA: 0x000131E4 File Offset: 0x000113E4
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onAbilityUsedAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, int _ability_user_address, List<int> _target_addresses)
	{
		if (_ability_user_address != base.address)
		{
			return base.onAbilityUsedAction(_board, _payload, _ability_user_address, _target_addresses);
		}
		this.chips_given = this.chips_banked;
		this.chips_banked = 0;
		base.casino_case.spendChips(ability_cost);
		if (!base.has_bad_info)
		{
			base.casino_case.gainChips(this.chips_given);
		}
		return base.onAbilityUsedAction(_board, _payload, _ability_user_address, _target_addresses);
	}

	// Token: 0x06000627 RID: 1575 RVA: 0x0001324C File Offset: 0x0001144C
	protected override string defaultFillDescription(string _description)
	{
		return _description.Replace(RoleData.loc_marker_1, 6.ToString());
	}

	// Token: 0x1700018B RID: 395
	// (get) Token: 0x06000628 RID: 1576 RVA: 0x00003D21 File Offset: 0x00001F21
	public override string credits
	{
		get
		{
			return "5KBird [+] Code by 5KBird";
		}
	}

	// Token: 0x0600062A RID: 1578 RVA: 0x00013270 File Offset: 0x00011470
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onCardDrawnAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CasinoCaseActionPayload _payload, List<CasinoCard> _discarded, List<CasinoCard> _new_cards)
	{
		if (_discarded.Count == 0 || base.dead || base.arrested || this.ability_exhausted || this.chips_banked > 59)
		{
			return _board;
		}
		foreach (CasinoCard casinoCard in _new_cards)
		{
			this.chips_banked += 2;
			if (this.chips_banked > 60)
			{
				this.chips_banked = 60;
			}
		}
		base.resetInfo();
		return base.onCardDrawnAction(_board, _payload, _discarded, _new_cards);
	}

	// Token: 0x0600062B RID: 1579 RVA: 0x00004189 File Offset: 0x00002389
	private string BankInfoString(string _data)
	{
		return "I have minted " + _data + " " + TextHelper.chips_with_link;
	}

	// Token: 0x04000183 RID: 387
	public static Roles roleValue;

	// Token: 0x04000184 RID: 388
	private const int royalty_card = 20;

	// Token: 0x04000185 RID: 389
	private const int ability_cost = 4;

	// Token: 0x04000186 RID: 390
	private int chips_banked;

	// Token: 0x04000187 RID: 391
	private int chips_given;
}
public class MinterFactory : IRoleDataFactory
{
	// Token: 0x0600062C RID: 1580 RVA: 0x000041A0 File Offset: 0x000023A0
	public RoleData CreateEmpty()
	{
		return new Minter(new global::System.Random());
	}

	// Token: 0x0600062D RID: 1581 RVA: 0x000041AC File Offset: 0x000023AC
	public RoleData CreateSetRole(int address, ValueTuple<int, int> boardPos, global::System.Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
	{
		return new Minter(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
	}

	// Token: 0x0600062E RID: 1582 RVA: 0x00013318 File Offset: 0x00011518
	public RoleData disguiseFromSave(RoleDataSave _save, global::System.Random _rand)
	{
		return new Minter(_save, new Maybe<RoleInfoSave>(), new Maybe<RoleDataSave>(), _rand, (RoleDataSave _rs) => _rs.disguiseFromSave(_rand));
	}

	// Token: 0x0600062F RID: 1583 RVA: 0x00013354 File Offset: 0x00011554
	public RoleData fromSave(RoleSave _save, global::System.Random _rand)
	{
		return new Minter(_save.data, _save.info.maybe<RoleInfoSave>(), _save.disguise, _rand, (RoleDataSave _rs) => _rs.disguiseFromSave(_rand));
	}
}
