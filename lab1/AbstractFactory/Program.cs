using Lab1.AbstractFactory;

var movie = new Movie("Inception", FactoryResolver.Get(Language.Russian));
movie.Play();

Console.WriteLine("\n-- Меняем язык на English --");
movie.SetLanguage(FactoryResolver.Get(Language.English));
movie.Play();

Console.WriteLine("\n-- Меняем язык на French --");
movie.SetLanguage(FactoryResolver.Get(Language.French));
movie.Play();
