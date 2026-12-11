using System;
using System.Collections.Generic;
using System.Linq;
using DMF_Lib;
using GRGLib.Maybe;
using GRGLib.Serializable;
using Save;
using UnityEngine;
using Random = System.Random;

public class Scout : RoleData
{
    public static ID ID { get; } = new ID("gvRolesMod", "Scout");

    public Scout(Random _random) : base(_random) { }

    public Scout(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Scout(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

    public Scout(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { }


    public static Roles roleValue;
    public override Roles role
    {
        get
        {
            return Scout.roleValue;
        }
    }

    public override string english_name
	{
		get
		{
			return "Scout";
		}
	}


    public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				TextHelper.whenInvestigated,
				", I ",
				Keywords.ANNOUNCE.toString(),
				" how many of my ",	
				TextHelper.surroundingNeighbours,
				" are ",
				Alignments.GOOD.toString(),
				"."
			});
		}
	}

public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, TextHelper.whenIAmLyingOrTainted + " I " + Keywords.ANNOUNCE.toString() + " a number between 0 and 5 that is incorrect.")
			};
		}
	}

    public override bool hasInfo => true;

	private string infoString(int _good_neighbours)
	{
		return base.checkTranslationWithPlural(new Func<string, string>(this.getInfoEnglish), _good_neighbours);
	}
    public override string generateInfoString(CaseSnapshot _snap)
	{
		int num = _snap.board.getSurroundingRolesFromGridPos(base.board_position, base.case_ref.board_size).Where(delegate(RoleData _e)
		{
			return _e.getVisualAlignment() == Alignments.GOOD;
		}).Count<RoleData>();
		if (base.has_bad_info)
		{
			int num2 = this.random.Next(0, 6);
			if (num == num2)
			{
				num2--;
			}
			if (num2 == -1)
			{
				num2 = this.random.Next(1, 6);
			}
			return this.infoString(num2);
		}
		return this.infoString(num);
	}
	public override bool has_hover_focus
	{
		get
		{
			return true;
		}
	}
	public override bool checkHoverFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && base.board_position.getSurroundingPositions().Contains(_position);
	}
	private string getInfoEnglish(int _data)
	{
		return this.getInfoEnglish(_data.ToString());
	}

	// Token: 0x06001C30 RID: 7216 RVA: 0x000283D3 File Offset: 0x000265D3
	private string getInfoEnglish(string _data)
	{
		return _data + " good neighbour{#/s} surround me.";
	}

	// Token: 0x06001C31 RID: 7217 RVA: 0x000283E5 File Offset: 0x000265E5
	public RoleData createAndForceSetInfo(int _good_neighbours)
	{
		base.info_string = this.infoString(_good_neighbours).maybe<string>();
		return this;
	}

	// Token: 0x06001C32 RID: 7218 RVA: 0x00016890 File Offset: 0x00014A90
	protected override Alignments getStartingAlignment()
	{
		return Alignments.GOOD;
	}

	// Token: 0x06001C33 RID: 7219 RVA: 0x00016890 File Offset: 0x00014A90
	protected override RoleClassifications getStartingClassification()
	{
		return RoleClassifications.INNOCENT;
	}

	// Token: 0x06001C34 RID: 7220 RVA: 0x00016E3B File Offset: 0x0001503B
	public override string getUniqueSaveData()
	{
		return "";
	}
	public override string credits
	{
		get
		{
			return "1zaiah";
		}
	}
}

public class ScoutFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Scout(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Scout(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }

    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Scout(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Scout(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
