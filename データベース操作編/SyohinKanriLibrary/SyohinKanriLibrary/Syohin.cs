using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyohinKanriLibrary
{
    //P.17のコード
    //商品テーブルの１レコード文を扱うためのsyohinクラス
    public class Syohin
    {
        public string SyohinCode { get;set; }
        public string SyohinName { get; set; }
        public int Price { get; set; }
        public int BunruiNo{ get; set; }
        public string BunruiName {  get; set; }
    }
}
