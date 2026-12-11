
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
public class CocktailServeur : ModdedCasinoRoleData, IHaveSpecialAbility, IHaveAbility
{

    public static ID ID { get; } = new ID("gvRolesMod", "CocktailServeur");

    public CocktailServeur(Random _random) : base(_random) { }

    public CocktailServeur(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public CocktailServeur(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public CocktailServeur(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { 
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
			return "Cocktail Serveur";
		}
	}

	// Token: 0x17000F28 RID: 3880
	// (get) Token: 0x06003FAD RID: 16301
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				TextHelper.ability_with_cost_marker,
				": Pick a ",
				TextHelper.goodRole,
				" from the ",
				Keywords.SUSPECT_LIST.toString(),
				". If they are ",
				Keywords.IN_PLAY.toString(),
				". I ",
				Keywords.REVEAL.toString(),
				" and ",
				Keywords.TAINT.toString(),
				" them. If they are ",
				Keywords.IN_PLAY.toString(),
				" and made ",
				Alignments.EVIL.toString(),
				", I ",
				Keywords.KILL.toString(),
				" them."
			});
		}
	}

	// Token: 0x06003FAE RID: 16302
	protected override string fillDescription(string _description, CaseSnapshot _snapshot)
	{
		return _description.Replace(RoleData.loc_marker_1, Mathf.FloorToInt(8f * (_snapshot as CasinoCaseSnapshot).casino_payload.cost_multi).ToString());
	}

	// Token: 0x06003FAF RID: 16303
	protected override string defaultFillDescription(string _description)
	{
		return _description.Replace(RoleData.loc_marker_1, 8.ToString());
	}

	// Token: 0x17000F29 RID: 3881
	// (get) Token: 0x06003FB0 RID: 16304
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, TextHelper.whenIAmLyingOrTainted + ", I do nothing")
			};
		}
	}

	// Token: 0x17000F2A RID: 3882
	// (get) Token: 0x06003FB1 RID: 16305
	public override string credits
	{
		get
		{
			return "Blackice10506";
		}
	}

	// Token: 0x17000F2B RID: 3883
	// (get) Token: 0x06003FB2 RID: 16306
	public override bool hasInfo
	{
		get
		{
			return this.ability_exhausted && this.suspect_picked.is_some;
		}
	}

	// Token: 0x17000F2C RID: 3884
	// (get) Token: 0x06003FB3 RID: 16307
	public SpecialAbilityType ability_type
	{
		get
		{
			return SpecialAbilityType.SUSPECT;
		}
	}

	// Token: 0x17000F2D RID: 3885
	// (get) Token: 0x06003FB4 RID: 16308
	public bool abilityExhausted
	{
		get
		{
			return this.ability_exhausted;
		}
	}

	// Token: 0x17000F2E RID: 3886
	// (get) Token: 0x06003FB5 RID: 16309
	public int numberTargets
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x06003FB6 RID: 16310
	public void onSpecialAbility(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, int _user_address, List<AbilityData> _data)
	{
		if (_user_address != base.address)
		{
			return;
		}
		base.casino_case.spendChips(8);
		if (_data.Count > 0)
		{
			SuspectAbilityData suspectAbilityData = _data[0] as SuspectAbilityData;
			if (suspectAbilityData != null)
			{
				this.suspect_picked = suspectAbilityData.role.maybe<Roles>();
				_board.getRolesInPlay().Values.ToList<RoleData>().ForEach(delegate(RoleData _r)
				{
					if (_r.role == suspectAbilityData.role)
					{
						_r.setDisguise(new Maybe<RoleData>(), false);
						_r.setForcedDisguised(true);
						_r.setTainted(true);
						if (_r.getVisualAlignment() == Alignments.EVIL)
						{
							this.case_ref.killAddress(_r.getAddress(), this);
						}
					}
				});
				return;
			}
		}
		Debug.LogError(string.Format("Did not know how to parse special ability data! List was either empty or of the wrong type! ({0})", this.role));
	}

	// Token: 0x06003FB7 RID: 16311
	public string getAbilityPrompt()
	{
		return TextHelper.ab_selectASuspectLocalised;
	}

	// Token: 0x06003FB8 RID: 16312
	public override string generateInfoString(CaseSnapshot _snap)
	{
		if (!this.suspect_picked.is_some)
		{
			Debug.LogError(string.Format("{0} | Trying to get info string before suspect is picked!", this.role));
			return "";
		}
		bool flag = _snap.address_occupents.Values.Any((RoleData _r) => _r.role == this.suspect_picked.value);
		if (base.has_bad_info)
		{
			flag = !flag;
		}
		if (flag)
		{
			return base.checkTranslationWithData(new Func<string, string>(this.inTownEnglish), this.suspect_picked.value.toString());
		}
		return base.checkTranslationWithData(this.loc_info_nip_key, new Func<string, string>(this.notInTownEnglish), this.suspect_picked.value.toString());
	}

	// Token: 0x06003FB9 RID: 16313
	private string inTownEnglish(string _data)
	{
		return "The " + _data + " is in the Casino.";
	}

	// Token: 0x06003FBA RID: 16314
	private string notInTownEnglish(string _data)
	{
		return "The " + _data + " is not around today.";
	}

	// Token: 0x17000F2F RID: 3887
	// (get) Token: 0x06003FBB RID: 16315
	public override bool has_end_info_hover_focus
	{
		get
		{
			return this.suspect_picked.is_some;
		}
	}

	// Token: 0x06003FBC RID: 16316
	public override bool checkEndInfoHoverFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && _occupent.maybe_a.value.role == this.suspect_picked.value;
	}

	// Token: 0x06003FBD RID: 16317
	public override string getUniqueSaveData()
	{
		if (!this.suspect_picked.is_some)
		{
			return "";
		}
		return ((int)this.suspect_picked.value).ToString();
	}

	// Token: 0x17000F30 RID: 3888
	// (get) Token: 0x06003FBE RID: 16318
	private string loc_info_nip_key
	{
		get
		{
			return string.Format("{0} [info_nip]", this.role);
		}
	}

	// Token: 0x06003FC4 RID: 16324
	public bool validateSelectedSpecialData(AbilityData _data)
	{
		SuspectAbilityData suspectAbilityData = _data as SuspectAbilityData;
		return suspectAbilityData != null && suspectAbilityData.role.getAlignmentFromRoleType() == Alignments.GOOD;
	}

	// Token: 0x0400200C RID: 8204
	private const int ability_cost = 8;

	// Token: 0x0400200D RID: 8205
	private Maybe<Roles> suspect_picked = new Maybe<Roles>();
}
public class CocktailServeurFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new CocktailServeur(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new CocktailServeur(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new CocktailServeur(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new CocktailServeur(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
