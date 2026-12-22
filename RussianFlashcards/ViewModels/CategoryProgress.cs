namespace RussianFlashcards.ViewModels;

public class CategoryProgress(string name, int learned, int total)
{
    public string Name { get; } = name;

    public double Fraction => total == 0 ? 0 : (double)learned / total;

    public string Text => $"{learned} of {total} learnt";
}
