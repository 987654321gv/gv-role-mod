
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
public class Hypnotist : RoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "Hypnotist");

    public Hypnotist(Random _random) : base(_random) { }

    public Hypnotist(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Hypnotist(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Hypnotist(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { 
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
			return "Hypnotist";
		}
	}

	// Token: 0x17000E78 RID: 3704
	// (get) Token: 0x06003DC4 RID: 15812 RVA: 0x000C4468 File Offset: 0x000C2668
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
				". I turn them ",
				Alignments.GOOD.toString(),
				" and ",
				Keywords.REVEAL.toString(),
				" them. ",
				TextHelper.iLieAndPretendSuspected
			});
		}
	}

	// Token: 0x17000E79 RID: 3705
	// (get) Token: 0x06003DC5 RID: 15813 RVA: 0x0001691C File Offset: 0x00014B1C
	public override bool hasInfo
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003DC6 RID: 15814 RVA: 0x0002723B File Offset: 0x0002543B
	public override string generateInfoString(CaseSnapshot _snap)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003DC7 RID: 15815 RVA: 0x000C44EC File Offset: 0x000C26EC
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, List<RoleData> _suspects)
	{
		if (!base.is_true_self)
		{
			return _board;
		}
		List<RoleData> list = (from _r in _board.getRolesInPlay().Values
		where _r.getTrueClassification() == RoleClassifications.UNDERLING
		select _r).ToList<RoleData>();
		if (list.Count == 0)
		{
			return _board;
		}
		RoleData randomElementFromList = list.getRandomElementFromList(this.random);
		if (randomElementFromList.role == Hypnotist.roleValue)
		{
			list.Remove(randomElementFromList);
			randomElementFromList = list.getRandomElementFromList(this.random);
		}
		randomElementFromList.setAlignment(Alignments.GOOD);
		randomElementFromList.setDisguise(new Maybe<RoleData>(), false);
		this.target_address = randomElementFromList.getAddress();
		this.target_role = randomElementFromList.role;
		return base.onRoundStartAction(_board, _payload, _suspects);
	}

	// Token: 0x06003DC8 RID: 15816 RVA: 0x000C45A8 File Offset: 0x000C27A8
	public override string getUniqueSaveData()
	{
		return string.Format("{0},{1}", (int)this.said_role, this.estimated_transformation.is_some ? string.Format("{0},{1}", this.estimated_transformation.value.Item1, (int)this.estimated_transformation.value.Item2) : "f");
	}

	// Token: 0x06003DC9 RID: 15817 RVA: 0x000C4614 File Offset: 0x000C2814
	public override string getTruthString()
	{
		return ((this.target_address == -1) ? "" : (TextHelper.transformedLocalised(this.target_address, this.target_role) + " and made them " + Alignments.GOOD.toString() + ".\n")) + base.getTruthString();
	}

	// Token: 0x17000E7A RID: 3706
	// (get) Token: 0x06003DCA RID: 15818 RVA: 0x0003DFAA File Offset: 0x0003C1AA
	public override bool has_truth_hover_focus
	{
		get
		{
			return this.target_address > 0;
		}
	}

	// Token: 0x06003DCB RID: 15819 RVA: 0x0003DFB5 File Offset: 0x0003C1B5
	public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && _occupent.maybe_a.value.getAddress() == this.target_address;
	}

	// Token: 0x06003DCC RID: 15820 RVA: 0x000C4664 File Offset: 0x000C2864
	public override RoleGenerationConstraints getGenerationConstraints()
	{
		return new RoleGenerationConstraints(new List<AdvancedGenerationConstraint>
		{
			new TransformToClassPositionedWithBlacklist(this.role, RoleClassifications.INNOCENT, RoleClassifications.UNDERLING, GCPositionPatches.ALL_POSITIONS, new List<Roles>
			{
				Hypnotist.roleValue,
				Roles.BAD_COP
			}),
			new SuspectRequireRoleGC(RoleClassifications.UNDERLING, 3, false, true),
			//new AvoidInPlayRoleGC(DisguiseConstraintType.ALWAYS_IGNORE, new Roles[]
			//{
			//	Silent.roleValue
			//}),
			new AvoidSuspectRoleGC(new Roles[]
			{
				Roles.BARKEEP,
				Roles.DIRECTOR
			})
		});
	}

	// Token: 0x17000E7B RID: 3707
	// (get) Token: 0x06003DCD RID: 15821 RVA: 0x000C46EC File Offset: 0x000C28EC
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					"I may ",
					Keywords.REVEAL.toString(),
					" a ",
					Keywords.ROLE.toString(),
					" that is not ",
					TextHelper.pretending,
					"."
				})),
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, string.Concat(new string[]
				{
					"I ",
					Keywords.TRANSFORM.toString(),
					" a ",
					Keywords.ROLE.toString(),
					" even if I am ",
					TextHelper.tainted,
					"."
				}))
			};
		}
	}

	// Token: 0x06003DCE RID: 15822 RVA: 0x0003DFD9 File Offset: 0x0003C1D9
	private string englishInfo(string _d1)
	{
		return "I talked to the " + _d1 + ".";
	}

	// Token: 0x06003DCF RID: 15823 RVA: 0x000223A3 File Offset: 0x000205A3
	private string englishNoInfo()
	{
		return "I've spoken with no one.";
	}

	// Token: 0x06003DD0 RID: 15824 RVA: 0x000C47A4 File Offset: 0x000C29A4
	public override bool checkHoverFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && _occupent.maybe_a.value.getIsInvestigated() && !_occupent.maybe_a.value.getIsObscured() && _occupent.maybe_a.value.getVisualAppearance() == this.said_role;
	}

	// Token: 0x17000E7C RID: 3708
	// (get) Token: 0x06003DD1 RID: 15825 RVA: 0x0003DC26 File Offset: 0x0003BE26
	public override string credits
	{
		get
		{
			return "5KBird";
		}
	}

	// Token: 0x17000E7D RID: 3709
	// (get) Token: 0x06003DD2 RID: 15826 RVA: 0x0003DFEB File Offset: 0x0003C1EB
	public override bool has_hover_focus
	{
		get
		{
			return this.said_role != (Roles)(-1);
		}
	}

	// Token: 0x17000E7E RID: 3710
	// (get) Token: 0x06003DD3 RID: 15827 RVA: 0x0003DD1C File Offset: 0x0003BF1C
	private string loc_no_info_key
	{
		get
		{
			return string.Format("{0} [info_no]", this.role);
		}
	}

	// Token: 0x06003DD4 RID: 15828 RVA: 0x00020BAC File Offset: 0x0001EDAC
	protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref)
	{
		return CaseHelper.getGoodDisguise(DisguiseTarget.SUSPECTED);
	}

	// Token: 0x04001F9E RID: 8094
	private Roles said_role = (Roles)(-1);

	// Token: 0x04001F9F RID: 8095
	private Maybe<ValueTuple<int, Roles>> estimated_transformation = new Maybe<ValueTuple<int, Roles>>();

	// Token: 0x04001FA0 RID: 8096
	private int target_address = -1;

	// Token: 0x04001FA1 RID: 8097
	private Roles target_role = Hypnotist.roleValue;
}
public class HypnotistFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Hypnotist(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Hypnotist(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Hypnotist(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Hypnotist(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
