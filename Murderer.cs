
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
public class Murderer : ModdedOfficeRoleData, IAmClockRole
{

    public static ID ID { get; } = new ID("gvRolesMod", "Murderer");

    public Murderer(Random _random) : base(_random) {}

    public Murderer(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Murderer(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Murderer(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { 		try
		{
			string[] array = _save.unique_data.Split('#', StringSplitOptions.None);
			this.next_kill = int.Parse(array[0]);
			this.killed_targets = array[1].fromStringCommaSeperate();
		}
		catch (Exception arg)
		{
			Debug.LogError(string.Format("Problem loading role {0}! ({1}) Error: {2}", this.role, _save.unique_data, arg));
			this.next_kill = 24;
			this.killed_targets = new List<int>();
		} }

    public static Roles roleValue;
    public override Roles role => roleValue;

    
	// Token: 0x17000E98 RID: 3736
	// (get) Token: 0x06003E22 RID: 15906 RVA: 0x0003E2B4 File Offset: 0x0003C4B4
	public override string english_name
	{
		get
		{
			return "Murderer";
		}
	}

	// Token: 0x17000E99 RID: 3737
	// (get) Token: 0x06003E23 RID: 15907 RVA: 0x000C5110 File Offset: 0x000C3310
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"On the 24th hour, I ",
				Keywords.KILL.toString(),
				" a random ",
				Keywords.CARDINALLY_ADJACENT.toString(),
				" ",
				TextHelper.innocentRole,
				" if possible, reducing your ",
				Keywords.REPUTATION.toString(),
				" by 1 if it is not already ",
				ReputationStatus.POOR.toString(),
				". ",
				TextHelper.iLieAndPretendSuspected
			});
		}
	}

	// Token: 0x06003E24 RID: 15908 RVA: 0x00024234 File Offset: 0x00022434
	public override RoleGenerationConstraints getGenerationConstraints()
	{
		return new RoleGenerationConstraints(new PositionRoleGC(RoleClassifications.INNOCENT, GCPosition.ADJACENT, DisguiseConstraintType.ALWAYS_IGNORE, 1, false, true));
	}

	// Token: 0x17000E9A RID: 3738
	// (get) Token: 0x06003E25 RID: 15909 RVA: 0x000C5198 File Offset: 0x000C3398
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					"When I am ",
					TextHelper.arrested,
					", ",
					Keywords.DEAD.toString(),
					" or ",
					TextHelper.tainted,
					", I do not ",
					Keywords.KILL.toString(),
					"."
				})),
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					"I will always be ",
					Keywords.CARDINALLY_ADJACENT.toString(),
					" to at least 1 ",
					TextHelper.innocentRole,
					"."
				})),
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					string.Concat(new string[]
					{
						"If I fail to ",
						Keywords.KILL.toString(),
						" anybody, I do not reduce your ",
						Keywords.REPUTATION.toString(),
						"."
					})
				}))
			};
		}
	}

	// Token: 0x17000E9B RID: 3739
	// (get) Token: 0x06003E26 RID: 15910 RVA: 0x00029AA0 File Offset: 0x00027CA0
	public override string credits
	{
		get
		{
			return "Wingidon";
		}
	}

	// Token: 0x06003E27 RID: 15911 RVA: 0x00020BAC File Offset: 0x0001EDAC
	protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref)
	{
		return CaseHelper.getGoodDisguise(DisguiseTarget.SUSPECTED);
	}

	// Token: 0x17000E9C RID: 3740
	// (get) Token: 0x06003E28 RID: 15912 RVA: 0x00016890 File Offset: 0x00014A90
	public override bool hasInfo
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003E29 RID: 15913 RVA: 0x0002723B File Offset: 0x0002543B
	public override string generateInfoString(CaseSnapshot _snap)
	{
		throw new NotImplementedException();
	}



	// Token: 0x06003E2A RID: 15914 RVA: 0x000C52B0 File Offset: 0x000C34B0
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onTimePassedAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, int _rep, int _new_time)
	{
		if (base.tainted || base.dead || base.arrested)
		{
			return _board;
		}
		if (_new_time >= this.next_kill && this.next_kill != 9999)
		{
			this.next_kill = 9999;
			List<RoleData> list = (from _r in _board.getAdjacentRolesFromGridPos(base.board_position, base.case_ref.board_size)
			where !_r.getIsDead() && _r.getVisualClassification() == RoleClassifications.INNOCENT
			select _r).ToList<RoleData>();
			if (list.Count == 0)
			{
				return _board;
			}
			RoleData randomElementFromList = list.getRandomElementFromList(this.random);
			ClockCase clockCase = base.case_ref as ClockCase;
			if (clockCase != null && clockCase.reputation_status != ReputationStatus.POOR)
			{
				clockCase.addReputation(-1);
			}
			base.case_ref.killAddress(randomElementFromList.getAddress(), this.maybe<RoleData>());
			this.killed_targets.Add(randomElementFromList.getAddress());
		}
		return _board;
	}

	// Token: 0x06003E2B RID: 15915 RVA: 0x0003E2BB File Offset: 0x0003C4BB
	public override string getUniqueSaveData()
	{
		return this.next_kill.ToString() + "#" + this.killed_targets.toStringCommaSeperated();
	}

	// Token: 0x06003E2C RID: 15916 RVA: 0x0003E2DD File Offset: 0x0003C4DD
	public override string getTruthString()
	{
		if (this.killed_targets.Count == 0)
		{
			return base.getTruthString();
		}
		return TextHelper.killedOneLocalised(this.killed_targets[0]) + "\n" + base.getTruthString();
	}

	// Token: 0x17000E9D RID: 3741
	// (get) Token: 0x06003E2D RID: 15917 RVA: 0x0003E314 File Offset: 0x0003C514
	public override bool has_truth_hover_focus
	{
		get
		{
			return this.killed_targets.Count > 0;
		}
	}

	// Token: 0x06003E2E RID: 15918 RVA: 0x0003E324 File Offset: 0x0003C524
	public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && this.killed_targets.Contains(_occupent.maybe_a.value.getAddress());
	}

	// Token: 0x06003E2F RID: 15919 RVA: 0x0003E34B File Offset: 0x0003C54B
	public override List<RevealLineSettings> getRevealLines(CaseSnapshot _snap)
	{
		if (this.killed_targets.Count != 0)
		{
			return base.getRevealLineToTargets(RevealLineColour.RED, _snap, this.killed_targets);
		}
		return new List<RevealLineSettings>();
	}

	// Token: 0x04001FBC RID: 8124
	private const int kill_hour = 24;

	// Token: 0x04001FBD RID: 8125
	private int next_kill=24;

	// Token: 0x04001FBE RID: 8126
	private List<int> killed_targets = new List<int>();
}
public class MurdererFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Murderer(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Murderer(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Murderer(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Murderer(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
