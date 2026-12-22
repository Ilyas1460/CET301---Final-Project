using RussianFlashcards.Models;

namespace RussianFlashcards.Data;

public static class StarterDecks
{
    public static List<(string Name, List<Card> Cards)> Create() =>
    [
        ("Alphabet", Alphabet()),
        ("Greetings", Greetings()),
        ("Numbers", Numbers()),
        ("Food", Food()),
    ];

    private static List<Card> Alphabet() =>
    [
        New("А а", "like a in \"father\"", "a", "арбуз (watermelon)"),
        New("Б б", "like b in \"bat\"", "b", "банан (banana)"),
        New("В в", "like v in \"van\"", "v", "вода (water)"),
        New("Г г", "like g in \"go\"", "g", "город (city)"),
        New("Д д", "like d in \"dog\"", "d", "дом (house)"),
        New("Е е", "like ye in \"yes\"", "ye", "еда (food)"),
        New("Ё ё", "like yo in \"yoga\"", "yo", "ёж (hedgehog)"),
        New("Ж ж", "like s in \"measure\"", "zh", "жук (beetle)"),
        New("З з", "like z in \"zoo\"", "z", "зонт (umbrella)"),
        New("И и", "like ee in \"see\"", "i", "игра (game)"),
        New("Й й", "like y in \"boy\"", "y", "йогурт (yogurt)"),
        New("К к", "like k in \"kite\"", "k", "кот (cat)"),
        New("Л л", "like l in \"lamp\"", "l", "лампа (lamp)"),
        New("М м", "like m in \"map\"", "m", "мама (mum)"),
        New("Н н", "like n in \"net\"", "n", "нос (nose)"),
        New("О о", "like o in \"more\" (when stressed)", "o", "он (he)"),
        New("П п", "like p in \"pet\"", "p", "парк (park)"),
        New("Р р", "a rolled r", "r", "рыба (fish)"),
        New("С с", "like s in \"sun\"", "s", "сок (juice)"),
        New("Т т", "like t in \"top\"", "t", "там (there)"),
        New("У у", "like oo in \"moon\"", "u", "ухо (ear)"),
        New("Ф ф", "like f in \"fun\"", "f", "фото (photo)"),
        New("Х х", "like ch in Scottish \"loch\"", "kh", "хлеб (bread)"),
        New("Ц ц", "like ts in \"cats\"", "ts", "цирк (circus)"),
        New("Ч ч", "like ch in \"chair\"", "ch", "чай (tea)"),
        New("Ш ш", "like sh in \"shop\"", "sh", "шар (ball, balloon)"),
        New("Щ щ", "a long, soft sh", "shch", "щи (cabbage soup)"),
        New("Ъ ъ", "hard sign: no sound, keeps the sounds around it apart", "-", "объект (object)"),
        New("Ы ы", "no English match; a little like i in \"bill\"", "y", "мы (we)"),
        New("Ь ь", "soft sign: no sound, softens the letter before it", "'", "мать (mother)"),
        New("Э э", "like e in \"met\"", "e", "это (this)"),
        New("Ю ю", "like u in \"use\"", "yu", "юг (south)"),
        New("Я я", "like ya in \"yard\"", "ya", "яблоко (apple)"),
    ];

    private static List<Card> Greetings() =>
    [
        New("Привет", "Hi", "privet", "Привет, Анна! (Hi, Anna!)"),
        New("Здравствуйте", "Hello (formal)", "zdravstvuyte"),
        New("Доброе утро", "Good morning", "dobroye utro"),
        New("Добрый день", "Good afternoon", "dobryy den'"),
        New("Добрый вечер", "Good evening", "dobryy vecher"),
        New("Спокойной ночи", "Good night", "spokoynoy nochi"),
        New("До свидания", "Goodbye", "do svidaniya"),
        New("Пока", "Bye (informal)", "poka"),
        New("Спасибо", "Thank you", "spasibo", "Спасибо большое! (Thank you very much!)"),
        New("Пожалуйста", "Please, you're welcome", "pozhaluysta"),
        New("Извините", "Excuse me, sorry", "izvinite"),
        New("Как дела?", "How are you?", "kak dela"),
    ];

    private static List<Card> Numbers() =>
    [
        New("ноль", "zero", "nol'"),
        New("один", "one", "odin"),
        New("два", "two", "dva"),
        New("три", "three", "tri"),
        New("четыре", "four", "chetyre"),
        New("пять", "five", "pyat'"),
        New("шесть", "six", "shest'"),
        New("семь", "seven", "sem'"),
        New("восемь", "eight", "vosem'"),
        New("девять", "nine", "devyat'"),
        New("десять", "ten", "desyat'"),
    ];

    private static List<Card> Food() =>
    [
        New("хлеб", "bread", "khleb"),
        New("вода", "water", "voda"),
        New("молоко", "milk", "moloko"),
        New("чай", "tea", "chay", "Чай с молоком (tea with milk)"),
        New("кофе", "coffee", "kofe"),
        New("сок", "juice", "sok"),
        New("сыр", "cheese", "syr"),
        New("мясо", "meat", "myaso"),
        New("рыба", "fish", "ryba"),
        New("суп", "soup", "sup"),
        New("яйцо", "egg", "yaytso"),
        New("яблоко", "apple", "yabloko"),
    ];

    private static Card New(string russian, string meaning, string transliteration, string example = "") =>
        new() { Russian = russian, Meaning = meaning, Transliteration = transliteration, Example = example };
}
