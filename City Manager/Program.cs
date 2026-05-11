Console.OutputEncoding = System.Text.Encoding.UTF8;
new GameLoop().Run();

// Estacoes do ano que afetam arrecadacao e chance de eventos
enum Season { Spring, Summer, Autumn, Winter }

// Tipos de zona urbana que o prefeito pode construir
enum ZoneType
{
    Residential, Commercial, Industrial,
    Park, Hospital, School,
    FireStation, PoliceStation
}

// Nivel de gravidade dos eventos aleatorios
enum Severity { Low, Medium, High, Critical }

// Categorias de imposto ajustaveis pelo prefeito
enum TaxCategory { Residential, Commercial, Industrial }

// Define um evento aleatorio com seus impactos na cidade
sealed record GameEvent(
    string Name,
    string Description,
    Severity Severity,
    double PopulationMultiplier,
    double TreasuryDelta,
    double PopularityDelta,
    bool RequiresDecision
);

// Opcao de resposta a um evento com suas consequencias
sealed record EventChoice(
    string Description,
    double PopularityEffect,
    double TreasuryEffect,
    double PopulationEffect,
    string OutcomeMessage
);

// Dados de uma zona construivel: custo, empregos, moradias e manutencao
sealed record ZoneDefinition(
    ZoneType Type,
    string DisplayName,
    double BuildCost,
    int Jobs,
    int Housing,
    double MonthlyUpkeep,
    double HappinessBonus
);

// Catalogo com todas as zonas disponiveis e seus atributos
static class ZoneCatalog
{
    public static readonly IReadOnlyList<ZoneDefinition> All =
    [
        new(ZoneType.Residential,    "Zona Residencial",      5_000,   0, 50,    200,   1.0),
        new(ZoneType.Commercial,     "Zona Comercial",        8_000,  30,  0,    400,   0.5),
        new(ZoneType.Industrial,     "Zona Industrial",      12_000,  80,  0,    600,  -2.0),
        new(ZoneType.Park,           "Parque Municipal",      3_000,   2,  0,    100,   5.0),
        new(ZoneType.Hospital,       "Hospital Publico",     20_000,  40,  0,  1_500,   4.0),
        new(ZoneType.School,         "Escola Municipal",     10_000,  20,  0,    800,   3.0),
        new(ZoneType.FireStation,    "Estacao de Bombeiros", 15_000,  15,  0,    700,   2.0),
        new(ZoneType.PoliceStation,  "Delegacia de Policia", 15_000,  15,  0,    700,   2.0),
    ];

    public static ZoneDefinition? FindByType(ZoneType type) =>
        All.FirstOrDefault(z => z.Type == type);
}

// Catalogo com todos os eventos e as escolhas de cada um
static class EventCatalog
{
    public static readonly IReadOnlyList<GameEvent> All =
    [
        new("Enchente",
            "Chuvas torrenciais inundaram bairros da cidade.",
            Severity.High, 0.95, -15_000, -8, true),
        new("Terremoto",
            "Um tremor de magnitude 5.2 atingiu a regiao.",
            Severity.Critical, 0.90, -30_000, -15, true),
        new("Incendio Florestal",
            "Um incendio se espalha pelas areas verdes da cidade.",
            Severity.High, 0.97, -10_000, -5, true),
        new("Seca Prolongada",
            "A seca esta afetando o abastecimento de agua.",
            Severity.Medium, 1.0, -5_000, -6, true),
        new("Greve dos Professores",
            "Professores da rede municipal entraram em greve.",
            Severity.Medium, 1.0, 0, -10, true),
        new("Protesto Popular",
            "Cidadaos protestam contra a gestao nas ruas.",
            Severity.Medium, 1.0, 0, -12, false),
        new("Escandalo de Corrupcao",
            "Denuncias de desvio na secretaria de obras.",
            Severity.High, 1.0, -8_000, -20, true),
        new("Festival Cultural",
            "Um festival cultural atraiu turistas para a cidade.",
            Severity.Low, 1.02, 5_000, 5, false),
        new("Empresa se Instala",
            "Uma grande empresa quer se instalar na cidade.",
            Severity.Low, 1.03, 0, 8, true),
        new("Recorde de Turismo",
            "A cidade bateu recorde de visitantes no mes.",
            Severity.Low, 1.01, 8_000, 4, false),
    ];

    public static IReadOnlyList<EventChoice> GetChoices(string eventName) => eventName switch
    {
        "Enchente" =>
        [
            new("Declarar estado de emergencia e liberar verba de reconstrucao",
                5, -20_000, 0.02,
                "A populacao reconhece a acao rapida. Reconstrucao iniciada."),
            new("Pedir ajuda federal e economizar o tesouro",
                -3, -2_000, -0.01,
                "A ajuda demora. Alguns moradores ficam desabrigados por semanas."),
        ],
        "Terremoto" =>
        [
            new("Mobilizar todos os recursos para resgate imediato",
                10, -40_000, 0.01,
                "Equipes de resgate salvaram centenas. Custo altissimo."),
            new("Focar em areas mais populosas primeiro",
                -5, -15_000, -0.02,
                "Bairros perifericos se sentem abandonados."),
            new("Solicitar ajuda internacional",
                2, -5_000, 0.0,
                "Ajuda chega em 3 dias. Resultado moderado."),
        ],
        "Incendio Florestal" =>
        [
            new("Enviar todos os bombeiros e evacuar area",
                8, -12_000, 0.0,
                "Incendio controlado. Nenhuma vitima fatal."),
            new("Pedir ajuda de cidades vizinhas",
                0, -3_000, -0.01,
                "Demora na resposta. Algumas casas foram perdidas."),
        ],
        "Seca Prolongada" =>
        [
            new("Implementar racionamento de agua imediato",
                -8, -2_000, 0.0,
                "Populacao irritada, mas abastecimento garantido."),
            new("Investir em pocos artesianos emergenciais",
                3, -15_000, 0.0,
                "Problema resolvido a medio prazo. Boa impressao."),
        ],
        "Greve dos Professores" =>
        [
            new("Negociar aumento salarial de 12%",
                6, -8_000, 0.0,
                "Professores satisfeitos. Educacao retomada."),
            new("Manter posicao e esperar greve acabar",
                -15, 0, 0.0,
                "Greve dura 3 semanas. Pais revoltados."),
            new("Oferecer bonus unico sem aumento fixo",
                -2, -3_000, 0.0,
                "Solucao temporaria. Professores aceitam com ressalvas."),
        ],
        "Escandalo de Corrupcao" =>
        [
            new("Abrir investigacao publica e demitir envolvidos",
                12, -5_000, 0.0,
                "Transparencia reconhecida. Confianca restaurada."),
            new("Tratar internamente sem alarde",
                -18, 0, 0.0,
                "Midia descobre. Escandalo piora."),
        ],
        "Empresa se Instala" =>
        [
            new("Oferecer incentivos fiscais por 5 anos",
                10, -10_000, 0.05,
                "Empresa gera 200 empregos. Economia aquece."),
            new("Cobrar impostos normais sem incentivo",
                -2, 3_000, 0.01,
                "Empresa se instala, mas em escala menor."),
            new("Recusar por questoes ambientais",
                5, 0, 0.0,
                "Ambientalistas aplaudem. Empresarios criticam."),
        ],
        _ => []
    };
}

// Constantes de balanceamento do jogo
static class GameBalance
{
    public const double InitialPopulation = 100;
    public const double InitialTreasury = 50_000;
    public const double InitialPopularity = 60;
    public const double MaxPopularity = 100;
    public const double MinPopularity = 0;
    public const double DefaultTaxRate = 10;
    public const double MinTaxRate = 2;
    public const double MaxTaxRate = 30;
    public const int TermLength = 24;
    public const double PerCapitaIncome = 120;
    public const double BaseGrowthPercent = 1.5;
    public const double EventChancePercent = 35;
    public const double PopularityDecayRate = 0.5;
    public const double BankruptcyThreshold = -50_000;
    public const double MinViablePopulation = 10;
    public const double ReelectionPopularity = 40;
    public const double ReelectionPopulation = 500;
}

// Estado completo da cidade: populacao, tesouro, zonas e indicadores
sealed class CityState
{
    public string CityName { get; set; } = "Nova Cidade";
    public string MayorName { get; set; } = "Prefeito";
    public double Population { get; set; } = GameBalance.InitialPopulation;
    public double Treasury { get; set; } = GameBalance.InitialTreasury;
    public double Popularity { get; set; } = GameBalance.InitialPopularity;
    public int CurrentTurn { get; set; } = 1;

    public Dictionary<TaxCategory, double> TaxRates { get; } = new()
    {
        [TaxCategory.Residential] = GameBalance.DefaultTaxRate,
        [TaxCategory.Commercial] = GameBalance.DefaultTaxRate,
        [TaxCategory.Industrial] = GameBalance.DefaultTaxRate,
    };

    public List<ZoneType> BuiltZones { get; } = [];
    public List<string> EventLog { get; } = [];

    public Season CurrentSeason => (Season)((CurrentTurn - 1) % 4);

    public int TotalJobs =>
        BuiltZones.Select(ZoneCatalog.FindByType).Where(d => d is not null).Sum(d => d!.Jobs);

    public int TotalHousing =>
        BuiltZones.Select(ZoneCatalog.FindByType).Where(d => d is not null).Sum(d => d!.Housing);

    public double TotalUpkeep =>
        BuiltZones.Select(ZoneCatalog.FindByType).Where(d => d is not null).Sum(d => d!.MonthlyUpkeep);

    public double TotalHappiness =>
        BuiltZones.Select(ZoneCatalog.FindByType).Where(d => d is not null).Sum(d => d!.HappinessBonus);

    public void ClampPopularity() =>
        Popularity = Math.Clamp(Popularity, GameBalance.MinPopularity, GameBalance.MaxPopularity);
}

// Calculos de arrecadacao, crescimento populacional e popularidade
static class EconomyCalculator
{
    public static double CalculateRevenue(CityState city)
    {
        double grossIncome = city.Population * GameBalance.PerCapitaIncome;
        int totalZones = Math.Max(city.BuiltZones.Count, 1);

        int residential = city.BuiltZones.Count(z => z == ZoneType.Residential);
        int commercial = city.BuiltZones.Count(z => z == ZoneType.Commercial);
        int industrial = city.BuiltZones.Count(z => z == ZoneType.Industrial);

        double resWeight = (double)residential / totalZones;
        double comWeight = (double)commercial / totalZones;
        double indWeight = (double)industrial / totalZones;

        if (residential + commercial + industrial == 0)
            resWeight = 1.0;

        double tax =
            grossIncome * resWeight * (city.TaxRates[TaxCategory.Residential] / 100.0) +
            grossIncome * comWeight * (city.TaxRates[TaxCategory.Commercial] / 100.0) * 1.3 +
            grossIncome * indWeight * (city.TaxRates[TaxCategory.Industrial] / 100.0) * 1.8;

        double seasonFactor = city.CurrentSeason switch
        {
            Season.Spring => 1.0,
            Season.Summer => 1.1,
            Season.Autumn => 0.95,
            Season.Winter => 0.85,
            _ => 1.0
        };

        return tax * seasonFactor;
    }

    public static double CalculatePopulationGrowth(CityState city)
    {
        double baseRate = GameBalance.BaseGrowthPercent / 100.0;
        double capacity = Math.Max(city.TotalHousing, 10);
        double occupancy = city.Population / capacity;
        double housingFactor = occupancy > 1.0 ? 0.2 : 1.0 - (occupancy * 0.5);
        double jobsPerCapita = city.TotalJobs / Math.Max(city.Population, 1);
        double employmentFactor = Math.Min(jobsPerCapita * 2, 1.5);
        double popularityFactor = city.Popularity / 100.0;
        double happinessFactor = 1.0 + (city.TotalHappiness * 0.005);

        return Math.Round(
            city.Population * baseRate * housingFactor * employmentFactor * popularityFactor * happinessFactor, 0);
    }

    public static double CalculatePopularityDelta(CityState city)
    {
        double avgTax = city.TaxRates.Values.Average();
        double taxPenalty = avgTax > 15 ? -(avgTax - 15) * 0.3 : 0;
        double serviceBonus = city.TotalHappiness * 0.2;
        double decay = -GameBalance.PopularityDecayRate;
        int factories = city.BuiltZones.Count(z => z == ZoneType.Industrial);
        int parks = city.BuiltZones.Count(z => z == ZoneType.Park);
        double pollutionPenalty = factories > parks * 2 ? -1.5 * (factories - parks * 2) : 0;

        return Math.Round(taxPenalty + serviceBonus + decay + pollutionPenalty, 1);
    }

    public static (bool over, string reason) CheckGameOver(CityState city)
    {
        if (city.Treasury < GameBalance.BankruptcyThreshold)
            return (true, "A cidade faliu. Divida acima de R$ 50.000.");
        if (city.Popularity <= 0)
            return (true, "Popularidade zerada. A camara votou pelo impeachment.");
        if (city.Population < GameBalance.MinViablePopulation)
            return (true, "A populacao abandonou a cidade.");
        return (false, string.Empty);
    }

    public static (bool ended, string message) CheckVictory(CityState city)
    {
        if (city.CurrentTurn <= GameBalance.TermLength)
            return (false, string.Empty);

        bool popular = city.Popularity >= GameBalance.ReelectionPopularity;
        bool solvent = city.Treasury >= 0;
        bool populated = city.Population >= GameBalance.ReelectionPopulation;

        return (popular, solvent, populated) switch
        {
            (true, true, true) =>
                (true, $"Mandato completo. Reeleito com {city.Popularity:F0}% de aprovacao."),
            (true, true, false) =>
                (true, $"Mandato completo. Reeleito por margem apertada. Aprovacao: {city.Popularity:F0}%."),
            _ =>
                (true, $"Mandato encerrado. Nao foi reeleito. Aprovacao final: {city.Popularity:F0}%."),
        };
    }
}

// Sorteia eventos aleatorios e aplica seus efeitos na cidade
sealed class EventEngine(Random rng)
{
    public GameEvent? Roll(CityState city)
    {
        double chance = GameBalance.EventChancePercent;
        chance += city.CurrentSeason switch
        {
            Season.Summer => 10,
            Season.Winter => 5,
            _ => 0
        };

        if (rng.NextDouble() * 100 > chance)
            return null;

        return EventCatalog.All[rng.Next(EventCatalog.All.Count)];
    }

    public static void ApplyBaseEffects(CityState city, GameEvent evt)
    {
        city.Population *= evt.PopulationMultiplier;
        city.Treasury += evt.TreasuryDelta;
        city.Popularity += evt.PopularityDelta;
        city.ClampPopularity();
        city.Population = Math.Max(city.Population, 0);
        city.EventLog.Add($"Turno {city.CurrentTurn}: {evt.Name}");
    }

    public static void ApplyChoice(CityState city, EventChoice choice)
    {
        city.Popularity += choice.PopularityEffect;
        city.Treasury += choice.TreasuryEffect;
        city.Population += city.Population * choice.PopulationEffect;
        city.ClampPopularity();
        city.Population = Math.Max(city.Population, 0);
    }
}

// Toda a interacao com o console: menus, paineis e leitura de input
static class ConsoleUI
{
    private static readonly string Separator = new('-', 56);

    public static void Clear() => Console.Clear();

    public static void Banner()
    {
        Console.WriteLine();
        Console.WriteLine(Separator);
        Console.WriteLine("        C I D A D E   N O V A");
        Console.WriteLine("    Simulador de Gestao Municipal");
        Console.WriteLine(Separator);
        Console.WriteLine();
    }

    public static (string mayor, string city) Introduction()
    {
        Console.WriteLine("[Secretaria Municipal - Ana Beatriz]\n");
        Console.WriteLine("Bom dia. Meu nome e Ana Beatriz, secretaria-chefe");
        Console.WriteLine("da nova administracao municipal.\n");
        Console.WriteLine("O senhor acaba de ser empossado como");
        Console.WriteLine("prefeito desta cidade em seus primeiros passos.\n");

        Console.Write("Como devo chama-lo, Prefeito? ");
        string mayor = ReadNonEmpty("Prefeito");

        Console.Write($"\nQual sera o nome da nossa cidade, {mayor}? ");
        string city = ReadNonEmpty("Nova Cidade");

        Console.WriteLine($"\n[Ana Beatriz]");
        Console.WriteLine($"Prefeito {mayor}, a cidade de {city} esta");
        Console.WriteLine($"oficialmente sob sua administracao.\n");
        Console.WriteLine($"Populacao inicial: {GameBalance.InitialPopulation} habitantes");
        Console.WriteLine($"Tesouro inicial:   R$ {GameBalance.InitialTreasury:N0}");
        Console.WriteLine($"Mandato:           {GameBalance.TermLength} meses\n");

        Pause();
        return (mayor, city);
    }

    public static void MonthlyPanel(CityState c, double revenue, double popularityDelta)
    {
        string season = c.CurrentSeason switch
        {
            Season.Spring => "Primavera",
            Season.Summer => "Verao",
            Season.Autumn => "Outono",
            Season.Winter => "Inverno",
            _ => "---"
        };

        Console.WriteLine();
        Console.WriteLine(Separator);
        Console.WriteLine($"  MES {c.CurrentTurn,2}/{GameBalance.TermLength}                    {season}");
        Console.WriteLine($"  {c.CityName}               Prefeito: {c.MayorName}");
        Console.WriteLine(Separator);
        Console.WriteLine($"  Populacao:       {c.Population,8:N0}");
        Console.WriteLine($"  Tesouro:         R$ {c.Treasury,10:N0}");
        Console.WriteLine($"  Popularidade:    {c.Popularity,6:F1}%");
        Console.WriteLine($"  Arrecadacao:     R$ {revenue,10:N0} /mes");
        Console.WriteLine($"  Manutencao:      R$ {c.TotalUpkeep,10:N0} /mes");
        Console.WriteLine($"  Var. popular.:   {popularityDelta,+6:F1} pts/mes");
        Console.WriteLine(Separator);
        Console.WriteLine($"  Zonas: {c.BuiltZones.Count,2}    Empregos: {c.TotalJobs,4}    Moradias: {c.TotalHousing,4}");
        Console.WriteLine(Separator);
    }

    public static int MainMenu()
    {
        Console.WriteLine();
        Console.WriteLine("  [1] Construir zona");
        Console.WriteLine("  [2] Ajustar impostos");
        Console.WriteLine("  [3] Ver detalhes da cidade");
        Console.WriteLine("  [4] Passar o mes");
        Console.WriteLine("  [5] Ver historico de eventos");
        Console.WriteLine("  [0] Renunciar ao cargo");
        Console.WriteLine();

        Console.Write("  Acao: ");
        return int.TryParse(Console.ReadLine()?.Trim(), out int opt) ? opt : -1;
    }

    public static ZoneType? BuildMenu(CityState city)
    {
        Console.WriteLine("\n  -- CONSTRUIR NOVA ZONA --\n");

        var zones = ZoneCatalog.All;
        for (int i = 0; i < zones.Count; i++)
        {
            var z = zones[i];
            string status = city.Treasury >= z.BuildCost ? "" : "  [sem verba]";
            Console.WriteLine(
                $"    [{i + 1}] {z.DisplayName,-25} R$ {z.BuildCost,8:N0}" +
                $"  (+{z.Jobs} empr, +{z.Housing} morad){status}");
        }
        Console.WriteLine("    [0] Voltar");
        Console.Write("\n  Escolha: ");

        if (!int.TryParse(Console.ReadLine()?.Trim(), out int idx) || idx < 1 || idx > zones.Count)
            return null;

        var selected = zones[idx - 1];
        if (city.Treasury < selected.BuildCost)
        {
            Console.WriteLine("  Tesouro insuficiente.");
            return null;
        }
        return selected.Type;
    }

    public static void TaxMenu(CityState city)
    {
        Console.WriteLine("\n  -- AJUSTAR IMPOSTOS --\n");
        Console.WriteLine($"    [1] Residencial: {city.TaxRates[TaxCategory.Residential]:F1}%");
        Console.WriteLine($"    [2] Comercial:   {city.TaxRates[TaxCategory.Commercial]:F1}%");
        Console.WriteLine($"    [3] Industrial:  {city.TaxRates[TaxCategory.Industrial]:F1}%");
        Console.WriteLine("    [0] Voltar");
        Console.Write("\n  Qual imposto? ");

        if (!int.TryParse(Console.ReadLine()?.Trim(), out int cat) || cat < 1 || cat > 3)
            return;

        TaxCategory category = cat switch
        {
            1 => TaxCategory.Residential,
            2 => TaxCategory.Commercial,
            _ => TaxCategory.Industrial
        };

        Console.Write($"  Nova aliquota ({GameBalance.MinTaxRate}-{GameBalance.MaxTaxRate}%): ");
        if (!double.TryParse(Console.ReadLine()?.Trim(), out double newRate))
            return;

        newRate = Math.Clamp(newRate, GameBalance.MinTaxRate, GameBalance.MaxTaxRate);
        double oldRate = city.TaxRates[category];
        city.TaxRates[category] = newRate;
        double delta = newRate - oldRate;

        if (delta > 3)
        {
            double penalty = delta * 0.8;
            city.Popularity -= penalty;
            city.ClampPopularity();
            Console.WriteLine($"\n  [Ana Beatriz]");
            Console.WriteLine($"  Aumento de {oldRate:F1}% para {newRate:F1}%.");
            Console.WriteLine($"  Popularidade: -{penalty:F1} pontos.");
        }
        else if (delta < -3)
        {
            double bonus = Math.Abs(delta) * 0.5;
            city.Popularity += bonus;
            city.ClampPopularity();
            Console.WriteLine($"\n  [Ana Beatriz]");
            Console.WriteLine($"  Reducao para {newRate:F1}%. Boa jogada politica.");
            Console.WriteLine($"  Popularidade: +{bonus:F1} pontos.");
        }
        else
        {
            Console.WriteLine($"  Aliquota ajustada para {newRate:F1}%.");
        }
    }

    public static void CityDetails(CityState city)
    {
        Console.WriteLine("\n  -- DETALHES DA CIDADE --\n");

        var groups = city.BuiltZones
            .GroupBy(z => z)
            .Select(g => (type: g.Key, count: g.Count()))
            .ToList();

        if (groups.Count == 0)
        {
            Console.WriteLine("    Nenhuma zona construida.");
        }
        else
        {
            foreach (var (type, count) in groups)
            {
                var def = ZoneCatalog.FindByType(type);
                if (def is not null)
                    Console.WriteLine($"    {def.DisplayName} x{count}  (manut: R$ {def.MonthlyUpkeep * count:N0}/mes)");
            }
        }

        Console.WriteLine($"\n    Aliquotas: Res={city.TaxRates[TaxCategory.Residential]:F1}%  " +
                          $"Com={city.TaxRates[TaxCategory.Commercial]:F1}%  " +
                          $"Ind={city.TaxRates[TaxCategory.Industrial]:F1}%");

        double balance = EconomyCalculator.CalculateRevenue(city) - city.TotalUpkeep;
        Console.WriteLine($"    Saldo mensal projetado: R$ {balance:N0}");
        Console.WriteLine($"    Capacidade de moradia:  {city.TotalHousing} (populacao: {city.Population:N0})");
        Console.WriteLine($"    Empregos: {city.TotalJobs} (necessario ~{city.Population * 0.4:N0})");
        Pause();
    }

    public static void EventHistory(CityState city)
    {
        Console.WriteLine("\n  -- HISTORICO DE EVENTOS --\n");

        if (city.EventLog.Count == 0)
            Console.WriteLine("    Nenhum evento registrado.");
        else
            foreach (string entry in city.EventLog)
                Console.WriteLine($"    {entry}");
        Pause();
    }

    public static int? ShowEvent(GameEvent evt, IReadOnlyList<EventChoice> choices)
    {
        Console.WriteLine($"\n  EVENTO: {evt.Name} [{evt.Severity}]");
        Console.WriteLine($"  {evt.Description}\n");

        if (!evt.RequiresDecision || choices.Count == 0)
        {
            Console.WriteLine("  Efeitos aplicados automaticamente.");
            Pause();
            return null;
        }

        Console.WriteLine("  [Ana Beatriz] Prefeito, o que fazemos?\n");
        for (int i = 0; i < choices.Count; i++)
            Console.WriteLine($"    [{i + 1}] {choices[i].Description}");

        Console.Write("\n  Decisao: ");
        if (int.TryParse(Console.ReadLine()?.Trim(), out int idx) && idx >= 1 && idx <= choices.Count)
            return idx - 1;
        return 0;
    }

    public static void ShowChoiceResult(EventChoice choice)
    {
        Console.WriteLine($"\n  [Ana Beatriz] {choice.OutcomeMessage}");
        if (choice.PopularityEffect != 0)
            Console.WriteLine($"    Popularidade: {choice.PopularityEffect:+#;-#} pontos");
        if (choice.TreasuryEffect != 0)
            Console.WriteLine($"    Tesouro: R$ {choice.TreasuryEffect:+#,0;-#,0}");
        if (choice.PopulationEffect != 0)
            Console.WriteLine($"    Populacao: {choice.PopulationEffect * 100:+#.#;-#.#}%");
        Pause();
    }

    public static void ShowBuild(ZoneDefinition zone)
    {
        Console.WriteLine($"\n  [Ana Beatriz] {zone.DisplayName} construida.");
        Console.WriteLine($"  Custo: R$ {zone.BuildCost:N0}  |  Empregos: {zone.Jobs}  |  Moradias: {zone.Housing}");
    }

    public static void TurnSummary(double revenue, double upkeep, double growth, double popDelta)
    {
        Console.WriteLine($"\n  -- RESUMO DO MES --");
        Console.WriteLine($"    Arrecadacao:      R$ {revenue,10:N0}");
        Console.WriteLine($"    Manutencao:      -R$ {upkeep,10:N0}");
        Console.WriteLine($"    Saldo:            R$ {revenue - upkeep,10:N0}");
        Console.WriteLine($"    Novos habitantes:    {growth,+6:N0}");
        Console.WriteLine($"    Var. popularidade:   {popDelta,+6:F1} pts");
    }

    public static void GameOver(string reason, CityState city)
    {
        Console.WriteLine();
        Console.WriteLine(Separator);
        Console.WriteLine("  FIM DE JOGO");
        Console.WriteLine(Separator);
        Console.WriteLine($"  {reason}");
        Console.WriteLine($"  Meses no cargo:  {city.CurrentTurn - 1}");
        Console.WriteLine($"  Populacao final: {city.Population:N0}");
        Console.WriteLine($"  Tesouro final:   R$ {city.Treasury:N0}");
        Console.WriteLine(Separator);
    }

    public static void Victory(string message, CityState city)
    {
        Console.WriteLine();
        Console.WriteLine(Separator);
        Console.WriteLine("  MANDATO ENCERRADO");
        Console.WriteLine(Separator);
        Console.WriteLine($"  {message}");
        Console.WriteLine($"  Populacao: {city.Population:N0}  |  Tesouro: R$ {city.Treasury:N0}");
        Console.WriteLine(Separator);
    }

    public static bool ConfirmResign()
    {
        Console.Write("\n  Confirma renuncia? (s/n): ");
        return Console.ReadLine()?.Trim().Equals("s", StringComparison.OrdinalIgnoreCase) == true;
    }

    public static void Pause()
    {
        Console.WriteLine("\n  [ENTER para continuar]");
        Console.ReadLine();
    }

    private static string ReadNonEmpty(string fallback)
    {
        string? input = Console.ReadLine()?.Trim();
        return string.IsNullOrWhiteSpace(input) ? fallback : input;
    }
}

// Fluxo principal do jogo: turnos, acoes e fim de jogo
sealed class GameLoop
{
    private readonly CityState _city = new();
    private readonly EventEngine _events = new(new Random());

    public void Run()
    {
        ConsoleUI.Clear();
        ConsoleUI.Banner();

        var (mayor, city) = ConsoleUI.Introduction();
        _city.MayorName = mayor;
        _city.CityName = city;

        bool running = true;

        while (running)
        {
            double revenue = EconomyCalculator.CalculateRevenue(_city);
            double popDelta = EconomyCalculator.CalculatePopularityDelta(_city);

            ConsoleUI.Clear();
            ConsoleUI.MonthlyPanel(_city, revenue, popDelta);

            bool turnDone = false;

            while (!turnDone)
            {
                int action = ConsoleUI.MainMenu();

                switch (action)
                {
                    case 1:
                        ExecuteBuild();
                        break;
                    case 2:
                        ConsoleUI.TaxMenu(_city);
                        break;
                    case 3:
                        ConsoleUI.CityDetails(_city);
                        break;
                    case 4:
                        turnDone = true;
                        break;
                    case 5:
                        ConsoleUI.EventHistory(_city);
                        break;
                    case 0:
                        if (ConsoleUI.ConfirmResign())
                        {
                            ConsoleUI.GameOver("O prefeito renunciou ao cargo.", _city);
                            return;
                        }
                        break;
                    default:
                        Console.WriteLine("  Opcao invalida.");
                        break;
                }

                if (!turnDone)
                {
                    revenue = EconomyCalculator.CalculateRevenue(_city);
                    popDelta = EconomyCalculator.CalculatePopularityDelta(_city);
                    ConsoleUI.Clear();
                    ConsoleUI.MonthlyPanel(_city, revenue, popDelta);
                }
            }

            ProcessEndOfTurn(revenue, popDelta);

            var (over, reason) = EconomyCalculator.CheckGameOver(_city);
            if (over)
            {
                ConsoleUI.GameOver(reason, _city);
                running = false;
                continue;
            }

            var (ended, message) = EconomyCalculator.CheckVictory(_city);
            if (ended)
            {
                ConsoleUI.Victory(message, _city);
                running = false;
            }
        }
    }

    private void ExecuteBuild()
    {
        ZoneType? type = ConsoleUI.BuildMenu(_city);
        if (type is null) return;

        ZoneDefinition? def = ZoneCatalog.FindByType(type.Value);
        if (def is null) return;

        _city.Treasury -= def.BuildCost;
        _city.BuiltZones.Add(type.Value);
        ConsoleUI.ShowBuild(def);
    }

    private void ProcessEndOfTurn(double revenue, double popularityDelta)
    {
        double upkeep = _city.TotalUpkeep;
        _city.Treasury += revenue - upkeep;

        double growth = EconomyCalculator.CalculatePopulationGrowth(_city);
        _city.Population += growth;

        _city.Popularity += popularityDelta;
        _city.ClampPopularity();

        ConsoleUI.TurnSummary(revenue, upkeep, growth, popularityDelta);

        GameEvent? evt = _events.Roll(_city);

        if (evt is not null)
        {
            var choices = EventCatalog.GetChoices(evt.Name);
            EventEngine.ApplyBaseEffects(_city, evt);

            int? decision = ConsoleUI.ShowEvent(evt, choices);

            if (decision.HasValue && decision.Value < choices.Count)
            {
                var choice = choices[decision.Value];
                EventEngine.ApplyChoice(_city, choice);
                ConsoleUI.ShowChoiceResult(choice);
            }
        }
        else
        {
            Console.WriteLine("\n  Nenhum evento relevante este mes.");
            ConsoleUI.Pause();
        }

        _city.CurrentTurn++;
    }
}