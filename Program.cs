using modul6_103082400039;
using System;


class Program
{
    static void Main(string[] args)
    {
        try
        {
            SayaTubeUser user = new SayaTubeUser("Melia Amanda");

            string[] films = {
                "Interstellar", "Inception", "Titanic", "Avatar",
                "Joker", "Parasite", "Frozen", "Coco",
                "Up", "Avengers"
            };

            foreach (var film in films)
            {
                SayaTubeVideo video = new SayaTubeVideo($"Review Film {film} oleh Melia Amanda");
                video.IncreasePlayCount(100);
                user.AddVideo(video);
            }

            user.PrintAllVideoPlaycount();

            Console.WriteLine("\nTotal PlayCount: " + user.GetTotalVideoPlayCount());

            SayaTubeVideo test = new SayaTubeVideo("Test Overflow");

            for (int i = 0; i < 100; i++)
            {
                test.IncreasePlayCount(25000000);
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
}