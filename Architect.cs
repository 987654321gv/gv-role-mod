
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
public class Architect : RoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "Architect");

    public Architect(Random _random) : base(_random) { }

    public Architect(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Architect(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Architect(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { this.last_said = RoleHelper.tryLoadSingleValueFromUniqueData(this.role, _save, -1); }

    public static Roles roleValue;
    public override Roles role => roleValue;

    // Token: 0x17000E91 RID: 3729
    // (get) Token: 0x06003E11 RID: 15889 RVA: 0x0003E226 File Offset: 0x0003C426
    public override string english_name
	{
		get
		{
			return "Architect";
		}
	}

	// Token: 0x17000E92 RID: 3730
	// (get) Token: 0x06003E12 RID: 15890 RVA: 0x000C4E5C File Offset: 0x000C305C
	public override string english_description
	{
		get
		{
			return $"{TextHelper.whenInvestigatedIAnnounce} how many {TextHelper.evilRoles} are an even number of {Keywords.STEPS.toString()} away from me.";
		}
	}

	// Token: 0x17000E93 RID: 3731
	// (get) Token: 0x06003E13 RID: 15891 RVA: 0x000C4EB4 File Offset: 0x000C30B4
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
					" a random number between 0 and the number of ",
					Keywords.IN_PLAY.toString(),
					" ",
					TextHelper.evilRoles,
					" that is incorrect."
				})),
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, $"I do not check myself when looking for {TextHelper.evilRoles}.")
			};
		}
	}

	// Token: 0x17000E94 RID: 3732
	// (get) Token: 0x06003E14 RID: 15892 RVA: 0x0001691C File Offset: 0x00014B1C
	public override bool hasInfo
	{
		get
		{
			return true;
		}
	}

    // Token: 0x06003DFC RID: 15868 RVA: 0x000C4C7C File Offset: 0x000C2E7C
    public override string generateInfoString(CaseSnapshot _snap)
    {
        List<RoleData> candidates = new();
        List<RoleData> evilRoles = new();
        List<RoleData> evilCandidates = new();
        int num = 0;
        foreach (KeyValuePair<int, RoleData> keyValuePair in _snap.address_occupents)
        {
            num = keyValuePair.Value.getBoardPosition().cardinalDistance(this.getBoardPosition());
            if (CheckIfEven(num) && num != 0) candidates.Add(keyValuePair.Value);
            if (keyValuePair.Value.getVisualAlignment() == Alignments.EVIL)
            {
                evilRoles.Add(keyValuePair.Value);
            }
            if (evilRoles.Contains(keyValuePair.Value) && candidates.Contains(keyValuePair.Value)) evilCandidates.Add(keyValuePair.Value);
        }

        new HashSet<int>();
        int num2 = 0;
        num2 = evilCandidates.Count;
        if (!base.has_bad_info)
        {
            return this.getInfoEnglish(num2.ToString());
        }
        List<int> list = new List<int>();
        int num3 = Math.Min(_snap.address_occupents.Count, num);
        for (int i = 0; i < num3; i++)
        {
            if (num2 != i)
            {
                list.Add(i);
            }
        }
        if (list.Count == 0)
        {
            if (num2 != 0) list.Add(num2 - 1);
            else list.Add(num2 + 1);
        }
        return this.getInfoEnglish(list.getRandomElementFromList(this.random).ToString());
    }

    // Token: 0x06003DFD RID: 15869 RVA: 0x0003E169 File Offset: 0x0003C369
    private string getInfoEnglish(string _data)
    {
        if (_data == "1")
        {
            return "I have mapped out 1 building.";
        }
        if (_data == "0")
        {
            return "I haven't mapped any buildings.";
        }
        return $"I have mapped out {_data} buildings.";
    }

    // Token: 0x17000E95 RID: 3733
    // (get) Token: 0x06003E17 RID: 15895 RVA: 0x0001691C File Offset: 0x00014B1C
    public override bool has_hover_focus
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003E18 RID: 15896 RVA: 0x0003E22D File Offset: 0x0003C42D
	public override bool checkHoverFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
    {
        return _occupent.is_a && CheckIfEven(_occupent.maybe_a.value.getBoardPosition().cardinalDistance(this.getBoardPosition())) && _occupent.maybe_a.value != this;
	}

	// Token: 0x06003E19 RID: 15897 RVA: 0x0003E24B File Offset: 0x0003C44B
	public override string getUniqueSaveData()
	{
		return string.Format("{0}", this.last_said);
	}

	// Token: 0x17000E96 RID: 3734
	// (get) Token: 0x06003E1A RID: 15898 RVA: 0x00029AA0 File Offset: 0x00027CA0
	public override string credits
	{
		get
		{
			return "Wingidon";
		}
	}

	// Token: 0x04001FB9 RID: 8121
	private int last_said = -1;


    public bool CheckIfEven(int num) // I love the internet! https://www.geeksforgeeks.org/dsa/check-whether-given-number-even-odd/
    {
        if ((num & 1) == 0)
            return true;
        else
            return false;
    }
}
public class ArchitectFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Architect(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Architect(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Architect(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Architect(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
