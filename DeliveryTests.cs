
// Compiled into a separate test folder only. For meitou-tools mod-check on a copy.
public sealed partial class Delivery
{
    static void VillageReport(World w,PopulationData pop,int t){
        int site=pop.TownAt(new(15396,1227,-58459));
        Console.WriteLine($"VILLAGE {t} hour={w.Hour} h={w.GameHours} JAM={w.Uniques.Find(Jamis)?.State} RECORD={pop.Items.Db.Find(Note)?.Name}");
        foreach(var b in pop.Sites[site].Buildings){
            var fixtures=w.Fixtures.OfBuilding(b.Key).ToArray();
            if(t==425 && b.InstanceId=="2-Dialogue-INGAME")Console.WriteLine("TOWER "+string.Join(",",fixtures.Select(x=>$"{x.Kind}:{x.Owner}:{pop.Items.Db.Find(x.RecordId)?.Name}/{x.Contents?.Items.Count}").Take(32)));
            Console.WriteLine($"PLACE {b.Key} owner={b.OwnerFactionId} out={pop.KeepsResidentsOut(w,site,b.Key)} layout={b.LayoutName(false)} inside={b.HasInterior} name={b.Name} seats={b.SeatCount} chairs={b.Of(HomeSpotKind.Chair).Count()} beds={b.Beds} sleep={fixtures.Count(x=>x.Kind==FixtureKind.Bed) } door="+string.Join(",",fixtures.Where(x=>x.Kind==FixtureKind.Door).Select(x=>$"{x.OpenAmount}/{x.Lock?.EffectivelyLocked}")));
        }
        foreach(var sq in w.Squads.All.Where(x=>x.TemplateId is HQ or Guest or Carriers or Bar or Armoury)){
            if(sq.Ai!=null)
                Console.WriteLine($"SITS {t} {sq.TemplateId} "+string.Join(",",sq.Ai.SitClaims.Values.GroupBy(x=>x.Building.InstanceId).Select(g=>$"{g.Key}={g.Count()}"))+" furniture="+string.Join(",",sq.Members.Select(i=>Person(w,i)?.Ai?.SitClip).Where(x=>x!=null)));
            Console.WriteLine($"GROUP {sq.TemplateId} town={sq.Town} dead={sq.Dead} fac={sq.Faction} filled={sq.HomeFilled} members={sq.Members.Count} home={sq.Ai?.OwnHome?.Key} ai={sq.Ai!=null} bbhome={sq.Ai?.Home?.Key} actual={sq.HomeBuilding?.Key} sit={sq.Ai?.SitClaims.Count} rest={sq.Ai?.BedClaims.Count}");
            foreach(var who in sq.Members.Append(sq.Leader).Distinct()){
                var ch=Person(w,who);
                if(ch==null || ch.RecordId==Fighter || ch.RecordId==Elite)continue;
                if(ch.RecordId==Jamis){
                    var gear=ch.Inventory!.Items;
                    Console.WriteLine($"JAMIS16 race={ch.Race?.Name} headgear={gear.Count(x=>x.Section=="head")} knives={gear.Count(x=>x.Section=="back")} attack={ch.Stats?.Stored(Meitou.Data.Gameplay.Bodies.StatsEnumerated.MeleeAttack)} defence={ch.Stats?.Stored(Meitou.Data.Gameplay.Bodies.StatsEnumerated.MeleeDefence)} stealth={ch.Stats?.Stored(Meitou.Data.Gameplay.Bodies.StatsEnumerated.Stealth)} strength={ch.Stats?.Strength} toughness={ch.Stats?.Toughness} hide={ch.Appearance?.HidesHead} beard={ch.Appearance?.Beard?.Name} hair={ch.Appearance?.Hair?.Name}");
                }
                Console.WriteLine($"LIFE {ch.Name} {who} pos={w.Characters.Previous[who.Slot].Position} goal={ch.Ai?.Goal?.Task.Type} step={ch.Ai?.Step} seat={ch.Ai?.SitClip} bed={ch.Ai?.BedAt} held={ch.InSomething} at={ch.InWhat} sitgoal={sq.Ai?.SitClaims.GetValueOrDefault(who.Slot).Building?.Key} player={ch.IsPlayer} combat={ch.InCombat}");
            }
        }
    }
    static (int,int,int?)? SampleBase<T>(T tip)=>(25,25,25);
    static void CheckRows(TradeItemView item,bool outside=false){
        const System.Reflection.BindingFlags flags=(System.Reflection.BindingFlags)60;
        var type=Type.GetType("Meitou.Game.Ui.TooltipRuntime, MeitouClient")!;
        var player=Type.GetType("Meitou.Game.PlayerInterface, MeitouClient")!;
        var person=System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(player);
        var ui=type.GetConstructors(flags).First().Invoke([person]);
        var price=type.GetMethod("AddPriceRows",flags)!;
        var avg=type.GetMethod("AddAveragePriceRows",flags)!;
        var tipType=price.GetParameters()[1].ParameterType;
        var prop=player.GetProperty("PricesOf",flags)!;
        prop.SetValue(person,typeof(Delivery).GetMethod(nameof(SampleBase),flags)!.MakeGenericMethod(tipType).CreateDelegate(prop.PropertyType));
        var tip=tipType.GetConstructors(flags).First(x=>x.GetParameters().Length==13).Invoke([item.Record,"",item.Name,1,1f,1f,"",0,0f,0f,0,item,""]);
        var rows=(System.Collections.IList)Activator.CreateInstance(price.GetParameters()[0].ParameterType)!;
        price.Invoke(ui,[rows,tip]);avg.Invoke(ui,[rows,tip,FcsRecordType.Item]);
        string Field(object row,string key)=>row.GetType().GetProperty(key,flags)!.GetValue(row)?.ToString()??"";
        string label=string.Join(" | ",rows.Cast<object>().Select(r=>Field(r,"Key")+" "+Field(r,"Value")+Field(r,"Suffix")+" "+Field(r,"SuffixTone")));
        Console.WriteLine($"UI17 {item.Record} outside={outside} {label}");
        if(item.Record is Water or Jug && (!label.Contains("(+500%)") || !label.Contains("Bad") || label.Contains("-Price mark-up")!=outside))
            throw new Exception("Incorrect water rows");
    }
    static void RegisterTests(ModContext c)
    {
        if(c.Data.Find(Id(57))==null)
        {
            var info = new Meitou.Content.ModInfo("Fremen",System.IO.Path.Combine(c.Folder,"Fremen.mod"),Meitou.Content.ModSource.Local);
            Console.WriteLine("CHECK info="+info.CodeManifestPath);
            var host=ModHost.Prepare([info],null,null);
            host.EditData(c.Data,new HashSet<string>{"Fremen","Fremen.mod","FremenCactusDen"});
            Console.WriteLine("CHECK notices="+string.Join(",",host.Notices));
        }
        foreach (var id in new[]{Sahra,Fighter,Elite,Stilgar}){
            var record=c.Data.Find(id)!;
            foreach(var list in new[]{"weapons","weapon level","crossbows","clothing"})
                Console.WriteLine($"KIT {id} {list} "+string.Join(",",record.GetReferences(list).Select(x=>x.TargetStringId)));
        }
        for(int i=0;i<15;i++){
            var it=c.Population.Items.Create(Id(100+i),1,1f)!;
            if (!WeaponGrades.TryResolve(c.Data,Id(300+i),Id(200+i),out var grade)) throw new Exception($"Missing grade {i}");
            WeaponGrades.Apply(it,grade);
            int[] levels=[5,10,15,20,25,30,35,40,50,55,60,70,75,80,100];
            if (it.Level!=levels[i] || it.MaterialId!=Id(200+i) || it.CompanyId!=Id(300+i) || WeaponGrades.IsMeitou(it)!=(i==14)) throw new Exception($"Grade mismatch {i}");
            var dbGame=c.Data;
            int[] materials=[913,914,918,925,926,1058,1061,1060,1059,1067,930,1068,1071,1069,0];
            string vanillaMat=i==14?"52293-rebirth.mod":materials[i]+"-gamedata.base";
            string maker=i==14?"52288-rebirth.mod":(i<2?912:i<5?917:i<8?1057:i<11?927:1070)+"-gamedata.base";
            var pc=Meitou.Data.Gameplay.Economy.PriceConstants.FromDatabase(dbGame);
            var kat=Market.GearPrices(dbGame,pc,"476-gamedata.base",it.Level,maker);
            var cry=Market.GearPrices(dbGame,pc,it.Record,it.Level,it.CompanyId);
            Meitou.Simulation.Combat.WeaponStats Stats(string id,string mk,string mt)=>Meitou.Simulation.Combat.WeaponStats.Compute(it.Level/100f,
                Meitou.Data.Gameplay.Combat.WeaponData.From(dbGame.Find(id)!),
                Meitou.Data.Gameplay.Combat.WeaponManufacturer.From(dbGame.Find(mk)!),
                Meitou.Data.Gameplay.Combat.WeaponMaterial.From(dbGame.Find(mt)!),
                Meitou.Data.Gameplay.Combat.CombatConstants.FromDatabase(dbGame));
            var wak=Stats("1020-gamedata.base",maker,vanillaMat);
            var blade=Stats(it.Record,it.CompanyId,it.MaterialId);
            if(kat==null || cry==null || Math.Abs(cry.Value.Value-kat.Value.Value*1.1)>2 || Math.Abs(cry.Value.Sell-kat.Value.Sell*1.1)>2 ||
               blade.CutMultiplier<=wak.CutMultiplier || blade.CutMultiplier>wak.CutMultiplier*1.14f)
                throw new Exception($"Invalid comparison at grade {i}");
            Console.WriteLine(FormattableString.Invariant($"COMPARE {i} {it.Level} {kat?.Value} {kat?.Sell} {cry?.Value} {cry?.Sell} cut={wak.CutMultiplier:F4}/{blade.CutMultiplier:F4} min={wak.MinCut:F3}/{blade.MinCut:F3} attack={blade.AttackMod} defence={blade.DefenceMod} interior={blade.IndoorsMod}"));
            Console.WriteLine($"GRADE {it.Record} level={it.Level} {it.MaterialId} {it.CompanyId} meitou={WeaponGrades.IsMeitou(it)}");
        }
        Console.WriteLine("STOCK "+string.Join(",",c.Data.Find(Id(404))!.GetReferences("clothing").Select(x=>x.TargetStringId)));
        var look=Meitou.Data.Characters.CharacterAppearance.Build(c.Data,@"C:\Program Files (x86)\Steam\steamapps\common\Kenshi",Jamis,null);
        Console.WriteLine($"FACE {look.Race.Name} female={look.Female} body={look.BodyFile} preset={look.Body?.RaceId} head={look.Head?.Name} hair={look.Hair?.Name} beard={look.Beard?.Name} tone={look.Body?.SkinTone} clothes="+string.Join(",",c.Data.Find(Jamis)!.GetReferences("clothing").Select(x=>x.TargetStringId)));
        var db = new Meitou.Data.Gameplay.Dialogue.DialogueDatabase(c.Data);
        var main = db.Node(Id(10));
        Console.WriteLine("CHECK main="+string.Join(",",main!.Children.Select(x=>x.StringId)));
        Console.WriteLine("CHECK effect="+db.Node(Id(57))?.Effects.FirstOrDefault().Action);
        if (db.Node(Id(57))?.Effects.FirstOrDefault().Action!=Code ||
            main.Children.Count!=9 || main.Children.All(x=>x.StringId!=Id(50)))
            throw new Exception("Dialogue graph incomplete");
        foreach (var n in new[]{0,1,9,10,11,24,25,26,50})
        {
            var inv = new Inventory();
            var pack = c.Population.Items.Create("46042-rebirth.mod",1,1f)!; var bag = pack.Contents!;
            if(!InventoryCommands.TryWearBag(inv,pack,null)) throw new Exception("equip"); Console.WriteLine("CHECK section="+pack.Section);
            inv.Items.Add(new ItemInstance { Record="other", Quantity=14 });
            if(n>0) inv.Items.Add(new ItemInstance { Record=Cargo, Quantity=1 });
            if(n>1) bag.Items.Add(new ItemInstance { Record=Cargo, Quantity=n-1 });
            bool paid=Spend(inv);
            int after=Packs(inv).Sum(x=>x.Stack.Quantity);
            Console.WriteLine($"CHECK {n} paid={paid} after={after}");
            if (paid != (n>=Price) || after != (paid?n-Price:n) || inv.Items[1].Quantity!=14)
                throw new Exception("Test count");
        }
        c.AddSystem("test", b=>new DialogueTest(c.Population,Environment.GetEnvironmentVariable("FREMEN_TEST")??"paid"), SystemAnchor.End);
    }

    sealed class DialogueTest(PopulationData pop,string mode) : ITickSystem
    {
        int tick,step;
        CharacterId player,broker,bot;
        bool requested;
        double due;
        int patrol = -1;
        bool seen;
        long before,quote;
        public void Schedule(World w)
        {
            tick++;
            if(mode.StartsWith("s18")){
                var ps=w.SystemOf<PopulationSystem>()!;
                var s=pop.Sites.First(x=>x.Record.Id==Sietch);
                var stoat=pop.Sites.First(x=>x.Record.Id=="2601-gamedata.base");
                var table=w.Characters;
                if(mode.Contains("guard19") && tick==3){
                    int old=Enumerable.Range(0,table.HighWater).First(i=>table.Cold(i)?.IsPlayer==true);
                    player=mode.Contains("native")?table.IdOf(old):ps.SpawnIntoPlayerSquad(w,table.Cold(old)!.SquadId,"95710-__Mourn.mod",new(15396,-58459));
                }
                if(tick==5){
                    if(mode.Contains("guard19")){
                        for(int i=0;i<table.HighWater;i++)if(table.Cold(i)?.IsPlayer==true && i!=player.Slot)
                            table.Place(i,new(-12400,2831,-68400),0,Meitou.Simulation.Movement.CharacterTask.Idle);
                        pop.Relations.Set(pop.PlayerFaction,pop.Relations.Find(People),mode.Contains("ally")?100:0);
                    }else player=table.IdOf(Enumerable.Range(0,table.HighWater).First(i=>table.Cold(i)?.IsPlayer==true));
                    var pos=table.Previous[player.Slot].Position;
                    Console.WriteLine($"START18 {mode} {pos} town={s.Replacement?.Id??s.Town.Id} current={ps.StatusOf(s.Index)} chani={w.Uniques.Find(Chani)?.State} inaba={w.Uniques.StateOf("51712-Dialogue.mod")} emperor={w.Uniques.StateOf("59583-Dialogue.mod")}");
                    if(mode.Contains("lock"))ps.HoldTown(s.Index,true);
                    if(mode.Contains("jail"))w.Uniques.Load(Stilgar,UniqueState.Imprisoned,false,default);
                    else if(!mode.Contains("base") && !mode.Contains("actual"))w.Uniques.Died(Stilgar,false,-1);
                    if(mode.Contains("fall") && !mode.Contains("actual"))w.Uniques.Died(Chani,false,-1);
                    if(mode.Contains("inaba"))w.Uniques.Died("51712-Dialogue.mod",false,-1);
                }
                bool actual=mode.Contains("actual");
                if(actual && (tick==420 || (tick==540 && mode.Contains("fall")))){
                    var target=(tick==420)!=mode.Contains("reverse")?Stilgar:Chani;
                    var slot=Enumerable.Range(0,table.HighWater).First(i=>table.Cold(i)?.RecordId==target);
                    var who=table.IdOf(slot);
                    table.Cold(slot)!.Medical!.Kill(null);
                    Meitou.Simulation.Bodies.Deaths.Report(w,who,default,Meitou.Simulation.Bodies.DeathSite.Other);
                    Console.WriteLine($"DIED18 {target} {w.Uniques.StateOf(target)}");
                }
                if(mode.Contains("fall") && tick==(actual?560:9)){
                    var far=new System.Numerics.Vector3(-12400,2831,-68400);
                    foreach(var prop in new[]{"TownUnloadGraceSeconds","UnloadGraceSeconds"})
                        typeof(PopulationSettings).GetProperty(prop)!.SetValue(ps.Settings,0f);
                    for(int i=0;i<table.HighWater;i++)if(table.Cold(i)?.IsPlayer==true)
                        table.Place(i,far,0,Meitou.Simulation.Movement.CharacterTask.Idle);
                    typeof(PopulationSystem).GetField("_focus",(System.Reflection.BindingFlags)36)!.SetValue(ps,far);
                }
                if(tick==(actual?650:130) && mode.Contains("lock"))ps.HoldTown(s.Index,false);
                if((tick==(mode.Contains("fall")?(actual?1250:250):12) || actual && tick==12) && !mode.Contains("away")){
                    typeof(PopulationSystem).GetField("_focus",(System.Reflection.BindingFlags)36)!.SetValue(ps,new System.Numerics.Vector3(15396,1227,-58459));
                    table.Place(player.Slot,new(15396,1227,-58459),0,Meitou.Simulation.Movement.CharacterTask.Idle);
                }
                if(mode.Contains("visitor") && tick==410){
                    var host=w.Squads.All.First(x=>x.TemplateId==Canteen && !x.Dead).Leader;
                    var visitor=ps.SpawnIntoPlayerSquad(w,table.Cold(player.Slot)!.SquadId,"95710-__Mourn.mod",new(15396,-58459));
                    pop.Relations.Set(pop.PlayerFaction,pop.Relations.Find(Empire),0);
                    table.Place(visitor.Slot,table.Previous[host.Slot].Position+new System.Numerics.Vector3(2,0,0),0,Meitou.Simulation.Movement.CharacterTask.Idle);
                    player=visitor;
                }
                if(tick==160 && mode.Contains("inaba"))Console.WriteLine("INABA18 check="+ps.CheckOverrides(w,stoat.Index));
                if(mode.Contains("guard19") && tick>=335){
                    if(tick==335){
                        broker=table.IdOf(Enumerable.Range(0,table.HighWater).First(i=>table.Cold(i)?.RecordId==Stilgar));
                        table.Place(player.Slot,table.Previous[broker.Slot].Position+new System.Numerics.Vector3(3,0,1),0,Meitou.Simulation.Movement.CharacterTask.Idle);
                    }
                    var f=pop.Relations.Find(People);
                    if(tick==385){
                        var cs=w.SystemOf<CrimeSystem>()!;
                        if(mode.Contains("abduct")){
                            table.Cold(broker.Slot)!.Medical!.KnockOut(120,null);
                            table.Place(player.Slot,table.Previous[broker.Slot].Position+new System.Numerics.Vector3(2,0,0),0,Meitou.Simulation.Movement.CharacterTask.Idle);
                            w.Commands.Enqueue(new Meitou.Simulation.Carrying.PickUpOrder([player],broker){Tick=w.Tick+1});
                        }else if(!mode.Contains("quiet")){
                            var take=new GoodsTaken(w.Tick,player,f,broker,"",Water,1,true);
                            w.SystemOf<Succession>()!.GoodsTaken(w,take);
                        }
                        Console.WriteLine($"CASE19 {mode} lawless={cs.Factions.Lawless(f)} relation={pop.Relations.Get(f,pop.PlayerFaction)}");
                    }
                    if(tick is 380 or 392 or 405 or 420 or 475 or 520 or 610){
                        var co=w.SystemOf<Meitou.Simulation.Combat.CombatSystem>()!;
                        var attackers=w.Squads.All.Where(x=>x.Faction==f).SelectMany(x=>x.Members).Where(x=>co.TargetOf(x.Slot,x.Generation)==(player.Slot,player.Generation));
                        Console.WriteLine($"CRIME19 {tick} player={player} hp={table.Previous[player.Slot].Health} carried={table.Cold(player.Slot)?.Carrying} victim={broker} targets={string.Join(",",attackers.Select(x=>Person(w,x)?.Name))}");
                    }
                }
                if(tick is 40 or 115 or 220 or 330 or 430 or 520 or 680 or 740 or 970 or 1100 or 1220 or 1500 or 1650){
                    var ch=Enumerable.Range(0,table.HighWater).Where(i=>table.Cold(i)?.RecordId==Chani).Select(i=>table.Cold(i)!).ToArray();
                    var garrison=w.Squads.All.Where(x=>x.Town==s.Index && !x.Dead).ToArray();
                    if(tick is 520 or 1650){
                        foreach(var group in garrison)Console.WriteLine($"B19 {group.TemplateId} house={group.HomeBuilding?.InstanceId} interior={group.HomeBuilding?.LayoutName(false)} owner={group.HomeBuilding?.OwnerFactionId} faction={group.Faction} shop={group.Shop!=null} public={w.Fixtures.IsPublic(group.HomeBuilding?.Key??"")} canTalk={w.SystemOf<DialogueSystem>()?.CanTalk(w,group.Leader.Slot,player)}");
                    }
                    var method=typeof(PopulationSystem).GetMethod("TemplateUsable",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public);
                    object? Can(string id)=>method?.GetParameters().Length==1?method.Invoke(ps,[id]):null;
                    Console.WriteLine($"STATE18 {tick} stil={w.Uniques.StateOf(Stilgar)} chani={w.Uniques.StateOf(Chani)} n={ch.Length} both={ps.States.IsTrue(Id(362))} lost={ps.States.IsTrue(Id(363))} ready={ps.StatusOf(s.Index)} town={s.Replacement?.Id??s.Town.Id} owner={pop.FactionOfSite(s.Index)} uc={pop.Relations.Find(Empire)} cell={Can(Cell)} scouts={Can(Scouts)} stoat={stoat.Replacement?.Id??stoat.Town.Id} pending={ps.OverridePending(s.Index)} blocked={w.NoTakeovers} refs={s.Record.OverrideTown.Count}");
                    Console.WriteLine("TROOPS18 "+tick+" "+string.Join(",",garrison.Select(x=>$"{x.TemplateId}/{x.Faction}/{x.Members.Count}/{Person(w,x.Leader)?.Name}")));
                    foreach(var c in ch)Console.WriteLine($"CHANI18 {c.Name} {c.Race?.Name} female={c.Appearance?.Female} blades={c.Inventory?.Items.Count(x=>x.Record==Id(113))} id={c.SquadId} home={c.Ai?.Squad.Ai?.OwnHome?.Key}");
                    if(ch.Length>1)throw new Exception("Duplicate commander");
                    if(mode.Contains("verify")){
                        if(tick==520 && actual && (ch.Length!=1 || ch[0].Name!="Chani" ||
                           ch[0].Appearance?.Female!=true || ch[0].Race?.Name!="Scorchlander" ||
                           ch[0].Inventory?.Items.Count(x=>x.Record==Id(113))!=2 ||
                           w.Uniques.StateOf(Stilgar)!=UniqueState.Dead))
                            throw new Exception("Commander test failed");
                        if(tick==115 && mode.Contains("lock") && s.Replacement!=null)
                            throw new Exception("Overrode a held town");
                        if(tick==(actual?1650:520) && mode.Contains("fall")){
                            int uc=pop.Relations.Find(Empire);
                            var guards=garrison.Where(x=>x.Faction==uc).ToArray();
                            if(s.Replacement?.Id!=Occupied || pop.FactionOfSite(s.Index)!=uc ||
                                Can(Cell) is not false || Can(Scouts) is not true || guards.Length==0)
                                throw new Exception("Occupation test failed");
                            if(mode.Contains("inaba") && stoat.Replacement?.Id!="1532929-__world reactions NE.mod")
                                throw new Exception("Native Stoat result changed");
                            Console.WriteLine($"PASS18 occupation guards={guards.Sum(x=>x.Members.Count)} buildings={string.Join(",",guards.Select(x=>x.HomeBuilding?.Key))} command={guards.Length}");
                        }
                    }
                }
                return;
            }
            if(mode.Contains("shortday") && tick is 2 or 820 or 1200 or 1600 or 2000)
                typeof(World).GetProperty("GameHours")!.SetValue(w,tick switch{2=>46.93,820=>54.01,1200=>55.0,1600=>56.0,_=>57.5});
            if(mode.Contains("cycle") && tick is 2 or 850 or 1400 or 2200 or 3000 or 3800)
                typeof(World).GetProperty("GameHours")!.SetValue(w,tick switch{2=>46.9,850=>53.99,1400=>57.5,2200=>62.0,3000=>66.0,_=>71.1});
            if(tick==2 && mode.Contains("late"))typeof(World).GetProperty("GameHours")!.SetValue(w,49.0);
            if(tick==2 && mode.Contains("noon"))typeof(World).GetProperty("GameHours")!.SetValue(w,36.0);
            var ct = w.Characters;
            if(tick==2 && mode.Contains("s17")){
                var original=Enumerable.Range(0,ct.HighWater).First(x=>ct.Cold(x)?.IsPlayer==true);
                var pos=ct.Previous[original].Position;
                player=w.SystemOf<PopulationSystem>()!.SpawnIntoPlayerSquad(w,ct.Cold(original)!.SquadId,"95710-__Mourn.mod",new(pos.X+2,pos.Z));
                ct.Place(original,new(-12400,2831,-68400),0,Meitou.Simulation.Movement.CharacterTask.Idle);
            }
            if(tick==4)
            {
                for(int i=0;i<ct.HighWater;i++){
                    var ch=ct.Cold(i);
                    if (ch==null) continue;
                    if (ch.IsPlayer && !mode.Contains("s17")) player=ct.IdOf(i);
                    if (ch.RecordId==Sahra) broker=ct.IdOf(i);
                }
                if(mode.Contains("s17")){
                    Console.WriteLine($"P17 start {player} {Person(w,player)?.RecordId} faction={pop.PlayerFaction} sq={Person(w,player)?.SquadId} people={pop.Relations.Find(People)}");
                    if(Person(w,player)==null)return;
                    pop.Relations.Set(Person(w,player)!.Faction,pop.Relations.Find(People),0);
                }
                if(mode=="noble"){
                    w.Uniques.Died("51713-Dialogue.mod",true,Person(w,player)!.Faction);
                    pop.Relations.Set(Person(w,player)!.Faction,pop.Relations.Find(Empire),75);
                }
                if(mode.StartsWith("migrate") && Person(w,player)==null){Console.WriteLine("NO PLAYER");return;}
                if(mode.StartsWith("migrate")){
                    w.Player.Money=500000;
                    if(mode.EndsWith("ally"))PlayerRelations.Add(w,pop.Relations,Person(w,player)!.Faction,pop.Relations.Find(People),100f,
                        new RelationCause(RelationCauseType.Dialogue,player),"Fremen");
                    if(Person(w,player)?.Inventory is {} pack){
                        pack.Items.RemoveAll(x=>x.Section=="main");
                        foreach(var good in new[]{Cargo,Water,"1946-gamedata.base","209-gamedata.base"}) pack.Add(pop.Items.Create(good,1,1f)!,false);
                    }
                }
                if(mode.StartsWith("migrate") && pop.TownAt(ct.Previous[player.Slot].Position)!=pop.TownAt(new(15396,1227,-58459)))
                    ct.Place(player.Slot,new(15396,1227,-58459),0,Meitou.Simulation.Movement.CharacterTask.Idle);
                if(mode.StartsWith("neutral") || mode.StartsWith("migrate")) return;
                if(Person(w,broker)?.RecordId!=Sahra){
                    var pos=ct.Previous[player.Slot].Position;
                    broker=w.SystemOf<PopulationSystem>()!.SpawnSandbox(w,Sahra,new(pos.X+3,pos.Z),false,0,0,pop.Relations.Find(People),null,false);
                }
                var testPos=ct.Previous[player.Slot].Position;
                ct.Place(broker.Slot,testPos+new System.Numerics.Vector3(2f,0f,0f),0,Meitou.Simulation.Movement.CharacterTask.Idle);
                foreach(var who in new[]{Stilgar,Fighter,Elite,Sahra}){
                    var nw=w.SystemOf<PopulationSystem>()!.SpawnSandbox(w,who,new(testPos.X+80,testPos.Z),false,0,0,pop.Relations.Find(People),null,false);
                    var sample=ct.Cold(nw.Slot);
                    if(who==Stilgar && sample!.Inventory!.Items.Count(x=>x.Record==Id(114) && WeaponGrades.IsMeitou(x))!=2) throw new Exception("Stilgar");
                    if(who==Sahra && SandKit.All(x=>pop.Items.Db.Find(x)!=null) && !SandKit.All(x=>sample!.Inventory!.Items.Any(item=>item.Record==x))) throw new Exception("Sahra");
                    Console.WriteLine($"SPAWN {who} "+string.Join(",",sample!.Inventory!.Items.Select(it=>$"{it.Record}/{it.Section}/{it.Level}")));
                }
                Console.WriteLine($"CHECK player={player} npc={broker} count={ct.Count} live={pop.Dialogue.Node(Id(57))!=null}");
            }
            if((mode.Contains("shortday") && tick%200==0) || (mode.Contains("cycle") && tick%200==0) || tick==80 || tick==425 || tick==530 || tick%800==0)VillageReport(w,pop,tick);
            if(tick==220 || tick==420 || tick==600){
                int site=pop.TownAt(new(15396,1227,-58459));
                var ps=w.SystemOf<PopulationSystem>()!;
                Console.WriteLine($"TOWN {tick} {site} {ps.StatusOf(site)} homes={pop.Sites[site].Buildings.Count}");
                foreach(var sq in w.Squads.All.Where(x=>x.TemplateId is "402-Fremen.mod" or "403-Fremen.mod" or "96160-Dialogue.mod")){
                    var owner=Person(w,sq.Leader);
                    Console.WriteLine($"HOME {tick} {sq.TemplateId} leader={owner?.Name} {sq.Leader} at={sq.HomeBuilding?.InstanceId} stock={sq.Shop?.Stock.Items.Count} trade={w.SystemOf<Meitou.Simulation.Dialogue.DialogueSystem>()?.CanTalk(w,sq.Leader.Slot,player)} money={sq.Money} town={sq.Town} own={sq.TownOwn} id={sq.PlatoonId} position={sq.Position} home={sq.AssignedHome} filled={sq.HomeFilled} restored={sq.Restored}");
                    foreach(var who in sq.Members.Append(sq.Leader).Distinct()){
                        var man=Person(w,who);
                        if(man?.Inventory is not {} kit) continue;
                        var weapons=kit.Items.Where(x=>x.Section is "back" or "hip").ToArray();
                        if(weapons.Length!=2 || weapons.Any(x=>!Blades.Contains(x.Record) || x.Section!="back") ||
                           weapons[0].Y==weapons[1].Y || (man.RecordId==Stilgar && (man.Name!="Stilgar" || weapons.Any(x=>!WeaponGrades.IsMeitou(x)))))
                            throw new Exception($"Invalid loadout for {man.Name}");
                        if(man.RecordId==Fighter) continue;
                        Console.WriteLine($"DUAL {tick} {man.Name} "+string.Join(",",weapons.Select(x=>$"{x.Record}/{x.Section}/{x.X},{x.Y}/{x.Level}")));
                    }
                }
            }
            if(mode.StartsWith("migrate")){
                if(mode.Contains("s17") && tick==250)
                    foreach(var shop in w.Squads.All.Where(x=>x.TemplateId is Bar or Armoury))
                        if(shop.Shop!=null)shop.Shop.NextRestockTick=w.ClockTick+1;
                if(mode.Contains("survey")){
                    if(mode.Contains("towniron") && tick==410){
                        var loc=ct.Previous[w.Squads.All.Single(x=>x.TemplateId==Bar).Leader.Slot].Position;
                        ct.Place(player.Slot,loc+new System.Numerics.Vector3(2f,0f,0f),0,Meitou.Simulation.Movement.CharacterTask.Idle);
                    }
                    if(mode.Contains("towniron") && tick>=410 && tick%25==0){
                        var co=w.SystemOf<Meitou.Simulation.Combat.CombatSystem>()!;
                        var around=w.Squads.All.Where(x=>x.Faction==pop.Relations.Find(People)).SelectMany(x=>x.Members).ToArray();
                        var attackers=around.Where(x=>co.TargetOf(x.Slot,x.Generation)==(player.Slot,player.Generation));
                        Console.WriteLine($"TOWNIRON {tick} {Person(w,player)?.Race?.Name} hp={ct.Previous[player.Slot].Health} attackers="+string.Join(",",attackers.Select(x=>Person(w,x)?.Name)));
                    }
                    if(tick==700 && mode.Contains("shortday")){
                        var sq=w.Squads.All.Single(x=>x.TemplateId==Armoury);
                        if(!w.Fixtures.AllDoorsLocked(sq.HomeBuilding!.Key))throw new Exception("Shop did not lock");
                        Console.WriteLine("CLOSED at "+w.Hour+" asleep="+Person(w,sq.Leader)?.InSomething+" talk="+w.SystemOf<Meitou.Simulation.Dialogue.DialogueSystem>()!.CanTalk(w,sq.Leader.Slot,player));
                    }
                    if(tick==1000 && mode.Contains("shortday")){
                        var sq=w.Squads.All.Single(x=>x.TemplateId==Armoury);
                        if(w.Fixtures.AllDoorsLocked(sq.HomeBuilding!.Key))throw new Exception("Shop did not reopen");
                        Console.WriteLine("OPEN at "+w.Hour+" awake="+(Person(w,sq.Leader)?.InSomething==HeldState.None));
                    }
                    if(tick>=430 && mode.Contains("jam")){
                        var jam=w.Squads.All.FirstOrDefault(x=>x.TemplateId==Guest);
                        if(tick==430 && jam!=null){
                            broker=jam.Leader;
                            var loc=ct.Previous[broker.Slot].Position;
                            ct.Place(player.Slot,loc+new System.Numerics.Vector3(2f,0f,0f),0,Meitou.Simulation.Movement.CharacterTask.Idle);
                            w.Commands.Enqueue(new Meitou.Simulation.Dialogue.TalkOrder(player,broker){Tick=w.Tick+1});
                        }
                        var conv=w.SystemOf<Meitou.Simulation.Dialogue.DialogueSystem>()!.PublishConversation();
                        string[] path=mode.Contains("fight")?["guide","get a vote","remember those faces","Blood for blood"]:
                            mode.Contains("latebad")?["guide","next well","Pitch the canvas","brother's price","killed for rank"]:
                            mode.Contains("withdraw")?["guide","get a vote","leave you to your drink"]:
                            mode.Contains("recover")?["stitched","behind?","four walkers","spoke too quickly","Make a litter","Pitch the canvas","brother's price","never knew","Recruit Jamis"]:
                            ["guide","get a vote","next well","Pitch the canvas","answers for a missing","Recruit Jamis"];
                        if(step<path.Length && conv!=null){
                            int n=conv.Choices.ToList().FindIndex(x=>x.Contains(path[step]));
                            if(n>=0){
                                Console.WriteLine($"JAM CHOICE {n} "+conv.Choices[n]);
                                step++; w.Commands.Enqueue(new Meitou.Simulation.Dialogue.DialogueChoice(n){Tick=w.Tick+1});
                            }
                        }
                        if(tick==440 || tick==510 || tick==700 || tick==800){
                            var c=Person(w,broker);
                            Console.WriteLine($"JAM {tick} step={step} who={c?.RecordId} free={c?.IsPlayer} cash={w.Player.Money} enemy={w.RegardsEnemy(broker,player)} temp={w.SystemOf<Meitou.Simulation.Dialogue.DialogueSystem>()!.Memory.AnyTempEnemy(jam?.Id??-1)} hp={ct.Previous[player.Slot].Health} combat={c?.InCombat} target={c?.Ai?.FightTarget} goal={c?.Ai?.Goal?.Task.Type} dialogue={conv?.Text}");
                        }
                        if(tick==511 && mode.Contains("s17")){
                            var ch=Person(w,broker);
                            bool violent=mode.Contains("fight") || mode.Contains("latebad");
                            if(step!=path.Length || ch==null || w.Player.Money!=500000 ||
                               ch.IsPlayer!=( !violent && !mode.Contains("withdraw")) ||
                               (!ch.IsPlayer && w.SystemOf<DialogueSystem>()!.Memory.AnyTempEnemy(jam?.Id??-1)!=violent))
                                throw new Exception($"Jamis outcome mismatch at {step}/{path.Length}");
                            Console.WriteLine($"PASS17 {mode} choices={step} recruited={ch.IsPlayer} violent={violent}");
                        }
                    }
                    return;
                }
                if(tick==515 && !mode.Contains("full") && mode!="migrate-stock"){
                    var bag=Person(w,player)!.Inventory!;
                    bag.Items.RemoveAll(x=>x.Section=="main" && x.Record==Water);
                    var other=pop.Items.Create(Id(107),1,1f)!;
                    if(!WeaponGrades.TryResolve(pop.Items.Db,Id(307),Id(207),out var grade)) throw new Exception("Missing reference grade");
                    WeaponGrades.Apply(other,grade); if(!bag.Add(other,false)) throw new Exception("No room for resale blade");
                }
                if(tick==440 || tick==530){
                    var sq=w.Squads.All.FirstOrDefault(x=>x.TemplateId==Id(tick==440?402:403));
                    if(sq!=null){
                        var loc=ct.Previous[sq.Leader.Slot].Position;
                        ct.Place(player.Slot,loc+new System.Numerics.Vector3(2f,0f,0f),0,Meitou.Simulation.Movement.CharacterTask.Idle);
                        var physical=w.Fixtures.OfBuilding(sq.HomeBuilding!.Key).SelectMany(f=>f.Contents?.Items??[]).ToArray();
                        Console.WriteLine($"GOODS {sq.TemplateId} {physical.Length} "+string.Join(",",physical.Select(x=>x.Record).Distinct()));
                        if(mode.Contains("s17")){
                            var sh=sq.Shop!;
                            Console.WriteLine($"BOX17 {sq.TemplateId} binding={sh.Building} containers={sh.Containers.Count} possible={Shop.ForBuilding(sq.HomeBuilding!,sh.Terms)?.Containers.Count} stock={sh.Stock.Items.Count} physical={physical.Length}");
                            if(physical.Length==0)physical=sh.Stock.Items.ToArray();
                        }
                        if(sq.Money!=25000 || (tick==440 && !physical.Any(x=>x.Record==Cargo)) ||
                           (tick==530 && (!physical.Any(x=>Blades.Contains(x.Record)) || physical.Any(x=>x.Record==Id(114))))) throw new Exception("Initial stock failed");
                        Console.WriteLine($"COUNTER {sq.TemplateId} at {loc} stock="+string.Join(",",sq.Shop!.Stock.Items.Select(x=>x.Record).Distinct()));
                        Console.WriteLine($"ACTOR {Person(w,player)?.RecordId} slave={Person(w,player)?.SlaveState} animal={Person(w,player)?.Animal!=null} disguise={Person(w,player)?.DisguiseFaction} rel={pop.Relations.Get(Person(w,player)!.Faction,sq.Faction)} enemy={w.RegardsEnemy(sq.Leader,player)}");
                        if(mode!="migrate-stock") w.Commands.Enqueue(new Meitou.Simulation.Dialogue.TalkOrder(player,sq.Leader){Tick=w.Tick+1});

                    }
                }
                if(mode=="migrate-stock")return;
                if(tick is >=440 and <=455 or >=530 and <=545){
                    var line=w.SystemOf<Meitou.Simulation.Dialogue.DialogueSystem>()!.PublishConversation();
                    var guest=Person(w,player);
                    Console.WriteLine($"DEBUG {tick} {player} {guest?.Name} {ct.Previous[player.Slot].Position} task={(Meitou.Simulation.Movement.CharacterTask)ct.Previous[player.Slot].Task} {guest?.IsImprisoned} {ct.Previous[player.Slot].Health} {line?.Text} {line?.Choices.Count}");
                }
                if(tick==446||tick==536){
                    var sq=w.Squads.All.First(x=>x.TemplateId==Id(tick==446?402:403));
                    var dsys=w.SystemOf<Meitou.Simulation.Dialogue.DialogueSystem>()!;
                    var conv=dsys.PublishConversation();
                    if(conv?.Choices.Count>0) w.Commands.Enqueue(new Meitou.Simulation.Dialogue.DialogueChoice(0){Tick=w.Tick+1});
                    var owner=Person(w,sq.Leader)!;
                    Console.WriteLine($"TALK {sq.TemplateId} can={dsys.CanTalk(w,sq.Leader.Slot,player)} conv={conv?.Text} {string.Join("|",conv?.Choices??[])} active={Meitou.Simulation.Trading.TradeSystem.ShopOf(w,owner)!=null} owner={owner.InCombat} player={Person(w,player)?.InCombat} location={ct.Previous[sq.Leader.Slot].Position} dist={System.Numerics.Vector3.Distance(ct.Previous[sq.Leader.Slot].Position,ct.Previous[player.Slot].Position)}");
                }
                if(tick==452 || tick==542){
                    var win=w.SystemOf<Meitou.Simulation.Trading.TradeSystem>()!.PublishTrade();
                    Console.WriteLine($"WINDOW {win?.TraderName} count={win?.Stock.Count} "+string.Join(",",win?.Stock.Select(x=>x.Record).Distinct()??[]));
                    if(win!=null){
                        foreach(var good in win.Stock.Concat(win.Goods).Where(x=>x.Record is Water or Jug or Cargo or "42310-changes_otto.mod").DistinctBy(x=>x.Record)){
                            Console.WriteLine($"MARKUP {good.Record} {good.UnitPrice} ratio={good.MarketFactor*good.PriceFactor} market={good.MarketFactor} culture={good.PriceFactor}");
                            CheckRows(good);
                            if(good.Record==Water)CheckRows(good with {},true);
                        }
                        Console.WriteLine($"PRICE {win.TraderName} cats={win.ShopMoney} stolen={win.BuysStolen} illegal={win.BuysIllegal} buy="+string.Join(",",win.Stock.GroupBy(x=>x.Record).Select(g=>$"{g.Key}={g.First().UnitPrice}"))+" sell="+string.Join(",",win.Goods.Select(x=>$"{x.Record}={x.UnitPrice}")));
                    }
                    if(mode=="migrate-stock")return;
                    if(win==null || win.ShopMoney!=25000 || !win.BuysIllegal || !win.BuysStolen) throw new Exception("Trade window or purse failure");
                    var line=win.Stock.First(x=>x.Record==(tick==452?Water:Id(105)));
                    var bag=Person(w,player)!.Inventory!;
                    var testItem=pop.Items.Create(line.Record,1,1f)!;
                    Console.WriteLine($"ROOM {line.Record} size={line.Width}x{line.Height} in {bag.Width}x{bag.Height} fits={bag.HasRoomFor(testItem)} "+string.Join(",",bag.Items.Where(x=>x.Section=="main").Select(x=>$"{x.Record} ({x.X},{x.Y}) {x.Width}x{x.Height}")));
                    before=win.PlayerMoney; quote=line.UnitPrice;
                    Console.WriteLine($"BUY {line.Record} quoted={quote} before={before} units={line.Quantity} actor={win.Customer}");
                    w.Commands.Enqueue(new BuyItem(line.Token,1){Tick=w.Tick+1,Into=player});
                }
                if(mode=="migrate-stock")return;
                if(tick==456 || tick==546){
                    var win=w.SystemOf<TradeSystem>()!.PublishTrade()!;
                    Console.WriteLine("MSG "+string.Join(",",w.TakeMessages()));
                    Console.WriteLine($"DEBIT {win.TraderName} amount={before-win.PlayerMoney} merchant={win.ShopMoney} expected={quote}");
                    if(before-win.PlayerMoney!=(mode.Contains("full")&&tick==546?0:quote)) throw new Exception("Buyer amount disagrees with quote");
                    var good=win.Goods.First(x=>x.Record==(tick==456?Cargo:mode.Contains("full")?"1946-gamedata.base":Id(107)));
                    before=win.PlayerMoney; quote=good.UnitPrice;
                    Console.WriteLine($"SELL {good.Record} quoted={quote} before={before}");
                    w.Commands.Enqueue(new SellItem(good.Token,1){From=player,Tick=w.Tick+1});
                }
                if(tick==570 || tick==600 || tick==700){
                    foreach(var sq in w.Squads.All.Where(x=>x.TemplateId is Bar or Armoury)){
                        Console.WriteLine($"REFILL {tick} {sq.TemplateId} clock={w.ClockTick} cats={sq.Money} refresh={sq.Shop!.NextRestockTick} fills={sq.Shop.Fills}");
                        if(tick==700 && (sq.Money!=25000 || sq.Shop.Fills<2))throw new Exception("Daily shop refresh failed");
                        if(tick==570) sq.Shop.NextRestockTick=w.ClockTick+12;
                    }
                }
                if(tick==460 || tick==550){
                    var win=w.SystemOf<TradeSystem>()!.PublishTrade()!;
                    Console.WriteLine($"CREDIT {win.TraderName} amount={win.PlayerMoney-before} merchant={win.ShopMoney} expected={quote} holding="+string.Join(",",win.Goods.Select(x=>x.Record)));
                    if(win.PlayerMoney-before!=quote) throw new Exception("Seller payout disagrees with quote");
                    w.Commands.Enqueue(new CloseTrade(){Tick=w.Tick+1});
                }
                return;
            }
            if(mode.StartsWith("neutral-dawn") && tick==6){
                Console.WriteLine($"DAWN biome={pop.Biomes!=null}");
                string want=mode.Contains("spine")?"63748-rebirth.mod":"56111-rebirth.mod";
                typeof(World).GetProperty("GameHours")!.SetValue(w,54.1);
                bool found=false;
                for(int x=-350000;x<350000 && !found;x+=1600)
                    for(int z=-350000;z<350000 && !found;z+=1600){
                        if(pop.BiomeGroupAt(new(x,z))!=want || !w.Walkability.IsWalkable(x,z))continue;
                        var pos=new System.Numerics.Vector3(x,w.Walkability.GroundHeight(x,z),z);
                        ct.Place(player.Slot,pos,0,Meitou.Simulation.Movement.CharacterTask.Idle);
                        w.Commands.Enqueue(new MoveOrder(new[]{player},pos+new System.Numerics.Vector3(500,0,0)){Tick=w.Tick+1});
                        found=true;
                        Console.WriteLine($"DAWN at {pos} region={pop.BiomeGroupAt(new(x,z))} hour={w.Hour}");
                    }
                return;
            }
            if(tick==5){
                if(Person(w,player)?.Inventory is not { } inv || Person(w,broker)?.RecordId!=Sahra) return;
                if(mode=="noble"){
                    w.Commands.Enqueue(new TalkOrder(player,broker){Tick=w.Tick+1});return;
                }
                var cargo=pop.Items.Create(Cargo,27,1f)!;
                cargo.Quantity=mode=="short" ? 24:27;
                cargo.Section="main";
                inv.Items.Add(cargo);
                Console.WriteLine($"CHECK items={cargo.Record} pay={CanPay(w,player)} name={Person(w,player)!.Name} pos={ct.Previous[player.Slot].Position} fac={Person(w,player)!.Faction} npc={Person(w,broker)!.Name} record={Person(w,broker)!.RecordId}");
                w.Commands.Enqueue(new Meitou.Simulation.Dialogue.TalkOrder(player,broker){Tick=w.Tick+1});
            }
            if(tick==21 && mode.Contains("escort-human")){
                var pos=ct.Previous[player.Slot].Position;
                var ally=w.SystemOf<PopulationSystem>()!.SpawnIntoPlayerSquad(w,Person(w,player)!.SquadId,"95710-__Mourn.mod",new(pos.X+2,pos.Z));
                Console.WriteLine($"HUMAN player={ally} was={player} squad={Person(w,player)!.SquadId}");
                player=ally;
            }
            if(tick==22 && mode.Contains("patrol"))
            {
                for(int x=18000;x<25000;x+=250){
                    const int z=-58459;
                    var point=new System.Numerics.Vector3(x,w.Walkability.GroundHeight(x,z),z);
                    if(pop.TownAt(point)>=0 || !w.Walkability.IsWalkable(x,z)) continue;
                    ct.Place(player.Slot,point,0,Meitou.Simulation.Movement.CharacterTask.Idle);
                    break;
                }
            }
            if(tick==25 && mode.Contains("patrol"))
            {
                var pos=ct.Previous[player.Slot].Position;
                var template = mode.EndsWith("elite")?"1312-gamedata.base":"1309-gamedata.base";
                var home=pop.TownAt(new(15396,1247,-58459));
                var id=w.SystemOf<PopulationSystem>()!.SpawnPlatoon(w,pop.Relations.Find(People),template,home,new(pos.X,pos.Z),40,130,0L);
                patrol=id;
                Console.WriteLine($"CHECK t={tick} patrol={patrol} result={id} home={home} town={pop.TownAt(pos)} {template} at {pos}");
            }
            if (tick>25 && patrol>=0)
            {
                var pl=w.Platoons.Find(patrol);
                var squad=pl!=null && pl.SquadId>=0 ? w.Squads.Find(pl.SquadId) : w.Squads.All.FirstOrDefault(x=>x.TemplateId==(mode.EndsWith("elite")?"1312-gamedata.base":"1309-gamedata.base"));
                if(squad==null && tick%100==0) Console.WriteLine($"CHECK t={tick} no squad, platoon={pl?.TemplateId} squadId={pl?.SquadId} pos={pl?.Position}");
                if(squad!=null && Person(w,squad.Leader) is {} lead)
                {
                    if(mode.Contains("escort")){
                        var ds=w.SystemOf<DialogueSystem>()!;
                        if(tick==210){
                            var at=ct.Previous[squad.Leader.Slot].Position;
                            ct.Place(player.Slot,at+new System.Numerics.Vector3(1,0,1),0,Meitou.Simulation.Movement.CharacterTask.Idle);
                            w.Commands.Enqueue(new TalkOrder(player,squad.Leader){Tick=w.Tick+1});
                        }
                        var conv=ds.PublishConversation();
                        if(!requested && conv!=null && conv.Choices.Count>0){
                            int n=conv.Choices.ToList().FindIndex(x=>x.Contains("Free escort"));
                            Console.WriteLine($"ESCORT talk {tick} {conv.Text} choice={n}");
                            if(n>=0){w.Commands.Enqueue(new DialogueChoice(n){Tick=w.Tick+1});requested=true;}
                        }
                        if(tick is 200 or 212 or 230 or 265 or 310 or 380 or 420){
                            var board=squad.Ai;
                            if(board?.Contract!=null)due=board.ContractEnd;
                            Console.WriteLine($"ESCORT {tick} sq={squad.Id}/{lead.SquadId} tpl={w.Squads.Find(lead.SquadId)?.TemplateId} aiNull={squad.Ai==null} dead={squad.Dead} race={Person(w,player)?.Race?.Name} isbot={Skeleton(Person(w,player)!)} ally={pop.Relations.IsAlly(Person(w,player)!.Faction,lead.Faction)} talk={ds.CanTalk(w,squad.Leader.Slot,player)} possible={CanEscort(w,pop,squad.Leader,player)} now={w.GameHours} ai={board?.Contract?.Id} end={board?.ContractEnd} aim={board?.MissionTarget} player={player} goal={lead.Ai?.Goal?.Task.Type} follower="+string.Join(",",squad.Members.Select(i=>Person(w,i)?.Ai?.Goal?.Task.Type)));
                        }
                        if(mode.Contains("guard")){
                            var p=ct.Previous[player.Slot].Position;
                            if(tick==245){
                                bot=w.SystemOf<PopulationSystem>()!.SpawnSandbox(w,"95710-__Mourn.mod",new(p.X+15,p.Z),false,0,0,pop.Relations.Find(Empire),null,false);
                            }
                            if(tick==250)Console.WriteLine($"GUARD order {bot} -> {player} {w.GiveOrder(bot,TaskType.UnprovokedFocusedMeleeAttack,player,null,default,false)}");
                            if(tick>=250 && tick%30==0){
                                var co=w.SystemOf<Meitou.Simulation.Combat.CombatSystem>()!;
                                int count=squad.Members.Count(x=>co.TargetOf(x.Slot,x.Generation)==(bot.Slot,bot.Generation));
                                Console.WriteLine($"GUARD {tick} attacker={co.TargetOf(bot.Slot,bot.Generation)} defenders={count} enemyHp={ct.Previous[bot.Slot].Health} playerHp={ct.Previous[player.Slot].Health}");
                            }
                        }
                        if(tick==330 && due>0 && !mode.Contains("guard"))typeof(World).GetProperty("GameHours")!.SetValue(w,due+.01);
                    }
                    if(mode.Contains("iron")){
                        if(tick==210){
                            var at=ct.Previous[squad.Leader.Slot].Position;
                            bot=w.SystemOf<PopulationSystem>()!.SpawnSandbox(w,"55590-Dialogue.mod",new(at.X+6,at.Z+2),false,0,0,Person(w,player)!.Faction,null,false);
                            Console.WriteLine($"IRON {bot} {Person(w,bot)?.Race?.Name} group={Person(w,bot)?.Race?.GroupId} fac={Person(w,bot)?.Faction} leader={squad.Leader}");
                        }
                        if(tick>=225 && tick%25==0 && Person(w,bot) is {} robot){
                            var targeter=w.SystemOf<Meitou.Simulation.Combat.CombatSystem>()!;
                            var got=squad.Members.Any(x=>targeter.TargetOf(x.Slot,x.Generation)==(bot.Slot,bot.Generation));
                            Console.WriteLine($"IRON {tick} see={w.SystemOf<AggroSystem>()?.SensesOf(squad.Leader.Slot)?.Sees(bot)} robot={robot.InCombat} hp={ct.Previous[bot.Slot].Health} temp={w.SystemOf<DialogueSystem>()!.Memory.AnyTempEnemy(squad.Id)} target={got} rel={pop.Relations.Get(robot.Faction,squad.Faction)}");
                        }
                    }
                    if(tick==200) {
                        foreach(var member in squad.Members.Append(squad.Leader).Distinct()) {
                            var ch=Person(w,member);
                            var expected=ch?.RecordId switch {
                                "511-gamedata.base" => "Fremen",
                                "1310-gamedata.base" => "Fedaykin",
                                _ => null
                            };
                            if(expected==null) continue;
                            if(ch!.Inventory!.Items.Count(x=>x.Section=="back" && Blades.Contains(x.Record))!=2) throw new Exception("Patrol pair");
                            string label=ct.NameOf(member);
                            Console.WriteLine("PATROL "+string.Join(",",ch!.Inventory!.Items.Select(it=>$"{it.Record}/{it.Section}/{it.Level}")));
                            Console.WriteLine($"CHECK name {squad.TemplateId} {ch!.RecordId} [{label}] faction={ch.Faction}");
                            if(label!=expected || ch.Faction!=pop.Relations.Find(People))
                                throw new Exception("Unexpected patrol member label or faction");
                        }
                    }
                    var combat=w.SystemOf<Meitou.Simulation.Combat.CombatSystem>()!;
                    var target=combat.TargetOf(squad.Leader.Slot,squad.Leader.Generation);
                    bool attack=squad.Members.Any(m=>combat.TargetOf(m.Slot,m.Generation)==(player.Slot,player.Generation));
                    if(tick==26 || tick%100==0 || (!seen && attack))
                        Console.WriteLine($"CHECK t={tick} squad={squad.TemplateId} leader={squad.Leader} relation={pop.Relations.Get(Person(w,player)!.Faction,lead.Faction)} enemy={w.RegardsEnemy(squad.Leader,player)} leaderTarget={target} targetsPlayer={attack} seen={seen} goal={lead.Ai?.FightGoal} combat={lead.InCombat} player={player} gap={System.Numerics.Vector3.Distance(ct.Previous[player.Slot].Position,ct.Previous[squad.Leader.Slot].Position)}");
                    seen|=attack;
                }
            }
            if (tick<5 || tick>24 || Person(w,broker)?.RecordId!=Sahra) return;
            if(mode=="noble"){
                var cvn=w.SystemOf<DialogueSystem>()?.PublishConversation();
                if(cvn!=null && step<2){
                    int n=cvn.Choices.ToList().FindIndex(x=>x.Contains(step==0?"Nagata":"Save half"));
                    Console.WriteLine($"NOBLE {tick} n={n} choices="+string.Join("|",cvn.Choices));
                    if(n>=0){step++;w.Commands.Enqueue(new DialogueChoice(n){Tick=w.Tick+1});}
                }
                if(tick==20){
                    int fac=Person(w,player)!.Faction;
                    Console.WriteLine($"NOBLE done step={step} fremen={pop.Relations.Get(fac,pop.Relations.Find(People))} empire={pop.Relations.Get(fac,pop.Relations.Find(Empire))}");
                }
                return;
            }
            if (tick==20) {
                var paid=mode!="short" && mode!="cancel";
                int expected=paid?2:mode=="short"?24:27;
                bool ok = step==(mode=="short"?1:3)
                    && Packs(Person(w,player)!.Inventory!).Sum(x=>x.Stack.Quantity)==expected
                    && pop.Relations.Get(Person(w,player)!.Faction,Person(w,broker)!.Faction)==(paid?100:0);
                Console.WriteLine($"CHECK scenario={mode} ok={ok} empire={pop.Relations.Get(Person(w,player)!.Faction,pop.Relations.Find(Empire))}");
                if(!ok) throw new Exception("Payment test failed");
            }
            var d=w.SystemOf<Meitou.Simulation.Dialogue.DialogueSystem>();
            var cv=d?.PublishConversation();
            if (cv!=null && cv.Choices.Count!=0 && step<3)
            {
                var needle=new[]{"without spilling","got all 25",mode=="cancel"?"need time":"I swear it"}[step];
                int choice=cv.Choices.ToList().FindIndex(x=>x.Contains(needle));
                if(choice>=0 || tick%20==0) Console.WriteLine($"CHECK t={tick} step={step} options={string.Join("|",cv.Choices)}");
                if(choice>=0) {
                    ++step;
                    w.Commands.Enqueue(new Meitou.Simulation.Dialogue.DialogueChoice(choice){Tick=w.Tick+1});
                }
            }
            if (tick%20==0 || tick==5)
                Console.WriteLine($"CHECK t={tick} left={Packs(Person(w,player)!.Inventory!).Sum(x=>x.Stack.Quantity)} relations={pop.Relations.Get(Person(w,player)!.Faction,Person(w,broker)!.Faction)} can={d?.CanTalk(w,broker.Slot,player)} line={cv?.Text} gap={System.Numerics.Vector3.Distance(ct.Previous[player.Slot].Position,ct.Previous[broker.Slot].Position)}");
        }
    }
}



