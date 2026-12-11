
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
public class Bodyswapper : RoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "Bodyswapper");

    public Bodyswapper(Random _random) : base(_random) { }

    public Bodyswapper(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Bodyswapper(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Bodyswapper(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { 
		try
		{
			string[] array = _save.unique_data.Split(",", StringSplitOptions.None);
			this.copyTarget = int.Parse(array[0]);
			this.original_appearance = (Roles)int.Parse(array[1]);
		}
		catch (Exception arg)
		{
			Debug.LogError(string.Format("Problem loading role {0}! ({1}) Error: {2}", this.role, _save.unique_data, arg));
			this.copyTarget = -1;
			this.original_appearance = roleValue;
		} }

    public static Roles roleValue;
    public override Roles role => roleValue;

    // Token: 0x17000F11 RID: 3857
	// (get) Token: 0x06003F69 RID: 16233 RVA: 0x0003EFEE File Offset: 0x0003D1EE
	public override string english_name
	{
		get
		{
			return "Bodyswapper";
		}
	}

	// Token: 0x17000F12 RID: 3858
	// (get) Token: 0x06003F6A RID: 16234 RVA: 0x000C7CA8 File Offset: 0x000C5EA8
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"I pick an ",
				RoleClassifications.INNOCENT.toString(),
				" ",
				Keywords.TARGET.toString(),
				". I ",
				Keywords.LIE.toString(),
				" and swap ",
				"appearances".asKeyword(Keywords.APPEARANCE),
				" with my ",
				Keywords.TARGET.toString(),
				".\nMy ",
				Keywords.APPEARANCE.toString(),
				" will ",
				Keywords.ANNOUNCE.toString(),
				" the ",
				Keywords.ROLE.toString(),
				" of my ",
				Keywords.TARGET.toString(),
				"."
			});
		}
	}

	// Token: 0x17000F13 RID: 3859
	// (get) Token: 0x06003F6B RID: 16235 RVA: 0x00023E20 File Offset: 0x00022020
	public override int execution_order
	{
		get
		{
			return CaseHelper.LAST_IN_ORDER;
		}
	}

	// Token: 0x17000F14 RID: 3860
	// (get) Token: 0x06003F6C RID: 16236 RVA: 0x000C7D7C File Offset: 0x000C5F7C
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, string.Concat(new string[]
				{
					TextHelper.whenIAmTainted,
					" I will not swap ",
					"appearances".asKeyword(Keywords.APPEARANCE),
					" with my ",
					Keywords.TARGET.toString(),
					"."
				})),
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					"Roles".asKeyword(Keywords.ROLE),
					" that ",
					Keywords.PRETEND.toString(),
					" to be me will not swap ",
					"appearances".asKeyword(Keywords.APPEARANCE),
					" with their ",
					Keywords.TARGET.toString(),
					" even if ",
					Keywords.TRUTHFUL.toString(),
					"."
				}))
			};
		}
	}

	// Token: 0x17000F15 RID: 3861
	// (get) Token: 0x06003F6D RID: 16237 RVA: 0x0003EFF5 File Offset: 0x0003D1F5
	public override string credits
	{
		get
		{
			return "I am Imprest";
		}
	}

	// Token: 0x17000F16 RID: 3862
	// (get) Token: 0x06003F6E RID: 16238 RVA: 0x0001691C File Offset: 0x00014B1C
	public override bool hasInfo
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003F6F RID: 16239 RVA: 0x0003EFFC File Offset: 0x0003D1FC
	public override string generateInfoString(CaseSnapshot _snap)
	{
		return "I'm a " + this.original_appearance.toString() + " I swear!";
	}

	// Token: 0x06003F70 RID: 16240 RVA: 0x000C7E60 File Offset: 0x000C6060
	public override string getUniqueSaveData()
	{
		string format = "{0},{1}";
		object arg = this.copyTarget.ToString();
		int num = (int)this.original_appearance;
		return string.Format(format, arg, num.ToString());
	}

	// Token: 0x06003F71 RID: 16241 RVA: 0x0003F018 File Offset: 0x0003D218
	public override string getTruthString()
	{
		if (this.copyTarget == -1 || !base.is_true_self)
		{
			return base.getTruthString();
		}
		return string.Format("I swapped appearances with #{0}.\n{1}", this.copyTarget, base.getTruthString());
	}

	// Token: 0x17000F17 RID: 3863
	// (get) Token: 0x06003F72 RID: 16242 RVA: 0x0003F04D File Offset: 0x0003D24D
	public override bool has_truth_hover_focus
	{
		get
		{
			return this.copyTarget != -1;
		}
	}

	// Token: 0x06003F73 RID: 16243 RVA: 0x0003F05B File Offset: 0x0003D25B
	public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && this.copyTarget == _occupent.maybe_a.value.getAddress();
	}

	// Token: 0x06003F74 RID: 16244 RVA: 0x000C7E90 File Offset: 0x000C6090
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, List<RoleData> _suspects)
	{
		List<RoleData> list = (from _r in _board.getRolesInPlay().Values
		where _r.getVisualClassification() == RoleClassifications.INNOCENT
		select _r).ToList<RoleData>();
		if (list.Count == 0)
		{
			return _board;
		}
		RoleData randomElementFromList = list.getRandomElementFromList(this.random);
		this.copyTarget = randomElementFromList.getAddress();
		if (!base.is_true_self || base.tainted)
		{
			if (this.original_appearance == Bodyswapper.roleValue)
			{
				this.original_appearance = _board.getRolesInPlay()[this.copyTarget].role;
			}
			return _board;
		}
		RoleData obj = randomElementFromList.getVisualAppearance().createRole(base.address, base.board_position, this.random, this.maybe<RoleData>(),getSpecialFlagStates());
		base.setDisguise(obj.maybe<RoleData>(), false);
		RoleData roleData = this.role.createRole(this.copyTarget, randomElementFromList.getBoardPosition(), this.random, randomElementFromList.maybe<RoleData>(),getSpecialFlagStates());
		Bodyswapper bodyswapper = roleData as Bodyswapper;
		if (bodyswapper != null)
		{
			bodyswapper.original_appearance = randomElementFromList.role;
		}
		randomElementFromList.setDisguise(roleData.maybe<RoleData>(), false);
		randomElementFromList.setForcedDisguised(true);
		return _board.registerRoleChange(base.board_position, this);
	}

	// Token: 0x06003F75 RID: 16245 RVA: 0x0001691C File Offset: 0x00014B1C
	protected override bool isLiar()
	{
		return true;
	}

	// Token: 0x17000F18 RID: 3864
	// (get) Token: 0x06003F76 RID: 16246 RVA: 0x0003F07F File Offset: 0x0003D27F
	public override bool has_hover_focus
	{
		get
		{
			return this.original_appearance != Bodyswapper.roleValue;
		}
	}

	// Token: 0x06003F77 RID: 16247 RVA: 0x000C7FC0 File Offset: 0x000C61C0
	public override bool checkHoverFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && _occupent.maybe_a.value.getIsInvestigated() && !_occupent.maybe_a.value.getIsObscured() && _occupent.maybe_a.value.getVisualAppearance() == this.original_appearance;
	}

	// Token: 0x04002000 RID: 8192
	private int copyTarget = -1;

	// Token: 0x04002001 RID: 8193
	private Roles original_appearance = Bodyswapper.roleValue;


}
public class BodyswapperFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Bodyswapper(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Bodyswapper(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Bodyswapper(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Bodyswapper(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
