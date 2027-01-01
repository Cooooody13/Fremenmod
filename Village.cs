public sealed partial class Delivery
{
    const string HQ="96160-Dialogue.mod", Jamis="437-Fremen.mod", Carriers="435-Fremen.mod",
                 Guest="436-Fremen.mod", Note="434-Fremen.mod";
    sealed class Village(PopulationData pop) : ITickSystem, IModSaveData, IStateHashed, IIdleSeatFilter, IBedFilter
    {
        readonly int site=pop.Sites.FirstOrDefault(x=>x.Record.Id=="96159-Dialogue.mod")?.Index??-1;
        int flags;
        // Apply the shop transition once. A picked lock stays picked until the next closing time.
        int lastHours;
        void BusinessHours(World w,int faction){
            var sq=w.Squads.All.FirstOrDefault(x=>x.TemplateId==Armoury && x.Town==site && x.Faction==faction);
            if(sq?.HomeBuilding is not {} shop || sq.Dead || shop.InstanceId!="2-Fremen-INGAME" ||
               w.Fixtures.IsDestroyed(shop) || pop.KeepsResidentsOut(w,site,shop.Key) ||
               Person(w,sq.Leader) is not {IsPlayer:false,IsImprisoned:false,Kidnapped:false,InCombat:false,RecordId:Outfitter})return;
            bool open=w.Hour is >=6 and <23;
            int state=open?1:2;
            if(lastHours==state)return;
            var doors=w.Fixtures.OfBuilding(shop.Key).Where(x=>x.Kind==FixtureKind.Door && !x.DoorBroken).ToArray();
            if(doors.Length==0)return;
            w.Fixtures.SetPublic(shop.Key,open);
            w.Fixtures.SetDoorsLocked(shop.Key,!open);
            foreach(var door in doors){
                if(open)FixtureRegistry.OpenDoor(door);
                else FixtureRegistry.CloseDoor(door);
            }
            lastHours=state;
        }
        public void Hash(ref StateHasher h){h.Add(flags);h.Add(lastHours);}
        public void Write(System.IO.Stream s)=>s.WriteByte((byte)(flags|(lastHours<<4)));
        public void Read(System.IO.Stream s){
            int value=Math.Max(0,s.ReadByte()); flags=value&15; lastHours=(value>>4)&3;
        }

        // The native patrol task still owns pathfinding, arrival and combat interruptions.
        void Visit(World w,Squad squad,TownBuilding tower,TownBuilding inn,TownBuilding shop){
            if(w.Hour is <6 or >=9 || w.GameHours*3%1>.5 || squad.Dead || squad.Town!=site)return;
            foreach(var who in squad.Members){
                if(Person(w,who) is not {IsPlayer:false,InCombat:false,IsImprisoned:false,Kidnapped:false,
                    InSomething:HeldState.None,Ai:{Step:TaskType.PatrolTown} ai} ch ||
                    !ch.CarriedBy.IsNone || !w.Characters.Previous[who.Slot].Alive ||
                    ch.RecordId is not (Sahra or Stilgar or Fighter or Elite or Jamis))continue;
                int turn=(int)(w.GameHours*3);
                var room=((turn+who.Slot)%3) switch {0=>tower,1=>inn,_=>shop};
                if(room.SeatCount==0 || w.Fixtures.IsDestroyed(room) || w.Fixtures.AllDoorsLocked(room.Key) ||
                    pop.KeepsResidentsOut(w,site,room.Key))continue;
                var point=room.SeatAt((turn/3+who.Slot*7)%room.SeatCount).Position;
                if(point==default || System.Numerics.Vector3.DistanceSquared(w.Characters.Previous[who.Slot].Position,point)<25*25)continue;
                ai.Target=point;
#if TEST
                if(w.Tick%100==0 && ch.RecordId is Sahra or Stilgar or Jamis)
                    Console.WriteLine($"VISIT {w.Tick} {ch.Name} {room.Key} {point}");
#endif
            }
        }
        public bool Allows(World w,in BedAsk ask){
            if(!ask.Allowed || site<0 || Person(w,ask.Sleeper) is not {IsPlayer:false,Ai:{} ai} ||
               ai.Squad.Town!=site)return ask.Allowed;
            if(ask.Building=="35.19:2-Dialogue-INGAME" && ai.Squad.TemplateId is HQ or Guest or Carriers){
                // Keep the first two tower beds available to the two quest characters.
                if(ask.Bed.EndsWith("@bed0",StringComparison.Ordinal))return Person(w,ask.Sleeper)?.RecordId==Stilgar;
                if(ask.Bed.EndsWith("@bed1",StringComparison.Ordinal))return Person(w,ask.Sleeper)?.RecordId==Sahra;
            }
            return ai.Squad.TemplateId switch{
                HQ or Guest or Carriers=>ask.Building is "35.19:2-Dialogue-INGAME" or "35.19:1-Fremen-INGAME",
                Armoury=>ask.Building=="35.19:2-Fremen-INGAME",
                _=>true
            };
        }
        public bool Allows(World w,in IdleSeatAsk ask){
            if(!ask.Allowed || site<0 || Person(w,ask.Character) is not {IsPlayer:false,Ai:{} ai} ||
               ai.Squad.Town!=site || ai.Squad.TemplateId is not (HQ or Guest or Carriers))return ask.Allowed;
            // Shift the preferred public seating area during the day. Never use the closed shop.
            if(ask.Building=="35.19:2-Fremen-INGAME" && w.Hour is <6 or >=22)return false;
            if(w.Hour is <9 or >=21)return true;
            int slot=ask.Character.Slot;
            bool bar=(slot+(w.Hour-9)/4)%2==0;
            return ask.Building==(bar?"35.19:1-Fremen-INGAME":"35.19:2-Dialogue-INGAME");
        }
        public void Schedule(World w){
            if(site<0 || w.Tick%20!=0 || w.SystemOf<PopulationSystem>() is not {} ps ||
               ps.StatusOf(site)!=SiteStatus.Loaded)return;
            var town=pop.Sites[site];
            int faction=pop.Relations.Find(People);
            if(faction<0 || town.Replacement!=null || !string.IsNullOrEmpty(town.UnknownReplacement) || pop.FactionOfSite(site)!=faction)return;
            BusinessHours(w,faction);
            var tower=town.Buildings.FirstOrDefault(b=>b.InstanceId=="2-Dialogue-INGAME");
            var inn=town.Buildings.FirstOrDefault(b=>b.InstanceId=="1-Fremen-INGAME");
            if(tower==null || tower.OwnerFactionId is not ("nofac" or People) || pop.KeepsResidentsOut(w,site,tower.Key))return;
            var garrison=w.Squads.All.FirstOrDefault(x=>x.TemplateId==HQ && x.Town==site && x.Faction==faction && !x.Dead);
            if(garrison?.HomeBuilding?.Key!=tower.Key || w.Fixtures.IsDestroyed(tower))return;
            if((flags&12)!=12 && garrison.HomeFilled) StockTower(w,tower,faction);
            if(inn==null || inn.OwnerFactionId!=People || pop.KeepsResidentsOut(w,site,inn.Key))return;
            var shop=town.Buildings.FirstOrDefault(b=>b.InstanceId=="2-Fremen-INGAME");
            if(shop!=null)Visit(w,garrison,tower,inn,shop);
            for(int j=0;j<2;j++){
                var template=j==0?Carriers:Guest;
                var home=j==0?inn:tower;
                int flag=1<<j;
                var sq=w.Squads.All.FirstOrDefault(x=>x.TemplateId==template);
                if(sq==null && (flags&flag)==0){
                    if(w.Platoons.All.Any(p=>p.TemplateId==template) || (j==1 && w.Uniques.Find(Jamis)!=null)){
                        flags|=flag; continue;
                    }
                    int id=ps.SpawnPlatoon(w,faction,template,site,new(home.Position.X,home.Position.Z),10,45,0);
                    if(id<0)continue;
                    flags|=flag;
                    sq=w.Squads.All.FirstOrDefault(x=>x.TemplateId==template);
                }
                if(sq==null) continue;
                flags|=flag;
                if(sq.Dead || sq.Town!=site || sq.Faction!=faction || sq.Ai is not {} board)continue;
                // Guests use beds here, without taking possession of either house or its stock.
                if(shop!=null)Visit(w,sq,tower,inn,shop);
                if(board.OwnHome!=home){ board.OwnHome=home; board.Home=home; }
            }
        }
        void StockTower(World w,TownBuilding tower,int faction){
            var boxes=w.Fixtures.OfBuilding(tower.Key).Where(f=>f.Owner==faction && f.Contents!=null &&
                f.Kind==FixtureKind.Container && (f.RecordId is "3462-otto.mod" or
                "1459-gamedata.base" or "879-gamedata.base" or "3464-otto.mod")).OrderBy(f=>f.Id,StringComparer.Ordinal).ToArray();
            if(boxes.Length==0)return;
            bool Add(Fixture f,ItemInstance? item){
                if(item==null || !f.Contents!.Add(item,false))return false;
                w.Fixtures.Touch(f);
#if TEST
                Console.WriteLine($"CACHE {f.Id} locked={f.Lock?.EffectivelyLocked==true} {item.Record} {item.Level} {item.Quality}");
#endif
                return true;
            }
            if((flags&8)==0 && (boxes.Any(f=>f.Contents!.Items.Any(i=>i.Record==Note)) ||
                boxes.OrderBy(f=>f.Lock?.EffectivelyLocked==true).Any(f=>Add(f,pop.Items.Create(Note,1,1f)))))flags|=8;
            if((flags&4)!=0)return;
            string[] kit=SandKit.All(id=>pop.Items.Db.Find(id)!=null)?SandKit:
                ["45556-changes_otto.mod","2151-gamedata.base","2159-gamedata.base"];
            // Give the existing upstairs rack a worn set. Never evict an existing item.
            var rack=w.Fixtures.OfBuilding(tower.Key).FirstOrDefault(f=>f.Owner==faction &&
                f.RecordId=="3465-otto.mod" && f.Contents!=null);
            if(rack!=null)Add(rack,pop.Items.Create(kit[0],1,20f));
            if(rack!=null && WeaponGrades.TryResolve(pop.Items.Db,Id(303),Id(203),out var edge) &&
                pop.Items.Create(Id(103),1,1f) is {} display){
                WeaponGrades.Apply(display,edge); Add(rack,display);
            }
            int high=0,low=0;
            foreach(var box in boxes){
                bool secure=box.Lock?.EffectivelyLocked==true;
                int k=secure?high++:low++;
                int i=secure?8+k%4:1+k%4;
                if(WeaponGrades.TryResolve(pop.Items.Db,Id(300+i),Id(200+i),out var grade) &&
                    pop.Items.Create(Id(100+i),1,1f) is {} knife){
                    WeaponGrades.Apply(knife,grade); Add(box,knife);
                }
                Add(box,pop.Items.Create(kit[k%kit.Length],1,secure?80f:20f));
            }
            flags|=4;
        }
    }
}
