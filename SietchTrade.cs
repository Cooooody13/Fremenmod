public sealed partial class Delivery
{
    const string Water="1914-gamedata.base", Jug="12617-nodes_otto.mod";
    const string Bar="402-Fremen.mod", Armoury="403-Fremen.mod";
    const int FloatCats=25000;
    // Meitou already appends the trader's delta in red to Value and Sell value.
    // Hide only the redundant total in these shops. Leave average price, outside
    // shops, buyback rules and any independent regional fluctuations intact.
    static class LocalPrices
    {
        static readonly System.Runtime.CompilerServices.ConditionalWeakTable<TradeItemView,object> local=new();
        static readonly object marker=new();
        static System.Reflection.PropertyInfo? trade,goods,key;
        public static void Install(ModContext c){
            var ui=Type.GetType("Meitou.Game.Ui.TooltipRuntime, MeitouClient");
            if(ui==null)return;
            var rows=HarmonyLib.AccessTools.Method(ui,"AddAveragePriceRows");
            var publish=HarmonyLib.AccessTools.Method(typeof(TradeSystem),"Publish");
            if(rows==null || publish?.ReturnType!=typeof(TradeView))return;
            var args=rows.GetParameters();
            if(args.Length!=3 || !args[0].ParameterType.IsGenericType)return;
            var tip=args[1].ParameterType;
            trade=tip.GetProperty("Trade");goods=tip.GetProperty("Goods");
            key=args[0].ParameterType.GetGenericArguments()[0].GetProperty("Key");
            if(trade==null || goods==null || key==null)return;
            c.Harmony.Patch(publish,postfix:new HarmonyLib.HarmonyMethod(typeof(LocalPrices),nameof(Identify)));
            c.Harmony.Patch(rows,postfix:new HarmonyLib.HarmonyMethod(typeof(LocalPrices),nameof(Condense)));
        }
        static bool Regional(string id)=>id is Water or Jug or Cargo or "43316-rebirth.mod" or "1965-gamedata.base" or "42310-changes_otto.mod";
        static void Identify(World __0,TradeView? __result){
            if(__result==null || Person(__0,__result.Trader)?.RecordId is not (Barkeep or Outfitter))return;
            static void Mark(TradeItemView? item){
                if(item!=null && Regional(item.Record))local.TryAdd(item,marker);
            }
            foreach(var item in __result.Stock)Mark(item);
            foreach(var item in __result.Goods)Mark(item);
            foreach(var group in __result.GoodsOf.Values)foreach(var item in group)Mark(item);
            Mark(__result.Held);
        }
        static void Condense(System.Collections.IList __0,object __1){
            if(__0.Count==0 || trade!.GetValue(__1) is not TradeItemView item ||
               item.MarketFactor!=1 || item.PriceFactor==1 || !local.TryGetValue(item,out _) ||
               (item.Buyback && goods!.GetValue(__1) is true))return;
            if(key!.GetValue(__0[__0.Count-1]) is "-Price mark-up")__0.RemoveAt(__0.Count-1);
        }
    }
    sealed class SietchTrade(PopulationData pop) : ITickSystem, ITradePriceFilter, IStockFillFilter, IModSaveData, IStateHashed
    {
        readonly long[] next=[-1,-1];
        public void Hash(ref StateHasher h){ h.Add(next[0]); h.Add(next[1]); }
        public void Write(System.IO.Stream s){
            var bw=new System.IO.BinaryWriter(s);
            bw.Write(next[0]); bw.Write(next[1]);
        }
        public void Read(System.IO.Stream s){
            var br=new System.IO.BinaryReader(s);
            next[0]=br.ReadInt64(); next[1]=br.ReadInt64();
        }
        // A restored trader can load as a travelling vendor before the building
        // is assigned. Plan the entire transfer on copies before touching stock.
        static bool BindCounters(World w,Squad sq,Shop old){
            if(old.Building!=null || old.UsesBags || old.VendorAway ||
               sq.HomeBuilding is not {} home || home.OwnerFactionId!=People ||
               home.InstanceId!=(sq.TemplateId==Bar?"1-Fremen-INGAME":"2-Fremen-INGAME") ||
               w.SystemOf<TradeSystem>()?.PublishTrade()?.Trader==sq.Leader ||
               Shop.ForBuilding(home,old.Terms) is not {} shop)return false;
            var boxes=new List<(Inventory real,Inventory plan)>();
            foreach(var key in shop.Containers){
                if(w.Fixtures.Find(key)?.Contents is not {} box)return false;
                boxes.Add((box,box.Copy()));
            }
            if(boxes.Count==0)return false;
            var moves=new List<(Inventory box,ItemInstance item)>();
            foreach(var item in old.Stock.Items.OrderByDescending(x=>x.Width*x.Height)){
                int left=item.Quantity;
                if(left<=0 || (left>1 && item.Contents!=null))return false;
                foreach(var (box,plan) in boxes){
                    int limit=plan.LimitOf(item);
                    while(left>0 && limit>0 && plan.FindCell("main",item.Width,item.Height,out int x,out int y)){
                        var copy=item.Copy();copy.Section="main";copy.X=x;copy.Y=y;
                        copy.Quantity=Math.Min(left,limit);left-=copy.Quantity;
                        plan.Items.Add(copy);
                        moves.Add((box,copy));
                    }
                    if(left==0)break;
                }
                if(left>0)return false;
            }
            shop.Fills=old.Fills;shop.NextRestockTick=old.NextRestockTick;
            foreach(var (box,item) in moves)box.Items.Add(item);
            old.Stock.Items.Clear();
            sq.Shop=shop;
#if TEST
            Console.WriteLine($"BOUND17 {sq.TemplateId} rows={moves.Count} units={moves.Sum(x=>x.item.Quantity)}");
#endif
            return true;
        }
        // Each shop gets its own purse. Transactions change it until the next stock cycle.
        public void Schedule(World w){
            if(w.Tick%5!=0) return;
            foreach(var sq in w.Squads.All){
                if(sq.TemplateId is not (Bar or Armoury) || sq.Shop is not {} shop ||
                   sq.Faction!=pop.Relations.Find(People) || sq.Dead) continue;
                int index=sq.TemplateId==Bar?0:1;
                if(shop.Building==null && w.Tick%100==0 && BindCounters(w,sq,shop))shop=sq.Shop!;
                if(shop.NextRestockTick<=0 || next[index]==shop.NextRestockTick) continue;
                next[index]=shop.NextRestockTick;
                sq.Money=FloatCats;
#if TEST
                Console.WriteLine($"PURSE {sq.TemplateId} t={w.Tick} money={sq.Money} refresh={shop.NextRestockTick} fills={shop.Fills}");
#endif
            }
        }
        public long Price(World w,in TradeDeal deal,long price){
            var sq=w.Squads.Find(deal.ShopSquad);
            if(price<=0 || sq==null || sq.TemplateId is not (Bar or Armoury) ||
               sq.Faction!=pop.Relations.Find(People) || Person(w,deal.Customer) is not {IsPlayer:true} customer) return price;
            bool ally=pop.Relations.IsAlly(customer.Faction,sq.Faction);
            long local=price; // Site culture feeds the transaction and the native tooltip.
            long result=ally?local/2+local%2:local;
#if TEST
            if(deal.Record is Water or Cargo or "105-Fremen.mod" or "1946-gamedata.base" && w.Tick%5==0)
                Console.WriteLine($"QUOTE {w.Tick} {deal.Record} {deal.Units} sell={deal.Sell} ally={ally} {price} -> {result}");
#endif
            return result;
        }
        public void Filter(World w,in StockFill fill,List<ItemInstance> units){
            if(fill.Template is not (Bar or Armoury) || fill.Faction!=pop.Relations.Find(People)) return;
#if TEST
            Console.WriteLine($"RESTOCK {fill.Squad} {fill.Template} {fill.Home} units={units.Count}");
#endif
            if(fill.Template==Bar){
                foreach(var id in new[]{Water,Cargo,"209-gamedata.base"})
                    if(!units.Any(x=>x.Record==id) && pop.Items.Create(id,1,1f) is {} supply) units.Add(supply);
                return;
            }
            // Never mix a quality-specific model with the wrong manufacturer.
            units.RemoveAll(x=>Blades.Contains(x.Record));
            int[] rack=[3,5,5,6,7,8,9,10];
            foreach(int i in rack){
                if(!WeaponGrades.TryResolve(pop.Items.Db,Id(300+i),Id(200+i),out var grade)) continue;
                if(pop.Items.Create(Id(100+i),1,1f) is not {} knife) continue;
                WeaponGrades.Apply(knife,grade);
                units.Add(knife);
            }
        }
    }
}
