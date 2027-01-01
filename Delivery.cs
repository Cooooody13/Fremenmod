#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Meitou.Data.Fcs;
using Meitou.Simulation.Aggro;
using Meitou.Simulation.Crime;
using Meitou.Simulation.Dialogue;
using Meitou.Simulation.Ai;
using Meitou.Simulation.Locks;
using Meitou.Data.World;
using TaskType=Meitou.Data.Gameplay.Ai.TaskType;
using Meitou.Modding;
using Meitou.Simulation;
using Meitou.Simulation.Factions;
using Meitou.Simulation.Items;
using Meitou.Simulation.Trading;
using Meitou.Simulation.Population;

namespace CactusDen;

public sealed partial class Delivery : IMod, IModDataPhase
{
    const string Sahra = "1-Fremen.mod", People = "1085-gamedata.base";
    const string Cargo = "1230-gamedata.base";
    const int Price = 25, Code = 58173;
    internal static string Id(int n) => n + "-Fremen.mod";

    const string Fighter = "511-gamedata.base", Elite = "1310-gamedata.base", Stilgar = "51676-Dialogue.mod";
    const string Barkeep="400-Fremen.mod", Outfitter="401-Fremen.mod";
    static readonly string[] Blades=Enumerable.Range(100,15).Select(Id).ToArray();
    static readonly string[] SandKit = [ "99-Rust and Thread - Bandits.mod", "90-Rust and Thread - Bandits.mod", "91-Rust and Thread - Bandits.mod" ];

    // Edit only the merged loadout lists. No hard references to optional plugins.
    static void Dress(ModDataContext data)
    {
        if (data.Data.Find(Id(114)) == null) return;
        var goods=SandKit.Append("88-Rust and Thread - Bandits.mod").Where(id=>data.Data.Find(id)!=null).ToArray();
        if(goods.Length!=0){
            var stock=data.Edit(Id(404));
            stock.References["clothing"]=data.Data.Find(Id(404))!.GetReferences("clothing")
                .Select(x=>FcsReference.Removed(x.TargetStringId))
                .Concat(goods.Select(id=>new FcsReference(id,100,0,0))).ToList();
        }
        const string sand="1427-Rust and Thread - Weapons.mod";
        if(data.Data.Find(sand)!=null) data.Edit(Id(403)).References["vendors"]=[new FcsReference(sand,25,0,0)];
        foreach(var (id,i) in new[]{ (Fighter,3), (Elite,10), (Stilgar,14), (Chani,13), (Sahra,7), (Jamis,7), (Barkeep,5), (Outfitter,5) })
        {
            var original = data.Data.Find(id);
            if(original == null) continue;
            var edit = data.Edit(id);
            void Set(string list, params FcsReference[] choices)
            {
                var old = original.GetReferences(list);
                var remove = old.Where(r=>!choices.Any(x=>x.TargetStringId==r.TargetStringId))
                    .Select(r=>FcsReference.Removed(r.TargetStringId));
                if(old.Count!=0 || choices.Length!=0) edit.References[list]=remove.Concat(choices).ToList();
            }
            Set("weapons",new FcsReference(Id(100+i),2,1,100));
            Set("weapon level",new FcsReference(Id(300+i),100,0,0));
            Set("crossbows");
            if (id is Sahra or Jamis or Barkeep or Outfitter or Chani && SandKit.All(x=>data.Data.Find(x)!=null))
                Set("clothing",SandKit.Skip(id==Jamis?1:0).Select(x=>new FcsReference(x,1,100,0)).ToArray());
        }
    }

    // Check a character once when the game adds it to the active population.
    sealed class Arsenal(PopulationData pop) : ITickSystem
    {
        long spawns=-1, lastTick=-1;
        public void Schedule(World world)
        {
            var ct=world.Characters;
            if(spawns!=ct.Spawns)
            {
                spawns=ct.Spawns;
                for(int slot=0;slot<ct.HighWater;slot++)
                {
                    if(ct.Cold(slot) is not {IsPlayer:false,Inventory:{} inv} ch ||
                        ch.RecordId is not (Fighter or Elite or Stilgar or Chani or Sahra or Jamis or Barkeep or Outfitter) ||
                        ch.Faction!=pop.Relations.Find(People)) continue;
                    if(lastTick>=0 && ch.SpawnedTick<world.Tick-1) continue;
                    if(ch.RecordId==Stilgar && ch.Name is "Oni" or "Oni of the Fremen" or "Oni des Fremen" or "Sand Ninja Oni")
                        ch.Name="Stilgar";
                    if(!ct.Previous[slot].Alive || ch.IsImprisoned || ch.Kidnapped || ch.KidnapVictim) continue;
                    Equip(ch,inv,ct.IdOf(slot));
                }
            }
            lastTick=world.Tick;
        }

        // Upgrade only identifiable, equipped legacy kits. No loose items or replacement for a looted knife.
        const string Rust = "-Rust and Thread - Weapons.mod";
        void ChangeClothes(Inventory inv)
        {
            string[] oldIds=["45556-changes_otto.mod","2151-gamedata.base","2159-gamedata.base"];
            string[] slots=["head","armour","legs"];
            var replacements=new List<(int,ItemInstance)>();
            for(int n=0;n<3;n++)
            {
                int index=inv.Items.FindIndex(x=>x.Record==oldIds[n] && x.Section==slots[n] && !x.LockedOn);
                if(index<0) return;
                var old=inv.Items[index];
                var next=pop.Items.Create(SandKit[n],1,old.Quality);
                if(next==null) return;
                next.Section=old.Section; next.X=old.X; next.Y=old.Y;
                next.Uniform=old.Uniform; next.Mark=old.Mark; next.Level=old.Level;
                replacements.Add((index,next));
            }
            foreach(var (index,next) in replacements) inv.Items[index]=next;
            var shirt=inv.Items.FirstOrDefault(x=>x.Section=="shirt" && x.Record=="18917-gamedata.base" && !x.LockedOn);
            if(shirt!=null) inv.Items.Remove(shirt);
        }

        void Equip(CharacterCold ch,Inventory inv,CharacterId who)
        {
            uint seed = unchecked((uint)who.Slot * 2654435761u + (uint)who.Generation * 2246822519u);
            int i = ch.RecordId switch {
                Fighter => (int)(seed>>29),
                Elite => 8+(int)((seed>>12)%6),
                Stilgar => 14,
                Chani => 13,
                _ => 7
            };
            bool trader=ch.RecordId is Barkeep or Outfitter;
            if(trader) i=5;
            string original=Id(ch.RecordId switch { Fighter=>103, Elite=>110, Stilgar=>114, Chani=>113, Sahra or Jamis=>107, _=>105 });
            string legacy=ch.RecordId switch {
                Fighter=>"429"+Rust, Elite=>"430"+Rust, Stilgar=>"1017"+Rust, Sahra=>"924-gamedata.base", _=>""
            };
            var hands=inv.Items.Where(x=>x.Section is "back" or "hip").ToArray();
            if(hands.Length==0 || hands.Length>2 || hands.Any(x=>x.LockedOn || x.IsLocked || x.TagOf("FremenCactusDen")=="pair")) return;
            bool upgrade=hands.Any(x=>x.Record==legacy);
            if(upgrade){
                if(hands.Any(x=>x.Record!=legacy && !(ch.RecordId==Fighter && x.Record=="1132"+Rust))) return;
            }else{
                int prev=Array.FindIndex(Blades,id=>id==hands[0].Record);
                if(prev<0 || hands.Any(x=>x.Record!=hands[0].Record)) return;
                // Keep the quality of an existing 1.2 blade when adding its partner.
                if(ch.RecordId!=Stilgar && (hands[0].Record!=original || hands[0].Saved!=null)) i=prev;
            }
            if(!WeaponGrades.TryResolve(pop.Items.Db,Id(300+i),Id(200+i),out var grade)) return;
            var pair=new ItemInstance[2];
            for(int j=0;j<2;j++){
                var item=pop.Items.Create(Id(100+i),1,1f);
                if(item==null) return;
                WeaponGrades.Apply(item,grade);
                item.Section="back"; item.X=0; item.Y=j;
                item.Mark=hands[0].Mark; item.Uniform=hands[0].Uniform;
                item.SetTag("FremenCactusDen","pair");
                pair[j]=item;
            }
            int start=inv.Items.IndexOf(hands[0]);
            foreach(var old in hands) inv.Items.Remove(old);
            inv.Items.InsertRange(start,pair);
            if (upgrade && ch.RecordId==Sahra) ChangeClothes(inv);
            Meitou.Simulation.Bodies.CharacterRefresh.Refresh(pop,ch,Meitou.Simulation.Bodies.CharacterRefreshKind.Equipment);
#if TEST
            Console.WriteLine($"FITTED {ch.RecordId} old={upgrade} "+string.Join(",",inv.Items.Select(x=>x.Record+"/"+x.Section+"/"+x.Level)));
#endif
        }
    }

    // An already visited town has a saved roster. Never reset that roster or its world states.
    sealed class MarketStalls(PopulationData pop) : ITickSystem, IModSaveData, IStateHashed
    {
        readonly int site=pop.Sites.FirstOrDefault(x=>x.Record.Id=="96159-Dialogue.mod")?.Index??-1;
        int settled;
        public void Hash(ref StateHasher h)=>h.Add(settled);
        public void Write(System.IO.Stream s)=>s.WriteByte((byte)settled);
        public void Read(System.IO.Stream s)=>settled=Math.Max(0,s.ReadByte())&3;
        public void Schedule(World w)
        {
            if(site<0 || w.Tick%20!=0) return;
            var ps=w.SystemOf<PopulationSystem>();
            if(ps==null || ps.StatusOf(site)!=SiteStatus.Loaded) return;
            var town=pop.Sites[site];
            int faction=pop.Relations.Find(People);
            if(town.Replacement!=null || !string.IsNullOrEmpty(town.UnknownReplacement) || faction<0 || pop.FactionOfSite(site)!=faction) return;
            for(int j=0;j<2;j++){
                var template=Id(402+j);
                var house=town.Buildings.FirstOrDefault(b=>b.InstanceId==(j+1)+"-Fremen-INGAME");
                if(house==null || house.OwnerFactionId!=People || pop.KeepsResidentsOut(w,site,house.Key)) continue;
                int flag=1<<j;
                var sq=w.Squads.All.FirstOrDefault(x=>x.TemplateId==template);
                var post=house.Of(Meitou.Data.World.HomeSpotKind.Shopkeeper).FirstOrDefault();
                if(sq!=null){
                    settled|=flag;
                    if(sq.Faction!=faction || sq.Dead || sq.Town!=site ||
                       Person(w,sq.Leader) is not {IsPlayer:false,IsImprisoned:false} keeper ||
                       keeper.RecordId!=(j==0?Barkeep:Outfitter)) continue;
                    if(sq.Ai is {} mind && mind.OwnHome==null){
                        mind.OwnHome=house;mind.Home=house;
                        if(j==0){
                            w.Fixtures.SetPublic(house.Key,true);
                            w.Fixtures.SetDoorsLocked(house.Key,false);
                            foreach(var door in w.Fixtures.OfBuilding(house.Key).Where(x=>x.Kind==FixtureKind.Door))
                                FixtureRegistry.OpenDoor(door);
                        }
                    }
                    if(sq.HomeBuilding!=null)continue;
                    sq.HomeBuilding=house;
                    sq.HomeCentre=new(house.Position.X,house.Position.Z);
                    sq.HomeFilled=true;
                    if(post.Position!=default && !keeper.InCombat && !keeper.Kidnapped)
                        w.Characters.Place(sq.Leader.Slot,post.Position,post.Yaw,Meitou.Simulation.Movement.CharacterTask.Idle);
                    continue;
                }
                if((settled&flag)!=0 || w.Platoons.All.Any(p=>p.TemplateId==template) ||
                   !w.Squads.All.Any(x=>x.TemplateId=="96160-Dialogue.mod" && x.Town==site && x.Restored) ||
                   w.Squads.All.Any(x=>x.HomeBuilding?.Key==house.Key)) continue;
                var at=post.Position==default?house.Position:post.Position;
                int spawned=ps.SpawnPlatoon(w,faction,template,site,new(at.X,at.Z),0,3,25000);
                if(spawned>=0) settled|=flag;
            }
        }
    }

    // Only Meitou adds these replies. The vanilla package remains usable on its own.
    public void EditData(ModDataContext data)
    {
        Dress(data);
        var escortCheck=data.Add(Id(468),FcsRecordType.DialogAction,"DIALOG_ACTION");
        escortCheck.Ints["condition name"]=Code+2; escortCheck.Ints["who"]=1;
        escortCheck.Ints["compare by"]=0; escortCheck.Ints["tag"]=-1;
        data.Edit(Id(461)).References["conditions"]=[new FcsReference(Id(468),1,0,0)];
        data.Edit(Id(463)).References["conditions"]=[new FcsReference(Id(468),1,0,0)];
        data.Edit(HQ).References["AI packages"]=[FcsReference.Removed("51815-rebirth.mod"),new FcsReference(Id(433),0,100,0)];
        var hours=data.Add(Id(452),FcsRecordType.DialogAction,"DIALOG_ACTION");
        hours.Ints["condition name"]=Code+1; hours.Ints["who"]=0;
        hours.Ints["compare by"]=0; hours.Ints["tag"]=-1;
        data.Edit(Id(413)).References["conditions"]=[new FcsReference(Id(452),1,0,0)];
        data.Edit(Id(426)).References["conditions"]=[new FcsReference(Id(452),1,0,0)];
        FcsRecord Line(int n, int speaker, string text, params int[] next)
        {
            var row = data.Add(Id(n), FcsRecordType.DialogueLine, "DIALOGUE_LINE");
            row.Floats["chance temporary"] = row.Floats["chance permanent"] = 100;
            row.Ints["speaker"] = speaker;
            row.Strings["text0"] = text;
            if (next.Length > 0) row.References["lines"] = next.Select(x => Link(x)).ToList();
            return row;
        }
        static FcsReference Link(int n, int amount = 0) => new(Id(n), amount, 0, 0);
        var check = data.Add(Id(60), FcsRecordType.DialogAction, "DIALOG_ACTION");
        check.Ints["condition name"] = Code;
        check.Ints["who"] = 1;
        check.Ints["compare by"] = 0;
        check.Ints["tag"] = -1;
        data.Add(Id(61), FcsRecordType.DialogAction, "DIALOG_ACTION").Ints["action name"] = Code;
        Line(50,1,"I want to join the Fremen without spilling blood.",51);
        Line(51,0,"The lower well has gone brackish. A smuggler in Stoat will bring us a tank of water for twenty-five bundles of hashish. Bring them here. I'll see to the rest.",52,53,18);
        Line(52,1,"I've got all 25. How do I take the oath?",54)
            .References["conditions"] = [Link(60,1)];
        Line(53,1,"Where do I take the hashish?",55);
        Line(55,0,"Bring it to me here at Sietch Tabr. Carry it yourself. I won't take a thing until you've sworn the oath.");
        Line(54,0,"When the tank comes, the smallest child here has as much claim to it as you do. And when the samurai come, we answer for one another. Do you swear it?",56,22);
        Line(56,1,"I swear it. [Give 25 Hashish. Join the Fremen. United Cities relations fall to -100.]",57)
            .References["conditions"] = [Link(60,1)];
        var final = Line(57,0,"Set the bundles on the mat. I'll count them.");
        final.References["effects"] = [Link(61,1)];
        final.References["locks"] = [Link(3)];
        data.Edit(Id(10)).References["lines"] = [Link(50)];
        data.Edit(Id(13)).References["lines"] = [Link(50)];
    }

    public void Initialize(ModContext c)
    {
        var pop = c.Population;
        LocalPrices.Install(c);
        if(c.Data.Find(Chani)!=null){
            var dispersed=c.AddWorldState(Id(363));
            bool kuo=c.Data.Find("260252149-KUO Standalone.mod")!=null || c.HasDependency("KuoStandalone");
            c.AddSystem("succession",b=>new Succession(pop,dispersed,kuo),SystemAnchor.End);
        }
        c.AddDialogueCondition(Code+2,check=>CanEscort(check.World,pop,check.Speaker,check.Subject));
        c.AddSystem("oath",b=>new Desert(pop),SystemAnchor.End);
        c.AddSystem("village",b=>new Village(pop),SystemAnchor.End);
        c.AddDialogueCondition(Code+1, check=>check.World.Hour is >=6 and <23);
        c.AddSystem("trade",b=>new SietchTrade(pop),SystemAnchor.End);
        c.AddSystem("market",b=>new MarketStalls(pop),SystemAnchor.End);
        c.AddSystem("crysknives", b=>new Arsenal(pop), SystemAnchor.End);
        c.AddDialogueCondition(Code, check => CanPay(check.World, check.Subject));
        c.AddDialogueEffect(Code, act => Deliver(pop, act));
#if TEST
        RegisterTests(c);
#endif
    }

    static CharacterCold? Person(World world, CharacterId id) =>
        world.Characters.IsAlive(id) ? world.Characters.Cold(id.Slot) : null;

    // Only the person speaking, including their equipped bag. Never take from a
    // companion, a carried prisoner, another container or a bag in storage.
    static IEnumerable<(Inventory Owner, ItemInstance Stack)> Packs(Inventory inv)
    {
        foreach (var item in inv.Items)
            if (item.Record == Cargo && item.Quantity > 0) yield return (inv, item);
        if (inv.Backpack?.Contents is { } bag && !ReferenceEquals(inv,bag))
            foreach (var item in bag.Items)
                if (item.Record == Cargo && item.Quantity > 0) yield return (bag, item);
    }
    static bool CanPay(World world, CharacterId id) =>
        Person(world,id) is { IsPlayer:true, Inventory: { } inv } &&
        Packs(inv).Sum(p => (long)p.Stack.Quantity) >= Price;

    static bool Spend(Inventory inv)
    {
        var entries = Packs(inv).ToArray();
        long before = entries.Sum(p => (long)p.Stack.Quantity);
        if (before < Price) return false;
        int left = Price;
        foreach (var (owner, stack) in entries)
        {
            int amount = Math.Min(left,stack.Quantity);
            for (int i=0; i<amount; ++i) owner.RemoveOne(stack);
            left -= amount;
            if (left==0) break;
        }
        return left==0 && Packs(inv).Sum(p => (long)p.Stack.Quantity)==before-Price;
    }

    static void Deliver(PopulationData pop, DialogueAct act)
    {
        var w = act.World;
        var broker = Person(w,act.Speaker);
        var buyer = Person(w,act.Target);
        if (broker?.RecordId != Sahra || buyer is not { IsPlayer:true, Inventory: { } inv }) return;
        int fremen = pop.Relations.Find(People);
        if (fremen < 0 || broker.Faction != fremen || pop.Relations.IsAlly(buyer.Faction,fremen)) return;
        if (!Spend(inv))
        {
            w.Post("Delivery cancelled. Carry all 25 units of hashish on the same person.");
            return;
        }
        PlayerRelations.Add(w,pop.Relations,buyer.Faction,fremen,100f,
            new RelationCause(RelationCauseType.Dialogue,act.Speaker),"Fremen");
        w.Post("Sahra — Twenty-five. Give me the names of your people. I'll enter them beside my own.");
    }
}
