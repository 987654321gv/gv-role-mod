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
public abstract class ModdedOfficeRoleData : RoleData, IAmClockRole
{

    public ModdedOfficeRoleData(Random _random) : base(_random) {}

    public ModdedOfficeRoleData(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public ModdedOfficeRoleData(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public ModdedOfficeRoleData(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { }


	// Token: 0x1700021E RID: 542
	// (get) Token: 0x06000D8D RID: 3469 RVA: 0x0001F304 File Offset: 0x0001D504
	public ClockCase clock_case
	{
		get
		{
			return base.case_ref as ClockCase;
		}
	}

	// Token: 0x06000D8E RID: 3470 RVA: 0x000604AC File Offset: 0x0005E6AC
	public Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onTimePassed(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, int _rep, int _new_time)
	{
		_board = this.onTimePassedAction(_board, _rep, _new_time);
		if (this.disguise.is_some)
		{
			IAmClockRole amClockRole = this.disguise.value as IAmClockRole;
			if (amClockRole != null)
			{
				_board = amClockRole.onTimePassed(_board, _rep, _new_time);
			}
		}
		if (!base.is_true_self)
		{
			return _board;
		}
		return _board.registerRoleChange(base.board_position, this);
	}

	// Token: 0x06000D8F RID: 3471 RVA: 0x00019EA1 File Offset: 0x000180A1
	protected virtual Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onTimePassedAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, int _rep, int _new_time)
	{
		return _board;
	}

	// Token: 0x06000D90 RID: 3472 RVA: 0x00060508 File Offset: 0x0005E708
	public override string generateInfoString(CaseSnapshot _snap)
	{
		ClockCaseSnapshot clockCaseSnapshot = _snap as ClockCaseSnapshot;
		if (clockCaseSnapshot != null)
		{
			return this.generateClockInfoString(clockCaseSnapshot);
		}
		Debug.LogError(string.Format("Snapshot is not a ClockCaseSnapshot! Cannot regenerate info string! ({0})", this.role));
		return "";
	}

	// Token: 0x06000D91 RID: 3473 RVA: 0x0001F311 File Offset: 0x0001D511
	protected virtual string generateClockInfoString(ClockCaseSnapshot _snap)
	{
		throw new NotImplementedException("Trying to use generateClockInfoString but the function is not set up!");
	}

}


// Token: 0x0200082A RID: 2090
public abstract class ModdedCasinoRoleData : RoleData, IAmCasinoRole
{

    public ModdedCasinoRoleData(Random _random) : base(_random) {}

    public ModdedCasinoRoleData(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public ModdedCasinoRoleData(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public ModdedCasinoRoleData(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { }

public CasinoCase casino_case
	{
		get
		{
			return base.case_ref as CasinoCase;
		}
	}

	// Token: 0x06000D4C RID: 3404 RVA: 0x0005FDEC File Offset: 0x0005DFEC
	public Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onMoneySpent(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CasinoCaseActionPayload _payload, int _money_diff)
	{
		_board = this.onMoneySpentAction(_board, _payload, _money_diff);
		if (this.disguise.is_some)
		{
			IAmCasinoRole amCasinoRole = this.disguise.value as IAmCasinoRole;
			if (amCasinoRole != null)
			{
				_board = amCasinoRole.onMoneySpent(_board, _payload, _money_diff);
			}
		}
		if (!base.is_true_self)
		{
			return _board;
		}
		return _board.registerRoleChange(base.board_position, this);
	}

	// Token: 0x06000D4D RID: 3405 RVA: 0x00019EA1 File Offset: 0x000180A1
	protected virtual Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onMoneySpentAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CasinoCaseActionPayload _payload, int _money_diff)
	{
		return _board;
	}

	// Token: 0x06000D4E RID: 3406 RVA: 0x0005FE48 File Offset: 0x0005E048
	public Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onCardDrawn(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CasinoCaseActionPayload _payload, List<CasinoCard> _discarded, List<CasinoCard> _new_cards)
	{
		_board = this.onCardDrawnAction(_board, _payload, _discarded, _new_cards);
		if (this.disguise.is_some)
		{
			IAmCasinoRole amCasinoRole = this.disguise.value as IAmCasinoRole;
			if (amCasinoRole != null)
			{
				_board = amCasinoRole.onCardDrawn(_board, _payload, _discarded, _new_cards);
			}
		}
		if (!base.is_true_self)
		{
			return _board;
		}
		return _board.registerRoleChange(base.board_position, this);
	}

	// Token: 0x06000D4F RID: 3407 RVA: 0x00019EA1 File Offset: 0x000180A1
	protected virtual Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onCardDrawnAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CasinoCaseActionPayload _payload, List<CasinoCard> _discarded, List<CasinoCard> _new_cards)
	{
		return _board;
	}

	// Token: 0x06000D50 RID: 3408 RVA: 0x0005FEA8 File Offset: 0x0005E0A8
	public virtual int fetchInvistigationCost(int _investigating_address, int _cost, Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CasinoCaseActionPayload _payload)
	{
		if (this.disguise.is_some)
		{
			IAmCasinoRole amCasinoRole = this.disguise.value as IAmCasinoRole;
			if (amCasinoRole != null)
			{
				return amCasinoRole.fetchInvistigationCost(_investigating_address, _cost, _board, _payload);
			}
		}
		return _cost;
	}

	// Token: 0x06000D51 RID: 3409 RVA: 0x0005FEE4 File Offset: 0x0005E0E4
	public virtual int fetchArrestCost(int _arrest_address, int _cost, Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CasinoCaseActionPayload _payload)
	{
		if (this.disguise.is_some)
		{
			IAmCasinoRole amCasinoRole = this.disguise.value as IAmCasinoRole;
			if (amCasinoRole != null)
			{
				return amCasinoRole.fetchArrestCost(_arrest_address, _cost, _board, _payload);
			}
		}
		return _cost;
	}

	// Token: 0x06000D52 RID: 3410 RVA: 0x0005FF20 File Offset: 0x0005E120
	public override string generateInfoString(CaseSnapshot _snap)
	{
		CasinoCaseSnapshot casinoCaseSnapshot = _snap as CasinoCaseSnapshot;
		if (casinoCaseSnapshot != null)
		{
			return this.generateCasinoInfoString(casinoCaseSnapshot);
		}
		Debug.LogError("Snapshot is not a CasinoCaseSnapshot! Cannot regenerate info string!");
		return "";
	}

	// Token: 0x06000D53 RID: 3411 RVA: 0x0001EFFC File Offset: 0x0001D1FC
	protected virtual string generateCasinoInfoString(CasinoCaseSnapshot _snap)
	{
		throw new NotImplementedException("Trying to use generateCasinoInfoString but the function is not set up!");
	}

}

// Token: 0x0200082A RID: 2090
public abstract class ModdedDocksRoleData : RoleData, IAmDocksRole
{

    public ModdedDocksRoleData(Random _random) : base(_random) {}

    public ModdedDocksRoleData(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public ModdedDocksRoleData(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public ModdedDocksRoleData(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { }

    public DocksCase docks_case
	{
		get
		{
			return base.case_ref as DocksCase;
		}
    }

	// Token: 0x06000E19 RID: 3609 RVA: 0x0006174C File Offset: 0x0005F94C
	public Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onBoatMove(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, DocksCaseActionPayload _payload, Vector2Int _old_pos, Vector2Int _new_pos)
	{
		_board = this.onBoatMoveAction(_board, _payload, _old_pos, _new_pos);
		if (this.disguise.is_some)
		{
			IAmDocksRole amDocksRole = this.disguise.value as IAmDocksRole;
			if (amDocksRole != null)
			{
				_board = amDocksRole.onBoatMove(_board, _payload, _old_pos, _new_pos);
			}
		}
		if (!base.is_true_self)
		{
			return _board;
		}
		return _board.registerRoleChange(base.board_position, this);
	}

	// Token: 0x06000E1A RID: 3610 RVA: 0x00019EA1 File Offset: 0x000180A1
	protected virtual Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onBoatMoveAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, DocksCaseActionPayload _payload, Vector2Int _old_pos, Vector2Int _new_pos)
	{
		return _board;
	}

	// Token: 0x06000E1B RID: 3611 RVA: 0x000617AC File Offset: 0x0005F9AC
	public Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onFuelUsed(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, DocksCaseActionPayload _payload, int _fuel_used)
	{
		_board = this.onFuelUsedAction(_board, _payload, _fuel_used);
		if (this.disguise.is_some)
		{
			IAmDocksRole amDocksRole = this.disguise.value as IAmDocksRole;
			if (amDocksRole != null)
			{
				_board = amDocksRole.onFuelUsed(_board, _payload, _fuel_used);
			}
		}
		if (!base.is_true_self)
		{
			return _board;
		}
		return _board.registerRoleChange(base.board_position, this);
	}

	// Token: 0x06000E1C RID: 3612 RVA: 0x00019EA1 File Offset: 0x000180A1
	protected virtual Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onFuelUsedAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, DocksCaseActionPayload _payload, int _fuel_used)
	{
		return _board;
	}

	// Token: 0x06000E1D RID: 3613 RVA: 0x00061808 File Offset: 0x0005FA08
	public Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoleDredged(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, DocksCaseActionPayload _payload, RoleData _dredged, Maybe<RoleData> _dredger)
	{
		_board = this.onRoleDredgedAction(_board, _payload, _dredged, _dredger);
		if (this.disguise.is_some)
		{
			IAmDocksRole amDocksRole = this.disguise.value as IAmDocksRole;
			if (amDocksRole != null)
			{
				_board = amDocksRole.onRoleDredged(_board, _payload, _dredged, _dredger);
			}
		}
		if (!base.is_true_self)
		{
			return _board;
		}
		return _board.registerRoleChange(base.board_position, this);
	}

	// Token: 0x06000E1E RID: 3614 RVA: 0x00019EA1 File Offset: 0x000180A1
	protected virtual Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoleDredgedAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, DocksCaseActionPayload _payload, RoleData _dredged, Maybe<RoleData> _dredger)
	{
		return _board;
	}

	// Token: 0x06000E1F RID: 3615 RVA: 0x00061868 File Offset: 0x0005FA68
	public Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onPlayerEnd(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, DocksCaseActionPayload _payload)
	{
		_board = this.onPlayerEndAction(_board, _payload);
		if (this.disguise.is_some)
		{
			IAmDocksRole amDocksRole = this.disguise.value as IAmDocksRole;
			if (amDocksRole != null)
			{
				_board = amDocksRole.onPlayerEnd(_board, _payload);
			}
		}
		if (!base.is_true_self)
		{
			return _board;
		}
		return _board.registerRoleChange(base.board_position, this);
	}

	// Token: 0x06000E20 RID: 3616 RVA: 0x00019EA1 File Offset: 0x000180A1
	protected virtual Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onPlayerEndAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, DocksCaseActionPayload _payload)
	{
		return _board;
	}

	// Token: 0x06000E21 RID: 3617 RVA: 0x000618C4 File Offset: 0x0005FAC4
	public override string generateInfoString(CaseSnapshot _snap)
	{
		DocksCaseSnapshot docksCaseSnapshot = _snap as DocksCaseSnapshot;
		if (docksCaseSnapshot != null)
		{
			return this.generateDocksInfoString(docksCaseSnapshot);
		}
		Debug.LogError("Snapshot is not a DocksCaseSnapshot! Cannot regenerate info string!");
		return "";
	}

	// Token: 0x06000E22 RID: 3618 RVA: 0x0001F311 File Offset: 0x0001D511
	protected virtual string generateDocksInfoString(DocksCaseSnapshot _snap)
	{
		throw new NotImplementedException("Trying to use generateClockInfoString but the function is not set up!");
	}

}