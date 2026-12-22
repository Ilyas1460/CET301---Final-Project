using RussianFlashcards.Models;

namespace RussianFlashcards.Data;

public static class StarterWords
{
    public static List<Card> Create() =>
    [
        .. Group("Greetings",
        [
            ("Привет", "privet", "Hi", "Selam"),
            ("Здравствуйте", "zdravstvuyte", "Hello (formal)", "Merhaba"),
            ("Доброе утро", "dobroye utro", "Good morning", "Günaydın"),
            ("Добрый день", "dobryy den'", "Good afternoon", "İyi günler"),
            ("Добрый вечер", "dobryy vecher", "Good evening", "İyi akşamlar"),
            ("Спокойной ночи", "spokoynoy nochi", "Good night", "İyi geceler"),
            ("До свидания", "do svidaniya", "Goodbye", "Hoşça kalın"),
            ("Пока", "poka", "Bye (informal)", "Görüşürüz"),
            ("Спасибо", "spasibo", "Thank you", "Teşekkürler"),
            ("Пожалуйста", "pozhaluysta", "Please / You're welcome", "Lütfen / Rica ederim"),
            ("Извините", "izvinite", "Excuse me", "Affedersiniz"),
            ("Как дела?", "kak dela", "How are you?", "Nasılsın?"),
        ]),
        .. Group("Numbers",
        [
            ("ноль", "nol'", "zero", "sıfır"),
            ("один", "odin", "one", "bir"),
            ("два", "dva", "two", "iki"),
            ("три", "tri", "three", "üç"),
            ("четыре", "chetyre", "four", "dört"),
            ("пять", "pyat'", "five", "beş"),
            ("шесть", "shest'", "six", "altı"),
            ("семь", "sem'", "seven", "yedi"),
            ("восемь", "vosem'", "eight", "sekiz"),
            ("девять", "devyat'", "nine", "dokuz"),
            ("десять", "desyat'", "ten", "on"),
        ]),
        .. Group("Food",
        [
            ("хлеб", "khleb", "bread", "ekmek"),
            ("вода", "voda", "water", "su"),
            ("молоко", "moloko", "milk", "süt"),
            ("чай", "chay", "tea", "çay"),
            ("кофе", "kofe", "coffee", "kahve"),
            ("сок", "sok", "juice", "meyve suyu"),
            ("сыр", "syr", "cheese", "peynir"),
            ("мясо", "myaso", "meat", "et"),
            ("рыба", "ryba", "fish", "balık"),
            ("суп", "sup", "soup", "çorba"),
            ("яйцо", "yaytso", "egg", "yumurta"),
            ("яблоко", "yabloko", "apple", "elma"),
        ]),
        .. Group("Animals",
        [
            ("кот", "kot", "cat", "kedi"),
            ("собака", "sobaka", "dog", "köpek"),
            ("птица", "ptitsa", "bird", "kuş"),
            ("лошадь", "loshad'", "horse", "at"),
            ("корова", "korova", "cow", "inek"),
            ("медведь", "medved'", "bear", "ayı"),
            ("волк", "volk", "wolf", "kurt"),
            ("лиса", "lisa", "fox", "tilki"),
            ("мышь", "mysh'", "mouse", "fare"),
            ("курица", "kuritsa", "chicken", "tavuk"),
        ]),
        .. Group("Colours",
        [
            ("красный", "krasnyy", "red", "kırmızı"),
            ("синий", "siniy", "blue", "mavi"),
            ("зелёный", "zelyonyy", "green", "yeşil"),
            ("жёлтый", "zhyoltyy", "yellow", "sarı"),
            ("чёрный", "chyornyy", "black", "siyah"),
            ("белый", "belyy", "white", "beyaz"),
            ("оранжевый", "oranzhevyy", "orange", "turuncu"),
            ("розовый", "rozovyy", "pink", "pembe"),
            ("серый", "seryy", "grey", "gri"),
            ("коричневый", "korichnevyy", "brown", "kahverengi"),
        ]),
    ];

    private static IEnumerable<Card> Group(string category,
        (string Russian, string Transliteration, string English, string Turkish)[] words) =>
        words.Select(word => new Card
        {
            Category = category,
            Russian = word.Russian,
            Transliteration = word.Transliteration,
            English = word.English,
            Turkish = word.Turkish
        });
}
