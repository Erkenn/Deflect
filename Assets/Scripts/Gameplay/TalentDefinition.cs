public enum TalentId
{
    Toughness,
    SharpBlade,
    QuickHands,
    LightFeet,
    ParryMaster,
    Shadow,
    Greed,
    ParryTrophy,
    Crusher,
    Respite
}

public class TalentDefinition
{
    public readonly TalentId id;
    public readonly string title;
    public readonly string description;
    public readonly int maxStacks;

    public TalentDefinition(TalentId id, string title, string description, int maxStacks)
    {
        this.id = id;
        this.title = title;
        this.description = description;
        this.maxStacks = maxStacks;
    }
}

public static class TalentLibrary
{
    public static readonly TalentDefinition[] All =
    {
        new TalentDefinition(TalentId.Toughness,   "Закалка",              "+2 к здоровью и лечение на 2",                         2),
        new TalentDefinition(TalentId.SharpBlade,  "Острый клинок",        "+8% к урону ваших ударов",                             3),
        new TalentDefinition(TalentId.QuickHands,  "Быстрые руки",         "+8% к скорости атаки",                                 3),
        new TalentDefinition(TalentId.LightFeet,   "Лёгкие шаги",          "+5% к скорости передвижения",                          3),
        new TalentDefinition(TalentId.ParryMaster, "Мастер парирования",   "Парирование перезаряжается на 15% быстрее",            2),
        new TalentDefinition(TalentId.Shadow,      "Тень",                 "Уклонение перезаряжается на 15% быстрее",              2),
        new TalentDefinition(TalentId.Greed,       "Жадность",             "+10% монет за убийства и зачистку",                    3),
        new TalentDefinition(TalentId.ParryTrophy, "Трофей парирования",   "Успешное парирование лечит 1 ед. здоровья",            1),
        new TalentDefinition(TalentId.Crusher,     "Сокрушитель",          "+30% к урону финишера (4-й удар комбо)",               2),
        new TalentDefinition(TalentId.Respite,     "Передышка",            "После зачистки комнаты восстанавливает 2 ед. здоровья", 2),
    };

    public static int Count => All.Length;
    public static TalentDefinition Get(TalentId id) => All[(int)id];
}
