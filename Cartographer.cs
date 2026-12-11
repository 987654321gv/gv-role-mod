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
public class Cartographer : RoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "Cartographer");

    public Cartographer(Random _random) : base(_random) { }

    public Cartographer(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public Cartographer(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public Cartographer(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { }
    
    public static Roles roleValue;
    public override Roles role => roleValue;

	
	// Token: 0x17000E8A RID: 3722
	// (get) Token: 0x06003DF7 RID: 15863 RVA: 0x0003E135 File Offset: 0x0003C335
	public override string english_name
	{
		get
		{
			return "Cartographer";
		}
	}

	// Token: 0x17000E8B RID: 3723
	// (get) Token: 0x06003DF8 RID: 15864 RVA: 0x0003E13C File Offset: 0x0003C33C
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				TextHelper.whenInvestigatedIAnnounce,
				" how many ",
				TextHelper.evilRoles,
				" are on the outer ring of the board."
			});
		}
	}

	// Token: 0x17000E8C RID: 3724
	// (get) Token: 0x06003DF9 RID: 15865 RVA: 0x000C4C08 File Offset: 0x000C2E08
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
				}))
			};
		}
	}

	// Token: 0x17000E8D RID: 3725
	// (get) Token: 0x06003DFA RID: 15866 RVA: 0x0001691C File Offset: 0x00014B1C
	public override bool hasInfo
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003DFB RID: 15867 RVA: 0x00027706 File Offset: 0x00025906
	public override RoleGenerationConstraints getGenerationConstraints()
	{
		return new RoleGenerationConstraints(new ClassificationRatioGC(RoleClassifications.UNDERLING, 2, DisguiseConstraintType.NEVER_IGNORE));
	}

	// Token: 0x06003DFC RID: 15868 RVA: 0x000C4C7C File Offset: 0x000C2E7C
	public override string generateInfoString(CaseSnapshot _snap)
	{
		_snap.address_occupents.Where(delegate(KeyValuePair<int, RoleData> _r)
		{
			KeyValuePair<int, RoleData> keyValuePair3 = _r;
			return keyValuePair3.Value.getVisualAlignment() == Alignments.EVIL;
		}).Select(delegate(KeyValuePair<int, RoleData> _r)
		{
			KeyValuePair<int, RoleData> keyValuePair3 = _r;
			return keyValuePair3.Value.getBoardPosition();
		}).ToList<Vector2Int>();
		int num = 0;
		foreach (KeyValuePair<int, RoleData> keyValuePair in _snap.address_occupents)
		{
			if (keyValuePair.Value.getVisualAlignment() == Alignments.EVIL)
			{
				num++;
			}
		}
		new HashSet<int>();
		int num2 = 0;
		foreach (KeyValuePair<int, RoleData> keyValuePair2 in _snap.address_occupents)
		{
			if (keyValuePair2.Value.getBoardPosition().isEdgePositionOnGrid(base.case_ref.board_size) && keyValuePair2.Value.getVisualAlignment() == Alignments.EVIL)
			{
				num2++;
			}
		}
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
			list.Add(num2 + 1);
		}
		return this.getInfoEnglish(list.getRandomElementFromList(this.random).ToString());
	}

	// Token: 0x06003DFD RID: 15869 RVA: 0x0003E169 File Offset: 0x0003C369
	private string getInfoEnglish(string _data)
	{
		if (_data == "1")
		{
			return "There is 1 lost evil role.";
		}
		if (_data == "0")
		{
			return "There are no lost evil roles.";
		}
		return "There are " + _data + " lost evil roles.";
	}

	// Token: 0x06003DFE RID: 15870 RVA: 0x00016E3B File Offset: 0x0001503B
	public override string getUniqueSaveData()
	{
		return "";
	}

	// Token: 0x06003DFF RID: 15871 RVA: 0x0003E1A1 File Offset: 0x0003C3A1
	public override bool checkHoverFocus(CaseSnapshot _snap, Vector2Int _position, Either<RoleData, LocationData> _occupent)
	{
		return _occupent.is_a && _position.isEdgePositionOnGrid(base.case_ref.board_size);
	}

	// Token: 0x17000E8E RID: 3726
	// (get) Token: 0x06003E00 RID: 15872 RVA: 0x00029AA0 File Offset: 0x00027CA0
	public override string credits
	{
		get
		{
			return "Wingidon";
		}
	}

	// Token: 0x17000E8F RID: 3727
	// (get) Token: 0x06003E01 RID: 15873 RVA: 0x0001691C File Offset: 0x00014B1C
	public override bool has_hover_focus
	{
		get
		{
			return true;
		}
	}

}
public class CartographerFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new Cartographer(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new Cartographer(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new Cartographer(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new Cartographer(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
