using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrackerLibrary.DataAccess;

namespace TrackerLibrary
{
    public static class GlobalConfig
    {
        public static IDataConnection? Connection { get; private set; }

        /// <summary>
        /// 为什么不写成 public static SqlConnector Connection = new();
        /// 设计的初衷是为了方便切换不同数据库
        /// </summary>
        public static void InitializeConnections()
        {
            Connection = new SqlConnector();
            /*
                if (Settings.Default.DatabaseType == "Sql")
                {
                    Connection = new SqlConnector();
                }
                else
                {
                    Connection = new TextConnector();
                } 
            */
        }
    }
}
