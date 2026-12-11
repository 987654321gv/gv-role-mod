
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
public class HorseBetter : ModdedCasinoRoleData, IHaveSpecialAbility, IHaveAbility
{

    public static ID ID { get; } = new ID("gvRolesMod", "HorseBetter");

    public HorseBetter(Random _random) : base(_random) { }

    public HorseBetter(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public HorseBetter(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public HorseBetter(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { 
		if (_save.unique_data != "")
		{
			try
			{
				this.card_picked = CasinoCard.parse(_save.unique_data).maybe<CasinoCard>();
			}
			catch (Exception arg)
			{
				Debug.LogError(string.Format("Could not parse the save data ({0} | '{1}')!\nError: {2}", this.role, _save.unique_data, arg));
				this.card_picked = new Maybe<CasinoCard>();
			}
		} }

    public static Roles roleValue;
    public override Roles role => roleValue;


	public override string english_name
	{
		get
		{
			return "Horse Better";
		}
	}

	// Token: 0x17000E13 RID: 3603
	// (get) Token: 0x06003C78 RID: 15480 RVA: 0x000C1A4C File Offset: 0x000BFC4C
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				string.Format("{0}: Pick a {1} and discard it. If the selected {2} address is {3}, gain 2 times the {2} in {4}. Otherwise lose the same amount.", new object[]
				{
					Keywords.ABILITY.toStringCap(),
					Keywords.CARD.toString(),
					TextHelper.cardsValue,
					Alignments.GOOD.toString(),
					TextHelper.chips_with_link
				})
			});
		}
	}

	// Token: 0x17000E14 RID: 3604
	// (get) Token: 0x06003C79 RID: 15481 RVA: 0x000C1AAC File Offset: 0x000BFCAC
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					TextHelper.jack_with_link,
					" ",
					TextHelper.cards,
					" are 11, ",
					TextHelper.queen_with_link,
					" ",
					TextHelper.cards,
					" are 12, ",
					TextHelper.king_with_link,
					" ",
					TextHelper.cards,
					" are 13 "
				})),
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					"If no ",
					TextHelper.roles,
					" live at the ",
					Keywords.ADDRESS.toString(),
					" of the chosen ",
					TextHelper.cardsValue,
					", I ",
					Keywords.ANNOUNCE.toString(),
					" \"",
					"Howdy, neigh-bor.",
					"\"."
				})),
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, string.Concat(new string[]
				{
					TextHelper.whenIAmLyingOrTainted,
					", I will do the opposite."
				}))
			};
		}
	}

	// Token: 0x06003C7A RID: 15482 RVA: 0x000C1BD8 File Offset: 0x000BFDD8
	protected override string fillExtraDescription(string _description, DescriptionType _type)
	{
		if (_type == DescriptionType.SPECIAL)
		{
			return _description.Replace(RoleData.loc_marker_1, base.checkTranslationWithData(this.loc_info_empty_key, new Func<string, string>(this.noOccupentInfoEnglish), ""));
		}
		if (_type == DescriptionType.LYING_OR_TAINTED)
		{
			return _description.Replace(RoleData.loc_marker_1, base.checkTranslation(this.loc_info_lie_key, new Func<string>(this.gainChipsLying)));
		}
		return _description;
	}

	// Token: 0x17000E15 RID: 3605
	// (get) Token: 0x06003C7B RID: 15483 RVA: 0x0003D40C File Offset: 0x0003B60C
	public override bool hasInfo
	{
		get
		{
			return this.ability_exhausted && this.card_picked.is_some;
		}
	}

	// Token: 0x17000E16 RID: 3606
	// (get) Token: 0x06003C7C RID: 15484 RVA: 0x0002100E File Offset: 0x0001F20E
	public SpecialAbilityType ability_type
	{
		get
		{
			return SpecialAbilityType.CARD_ABILITY;
		}
	}

	// Token: 0x17000E17 RID: 3607
	// (get) Token: 0x06003C7D RID: 15485 RVA: 0x00020A8B File Offset: 0x0001EC8B
	public bool abilityExhausted
	{
		get
		{
			return this.ability_exhausted;
		}
	}

	// Token: 0x17000E18 RID: 3608
	// (get) Token: 0x06003C7E RID: 15486 RVA: 0x0001691C File Offset: 0x00014B1C
	public int numberTargets
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x06003C7F RID: 15487 RVA: 0x000C1C3C File Offset: 0x000BFE3C
	public void onSpecialAbility(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, int _user_address, List<AbilityData> _data)
	{
		if (_user_address != base.address)
		{
			return;
		}
		if (_data.Count > 0)
		{
			CasinoCardAbilityData casinoCardAbilityData = _data[0] as CasinoCardAbilityData;
			if (casinoCardAbilityData != null)
			{
				this.card_picked = casinoCardAbilityData.card_picked.maybe<CasinoCard>();
				casino_case.replaceCard(casinoCardAbilityData.card_picked);
				if (!_board.getRolesInPlay().ContainsKey(this.card_picked.value.value))
				{
					return;
				}
				if (base.has_bad_info != (_board.getRolesInPlay()[this.card_picked.value.value].getVisualAlignment() == Alignments.GOOD))
				{
					casino_case.gainChips(this.card_picked.value.value * 2);
					return;
				}
				casino_case.gainChips(-this.card_picked.value.value * 2);
				return;
			}
		}
		Debug.LogError(string.Format("Did not know how to parse special ability data! List was either empty or of the wrong type! ({0})", this.role));
	}

	// Token: 0x06003C80 RID: 15488 RVA: 0x00021011 File Offset: 0x0001F211
	public string getAbilityPrompt()
	{
		return TextHelper.ab_selectACardLocalised;
	}

	// Token: 0x06003C81 RID: 15489 RVA: 0x000C1D38 File Offset: 0x000BFF38
	public override string generateInfoString(CaseSnapshot _snap)
	{
		if (!this.card_picked.is_some)
		{
			Debug.LogError(string.Format("{0} | Trying to get info string before card is picked!", this.role));
			return "";
		}
		if (!_snap.board.getRolesInPlay().ContainsKey(this.card_picked.value.value))
		{
			return "Howdy, neigh-bor.";
		}
		if (base.has_bad_info != (_snap.board.getRolesInPlay()[this.card_picked.value.value].getVisualAlignment() == Alignments.GOOD))
		{
			return string.Format("#{0} was a fine racing steed!", this.card_picked.value.value);
		}
		return string.Format("You'll pay for that #{0} green!", this.card_picked.value.value);
	}

	// Token: 0x06003C82 RID: 15490 RVA: 0x0003D423 File Offset: 0x0003B623
	private string gainChipsInfoEnglish(string _data)
	{
		return "Here are your " + _data + " chips.";
	}

	// Token: 0x06003C83 RID: 15491 RVA: 0x00021CDE File Offset: 0x0001FEDE
	private string gainChipsLying()
	{
		return "I am sorry. I cannot give you any chips.";
	}

	// Token: 0x06003C84 RID: 15492 RVA: 0x0003D435 File Offset: 0x0003B635
	private string noOccupentInfoEnglish(string _data)
	{
		return "No one lives at #" + _data;
	}

	// Token: 0x06003C85 RID: 15493 RVA: 0x0003D442 File Offset: 0x0003B642
	private string occupentInfoEnglish(string _data, string _data_2)
	{
		return string.Concat(new string[]
		{
			"The ",
			_data,
			" lives at #",
			_data_2,
			"."
		});
	}

	// Token: 0x06003C86 RID: 15494 RVA: 0x000C1E0C File Offset: 0x000C000C
	public override string getTruthString()
	{
		return (this.card_picked.is_some ? (base.checkTranslationWithReplace(base.loc_default_truth_key, new Func<string>(this.englishTruth), new Func<string>[]
		{
			() => this.card_picked.value.info.valueString(true),
			() => this.card_picked.value.info.suitTextSprite()
		}) + "\n") : "") + base.getTruthString();
	}

	// Token: 0x06003C87 RID: 15495 RVA: 0x0003D46F File Offset: 0x0003B66F
	private string englishTruth()
	{
		return this.englishTruth(this.card_picked.value.info.valueString(true), this.card_picked.value.info.suitTextSprite());
	}

	// Token: 0x06003C88 RID: 15496 RVA: 0x0003D4A2 File Offset: 0x0003B6A2
	private string englishTruth(string _data, string _data_2)
	{
		return string.Concat(new string[]
		{
			"You picked the ",
			_data,
			" of ",
			_data_2,
			"."
		});
	}

	// Token: 0x06003C89 RID: 15497 RVA: 0x0003D4CF File Offset: 0x0003B6CF
	public override string getUniqueSaveData()
	{
		if (!this.card_picked.is_some)
		{
			return "";
		}
		return CasinoCard.toData(this.card_picked.value);
	}

	// Token: 0x17000E19 RID: 3609
	// (get) Token: 0x06003C8A RID: 15498 RVA: 0x0003D4F4 File Offset: 0x0003B6F4
	private string loc_info_empty_key
	{
		get
		{
			return string.Format("{0} [info_empty]", this.role);
		}
	}

	// Token: 0x17000E1A RID: 3610
	// (get) Token: 0x06003C8B RID: 15499 RVA: 0x0003D50B File Offset: 0x0003B70B
	private string loc_info_full_key
	{
		get
		{
			return string.Format("{0} [info_full]", this.role);
		}
	}

	// Token: 0x17000E1B RID: 3611
	// (get) Token: 0x06003C8C RID: 15500 RVA: 0x0003D522 File Offset: 0x0003B722
	private string loc_info_lie_key
	{
		get
		{
			return string.Format("{0} [info_lie]", this.role);
		}
	}

	// Token: 0x17000E1C RID: 3612
	// (get) Token: 0x06003C8D RID: 15501 RVA: 0x00023C51 File Offset: 0x00021E51
	public override string credits
	{
		get
		{
			return "NotSoDogNinja";
		}
	}

	// Token: 0x04001F3C RID: 7996
	private const int royalty_card = 20;

	// Token: 0x04001F3D RID: 7997
	private Maybe<CasinoCard> card_picked = new Maybe<CasinoCard>();
}
public class HorseBetterFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new HorseBetter(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new HorseBetter(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new HorseBetter(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new HorseBetter(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
