using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrackerLibrary.Models;
using Microsoft.Data.SqlClient;
using Dapper;

namespace TrackerLibrary.DataAccess
{
    public class SqlConnector : IDataConnection
    {
        /// <summary>
        /// 通过CreatePrizeForm的UI创建PrizeModel对象并获取除Id外的参数，这里将参数存入sqlserver数据库并返回一个生成的Id
        /// </summary>
        /// <param name="model">创建的奖项对象</param>
        /// <returns>包含了Id的奖项对象</returns>
        public PrizeModel CreatePrize(PrizeModel model)
        {
            using (IDbConnection connection = new SqlConnection(GlobalConfig.CnnString("MyDatabaseConnection")))
            {
                var p = new DynamicParameters();
                // 创建Dapper参数对象，是一个用来装参数的容器
                p.Add("@PlaceNumber", model.PlaceNumber);
                p.Add("@PlaceName", model.PlaceName);
                p.Add("@PrizeAmount", model.PrizeAmount);
                p.Add("@PrizePercentage", model.PrizePercentage);
                p.Add("@Id", 0, dbType: DbType.Int32, direction: ParameterDirection.Output);
                // ParameterDirection默认为Intput输入参数，改为Output告诉数据库这是一个输出参数，初始值为0，Int类型，

                connection.Execute("dbo.spPrizes_Insert", p ,commandType: CommandType.StoredProcedure);
                // 调用存储过程spPrizes_Insert，并将p传进去执行，commandType告诉Dapper这不是普通 SQL 语句，而是一个存储过程。

                model.Id = p.Get<int>("@Id");
                // 从参数集合里，取出名为 @id 的值

                return model;
            }
            // 使用using用完自动释放数据库连接
        }

        public PersonModel CreatePerson(PersonModel model)
        {
            using (IDbConnection connection = new SqlConnection(GlobalConfig.CnnString("MyDatabaseConnection")))
            {
                var p = new DynamicParameters();

                p.Add("@FirstName", model.FirstName);
                p.Add("@LastName", model.LastName);
                p.Add("@CellPhoneNumber", model.CellPhoneNumber);
                p.Add("@EmailAddress", model.EmailAddress);
                p.Add("Id", 0, dbType: DbType.Int32, direction: ParameterDirection.Output);

                connection.Execute("dbo.spPeople_Insert", p, commandType: CommandType.StoredProcedure);
                model.Id = p.Get<int>("@Id");

                return model;
            }
        }
    }
}
