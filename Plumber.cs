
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
public class Plumber : RoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "Plumber");

    public Plumber(Random _random) : base(_random) { }

    public Plumber(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Plumber(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Plumber(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { this.target_address = int.Parse(_save.unique_data); }

    public static Roles roleValue;
    public override Roles role => roleValue;

    
	public override string english_name
	{
		get
		{
			return "Plumber";
		}
	}

	// Token: 0x17000ED6 RID: 3798
	// (get) Token: 0x06003EC3 RID: 16067 RVA: 0x000C63AC File Offset: 0x000C45AC
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"I pick a ",
				TextHelper.goodRole,
				" in my column. While I am ",
				TextHelper.aliveAndNotArrested,
				", you cannot ",
				Keywords.INVESTIGATE.toString(),
				" them."
			});
		}
	}

	// Token: 0x17000ED7 RID: 3799
	// (get) Token: 0x06003EC4 RID: 16068 RVA: 0x000C6404 File Offset: 0x000C4604
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, string.Concat(new string[]
				{
					TextHelper.whenIAmLyingOrTainted,
					", I do nothing"
				}))
			};
		}
	}

	// Token: 0x06003EC5 RID: 16069 RVA: 0x00029317 File Offset: 0x00027517
	public override RoleGenerationConstraints getGenerationConstraints()
	{
		return new RoleGenerationConstraints(new RoleGenerationMarkers[]
		{
			RoleGenerationMarkers.INVESTIGATION_BLOCKER
		});
	}

	// Token: 0x17000ED8 RID: 3800
	// (get) Token: 0x06003EC6 RID: 16070 RVA: 0x00016890 File Offset: 0x00014A90
	public override bool hasInfo
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003EC7 RID: 16071 RVA: 0x0002723B File Offset: 0x0002543B
	public override string generateInfoString(CaseSnapshot _snap)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003EC8 RID: 16072 RVA: 0x0003E9F0 File Offset: 0x0003CBF0
	public override string getTruthString()
	{
		return ((this.target_address == -1) ? "" : (TextHelper.blockedOneLocalised(this.target_address) + "\n")) + base.getTruthString();
	}

	// Token: 0x17000ED9 RID: 3801
	// (get) Token: 0x06003EC9 RID: 16073 RVA: 0x0003EA22 File Offset: 0x0003CC22
	public override bool has_truth_hover_focus
	{
		get
		{
			return this.target_address != -1;
		}
	}

	// Token: 0x06003ECA RID: 16074 RVA: 0x0003EA30 File Offset: 0x0003CC30
	public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && _occupent.maybe_a.value.getAddress() == this.target_address;
	}

	// Token: 0x06003ECB RID: 16075 RVA: 0x000C6440 File Offset: 0x000C4640
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, List<RoleData> _suspects)
	{
		if (base.has_bad_info)
		{
			return _board;
		}
		if (_board.getRolesInColumn(base.board_position, base.case_ref.board_size, false).whereSelect((RoleData _r) => _r.getVisualAlignment() == Alignments.GOOD, (RoleData _r) => _r).Count == 0)
		{
			return _board;
		}
		RoleData randomElementFromList = _board.getRolesInColumn(base.board_position, base.case_ref.board_size, false).whereSelect((RoleData _r) => _r.getVisualAlignment() == Alignments.GOOD, (RoleData _r) => _r).getRandomElementFromList(this.random);
		this.target_address = randomElementFromList.getAddress();
		randomElementFromList.setCanBeInvestigated(string.Format("#R_{0}", this.role), false, true);
		return base.onRoundStartAction(_board, _payload, _suspects);
	}

	// Token: 0x06003ECC RID: 16076 RVA: 0x0003EA54 File Offset: 0x0003CC54
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onArrestAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, int _arrested_address)
	{
		if (_arrested_address != base.address)
		{
			return _board;
		}
		this.setTargetInvestigationPossible(_board);
		return base.onArrestAction(_board, _payload, _arrested_address);
	}

	// Token: 0x06003ECD RID: 16077 RVA: 0x0003EA71 File Offset: 0x0003CC71
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onKillAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, int _murdered_address, Maybe<RoleData> _killer)
	{
		if (_murdered_address != base.address)
		{
			return _board;
		}
		this.setTargetInvestigationPossible(_board);
		return base.onKillAction(_board, _payload, _murdered_address, _killer);
	}

	// Token: 0x06003ECE RID: 16078 RVA: 0x0003EA90 File Offset: 0x0003CC90
	private void setTargetInvestigationPossible(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board)
	{
		if (this.target_address == -1)
		{
			return;
		}
		_board.getRolesInPlay()[this.target_address].setCanBeInvestigated(string.Format("#R_{0}", this.role), true, false);
	}

	// Token: 0x06003ECF RID: 16079 RVA: 0x0003EAC9 File Offset: 0x0003CCC9
	public override string getUniqueSaveData()
	{
		return this.target_address.ToString();
	}

	// Token: 0x17000EDA RID: 3802
	// (get) Token: 0x06003ED0 RID: 16080 RVA: 0x0003EAD6 File Offset: 0x0003CCD6
	public override string credits
	{
		get
		{
			return "Snakie";
		}
	}

	// Token: 0x04001FD1 RID: 8145
	private int target_address = -1;
}
public class PlumberFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Plumber(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Plumber(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Plumber(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Plumber(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
