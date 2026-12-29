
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
public class Newscaster : RoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "Newscaster");

    public Newscaster(Random _random) : base(_random) { }

    public Newscaster(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Newscaster(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Newscaster(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { 
		try
		{
			string[] array = _save.unique_data.Split(',', StringSplitOptions.None);
			this.addresses_said = new int[]
			{
				int.Parse(array[0]),
				int.Parse(array[1]),
				int.Parse(array[2])
			};
		}
		catch (Exception arg)
		{
			Debug.LogError(string.Format("Failed to load {0}! '{1}' | Error: {2}", this.role, _save.unique_data, arg));
			this.addresses_said = new int[]
			{
				-1,
				-1,
				-1
			};
		} }

    public static Roles roleValue;
    public override Roles role => roleValue;

    
public override string english_name
	{
		get
		{
			return "Newscaster";
		}
	}

	// Token: 0x17000EC5 RID: 3781
	// (get) Token: 0x06003E94 RID: 16020 RVA: 0x000C5E34 File Offset: 0x000C4034
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				TextHelper.whenInvestigated,
				", I ",
				Keywords.ANNOUNCE.toString(),
				" three ",
				TextHelper.addresses,
				".\nOne ",
				Keywords.ADDRESS.toString(),
				" leads to a ",
				TextHelper.taintedRole,
				", one leads to a ",
				TextHelper.lying,
				" ",
				Keywords.ROLE.toString(),
				", and one leads to a ",
				TextHelper.truthfulRole,
				"."
			});
		}
	}

	// Token: 0x17000EC6 RID: 3782
	// (get) Token: 0x06003E95 RID: 16021 RVA: 0x000C5ED8 File Offset: 0x000C40D8
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, string.Concat(new string[]
				{
					TextHelper.whenIAmLyingOrTainted,
					" I ",
					Keywords.ANNOUNCE.toString(),
					" three ",
					TextHelper.addresses,
					", all ",
					TextHelper.addresses,
					" are ",
					TextHelper.truthfulRoles,
					"."
				})),
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, string.Concat(new string[]
				{
					" If I can't find three ",
					TextHelper.addresses,
					" satisfying those conditions I ",
					Keywords.ANNOUNCE.toString(),
					" \"All is well today.\"",
					"."
				}))
			};
		}
	}

	// Token: 0x17000EC7 RID: 3783
	// (get) Token: 0x06003E96 RID: 16022 RVA: 0x0001691C File Offset: 0x00014B1C
	public override bool hasInfo
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000EC8 RID: 3784
	// (get) Token: 0x06003E97 RID: 16023 RVA: 0x0001691C File Offset: 0x00014B1C
	public override bool has_hover_focus
	{
		get
		{
			return true;
		}
	}
	public override string credits
	{
		get
		{
			return "gv";
		}
	}
	// Token: 0x06003E98 RID: 16024 RVA: 0x0003E72F File Offset: 0x0003C92F
	public override bool checkHoverFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && this.addresses_said.Contains(_occupent.maybe_a.value.getAddress());
	}

	// Token: 0x06003E99 RID: 16025 RVA: 0x000C5FA0 File Offset: 0x000C41A0
	public override string generateInfoString(CaseSnapshot _snap)
	{
		List<RoleData> list = (from _e in _snap.board.getRolesInPlay().Values
		where !_e.has_bad_info
		select _e).ToList<RoleData>();
		List<RoleData> list2 = (from _e in _snap.board.getRolesInPlay().Values
		where _e.getIsLying() && _e.getAddress() != base.address
		select _e).ToList<RoleData>();
		List<RoleData> list3 = (from _e in _snap.board.getRolesInPlay().Values
		where _e.getIsTainted() && _e.getAddress() != base.address
		select _e).ToList<RoleData>();
		List<int> list4 = new List<int>();
		if (base.has_bad_info)
		{
			list.shuffle(this.random);
			if (list.Count < 3)
			{
				return "All is well today.";
			}
			list4.Add(list[0].getAddress());
			list4.Add(list[1].getAddress());
			list4.Add(list[2].getAddress());
		}
		else
		{
			list.shuffle(this.random);
			list2.shuffle(this.random);
			list3.shuffle(this.random);
			if (list.Count == 0 || list2.Count == 0 || list3.Count == 0)
			{
				return "All is well today.";
			}
			list4.Add(list[0].getAddress());
			list4.Add(list3[0].getAddress());
			list4.Add(list2[0].getAddress());
		}
		list4.Sort();
		this.addresses_said = list4.ToArray();
		return string.Format("The headlines today! #{0}, #{1}, #{2}.", list4[0], list4[1], list4[2]);
	}

	// Token: 0x06003E9A RID: 16026 RVA: 0x000C6150 File Offset: 0x000C4350
	private string infoString(List<int> _addresses)
	{
		if (_addresses[0] != -1)
		{
			return base.checkTranslationWithReplace(() => this.getInfoEnglish(_addresses[0], _addresses[1], _addresses[2]), new int[]
			{
				_addresses[0],
				_addresses[1],
				_addresses[2]
			});
		}
		return base.checkTranslationWithReplace(this.loc_no_meddler_info_key, () => this.getInfoNoMeddlerEnglish(_addresses[1].ToString(), _addresses[2].ToString()), new int[]
		{
			_addresses[1],
			_addresses[2]
		});
	}

	// Token: 0x06003E9B RID: 16027 RVA: 0x0003E756 File Offset: 0x0003C956
	private string getInfoEnglish(int _data_1, int _data_2, int _data_3)
	{
		return this.getInfoEnglish(_data_1.ToString(), _data_2.ToString(), _data_3.ToString());
	}

	// Token: 0x06003E9C RID: 16028 RVA: 0x0003E773 File Offset: 0x0003C973
	private string getInfoEnglish(string _data_1, string _data_2, string _data_3)
	{
		return string.Concat(new string[]
		{
			"The forecast today! #",
			_data_1,
			", #",
			_data_2,
			", #",
			_data_3,
			"."
		});
	}

	// Token: 0x06003E9D RID: 16029 RVA: 0x0003E7AC File Offset: 0x0003C9AC
	private string getInfoNoMeddlerEnglish(string _data_2, string _data_3)
	{
		return string.Concat(new string[]
		{
			"The forecast today! No meddler!, #",
			_data_2,
			", #",
			_data_3,
			"."
		});
	}

	// Token: 0x06003E9E RID: 16030 RVA: 0x0003E7D9 File Offset: 0x0003C9D9
	public RoleData createAndForceSetInfo(List<int> _addresses)
	{
		base.info_string = this.infoString(_addresses).maybe<string>();
		this.addresses_said = _addresses.ToArray();
		return this;
	}

	// Token: 0x06003E9F RID: 16031 RVA: 0x00016890 File Offset: 0x00014A90
	protected override Alignments getStartingAlignment()
	{
		return Alignments.GOOD;
	}

	// Token: 0x06003EA0 RID: 16032 RVA: 0x00016890 File Offset: 0x00014A90
	protected override RoleClassifications getStartingClassification()
	{
		return RoleClassifications.INNOCENT;
	}

	// Token: 0x06003EA1 RID: 16033 RVA: 0x0003E7FA File Offset: 0x0003C9FA
	public override string getUniqueSaveData()
	{
		return string.Format("{0},{1},{2}", this.addresses_said[0], this.addresses_said[1], this.addresses_said[2]);
	}

	// Token: 0x17000EC9 RID: 3785
	// (get) Token: 0x06003EA2 RID: 16034 RVA: 0x0003E82D File Offset: 0x0003CA2D
	private string loc_no_meddler_info_key
	{
		get
		{
			return string.Format("{0} [info_nm]", this.role);
		}
	}

	// Token: 0x06003EA5 RID: 16037 RVA: 0x0003E87E File Offset: 0x0003CA7E
	public override RoleGenerationConstraints getGenerationConstraints()
	{
		return new RoleGenerationConstraints(new List<AdvancedGenerationConstraint>
		{
			new InPlayRequireRoleGC(RoleGenerationMarkers.TAINTS, 1, DisguiseConstraintType.IGNORE_WHEN_LYING, true),
			new LeadRequireGC(new List<RoleClassifications>
			{
				RoleClassifications.MEDDLER,
				RoleClassifications.UNDERLING
			}, RoleGenerationMarkers.TAINTS, 2, true)
		});
	}

	// Token: 0x04001FCA RID: 8138
	private int[] addresses_said = new int[]
	{
		-1,
		-1,
		-1
	};

}
public class NewscasterFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Newscaster(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Newscaster(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Newscaster(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Newscaster(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
