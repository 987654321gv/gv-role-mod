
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
public class Star : RoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "Star");

    public Star(Random _random) : base(_random) { }

    public Star(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Star(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Star(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { this.target = int.Parse(_save.unique_data); }

    public static Roles roleValue;
    public override Roles role => roleValue;

    public override string english_name
	{
		get
		{
			return "Star";
		}
	}

	// Token: 0x17000E36 RID: 3638
	// (get) Token: 0x06003CE6 RID: 15590 RVA: 0x000C28FC File Offset: 0x000C0AFC
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"I choose an ",
				TextHelper.innocentRole,
				" to protect and ",
				Keywords.ANNOUNCE.toString(),
				" their ",
				Keywords.ADDRESS.toString(),
				". I prevent them from being ",
				TextHelper.tainted,
				" or ",
				TextHelper.obscured,
				"."
			});
		}
	}

	// Token: 0x17000E37 RID: 3639
	// (get) Token: 0x06003CE7 RID: 15591 RVA: 0x000C2974 File Offset: 0x000C0B74
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, string.Concat(new string[]
				{
					TextHelper.whenIAmLyingOrTainted,
					" I protect an ",
					TextHelper.underlingRole,
					" instead."
				})),
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					"I will say \"Everyone is unlucky here!\" if I trigger in the middle of a case."
				}))
			};
		}
	}

	// Token: 0x17000E38 RID: 3640
	// (get) Token: 0x06003CE8 RID: 15592 RVA: 0x0001691C File Offset: 0x00014B1C
	public override bool hasInfo
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000E39 RID: 3641
	// (get) Token: 0x06003CE9 RID: 15593 RVA: 0x0003D7E8 File Offset: 0x0003B9E8
	public override bool has_hover_focus
	{
		get
		{
			return this.target != -1;
		}
	}

	// Token: 0x06003CEA RID: 15594 RVA: 0x0003D7F6 File Offset: 0x0003B9F6
	public override bool checkHoverFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && _occupent.maybe_a.value.getAddress() == this.target;
	}

	// Token: 0x06003CEB RID: 15595 RVA: 0x0003D81A File Offset: 0x0003BA1A
	public override string generateInfoString(CaseSnapshot _snap)
	{
		if (this.target != -1)
		{
			return string.Format("#{0} was born under a lucky star!", this.target);
		}
		return "Everyone is unlucky here!";
	}

	// Token: 0x06003CEC RID: 15596 RVA: 0x0003D840 File Offset: 0x0003BA40
	public override string getUniqueSaveData()
	{
		return this.target.ToString();
	}

	// Token: 0x06003CED RID: 15597 RVA: 0x000C29E0 File Offset: 0x000C0BE0
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, List<RoleData> _suspects)
	{
		List<RoleData> list = (from _e in _board.getRolesInPlay().Values
		where ((_e.getVisualClassification() == RoleClassifications.INNOCENT && !base.has_bad_info) || (_e.getVisualClassification() == RoleClassifications.UNDERLING && base.has_bad_info)) && _e.getAddress() != base.address
		select _e).ToList<RoleData>();
		if (list.Count > 0)
		{
			RoleData randomElementFromList = list.getRandomElementFromList(this.random);
			randomElementFromList.SetTaintImmune(true);
			randomElementFromList.setTempObscuredImmunity(this, true);
			this.target = randomElementFromList.getAddress();
		}
		return _board;
	}

	// Token: 0x17000E3A RID: 3642
	// (get) Token: 0x06003CEE RID: 15598 RVA: 0x00022888 File Offset: 0x00020A88
	public override string credits
	{
		get
		{
			return "gv";
		}
	}

	// Token: 0x04001F53 RID: 8019
	private int target = -1;



}
public class StarFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Star(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Star(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Star(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Star(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
