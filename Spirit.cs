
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
public class Spirit : RoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "Spirit");

    public Spirit(Random _random) : base(_random) { }

    public Spirit(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Spirit(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Spirit(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) {  }

    public static Roles roleValue;
    public override Roles role => roleValue;

    public override string english_name
	{
		get
		{
			return "Spirit";
		}
	}

	// Token: 0x17000EF5 RID: 3829
	// (get) Token: 0x06003F27 RID: 16167 RVA: 0x000C7350 File Offset: 0x000C5550
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"Whenever a role ",
				TextHelper.dies,
				". I pretend to be the ",
				Keywords.APPEARANCE.toString(),
				" of that ",
				Keywords.ROLE.toString(),
				". If that ",
				Keywords.ROLE.toString(),
				" is ",
				Alignments.GOOD.toString(),
				", I ",
				Keywords.LIE.toString(),
				". If I am ",
				TextHelper.investigated,
				" without ",
				TextHelper.pretending,
				", I ",
				Keywords.OBSCURE.toString(),
				" myself."
			});
		}
	}

	// Token: 0x17000EF6 RID: 3830
	// (get) Token: 0x06003F28 RID: 16168 RVA: 0x00016890 File Offset: 0x00014A90
	public override bool hasInfo
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003F29 RID: 16169 RVA: 0x0002723B File Offset: 0x0002543B
	public override string generateInfoString(CaseSnapshot _snap)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003F2A RID: 16170 RVA: 0x000C741C File Offset: 0x000C561C
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onKillAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, int _murdered_address, Maybe<RoleData> _killer)
	{
		if (base.dead)
		{
			return _board;
		}
		List<RoleData> list = (from _e in _board.getRolesInPlay().Values
		where _e.getAddress() == _murdered_address
		select _e).ToList<RoleData>();
		if (!list[0].getVisualRole().can_be_disguise)
		{
			return _board;
		}
		base.overrideWithNewDisguise(list[0].getVisualRole().role, true, false);
		if (!_board.getRolesInPlay().Values.Select(_r=>_r.role).Contains(Purist.roleValue)){
		base.getVisualRole().setLying(list[0].getVisualAlignment() == Alignments.GOOD);}
		this.dididisguise = true;
		base.resetInfo();
		return _board;
	}

	// Token: 0x06003F2B RID: 16171 RVA: 0x0003ED9B File Offset: 0x0003CF9B
	public override string getUniqueSaveData()
	{
		return this.killed_addresses.toStringCommaSeperated();
	}

	// Token: 0x17000EF7 RID: 3831
	// (get) Token: 0x06003F2C RID: 16172 RVA: 0x000C74B8 File Offset: 0x000C56B8
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, string.Concat(new string[]
				{
					TextHelper.whenIAmTainted,
					", I always ",
					Keywords.LIE.toString(),
					"."
				})),
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, string.Concat(new string[]
				{
					"No ",
					Keywords.ROLE.toString(),
					" can ",
					Keywords.PRETEND.toString(),
					" to be me."
				}))
			};
		}
	}

	// Token: 0x17000EF8 RID: 3832
	// (get) Token: 0x06003F2D RID: 16173 RVA: 0x0002238A File Offset: 0x0002058A
	public override string credits
	{
		get
		{
			return "Exiliado89";
		}
	}

	// Token: 0x17000EF9 RID: 3833
	// (get) Token: 0x06003F2E RID: 16174 RVA: 0x00016890 File Offset: 0x00014A90
	public override bool can_be_disguise
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003F2F RID: 16175 RVA: 0x0003EDA8 File Offset: 0x0003CFA8
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onInvestigationAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, int _investigated_address)
	{
		if (_investigated_address != base.address || base.dead || base.arrested || !base.investigated || this.dididisguise)
		{
			return _board;
		}
		base.obscured = true;
		return base.onInvestigationAction(_board, _payload, _investigated_address);
	}

	// Token: 0x04001FF3 RID: 8179
	private List<int> killed_addresses = new List<int>();

	// Token: 0x04001FF4 RID: 8180
	private List<Roles> all_killer_roles = new List<Roles>();

	// Token: 0x04001FF5 RID: 8181
	private Roles killers_role = (Roles)(-1);

	// Token: 0x04001FF6 RID: 8182
	private bool dididisguise;
}
public class SpiritFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Spirit(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Spirit(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Spirit(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Spirit(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
