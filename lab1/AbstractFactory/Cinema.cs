namespace Lab1.AbstractFactory;

public enum Language { Russian, English, French }

// продукты
public interface IAudioTrack
{
    Language Language { get; }
    string Describe();
}

public interface ISubtitles
{
    Language Language { get; }
    string Describe();
}

public class AudioTrack(Language lang) : IAudioTrack
{
    public Language Language { get; } = lang;
    public string Describe() => $"Звуковая дорожка: {Language}";
}

public class Subtitles(Language lang) : ISubtitles
{
    public Language Language { get; } = lang;
    public string Describe() => $"Субтитры: {Language}";
}

// абстрактная фабрика
public interface ICinemaFactory
{
    IAudioTrack CreateAudio();
    ISubtitles CreateSubtitles();
}

public class RussianCinemaFactory : ICinemaFactory
{
    public IAudioTrack CreateAudio() => new AudioTrack(Language.Russian);
    public ISubtitles CreateSubtitles() => new Subtitles(Language.Russian);
}

public class EnglishCinemaFactory : ICinemaFactory
{
    public IAudioTrack CreateAudio() => new AudioTrack(Language.English);
    public ISubtitles CreateSubtitles() => new Subtitles(Language.English);
}

public class FrenchCinemaFactory : ICinemaFactory
{
    public IAudioTrack CreateAudio() => new AudioTrack(Language.French);
    public ISubtitles CreateSubtitles() => new Subtitles(Language.French);
}

// кинопрокат
public class Movie(string title, ICinemaFactory factory)
{
    public string Title { get; } = title;
    private IAudioTrack _audio = factory.CreateAudio();
    private ISubtitles _subtitles = factory.CreateSubtitles();

    // смена языка автоматически меняет и аудио, и субтитры
    public void SetLanguage(ICinemaFactory newFactory)
    {
        _audio = newFactory.CreateAudio();
        _subtitles = newFactory.CreateSubtitles();
    }

    public void Play()
    {
        Console.WriteLine($"Фильм: {Title}");
        Console.WriteLine($"  {_audio.Describe()}");
        Console.WriteLine($"  {_subtitles.Describe()}");
    }
}

public static class FactoryResolver
{
    public static ICinemaFactory Get(Language lang) => lang switch
    {
        Language.Russian => new RussianCinemaFactory(),
        Language.English => new EnglishCinemaFactory(),
        Language.French  => new FrenchCinemaFactory(),
        _ => throw new ArgumentOutOfRangeException(nameof(lang))
    };
}
