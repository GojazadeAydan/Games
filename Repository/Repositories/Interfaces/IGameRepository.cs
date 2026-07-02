using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories.Interfaces
{
    public interface IGameRepository :IBaseRepository<Game>
    {
        double GetAverageOfPrices();
        Game BestRatingGame();

    }
}
