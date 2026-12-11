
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
public class Tamer : RoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "Tamer");

    public Tamer(Random _random) : base(_random) { }

    public Tamer(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Tamer(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Tamer(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { 
		try
		{
			this.target_address = int.Parse(_save.unique_data);
		}
		catch (Exception arg)
		{
			Debug.LogError(string.Format("Failed to load {0}! ({1}) Error: {2}", this.role, _save.unique_data, arg));
		} }

    public static Roles roleValue;
    public override Roles role => roleValue;

    public override string english_name
	{
		get
		{
			return "Tamer";
		}
	}

	// Token: 0x17000EA6 RID: 3750
	// (get) Token: 0x06003E4C RID: 15948 RVA: 0x000C5770 File Offset: 0x000C3970
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"At the start of the ",
				Keywords.CASE.toString(),
				", I turn a random ",
				Keywords.SURROUNDING.toString(),
				" ",
				TextHelper.underlingRole,
				" ",
				Alignments.GOOD.toString(),
				". Other ",
				TextHelper.roles,
				" cannot ",
				Keywords.PRETEND.toString(),
				" to be me."
			});
		}
	}

	// Token: 0x17000EA7 RID: 3751
	// (get) Token: 0x06003E4D RID: 15949 RVA: 0x000C5800 File Offset: 0x000C3A00
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, TextHelper.whenIAmTainted + ", my ability does not work."),
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					"If ",
					Keywords.TRUTHFUL.toString(),
					", I will always be ",
					Keywords.SURROUNDING.toString(),
					" at least one ",
					TextHelper.underlingRole,
					"."
				})),
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					"I check the true ",
					Keywords.ALIGNMENT.toString(),
					" and ",
					Keywords.CLASSIFICATION.toString(),
					" of my targets, ignoring what other ",
					TextHelper.roles,
					" would normally consider them to be."
				}))
			};
		}
	}

	// Token: 0x17000EA8 RID: 3752
	// (get) Token: 0x06003E4E RID: 15950 RVA: 0x00016890 File Offset: 0x00014A90
	public override bool hasInfo
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000EA9 RID: 3753
	// (get) Token: 0x06003E4F RID: 15951 RVA: 0x00016890 File Offset: 0x00014A90
	public override bool can_be_disguise
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003E50 RID: 15952 RVA: 0x0002723B File Offset: 0x0002543B
	public override string generateInfoString(CaseSnapshot _snap)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003E51 RID: 15953 RVA: 0x0003E4A8 File Offset: 0x0003C6A8
	public override string getTruthString()
	{
		if (this.target_address != -1)
		{
			return this.getTruthEnglish(this.target_address.ToString());
		}
		if (base.tainted)
		{
			return "I was tainted and could not tame anything.";
		}
		return "";
	}

	// Token: 0x06003E52 RID: 15954 RVA: 0x000C58D8 File Offset: 0x000C3AD8
	private string getTruthEnglish(string _data)
	{
		if (_data == "-1")
		{
			return "I... very much did NOT tame #" + _data + ", what is happening...";
		}
		if (_data == "-2")
		{
			return "Something went wrong during case setup.";
		}
		return "I tamed #" + _data + ".";
	}

	// Token: 0x17000EAA RID: 3754
	// (get) Token: 0x06003E53 RID: 15955 RVA: 0x0003E4D8 File Offset: 0x0003C6D8
	public override bool has_truth_hover_focus
	{
		get
		{
			return this.target_address > 0;
		}
	}

	// Token: 0x06003E54 RID: 15956 RVA: 0x0003E4E3 File Offset: 0x0003C6E3
	public override bool checkEndHoverTruthFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && _occupent.maybe_a.value.getAddress() == this.target_address;
	}

	// Token: 0x06003E55 RID: 15957 RVA: 0x0003E507 File Offset: 0x0003C707
	public override List<RevealLineSettings> getRevealLines(CaseSnapshot _snap)
	{
		if (this.target_address != -1)
		{
			return base.getRevealLineToTarget(this.target_address, RevealLineColour.WHITE, _snap);
		}
		return new List<RevealLineSettings>();
	}

	// Token: 0x06003E56 RID: 15958 RVA: 0x00016890 File Offset: 0x00014A90
	protected override Alignments getStartingAlignment()
	{
		return Alignments.GOOD;
	}

	// Token: 0x06003E57 RID: 15959 RVA: 0x0001691C File Offset: 0x00014B1C
	protected override RoleClassifications getStartingClassification()
	{
		return RoleClassifications.MEDDLER;
	}

	// Token: 0x06003E58 RID: 15960 RVA: 0x0003E526 File Offset: 0x0003C726
	public override string getUniqueSaveData()
	{
		return string.Format("{0}", this.target_address);
	}

	// Token: 0x06003E59 RID: 15961 RVA: 0x0003E53D File Offset: 0x0003C73D
	public override RoleGenerationConstraints getGenerationConstraints()
	{
		return new RoleGenerationConstraints(new List<AdvancedGenerationConstraint>
		{
			new ClassificationRatioGC(RoleClassifications.UNDERLING, 2, DisguiseConstraintType.IGNORE_WHEN_LYING),
			new PositionRoleGC(RoleClassifications.UNDERLING, GCPosition.SURROUNDING, DisguiseConstraintType.IGNORE_WHEN_LYING, 1, false, true)
		});
	}

	// Token: 0x06003E5A RID: 15962 RVA: 0x000C5928 File Offset: 0x000C3B28
	protected override Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> onRoundStartAction(Dictionary<Vector2Int, Maybe<Either<RoleData, LocationData>>> _board, CaseActionPayload _payload, List<RoleData> _suspects)
	{
		if (base.lying || base.tainted)
		{
			return _board;
		}
		List<RoleData> list = (from _r in _board.getSurroundingRolesFromGridPos(base.board_position, base.case_ref.board_size)
		where _r.getTrueClassification() == RoleClassifications.UNDERLING && _r.getTrueAlignment() == Alignments.EVIL
		select _r).ToList<RoleData>();
		if (list.Count == 0)
		{
			this.target_address = -2;
			return _board;
		}
		RoleData randomElementFromList = list.getRandomElementFromList(this.random);
		if (randomElementFromList == null)
		{
			this.target_address = -2;
			return _board;
		}
		this.target_address = randomElementFromList.getAddress();
		randomElementFromList.setAlignment(Alignments.GOOD);
		return _board;
	}

	// Token: 0x17000EAB RID: 3755
	// (get) Token: 0x06003E5B RID: 15963 RVA: 0x00029AA0 File Offset: 0x00027CA0
	public override string credits
	{
		get
		{
			return "Wingidon";
		}
	}

	// Token: 0x04001FC6 RID: 8134
	private int target_address = -1;
}
public class TamerFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Tamer(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Tamer(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Tamer(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Tamer(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
