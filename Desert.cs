public sealed partial class Delivery
{
    const string Empire="defaultEmpireFactionSID", Cell="1309-gamedata.base", Scouts="1312-gamedata.base";
    const string Sunrise="Kenshi is so beautiful when the sun is low";
    static bool Skeleton(CharacterCold c)=>c.Animal==null && c.Race is { } race &&
        (race.GroupId=="42903-rebirth.mod" || race.IsRobot);
    static bool CanEscort(World w,PopulationData pop,CharacterId speaker,CharacterId target){
        var leader=Person(w,speaker);
        if(leader is not {IsPlayer:false,InCombat:false,IsImprisoned:false} ||
           leader.Faction!=pop.Relations.Find(People) || Person(w,target) is not {IsPlayer:true} traveller ||
           Skeleton(traveller) || !pop.Relations.IsAlly(traveller.Faction,leader.Faction))return false;
        return w.Squads.Find(leader.SquadId) is {TemplateId:Cell or Scouts,Dead:false,Ai:{Contract:null}} sq &&
            sq.Leader==speaker;
    }

    sealed class Desert(PopulationData pop) : ITickSystem,IModSaveData,IStateHashed,IRelationChangeObserver
    {
        readonly int f=pop.Relations.Find(People), uc=pop.Relations.Find(Empire);
        readonly int site=pop.Sites.FirstOrDefault(x=>x.Record.Id=="96159-Dialogue.mod")?.Index??-1;
        double speakAfter,shoutAfter;
        int sunriseDay=-1,verse,curse;
        static readonly string[] Warnings=[
            "Tin skull! The men who made you are dust. Join them!",
            "A thinking machine! Break its legs before it reaches the well!",
            "Go rust in the Deadlands, you soulless scrap!",
            "The sand took your first empire, machine. It can take you too.",
            "Keep that iron thing away from the children!",
            "You had your age, machine. Give the bones back."
        ];
        static readonly string[] Road=[
            "Walk out of rhythm. Skimmers feel your steps long before they see you.",
            "See the drag marks? A slave slipped his chain here. Cover his tracks.",
            "A windtrap west of here caught three drops last night. Best haul this week.",
            "The old road to Heft is safe if you can afford the samurai. Take the dunes.",
            "I saw a bonedog digging by a dead well. Might be worth a second look."
        ];
        static readonly string[] Sietch=[
            "Sahra still sets a cup out for her brother. At dusk she pours it back.",
            "My mother kept a little jar of soil from the Swamp. Just to smell it when the wind blew.",
            "I caught the barkeep rinsing a cup with rum. Cheaper than water, he says.",
            "Stilgar says we'll plant a tree here one day. I've already picked my spot in the shade.",
            "If the Lisan al-Gaib comes through that door, I hope he knows how to fix a windtrap."
        ];
        static readonly string[] Veterans=[
            "The boy drew his crysknife to show me the edge. His mother made him skin the whole garru with it.",
            "We lost two Fedaykin at Bast. The Empire lost the names of three of its tax collectors.",
            "See that flash on the ridge? Glass. A good scout keeps the sun off the blade.",
            "A samurai once offered me a week's pay for my veil. The dust was in his teeth by noon.",
            "When the Mahdi comes, let him take the first watch like the rest of us."
        ];
        static readonly string[] Kin=[
            "Your water is safe with us. How fares the road?",
            "Sahra spoke for you. There's room by our fire.",
            "When the road gets lonely, ask a patrol leader to walk with you. We can spare a day."
        ];
        public void Hash(ref StateHasher h){
            h.Add(speakAfter);h.Add(shoutAfter);h.Add(sunriseDay);h.Add(verse);h.Add(curse);
        }
        public void Write(System.IO.Stream s){
            var b=new System.IO.BinaryWriter(s);
            b.Write(speakAfter);b.Write(shoutAfter);b.Write(sunriseDay);b.Write(verse);b.Write(curse);
        }
        public void Read(System.IO.Stream s){
            var b=new System.IO.BinaryReader(s);
            speakAfter=b.ReadDouble();shoutAfter=b.ReadDouble();sunriseDay=b.ReadInt32();verse=b.ReadInt32();curse=b.ReadInt32();
        }
        void Oath(World w,int player){
            if(player<0 || f<0 || uc<0 || player==f || player==uc ||
               !pop.Relations.IsAlly(player,f))return;
            float standing=pop.Relations.Get(player,uc);
            if(standing<=-100)return;
            PlayerRelations.Add(w,pop.Relations,player,uc,-100f-standing,
                new RelationCause(RelationCauseType.Dialogue,default),"United Cities");
            if(pop.Relations.Get(player,uc)>-100)pop.Relations.Set(player,uc,-100f);
        }
        public void RelationChanged(World w,in RelationChange change){
            if(change.Faction!=f && change.Towards!=f)return;
            int player=change.Faction==f?change.Towards:change.Faction;
            if(player==pop.PlayerFaction || w.Players.Of(player)!=null)Oath(w,player);
        }
        static bool Ready(World w,CharacterId id,CharacterCold ch)=>
            w.Characters.Previous[id.Slot].Alive && ch.Medical?.Incapacitated!=true &&
            ch.InSomething==HeldState.None && ch.CarriedBy.IsNone && !ch.Kidnapped && !ch.IsImprisoned;
        static bool Speak(DialogueSystem d,World w,CharacterId who,string text){
            if(d.IsInConversation(who)||d.IsSpeaking(who))return false;
            d.Say(w,who,text,4.8f);
#if TEST
            Console.WriteLine($"VOICE {w.Tick} {who} {text}");
#endif
            return true;
        }
        public void Schedule(World w){
            if(f<0 || w.Tick%10!=0)return;
            if(w.Tick%100==0){
                Oath(w,pop.PlayerFaction);
                foreach(var side in w.Players.Factions)
                    if(side.Exists && !side.Dissolved && side.Index!=pop.PlayerFaction)Oath(w,side.Index);
            }
            var d=w.SystemOf<DialogueSystem>();var ag=w.SystemOf<AggroSystem>();
            if(d==null)return;
            var ct=w.Characters;double now=w.GameHours;
            int day=(int)Math.Floor(now/24);
            bool dawn=w.Hour is >=5 and <8 && sunriseDay!=day;
            CharacterId mouth=default; string? words=null; int best=-1;
            for(int i=0;i<ct.HighWater;i++){
                var ch=ct.Cold(i);
                if(ch==null || (ch.Faction!=f && !(dawn && ch.IsPlayer)))continue;
                var me=ct.IdOf(i);
                if(!Ready(w,me,ch))continue;
                if(ch.IsPlayer){
                    if(!dawn || ch.Animal!=null || ch.InCombat)continue;
                    var state=ct.Previous[i];var vel=state.Velocity;
                    if(vel.X*vel.X+vel.Z*vel.Z<.01f)continue;
                    var zone=pop.BiomeGroupAt(new(state.Position.X,state.Position.Z));
                    if(zone is "56111-rebirth.mod" or "63748-rebirth.mod" && Speak(d,w,me,Sunrise)){
                        sunriseDay=day; dawn=false; speakAfter=now+.25;
                    }
                    continue;
                }
                if(ag?.SensesOf(i) is not {} eyes || ch.SquadId<0 || ch.Animal!=null)continue;
                bool traveller=false,kin=false,alert=false;
                foreach(var entry in eyes.Entries){
                    if(!entry.Seen || entry.Target==i)continue;
                    var other=new CharacterId(entry.Target,entry.Generation);
                    if(Person(w,other) is not {} stranger || stranger.Faction==f || !ct.Previous[other.Slot].Alive)continue;
                    if(Skeleton(stranger)){
                        if(stranger.Medical?.Incapacitated==true || !stranger.CarriedBy.IsNone || stranger.IsImprisoned)continue;
                        alert=true;
                        if(now>=shoutAfter && Speak(d,w,me,Warnings[curse%Warnings.Length])){
                            curse++;shoutAfter=now+.32;speakAfter=now+.42;
                        }
                        if(!d.Memory.HasShort(w,ch.SquadId,other,MemoryTag.TempEnemy))
                            d.Memory.Flag(w,ch.SquadId,other,MemoryTag.TempEnemy);
                        if(!ch.InCombat && !d.IsInConversation(me) && w.Tick%30==0){
                            var result=w.GiveOrder(me,TaskType.FocusedMeleeAttack,other,null,default,false);
#if TEST
                            Console.WriteLine($"CHALLENGE {w.Tick} {me} {other} {result.Verdict} {result.Why}");
#endif
                        }
                        break;
                    }
                    if(stranger.IsPlayer && System.Numerics.Vector3.DistanceSquared(ct.Previous[i].Position,
                            ct.Previous[other.Slot].Position)<450*450){
                        traveller=true;kin=pop.Relations.IsAlly(f,stranger.Faction);
                    }
                }
                if(alert || ch.InCombat || ch.RecordId is not (Fighter or Elite) || now<speakAfter ||
                   d.IsSpeaking(me) || d.IsInConversation(me))continue;
                bool home=ch.Ai?.Squad.TemplateId is HQ or Carriers && ch.Ai.Squad.Town==site;
                if(!traveller && (!home || now<speakAfter+.45))continue;
                // Prefer a greeting within sight. Alternate ranks when both are available.
                int priority=(traveller?2:0)+((ch.RecordId==Elite)==(verse%2==1)?1:0);
                if(priority<=best)continue;
                best=priority;
                var bank=kin && verse%4==0?Kin:ch.RecordId==Elite?Veterans:home?Sietch:Road;
                words=bank[verse%bank.Length];mouth=me;
            }
            if(words!=null && now>=speakAfter && Speak(d,w,mouth,words)){
                verse++;speakAfter=now+1.4;
            }
        }
    }
}
