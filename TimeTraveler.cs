using System;
using System.Collections.Generic;
using System.Linq;
using DMF_Lib;
using GRGLib.Maybe;
using GRGLib.Serializable;
using Save;
using UnityEngine;
using GRGLib.Extensions.Random;
using Random = System.Random;


	// Token: 0x02000005 RID: 5
public class TimeTraveler : RoleData
{
    // Token: 0x17000007 RID: 7
    // (get) Token: 0x0600000D RID: 13
    public static ID ID { get; } = new ID("gvRolesMod", "TimeTraveler");

    // Token: 0x0600000E RID: 14
    public TimeTraveler(Random _random) : base(_random)
    {
    }

    // Token: 0x0600000F RID: 15
    public TimeTraveler(Random _random, RoleData _true_self) : base(_random, _true_self)
    {
    }

    // Token: 0x06000010 RID: 16
    public TimeTraveler(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags)
    {
    }

    // Token: 0x06000011 RID: 17
    public TimeTraveler(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save)
    {
		this.to_announce = (from _r in _save.unique_data.fromStringCommaSeperate()
		select (Roles)_r).ToList<Roles>();
    }

    // Token: 0x17000008 RID: 8
    // (get) Token: 0x06000012 RID: 18
    public override Roles role
    {
        get
        {
            return TimeTraveler.roleValue;
        }
    }

    // Token: 0x17000009 RID: 9
    // (get) Token: 0x06000013 RID: 19
    public override string english_name
    {
        get
        {
            return "Time Traveler";
        }
    }

    // Token: 0x1700000A RID: 10
    // (get) Token: 0x06000014 RID: 20
    public override string english_description
    {
        get
        {
            return string.Concat(new string[]
            {
                "When investigated, I name two suspects I saw get ",
                TextHelper.arrested,
                " in the future. One of them is ",
                Alignments.EVIL.toString(),
                "."
            });
        }
    }

    // Token: 0x06000015 RID: 21
    protected override Alignments getStartingAlignment()
    {
        return Alignments.GOOD;
    }

    // Token: 0x06000016 RID: 22
    protected override RoleClassifications getStartingClassification()
    {
        return RoleClassifications.INNOCENT;
    }

    // Token: 0x06000017 RID: 23
    public override RoleGenerationConstraints getGenerationConstraints()
    {
        return new RoleGenerationConstraints();
    }

    // Token: 0x1700000B RID: 11
    // (get) Token: 0x06000018 RID: 24
    public override bool hasInfo
    {
        get
        {
            return true;
        }
    }

    // Token: 0x06000019 RID: 25
   public override string generateInfoString(CaseSnapshot _snap)
	{
		bool flag = this.savedStatement != null;
		string result;
		if (flag)
		{
			result = this.savedStatement;
		}
		else
		{
			List<Roles> list = (from r in _snap.board.getRolesInPlay().Values
			where r.getAddress() != base.getAddress()
			select r.getVisualAppearance()).ToList<Roles>();
			List<Roles> evils_appearances = (from r in _snap.board.getRolesInPlay().Values
			where r.getVisualAlignment() == Alignments.EVIL
			select r.getVisualAppearance()).ToList<Roles>();
			List<Roles> good_only = (from r in _snap.board.getRolesInPlay().Values
			where r.getVisualAlignment() == Alignments.GOOD && !evils_appearances.Contains(r.getVisualAppearance()) && r.getAddress() != this.getAddress()
			select r.getVisualAppearance()).ToList<Roles>();
			if (!list.Contains(base.getVisualAppearance()) && evils_appearances.Contains(base.getVisualAppearance()))
			{
				evils_appearances.Remove(base.getVisualAppearance());
			}
			to_announce = new List<Roles>();
			string blank_info = "The future is... blank. Weird.";
			if (!base.has_bad_info)
			{
				if (evils_appearances.Count == 0 || list.Count < 2)
				{
					return this.savedStatement = blank_info;
				}
				to_announce.Add( evils_appearances.getRandomElementFromList(random));
				list.Remove(to_announce.First());
				to_announce.Add(list.getRandomElementFromList(random));
			}
			else
			{
				if (good_only.Count < 2)
				{
					return this.savedStatement = blank_info;
				}
				to_announce.Add( good_only.getRandomElementFromList(random));
				good_only.Remove(to_announce.First());
				to_announce.Add(good_only.getRandomElementFromList(random));
			}
			to_announce.shuffle(random);
			if (to_announce.Count<2)
				{return this.savedStatement = blank_info;}
			string name_coloured = to_announce[0].toString();
			string name_coloured2 = to_announce[1].toString();
			result = (this.savedStatement = string.Concat(new string[]
			{
				"I've been to the future. Either the ",
				name_coloured,
				" or the ",
				name_coloured2,
				" ends up in handcuffs."
			}));
		}
		return result;
	}

    // Token: 0x0600001A RID: 26
    public override string getUniqueSaveData()
    {
		return (from _r in this.to_announce
		select (int)_r).ToList<int>().toStringCommaSeperated();
    }

    // Token: 0x17000015 RID: 21
    // (get) Token: 0x06000044 RID: 68
    public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
    {
        get
        {
            return new List<ValueTuple<DescriptionType, string>>
            {
                new ValueTuple<DescriptionType, string>(DescriptionType.LYING_OR_TAINTED, string.Concat(new string[]
                {
                    TextHelper.whenIAmLyingOrTainted,
                    ", both of the ",
                    TextHelper.roles,
                    " I ",
                    Keywords.ANNOUNCE.toString(),
                    " are good."
                })),
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					"I ",
					Keywords.ANNOUNCE.toString(),
					" the ",
					Keywords.APPEARANCE.toString(),
					" of the ",
					TextHelper.roles,
					" I am talking about."
				}))
            };
        }
    }

    // Token: 0x1700001D RID: 29
    // (get) Token: 0x06000068 RID: 104
    public override string credits
    {
        get
        {
            return "7dni";
        }
    }
	public override bool has_hover_focus
	{
		get
		{
			return this.to_announce.Count>0;
		}
	}

	// Token: 0x0600199A RID: 6554 RVA: 0x000778D0 File Offset: 0x00075AD0
	public override bool checkHoverFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && _occupent.maybe_a.value.getIsInvestigated() && !_occupent.maybe_a.value.getIsArrested() &&  to_announce.Contains(_occupent.maybe_a.value.getVisualRole().role) && !_occupent.maybe_a.value.getIsObscured();
	}
    // Token: 0x04000006 RID: 6
    public static Roles roleValue;

    // Token: 0x04000007 RID: 7
    private string savedStatement;
    private List<Roles> to_announce = new List<Roles>();

}
public class TimeTravelerFactory : IRoleDataFactory
	{
		// Token: 0x0600001C RID: 28 RVA: 0x000023B5 File Offset: 0x000005B5
		public RoleData CreateEmpty()
		{
			return new TimeTraveler(new Random());
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000023C1 File Offset: 0x000005C1
		public RoleData CreateSetRole(int address, ValueTuple<int, int> boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
		{
			return new TimeTraveler(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000023E0 File Offset: 0x000005E0
		public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
		{
			return new TimeTraveler(_save, new Maybe<RoleInfoSave>(), new Maybe<RoleDataSave>(), _rand, (RoleDataSave _rs) => _rs.disguiseFromSave(_rand));
		}

		// Token: 0x0600001F RID: 31 RVA: 0x0000241C File Offset: 0x0000061C
		public RoleData fromSave(RoleSave _save, Random _rand)
		{
			return new TimeTraveler(_save.data, _save.info.maybe<RoleInfoSave>(), _save.disguise, _rand, (RoleDataSave _rs) => _rs.disguiseFromSave(_rand));
		}
	}