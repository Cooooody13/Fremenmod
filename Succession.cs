public sealed partial class Delivery
{
    const string Chani="360-Fremen.mod", Watch="361-Fremen.mod", Occupied="364-Fremen.mod";
    const string Sietch="96159-Dialogue.mod";
    sealed class Succession(PopulationData pop,ModWorldState dispersed,bool kuo) : ITickSystem,IModSaveData,IStateHashed
    {
        readonly int site=pop.Sites.FirstOrDefault(x=>x.Record.Id==Sietch)?.Index??-1;
        // ApplyTownVersion normally skips the engine's ownership checks.
        // Run its normal (non-forced) preflight. If unavailable, leave the town alone.
        static readonly System.Reflection.MethodInfo? canSwitch=typeof(PopulationSystem).GetMethod(
            "Switchable",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic|
            System.Reflection.BindingFlags.Public,null,[typeof(World),typeof(int),typeof(bool)],null);
        bool crowned,fallen;
        public void Hash(ref StateHasher h){h.Add(crowned);h.Add(fallen);}
        public void Write(System.IO.Stream s){s.WriteByte((byte)((crowned?1:0)|(fallen?2:0)));}
        public void Read(System.IO.Stream s){int flags=s.ReadByte();crowned=flags>=0&&(flags&1)!=0;fallen=flags>=0&&(flags&2)!=0;}
        public void Schedule(World w){
            if(site<0 || (w.Tick>1 && w.Tick%20!=0) || w.SystemOf<PopulationSystem>() is not {} ps)return;
            var town=pop.Sites[site];
            bool occupying=town.Replacement?.Id==Occupied && pop.FactionOfSite(site)==pop.Relations.Find(Empire);
            if(dispersed.Value(w)!=occupying)dispersed.Set(w,occupying);
            if(occupying){fallen=true;return;}
            if(fallen || kuo || town.Replacement!=null || !string.IsNullOrEmpty(town.UnknownReplacement) ||
                w.Uniques.StateOf(Stilgar)!=UniqueState.Dead)return;
            int faction=pop.Relations.Find(People);
            if(faction<0 || pop.FactionOfSite(site)!=faction)return;
            if(w.Uniques.StateOf(Chani)==UniqueState.Dead){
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
                if(crowned || w.Uniques.Find(Chani)!=null || w.Platoons.All.Any(p=>p.TemplateId==Watch))return;
                int id=ps.SpawnPlatoon(w,faction,Watch,site,new(tower.Position.X,tower.Position.Z),10,45,0);
                if(id<0)return;
                crowned=true;
                w.Post("Stilgar is dead. Chani has taken command of the Fedaykin at Sietch Tabr.");
                return;
            }
            crowned=true;
            if(!sq.Dead && sq.Faction==faction && sq.Ai is {} ai && ai.OwnHome!=tower){
                ai.OwnHome=tower;ai.Home=tower;
            }
        }
    }
}
