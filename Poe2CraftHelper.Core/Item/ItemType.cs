namespace Poe2CraftHelper.Core.Item;

public struct SupportedItemType
{
    public string Name { get; }
    
    private SupportedItemType(string name) => Name = name;

    public static SupportedItemType OneHandedWeapons = new("One Handed Weapons");
    public static SupportedItemType TwoHandedWeapons = new("Two Handed Weapons");
    public static SupportedItemType OffHand = new("Off-hand");
    public static SupportedItemType BodyArmours = new("Body Armours");
    public static SupportedItemType Jewellery = new("Jewellery");
    public static SupportedItemType Gloves = new("Gloves");
    public static SupportedItemType Boots = new("Boots");
    public static SupportedItemType Helmets = new("Helmets");
}

public struct SupportedItemSubtype
{
    public string Name { get; }
    public SupportedItemType ItemType { get; }
    
    private SupportedItemSubtype(string name, SupportedItemType itemType)
    {
        Name = name;
        ItemType = itemType;
    }
    
    public static SupportedItemSubtype Wands = new ("Wands", SupportedItemType.OneHandedWeapons);
    public static SupportedItemSubtype Maces = new ("Maces", SupportedItemType.OneHandedWeapons);
    public static SupportedItemSubtype Sceptres = new ("Sceptres", SupportedItemType.OneHandedWeapons);
    public static SupportedItemSubtype Spears = new ("Spears", SupportedItemType.OneHandedWeapons);
    
    public static SupportedItemSubtype Bows = new ("Bows", SupportedItemType.TwoHandedWeapons);
    public static SupportedItemSubtype Staves = new ("Staves", SupportedItemType.TwoHandedWeapons);
    public static SupportedItemSubtype TwooHandedMaces = new ("Two Hand Maces", SupportedItemType.TwoHandedWeapons);
    public static SupportedItemSubtype Quarterstaves = new ("Quarterstaves", SupportedItemType.TwoHandedWeapons);
    public static SupportedItemSubtype Crossbows = new ("Crossbows", SupportedItemType.TwoHandedWeapons);
    
    public static SupportedItemSubtype Amulets = new ("Amulets", SupportedItemType.Jewellery);
    public static SupportedItemSubtype Rings = new ("Rings", SupportedItemType.Jewellery);
    public static SupportedItemSubtype Belts = new ("Belts", SupportedItemType.Jewellery);
    
    public static SupportedItemSubtype GlovesStr = new ("Gloves(str)", SupportedItemType.Gloves);
    public static SupportedItemSubtype GlovesDex = new ("Gloves(dex)", SupportedItemType.Gloves);
    public static SupportedItemSubtype GlovesInt = new ("Gloves(int)", SupportedItemType.Gloves);
    public static SupportedItemSubtype GlovesStrDex = new ("Gloves(str_dex)", SupportedItemType.Gloves);
    public static SupportedItemSubtype GlovesStrInt = new ("Gloves(str_int)", SupportedItemType.Gloves);
    public static SupportedItemSubtype GlovesDexInt = new ("Gloves(dex_int)", SupportedItemType.Gloves);
    
    public static SupportedItemSubtype BootsStr = new ("Boots(str)", SupportedItemType.Boots);
    public static SupportedItemSubtype BootsDex = new ("Boots(dex)", SupportedItemType.Boots);
    public static SupportedItemSubtype BootsInt = new ("Boots(int)", SupportedItemType.Boots);
    public static SupportedItemSubtype BootsStrDex = new ("Boots(str_dex)", SupportedItemType.Boots);
    public static SupportedItemSubtype BootsStrInt = new ("Boots(str_int)", SupportedItemType.Boots);
    public static SupportedItemSubtype BootsDexInt = new ("Boots(dex_int)", SupportedItemType.Boots);
    
    public static SupportedItemSubtype HelmetsStr = new ("Helmets(str)", SupportedItemType.Helmets);
    public static SupportedItemSubtype HelmetsDex = new ("Helmets(dex)", SupportedItemType.Helmets);
    public static SupportedItemSubtype HelmetsInt = new ("Helmets(int)", SupportedItemType.Helmets);
    public static SupportedItemSubtype HelmetsStrDex = new ("Helmets(str_dex)", SupportedItemType.Helmets);
    public static SupportedItemSubtype HelmetsStrInt = new ("Helmets(str_int)", SupportedItemType.Helmets);
    public static SupportedItemSubtype HelmetsDexInt = new ("Helmets(dex_int)", SupportedItemType.Helmets);
    
    public static SupportedItemSubtype BodyArmoursStr = new ("Body Armours(str)", SupportedItemType.BodyArmours);
    public static SupportedItemSubtype BodyArmoursDex = new ("Body Armours(dex)", SupportedItemType.BodyArmours);
    public static SupportedItemSubtype BodyArmoursInt = new ("Body Armours(int)", SupportedItemType.BodyArmours);
    public static SupportedItemSubtype BodyArmoursStrDex = new ("Body Armours(str_dex)", SupportedItemType.BodyArmours);
    public static SupportedItemSubtype BodyArmoursStrInt = new ("Body Armours(str_int)", SupportedItemType.BodyArmours);
    public static SupportedItemSubtype BodyArmoursDexInt = new ("Body Armours(dex_int)", SupportedItemType.BodyArmours);
    public static SupportedItemSubtype BodyArmoursStrDexInt = new ("Body Armours(str_dex_int)", SupportedItemType.BodyArmours);

    public static SupportedItemSubtype Quivers = new("Quivers", SupportedItemType.OffHand);
    public static SupportedItemSubtype ShieldsStr = new("Quivers", SupportedItemType.OffHand);
    public static SupportedItemSubtype ShieldsStrDex = new("Quivers", SupportedItemType.OffHand);
    public static SupportedItemSubtype ShieldsStrInt = new("Quivers", SupportedItemType.OffHand);
    public static SupportedItemSubtype Bucklers = new("Quivers", SupportedItemType.OffHand);
    public static SupportedItemSubtype Foci = new("Quivers", SupportedItemType.OffHand);
}