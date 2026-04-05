//// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

Console.WriteLine("========== 斗地主发牌器 ==========\n");

// 1. 生成一副标准扑克牌
List<Puke> cardDeck = CreateStandardCardDeck();

// 2. 洗牌（ Fisher–Yates 高效洗牌算法）
ShuffleCards(cardDeck);

// 3. 发牌（分给3个玩家 + 底牌）
DealCards(cardDeck, out var player1, out var player2, out var player3, out var lordCards);

// 4. 对所有手牌排序（斗地主规则：3<4<...<K<A<2<小王<大王）
SortCardsByDoudizhuRule(player1);
SortCardsByDoudizhuRule(player2);
SortCardsByDoudizhuRule(player3);
SortCardsByDoudizhuRule(lordCards);

// 5. 打印结果
PrintPlayerCards("玩家1", player1);
PrintPlayerCards("玩家2", player2);
PrintPlayerCards("玩家3", player3);
PrintPlayerCards("地主底牌", lordCards);

Console.WriteLine("\n========== 发牌完成 ==========");
Console.ReadKey();

/// <summary>
/// 扑克牌类（封装优化，属性化，可读性拉满）
/// </summary>
class Puke
{
    public string Number { get; }
    public char Color { get; }

    public Puke (string number, char color)
    {
        Number = number;
        Color = color;
    }

    public override string ToString()
    {
        return Number == "小王" || Number == "大王" ?  $"{Number}" : $"{Color}{Number}";
    }

}


partial  class Program
{
    private const int TotalCards = 54;

    private const int CardsPerPlayer = 17;

    private const int LoradCards = 3;

    private static readonly Random _random = new Random(110);

    #region 核心功能封装

    /// <summary>
    /// 生成标准的54张斗地主扑克牌
    /// </summary>
    /// <returns></returns>
    private static List<Puke> CreateStandardCardDeck()
    {
        List<Puke> deck = new List<Puke>();
        string[] numbers = { "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K", "A", "2" };
        //char[] colors = { '♠', '♥', '♣', '♦' }; // 黑桃、红桃、梅花、方块（直观显示）
        char[] colors = { '黑', '红', '梅', '方' };

        foreach (var item in numbers)
        {
            foreach (var item1 in colors)
            {
                deck.Add(new Puke(item, item1));
            }

        }
        deck.Add(new Puke("大王", '王'));
        deck.Add(new Puke("大王", '王'));
        return deck;
    }



    /// <summary>
    /// 洗牌算法（随机打乱顺序）
    /// </summary
    private static void ShuffleCards(List<Puke> deck)
    {
        for (int i = deck.Count - 1; i >= 0; i--)
        {
            int randomIndex = _random.Next(i + 1); //随机数字是左开，又闭，所以要加1
            (deck[i], deck[randomIndex]) = (deck[randomIndex], deck[i]);

        }
    }


    /// <summary>
    /// 发牌：3人各17张，剩余3张底牌
    /// </summary>
    private static void DealCards(List<Puke> deck, out List<Puke> p1, out List<Puke> p2, out List<Puke> p3, out List<Puke> lord)
    {
        p1 = deck.Take(CardsPerPlayer).ToList();
        p2 = deck.Skip(CardsPerPlayer).Take(CardsPerPlayer).ToList();
        p3 = deck.Skip(CardsPerPlayer * 2).Take(CardsPerPlayer).ToList();
        lord = deck.Skip(CardsPerPlayer * 3).Take(LoradCards).ToList();
    }




    /// <summary>
    /// 按照斗地主规则排序手牌
    /// 规则：3 < 4 < ... < K < A < 2 < 小王 < 大王
    /// </summary>
    private static void SortCardsByDoudizhuRule(List<Puke> cards)
    {
        string[] cardWeight = { "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K", "A", "2", "小王", "大王" };

        cards.Sort((a, b) =>
        {
            int weightA = Array.IndexOf(cardWeight, a.Number);
            int weightB = Array.IndexOf(cardWeight, b.Number);
            return weightA.CompareTo(weightB);
        });
    
    }



    /// <summary>
    /// 格式化输出玩家手牌
    /// </summary>
    private static void PrintPlayerCards(string playerName, List<Puke> cards)
    {
        Console.WriteLine($"\n【{playerName}】({cards.Count})张");
        Console.WriteLine(string.Join(" ",cards));
    }

    #endregion
}





