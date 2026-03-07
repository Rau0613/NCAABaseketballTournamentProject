using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrackerLibrary.Models;

namespace TrackerLibrary.DataAccess
{
    public interface IDataConnection
    {
        // 传入一个没有Id的PrizeModel对象，返回一个有Id的对象
        PrizeModel CreatePrize(PrizeModel model);
        // 传入一个没有Id的PersonModel对象，返回一个有Id的对象
        PersonModel CreatePerson(PersonModel model);
    }
}
