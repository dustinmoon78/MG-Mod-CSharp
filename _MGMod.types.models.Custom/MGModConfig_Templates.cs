using System.Collections.Generic;

namespace _MGMod.types.models.Custom;

public class MGModConfig_Templates
{
	public bool Examined { get; set; }

	public bool WeaponFilter { get; set; }

	public int AmmoStack { get; set; }

	public bool AmmoInfo { get; set; }

	public Dictionary<string, MGModConfig_Templates_ContainerExpands> ContainerExpand { get; set; }

	public MGModConfig_Templates_Safes Safes { get; set; }

	public int MoneyStack { get; set; }

	public MGModConfig_Templates_Backpack Backpack { get; set; }

	public MGModConfig_Templates_ArmorHelmet Armor { get; set; }

	public MGModConfig_Templates_ArmorHelmet Helmet { get; set; }

	public MGModConfig_Templates_EquipmentPlate EquipmentPlate { get; set; }

	public bool KeysDurability { get; set; }

	public int MedcDurability { get; set; }

	public bool WeaponNoLost { get; set; }

	public bool WeaponRepairPerfect { get; set; }

	public int MagazineCapacity { get; set; }

	public bool T7ThermalImaging { get; set; }

	public bool ResetFree { get; set; }

	public MGModConfig_Templates_QuestSystem QuestSystem { get; set; }

	public bool PMCRoar { get; set; }
}
