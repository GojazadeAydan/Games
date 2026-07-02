using Domain.Entities;
using Repository.Repositories;
using Repository.Repositories.Interfaces;
using Service.Services;
using Service.Services.Interfaces;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice.Controllers
{
    internal class GameController
    {
        IGameRepository gameRepo = new GameRepository();
        private readonly IGameService _gameService;
        public GameController()
        {
            _gameService = new GameService(gameRepo);
        }
        private int id = 0;
        public void Create()
        {
            id++;
            Console.WriteLine("Input Name:");
            string name = Console.ReadLine();
            Console.WriteLine("Input Rating :");
            int rating=int.Parse(Console.ReadLine());
            Console.WriteLine("Input Price:");
            double price = double.Parse(Console.ReadLine());
            Console.WriteLine("Input Release Date:");
            DateTime releaseDate= DateTime.Now;

            Game game = new()
            {
                Id = id,
                Name=name,
                Rating=rating,
                Price=price,
                ReleaseDate=releaseDate,

            };
            _gameService.Create(game);

        }

        public void Delete()
        {
        input: Console.WriteLine("Input id of the game you want to delete:");
            string text = Console.ReadLine();
            if(!int.TryParse(text, out id))
            {
                Console.WriteLine("Input id again:"); goto input;
            }
            else
            {
                _gameService.Delete(id);
            }
            

        }

        public void Edit()
        {
            Console.WriteLine("Input id of the game you want to edit:");
        input2: string text = Console.ReadLine();
            if (!int.TryParse(text, out id))
            {
                Console.WriteLine("Input id again:"); goto input2;
            }
            else
            {
               Game game= _gameService.GetById(id);
                Console.WriteLine("Name:");
                string name= Console.ReadLine();
                Console.WriteLine("Input Rating :");
                string rating = Console.ReadLine();
                Console.WriteLine("Input Price:");
                string price = Console.ReadLine();
                Console.WriteLine("Input Release Date:");
                string releaseDate = Console.ReadLine();
                if (!string.IsNullOrEmpty(name)) game.Name = name;
                if (!string.IsNullOrEmpty(rating)) game.Rating = int.Parse(rating);
                if(!string.IsNullOrEmpty(price)) game.Price = int.Parse(price);
                if(!string.IsNullOrEmpty(releaseDate)) game.ReleaseDate=DateTime.Parse(releaseDate);

            }
        }

        public void GetAll()
        {
            var data=_gameService.GetAll();
            foreach (var item in data)
            {
                Console.WriteLine($"Id:{item.Id} Name:{item.Name} Rating:{item.Rating} Price:{item.Price} ReleaseDate:{item.ReleaseDate}");
            }
        }

        public void GetById()
        {
        input3: Console.WriteLine("Input id:");
            string text = Console.ReadLine();
            if (!int.TryParse(text, out id))
            {
                Console.WriteLine("Input again:"); goto input3;
            }
            else
            {
                var data = _gameService.GetById(id);
                Console.WriteLine($"Id:{data.Id} Name:{data.Name} Rating:{data.Rating} Price:{data.Price} ReleaseDate:{data.ReleaseDate}");
            }
        }
        public void GetAverageOfPrices()
        {
            Console.WriteLine("Average of prices is:");
            Console.WriteLine(_gameService.GetAverageOfPrices());
        }
        public void BestRatingGame()
        {
            Console.WriteLine("Game with the best rating is:");
            var data = _gameService.BestRatingGame();
            Console.WriteLine($"Id:{data.Id} Name:{data.Name} Rating:{data.Rating} Price:{data.Price} ReleaseDate:{data.ReleaseDate}");
        }

        public void SearchByName()
        {
        input4:  Console.WriteLine("Input name:");
            string text= Console.ReadLine();
            if(string.IsNullOrEmpty(text))
            {
                Console.WriteLine("Can't be empty, input again:"); goto input4;
            }
            else
            {
                var data = _gameService.SearchByName(text);
                foreach (var item in data)
                {
                    Console.WriteLine($"Id:{item.Id} Name:{item.Name} Rating:{item.Rating} Price:{item.Price} ReleaseDate:{item.ReleaseDate}");
                }
            }
        }
        public void FilterByReleaseDate()
        {
            Console.WriteLine("Input startYear:");
            int startYear=int.Parse(Console.ReadLine());
            Console.WriteLine("Input finishYear:");
            int finishYear=int.Parse(Console.ReadLine());
            var data=_gameService.FilterByReleaseDate(startYear, finishYear);
            foreach (var item in data)
            {
                Console.WriteLine($"Id:{item.Id} Name:{item.Name} Rating:{item.Rating} Price:{item.Price} ReleaseDate:{item.ReleaseDate}");
            }
        }


    }
}
