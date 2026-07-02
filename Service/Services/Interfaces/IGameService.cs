using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.Services.Interfaces
{
    public interface IGameService
    {
        void Create(Game game);
        void Delete(int id);
        void Edit(int id);

        IEnumerable<Game> GetAll();
        Game GetById(int id);
        
        double GetAverageOfPrices();
        Game BestRatingGame();
        IEnumerable<Game> SearchByName(string str);
        IEnumerable<Game> FilterByReleaseDate(int startYear,int finishYear);

    }
}
