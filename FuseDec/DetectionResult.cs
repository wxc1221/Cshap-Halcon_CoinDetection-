using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuseDec
{
    public static  class DetectionResult
    {
        private static int coinYiJiaoCount;
        private static int coinWuJiaoCount;
        private static int coinYiYuanCount;
        private static double coinTotalMoney;

        public static int CoinYiJiaoCount { get => coinYiJiaoCount; set => coinYiJiaoCount = value; }
        public static int CoinWuJiaoCount { get => coinWuJiaoCount; set => coinWuJiaoCount = value; }
        public static int CoinYiYuanCount { get => coinYiYuanCount; set => coinYiYuanCount = value; }
        public static double CoinTotalMoney { get => coinTotalMoney; set => coinTotalMoney = value; }
    }
}
