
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
public class Ranger : RoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "Ranger");

    public Ranger(Random _random) : base(_random) { }

    public Ranger(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Ranger(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Ranger(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { this.last_said = RoleHelper.tryLoadSingleValueFromUniqueData(this.role, _save, -1); }

    public static Roles roleValue;
    public override Roles role => roleValue;

    

	// Token: 0x17000E91 RID: 3729
	// (get) Token: 0x06003E11 RID: 15889 RVA: 0x0003E226 File Offset: 0x0003C426
	public override string english_name
	{
		get
		{
			return "Ranger";
		}
	}

	// Token: 0x17000E92 RID: 3730
	// (get) Token: 0x06003E12 RID: 15890 RVA: 0x000C4E5C File Offset: 0x000C305C
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"When ",
				TextHelper.investigated,
				", I ",
				Keywords.ANNOUNCE.toString(),
				" how many ",
				Keywords.STEPS.toString(),
				" I'd need to take to reach the furthest ",
				TextHelper.evilRole,
				" away from me."
			});
		}
	}

	// Token: 0x17000E93 RID: 3731
	// (get) Token: 0x06003E13 RID: 15891 RVA: 0x000C4EB4 File Offset: 0x000C30B4
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, TextHelper.whenIAmLyingOrTainted + ", I " + Keywords.ANNOUNCE.toString() + " a random value between 1 and 6 that is incorrect."),
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, "I do not check myself when looking for evil roles."),
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, "If I find no evil, \"There is no evil in my sights.\"")
			};
		}
	}

	// Token: 0x17000E94 RID: 3732
	// (get) Token: 0x06003E14 RID: 15892 RVA: 0x0001691C File Offset: 0x00014B1C
	public override bool hasInfo
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003E15 RID: 15893 RVA: 0x000C4F10 File Offset: 0x000C3110
	public override string generateInfoString(CaseSnapshot _snap)
	{
		int num = _snap.address_occupents.Where(delegate(KeyValuePair<int, RoleData> _r)
		{
			KeyValuePair<int, RoleData> keyValuePair = _r;
			return keyValuePair.Value.getVisualAlignment() == Alignments.EVIL;
		}).Aggregate(0, (int _a, KeyValuePair<int, RoleData> _r) => Mathf.Max(_a, _r.Value.getBoardPosition().cardinalDistance(base.board_position)));
		if (base.has_bad_info)
		{
			base.board_position.isInnerPositionOnGrid(base.case_ref.board_size);
			List<int> list = new List<int>();
			if (num != 1)
			{
				list.Add(1);
			}
			if (num != 2)
			{
				list.Add(2);
				list.Add(2);
			}
			if (num != 3)
			{
				list.Add(3);
				list.Add(3);
				list.Add(3);
				list.Add(3);
			}
			if (num != 4)
			{
				list.Add(4);
				list.Add(4);
				list.Add(4);
			}
			if (num != 5)
			{
				list.Add(5);
				list.Add(5);
			}
			if (num != 6)
			{
				list.Add(6);
			}
			num = list.getRandomElementFromList(this.random);
		}
		this.last_said = num;
		return this.englishInfo(num.ToString());
	}

	// Token: 0x06003E16 RID: 15894 RVA: 0x000C5018 File Offset: 0x000C3218
	private string englishInfo(string _data)
	{
		if (_data == "-1" || _data == "0")
		{
			return "There is no evil in my sights.";
		}
		if (_data == "1")
		{
			return "I am aiming " + _data + " step away.";
		}
		return "I am aiming " + _data + " steps away.";
	}

	// Token: 0x17000E95 RID: 3733
	// (get) Token: 0x06003E17 RID: 15895 RVA: 0x0001691C File Offset: 0x00014B1C
	public override bool has_hover_focus
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003E18 RID: 15896 RVA: 0x0003E22D File Offset: 0x0003C42D
	public override bool checkHoverFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _position.cardinalDistance(base.board_position) == this.last_said && _occupent.is_a;
	}

	// Token: 0x06003E19 RID: 15897 RVA: 0x0003E24B File Offset: 0x0003C44B
	public override string getUniqueSaveData()
	{
		return string.Format("{0}", this.last_said);
	}

	// Token: 0x17000E96 RID: 3734
	// (get) Token: 0x06003E1A RID: 15898 RVA: 0x00029AA0 File Offset: 0x00027CA0
	public override string credits
	{
		get
		{
			return "Wingidon";
		}
	}

	// Token: 0x04001FB9 RID: 8121
	private int last_said = -1;
}
public class RangerFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Ranger(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Ranger(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Ranger(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Ranger(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
