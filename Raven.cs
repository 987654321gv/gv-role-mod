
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
public class Raven : RoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "Raven");

    public Raven(Random _random) : base(_random) { }

    public Raven(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Raven(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Raven(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) {  }

    public static Roles roleValue;
    public override Roles role => roleValue;

    public override string english_name
	{
		get
		{
			return "Raven";
		}
	}

	// Token: 0x17000EEE RID: 3822
	// (get) Token: 0x06003F0A RID: 16138 RVA: 0x000C6D0C File Offset: 0x000C4F0C
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"I ",
				Keywords.ANNOUNCE.toString(),
				" how many ",
				TextHelper.evilRoles,
				" are ",
				Keywords.CARDINALLY_ADJACENT.toString(),
				" to ",
				Keywords.DEAD.toString(),
				" ",
				TextHelper.roles,
				"."
			});
		}
	}

	// Token: 0x17000EEF RID: 3823
	// (get) Token: 0x06003F0B RID: 16139 RVA: 0x000C6D8C File Offset: 0x000C4F8C
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					"I update my announcement when a role ",
					TextHelper.dies,
					"."
				})),
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, string.Concat(new string[]
				{
					TextHelper.whenIAmLyingOrTainted,
					" I ",
					Keywords.ANNOUNCE.toString(),
					" a number between 0 and the number of ",
					Keywords.IN_PLAY.toString(),
					" ",
					TextHelper.evilRoles,
					" that is incorrect."
				})),
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					"I will say \"There is no death yet.\" if no ",
					TextHelper.roles,
					" are ",
					Keywords.DEAD.toString(),
					" regardless of if I am ",
					TextHelper.lyingOrTainted,
					"."
				}))
			};
		}
	}

	// Token: 0x17000EF0 RID: 3824
	// (get) Token: 0x06003F0C RID: 16140 RVA: 0x0001691C File Offset: 0x00014B1C
	public override bool hasInfo
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000EF1 RID: 3825
	// (get) Token: 0x06003F0D RID: 16141 RVA: 0x0001691C File Offset: 0x00014B1C
	public override bool has_hover_focus
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003F0E RID: 16142 RVA: 0x000C6E84 File Offset: 0x000C5084
	public override bool checkHoverFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		List<RoleData> list = (from _e in _snap.board.getRolesInPlay().Values
		where _e.getIsDead()
		select _e).ToList<RoleData>();
		List<Vector2Int> list2 = new List<Vector2Int>();
		foreach (RoleData roleData in list)
		{
			list2.AddRange(roleData.getBoardPosition().getCardinalNeighboursFromPositionWithinGrid(base.case_ref.board_size));
		}
		return _occupent.is_a && list2.Contains(_position);
	}

	// Token: 0x06003F0F RID: 16143 RVA: 0x000C6F38 File Offset: 0x000C5138
	public override string generateInfoString(CaseSnapshot _snap)
	{
		List<RoleData> list = (from _e in _snap.board.getRolesInPlay().Values
		where _e.getIsDead()
		select _e).ToList<RoleData>();
		List<RoleData> list2 = new List<RoleData>();
		List<RoleData> list3 = new List<RoleData>();
		foreach (RoleData roleData in list)
		{
			foreach (RoleData item in (from _e in _snap.board.getAdjacentRolesFromGridPos(roleData.getBoardPosition(), base.case_ref.board_size)
			where _e.getVisualAlignment() == Alignments.EVIL
			select _e).ToList<RoleData>())
			{
				if (!list2.Contains(item))
				{
					list2.Add(item);
				}
			}
		}
		foreach (RoleData roleData2 in list)
		{
			foreach (RoleData item2 in (from _e in _snap.board.getAdjacentRolesFromGridPos(roleData2.getBoardPosition(), base.case_ref.board_size)
			select _e).ToList<RoleData>())
			{
				if (!list3.Contains(item2))
				{
					list3.Add(item2);
				}
			}
		}
		int count = list2.Count;
		int count2 = list3.Count;
		this.isanotherdead = (list.Count > 0);
		if (base.has_bad_info)
		{
			int count3 = _snap.board.getRolesInPlayOfAlignment(Alignments.EVIL).Count;
			float num = (float)this.random.NextDouble() - 0.5f;
			int num2 = (int)(Math.Ceiling(Math.Log((double)(1f / (2f * Math.Abs(num))), 2.0) + 1.0) * (double)(num / Math.Abs(num))) + count;
			if (num2 < this.lastsaidnumber)
			{
				num2 = this.lastsaidnumber;
			}
			if (num2 > count3)
			{
				num2 = count3;
			}
			if (num2 > count2)
			{
				num2 = count2;
			}
			if (num2 == count)
			{
				num2--;
			}
			if (num2 <= -1)
			{
				num2++;
				if (num2 == count)
				{
					num2++;
				}
			}
			this.lastsaidnumber = num2;
			return this.infoString(num2);
		}
		this.lastsaidnumber = count;
		return this.infoString(count);
	}

	// Token: 0x06003F10 RID: 16144 RVA: 0x00016E3B File Offset: 0x0001503B
	public override string getUniqueSaveData()
	{
		return "";
	}

	// Token: 0x06003F11 RID: 16145 RVA: 0x0003EC99 File Offset: 0x0003CE99
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onKillAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, int _murdered_address, Maybe<RoleData> _killer)
	{
		if (base.dead)
		{
			return _board;
		}
		this.isanotherdead = true;
		base.resetInfo();
		return _board;
	}

	// Token: 0x06003F12 RID: 16146 RVA: 0x0003ECB3 File Offset: 0x0003CEB3
	private string infoString(int _evil_clients)
	{
		return this.getInfoEnglish(_evil_clients.ToString());
	}

	// Token: 0x06003F13 RID: 16147 RVA: 0x0003ECC2 File Offset: 0x0003CEC2
	private string getInfoEnglish(string _data)
	{
		if (!this.isanotherdead)
		{
			return "There is no death yet.";
		}
		if (int.Parse(_data) == 1)
		{
			return _data + " Evil is next to the dead.";
		}
		return _data + " Evils are next to the dead.";
	}

	// Token: 0x17000EF2 RID: 3826
	// (get) Token: 0x06003F14 RID: 16148 RVA: 0x0003DC26 File Offset: 0x0003BE26
	public override string credits
	{
		get
		{
			return "5KBird";
		}
	}



	// Token: 0x06003F16 RID: 16150 RVA: 0x0003ECF2 File Offset: 0x0003CEF2
	public override RoleGenerationConstraints getGenerationConstraints()
	{
		return new RoleGenerationConstraints(new InPlayRequireRoleGC(Apparition.roleValue, DisguiseConstraintType.ALWAYS_IGNORE, true));
	}

	// Token: 0x04001FE5 RID: 8165
	private Vector2 savedboardpos;

	// Token: 0x04001FE6 RID: 8166
	private bool isanotherdead;

	// Token: 0x04001FE7 RID: 8167
	private int lastsaidnumber;
}
public class RavenFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Raven(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Raven(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Raven(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Raven(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
