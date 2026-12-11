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
public class Prankster : RoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "Prankster");

    public Prankster(Random _random) : base(_random) { }

    public Prankster(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Prankster(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Prankster(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) {
		try
		{
			string[] array = _save.unique_data.Split(',', StringSplitOptions.None);
			this.said_role = (Roles)int.Parse(array[0]);
			this.target_role = (Roles)int.Parse(array[1]);
			if (array[2] == "f")
			{
				this.estimated_transformation = new Maybe<ValueTuple<int, Roles>>();
			}
			else
			{
				this.estimated_transformation = new ValueTuple<int, Roles>(int.Parse(array[2]), (Roles)int.Parse(array[3])).maybe<ValueTuple<int, Roles>>();
			}
		}
		catch (Exception arg)
		{
			Debug.LogError(string.Format("Failed to load {0}!\nSave: {1}\nError: {2}", this.role, _save.unique_data, arg));
			this.said_role = (Roles)(-1);
			this.estimated_transformation = new Maybe<ValueTuple<int, Roles>>();
		} }
    
    public static Roles roleValue;
    public override Roles role => roleValue;


	// Token: 0x17000E64 RID: 3684
	// (get) Token: 0x06003D6B RID: 15723 RVA: 0x0003DC89 File Offset: 0x0003BE89
	public override string english_name
	{
		get
		{
			return "Prankster";
		}
	}

	// Token: 0x17000E65 RID: 3685
	// (get) Token: 0x06003D6C RID: 15724 RVA: 0x000C377C File Offset: 0x000C197C
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"I ",
				Keywords.TAINT.toString(),
				" a random ",
				RoleClassifications.UNDERLING.toString(),
				". I ",
				Keywords.ANNOUNCE.toString(),
				" the role of that ",
				RoleClassifications.UNDERLING.toString(),
				"."
			});
		}
	}

	// Token: 0x17000E66 RID: 3686
	// (get) Token: 0x06003D6D RID: 15725 RVA: 0x0001691C File Offset: 0x00014B1C
	public override bool hasInfo
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003D6E RID: 15726 RVA: 0x000C37E4 File Offset: 0x000C19E4
	public override string generateInfoString(CaseSnapshot _snap)
	{
		if (!base.has_bad_info)
		{
			return this.englishInfo(this.target_role.toString());
		}
		List<RoleData> list = (from _e in _snap.board.getRolesNotInPlay(_snap.true_suspect_list)
		where _e.role.getClassificationFromRoleType() == RoleClassifications.UNDERLING
		select _e).ToList<RoleData>();
		if (list.Count == 0)
		{
			return this.englishNoInfo();
		}
		RoleData randomElementFromList = list.getRandomElementFromList(this.random);
		return this.englishInfo(randomElementFromList.role.toString());
	}

	// Token: 0x06003D6F RID: 15727 RVA: 0x000C3874 File Offset: 0x000C1A74
	public override string getUniqueSaveData()
	{
		return string.Format("{0},{1},{2}", (int)this.said_role, (int)this.target_role, this.estimated_transformation.is_some ? string.Format("{0},{1}", this.estimated_transformation.value.Item1, (int)this.estimated_transformation.value.Item2) : "f");
	}

	// Token: 0x06003D70 RID: 15728 RVA: 0x0003DC90 File Offset: 0x0003BE90
	public override string getTruthString()
	{
		return ((this.target_address == -1) ? "" : (TextHelper.taintedOneLocalised(this.target_address) + "\n")) + base.getTruthString();
	}

	// Token: 0x17000E67 RID: 3687
	// (get) Token: 0x06003D71 RID: 15729 RVA: 0x0003DCC2 File Offset: 0x0003BEC2
	public override bool has_truth_hover_focus
	{
		get
		{
			return this.target_role != role;
		}
	}

	// Token: 0x06003D72 RID: 15730 RVA: 0x0003DCD4 File Offset: 0x0003BED4
	public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && _occupent.maybe_a.value.getAddress() == this.target_address;
	}

	// Token: 0x06003D73 RID: 15731 RVA: 0x000C38EC File Offset: 0x000C1AEC
	public override RoleGenerationConstraints getGenerationConstraints()
	{
		return new RoleGenerationConstraints(new List<AdvancedGenerationConstraint>
		{
			new AvoidInPlayRoleGC(DisguiseConstraintType.NEVER_IGNORE, new Roles[]
			{
				GuiltyClient.roleValue
			})
		});
	}

	// Token: 0x17000E68 RID: 3688
	// (get) Token: 0x06003D74 RID: 15732 RVA: 0x000C3920 File Offset: 0x000C1B20
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					"Certain  ",
					TextHelper.underlingRoles,
					" will still function when ",
					TextHelper.tainted,
					", like those who ",
					Keywords.TRANSFORM.toString(),
					"."
				})),
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, string.Concat(new string[]
				{
					TextHelper.whenIAmLyingOrTainted,
					", I will not ",
					Keywords.TAINT.toString(),
					", and I will ",
					Keywords.ANNOUNCE.toString(),
					" a ",
					Keywords.NOT_IN_PLAY.toString(),
					" ",
					RoleClassifications.UNDERLING.toString(),
					"."
				})),
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, string.Concat(new string[]
				{
					TextHelper.whenIAmLyingOrTainted,
					" and there isn't any ",
					Keywords.NOT_IN_PLAY.toString(),
					" ",
					TextHelper.underlings,
					", then I ",
					Keywords.ANNOUNCE.toString(),
					": 'My pranking days are over :|' "
				}))
			};
		}
	}

	// Token: 0x06003D75 RID: 15733 RVA: 0x0003DCF8 File Offset: 0x0003BEF8
	private string englishInfo(string _d1)
	{
		return "I pulled a prank on the " + _d1 + " >:)";
	}

	// Token: 0x06003D76 RID: 15734 RVA: 0x0003DD0A File Offset: 0x0003BF0A
	private string englishNoInfo()
	{
		return "My pranking days are over :|";
	}

	// Token: 0x06003D77 RID: 15735 RVA: 0x000C3A58 File Offset: 0x000C1C58
	public override bool checkHoverFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && _occupent.maybe_a.value.getIsInvestigated() && !_occupent.maybe_a.value.getIsObscured() && _occupent.maybe_a.value.getVisualAppearance() == this.target_role;
	}

	// Token: 0x17000E69 RID: 3689
	// (get) Token: 0x06003D78 RID: 15736 RVA: 0x0003DC26 File Offset: 0x0003BE26
	public override string credits
	{
		get
		{
			return "5KBird";
		}
	}

	// Token: 0x17000E6A RID: 3690
	// (get) Token: 0x06003D79 RID: 15737 RVA: 0x0003DD11 File Offset: 0x0003BF11
	public override bool has_hover_focus
	{
		get
		{
			return this.target_role > (Roles)0;
		}
	}

	// Token: 0x17000E6B RID: 3691
	// (get) Token: 0x06003D7A RID: 15738 RVA: 0x0003DD1C File Offset: 0x0003BF1C
	private string loc_no_info_key
	{
		get
		{
			return string.Format("{0} [info_no]", this.role);
		}
	}

	// Token: 0x06003D7B RID: 15739 RVA: 0x000C3AAC File Offset: 0x000C1CAC
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, List<RoleData> _suspects)
	{
		if (base.has_bad_info || base.tainted)
		{
			return _board;
		}
		List<RoleData> rolesInPlayOfClass = _board.getRolesInPlayOfClass(new RoleClassifications[]
		{
			RoleClassifications.UNDERLING
		});
		if (rolesInPlayOfClass.Count == 0)
		{
			return _board;
		}
		RoleData randomElementFromList = rolesInPlayOfClass.getRandomElementFromList(this.random);
		randomElementFromList.setTainted(true);
		this.target_address = randomElementFromList.getAddress();
		this.target_role = randomElementFromList.role;
		return base.onRoundStartAction(_board, _payload, _suspects);
	}

	// Token: 0x17000E6C RID: 3692
	// (get) Token: 0x06003D7C RID: 15740 RVA: 0x0003DD33 File Offset: 0x0003BF33
	public override int execution_order
	{
		get
		{
			return CaseHelper.LAST_TRAITOR;
		}
	}

	// Token: 0x04001F76 RID: 8054
	private Roles said_role = (Roles)(-1);

	// Token: 0x04001F77 RID: 8055
	private Maybe<ValueTuple<int, Roles>> estimated_transformation = new Maybe<ValueTuple<int, Roles>>();

	// Token: 0x04001F78 RID: 8056
	private int target_address = -1;

	// Token: 0x04001F79 RID: 8057
	private Roles target_role = roleValue;

}
public class PranksterFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Prankster(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Prankster(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Prankster(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Prankster(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
