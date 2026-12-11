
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
public class DartPlayer : ModdedCasinoRoleData, IHaveMultiAbility, IHaveSpecialAbility, IHaveAbility
{

    public static ID ID { get; } = new ID("gvRolesMod", "DartPlayer");

    public DartPlayer(Random _random) : base(_random) { }

    public DartPlayer(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public DartPlayer(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public DartPlayer(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { 
		if (_save.unique_data != "")
		{
			try
			{
				this.target = int.Parse(_save.unique_data);
			}
			catch (Exception arg)
			{
				Debug.LogError(string.Format("Could not parse the save data ({0} | '{1}')!\nError: {2}", this.role, _save.unique_data, arg));
				this.target = -1;
			}
		} }

    public static Roles roleValue;
    public override Roles role => roleValue;

    public override string english_name
	{
		get
		{
			return "Dart Player";
		}
	}

	// Token: 0x17000E4C RID: 3660
	// (get) Token: 0x06003D32 RID: 15666 RVA: 0x000C300C File Offset: 0x000C120C
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				Keywords.ABILITY.toStringCap(),
				": Pick a ",
				Keywords.ROLE.toString(),
				" and a ",
				Keywords.CARD.toString(),
				". Discard the ",
				Keywords.CARD.toString(),
				". If the ",
				Keywords.CARD.toString(),
				" picked is a ",
				Keywords.FACE_CARD.toString(),
				" I ",
				Keywords.KILL.toString(),
				" the picked ",
				Keywords.ROLE.toString(),
				". Otherwise I might ",
				Keywords.KILL.toString(),
				" the ",
				Keywords.ROLE.toString(),
				" that lives at the ",
				TextHelper.cardsValue,
				" ",
				Keywords.ADDRESS.toString(),
				"."
			});
		}
	}

	// Token: 0x06003D33 RID: 15667 RVA: 0x000C311C File Offset: 0x000C131C
	protected override string fillDescription(string _description, CaseSnapshot _snapshot)
	{
		return _description.Replace(RoleData.loc_marker_1, 4.ToString());
	}

	// Token: 0x06003D34 RID: 15668 RVA: 0x000C311C File Offset: 0x000C131C
	protected override string defaultFillDescription(string _description)
	{
		return _description.Replace(RoleData.loc_marker_1, 4.ToString());
	}

	// Token: 0x17000E4D RID: 3661
	// (get) Token: 0x06003D35 RID: 15669 RVA: 0x000C3140 File Offset: 0x000C1340
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, string.Concat(new string[]
				{
					TextHelper.whenIAmLyingOrTainted,
					" I never ",
					Keywords.KILL.toString(),
					"."
				}))
			};
		}
	}

	// Token: 0x17000E4E RID: 3662
	// (get) Token: 0x06003D36 RID: 15670 RVA: 0x00023C51 File Offset: 0x00021E51
	public override string credits
	{
		get
		{
			return "NotSoDogNinja";
		}
	}

	// Token: 0x17000E4F RID: 3663
	// (get) Token: 0x06003D37 RID: 15671 RVA: 0x00020A8B File Offset: 0x0001EC8B
	public override bool hasInfo
	{
		get
		{
			return this.ability_exhausted;
		}
	}

	// Token: 0x17000E50 RID: 3664
	// (get) Token: 0x06003D38 RID: 15672 RVA: 0x00016890 File Offset: 0x00014A90
	public SpecialAbilityType ability_type
	{
		get
		{
			return SpecialAbilityType.NONE;
		}
	}

	// Token: 0x17000E51 RID: 3665
	// (get) Token: 0x06003D39 RID: 15673 RVA: 0x0003DA9B File Offset: 0x0003BC9B
	public List<IHaveAbility> abilities
	{
		get
		{
			return new List<IHaveAbility>
			{
				new DartPlayer.DartPlayerRoleAbility(),
				new DartPlayer.DartPlayerCardAbility()
			};
		}
	}

	// Token: 0x17000E52 RID: 3666
	// (get) Token: 0x06003D3A RID: 15674 RVA: 0x00020A8B File Offset: 0x0001EC8B
	public bool abilityExhausted
	{
		get
		{
			return this.ability_exhausted;
		}
	}

	// Token: 0x17000E53 RID: 3667
	// (get) Token: 0x06003D3B RID: 15675 RVA: 0x00016890 File Offset: 0x00014A90
	public int numberTargets
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x06003D3C RID: 15676 RVA: 0x00016E3B File Offset: 0x0001503B
	public string getAbilityPrompt()
	{
		return "";
	}

	// Token: 0x06003D3D RID: 15677 RVA: 0x000C3190 File Offset: 0x000C1390
	public void onSpecialAbility(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, int _user_address, List<AbilityData> _data)
	{
		if (_user_address != base.address)
		{
			return;
		}
		if (_data.Count >= 2)
		{
			CasinoCardAbilityData casinoCardAbilityData = _data[1] as CasinoCardAbilityData;
			if (casinoCardAbilityData != null)
			{
				AddressAbilityData addressAbilityData = _data[0] as AddressAbilityData;
				if (addressAbilityData != null)
				{
					if (!base.has_bad_info)
					{
						if (casinoCardAbilityData.card_picked.value > 10)
						{
							this.target = addressAbilityData.address;
						}
						else if (this.random.Next(0, 2) == 0 && _board.getRolesInPlay().ContainsKey(casinoCardAbilityData.card_picked.value))
						{
							this.target = casinoCardAbilityData.card_picked.value;
						}
					}
					if (this.target != -1)
					{
						base.case_ref.killAddress(this.target, this);
					}
					base.casino_case.replaceCard(casinoCardAbilityData.card_picked);
					return;
				}
			}
		}
		Debug.LogError(string.Format("{0} ability data given is not of correct type!", this.role));
	}

	// Token: 0x06003D3E RID: 15678 RVA: 0x0003DAB8 File Offset: 0x0003BCB8
	public override string generateInfoString(CaseSnapshot _snap)
	{
		if (this.target == -1)
		{
			return "I killed no one";
		}
		return string.Format("I killed #{0}", this.target);
	}

	// Token: 0x17000E54 RID: 3668
	// (get) Token: 0x06003D3F RID: 15679 RVA: 0x0003DADE File Offset: 0x0003BCDE
	public override bool has_hover_focus
	{
		get
		{
			return this.target != -1;
		}
	}

	// Token: 0x06003D40 RID: 15680 RVA: 0x0003DAEC File Offset: 0x0003BCEC
	public override bool checkHoverFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && _occupent.maybe_a.value.getAddress() == this.target;
	}

	// Token: 0x06003D41 RID: 15681 RVA: 0x0003DB10 File Offset: 0x0003BD10
	private string englishInfo(string _d1, string _d2)
	{
		return string.Concat(new string[]
		{
			"#",
			_d1,
			"'s card is the ",
			_d2,
			"!"
		});
	}

	// Token: 0x06003D42 RID: 15682 RVA: 0x0003DB3D File Offset: 0x0003BD3D
	public override string getUniqueSaveData()
	{
		return string.Format("{0}", this.target);
	}

	// Token: 0x04001F6A RID: 8042
	private int target = -1;

	// Token: 0x02000833 RID: 2099
	public class DartPlayerCardAbility : IHaveSpecialAbility, IHaveAbility
	{
		// Token: 0x17000E55 RID: 3669
		// (get) Token: 0x06003D43 RID: 15683 RVA: 0x0002100E File Offset: 0x0001F20E
		public SpecialAbilityType ability_type
		{
			get
			{
				return SpecialAbilityType.CARD_ABILITY;
			}
		}

		// Token: 0x17000E56 RID: 3670
		// (get) Token: 0x06003D44 RID: 15684 RVA: 0x00016890 File Offset: 0x00014A90
		public bool abilityExhausted
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E57 RID: 3671
		// (get) Token: 0x06003D45 RID: 15685 RVA: 0x0001691C File Offset: 0x00014B1C
		public int numberTargets
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06003D46 RID: 15686 RVA: 0x00021011 File Offset: 0x0001F211
		public string getAbilityPrompt()
		{
			return TextHelper.ab_selectACardLocalised;
		}

		// Token: 0x06003D47 RID: 15687 RVA: 0x0002723B File Offset: 0x0002543B
		public void onSpecialAbility(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, int _user_address, List<AbilityData> _data)
		{
			throw new NotImplementedException();
		}
	}

	// Token: 0x02000834 RID: 2100
	public class DartPlayerRoleAbility : IHaveRoleAbility, IHaveAbility
	{
		// Token: 0x17000E58 RID: 3672
		// (get) Token: 0x06003D49 RID: 15689 RVA: 0x0001691C File Offset: 0x00014B1C
		public bool allowSelfTarget
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000E59 RID: 3673
		// (get) Token: 0x06003D4A RID: 15690 RVA: 0x00016890 File Offset: 0x00014A90
		public bool abilityExhausted
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E5A RID: 3674
		// (get) Token: 0x06003D4B RID: 15691 RVA: 0x0001691C File Offset: 0x00014B1C
		public int numberTargets
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06003D4C RID: 15692 RVA: 0x00020DC3 File Offset: 0x0001EFC3
		public string getAbilityPrompt()
		{
			return TextHelper.ab_selectRolesLocalised(1);
		}

		// Token: 0x06003D4D RID: 15693 RVA: 0x0001691C File Offset: 0x00014B1C
		public bool validateTarget(RoleData _roll_candidate)
		{
			return true;
		}
	}
}
public class DartPlayerFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new DartPlayer(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new DartPlayer(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new DartPlayer(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new DartPlayer(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
