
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
public class Lecturer : RoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "Lecturer");

    public Lecturer(Random _random) : base(_random) { }

    public Lecturer(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Lecturer(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Lecturer(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { 
		try
		{
			this.tainted_addresses = _save.unique_data.fromStringCommaSeperate();
		}
		catch (Exception arg)
		{
			Debug.LogError(string.Format("Could not load {0}!\nSave: {1}\nError: {2}", this.role, _save.unique_data, arg));
			this.tainted_addresses = new List<int>();
		} }

    public static Roles roleValue;
    public override Roles role => roleValue;

    

	// Token: 0x17000E42 RID: 3650
	// (get) Token: 0x06003D02 RID: 15618 RVA: 0x0003D8F1 File Offset: 0x0003BAF1
	public override string english_name
	{
		get
		{
			return "Lecturer";
		}
	}

	// Token: 0x17000E43 RID: 3651
	// (get) Token: 0x06003D03 RID: 15619 RVA: 0x000C2C68 File Offset: 0x000C0E68
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"I ",
				Keywords.TAINT.toString(),
				" all ",
				TextHelper.innocentRoles,
				" whose ",
				Keywords.ADDRESS.toString(),
				" is a factor of the sum of all ",
				Alignments.EVIL.toString(),
				" ",
				TextHelper.addresses,
				".\n",
				TextHelper.whenInvestigatedIAnnounce,
				" the ",
				Keywords.ADDRESS.toString(),
				" of a role I ",
				TextHelper.tainted,
				".\nStarts ",
				TextHelper.investigated,
				"."
			});
		}
	}

	// Token: 0x17000E44 RID: 3652
	// (get) Token: 0x06003D04 RID: 15620 RVA: 0x000C2D28 File Offset: 0x000C0F28
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, string.Concat(new string[]
				{
					TextHelper.whenIAmLyingOrTainted,
					" I will not ",
					Keywords.TAINT.toString(),
					" any ",
					Keywords.ROLE.toString(),
					" and I will ",
					Keywords.ANNOUNCE.toString(),
					" the ",
					Keywords.ADDRESS.toString(),
					" of a ",
					TextHelper.truthfulRole,
					"."
				}))
			};
		}
	}

	// Token: 0x06003D05 RID: 15621 RVA: 0x000230DE File Offset: 0x000212DE
	public override RoleGenerationConstraints getGenerationConstraints()
	{
		return new RoleGenerationConstraints(new RoleGenerationMarkers[]
		{
			RoleGenerationMarkers.TAINTS
		});
	}

	// Token: 0x17000E45 RID: 3653
	// (get) Token: 0x06003D06 RID: 15622 RVA: 0x0001691C File Offset: 0x00014B1C
	public override bool hasInfo
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003D07 RID: 15623 RVA: 0x000C2DC0 File Offset: 0x000C0FC0
	public override string generateInfoString(CaseSnapshot _snap)
	{
		if (base.has_bad_info)
		{
			List<RoleData> list = (from _r in _snap.board.getRolesInPlay().Values
			where !_r.has_bad_info
			select _r).ToList<RoleData>();
			if (list.Count > 0)
			{
				this.announced_address = list.getRandomElementFromList(this.random).getAddress();
			}
		}
		else if (this.tainted_addresses.Count > 0)
		{
			this.announced_address = this.tainted_addresses.getRandomElementFromList(this.random);
		}
		if (this.announced_address != -1)
		{
			return string.Format("#{0} listened to my lecture", this.announced_address);
		}
		return "No one listened to my lecture!";
	}

	// Token: 0x06003D08 RID: 15624 RVA: 0x0003D8F8 File Offset: 0x0003BAF8
	private string getInfoEnglish(int _data_1, int _data_2)
	{
		return this.getInfoEnglish(_data_1.ToString(), _data_2.ToString());
	}

	// Token: 0x06003D09 RID: 15625 RVA: 0x0003D90E File Offset: 0x0003BB0E
	private string getInfoEnglish(string _data_1, string _data_2)
	{
		return string.Concat(new string[]
		{
			"My target is #",
			_data_1,
			" or #",
			_data_2,
			"."
		});
	}

	// Token: 0x06003D0A RID: 15626 RVA: 0x0002896A File Offset: 0x00026B6A
	private string getInfoLateEnglish()
	{
		return "I arrived late. I have no targets.";
	}

	// Token: 0x06003D0B RID: 15627 RVA: 0x0003D93B File Offset: 0x0003BB3B
	public override string getTruthString()
	{
		return ((this.tainted_addresses.Count > 0) ? (TextHelper.taintedManyLocalised(this.tainted_addresses) + "\n") : "") + base.getTruthString();
	}

	// Token: 0x17000E46 RID: 3654
	// (get) Token: 0x06003D0C RID: 15628 RVA: 0x0003D972 File Offset: 0x0003BB72
	public override bool has_truth_hover_focus
	{
		get
		{
			return this.tainted_addresses.Count > 0;
		}
	}

	// Token: 0x06003D0D RID: 15629 RVA: 0x0003D982 File Offset: 0x0003BB82
	public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && this.tainted_addresses.Contains(_occupent.maybe_a.value.getAddress());
	}

	// Token: 0x06003D0E RID: 15630 RVA: 0x0003D9A9 File Offset: 0x0003BBA9
	public override List<RevealLineSettings> getRevealLines(CaseSnapshot _snap)
	{
		if (this.tainted_addresses.Count != 0)
		{
			return base.getRevealLineToTargets(RevealLineColour.PURPLE, _snap, this.tainted_addresses);
		}
		return base.getRevealLines(_snap);
	}

	// Token: 0x17000E47 RID: 3655
	// (get) Token: 0x06003D0F RID: 15631 RVA: 0x0001691C File Offset: 0x00014B1C
	public override bool has_hover_focus
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003D10 RID: 15632 RVA: 0x0003D9CE File Offset: 0x0003BBCE
	public override bool checkHoverFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && this.announced_address == _occupent.maybe_a.value.getAddress();
	}
public override int execution_order
	{
		get
		{
			return 20015;
		}
	}
	// Token: 0x06003D11 RID: 15633 RVA: 0x000C2E7C File Offset: 0x000C107C
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, List<RoleData> _suspects)
	{
		base.setInvestigatedOuter(false);
		if (base.has_bad_info)
		{
			return _board;
		}
		int num = (from _e in _board.getRolesInPlay().Values
		where _e.getVisualAlignment() == Alignments.EVIL
		select _e.getAddress()).ToList<int>().Aggregate(0, (int _a, int _b) => _a += _b);
		foreach (RoleData roleData in _board.getRolesInPlay().Values)
		{
			if (roleData.getVisualClassification() == RoleClassifications.INNOCENT && num % roleData.getAddress() == 0)
			{
				roleData.setTainted(true);
				this.tainted_addresses.Add(roleData.getAddress());
			}
		}
		return _board;
	}

	// Token: 0x06003D12 RID: 15634 RVA: 0x0003D9F2 File Offset: 0x0003BBF2
	public override string getUniqueSaveData()
	{
		return this.tainted_addresses.toStringCommaSeperated();
	}

	// Token: 0x17000E48 RID: 3656
	// (get) Token: 0x06003D13 RID: 15635 RVA: 0x0003D9FF File Offset: 0x0003BBFF
	private string loc_info_late_key
	{
		get
		{
			return string.Format("{0} [late_info]", this.role);
		}
	}

	// Token: 0x17000E49 RID: 3657
	// (get) Token: 0x06003D14 RID: 15636 RVA: 0x00022888 File Offset: 0x00020A88
	public override string credits
	{
		get
		{
			return "gv";
		}
	}

	// Token: 0x04001F54 RID: 8020
	private List<int> tainted_addresses = new List<int>();

	// Token: 0x04001F55 RID: 8021
	private int announced_address = -1;
}
public class LecturerFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Lecturer(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Lecturer(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Lecturer(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Lecturer(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
