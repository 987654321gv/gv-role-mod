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
public class TourGuide : RoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "TourGuide");

    public TourGuide(Random _random) : base(_random) { }

    public TourGuide(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public TourGuide(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public TourGuide(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { }
    
    public static Roles roleValue;
    public override Roles role => roleValue;
	

	// Token: 0x17000E6E RID: 3694
	// (get) Token: 0x06003D83 RID: 15747 RVA: 0x0003DD98 File Offset: 0x0003BF98
	public override string english_name
	{
		get
		{
			return "Tour Guide";
		}
	}

	// Token: 0x17000E6F RID: 3695
	// (get) Token: 0x06003D84 RID: 15748 RVA: 0x0003DD9F File Offset: 0x0003BF9F
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"I ",
				Keywords.ANNOUNCE.toString(),
				" the current Region you are in.",
				"\nStarts ",
				TextHelper.investigated,
				"."
			});
		}
	}

	// Token: 0x17000E70 RID: 3696
	// (get) Token: 0x06003D85 RID: 15749 RVA: 0x000C3B1C File Offset: 0x000C1D1C
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					"I start ",
					TextHelper.investigated,
					" even when I am ",
					TextHelper.lying,
					" or ",
					TextHelper.tainted,
					"."
				})),
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, TextHelper.iAmSelfConfirm),
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, string.Concat(new string[]
				{
					TextHelper.whenIAmLyingOrTainted,
					" I pick a random region you currently aren't in"
				}))
			};
		}
	}

	// Token: 0x17000E71 RID: 3697
	// (get) Token: 0x06003D86 RID: 15750 RVA: 0x0001691C File Offset: 0x00014B1C
	public override bool hasInfo
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000E72 RID: 3698
	// (get) Token: 0x06003D87 RID: 15751 RVA: 0x00016890 File Offset: 0x00014A90
	public override bool has_hover_focus
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003D88 RID: 15752 RVA: 0x0003DDDE File Offset: 0x0003BFDE
	public override bool checkHoverFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return false;
	}

	// Token: 0x06003D89 RID: 15753 RVA: 0x000C3BB8 File Offset: 0x000C1DB8
	public override string generateInfoString(CaseSnapshot _snap)
	{
		string target_name = this.GetRegion(base.case_ref.case_type);
		if (!base.has_bad_info)
		{
			return this.getInfo( target_name);
		}
		target_name = this.GetRandomFakeRegion(base.case_ref.case_type);
		return this.getInfo(target_name);
	}

	// Token: 0x06003D8A RID: 15754 RVA: 0x000C3C0C File Offset: 0x000C1E0C
	private string getInfo(string _target_name)
	{
		return base.checkTranslationWithReplace(() => this.getInfoEnglish(_target_name), new Func<string>[]
		{
			new Func<string>(()=>_target_name),
			() => _target_name
		});
	}

	// Token: 0x06003D8B RID: 15755 RVA: 0x0003DE02 File Offset: 0x0003C002
	private string getInfoEnglish(string _data_2)
	{
		return "Welcome to " + _data_2 + "! Please enjoy your stay.";
	}


	// Token: 0x06003D8E RID: 15758 RVA: 0x000277C8 File Offset: 0x000259C8
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, List<RoleData> _suspects)
	{
		base.setInvestigatedOuter(false);
		return _board;
	}


	// Token: 0x17000E73 RID: 3699
	// (get) Token: 0x06003D90 RID: 15760 RVA: 0x0003DE21 File Offset: 0x0003C021
	private string loc_hp_key
	{
		get
		{
			return string.Format("{0} [info_spe]", this.role);
		}
	}

	// Token: 0x06003D91 RID: 15761 RVA: 0x0003DE38 File Offset: 0x0003C038
	private string GetRegion(CaseType _caseregion)
	{
		if (_caseregion == CaseType.CASINO)
		{
			return "The Casino";
		}
		if (_caseregion == CaseType.DOCKS)
		{
			return "The Docks";
		}
		if (_caseregion == CaseType.BACK_ALLEYS)
		{
			return "The Alleys";
		}
		return "The Office";
	}

	// Token: 0x06003D92 RID: 15762 RVA: 0x000C3C78 File Offset: 0x000C1E78
	private string GetRandomFakeRegion(CaseType _caseregion)
	{
		List<CaseType> list = new List<CaseType>();
		list.Add(CaseType.CLOCK);
		list.Add(CaseType.CASINO);
		list.Add(CaseType.DOCKS);
		list.Remove(_caseregion);
		CaseType randomElementFromList = list.getRandomElementFromList(this.random);
		return this.GetRegion(randomElementFromList);
	}

	// Token: 0x06003D93 RID: 15763 RVA: 0x00024F8F File Offset: 0x0002318F
	public override RoleGenerationConstraints getGenerationConstraints()
	{
		return new RoleGenerationConstraints(new RoleGenerationMarkers[1]);
	}

	// Token: 0x17000E74 RID: 3700
	// (get) Token: 0x06003D94 RID: 15764 RVA: 0x0003DC26 File Offset: 0x0003BE26
	public override string credits
	{
		get
		{
			return "5KBird";
        }
    }   
	public override string getUniqueSaveData()
	{
		return "";
	}

}

public class TourGuideFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new TourGuide(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new TourGuide(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new TourGuide(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new TourGuide(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
