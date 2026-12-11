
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
public class KnowItAll : RoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "KnowItAll");

    public KnowItAll(Random _random) : base(_random) { }

    public KnowItAll(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public KnowItAll(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public KnowItAll(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { 
		try
		{
			string[] array = _save.unique_data.Split('#', StringSplitOptions.None);
			this.copyTarget = int.Parse(array[0]);
			this.killed_targets = array[1].fromStringCommaSeperate();
		}
		catch (Exception arg)
		{
			Debug.LogError(string.Format("Problem loading role {0}! ({1}) Error: {2}", this.role, _save.unique_data, arg));
			this.copyTarget = -1;
			this.killed_targets = new List<int>();
		} }

    public static Roles roleValue;
    public override Roles role => roleValue;

    
public override string english_name
	{
		get
		{
			return "Know It All";
		}
	}

	// Token: 0x17000F03 RID: 3843
	// (get) Token: 0x06003F48 RID: 16200 RVA: 0x000C77F4 File Offset: 0x000C59F4
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"I ",
				Keywords.PRETEND.toString(),
				" to be the ",
				Alignments.GOOD.toString(),
				" ",
				Keywords.APPEARANCE.toString(),
				" of a ",
				TextHelper.lyingOrTainted,
				" ",
				Keywords.ROLE.toString(),
				"."
			});
		}
	}

	// Token: 0x17000F04 RID: 3844
	// (get) Token: 0x06003F49 RID: 16201 RVA: 0x00023E20 File Offset: 0x00022020
	public override int execution_order
	{
		get
		{
			return CaseHelper.LAST_IN_ORDER;
		}
	}

	// Token: 0x17000F05 RID: 3845
	// (get) Token: 0x06003F4A RID: 16202 RVA: 0x000C7870 File Offset: 0x000C5A70
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, TextHelper.whenIAmTainted + " I will " + Keywords.LIE.toString() + " but will not otherwise change my behaviour."),
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					"If there are no ",
					TextHelper.lyingOrTainted,
					" ",
					TextHelper.roles,
					", I will not ",
					Keywords.PRETEND.toString(),
					"."
				}))
			};
		}
	}

	// Token: 0x17000F06 RID: 3846
	// (get) Token: 0x06003F4B RID: 16203 RVA: 0x00029AA0 File Offset: 0x00027CA0
	public override string credits
	{
		get
		{
			return "Wingidon";
		}
	}

	// Token: 0x17000F07 RID: 3847
	// (get) Token: 0x06003F4C RID: 16204 RVA: 0x00016890 File Offset: 0x00014A90
	public override bool hasInfo
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003F4D RID: 16205 RVA: 0x0002723B File Offset: 0x0002543B
	public override string generateInfoString(CaseSnapshot _snap)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003F4E RID: 16206 RVA: 0x0003EF13 File Offset: 0x0003D113
	public override string getUniqueSaveData()
	{
		return this.copyTarget.ToString() + "#" + this.killed_targets.toStringCommaSeperated();
	}

	// Token: 0x06003F4F RID: 16207 RVA: 0x0003EF35 File Offset: 0x0003D135
	public override string getTruthString()
	{
		if (this.copyTarget == -1)
		{
			return base.getTruthString();
		}
		return string.Format("I copied #{0}'s appearance.\n{1}", this.copyTarget, base.getTruthString());
	}

	// Token: 0x17000F08 RID: 3848
	// (get) Token: 0x06003F50 RID: 16208 RVA: 0x0003EF62 File Offset: 0x0003D162
	public override bool has_truth_hover_focus
	{
		get
		{
			return this.copyTarget != -1;
		}
	}

	// Token: 0x06003F51 RID: 16209 RVA: 0x0003EF70 File Offset: 0x0003D170
	public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && this.copyTarget == _occupent.maybe_a.value.getAddress();
	}

	// Token: 0x06003F52 RID: 16210 RVA: 0x000C78FC File Offset: 0x000C5AFC
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, List<RoleData> _suspects)
	{
		List<RoleData> list = (from _r in _board.getRolesInPlay().Values
		where _r.getIsLyingOrTainted() && _r.getVisualAppearance().getAlignmentFromRoleType() == Alignments.GOOD
		select _r).ToList<RoleData>();
		if (list.Count == 0)
		{
			return _board;
		}
		RoleData randomElementFromList = list.getRandomElementFromList(this.random);
		this.copyTarget = randomElementFromList.getAddress();
		RoleData obj = randomElementFromList.getVisualAppearance().createRole(base.address, base.board_position, this.random, this.maybe<RoleData>(),getSpecialFlagStates());
		base.setDisguise(obj.maybe<RoleData>(), false);
		return _board.registerRoleChange(base.board_position, this);
	}

	// Token: 0x17000F09 RID: 3849
	// (get) Token: 0x06003F53 RID: 16211 RVA: 0x00016890 File Offset: 0x00014A90
	public override bool can_be_disguise
	{
		get
		{
			return false;
		}
	}

	// Token: 0x04001FFB RID: 8187
	private int copyTarget = -1;

	// Token: 0x04001FFC RID: 8188
	private const int kill_hour = 12;

	// Token: 0x04001FFD RID: 8189
	private List<int> killed_targets = new List<int>();
}
public class KnowItAllFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new KnowItAll(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new KnowItAll(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new KnowItAll(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new KnowItAll(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
