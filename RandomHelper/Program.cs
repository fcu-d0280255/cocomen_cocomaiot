using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Program
    {
        static void Main(string[] args)
        {
            var runtimes = 100000.0;
            var layer = 10.0;
            var totalweight = 0.0;
            Dictionary<string, int> result = new Dictionary<string, int>();
            List<TestObject> sample = new List<TestObject>
            {
                new TestObject{Name = "A", Weight= 10 },
                new TestObject{Name = "B", Weight= 80 },
                new TestObject{Name = "C", Weight= 200 },
                new TestObject{Name = "D", Weight= 10 },
                new TestObject{Name = "E", Weight= 2000 },
                new TestObject{Name = "F", Weight= 10 },
            };

            sample.ForEach(x => result.Add(x.Name, 0));
            sample.ForEach(x => totalweight += x.Weight);

            for (int j = 1; j <= layer; j++)
            {
                for (int i = 0; i < runtimes; i++)
                {
                    var aaa = RandomHelper.GetRandomList<TestObject>(sample, 1);
                    var temp = aaa.Single();
                    var current = result[temp.Name];
                    result[temp.Name] = current + 1;
                }
            }

            foreach (var item in sample)
            {
                Console.WriteLine(String.Format(
                    "Name : {0},\t Weight : {1},\t count : {2},\t 計算rate : {3},\t 實際rate : {4}",
                    item.Name, item.Weight, result[item.Name], item.Weight / totalweight,
                    result[item.Name] / (runtimes * layer)
                    ));
            }
            Console.WriteLine(Environment.NewLine);
            Console.ReadKey();
        }
    }

    public class TestObject : RandomObject
    {
        public string Name { get; set; }
    }

    public class RandomHelper
    {
        /// <summary>
        /// 算法：
        /// 1.每個廣告項權重+1命名為w，防止為0情況。
        /// 2.計算出總權重n。
        /// 3.每個廣告項權重w加上從0到(n-1)的一個隨機數（即總權重以內的隨機數），得到新的權重排序值s。
        /// 4.根據得到新的權重排序值s進行排序，取前面s最大幾個。
        /// </summary>
        /// <param name="list">原始列表</param>
        /// <param name="count">隨機抽取條數</param>
        /// <returns></returns>
        public static List<T> GetRandomList<T>(List<T> list, int count) where T : RandomObject
        {
            if (list == null || list.Count <= count || count <= 0)
            {
                return list;
            }
            //計算權重總和
            int totalWeights = 0;
            for (int i = 0; i < list.Count; i++)
            {
                totalWeights += list[i].Weight + 1;  //權重+1，防止為0情況。
            }
            //隨機賦值權重
            Random ran = new Random(GetRandomSeed());  //GetRandomSeed()隨機種子，防止快速頻繁調用導致隨機一樣的問題
            List<KeyValuePair<int, int>> wlist = new List<KeyValuePair<int, int>>();    //第一個int為list下標索引、第一個int為權重排序值
            for (int i = 0; i < list.Count; i++)
            {
                int w = (list[i].Weight + 1) + ran.Next(0, totalWeights);   // （權重+1） + 從0到（總權重-1）的隨機數
                wlist.Add(new KeyValuePair<int, int>(i, w));
            }
            //排序
            wlist.Sort(
              delegate (KeyValuePair<int, int> kvp1, KeyValuePair<int, int> kvp2)
              {
                  return kvp2.Value - kvp1.Value;
              });
            //根據實際情況取排在最前面的幾個
            List<T> newList = new List<T>();
            for (int i = 0; i < count; i++)
            {
                T entiy = list[wlist[i].Key];
                newList.Add(entiy);
            }
            //隨機法則
            return newList;
        }

        public static T GetRandomObject<T>(List<T> list) where T : RandomObject
        {
            if (list == null)
            {
                return null;
            }

            T result = null;

            //計算權重總和
            int totalWeights = 0;
            for (int i = 0; i < list.Count; i++)
            {
                totalWeights += list[i].Weight;
            }

            Random rdm = new Random(GetRandomSeed());
            var number = rdm.Next(1, totalWeights);
            var rateSum = 0;
            list.ForEach(r =>
            {
                if (result != null)
                {
                    return;
                }
                if (number > rateSum && number <= (rateSum + r.Weight))
                {
                    result = r;
                }
                rateSum += r.Weight;
            });

            return result;
        }

        /// <summary>
        /// 隨機種子值
        /// </summary>
        /// <returns></returns>
        private static int GetRandomSeed()
        {
            byte[] bytes = new byte[4];
            System.Security.Cryptography.RNGCryptoServiceProvider rng = new System.Security.Cryptography.RNGCryptoServiceProvider();
            rng.GetBytes(bytes);
            return BitConverter.ToInt32(bytes, 0);
        }

    }

    /// <summary>
    /// 權重對象
    /// </summary>
    public class RandomObject
    {
        /// <summary>
        /// 權重
        /// </summary>
        public int Weight { set; get; }
    }
}
