namespace _MGMod.types.models.Custom;

public class MGModConfig_Hideout
{
	public EnableValueDouble BuildTime { get; set; }

	public EnableValueDouble ProductTime { get; set; }

	public EnableValueDouble ScavCaseTime { get; set; }

	public bool UpgradeNoLimit { get; set; }

	public EnableValueInt BonusesLevel { get; set; }

	public bool NoNeedsFuel { get; set; }

	public MGModConfig_Hideout_Qte Qte { get; set; }
}
