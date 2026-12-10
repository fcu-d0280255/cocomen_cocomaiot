using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cocoma.ClawApp.Business.CoreBusiness.BingoBunsiness
{
    /// <summary>
    /// 賓果遊戲製作工廠
    /// </summary>
    public static class BingoFactory
    {
        /// <summary>
        /// 賓果數字產生
        /// </summary>
        /// <returns></returns>
        public static string Generator()
        {
            List<int> hashtable = new List<int>();
            Random ran = new Random();

            int bingoNum = 9;
            int minBallNumber = 101;
            int mixBallNumber = 199;

            for (int i = 0; hashtable.Count < bingoNum; i++)
            {
                int ranValue = ran.Next(minBallNumber, mixBallNumber);
                if (!hashtable.Contains(ranValue))
                {
                    hashtable.Add(ranValue);
                }
            }

            return string.Join(",", hashtable);
        }
        
        /// <summary>
        /// 賓果的八種結果
        /// </summary>
        /// <param name="bingoArray">賓果陣列</param>
        /// <returns></returns>
        public static List<int[]> GetBingoRule(int[] bingoArray)
        {
            return new List<int[]> {
                new int[] { bingoArray[0], bingoArray[1], bingoArray[2] },
                new int[] { bingoArray[3], bingoArray[4], bingoArray[5] },
                new int[] { bingoArray[6], bingoArray[7], bingoArray[8] },
                new int[] { bingoArray[0], bingoArray[3], bingoArray[6] },
                new int[] { bingoArray[1], bingoArray[4], bingoArray[7] },
                new int[] { bingoArray[2], bingoArray[5], bingoArray[8] },
                new int[] { bingoArray[0], bingoArray[4], bingoArray[8] },
                new int[] { bingoArray[2], bingoArray[4], bingoArray[6] }};
        }

        /// <summary>
        /// 設置使用者九宮格布林表
        /// </summary>
        /// <param name="dbBall">九宮格數字表</param>
        /// <param name="userBall">使用者擁有的球</param>
        /// <returns>ex:[0,1,0,0,1,1,0,0,1]</returns>
        public static int[] SetSelectedBall(int[] dbBall, int[] userBall)
        {
            List<int> hasBall = new List<int>();
            foreach (var item in dbBall)
            {
                hasBall.Add(Convert.ToInt32(Array.IndexOf(userBall, item) >= 0));
            }

            return hasBall.ToArray();
        }
    }
}
