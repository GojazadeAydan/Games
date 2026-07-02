using Domain.Entities;
using Repository.Data;
using Repository.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
    public class GameRepository : BaseRepository<Game>, IGameRepository
    {
        public Game BestRatingGame()
        {
            var data=AppDbContext<Game>.datas.OrderByDescending(m => m.Rating);
            return data.FirstOrDefault();

        }

        public double GetAverageOfPrices()
        {
          return AppDbContext<Game>.datas.Average(m=> m.Price);
        }
    }
    
}
