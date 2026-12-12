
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
public class Silent : RoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "Silent");

    public Silent(Random _random) : base(_random) { }

    public Silent(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Silent(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Silent(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { 
		try
		{
			string[] array = _save.unique_data.Split(',', StringSplitOptions.None);
			this.said_role = (Roles)int.Parse(array[0]);
			if (array[1] == "f")
			{
				this.estimated_transformation = new Maybe<ValueTuple<int, Roles>>();
			}
			else
			{
				this.estimated_transformation = new ValueTuple<int, Roles>(int.Parse(array[1]), (Roles)int.Parse(array[2])).maybe<ValueTuple<int, Roles>>();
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

    
public override string english_name
	{
		get
		{
			return "Silent";
		}
	}

	// Token: 0x17000E81 RID: 3713
	// (get) Token: 0x06003DDF RID: 15839 RVA: 0x000C48F4 File Offset: 0x000C2AF4
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"I ",
				Keywords.TRANSFORM.toString(),
				" an ",
				RoleClassifications.INNOCENT.toString(),
				" into an ",
				RoleClassifications.UNDERLING.toString(),
				". ",
				TextHelper.iLieAndPretendNotInPlay,
				". When I am ",
				TextHelper.arrested,
				", I ",
				Keywords.REVEAL.toString(),
				" as a ",
				Keywords.NOT_IN_PLAY.toString(),
				" ",
				RoleClassifications.UNDERLING.toString(),
				". "
			});
		}
	}

	// Token: 0x17000E82 RID: 3714
	// (get) Token: 0x06003DE0 RID: 15840 RVA: 0x0001691C File Offset: 0x00014B1C
	public override bool hasInfo
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003DE1 RID: 15841 RVA: 0x0002723B File Offset: 0x0002543B
	public override string generateInfoString(CaseSnapshot _snap)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003DE2 RID: 15842 RVA: 0x000C49AC File Offset: 0x000C2BAC
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, List<RoleData> _suspects)
	{
		if (!base.is_true_self)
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
		this.target_address = randomElementFromList.getAddress();
		this.target_role = randomElementFromList.role;
		List<Roles> list = (from _e in _board.getRolesNotInPlay(_suspects)
		where _e.getVisualClassification() == RoleClassifications.UNDERLING
		select _e.role).ToList<Roles>();
		if (list.Count > 0)
		{
			this.role_reveal_as = list.getRandomElementFromList(this.random);
		}
		return _board;
	}

	// Token: 0x06003DE3 RID: 15843 RVA: 0x000C4A74 File Offset: 0x000C2C74
	public override string getUniqueSaveData()
	{
		return string.Format("{0},{1}", (int)this.said_role, this.estimated_transformation.is_some ? string.Format("{0},{1}", this.estimated_transformation.value.Item1, (int)this.estimated_transformation.value.Item2) : "f");
	}

	// Token: 0x06003DE4 RID: 15844 RVA: 0x000C4AE0 File Offset: 0x000C2CE0
	public override string getTruthString()
	{
		return ((this.target_address == -1) ? "" : (TextHelper.transformedLocalised(this.target_address, this.target_role) + " and I revealed as the " + this.role_reveal_as.toString() + ".\n")) + base.getTruthString();
	}

	// Token: 0x17000E83 RID: 3715
	// (get) Token: 0x06003DE5 RID: 15845 RVA: 0x0003E066 File Offset: 0x0003C266
	public override bool has_truth_hover_focus
	{
		get
		{
			return this.target_address > 0;
		}
	}

	// Token: 0x06003DE6 RID: 15846 RVA: 0x0003E071 File Offset: 0x0003C271
	public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && _occupent.maybe_a.value.getAddress() == this.target_address;
	}

	// Token: 0x06003DE7 RID: 15847 RVA: 0x000C4B34 File Offset: 0x000C2D34
	public override RoleGenerationConstraints getGenerationConstraints()
	{
		return new RoleGenerationConstraints(new List<AdvancedGenerationConstraint>
		{
			new TransformToClassPositionedWithBlacklist(this.role, RoleClassifications.INNOCENT, RoleClassifications.UNDERLING, GCPositionPatches.ALL_POSITIONS, new List<Roles>
			{
				Hypnotist.roleValue
			}),
			new SuspectRequireRoleGC(RoleClassifications.UNDERLING, 6, false, true),
			new AvoidInPlayRoleGC(DisguiseConstraintType.ALWAYS_IGNORE, new Roles[]
			{
				Hypnotist.roleValue
			}),
			new AvoidSuspectRoleGC(new Roles[]
			{
				Roles.BARKEEP,
				Roles.DIRECTOR
			})
		});
	}

	// Token: 0x17000E84 RID: 3716
	// (get) Token: 0x06003DE8 RID: 15848 RVA: 0x000C4BBC File Offset: 0x000C2DBC
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					"I add ",
					TextHelper.underlings,
					" to the ",
					Keywords.SUSPECT_LIST.toString(),
					"."
				}))
			};
		}
	}

	// Token: 0x06003DE9 RID: 15849 RVA: 0x0003DFD9 File Offset: 0x0003C1D9
	private string englishInfo(string _d1)
	{
		return "I talked to the " + _d1 + ".";
	}

	// Token: 0x06003DEA RID: 15850 RVA: 0x000223A3 File Offset: 0x000205A3
	private string englishNoInfo()
	{
		return "I've spoken with no one.";
	}

	// Token: 0x06003DEB RID: 15851 RVA: 0x000C4C10 File Offset: 0x000C2E10
	public override bool checkHoverFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && _occupent.maybe_a.value.getIsInvestigated() && !_occupent.maybe_a.value.getIsObscured() && _occupent.maybe_a.value.getVisualAppearance() == this.said_role;
	}

	// Token: 0x17000E85 RID: 3717
	// (get) Token: 0x06003DEC RID: 15852 RVA: 0x0003DC26 File Offset: 0x0003BE26
	public override string credits
	{
		get
		{
			return "5KBird";
		}
	}

	// Token: 0x17000E86 RID: 3718
	// (get) Token: 0x06003DED RID: 15853 RVA: 0x0003E095 File Offset: 0x0003C295
	public override bool has_hover_focus
	{
		get
		{
			return this.said_role != (Roles)(-1);
		}
	}

	// Token: 0x17000E87 RID: 3719
	// (get) Token: 0x06003DEE RID: 15854 RVA: 0x0003DD1C File Offset: 0x0003BF1C
	private string loc_no_info_key
	{
		get
		{
			return string.Format("{0} [info_no]", this.role);
		}
	}

	// Token: 0x06003DEF RID: 15855 RVA: 0x0002288F File Offset: 0x00020A8F
	protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref)
	{
		return CaseHelper.getGoodDisguise(DisguiseTarget.NOT_IN_PLAY);
	}

	// Token: 0x17000E88 RID: 3720
	// (get) Token: 0x06003DF0 RID: 15856 RVA: 0x0003E0A3 File Offset: 0x0003C2A3
	public override Roles reveal_as
	{
		get
		{
			return this.role_reveal_as;
		}
	}

	// Token: 0x04001FA6 RID: 8102
	private Roles said_role = (Roles)(-1);

	// Token: 0x04001FA7 RID: 8103
	private Maybe<ValueTuple<int, Roles>> estimated_transformation = new Maybe<ValueTuple<int, Roles>>();

	// Token: 0x04001FA8 RID: 8104
	private int target_address = -1;

	// Token: 0x04001FA9 RID: 8105
	private Roles target_role = Silent.roleValue;

	// Token: 0x04001FAA RID: 8106
	private Roles role_reveal_as = Silent.roleValue;
}
public class SilentFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Silent(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Silent(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Silent(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Silent(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
