using Practice.Controllers;
using Service.Helpers.Enums;

GameController controller = new();
while (true)
{
    Console.WriteLine("1-Create\n2-Delete\n3-Edit\n4-GetAll\n5-GetById\n6-GetAverageOfPrices\n7-BestRatingGame\n8-SearchByName\n9-FilterByReleaseDate");
key:  Console.WriteLine("Input keyword:");
    string text = Console.ReadLine();
    if (string.IsNullOrEmpty(text))
    {
        Console.WriteLine("Keyword can't be empty, input again:"); goto key;
    }
    int key;
    if(!int.TryParse(text,out key))
    {
        Console.WriteLine("Input key again:"); goto key;
    }
    else
    {
        switch (key)
        {
            case (int)GameMethods.Create:  controller.Create(); break;
            case (int)GameMethods.Delete: controller.Delete(); break;
            case (int)GameMethods.Edit: controller.Edit(); break;
            case (int)GameMethods.GetAll: controller.GetAll(); break;
            case (int)GameMethods.GetById: controller.GetById(); break;
            case (int)GameMethods.GetAverageOfPrices: controller.GetAverageOfPrices(); break;
            case(int)GameMethods.BestRatingGame: controller.BestRatingGame(); break;
            case (int)GameMethods.SearchByName: controller.SearchByName(); break;
            case (int)GameMethods.FilterByReleaseDate: controller.FilterByReleaseDate(); break;
            case 0: break;

        }
    }

}