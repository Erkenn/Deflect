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
        "Здоровье", "Скорость", "Урон", "Реакция", "Монеты"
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

    // Добавляем базовые значения для отображения в UI
    public static readonly float[] BaseValues = { 3f, 5.00f, 1.00f, 0.50f, 1.00f };

    // Суффиксы для текста (удары, метры, время, проценты)
    public static readonly string[] Suffixes = { "", "", "", " с", "x" };

    public static float Bonus(int index)
    {
        var gd = GameDataManager.Instance;
        if (gd == null || index < 0 || index >= gd.MetaUpgrades.Length || index >= PerLevel.Length) return 0f;
        return gd.MetaUpgrades[index] * PerLevel[index];
    }

    // Метод для получения точного значения на определенном уровне
    public static float GetValueForLevel(int index, int level)
    {
        if (index < 0 || index >= BaseValues.Length) return 0f;

        float baseVal = BaseValues[index];

        // Для здоровья и урона считаем как прибавку к базе
        if (index == Health) return baseVal + (level * PerLevel[index]);
        if (index == Damage) return baseVal + (level * PerLevel[index]);

        // Для остальных — как множитель (база + процент от базы)
        return baseVal + (baseVal * (level * PerLevel[index]));
    }
}