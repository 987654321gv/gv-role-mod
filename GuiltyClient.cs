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
public class GuiltyClient : RoleData
{

    public static ID ID { get; } = new ID("gvRolesMod", "GuiltyClient");

    public GuiltyClient(Random _random) : base(_random) { }

    public GuiltyClient(Random _random, RoleData _true_self) : base(_random, _true_self) { }

    public GuiltyClient(int _address, Vector2Int _board_position, Random _random, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags) : base(_address, _board_position, _random, _true_self, _special_flags) { }

	public GuiltyClient(RoleDataSave _save, Maybe<RoleInfoSave> _info, Maybe<RoleDataSave> _disguise, System.Random _random, Func<RoleDataSave, RoleData> _from_save) : base(_save, _info, _disguise, _random, _from_save) { }
    
    public static Roles roleValue;
    public override Roles role => roleValue;
	// Token: 0x17000E3C RID: 3644
	// (get) Token: 0x06003CF3 RID: 15603 RVA: 0x0003D88A File Offset: 0x0003BA8A
	public override string english_name
	{
		get
		{
			return "Guilty Client";
		}
	}

	// Token: 0x17000E3D RID: 3645
	// (get) Token: 0x06003CF4 RID: 15604 RVA: 0x000C2ABC File Offset: 0x000C0CBC
	public override string english_description
	{
		get
		{
			return string.Concat(new string[]
			{
				"I ",
				Keywords.PRETEND.toString(),
				" to be a ",
				TextHelper.tainted,
				" ",
				Roles.FALL_GUY.toString(),
				"."
			});
		}
	}

	// Token: 0x17000E3E RID: 3646
	// (get) Token: 0x06003CF5 RID: 15605 RVA: 0x000C2B14 File Offset: 0x000C0D14
	public override List<ValueTuple<DescriptionType, string>> english_extra_descriptions
	{
		get
		{
			return new List<ValueTuple<DescriptionType, string>>
			{
				new ValueTuple<DescriptionType, string>(DescriptionType.SPECIAL, string.Concat(new string[]
				{
					"Unless my ",
					"disguise".asKeyword(Keywords.PRETEND),
					" is removed other ",
					TextHelper.roles,
					" consider me to be a ",
					Alignments.GOOD.toString(),
					" ",
					RoleClassifications.MEDDLER.toString(),
					"."
				}))
			};
		}
	}

	// Token: 0x17000E3F RID: 3647
	// (get) Token: 0x06003CF6 RID: 15606 RVA: 0x00016890 File Offset: 0x00014A90
	public override bool hasInfo
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06003CF7 RID: 15607 RVA: 0x0003D891 File Offset: 0x0003BA91
	protected override DisguiseCharacteristics generateDisguiseCharacteristics(Case _case_ref)
	{
		return new DisguiseCharacteristics(Roles.FALL_GUY);
	}

	// Token: 0x06003CF8 RID: 15608 RVA: 0x0002723B File Offset: 0x0002543B
	public override string generateInfoString(CaseSnapshot _snap)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003CF9 RID: 15609 RVA: 0x00016E3B File Offset: 0x0001503B
	public override string getUniqueSaveData()
	{
		return "";
	}

	// Token: 0x06003CFA RID: 15610 RVA: 0x00016890 File Offset: 0x00014A90
	protected override bool isLiar()
	{
		return false;
	}

	// Token: 0x06003CFB RID: 15611 RVA: 0x0003D89D File Offset: 0x0003BA9D
	public override Alignments getVisualAlignment()
	{
		if (!this.disguise.is_some)
		{
			return base.getVisualAlignment();
		}
		return Alignments.GOOD;
	}

	// Token: 0x06003CFC RID: 15612 RVA: 0x0003D8B4 File Offset: 0x0003BAB4
	public override RoleClassifications getVisualClassification()
	{
		if (!this.disguise.is_some)
		{
			return base.getVisualClassification();
		}
		return RoleClassifications.MEDDLER;
	}

	// Token: 0x06003CFD RID: 15613 RVA: 0x000C2B94 File Offset: 0x000C0D94
	public override RoleGenerationConstraints getGenerationConstraints()
	{
		return new RoleGenerationConstraints(new List<AdvancedGenerationConstraint>
		{
			new VisualClassificationRatioGC(RoleClassifications.MEDDLER, 1, DisguiseConstraintType.NEVER_IGNORE),
			new InPlayClassificationRatioGC(RoleClassifications.MEDDLER, 1, DisguiseConstraintType.NEVER_IGNORE),
			new ClassificationRatioGC(RoleClassifications.MEDDLER, 1, DisguiseConstraintType.NEVER_IGNORE),
			new SuspectRequireRoleGC(Roles.FALL_GUY, true)
		});
	}

	// Token: 0x17000E40 RID: 3648
	// (get) Token: 0x06003CFE RID: 15614 RVA: 0x00022888 File Offset: 0x00020A88
	public override string credits
	{
		get
		{
			return "gv";
		}
	}
}
public class GuiltyClientFactory : IRoleDataFactory
{
    public RoleData CreateEmpty()
    {
        return new GuiltyClient(new Random());
    }

    public RoleData CreateSetRole(int address, (int, int) boardPos, Random rand, Maybe<RoleData> _true_self, SerializableDictionary<string, SpecialFlagData> _special_flags)
    {
        return new GuiltyClient(address, new Vector2Int(boardPos.Item1, boardPos.Item2), rand, _true_self, _special_flags);
    }
    public RoleData disguiseFromSave(RoleDataSave _save, Random _rand)
    {
        return new GuiltyClient(_save, new Maybe<Save.RoleInfoSave>(), new Maybe<Save.RoleDataSave>(), _rand, _rs => _rs.disguiseFromSave(_rand));
    }

    public RoleData fromSave(RoleSave _save, Random _rand)
    {
        return new GuiltyClient(_save.data, _save.info.maybe(), _save.disguise, _rand, _rs => _rs.disguiseFromSave(_rand));
    }
}
