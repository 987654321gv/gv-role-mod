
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
public class GrimReaper : RoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "GrimReaper");

    public GrimReaper(Random _random) : base(_random) { }

    public GrimReaper(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public GrimReaper(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public GrimReaper(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { this.victim = RoleHelper.tryLoadSingleValueFromUniqueData(this.role, _save, -1); }

    public static Roles roleValue;
    public override Roles role => roleValue;

    public override string english_name
	{
		get
		{
			return "Grim Reaper";
		}
	}

	// Token: 0x17000EE6 RID: 3814
	// (get) Token: 0x06003EF0 RID: 16112 RVA: 0x000C6850 File Offset: 0x000C4A50
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"When there is only 1 column with 0 ",
				TextHelper.investigated,
				" ",
				TextHelper.roles,
				", I ",
				Keywords.KILL.toString(),
				" all ",
				TextHelper.roles,
				" in that column. ",
				"When there is only 1 row with 0 ",
				TextHelper.investigated,
				" ",
				TextHelper.roles,
				", I ",
				Keywords.KILL.toString(),
				" all ",
				TextHelper.roles,
				" in that row. ",
				TextHelper.iLieAndPretendNotInPlay
			});
		}
	}

	// Token: 0x06003EF1 RID: 16113 RVA: 0x00020B0C File Offset: 0x0001ED0C
	protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref)
	{
		return CaseHelper.getInnocentDisguise(DisguiseTarget.NOT_IN_PLAY);
	}

	// Token: 0x06003EF2 RID: 16114 RVA: 0x0003EBDC File Offset: 0x0003CDDC
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onInvestigationAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, int _investigated_address)
	{
		if (base.tainted || base.arrested)
		{
			return _board;
		}
		return this.onSoulReap(_board, _payload, _investigated_address);
	}

	// Token: 0x17000EE7 RID: 3815
	// (get) Token: 0x06003EF3 RID: 16115 RVA: 0x00016890 File Offset: 0x00014A90
	public override bool hasInfo
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003EF4 RID: 16116 RVA: 0x0002723B File Offset: 0x0002543B
	public override string generateInfoString(CaseSnapshot _snap)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003EF5 RID: 16117 RVA: 0x0003EBF9 File Offset: 0x0003CDF9
	public override string getTruthString()
	{
		return ((this.soulstaken.Count > 0) ? (TextHelper.killedManyLocalised(this.soulstaken) + "\n") : "") + base.getTruthString();
	}

	// Token: 0x17000EE8 RID: 3816
	// (get) Token: 0x06003EF6 RID: 16118 RVA: 0x0003EC30 File Offset: 0x0003CE30
	public override bool has_truth_hover_focus
	{
		get
		{
			return this.soulstaken.Count > 0;
		}
	}

	// Token: 0x06003EF7 RID: 16119 RVA: 0x0003EC40 File Offset: 0x0003CE40
	public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && this.soulstaken.Contains(_occupent.maybe_a.value.getAddress());
	}

	// Token: 0x06003EF8 RID: 16120 RVA: 0x0003EC67 File Offset: 0x0003CE67
	public override string getUniqueSaveData()
	{
		return this.victim.ToString();
	}

	// Token: 0x17000EE9 RID: 3817
	// (get) Token: 0x06003EF9 RID: 16121 RVA: 0x0003DC26 File Offset: 0x0003BE26
	public override string credits
	{
		get
		{
			return "5KBird";
		}
	}

	// Token: 0x06003EFA RID: 16122 RVA: 0x0003EC74 File Offset: 0x0003CE74
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAfterDisguiseAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, List<RoleData> _suspects)
	{
		return this.onSoulReap(_board, _payload, -1);
	}

	// Token: 0x17000EEA RID: 3818
	// (get) Token: 0x06003EFB RID: 16123 RVA: 0x000C6918 File Offset: 0x000C4B18
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					"My ability works while ",
					Keywords.DEAD.toString(),
					"."
				}))
			};
		}
	}

	// Token: 0x06003EFC RID: 16124 RVA: 0x000C6960 File Offset: 0x000C4B60
	private Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onSoulReap(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, int _investigated_address)
	{
		if (base.tainted || base.arrested)
		{
			return _board;
		}
		List<bool> list = new List<bool>();
		List<bool> list2 = new List<bool>();
		int num = base.case_ref.board_size[0];
		for (int i = 0; i < num; i++)
		{
			list.Add(false);
			list2.Add(false);
			foreach (KeyValuePair<Vector2Int, Maybe<Either<RoleData, LocationData>>> keyValuePair in _board)
			{
				if (keyValuePair.Value.is_some && keyValuePair.Value.value.is_a)
				{
					if (keyValuePair.Key.x == i && (keyValuePair.Value.value.maybe_a.value.getIsInvestigated() || keyValuePair.Value.value.maybe_a.value.getAddress() == _investigated_address))
					{
						list[i] = true;
					}
					if (keyValuePair.Key.y == i && (keyValuePair.Value.value.maybe_a.value.getIsInvestigated() || keyValuePair.Value.value.maybe_a.value.getAddress() == _investigated_address))
					{
						list2[i] = true;
					}
				}
			}
		}
		int num2 = list.Count((bool x) => !x);
		int num3 = list2.Count((bool x) => !x);
		if (num2 == 1 && !this.killedrow)
		{
			int rowid = list.IndexOf(false);
			List<RoleData> list3 = (from _e in _board.getRolesInPlay().Values
			where _e.getBoardPosition().x == rowid
			select _e).ToList<RoleData>();
			foreach (RoleData roleData in list3)
			{
				if (!roleData.getIsDead())
				{
					base.case_ref.killAddress(roleData.getAddress(), this.maybe<RoleData>());
					this.soulstaken.Add(roleData.getAddress());
					this.killedrow = true;
				}
			}
			list3.Remove(this);
		}
		if (num3 == 1 && !this.killedcolumn)
		{
			int columnid = list2.IndexOf(false);
			List<RoleData> list4 = (from _e in _board.getRolesInPlay().Values
			where _e.getBoardPosition().y == columnid
			select _e).ToList<RoleData>();
			foreach (RoleData roleData2 in list4)
			{
				if (!roleData2.getIsDead())
				{
					base.case_ref.killAddress(roleData2.getAddress(), this.maybe<RoleData>());
					this.soulstaken.Add(roleData2.getAddress());
					this.killedcolumn = true;
				}
			}
			list4.Remove(this);
		}
		return base.onInvestigationAction(_board, _payload, _investigated_address);
	}

	// Token: 0x17000EEB RID: 3819
	// (get) Token: 0x06003EFD RID: 16125 RVA: 0x00023E20 File Offset: 0x00022020
	public override int execution_order
	{
		get
		{
			return CaseHelper.LAST_IN_ORDER;
		}
	}

	// Token: 0x04001FDC RID: 8156
	private int victim = -1;

	// Token: 0x04001FDD RID: 8157
	private List<int> soulstaken = new List<int>();

	// Token: 0x04001FDE RID: 8158
	private bool killedrow;

	// Token: 0x04001FDF RID: 8159
	private bool killedcolumn;
}
public class GrimReaperFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new GrimReaper(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new GrimReaper(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new GrimReaper(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new GrimReaper(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
