using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrackerLibrary.Models;

namespace TrackerLibrary.DataAccess
{
    public class TextConnector : IDataConnection
    {
        private const string PrizesFile = "PrizeModels.csv";
        public PrizeModel CreatePrize(PrizeModel model)
        {
            List<PrizeModel> prizes = PrizesFile.FullFilePath().LoadFile().ConvertToPrizeModels();

            int currentId = 1;

            // 如果有Id就寻找最大Id，OrderByDescending按 Id 从大到小排序
            if (prizes.Count > 0)
            {
                currentId = prizes.OrderByDescending(x => x.Id).First().Id + 1;
            }

            model.Id = currentId;

            prizes.Add(model);

            // 如果没有文件，保存时会自动创建，但是会将原文件覆盖
            prizes.SaveToPrizeFile(PrizesFile);

            return model;
        }

        private const string PersonFile = "PersonModels.csv";
        public PersonModel CreatePerson(PersonModel model)
        {
            List<PersonModel> person = PersonFile.FullFilePath().LoadFile().ConvertToPersonModels();

            int currentId = 1;

            // 如果有Id就寻找最大Id，OrderByDescending按 Id 从大到小排序
            if (person.Count > 0)
            {
                currentId = person.OrderByDescending(x => x.Id).First().Id + 1;
            }

            model.Id = currentId;

            person.Add(model);

            // 如果没有文件，保存时会自动创建，但是会将原文件覆盖
            person.SaveToPersonFile(PersonFile);

            return model;
        }

    }
}
