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
public class Analyst : RoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "Analyst");

    public Analyst(Random _random) : base(_random) { }

    public Analyst(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Analyst(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Analyst(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) {
		try
		{
			this.parts = _save.unique_data.fromStringCommaSeperate();
		}
		catch (Exception arg)
		{
			Debug.LogError(string.Format("Loading {0} failed!\nData:{1}\nError:{2}", this.role, _save.unique_data, arg));
			this.parts = new List<int>();
		} 
		}
    
    public static Roles roleValue;
    public override Roles role => roleValue;
	
	// Token: 0x17000E5C RID: 3676
	// (get) Token: 0x06003D52 RID: 15698 RVA: 0x0003DB8F File Offset: 0x0003BD8F
	public override string english_name
	{
		get
		{
			return "Analyst";
		}
	}

	// Token: 0x17000E5D RID: 3677
	// (get) Token: 0x06003D53 RID: 15699 RVA: 0x000C3318 File Offset: 0x000C1518
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				TextHelper.whenInvestigated,
				", I ",
				Keywords.ANNOUNCE.toString(),
				" the greatest difference between 2 ",
				TextHelper.evilRoles,
				"' ",
				"addresses".asKeyword(Keywords.ADDRESS),
				"."
			});
		}
	}

	// Token: 0x17000E5E RID: 3678
	// (get) Token: 0x06003D54 RID: 15700 RVA: 0x000C3378 File Offset: 0x000C1578
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, TextHelper.whenIAmLyingOrTainted + " I " + Keywords.ANNOUNCE.toString() + " a difference that is either higher or lower than the true greatest difference."),
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					"If there is less than 2 ",
					TextHelper.evilRoles,
					". Then I ",
					Keywords.ANNOUNCE.toString(),
					": There isn't enough Evil for my analysis."
				})),
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					"If there are ",
					TextHelper.evilRoles,
					" that are at the ",
					TextHelper.addresses,
					" of 2, 5, and 8, I would ",
					Keywords.ANNOUNCE.toString(),
					" 6, since the greatest difference is 8 minus 2."
				}))
			};
		}
	}

	// Token: 0x17000E5F RID: 3679
	// (get) Token: 0x06003D55 RID: 15701 RVA: 0x0001691C File Offset: 0x00014B1C
	public override bool hasInfo
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003D56 RID: 15702 RVA: 0x000C3448 File Offset: 0x000C1648
	public override string generateInfoString(CaseSnapshot _snap)
	{
		List<int> source = (from _e in _snap.board.getRolesInPlay().Values
		where _e.getVisualAlignment() == Alignments.EVIL
		select _e.getAddress()).ToList<int>();
		List<int> source2 = (from _e in _snap.board.getRolesInPlay().Values
		select _e.getAddress()).ToList<int>();
		int num = source.Min();
		this.addressnum1 = num;
		int num2 = source.Max() - num;
		this.addressnum2 = source.Max();
		this.maxaddress = source2.Max();
		if (base.has_bad_info)
		{
			float num3 = (float)this.random.NextDouble() - 0.5f;
			int num4 = (int)(Math.Ceiling(Math.Log((double)(1f / (2f * Math.Abs(num3))), 2.0) + 1.0) * (double)(num3 / Math.Abs(num3)));
			int num5 = source2.Max() - 1;
			int num6 = 1;
			int num7 = num2 + num4;
			if (num7 >= num5)
			{
				num7 = num5;
				if (num7 == num2)
				{
					num7--;
				}
			}
			if (num7 <= num)
			{
				num7 = num6;
				if (num7 == num2)
				{
					num7++;
				}
			}
			this.differencecalc = num7;
			return this.infoString(num7);
		}
		this.parts = source;
		this.differencecalc = num2;
		return this.infoString(num2);
	}

	// Token: 0x06003D57 RID: 15703 RVA: 0x000C35E0 File Offset: 0x000C17E0
	private string infoString(int _dif)
	{
		return base.checkTranslationWithReplace(() => this.getInfoEnglish(_dif.ToString()), new Func<string>[]
		{
			new Func<string>(_dif.ToString)
		});
	}

	// Token: 0x06003D58 RID: 15704 RVA: 0x0003DB96 File Offset: 0x0003BD96
	private string getInfoEnglish(string _data)
	{
		if (_data == "0")
		{
			return "There isn't enough Evil for my analysis.";
		}
		return "The Evils that live furthest away are " + _data + " addresses apart!";
	}

	// Token: 0x06003D59 RID: 15705 RVA: 0x0003DBBB File Offset: 0x0003BDBB
	public RoleData createAndForceSetInfo(int _sum)
	{
		base.info_string = this.infoString(_sum).maybe<string>();
		return this;
	}

	// Token: 0x17000E60 RID: 3680
	// (get) Token: 0x06003D5A RID: 15706 RVA: 0x0003DBD0 File Offset: 0x0003BDD0
	public override bool has_end_info_hover_focus
	{
		get
		{
			return this.differencecalc > 0;
		}
	}

	// Token: 0x06003D5B RID: 15707 RVA: 0x0003DBDB File Offset: 0x0003BDDB
	public override bool checkEndInfoHoverFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && (_occupent.maybe_a.value.getAddress() == this.addressnum1 || _occupent.maybe_a.value.getAddress() == this.addressnum2);
	}

	// Token: 0x06003D5C RID: 15708 RVA: 0x00016890 File Offset: 0x00014A90
	protected override RoleClassifications getStartingClassification()
	{
		return RoleClassifications.INNOCENT;
	}

	// Token: 0x06003D5D RID: 15709 RVA: 0x0003DC19 File Offset: 0x0003BE19
	public override string getUniqueSaveData()
	{
		return this.parts.toStringCommaSeperated();
	}

	// Token: 0x17000E61 RID: 3681
	// (get) Token: 0x06003D5E RID: 15710 RVA: 0x0003DC26 File Offset: 0x0003BE26
	public override string credits
	{
		get
		{
			return "5KBird";
		}
	}

	// Token: 0x06003D5F RID: 15711 RVA: 0x000C3634 File Offset: 0x000C1834
	public override bool checkHoverFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && (_occupent.maybe_a.value.getAddress() - this.differencecalc >= 1 || _occupent.maybe_a.value.getAddress() + this.differencecalc <= this.maxaddress);
	}

	// Token: 0x17000E62 RID: 3682
	// (get) Token: 0x06003D60 RID: 15712 RVA: 0x0003DBD0 File Offset: 0x0003BDD0
	public override bool has_hover_focus
	{
		get
		{
			return this.differencecalc > 0;
		}
	}

	// Token: 0x04001F6B RID: 8043
	private List<int> parts = new List<int>();

	// Token: 0x04001F6C RID: 8044
	private int maxaddress = -1;

	// Token: 0x04001F6D RID: 8045
	private int differencecalc = -1;

	// Token: 0x04001F6E RID: 8046
	private int addressnum1 = -1;

	// Token: 0x04001F6F RID: 8047
	private int addressnum2 = -1;
}
public class AnalystFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Analyst(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Analyst(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Analyst(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Analyst(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
