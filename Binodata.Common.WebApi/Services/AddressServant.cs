using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Binodata.Common.WebApi.Services
{
    public static class AddressServant
    {
        public static string Get()
        {
            return JsonConvert.SerializeObject(Index());
        }

        public static string GetDefault()
        {
            return JsonConvert.SerializeObject(DefaultIndex());
        }

        public static Dictionary<string, IEnumerable<string>> Index()
        {
            var query =
                        from city in Citys()
                        join town in Towns() on city.CityCode equals town.CityCode
                        group town by city.CityName into g
                        select new { City = g.Key, Towns = from town in g select town.TownName };

            return query.ToDictionary(m => m.City, m => m.Towns);
        }

        public static Dictionary<string, IEnumerable<string>> DefaultIndex()
        {
            var query =
                        from city in DefaultCities()
                        join town in Towns() on city.CityCode equals town.CityCode
                        group town by city.CityName into g
                        select new { City = g.Key, Towns = from town in g select town.TownName };

            return query.ToDictionary(m => m.City, m => m.Towns);
        }

        private static List<City> DefaultCities()
        {
            var cities =  new List<City>()
            {
                 new City(){CityCode=0,CityName="請選擇"},
            };

            cities.AddRange(Citys());

            return cities;
        }


        private static List<City> Citys()
        {
            return new List<City>() {
                new City(){CityCode=1,CityName="臺北市"},
                new City(){CityCode=2,CityName="基隆市"},
                new City(){CityCode=3,CityName="新北市"},
                new City(){CityCode=4,CityName="宜蘭縣"},
                new City(){CityCode=5,CityName="新竹市"},
                new City(){CityCode=6,CityName="新竹縣"},
                new City(){CityCode=7,CityName="桃園市"},
                new City(){CityCode=8,CityName="苗栗縣"},
                new City(){CityCode=9,CityName="臺中市"},
                new City(){CityCode=11,CityName="彰化縣"},
                new City(){CityCode=12,CityName="南投縣"},
                new City(){CityCode=13,CityName="嘉義市"},
                new City(){CityCode=14,CityName="嘉義縣"},
                new City(){CityCode=15,CityName="雲林縣"},
                new City(){CityCode=16,CityName="臺南市"},
                new City(){CityCode=18,CityName="高雄市"},
                new City(){CityCode=20,CityName="澎湖縣"},
                new City(){CityCode=21,CityName="屏東縣"},
                new City(){CityCode=22,CityName="臺東縣"},
                new City(){CityCode=23,CityName="花蓮縣"},
                new City(){CityCode=24,CityName="金門縣"},
                new City(){CityCode=25,CityName="連江縣"}
            };
        }

        private static List<Town> Towns()
        {
            return new List<Town>() {
                new Town() {   CityCode =0, TownName = "請選擇", ZipCode = "000" },
                new Town() {   CityCode =1, TownName = "士林區", ZipCode = "111" },
                new Town() {   CityCode =1, TownName = "大同區", ZipCode = "103" },
                new Town() {   CityCode =1, TownName = "大安區", ZipCode = "106" },
                new Town() {   CityCode =1, TownName = "中山區", ZipCode = "104" },
                new Town() {   CityCode =1, TownName = "中正區", ZipCode = "100" },
                new Town() {   CityCode =1, TownName = "內湖區", ZipCode = "114" },
                new Town() {   CityCode =1, TownName = "文山區", ZipCode = "116" },
                new Town() {   CityCode =1, TownName = "北投區", ZipCode = "112" },
                new Town() {   CityCode =1, TownName = "松山區", ZipCode = "105" },
                new Town() {   CityCode =1, TownName = "信義區", ZipCode = "110" },
                new Town() {   CityCode =1, TownName = "南港區", ZipCode = "115" },
                new Town() {   CityCode =1, TownName = "萬華區", ZipCode = "108" },
                new Town() {   CityCode =2, TownName = "七堵區", ZipCode = "206" },
                new Town() {   CityCode =2, TownName = "中山區", ZipCode = "203" },
                new Town() {   CityCode =2, TownName = "中正區", ZipCode = "202" },
                new Town() {   CityCode =2, TownName = "仁愛區", ZipCode = "200" },
                new Town() {   CityCode =2, TownName = "安樂區", ZipCode = "204" },
                new Town() {   CityCode =2, TownName = "信義區", ZipCode = "201" },
                new Town() {   CityCode =2, TownName = "暖暖區", ZipCode = "205" },
                new Town() {   CityCode =3, TownName = "八里區", ZipCode = "249" },
                new Town() {   CityCode =3, TownName = "三芝區", ZipCode = "252" },
                new Town() {   CityCode =3, TownName = "三重區", ZipCode = "241" },
                new Town() {   CityCode =3, TownName = "三峽區", ZipCode = "237" },
                new Town() {   CityCode =3, TownName = "土城區", ZipCode = "236" },
                new Town() {   CityCode =3, TownName = "中和區", ZipCode = "235" },
                new Town() {   CityCode =3, TownName = "五股區", ZipCode = "248" },
                new Town() {   CityCode =3, TownName = "平溪區", ZipCode = "226" },
                new Town() {   CityCode =3, TownName = "永和區", ZipCode = "234" },
                new Town() {    CityCode =3, TownName = "石門區", ZipCode = "253" },
                new Town() {    CityCode =3, TownName = "石碇區", ZipCode = "223" },
                new Town() {    CityCode =3, TownName = "汐止區", ZipCode = "221" },
                new Town() {    CityCode =3, TownName = "坪林區", ZipCode = "232" },
                new Town() {    CityCode =3, TownName = "林口區", ZipCode = "244" },
                new Town() {    CityCode =3, TownName = "板橋區", ZipCode = "220" },
                new Town() {    CityCode =3, TownName = "金山區", ZipCode = "208" },
                new Town() {    CityCode =3, TownName = "泰山區", ZipCode = "243" },
                new Town() {    CityCode =3, TownName = "烏來區", ZipCode = "233" },
                new Town() {    CityCode =3, TownName = "貢寮區", ZipCode = "228" },
                new Town() {    CityCode =3, TownName = "淡水區", ZipCode = "251" },
                new Town() {    CityCode =3, TownName = "深坑區", ZipCode = "222" },
                new Town() {    CityCode =3, TownName = "新店區", ZipCode = "231" },
                new Town() {    CityCode =3, TownName = "新莊區", ZipCode = "242" },
                new Town() {    CityCode =3, TownName = "瑞芳區", ZipCode = "224" },
                new Town() {    CityCode =3, TownName = "萬里區", ZipCode = "207" },
                new Town() {    CityCode =3, TownName = "樹林區", ZipCode = "238" },
                new Town() {    CityCode =3, TownName = "雙溪區", ZipCode = "227" },
                new Town() {    CityCode =3, TownName = "蘆洲區", ZipCode = "247" },
                new Town() {    CityCode =3, TownName = "鶯歌區", ZipCode = "239" },
                new Town() {   CityCode =4, TownName = "三星鄉", ZipCode = "266" },
                new Town() {   CityCode =4, TownName = "大同鄉", ZipCode = "267" },
                new Town() {   CityCode =4, TownName = "五結鄉", ZipCode = "268" },
                new Town() {   CityCode =4, TownName = "冬山鄉", ZipCode = "269" },
                new Town() {   CityCode =4, TownName = "壯圍鄉", ZipCode = "263" },
                new Town() {   CityCode =4, TownName = "宜蘭市", ZipCode = "260" },
                new Town() {   CityCode =4, TownName = "南澳鄉", ZipCode = "272" },
                new Town() {   CityCode =4, TownName = "員山鄉", ZipCode = "264" },
                new Town() {   CityCode =4, TownName = "頭城鎮", ZipCode = "261" },
                new Town() {    CityCode =4, TownName = "礁溪鄉", ZipCode = "262" },
                new Town() {    CityCode =4, TownName = "羅東鎮", ZipCode = "265" },
                new Town() {    CityCode =4, TownName = "蘇澳鎮", ZipCode = "270" },
                new Town() {  CityCode =5, TownName = "東區", ZipCode = "300" },
                new Town() {  CityCode =5, TownName = "北區", ZipCode = "300" },
                new Town() {  CityCode =5, TownName = "香山區", ZipCode = "300" },
                new Town() {   CityCode =5,  TownName= "新竹市", ZipCode = "300" },
                new Town() {   CityCode =6, TownName = "五峰鄉", ZipCode = "311" },
                new Town() {   CityCode =6, TownName = "北埔鄉", ZipCode = "314" },
                new Town() {   CityCode =6, TownName = "尖石鄉", ZipCode = "313" },
                new Town() {   CityCode =6, TownName = "竹北市", ZipCode = "302" },
                new Town() {   CityCode =6, TownName = "竹東鎮", ZipCode = "310" },
                new Town() {   CityCode =6, TownName = "芎林鄉", ZipCode = "307" },
                new Town() {   CityCode =6, TownName = "峨眉鄉", ZipCode = "315" },
                new Town() {   CityCode =6, TownName = "湖口鄉", ZipCode = "303" },
                new Town() {   CityCode =6, TownName = "新埔鎮", ZipCode = "305" },
                new Town() {    CityCode =6, TownName = "新豐鄉", ZipCode = "304" },
                new Town() {    CityCode =6, TownName = "橫山鄉", ZipCode = "312" },
                new Town() {    CityCode =6, TownName = "關西鎮", ZipCode = "306" },
                new Town() {    CityCode =6, TownName = "寶山鄉", ZipCode = "308" },
                new Town() {   CityCode =7, TownName = "八德區", ZipCode = "334" },
                new Town() {   CityCode =7, TownName = "大園區", ZipCode = "337" },
                new Town() {   CityCode =7, TownName = "大溪區", ZipCode = "335" },
                new Town() {   CityCode =7, TownName = "中壢區", ZipCode = "320" },
                new Town() {   CityCode =7, TownName = "平鎮區", ZipCode = "324" },
                new Town() {   CityCode =7, TownName = "桃園區", ZipCode = "330" },
                new Town() {   CityCode =7, TownName = "復興區", ZipCode = "336" },
                new Town() {   CityCode =7, TownName = "新屋區", ZipCode = "327" },
                new Town() {   CityCode =7, TownName = "楊梅區", ZipCode = "326" },
                new Town() {    CityCode =7, TownName = "龍潭區", ZipCode = "325" },
                new Town() {    CityCode =7, TownName = "龜山區", ZipCode = "333" },
                new Town() {    CityCode =7, TownName = "蘆竹區", ZipCode = "338" },
                new Town() {    CityCode =7, TownName = "觀音區", ZipCode = "328" },
                new Town() {   CityCode =8, TownName = "三義鄉", ZipCode = "367" },
                new Town() {   CityCode =8, TownName = "三灣鄉", ZipCode = "352" },
                new Town() {   CityCode =8, TownName = "大湖鄉", ZipCode = "364" },
                new Town() {   CityCode =8, TownName = "公館鄉", ZipCode = "363" },
                new Town() {   CityCode =8, TownName = "竹南鎮", ZipCode = "350" },
                new Town() {   CityCode =8, TownName = "西湖鄉", ZipCode = "368" },
                new Town() {   CityCode =8, TownName = "卓蘭鎮", ZipCode = "369" },
                new Town() {   CityCode =8, TownName = "南庄鄉", ZipCode = "353" },
                new Town() {   CityCode =8, TownName = "後龍鎮", ZipCode = "356" },
                new Town() {    CityCode =8, TownName = "苗栗市", ZipCode = "360" },
                new Town() {    CityCode =8, TownName = "苑裡鎮", ZipCode = "358" },
                new Town() {    CityCode =8, TownName = "泰安鄉", ZipCode = "365" },
                new Town() {    CityCode =8, TownName = "通霄鎮", ZipCode = "357" },
                new Town() {    CityCode =8, TownName = "造橋鄉", ZipCode = "361" },
                new Town() {    CityCode =8, TownName = "獅潭鄉", ZipCode = "354" },
                new Town() {    CityCode =8, TownName = "銅鑼鄉", ZipCode = "366" },
                new Town() {    CityCode =8, TownName = "頭份鎮", ZipCode = "351" },
                new Town() {    CityCode =8, TownName = "頭屋鄉", ZipCode = "362" },
                new Town() {   CityCode =9, TownName = "大甲區", ZipCode = "437" },
                new Town() {   CityCode =9, TownName = "大安區", ZipCode = "439" },
                new Town() {   CityCode =9, TownName = "大肚區", ZipCode = "432" },
                new Town() {   CityCode =9, TownName = "大里區", ZipCode = "412" },
                new Town() {   CityCode =9, TownName = "大雅區", ZipCode = "428" },
                new Town() {   CityCode =9, TownName = "中區", ZipCode = "400" },
                new Town() {   CityCode =9, TownName = "太平區", ZipCode = "411" },
                new Town() {   CityCode =9, TownName = "北屯區", ZipCode = "406" },
                new Town() {   CityCode =9, TownName = "北區", ZipCode = "404" },
                new Town() {    CityCode =9, TownName = "外埔區", ZipCode = "438" },
                new Town() {    CityCode =9, TownName = "石岡區", ZipCode = "422" },
                new Town() {    CityCode =9, TownName = "后里區", ZipCode = "421" },
                new Town() {    CityCode =9, TownName = "西屯區", ZipCode = "407" },
                new Town() {    CityCode =9, TownName = "西區", ZipCode = "403" },
                new Town() {    CityCode =9, TownName = "沙鹿區", ZipCode = "433" },
                new Town() {    CityCode =9, TownName = "和平區", ZipCode = "424" },
                new Town() {    CityCode =9, TownName = "東區", ZipCode = "401" },
                new Town() {    CityCode =9, TownName = "東勢區", ZipCode = "423" },
                new Town() {    CityCode =9, TownName = "南屯區", ZipCode = "408" },
                new Town() {    CityCode =9, TownName = "南區", ZipCode = "402" },
                new Town() {    CityCode =9, TownName = "烏日區", ZipCode = "414" },
                new Town() {    CityCode =9, TownName = "神岡區", ZipCode = "429" },
                new Town() {    CityCode =9, TownName = "梧棲區", ZipCode = "435" },
                new Town() {    CityCode =9, TownName = "清水區", ZipCode = "436" },
                new Town() {    CityCode =9, TownName = "新社區", ZipCode = "426" },
                new Town() {    CityCode =9, TownName = "潭子區", ZipCode = "427" },
                new Town() {    CityCode =9, TownName = "龍井區", ZipCode = "434" },
                new Town() {    CityCode =9, TownName = "豐原區", ZipCode = "420" },
                new Town() {    CityCode =9, TownName = "霧峰區", ZipCode = "413" },
                new Town() {   CityCode =11, TownName = "二水鄉", ZipCode = "530" },
                new Town() {   CityCode =11, TownName = "二林鎮", ZipCode = "526" },
                new Town() {   CityCode =11, TownName = "大村鄉", ZipCode = "515" },
                new Town() {   CityCode =11, TownName = "大城鄉", ZipCode = "527" },
                new Town() {   CityCode =11, TownName = "北斗鎮", ZipCode = "521" },
                new Town() {   CityCode =11, TownName = "永靖鄉", ZipCode = "512" },
                new Town() {   CityCode =11, TownName = "田中鎮", ZipCode = "520" },
                new Town() {   CityCode =11, TownName = "田尾鄉", ZipCode = "522" },
                new Town() {   CityCode =11, TownName = "竹塘鄉", ZipCode = "525" },
                new Town() {    CityCode =11, TownName = "伸港鄉", ZipCode = "509" },
                new Town() {    CityCode =11, TownName = "秀水鄉", ZipCode = "504" },
                new Town() {    CityCode =11, TownName = "和美鎮", ZipCode = "508" },
                new Town() {    CityCode =11, TownName = "社頭鄉", ZipCode = "511" },
                new Town() {    CityCode =11, TownName = "芳苑鄉", ZipCode = "528" },
                new Town() {    CityCode =11, TownName = "花壇鄉", ZipCode = "503" },
                new Town() {    CityCode =11, TownName = "芬園鄉", ZipCode = "502" },
                new Town() {    CityCode =11, TownName = "員林市", ZipCode = "510" },
                new Town() {    CityCode =11, TownName = "埔心鄉", ZipCode = "513" },
                new Town() {    CityCode =11, TownName = "埔鹽鄉", ZipCode = "516" },
                new Town() {    CityCode =11, TownName = "埤頭鄉", ZipCode = "523" },
                new Town() {    CityCode =11, TownName = "鹿港鎮", ZipCode = "505" },
                new Town() {    CityCode =11, TownName = "溪州鄉", ZipCode = "524" },
                new Town() {    CityCode =11, TownName = "溪湖鎮", ZipCode = "514" },
                new Town() {    CityCode =11, TownName = "彰化市", ZipCode = "500" },
                new Town() {    CityCode =11, TownName = "福興鄉", ZipCode = "506" },
                new Town() {    CityCode =11, TownName = "線西鄉", ZipCode = "507" },
                new Town() {   CityCode =12, TownName = "中寮鄉", ZipCode = "541" },
                new Town() {   CityCode =12, TownName = "仁愛鄉", ZipCode = "546" },
                new Town() {   CityCode =12, TownName = "水里鄉", ZipCode = "553" },
                new Town() {   CityCode =12, TownName = "名間鄉", ZipCode = "551" },
                new Town() {   CityCode =12, TownName = "竹山鎮", ZipCode = "557" },
                new Town() {   CityCode =12, TownName = "信義鄉", ZipCode = "556" },
                new Town() {   CityCode =12, TownName = "南投市", ZipCode = "540" },
                new Town() {   CityCode =12, TownName = "埔里鎮", ZipCode = "545" },
                new Town() {   CityCode =12, TownName = "草屯鎮", ZipCode = "542" },
                new Town() {    CityCode =12, TownName = "國姓鄉", ZipCode = "544" },
                new Town() {    CityCode =12, TownName = "魚池鄉", ZipCode = "555" },
                new Town() {    CityCode =12, TownName = "鹿谷鄉", ZipCode = "558" },
                new Town() {    CityCode =12, TownName = "集集鎮", ZipCode = "552" },
                new Town() {    CityCode =13, TownName = "東區", ZipCode = "600" },
                new Town() {   CityCode =13, TownName = "西區", ZipCode = "600" },
                new Town() {   CityCode =14, TownName = "大林鎮", ZipCode = "622" },
                new Town() {   CityCode =14, TownName = "大埔鄉", ZipCode = "607" },
                new Town() {   CityCode =14, TownName = "中埔鄉", ZipCode = "606" },
                new Town() {   CityCode =14, TownName = "六腳鄉", ZipCode = "615" },
                new Town() {   CityCode =14, TownName = "太保市", ZipCode = "612" },
                new Town() {   CityCode =14, TownName = "水上鄉", ZipCode = "608" },
                new Town() {   CityCode =14, TownName = "布袋鎮", ZipCode = "625" },
                new Town() {   CityCode =14, TownName = "民雄鄉", ZipCode = "621" },
                new Town() {   CityCode =14, TownName = "朴子市", ZipCode = "613" },
                new Town() {    CityCode =14, TownName = "竹崎鄉", ZipCode = "604" },
                new Town() {    CityCode =14, TownName = "東石鄉", ZipCode = "614" },
                new Town() {    CityCode =14, TownName = "阿里山鄉", ZipCode = "605" },
                new Town() {    CityCode =14, TownName = "梅山鄉", ZipCode = "603" },
                new Town() {    CityCode =14, TownName = "鹿草鄉", ZipCode = "611" },
                new Town() {    CityCode =14, TownName = "番路鄉", ZipCode = "602" },
                new Town() {    CityCode =14, TownName = "新港鄉", ZipCode = "616" },
                new Town() {    CityCode =14, TownName = "溪口鄉", ZipCode = "623" },
                new Town() {    CityCode =14, TownName = "義竹鄉", ZipCode = "624" },
                new Town() {   CityCode =15, TownName = "二崙鄉", ZipCode = "649" },
                new Town() {   CityCode =15, TownName = "口湖鄉", ZipCode = "653" },
                new Town() {   CityCode =15, TownName = "土庫鎮", ZipCode = "633" },
                new Town() {   CityCode =15, TownName = "大埤鄉", ZipCode = "631" },
                new Town() {   CityCode =15, TownName = "元長鄉", ZipCode = "655" },
                new Town() {   CityCode =15, TownName = "斗六市", ZipCode = "640" },
                new Town() {   CityCode =15, TownName = "斗南鎮", ZipCode = "630" },
                new Town() {   CityCode =15, TownName = "水林鄉", ZipCode = "652" },
                new Town() {   CityCode =15, TownName = "北港鎮", ZipCode = "651" },
                new Town() {    CityCode =15, TownName = "古坑鄉", ZipCode = "646" },
                new Town() {    CityCode =15, TownName = "四湖鄉", ZipCode = "654" },
                new Town() {    CityCode =15, TownName = "西螺鎮", ZipCode = "648" },
                new Town() {    CityCode =15, TownName = "東勢鄉", ZipCode = "635" },
                new Town() {    CityCode =15, TownName = "林內鄉", ZipCode = "643" },
                new Town() {    CityCode =15, TownName = "虎尾鎮", ZipCode = "632" },
                new Town() {    CityCode =15, TownName = "崙背鄉", ZipCode = "637" },
                new Town() {    CityCode =15, TownName = "麥寮鄉", ZipCode = "638" },
                new Town() {    CityCode =15, TownName = "莿桐鄉", ZipCode = "647" },
                new Town() {    CityCode =15, TownName = "臺西鄉", ZipCode = "636" },
                new Town() {    CityCode =15, TownName = "褒忠鄉", ZipCode = "634" },
                new Town() {   CityCode =16, TownName = "七股區", ZipCode = "724" },
                new Town() {   CityCode =16, TownName = "下營區", ZipCode = "735" },
                new Town() {   CityCode =16, TownName = "大內區", ZipCode = "742" },
                new Town() {   CityCode =16, TownName = "山上區", ZipCode = "743" },
                new Town() {   CityCode =16, TownName = "中西區", ZipCode = "700" },
                new Town() {   CityCode =16, TownName = "仁德區", ZipCode = "717" },
                new Town() {   CityCode =16, TownName = "六甲區", ZipCode = "734" },
                new Town() {   CityCode =16, TownName = "北門區", ZipCode = "727" },
                new Town() {   CityCode =16, TownName = "北區", ZipCode = "704" },
                new Town() {    CityCode =16, TownName = "左鎮區", ZipCode = "713" },
                new Town() {    CityCode =16, TownName = "永康區", ZipCode = "710" },
                new Town() {    CityCode =16, TownName = "玉井區", ZipCode = "714" },
                new Town() {    CityCode =16, TownName = "白河區", ZipCode = "732" },
                new Town() {    CityCode =16, TownName = "安平區", ZipCode = "708" },
                new Town() {    CityCode =16, TownName = "安定區", ZipCode = "745" },
                new Town() {    CityCode =16, TownName = "安南區", ZipCode = "709" },
                new Town() {    CityCode =16, TownName = "西港區", ZipCode = "723" },
                new Town() {    CityCode =16, TownName = "佳里區", ZipCode = "722" },
                new Town() {    CityCode =16, TownName = "官田區", ZipCode = "720" },
                new Town() {    CityCode =16, TownName = "東山區", ZipCode = "733" },
                new Town() {    CityCode =16, TownName = "東區", ZipCode = "701" },
                new Town() {    CityCode =16, TownName = "南化區", ZipCode = "716" },
                new Town() {    CityCode =16, TownName = "南區", ZipCode = "702" },
                new Town() {    CityCode =16, TownName = "後壁區", ZipCode = "731" },
                new Town() {    CityCode =16, TownName = "柳營區", ZipCode = "736" },
                new Town() {    CityCode =16, TownName = "將軍區", ZipCode = "725" },
                new Town() {    CityCode =16, TownName = "麻豆區", ZipCode = "721" },
                new Town() {    CityCode =16, TownName = "善化區", ZipCode = "741" },
                new Town() {    CityCode =16, TownName = "新化區", ZipCode = "712" },
                new Town() {    CityCode =16, TownName = "新市區", ZipCode = "744" },
                new Town() {    CityCode =16, TownName = "新營區", ZipCode = "730" },
                new Town() {    CityCode =16, TownName = "楠西區", ZipCode = "715" },
                new Town() {    CityCode =16, TownName = "學甲區", ZipCode = "726" },
                new Town() {    CityCode =16, TownName = "龍崎區", ZipCode = "719" },
                new Town() {    CityCode =16, TownName = "歸仁區", ZipCode = "711" },
                new Town() {    CityCode =16, TownName = "關廟區", ZipCode = "718" },
                new Town() {    CityCode =16, TownName = "鹽水區", ZipCode = "737" },
                new Town() {   CityCode =18, TownName = "三民區", ZipCode = "807" },
                new Town() {   CityCode =18, TownName = "大社區", ZipCode = "815" },
                new Town() {   CityCode =18, TownName = "大寮區", ZipCode = "831" },
                new Town() {   CityCode =18, TownName = "大樹區", ZipCode = "840" },
                new Town() {   CityCode =18, TownName = "小港區", ZipCode = "812" },
                new Town() {   CityCode =18, TownName = "仁武區", ZipCode = "814" },
                new Town() {   CityCode =18, TownName = "內門區", ZipCode = "845" },
                new Town() {   CityCode =18, TownName = "六龜區", ZipCode = "844" },
                new Town() {   CityCode =18, TownName = "左營區", ZipCode = "813" },
                new Town() {    CityCode =18, TownName = "永安區", ZipCode = "828" },
                new Town() {    CityCode =18, TownName = "田寮區", ZipCode = "823" },
                new Town() {    CityCode =18, TownName = "甲仙區", ZipCode = "847" },
                new Town() {    CityCode =18, TownName = "杉林區", ZipCode = "846" },
                new Town() {    CityCode =18, TownName = "那瑪夏區", ZipCode = "849" },
                new Town() {    CityCode =18, TownName = "岡山區", ZipCode = "820" },
                new Town() {    CityCode =18, TownName = "林園區", ZipCode = "832" },
                new Town() {    CityCode =18, TownName = "阿蓮區", ZipCode = "822" },
                new Town() {    CityCode =18, TownName = "前金區", ZipCode = "801" },
                new Town() {    CityCode =18, TownName = "前鎮區", ZipCode = "806" },
                new Town() {    CityCode =18, TownName = "美濃區", ZipCode = "843" },
                new Town() {    CityCode =18, TownName = "茄萣區", ZipCode = "852" },
                new Town() {    CityCode =18, TownName = "茂林區", ZipCode = "851" },
                new Town() {    CityCode =18, TownName = "苓雅區", ZipCode = "802" },
                new Town() {    CityCode =18, TownName = "桃源區", ZipCode = "848" },
                new Town() {    CityCode =18, TownName = "梓官區", ZipCode = "826" },
                new Town() {    CityCode =18, TownName = "鳥松區", ZipCode = "833" },
                new Town() {    CityCode =18, TownName = "湖內區", ZipCode = "829" },
                new Town() {    CityCode =18, TownName = "新興區", ZipCode = "800" },
                new Town() {    CityCode =18, TownName = "楠梓區", ZipCode = "811" },
                new Town() {    CityCode =18, TownName = "路竹區", ZipCode = "821" },
                new Town() {    CityCode =18, TownName = "鼓山區", ZipCode = "804" },
                new Town() {    CityCode =18, TownName = "旗山區", ZipCode = "842" },
                new Town() {    CityCode =18, TownName = "旗津區", ZipCode = "805" },
                new Town() {    CityCode =18, TownName = "鳳山區", ZipCode = "830" },
                new Town() {    CityCode =18, TownName = "橋頭區", ZipCode = "825" },
                new Town() {    CityCode =18, TownName = "燕巢區", ZipCode = "824" },
                new Town() {    CityCode =18, TownName = "彌陀區", ZipCode = "827" },
                new Town() {    CityCode =18, TownName = "鹽埕區", ZipCode = "803" },
                new Town() {   CityCode =20, TownName = "七美鄉", ZipCode = "883" },
                new Town() {   CityCode =20, TownName = "白沙鄉", ZipCode = "884" },
                new Town() {   CityCode =20, TownName = "西嶼鄉", ZipCode = "881" },
                new Town() {   CityCode =20, TownName = "馬公市", ZipCode = "880" },
                new Town() {   CityCode =20, TownName = "望安鄉", ZipCode = "882" },
                new Town() {   CityCode =20, TownName = "湖西鄉", ZipCode = "885" },
                new Town() {   CityCode =21, TownName = "九如鄉", ZipCode = "904" },
                new Town() {  CityCode =21, TownName = "三地門鄉", ZipCode = "901" },
                new Town() {  CityCode =21, TownName = "內埔鄉", ZipCode = "912" },
                new Town() {  CityCode =21, TownName = "竹田鄉", ZipCode = "911" },
                new Town() {  CityCode =21, TownName = "牡丹鄉", ZipCode = "945" },
                new Town() {  CityCode =21, TownName = "車城鄉", ZipCode = "944" },
                new Town() {  CityCode =21, TownName = "里港鄉", ZipCode = "905" },
                new Town() {  CityCode =21, TownName = "佳冬鄉", ZipCode = "931" },
                new Town() {  CityCode =21, TownName = "來義鄉", ZipCode = "922" },
                new Town() {  CityCode =21, TownName = "枋山鄉", ZipCode = "941" },
                new Town() {  CityCode =21, TownName = "枋寮鄉", ZipCode = "940" },
                new Town() {  CityCode =21, TownName = "東港鎮", ZipCode = "928" },
                new Town() {  CityCode =21, TownName = "林邊鄉", ZipCode = "927" },
                new Town() {  CityCode =21, TownName = "長治鄉", ZipCode = "908" },
                new Town() {  CityCode =21, TownName = "南州鄉", ZipCode = "926" },
                new Town() {  CityCode =21, TownName = "屏東市", ZipCode = "900" },
                new Town() {  CityCode =21, TownName = "恆春鎮", ZipCode = "946" },
                new Town() {  CityCode =21, TownName = "春日鄉", ZipCode = "942" },
                new Town() {  CityCode =21, TownName = "崁頂鄉", ZipCode = "924" },
                new Town() {  CityCode =21, TownName = "泰武鄉", ZipCode = "921" },
                new Town() {  CityCode =21, TownName = "琉球鄉", ZipCode = "929" },
                new Town() {  CityCode =21, TownName = "高樹鄉", ZipCode = "906" },
                new Town() {  CityCode =21, TownName = "新埤鄉", ZipCode = "925" },
                new Town() {  CityCode =21, TownName = "新園鄉", ZipCode = "932" },
                new Town() {  CityCode =21, TownName = "獅子鄉", ZipCode = "943" },
                new Town() {  CityCode =21, TownName = "萬丹鄉", ZipCode = "913" },
                new Town() {  CityCode =21, TownName = "萬巒鄉", ZipCode = "923" },
                new Town() {  CityCode =21, TownName = "滿州鄉", ZipCode = "947" },
                new Town() {  CityCode =21, TownName = "瑪家鄉", ZipCode = "903" },
                new Town() {  CityCode =21, TownName = "潮州鎮", ZipCode = "920" },
                new Town() {  CityCode =21, TownName = "霧台鄉", ZipCode = "902" },
                new Town() {  CityCode =21, TownName = "麟洛鄉", ZipCode = "909" },
                new Town() {  CityCode =21, TownName = "鹽埔鄉", ZipCode = "907" },
                new Town() {  CityCode =22, TownName = "大武鄉", ZipCode = "965" },
                new Town() {  CityCode =22, TownName = "太麻里鄉", ZipCode = "963" },
                new Town() {  CityCode =22, TownName = "成功鎮", ZipCode = "961" },
                new Town() {  CityCode =22, TownName = "池上鄉", ZipCode = "958" },
                new Town() {  CityCode =22, TownName = "卑南鄉", ZipCode = "954" },
                new Town() {  CityCode =22, TownName = "延平鄉", ZipCode = "953" },
                new Town() {  CityCode =22, TownName = "東河鄉", ZipCode = "959" },
                new Town() {  CityCode =22, TownName = "金峰鄉", ZipCode = "964" },
                new Town() {  CityCode =22, TownName = "長濱鄉", ZipCode = "962" },
                new Town() {  CityCode =22, TownName = "海端鄉", ZipCode = "957" },
                new Town() {  CityCode =22, TownName = "鹿野鄉", ZipCode = "955" },
                new Town() {  CityCode =22, TownName = "達仁鄉", ZipCode = "966" },
                new Town() {  CityCode =22, TownName = "綠島鄉", ZipCode = "951" },
                new Town() {  CityCode =22, TownName = "臺東市", ZipCode = "950" },
                new Town() {  CityCode =22, TownName = "關山鎮", ZipCode = "956" },
                new Town() {  CityCode =22, TownName = "蘭嶼鄉", ZipCode = "952" },
                new Town() {  CityCode =23, TownName = "玉里鎮", ZipCode = "981" },
                new Town() {  CityCode =23, TownName = "光復鄉", ZipCode = "976" },
                new Town() {  CityCode =23, TownName = "吉安鄉", ZipCode = "973" },
                new Town() {  CityCode =23, TownName = "秀林鄉", ZipCode = "972" },
                new Town() {  CityCode =23, TownName = "卓溪鄉", ZipCode = "982" },
                new Town() {  CityCode =23, TownName = "花蓮市", ZipCode = "970" },
                new Town() {  CityCode =23, TownName = "富里鄉", ZipCode = "983" },
                new Town() {  CityCode =23, TownName = "新城鄉", ZipCode = "971" },
                new Town() {  CityCode =23, TownName = "瑞穗鄉", ZipCode = "978" },
                new Town() {  CityCode =23, TownName = "萬榮鄉", ZipCode = "979" },
                new Town() {  CityCode =23, TownName = "壽豐鄉", ZipCode = "974" },
                new Town() {  CityCode =23, TownName = "鳳林鎮", ZipCode = "975" },
                new Town() {  CityCode =23, TownName = "豐濱鄉", ZipCode = "977" },
                new Town() {  CityCode =24, TownName = "金沙鎮", ZipCode = "890" },
                new Town() {  CityCode =24, TownName = "金城鎮", ZipCode = "893" },
                new Town() {  CityCode =24, TownName = "金湖鎮", ZipCode = "891" },
                new Town() {  CityCode =24, TownName = "金寧鄉", ZipCode = "892" },
                new Town() {  CityCode =24, TownName = "烈嶼鄉", ZipCode = "894" },
                new Town() {  CityCode =24, TownName = "烏坵鄉", ZipCode = "896" },
                new Town() {  CityCode =25, TownName = "北竿鄉", ZipCode = "210" },
                new Town() {  CityCode =25, TownName = "東引鄉", ZipCode = "212" },
                new Town() {  CityCode =25, TownName = "南竿鄉", ZipCode = "209" },
                new Town() {  CityCode =25, TownName = "莒光鄉", ZipCode = "211" }

            };
        }
    }


    public class Town
    {
        /// <summary>
        /// City 
        /// </summary>
        public int CityCode { get; set; }

        /// <summary>
        /// Seq
        /// </summary>
        public int TownSequence { get; set; }

        /// <summary>
        /// Zip Code
        /// </summary>
        public string ZipCode { get; set; }

        /// <summary>
        /// Town Name
        /// </summary>
        public string TownName { get; set; }

    }

    public class City
    {
        /// <summary>
        /// 縣市代碼 
        /// </summary>
        public int CityCode { get; set; }

        /// <summary>
        /// 縣市名稱
        /// </summary>
        public string CityName { get; set; }

    }
}