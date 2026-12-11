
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
public class Banco : ModdedCasinoRoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "Banco");

    public Banco(Random _random) : base(_random) { }

    public Banco(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Banco(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Banco(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) {  }

    public static Roles roleValue;
    public override Roles role => roleValue;

    public override string english_name
	{
		get
		{
			return "Banco";
		}
	}

	// Token: 0x17000E05 RID: 3589
	// (get) Token: 0x06003C59 RID: 15449 RVA: 0x000C1708 File Offset: 0x000BF908
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				TextHelper.whenInvestigatedIAnnounce,
				" if an ",
				TextHelper.underlingRole,
				" is at the same ",
				Keywords.ADDRESS.toString(),
				" as the sum of your ",
				TextHelper.cardsValue,
				"."
			});
		}
	}

	// Token: 0x17000E06 RID: 3590
	// (get) Token: 0x06003C5A RID: 15450 RVA: 0x000C1764 File Offset: 0x000BF964
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					TextHelper.faceCards_cap,
					" count as 0."
				})),
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, TextHelper.whenIAmLyingOrTaintIAnnounceOppositeOfTrue)
			};
		}
	}

	// Token: 0x17000E07 RID: 3591
	// (get) Token: 0x06003C5B RID: 15451 RVA: 0x00023C51 File Offset: 0x00021E51
	public override string credits
	{
		get
		{
			return "NotSoDogNinja";
		}
	}

	// Token: 0x17000E08 RID: 3592
	// (get) Token: 0x06003C5C RID: 15452 RVA: 0x0001691C File Offset: 0x00014B1C
	public override bool hasInfo
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000E09 RID: 3593
	// (get) Token: 0x06003C5D RID: 15453 RVA: 0x00016890 File Offset: 0x00014A90
	public override bool has_hover_focus
	{
		get
		{
			return false;
		}
	}
	

	// Token: 0x06003C5E RID: 15454 RVA: 0x000C17B0 File Offset: 0x000BF9B0
	protected override string generateCasinoInfoString(CasinoCaseSnapshot _snap)
	{
		List<int> list = new List<int>();
		if (_snap.casino_payload.left_card.value <= 10)
		{
			list.Add(_snap.casino_payload.left_card.value);
		}
		if (_snap.casino_payload.right_card.value <= 10)
		{
			list.Add(_snap.casino_payload.right_card.value);
		}
		Dictionary<int, RoleData> address_occupents = _snap.address_occupents;
		bool flag = address_occupents.ContainsKey(list.Sum()) && address_occupents[list.Sum()].getVisualClassification() == RoleClassifications.UNDERLING;
		if (base.has_bad_info)
		{
			flag = !flag;
		}
		if (flag)
		{
			return base.checkTranslation(this.loc_evil_info_key, new Func<string>(this.getEvilInfoEnglish));
		}
		return base.checkTranslation(new Func<string>(this.getGoodInfoEnglish));
	}

	// Token: 0x06003C5F RID: 15455 RVA: 0x000211AA File Offset: 0x0001F3AA
	private string getGoodInfoEnglish()
	{
		return "Your cards show no evil.";
	}

	// Token: 0x06003C60 RID: 15456 RVA: 0x000211B1 File Offset: 0x0001F3B1
	private string getEvilInfoEnglish()
	{
		return "Evil lurks within your cards!";
	}

	// Token: 0x06003C61 RID: 15457 RVA: 0x00016E3B File Offset: 0x0001503B
	public override string getUniqueSaveData()
	{
		return "";
	}

	// Token: 0x17000E0A RID: 3594
	// (get) Token: 0x06003C62 RID: 15458 RVA: 0x0003D330 File Offset: 0x0003B530
	private string loc_evil_info_key
	{
		get
		{
			return string.Format("{0} [info_evil]", this.role);
		}
	}
}
public class BancoFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Banco(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Banco(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Banco(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Banco(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
