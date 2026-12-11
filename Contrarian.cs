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
public class Contrarian : RoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "Contrarian");

    public Contrarian(Random _random) : base(_random) { }

    public Contrarian(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Contrarian(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Contrarian(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { }
    
    public static Roles roleValue;
    public override Roles role => roleValue;
	// Token: 0x17000E3C RID: 3644
	// (get) Token: 0x06003CF3 RID: 15603 RVA: 0x0003D88A File Offset: 0x0003BA8A
	public override string english_name
	{
		get
		{
			return "Contrarian";
		}
	}

	// Token: 0x17000E0D RID: 3597
	// (get) Token: 0x06003C67 RID: 15463 RVA: 0x000C1880 File Offset: 0x000BFA80
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				Keywords.CARDINALLY_ADJACENT.toString(),
				" ",
				TextHelper.roles,
				" will appear to other ",
				TextHelper.roles,
				" as the opposite of their true ",
				Keywords.ALIGNMENT.toString()
			});
		}
	}

	// Token: 0x17000E0E RID: 3598
	// (get) Token: 0x06003C68 RID: 15464 RVA: 0x000C18D8 File Offset: 0x000BFAD8
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, TextHelper.whenIAmLyingOrTainted + " I do nothing"),
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					"I cannot be blocked from ",
					"investigation".asKeyword(Keywords.INVESTIGATE),
					" nor ",
					TextHelper.killed,
					" unless I am ",
					TextHelper.lyingOrTainted,
					"."
				}))
			};
		}
	}

	// Token: 0x17000E0F RID: 3599
	// (get) Token: 0x06003C69 RID: 15465 RVA: 0x00016890 File Offset: 0x00014A90
	public override bool hasInfo
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003C6A RID: 15466 RVA: 0x0002723B File Offset: 0x0002543B
	public override string generateInfoString(CaseSnapshot _snap)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003C6B RID: 15467 RVA: 0x000C1960 File Offset: 0x000BFB60
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, List<RoleData> _suspects)
	{
		if (!base.has_bad_info)
		{
			_board.getAdjacentRolesFromGridPos(base.getBoardPosition(), base.case_ref.board_size).ForEach(delegate(RoleData _r)
			{
				if (_r.getTrueAlignment() == Alignments.EVIL)
				{
					_r.setVisualAlignment(Alignments.GOOD);
					return;
				}
				_r.setVisualAlignment(Alignments.EVIL);
			});
		}
		return base.onRoundStartAction(_board, _payload, _suspects);
	}

	// Token: 0x06003C6C RID: 15468 RVA: 0x00016E3B File Offset: 0x0001503B
	public override string getUniqueSaveData()
	{
		return "";
	}

	// Token: 0x17000E10 RID: 3600
	// (get) Token: 0x06003C6D RID: 15469 RVA: 0x00022888 File Offset: 0x00020A88
	public override string credits
	{
		get
		{
			return "gv";
		}
	}

	// Token: 0x06003C6E RID: 15470 RVA: 0x0003D355 File Offset: 0x0003B555
	public override bool canBeInvestigated(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board)
	{
		return !base.has_bad_info || base.canBeInvestigated(_board);
	}

	// Token: 0x06003C6F RID: 15471 RVA: 0x0003D368 File Offset: 0x0003B568
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onKillAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, int _murdered_address, Maybe<RoleData> _killer)
	{
		if (base.has_bad_info || _murdered_address != base.address || !_killer.is_some)
		{
			return _board;
		}
		if (!base.is_true_self)
		{
			this.true_self.value.resurrect();
		}
		base.resurrect();
		return _board;
	}

	// Token: 0x06003C70 RID: 15472 RVA: 0x0003D3A5 File Offset: 0x0003B5A5
	public override RoleGenerationConstraints getGenerationConstraints()
	{
		return new RoleGenerationConstraints(new List<AdvancedGenerationConstraint>
		{
			new PositionRoleGC(GCPosition.ADJACENT, DisguiseConstraintType.NEVER_IGNORE, 1, true)
		});
	}

}
public class ContrarianFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Contrarian(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Contrarian(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Contrarian(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Contrarian(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
