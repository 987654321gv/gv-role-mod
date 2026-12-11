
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
public class Forger : RoleData, IChangeAbilityTargets
{

    public static ID ID { get; } = new ID("gvRolesMod", "Forger");

    public Forger(Random _random) : base(_random) { }

    public Forger(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Forger(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Forger(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) {  }

    public static Roles roleValue;
    public override Roles role => roleValue;

    // Token: 0x06003F98 RID: 16280 RVA: 0x000C81B4 File Offset: 0x000C63B4
	public override RoleGenerationConstraints getGenerationConstraints()
	{
		return new RoleGenerationConstraints(new List<AdvancedGenerationConstraint>
		{
			new AvoidInPlayRoleGC(DisguiseConstraintType.ALWAYS_IGNORE, new Roles[]
			{
				Roles.SCRAMBLER,
				Roles.ACCOUNTANT
			}),
			new InPlayRequireRoleGC(RoleGenerationMarkers.HAS_ABILITY, 1, DisguiseConstraintType.ALWAYS_IGNORE, true)
		});
	}

	// Token: 0x17000F21 RID: 3873
	// (get) Token: 0x06003F99 RID: 16281 RVA: 0x0003F1FB File Offset: 0x0003D3FB
	public override string english_name
	{
		get
		{
			return "Forger";
		}
	}

	// Token: 0x06003F9A RID: 16282 RVA: 0x00016890 File Offset: 0x00014A90
	protected override bool getEnglishNamePrefixOption()
	{
		return false;
	}

	// Token: 0x17000F22 RID: 3874
	// (get) Token: 0x06003F9B RID: 16283 RVA: 0x000C8200 File Offset: 0x000C6400
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"If an ",
				Keywords.ABILITY.toString(),
				" ",
				Keywords.ROLE.toString(),
				" selects me or my ",
				TextHelper.adjacentNeighbours,
				" it will select another non-",
				Keywords.CARDINALLY_ADJACENT.toString(),
				" ",
				Keywords.ROLE.toString(),
				".\n",
				TextHelper.iLieAndPretendSuspected,
				"."
			});
		}
	}

	// Token: 0x17000F23 RID: 3875
	// (get) Token: 0x06003F9C RID: 16284 RVA: 0x000C8294 File Offset: 0x000C6494
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, string.Concat(new string[]
				{
					"When I am ",
					TextHelper.tainted,
					", ",
					TextHelper.arrested,
					" or ",
					Keywords.DEAD.toString(),
					" I do not change the selected targets."
				}))
			};
		}
	}

	// Token: 0x06003F9D RID: 16285 RVA: 0x00020BAC File Offset: 0x0001EDAC
	protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref)
	{
		return CaseHelper.getGoodDisguise(DisguiseTarget.SUSPECTED);
	}

	// Token: 0x17000F24 RID: 3876
	// (get) Token: 0x06003F9E RID: 16286 RVA: 0x00016890 File Offset: 0x00014A90
	public override bool hasInfo
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003F9F RID: 16287 RVA: 0x0002723B File Offset: 0x0002543B
	public override string generateInfoString(CaseSnapshot _snap)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003FA0 RID: 16288 RVA: 0x000C82FC File Offset: 0x000C64FC
	public List<int> changeAbilityTargets(Case _case, Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, List<int> _targets, int _abil_user_address)
	{
		if (base.tainted || base.arrested || base.dead)
		{
			return _targets;
		}
		List<int> list = (from _r in _board.getAdjacentRolesFromGridPos(base.board_position, base.case_ref.board_size)
		select _r.getAddress()).ToList<int>();
		foreach (int num in list)
		{
			Debug.LogError(string.Format("Adjacent address: {0}\n ", num));
		}
		int count = _board.getRolesInPlay().Count;
		List<int> list2 = new List<int>();
		for (int i = 0; i < _targets.Count; i++)
		{
			if (_targets[i] == base.address || list.Contains(_targets[i]))
			{
				list2.Add(_board.getNonAdjacentRolesFromGridPos(base.board_position).ToList<RoleData>().getRandomElementFromList(this.random).getAddress());
			}
			else
			{
				list2.Add(_targets[i]);
			}
		}
		return list2;
	}

	// Token: 0x06003FA1 RID: 16289 RVA: 0x000C8434 File Offset: 0x000C6634
	public List<AbilityData> changeAbilityData(Case _case, Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, List<AbilityData> _data, int _abil_user_address)
	{
		if (base.arrested || base.dead || base.tainted)
		{
			return _data;
		}
		int count = _board.getRolesInPlay().Count;
		List<int> list = (from _r in _board.getAdjacentRolesFromGridPos(base.board_position, base.case_ref.board_size)
		select _r.getAddress()).ToList<int>();
		foreach (AbilityData abilityData in _data)
		{
			AddressAbilityData addressAbilityData = abilityData as AddressAbilityData;
			if (addressAbilityData != null && (addressAbilityData.address == base.address || list.Contains(addressAbilityData.address)))
			{
				addressAbilityData.address = _board.getNonAdjacentRolesFromGridPos(base.board_position).ToList<RoleData>().getRandomElementFromList(this.random).getAddress();
			}
		}
		return _data;
	}

	// Token: 0x06003FA2 RID: 16290 RVA: 0x00016E3B File Offset: 0x0001503B
	public override string getUniqueSaveData()
	{
		return "";
	}

	// Token: 0x17000F25 RID: 3877
	// (get) Token: 0x06003FA3 RID: 16291 RVA: 0x0003F202 File Offset: 0x0003D402
	public override string credits
	{
		get
		{
			return "vitvitcher";
		}
	}
	
}
public class ForgerFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Forger(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Forger(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Forger(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Forger(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
