using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using CaseCreation;
using Save;
using GRGLib.Extensions.Collections;
using GRGLib.Extensions.Random;
using GRGLib.Maybe;
using Leads;
using UnityEngine;
using BepInEx;
using HarmonyLib;

// Token: 0x0200083C RID: 2108
public class TransformToClassPositionedWithBlacklist : AdvancedGenerationConstraint, ITransformationGenerationConstraint, IFilterRoleCluesGenerationConstraint, IPositioningGenerationConstraint, ISuspectListRatioGenerationConstraint
{
	// Token: 0x06003D99 RID: 15769 RVA: 0x000C3D08 File Offset: 0x000C1F08
	public TransformToClassPositionedWithBlacklist(Roles _self, RoleClassifications _to_trans, RoleClassifications _trans_to, GCPosition _position, List<Roles> _blacklist)
	{
		this.self = _self;
		this.to_transform = _to_trans;
		this.transform_to = _trans_to;
		this.position = _position;
		this.blacklist = _blacklist;
	}

	// Token: 0x17000E75 RID: 3701
	// (get) Token: 0x06003D9A RID: 15770 RVA: 0x0001D6BF File Offset: 0x0001B8BF
	public GenerationConstraintPriority position_priority
	{
		get
		{
			return GenerationConstraintPriority.HIGHEST;
		}
	}

	// Token: 0x06003D9B RID: 15771 RVA: 0x0001691C File Offset: 0x00014B1C
	public bool canBeAddedAsRoleClue(Roles _role, ClueTypes _type, List<Roles> _unforced, Dictionary<ClueTypes, List<Roles>> _forced)
	{
		return true;
	}

	// Token: 0x06003D9C RID: 15772 RVA: 0x00019EA1 File Offset: 0x000180A1
	public List<Roles> filterRoleForClues(List<Roles> _roles, ClueTypes _type, Roles _self, ClueTypes _self_type, List<Roles> _unforced, Dictionary<ClueTypes, List<Roles>> _forced)
	{
		return _roles;
	}

	// Token: 0x06003D9D RID: 15773 RVA: 0x0001CF03 File Offset: 0x0001B103
	public HashSet<Roles> addToLeadRoles(Roles _role, HashSet<Roles> _lead_roles, List<Roles> _potential, System.Random _rng)
	{
		return _lead_roles;
	}

	// Token: 0x06003D9E RID: 15774 RVA: 0x000C3D58 File Offset: 0x000C1F58
	public bool tryTransformation(List<ChainMarker<Roles>> _can_transform, List<ChainMarker<Roles>> _in_play_roles, System.Random _rng, InPlayListFactory _factory, out Maybe<ValueTuple<ChainMarker<Roles>, Roles>> _to_transform)
	{
		List<Roles> list = (from _r in _factory.getSuspectList()
		where _r != this.self && _r.getClassificationFromRoleType() == this.transform_to && _factory.getEmptyRole(_r).getVisualClassification() == this.transform_to && !_in_play_roles.Any((ChainMarker<Roles> _ipr) => _ipr.data == _r)
		select _r).ToList<Roles>();
		this.blacklist.ForEach(delegate(Roles _r)
		{
			if (list.Contains(_r))
			{
				list.Remove(_r);
			}
		});
		if (list.Count == 0)
		{
			_to_transform = new Maybe<ValueTuple<ChainMarker<Roles>, Roles>>();
			return false;
		}
		Roles rep = list.getRandomElementFromList(_rng);
		Maybe<ChainMarker<Roles>> maybe = _can_transform.firstIfSome((ChainMarker<Roles> _m) => _m.data.getClassificationFromRoleType() == this.to_transform && (!_m.from.is_some || _factory.getEmptyRole(_m.from.value.data).generation_constraint.canReplaceInPlayRole(_factory.getEmptyRole(rep), _m, new Maybe<ChainMarker<Roles>>(), _factory)));
		if (!maybe.is_some)
		{
			_to_transform = new Maybe<ValueTuple<ChainMarker<Roles>, Roles>>();
			return false;
		}
		this.transformed = rep.maybe<Roles>();
		_to_transform = new ValueTuple<ChainMarker<Roles>, Roles>(maybe.value, rep).maybe<ValueTuple<ChainMarker<Roles>, Roles>>();
		return true;
	}

	// Token: 0x06003D9F RID: 15775 RVA: 0x0001DB54 File Offset: 0x0001BD54
	public Maybe<Roles> getRoleTransformed(Roles _self, CaseSnapshot _snap)
	{
		return new Maybe<Roles>();
	}

	// Token: 0x06003DA0 RID: 15776 RVA: 0x000C3E38 File Offset: 0x000C2038
	public List<Vector2Int> filterAvailablePositions(Roles _role, List<Vector2Int> _positions, List<BoardMarker<Roles>> _from, List<BoardMarker<Roles>> _positioned_roles, List<BoardMarker<LocationTypes>> _positioned_locations, BoardPositioningFactory _factory)
	{
		if (this.transformed.is_some)
		{
			Maybe<BoardMarker<Roles>> already_positioned = _from.firstIfSome((BoardMarker<Roles> _bm) => _bm.data == this.transformed.value);
			if (!already_positioned.is_some)
			{
				already_positioned = _positioned_roles.firstIfSome((BoardMarker<Roles> _bm) => _bm.data == this.transformed.value);
			}
			if (already_positioned.is_some)
			{
				Func<Vector2Int, Vector2Int, Vector2Int, bool> positioning_filter2 = base.isValidPosition(this.position);
				return (from _p in _positions
				where positioning_filter2(_p, already_positioned.value.position, _factory.board_size)
				select _p).ToList<Vector2Int>();
			}
			return _positions;
		}
		else
		{
			Maybe<BoardMarker<Roles>> ap = _from.firstIfSome((BoardMarker<Roles> _bm) => _bm.data != _role && _bm.data.getClassificationFromRoleType() == this.transform_to);
			if (!ap.is_some)
			{
				ap = _positioned_roles.firstIfSome((BoardMarker<Roles> _bm) => _bm.data.getClassificationFromRoleType() == this.transform_to);
			}
			if (ap.is_some)
			{
				Func<Vector2Int, Vector2Int, Vector2Int, bool> positioning_filter = base.isValidPosition(this.position);
				return (from _p in _positions
				where positioning_filter(_p, ap.value.position, _factory.board_size)
				select _p).ToList<Vector2Int>();
			}
			return _positions;
		}
	}

	// Token: 0x06003DA1 RID: 15777 RVA: 0x000C3FAC File Offset: 0x000C21AC
	public bool tryPositionOther(Roles _role, Vector2Int _position, List<BoardMarker<Roles>> _from, List<BoardMarker<Roles>> _positioned_roles, List<BoardMarker<LocationTypes>> _positioned_locations, List<Roles> _in_play, BoardPositioningFactory _factory)
	{
		if (this.transformed.is_some)
		{
			Maybe<BoardMarker<Roles>> maybe = _from.firstIfSome((BoardMarker<Roles> _bm) => _bm.data == this.transformed.value);
			if (!maybe.is_some)
			{
				maybe = _positioned_roles.firstIfSome((BoardMarker<Roles> _bm) => _bm.data == this.transformed.value);
			}
			if (maybe.is_some)
			{
				return base.isValidPosition(this.position)(maybe.value.position, _position, _factory.board_size);
			}
			return _factory.externalPositionRole(this.transformed.value, base.getPositionFunc(this.position)(_position, _factory.board_size), _from, true);
		}
		else
		{
			Func<Vector2Int, Vector2Int, Vector2Int, bool> valid_position = base.isValidPosition(this.position);
			if (_from.Any((BoardMarker<Roles> _bm) => _bm.data != _role && _bm.data.getClassificationFromRoleType() == this.transform_to && valid_position(_bm.position, _position, _factory.board_size)))
			{
				return true;
			}
			if (_positioned_roles.Any((BoardMarker<Roles> _bm) => _bm.data.getClassificationFromRoleType() == this.transform_to && valid_position(_bm.position, _position, _factory.board_size)))
			{
				return true;
			}
			List<Roles> list = (from _r in _in_play
			where _r.getClassificationFromRoleType() == this.transform_to
			select _r).ToList<Roles>();
			return list.Count != 0 && _factory.externalPositionAnyRole(list, base.getPositionFunc(this.position)(_position, _factory.board_size), _from, 1);
		}
	}

	// Token: 0x06003DA2 RID: 15778 RVA: 0x0001DB5B File Offset: 0x0001BD5B
	public Maybe<ValidationError> checkTransformationError(CaseType _type, Roles _self, List<Roles> _in_play, CaseSnapshot _snap)
	{
		return new Maybe<ValidationError>();
	}

	// Token: 0x06003DA3 RID: 15779 RVA: 0x000C4140 File Offset: 0x000C2340
	public Maybe<ValidationError> checkPositioningError(CaseType _type, RoleData _self, Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseSnapshot _snap, Vector2Int _board_size)
	{
		Func<Vector2Int, Vector2Int, Vector2Int, bool> valid_position = base.isValidPosition(this.position);
		if (_board.getRolesInPlayOfClass(new RoleClassifications[]
		{
			this.transform_to
		}).Any((RoleData _r) => valid_position(_r.getBoardPosition(), _self.getBoardPosition(), _board_size)))
		{
			return new Maybe<ValidationError>();
		}
		return new RequirementPositionedEEB(this.transform_to, this.position).createValidationError(_self.role).maybe<ValidationError>();
	}

	// Token: 0x06003DA4 RID: 15780 RVA: 0x0003DE0C File Offset: 0x0003C00C
	public Dictionary<RoleClassifications, int> modifySuspectRatio(Dictionary<RoleClassifications, int> _current, Dictionary<RoleClassifications, int> _ratio, SuspectListFactory _factory)
	{
		_current.increaseOrCreate(this.transform_to, 1);
		return _current;
	}

	// Token: 0x06003DA5 RID: 15781 RVA: 0x0001DB73 File Offset: 0x0001BD73
	public override bool validateDisguise(RoleData _role, Vector2Int _board_size, bool _bad_info, Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, List<RoleData> _suspects)
	{
		return !_bad_info;
	}

	// Token: 0x04001F7E RID: 8062
	public RoleClassifications to_transform;

	// Token: 0x04001F7F RID: 8063
	public RoleClassifications transform_to;

	// Token: 0x04001F80 RID: 8064
	private Roles self;

	// Token: 0x04001F81 RID: 8065
	public GCPosition position;

	// Token: 0x04001F82 RID: 8066
	public Maybe<Roles> transformed = new Maybe<Roles>();

	// Token: 0x04001F83 RID: 8067
	public List<Roles> blacklist = new List<Roles>();
}


class GCPositionPatches
{
    [HarmonyPatch]
    internal class AdvancedGenerationConstraintPatch
    {
    
        [HarmonyPatch(typeof(AdvancedGenerationConstraint),"getPositionFunc")]
        [HarmonyPrefix]
       static bool getPositionFuncPatch(ref Func<Vector2Int, Vector2Int, List<Vector2Int>> __result, GCPosition _pos_ref)
        {
			if (_pos_ref==ALL_POSITIONS)
			{
				__result=((Vector2Int _p, Vector2Int _bs) => _p.getAllPositions((Vector2Int _p2) => true));
				return false;
			}
            return true;
        }
        
    [HarmonyPatch(typeof(AdvancedGenerationConstraint),"isValidPosition")]
       [HarmonyPrefix]
       static bool isValidPositionPatch(ref Func<Vector2Int, Vector2Int, Vector2Int, bool> __result,GCPosition _pos_ref)
        {
            if (_pos_ref==ALL_POSITIONS)
			{
				__result = ((Vector2Int _p, Vector2Int _p2, Vector2Int _bs) => true);
				return false;
			}
            return true;
        }
    }
	public static GCPosition ALL_POSITIONS = (GCPosition)(((int)GCPosition.COLUMN_OR_ROW)+1);
}