public sealed partial class Delivery
{
    const string Chani="360-Fremen.mod", Watch="361-Fremen.mod", Occupied="379-Fremen.mod", Legacy="364-Fremen.mod";
    const string Sietch="96159-Dialogue.mod";
    const string Canteen="375-Fremen.mod", Command="376-Fremen.mod", Barracks="377-Fremen.mod";
    sealed class Succession(PopulationData pop,ModWorldState dispersed,bool kuo) : ITickSystem,IModSaveData,IStateHashed,IGoodsTakenObserver
    {
        readonly int site=pop.Sites.FirstOrDefault(x=>x.Record.Id==Sietch)?.Index??-1;
        // ApplyTownVersion normally skips the engine's ownership checks.
        // Run its normal (non-forced) preflight. If unavailable, leave the town alone.
        static readonly System.Reflection.MethodInfo? canSwitch=typeof(PopulationSystem).GetMethod(
            "Switchable",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic|
            System.Reflection.BindingFlags.Public,null,[typeof(World),typeof(int),typeof(bool)],null);
        bool crowned,fallen,appointed;
        public void Hash(ref StateHasher h){h.Add(crowned);h.Add(fallen);h.Add(appointed);}
        public void Write(System.IO.Stream s){s.WriteByte((byte)((crowned?1:0)|(fallen?2:0)|(appointed?4:0)));}
        public void Read(System.IO.Stream s){int flags=s.ReadByte();crowned=flags>=0&&(flags&1)!=0;fallen=flags>=0&&(flags&2)!=0;appointed=flags>=0&&(flags&4)!=0;}
        static bool Local(Squad sq)=>sq.TemplateId is HQ or Watch or Bar or Armoury or Guest or Carriers;
        static bool Able(World w,CharacterId id,int faction)=>
            Person(w,id) is {IsPlayer:false,Animal:null,IsImprisoned:false,Kidnapped:false} c &&
            c.Faction==faction && c.Medical?.Incapacitated!=true && c.CarriedBy.IsNone && w.Characters.Previous[id.Slot].Alive;
        static bool Sees(World w,CharacterId id,CharacterId target){
            if(w.SystemOf<AggroSystem>()?.SensesOf(id.Slot) is not {} eyes)return false;
            foreach(var e in eyes.Entries)if(e.Seen && e.Target==target.Slot && e.Generation==target.Generation)return true;
            return false;
        }
        bool Near(World w,CharacterId id)=>site>=0 && pop.TownAt(w.Characters.Previous[id.Slot].Position)==site;
        public void GoodsTaken(World w,in GoodsTaken take){
            int f=pop.Relations.Find(People);
            if(f<0 || take.OwnerFaction!=f || site<0 || pop.FactionOfSite(site)!=f ||
               Person(w,take.Taker) is not {IsPlayer:true} || !Near(w,take.Taker))return;
            if(take.Caught || (take.Units>0 && (!string.IsNullOrEmpty(take.Site) || Person(w,take.Owner)?.Faction==f)))
                SoundAlarm(w,take.Taker,f,take.Caught,"Thief! Bar the doors!");
        }
        void SoundAlarm(World w,CharacterId target,int f,bool reported,string line){
            if(w.SystemOf<DialogueSystem>() is not {} d)return;
            var ct=w.Characters;var pos=ct.Previous[target.Slot].Position;
            var guards=new List<CharacterId>();
            foreach(var sq in w.Squads.All){
                if(sq.Dead || sq.Faction!=f || sq.Town!=site || !Local(sq))continue;
                foreach(var id in sq.Members){
                    if(id==target || !Able(w,id,f))continue;
                    var gap=System.Numerics.Vector3.DistanceSquared(ct.Previous[id.Slot].Position,pos);
                    if(gap>450*450)continue;
                    guards.Add(id);
                    if(!reported && gap<210*210 && Sees(w,id,target))reported=true;
                }
            }
            if(!reported)return;
            bool spoke=false,ordered=false;
            foreach(var id in guards){
                var c=Person(w,id)!;
                bool recent=d.Memory.HasShort(w,c.SquadId,target,MemoryTag.TempEnemy);
                if(!recent)d.Memory.Flag(w,c.SquadId,target,MemoryTag.TempEnemy);
                if(!spoke && !recent && !d.IsSpeaking(id) && !d.IsInConversation(id)){
                    d.Say(w,id,line,4f);spoke=true;
                }
                if(!ordered && !c.InCombat && !d.IsInConversation(id) && (!recent || w.Tick%40==0))
                    ordered=w.GiveOrder(id,TaskType.FocusedMeleeAttack,target,null,default,false).CanRun;
            }
        }
        void WatchCrime(World w,int faction){
            var ct=w.Characters;
            for(int i=0;i<ct.HighWater;i++){
                if(ct.Cold(i) is not {IsPlayer:true} c || !ct.Previous[i].Alive || c.Medical?.Incapacitated==true)continue;
                var me=ct.IdOf(i);
                if(!Near(w,me))continue;
                if(!c.Carrying.IsNone && Person(w,c.Carrying) is {IsPlayer:false} victim &&
                   victim.Faction==faction && (victim.RecordId is Stilgar or Chani || victim.Kidnapped || c.Kidnapping))
                    SoundAlarm(w,me,faction,false,"Put them down! Fedaykin, cut off the road!");
                else if(c.Pending is {} p && p.VictimFaction==faction &&
                    p.Code is CrimeCode.Theft or CrimeCode.Burglary or CrimeCode.Looting or CrimeCode.Kidnapping or CrimeCode.Assault or CrimeCode.Murder)
                    SoundAlarm(w,me,faction,p.Witnessed||p.Booked,"To the tower! We have trouble!");
            }
        }
        void Secure(World w,int uc){
            var ct=w.Characters;
            int f=pop.Relations.Find(People);
            var survivors=new List<CharacterId>();
            foreach(var sq in w.Squads.All){
                if(!Local(sq)||sq.Faction!=f||sq.Town!=site)continue;
                foreach(var id in sq.Members)
                    if(Person(w,id) is {IsPlayer:false,IsImprisoned:false} ch && ch.Faction==f &&
                       ch.CarriedBy.IsNone && ct.Previous[id.Slot].Alive && ch.Medical?.Dead!=true && Near(w,id))survivors.Add(id);
            }
            if(survivors.Count==0 || w.SystemOf<DialogueSystem>() is not {} d)return;
            foreach(var sq in w.Squads.All){
                if(sq.Town!=site || sq.Faction!=uc || sq.TemplateId is not (Command or Barracks))continue;
                foreach(var id in sq.Members){
                    if(!Able(w,id,uc))continue;
                    var at=ct.Previous[id.Slot].Position;
                    float nearest=450*450;var enemy=CharacterId.None;
                    foreach(var target in survivors){
                        if(Person(w,target)?.Medical is not {} body || body.Dead)continue;
                        float gap=System.Numerics.Vector3.DistanceSquared(at,ct.Previous[target.Slot].Position);
                        if(gap>=nearest || !Sees(w,id,target))continue;
                        if(body.Incapacitated){
                            if(gap<14*14){
                                body.Kill(null);
                                Meitou.Simulation.Bodies.Deaths.Report(w,target,id,Meitou.Simulation.Bodies.DeathSite.Execution);
                            }
                            continue;
                        }
                        nearest=gap;enemy=target;
                    }
                    if(enemy.IsNone)continue;
                    if(!d.Memory.HasShort(w,sq.Id,enemy,MemoryTag.TempEnemy))d.Memory.Flag(w,sq.Id,enemy,MemoryTag.TempEnemy);
                    if(!Person(w,id)!.InCombat)w.GiveOrder(id,TaskType.FocusedMeleeAttack,enemy,null,default,false);
                }
            }
        }
        public void Schedule(World w){
            if(site<0 || (w.Tick>1 && w.Tick%20!=0) || w.SystemOf<PopulationSystem>() is not {} ps)return;
            var town=pop.Sites[site];
            bool occupying=town.Replacement?.Id is Occupied or Legacy && pop.FactionOfSite(site)==pop.Relations.Find(Empire);
            if(dispersed.Value(w)!=occupying)dispersed.Set(w,occupying);
            if(occupying){
                fallen=true;
                if(town.Replacement?.Id==Legacy && !kuo && !w.NoTakeovers && !ps.OverridePending(site) &&
                   w.Uniques.StateOf(Stilgar)==UniqueState.Dead && w.Uniques.StateOf(Chani)==UniqueState.Dead &&
                   canSwitch?.Invoke(ps,[w,site,false]) is true)ps.ApplyTownVersion(w,site,Occupied);
                if(ps.StatusOf(site)==SiteStatus.Loaded)Secure(w,pop.Relations.Find(Empire));
                return;
            }
            if(fallen || town.Replacement!=null || !string.IsNullOrEmpty(town.UnknownReplacement))return;
            int faction=pop.Relations.Find(People);
            if(faction<0 || pop.FactionOfSite(site)!=faction)return;
            if(ps.StatusOf(site)==SiteStatus.Loaded)WatchCrime(w,faction);
            bool gone=w.Uniques.StateOf(Stilgar)==UniqueState.Dead;
            if(w.Uniques.StateOf(Chani)==UniqueState.Dead){
                if(!gone || kuo)return;
                if(w.NoTakeovers || w.Tick%100!=0 || ps.StatusOf(site)!=SiteStatus.Unloaded ||
                   ps.OverridePending(site) || !ps.States.IsTrue(Id(362)) ||
                   canSwitch?.Invoke(ps,[w,site,false]) is not true)return;
                // Never preempt a qualifying native or third-party override.
                if(town.Record.OverrideTown.Count!=0)return;
                if(!ps.ApplyTownVersion(w,site,Occupied))return;
                fallen=true;
                dispersed.Set(w,true);
                w.Post("Samurai hold Sietch Tabr. Only scattered Fedaykin remain on the desert roads.");
                return;
            }
            if(ps.StatusOf(site)!=SiteStatus.Loaded)return;
            var tower=town.Buildings.FirstOrDefault(b=>b.InstanceId=="2-Dialogue-INGAME");
            if(tower==null || tower.OwnerFactionId is not ("nofac" or People) ||
               w.Fixtures.IsDestroyed(tower) || pop.KeepsResidentsOut(w,site,tower.Key))return;
            var sq=w.Squads.All.FirstOrDefault(x=>x.TemplateId==Watch && x.Town==site);
            if(sq==null){
                if(appointed || crowned || w.Uniques.Find(Chani)!=null || w.Platoons.All.Any(p=>p.TemplateId==Watch))return;
                int id=ps.SpawnPlatoon(w,faction,Watch,site,new(tower.Position.X,tower.Position.Z),10,45,0);
                if(id<0)return;
                appointed=true;
                return;
            }
            appointed=true;
            if(gone && !crowned){
                crowned=true;
                w.Post("Stilgar is dead. Chani has taken command of the Fedaykin at Sietch Tabr.");
            }
            if(!sq.Dead && sq.Faction==faction && sq.Ai is {} ai && ai.OwnHome!=tower){
                ai.OwnHome=tower;ai.Home=tower;
            }
        }
    }
}
