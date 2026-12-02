using UnityEngine;

public static class MetaUpgradeConfig
{
    public const int Health = 0;
    public const int MoveSpeed = 1;
    public const int Damage = 2;
    public const int Reaction = 3;
    public const int Coins = 4;

    public static readonly string[] Titles =
    {
        "Здоровье", "Скорость движения", "Урон", "Реакция", "Монеты"
    };

    public static readonly string[] Descriptions =
    {
        "+1 удар к здоровью за уровень",
        "+10% к скорости передвижения за уровень",
        "+20% к урону за уровень",
        "+0,1 с к окну парирования и уклонения за уровень",
        "+6% монет за уровень"
    };

    public static readonly float[] PerLevel = { 1f, 0.10f, 0.20f, 0.10f, 0.06f };

    public static float Bonus(int index)
    {
        var gd = GameDataManager.Instance;
        if (gd == null || index < 0 || index >= gd.MetaUpgrades.Length || index >= PerLevel.Length) return 0f;
        return gd.MetaUpgrades[index] * PerLevel[index];
    }
}
