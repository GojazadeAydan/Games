using Domain.Entities;
using Repository.Repositories.Interfaces;
using Service.Exceptions;
using Service.Helpers.Constants;
using Service.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services
{
    public class GameService : IGameService
    {
        private readonly IGameRepository _gameRepo;
        public GameService(IGameRepository gameRepo)
        {
            _gameRepo = gameRepo;
        }
        public Game BestRatingGame()
        {
            return _gameRepo.BestRatingGame();
        }

        public void Create(Game game)
        {
            _gameRepo.Create(game);
        }

        public void Delete(int id)
        {
            Game game = _gameRepo.GetById(id);
            if(game==null) throw new NotFoundException(ExceptionMessages.NotFound);
            _gameRepo.Delete(game);
        }

        public void Edit(int id)
        {
           Game game=_gameRepo.GetById(id);
            if (game == null) throw new NotFoundException(ExceptionMessages.NotFound);
            _gameRepo.Edit(game);

        }

        public IEnumerable<Game> GetAll()
        {
            return _gameRepo.GetAll();
        }

        public double GetAverageOfPrices()
        {
            return _gameRepo.GetAverageOfPrices();
        }

        public Game GetById(int id)
        {
           return _gameRepo.GetById(id) ?? throw new NotFoundException(ExceptionMessages.NotFound);
        }

        public IEnumerable<Game> SearchByName(string str)
        {
            return _gameRepo.SearchWithConditions(m => m.Name.Trim().Contains(str.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        public IEnumerable<Game> FilterByReleaseDate(int startYear, int finishYear)
        {
            return _gameRepo.SearchWithConditions(m => m.ReleaseDate.Year >= startYear && m.ReleaseDate.Year <= finishYear);
        }

    }
}
