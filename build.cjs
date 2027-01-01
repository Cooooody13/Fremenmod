
'use strict'
const fs = require('node:fs')
const assert = require('node:assert/strict')
const path = require('node:path')
const dest = path.join(__dirname, 'Fremen')
const sid = n => n + '-Fremen.mod'
const base = n => n + '-gamedata.base'
const dlg = n => n + '-Dialogue.mod'
const faction = base(1085), sahra = sid(1), alliance = sid(2)
const records = []
function record(type,id,name,flags,fields={},refs={}) {
  const row = {type,id,name,flags,fields,refs}
  records.push(row)
  return row
}
const targets = [
  [97166,51713,'Lord Nagata','Sho-Battai'],
  [97165,51712,'Lord Inaba','Stoat'],
  [97167,51709,'Lord Ohta','Heft'],
  [97168,51710,'Lady Sanda','Bark'],
  [97169,51711,'Lord Yoshinaga','Heng'],
  [97172,51649,'Lady Tsugi','Brink']
]

record(10,faction,'Fremen',3,{'nitoryu dual wielder':true})
record(1,base(511),'Fremen',3)
record(1,base(1310),'Fedaykin',3)
record(1,dlg(51676),'Stilgar',3)
record(4,'96354-__Southern hive.mod','WANTED: Stilgar',3,{
  description:"Stilgar, Scorchlander. Leader of the Fremen of the Great Desert.\n\nLast seen near Sietch Tabr. Anyone following her tracks is advised to check their own.\n\nUnited Cities bounty — 10,000 cats."
})
record(13,dlg(96159),'Sietch Tabr',3,{'is public':true,'no-foliage range':375},
  {'trade culture':[[sid(430)]],residents:[[sid(402),1,3],[sid(403),1,4]]})
record(110,dlg(96689),'Stilgar is alive',3)
for(const tavern of [true,false]){
  const keeper=sid(tavern?400:401)
  record(1,keeper,tavern?'Fremen Barkeep':'Fremen Outfitter',0,{
    named:false,unique:false,'female chance':50,'combat stats':27,'stealth stats':36,'armour grade':2,
    'faction importance':.4,'is trader':true,'NPC class':3,'wears uniform':true
  },{
    race:[['18019-gamedata.base',100]],'dialogue package':[[sid(tavern?410:411),0,100]],
    clothing:[[base(2151),1,100],[base(2159),1,100],['45556-changes_otto.mod',1,100]],
    weapons:[[sid(105),2,1,100]],'weapon level':[[sid(305),100]],inventory:[[base(209),1]]
  })
  record(52,sid(tavern?402:403),tavern?'The Last Drop':'Sietch Outfitters',0,{
    'building designation':tavern?3:0,'building name':tavern?'The Last Drop':'Sietch Outfitters',
    'layout interior':tavern?'Bar':'General Shop','layout exterior':tavern?'Bar Sign':'Cloth Sign',
    'is trader':true,'dont multiply':true,'initial door state':1,'public day':true,'public night':tavern,
    'sell home':false,'buy mult':1,'public beds':tavern,'bed usage cost':50,'force speed':3,
    'vendor money':25000,'buys illegal':true,'buys stolen':true,
    'vendors fill total amount':tavern?120:48,'vendors refresh time':24
  },{
    faction:[[faction]],leader:[[keeper,1]],'AI packages':[[tavern?base(3108):sid(431),0,100]],
    'building dislike':[['4104-D-TwoStorey.mod'],[tavern?'3384-TwoStorey.mod':base(727)]],
    vendors:tavern?[[base(1973),100],[dlg(58057),5],[sid(405),16]]:[[sid(404),100],[sid(406),20]]
  })
}
// United Cities prices without their exclusions. Water is a local trade good.
record(104,sid(430),'Sietch Tabr market',0,{}, {'trade prices':[
  ['43316-rebirth.mod',400],[base(1230),1200],[base(1965),400],['42310-changes_otto.mod',150],
  [base(1914),600],['12617-nodes_otto.mod',600]
]})
const aid=[[base(2825),0,24],[base(12607),0,24],[base(1360),0,24]]
function routine(n,title,leaders,others=[],shop=false){
  record(72,sid(n),title,0,{'clears existing jobs':false,'signal func':shop?2:0,'unloaded func':4},
    {'inherits from':[['42899-rebirth.mod']],'Leader AI Goals':[...aid,...leaders],'Squad AI Goals':[...aid,...others]})
}
routine(431,'Sietch | Outfitter 06-23',[[base(1170),6,23,80],[base(3103),23,6,100],
  [base(3104),6,23],[base(3105),23,6,100]],[],true)
const rest=[[base(2826),0,24],[base(3105),23,6,100],[base(965),6,9,65],
  ['96454-rebirth.mod',9,21,80],[base(1136),21,23,65]]
routine(432,'Sietch | Water carriers',rest,[...rest,[base(957),0,24]])
routine(433,'Sietch | Tower watch',rest,[...rest,[base(957),0,24],[base(12609),0,24,10],
  [base(1188),20,22,20],[base(2891),20,22,15]])
record(4,sid(434),'A scrap from the cistern ledger',0,{
  'auto icon image':false,artifact:false,charges:1,'food crop':false,'ground mesh':'','has collision':true,
  icon:'.\\data\\items\\icons\\Letter.png','icon offset H':0,'icon offset V':-8,'icon offset yaw':90,'icon zoom':2.7,
  'inventory footprint height':1,'inventory footprint width':1,'inventory sound':18,'item function':13,
  mesh:'.\\data\\items\\meshes\\Item_Parchment.mesh',persistent:0,'physics file':'.\\data\\items\\meshes\\Item_Generic.xml',
  quality:1,slot:7,stackable:1,'trade item':false,value:0,'weight kg':0,
  description:"Well Three. Six measures drawn. Five returned.\n\nIn the margin, in a child's hand:\n\nHow will we know the Mahdi?\n\nBelow it, in faded ink:\n\nWhen a stranger knows the names of our dead wells, listen. The Lisan al-Gaib will ask us to dig where the salt is thickest. On that day, little one, we shall need a word for rain."
})
// Additional residents are placed once by Meitou, including in an already visited town.
for(const lone of [false,true]){
  record(52,sid(lone?436:435),lone?'Jamis | Sietch Tabr':'Fremen water carriers',0,{
    'dont multiply':true,'force speed':3,'public day':true,'public night':true,'sell home':false,
    'building designation':0,'is trader':false,'initial door state':1
  },{faction:[[faction]],leader:[[lone?sid(437):base(1310),1]],'AI packages':[[sid(432),0,100]],
    ...(lone?{}:{squad:[[base(511),3,3],[base(1310),1,1]]})})
}
record(1,sid(437),'Jamis',0,{
  unique:true,named:false,'female chance':0,body:'.\\mods\\Fremen\\Jamis.bod2','combat stats':21,'stealth stats':25,'unarmed stats':14,
  'ranged stats':12,'stats randomise':2,'armour grade':1,'NPC class':8,'faction importance':0,'wears uniform':false
},{race:[['18019-gamedata.base',100]],'dialogue package':[[sid(438),0,100]],
  clothing:[[base(2151),1,100],[base(2159),1,100]],
  weapons:[[sid(107),2,1,100]],'weapon level':[[sid(307),100]],inventory:[[base(209),1]]})
// The UC big bar uses Bar and the Traders Guild bounty posters.
record(49,sid(405),'The Last Drop | Provisions',0,{'items count':15},
  {items:[[base(1230),50],[base(1914),120],[base(209),80],[base(515),30],[base(1435),20]]})
record(49,sid(406),'Sietch Outfitters | Crysknives',0,{'items count':6},{
  weapons:[[sid(105),100]],'weapon manufacturers':[[sid(305),100]]
})
// The data phase replaces this base-game fallback when Rust and Thread is loaded.
record(49,sid(404),'Sietch stock',0,{'items count':36},{clothing:[[base(2151),100],[base(2159),100],['45556-changes_otto.mod',100]]})
record(52,dlg(96160),'Sand ninja HQ',1,{
  'public day':true,'public night':true,'initial door state':1
},{squad:[[sahra,1,0]]})
record(1,sahra,'Sahra',0,{
  unique:true,named:false,'female chance':100,'combat stats':43,'stealth stats':56,
  'unarmed stats':26,'ranged stats':25,'faction importance':1.0,'armour grade':2,
  'NPC class':8,'wears uniform':true
},{
  race:[['18019-gamedata.base',100]],'dialogue package':[[dlg(96161)]],
  clothing:[[base(2151),1,100],[base(2159),1,100],['18917-gamedata.base',1,100],
    ['45556-changes_otto.mod',1,100]],
  weapons:[[sid(107),2,1,100]],'weapon level':[[sid(307),100]],inventory:[[base(209),2]]
})
record(110,alliance,'Fremen | The Water Oath',0,{'player involvement':false},{'player ally':[[faction,1]]})
record(93,dlg(96688),'Sand ninja standard raid',1,{'display name':'Fremen Raid'},{'world state':[[alliance,0]]})

record(73,dlg(96161),'Sand ninja tower',1,{}, {dialogs:[[sid(3),1],[sid(4),1]]})
const chance = {'chance permanent':100,'chance temporary':100,'repetition limit':0,'score bonus':0,'target is type':0}
// A successor commands her own guard. The original HQ and its roster survive.
record(1,sid(360),'Chani',0,{
  unique:true,named:false,'female chance':100,'combat stats':60,'stealth stats':60,
  'unarmed stats':30,'ranged stats':38,'armour grade':3,'NPC class':8,
  'faction importance':1,'wears uniform':true
},{race:[[base(18019),100]],'dialogue package':[[sid(365),0,100]],
  clothing:[[base(2151),1,100],[base(2159),1,100],[base(18917),1,100],['45556-changes_otto.mod',1,100]],
  weapons:[[sid(113),2,1,100]],'weapon level':[[sid(313),100]],inventory:[[base(209),2]]})
record(52,sid(361),'Sietch Tabr | Fedaykin command',0,{
  'dont multiply':true,'force speed':3,'public day':true,'public night':true,
  'sell home':false,'initial door state':1,regenerates:false
},{faction:[[faction]],leader:[[sid(360),1]],squad:[[base(1310),2,2]],'AI packages':[[sid(433),0,100]]})
record(110,sid(362),'Sietch Tabr | Both commanders dead',0,{'player involvement':false},
  {'NPC is':[[dlg(51676),0],[sid(360),0]]})
// In Meitou the patrol condition is set only when the occupation takes effect.
record(110,sid(363),'Sietch Tabr | Patrols dispersed',0,{'player involvement':false},
  {'NPC is':[[dlg(51676),0],[sid(360),0]]})
record(52,base(1309),'Sand ninja cell',1,{}, {'world state':[[sid(363),0]]})
// No public override link. Other war mods enumerate such links as unconditional
// conquest candidates even if both leaders are alive.
record(13,sid(364),'Sietch Tabr',0,{
  'is public':true,'residents override':true,'town radius mult':1,'size radius':350,
  'no-foliage range':375,type:9
},{'world state':[[sid(362),1]],faction:[['defaultEmpireFactionSID']],
  residents:[['54289-rebirth.mod',1,2]]})
// A distinct id lets Meitou rebuild only the old occupation when the area unloads.
record(13,sid(379),'Sietch Tabr',0,{
  'is public':true,'residents override':true,'town radius mult':1,'size radius':350,
  'no-foliage range':375,type:6
},{'world state':[[sid(362),1]],faction:[['defaultEmpireFactionSID']],
  residents:[[sid(375),1,3],[sid(376),1,2],[sid(377),1,4]]})
// Dedicated assignments leave the Empire's other towns and vendors intact.
record(73,sid(380),'Garrison canteen',0,{}, {dialogs:[[sid(381),1]],inheritsFrom:[[base(2794),0,100]]})
record(18,sid(381),'Garrison canteen | Trade',0,{...chance,'score bonus':45,monologue:false,locked:false,
  'one at a time':false,'for enemies':false,tag:'Fremen'}, {lines:[[sid(382)]]})
line(382,0,"The captain gets the first pot. After that, anyone with cats can eat here.",[383,384])
line(383,1,"What are you serving?",[],{effects:[['183-gamedata.quack'],[base(3153)]]})
line(384,1,"Just resting my feet.")
record(52,sid(375),'Sietch Tabr | UC canteen',0,{
  'building designation':3,'layout interior':'Bar','layout exterior':'Bar Sign',
  'is trader':true,'dont multiply':true,'initial door state':1,'public day':true,'public night':true,
  'sell home':false,'buy mult':1,'public beds':true,'bed usage cost':150,'force speed':3,
  'vendor money':25000,'vendors fill total amount':130,'vendors refresh time':24
},{faction:[['defaultEmpireFactionSID']],leader:[[base(1187),1]],'dialog leader':[[sid(380),0,100]],squad:[[base(1189),2,3]],
  'AI packages':[[base(3108),0,100]],'building dislike':[['4104-D-TwoStorey.mod'],['3384-TwoStorey.mod']],
  vendors:[[base(1973),100],[dlg(58057),5]]})
for(const tower of [true,false]){
  record(52,sid(tower?376:377),tower?'Samurai command post':'Samurai barracks',0,{
    'building designation':tower?2:0,'layout interior':tower?'Barracks':'General Shop','layout exterior':'banners',
    'building name':tower?'Samurai command post':'Samurai barracks','initial door state':1,
    'dont multiply':true,'public day':false,'public night':false,'sell home':false,
    'force speed':3,'vendors fill total amount':30,'vendors refresh time':72
  },{faction:[['defaultEmpireFactionSID']],leader:[[tower?base(2161):'54293-rebirth.mod',1]],
    squad:[['54290-rebirth.mod',tower?7:9,tower?7:9],[base(2160),2,2]],
    'AI packages':[['51420-rebirth.mod',0,100]],'dialog leader':[[dlg(9831)]],'dialog squad':[[dlg(9831)]],
    'building dislike':[[base(727)],[tower?'3384-TwoStorey.mod':'4104-D-TwoStorey.mod']],
    vendors:[['vendArmor',100],[base(1027),100],[base(1973),600]]})
}
record(110,sid(371),'Death of Stilgar',0,{'player involvement':false},{'NPC is':[[dlg(51676),0]]})
record(73,sid(365),'Chani | Fedaykin',0,{}, {dialogs:[[sid(366),1],[sid(372),1]]})
record(18,sid(372),'The right hand',0,{...chance,'score bonus':45,monologue:false,locked:false,
  'one at a time':false,'for enemies':false,tag:'Fremen'}, {'is character':[[sid(360),1]],'world state':[[sid(371),0]],lines:[[sid(373)]]})
line(373,0,"Stilgar asks how many blades we can spare. I ask how many men we can afford to lose. That's why we sit on opposite sides of the same table.",[374,369])
line(374,1,"Who keeps the count?",[378])
line(378,0,"I do. See those marks on the doorpost? One for each watch that came home. I can tell you the names behind every gap.")
record(18,sid(366),'The watch changes',0,{...chance,'score bonus':45,monologue:false,locked:false,
  'one at a time':false,'for enemies':false,tag:'Fremen'}, {'is character':[[sid(360),1]],'world state':[[sid(371),1]],lines:[[sid(367)]]})
line(367,0,"Stilgar kept the count on this doorpost. One notch for every watch that came home. Tonight I make the cut.",[368,369])
line(368,1,"Who holds the tower now?",[370])
line(369,1,"May the next watch come home whole.")
line(370,0,"I do. The Fedaykin have the stairs. Sahra has the keys to the cistern. If you see a samurai out on the flats, count the men behind him.")
function root(n,name,ally,first) {
  return record(18,sid(n),name,0,{...chance,'score bonus':30,monologue:false,locked:false,
    'one at a time':false,'for enemies':false,tag:'Fremen'},{
    'is character':[[sahra,1]],'world state':[[alliance,ally]],lines:[[sid(first)]]
  })
}
root(3,'Fremen | The Price of Water',0,10)
root(4,'Fremen | Return to the Sietch',1,30)
function line(n,speaker,text0,next=[],extra={}) {
  const refs = {...extra}
  if(next.length) refs.lines=next.map(k=>[sid(k)])
  record(19,sid(n),'DIALOGUE_LINE',0,{...chance,speaker,text0},refs)
}
for(const [i,title,intro,choice] of [
  [0,'The Last Drop',"Leave the cup on the counter when you're done. I can buy another cup. It's the drops inside I want back.","What are you serving?"],
  [1,'Sietch Outfitters',"See the stitching on the inside of that veil? One loose thread there will rub your cheek raw by Heng.","Show me your gear."]
]){
  const n=420+i*5
  record(73,sid(410+i),title,0,{}, {dialogs:[[sid(412+i),1]],inheritsFrom:[[base(2794),0,100]]})
  record(18,sid(412+i),title+' | Trade',0,{...chance,'score bonus':40,monologue:false,locked:false,
    'one at a time':false,'for enemies':false,tag:'Fremen'}, {lines:[[sid(n)]]})
  line(n,0,intro,[n+1,n+2,n+3])
  line(n+1,1,choice,[],{effects:[['183-gamedata.quack'],[base(3153)]]})
  line(n+2,1,"Who runs this place?",[n+4])
  line(n+3,1,"Maybe later.")
  line(n+4,0,"The Fedaykin hold the tower. Sahra keeps the water ledger. If you want your name in it, ask her yourself.")
}
const proofs=targets.map((_,i)=>40+i)
line(10,0,"A traveller may drink once at our expense. For a second cup I need a name to enter in the ledger. What brings you to Sietch Tabr?",[11,...proofs,18])
line(11,1,"A place among the Fremen.",[12])
line(12,0,"They hanged my brother in Sho-Battai for stealing a skin of water. Lord Nagata had the steps of the gallows washed down afterwards.",[13])
line(13,0,"Kill Nagata or one of the other five nobles who tax our wells. One death is enough. Come back here when it's done.",[14,17,18])
line(14,1,"Give me their names. Where do I find them?",[15])
line(15,0,"Nagata in Sho-Battai, Inaba in Stoat, Ohta in Heft. Sanda in Bark, Yoshinaga in Heng, Tsugi in Brink.",[16])
line(16,0,"A prisoner can buy his freedom. I want a funeral. Our people will know whose hand was in it. And the Empire will know whose side you took.",[17,18])
line(17,1,"I'll come back when one of the six is dead.",[19])
line(18,1,"Time I was on my way.")
line(19,0,"There's a line in the ledger below my brother's name. I've kept it blank for a long time.")
for(const [i,[world,,name,town]] of targets.entries()) {
  line(40+i,1,"They're burying "+name+" in "+town+". My people saw to it.",[20],{'world state':[[dlg(world),1]]})
}
line(20,0,"Word travels faster than you do. Set your flask beside mine. When yours runs dry, what will you do with my water?",[21,22])
line(21,1,"Save half for your return. [Swear the oath. United Cities relations fall to -100.]",[23])
line(22,1,"I need time to think.",[24])
line(23,0,"Then drink. From this day on, there's a place for your people in the sietch. The Fremen will stand with you.",[],{
  'change relations':[[faction,100]],locks:[[sid(3)]]
})
line(24,0,"The desert can wait. So can I.")
line(30,0,"One mouthful left in my flask. I saved it for you.",[31,32])
line(31,1,"What if I run into a Fremen patrol?",[33])
line(32,1,"Drink it. Mine's full.")
line(33,0,"Show your face and ask the leader for a day's escort. Leave any Skeletons well clear of us. The oath gives no shelter to a thinking machine.")


record(73,sid(438),'Jamis',0,{}, {dialogs:[[sid(439),1]]})
record(18,sid(439),'Jamis | A measure short',0,{...chance,'score bonus':50,monologue:false,locked:false,
  'one at a time':false,'for enemies':false,tag:'Fremen'}, {'is character':[[sid(437),1]],lines:[[sid(440)]]})
line(440,0,"You keep looking at my boots. A trader in Stoat offered six hundred cats for the pair. I asked what she'd give me for the limp.",[441,470,442,443])
line(441,1,"I need a guide. How far can you walk on that leg?",[444])
line(470,1,"Who stitched the left one? That's bowstring.",[471])
line(471,0,"A good eye. I cut it from my captain's bow. He was a long way off by then.",[441,472,443])
line(472,1,"He left you behind?",[444])
line(442,1,"Keep the limp. I'll take the boots off you.",[450])
line(443,1,"I'll leave you to your drink.")
line(444,0,"Five of us came out of Bast. A bolt had gone through my calf. At dawn the captain counted four measures of water and put my life to a vote.",[445,446,473,443])
line(445,1,"How far was the next well?",[447])
line(446,1,"Did you get a vote?",[448])
line(473,1,"Four measures, four walkers. He had his answer.",[474])
line(448,0,"I did. Two hands went up for leaving me. Two for staying. Then they all looked at me. What would you have wanted to know?",[445,475,476,443])
line(475,1,"Who voted to leave you? I'd remember those faces.",[477])
line(476,1,"A man who has to be carried has no vote.",[474])
line(474,0,"He said much the same thing. Tell me, if I open your thigh here, whose water will you be drinking?",[478,479,480])
line(478,1,"Mine. You can try to take it.",[450])
line(479,1,"Yours, if you'll spare it. I spoke too quickly.",[447])
line(480,1,"You'd be doing me a kindness. I'd have a reason to kill you.",[450])
line(477,0,"One was my brother. He had two children in the sietch. Now tell me what good his name has done you.",[445,481,443])
line(481,1,"Blood for blood. Give me his name and I'll settle it.",[450])
line(447,0,"Half a day's walk. At noon a length of iron there gets hot enough to take the skin off your hand. We had a canvas, two poles and a pack of stolen copper.",[482,483,484,443])
line(482,1,"Make a litter. Leave the copper and start while it's still cool.",[485])
line(483,1,"Pitch the canvas. Send two to the well with the empty skins.",[486])
line(484,1,"Give me your share. I'll sell the copper and send a man back for you.",[487])
line(485,0,"We tried. The poles took my weight. The men carrying them drank twice their share before the first ridge. What would you change?",[483,484,488,443])
line(488,1,"I'd cut the weight. You can crawl the rest.",[450])
line(487,0,"The captain came back with that offer. He wanted my mark on a bill of sale. Can you guess what he meant to sell?",[489,490,443])
line(489,1,"You. A slaver would have brought his own water.",[491])
line(490,1,"A lame man still fetches a price. I'd have taken it.",[450])
line(491,0,"Yes. So I cut his bowstring. Think again. How do you get water to three men who stay behind?",[483,488,443])
line(486,0,"That's what my brother did. He left me his measure and took the captain with him. My brother came back alone. At the gate the water keeper counted his skins and waved him in.",[492,493,494,443])
line(492,1,"Then I won't ask either. How many skins did he bring back?",[495])
line(493,1,"A dead captain leaves a vacancy. Was that your brother's price?",[496])
line(494,1,"In my company a man answers for a missing companion. Even your brother.",[497])
line(496,0,"My brother died hauling water the following winter. He never commanded anyone. Say what you mean, stranger.",[498,499,443])
line(498,1,"I mean he killed for rank and failed even at that.",[450])
line(499,1,"I judged a man I never knew. Tell me what he brought back.",[495])
line(497,0,"Good. I asked him myself, outside the sietch. The captain had gone south with the copper. My brother carried four full skins back alone. A captain ought to ask that question.",[449,443])
line(495,0,"Four. One for each of us. He carried them all the way back on a piece of bowstring. I've been looking for someone who counts the people under the canvas.",[449,443])
line(449,1,"Take first watch with me, Jamis. [Recruit Jamis for free]",[451])
line(450,0,"Put down your cup. The house has few enough of them.",[],{effects:[['5325-gamedata.base'],['16707-Dialogue.mod']],locks:[[sid(439)]]})
line(451,0,"I'll take the east side. When the sand cools, this leg tells me where the wind will turn.",[],{effects:[['13799-Escapes.mod']],locks:[[sid(439)]]})
// The contract uses the base-game bodyguard and follow goals for the entire cell.
const guard=[[base(5091),0,24],[base(5092),0,24],[base(2825),0,24],[base(1360),0,24],[base(197),0,24]]
record(72,sid(460),'Fremen | Desert escort',0,{'clears existing jobs':false,'signal func':12,'unloaded func':6},
  {'Leader AI Goals':guard,'Squad AI Goals':guard})
record(73,base(3774),'sand ninja bandit',1,{}, {dialogs:[[sid(461),1,100]]})
record(18,sid(461),'Fremen | Walk together',0,{...chance,'score bonus':55,monologue:false,locked:false,
  'one at a time':false,'for enemies':false,tag:'Fremen'}, {'world state':[[alliance,1]],lines:[[sid(462)]]})
line(462,0,"The caravans took the ridge. Longer by half a day. Look down there and you'll see why.",[463,464,465])
line(463,1,"Walk with us. We could use another pair of eyes. [Free escort, 24 hours]",[466],{'AI contract':[[sid(460),24]]})
line(464,1,"What am I looking for?",[467])
line(465,1,"We'll take the ridge alone. Safe passage.")
line(466,0,"You lead. We'll keep the flanks clear for one day. After that we turn for home.")
line(467,0,"Those little fans of sand, opening and closing. A skimmer breathes through them. Count the fans before you count your men.",[463,465])
// Separate models and manufacturers keep the three meshes and finish in sync.
for(const [i,[level,grade,maker]] of require('./grades.json').entries()) {
  const file='.\\mods\\Fremen\\crys\\g'+String(i).padStart(2,'0')
  for(const suffix of ['.dds','_bare.mesh','_sheathed.mesh','_sheath.mesh'])
    assert(fs.existsSync(path.join(__dirname,'Fremen','crys',path.win32.basename(file)+suffix)))
  // Wakizashi has 0.90 cut, 1.20 bleed, -0.30 penetration, +2 attack and -2 defence.
  const cut=(945+5*i)/1000,bleed=(1210+5*i)/1000,penalty=(-280+5*i)/1000
  record(2,sid(100+i),'Crysknife',0,{
    'nitoryu dual wield':1,'animal damage mult':1,'armour penetration':penalty,'attack mod':level>=70?4:3,'auto icon image':true,
    'bare sword':file+'_bare.mesh','bleed mult':bleed,'blunt damage multiplier':0,'can block':true,
    'cut damage multiplier':cut,'defence mod':level>=50?-1:-2,
    description:"A pale, single-edged knife carried by the Fremen. The crossing lines at the heel mark two paths to the same well.",
    'ground mesh':'','has collision':true,'human damage mult':1.1,icon:'',
    'icon offset H':-3.30,'icon offset V':0,'icon zoom':.51,'indoors mod':level>=40?5:4,
    'inventory footprint height':1,'inventory footprint width':6,length:18,material:0,'material cost':4,
    mesh:file+'_sheathed.mesh','min cut damage mult':2.1,'overall scale':.95,
    'physics file':'.\\data\\items\\weapons\\phs\\katana04.xml','pierce damage multiplier':0,
    'robot damage mult':.6,'scale length':1,'scale thickness':1,'scale width':1,
    sheath:file+'_sheath.mesh','skill category':0,'skill category animation override':21,
    slot:0,value:550,'weight kg':1,'weight mult':1
  })
  record(50,sid(200+i),grade,0,{
    'attack mod':0,'craft list fixed':false,'defence mod':0,description:'',
    'metalness map':'','normal map':'.\\mods\\Fremen\\crys\\tooth_n.dds','overall scale':1,
    'scale length':1,'scale thickness':1,'scale width':1,'specular mult':1,'texture map':file+'.dds'
  })
  const cat=maker==='Catun Scrapmaster',old=maker==='Ancient'
  record(51,sid(300+i),maker,0,{
    'blunt damage mod':cat?1.2:1,'min cut damage':1,'weight mod':cat?1.2:old?.7:1,
    'cut damage mod':old?.9:level>=70?1.1:1,
    'price mod':level<15?.3:old?.8:level<70?1.2:level<100?1.4:2,
    'company description':level===100?"A single maker's mark survives under the collar. Cross.":"The Fremen judge a blade by how well it holds an edge after a season in the sand."
  },{'weapon models':[[sid(200+i),level,100,0]],'weapon types':[[sid(100+i),100,0,0]]})
}
function encode(rows,zone=false) {
  const parts=[]
  const int=x=>{const b=Buffer.alloc(4);b.writeInt32LE(x);parts.push(b)}
  const str=s=>{const b=Buffer.from(s);int(b.length);parts.push(b)}
  const float=x=>{const b=Buffer.alloc(4);b.writeFloatLE(x);parts.push(b)}
  const floats=new Set(['construction progress','construction progress0','world Y pos','0construction mats','1construction mats','buy mult','vendors refresh time','no-foliage range','icon offset yaw','chance permanent','chance temporary','faction importance','animal damage mult','armour penetration',
    'bleed mult','blunt damage multiplier','cut damage multiplier','human damage mult','icon offset H',
    'icon offset V','icon zoom','min cut damage mult','overall scale','pierce damage multiplier',
    'robot damage mult','scale length','scale thickness','scale width','weight kg','weight mult',
    'specular mult','blunt damage mod','weight mod','cut damage mod','price mod'])
  const files=new Set(['body','bare sword','ground mesh','icon','mesh','physics file','sheath','metalness map','normal map','texture map'])
  if(zone){int(15);int(zone==='body'?1:4)}else{
  int(16);int(1);str('Sietch Tabr');str("The Price of Water. Speak to Sahra at Sietch Tabr to join the Fremen.")
  str('gamedata.base,Newwworld.mod,Dialogue.mod,rebirth.mod');str('')
  int(500)}int(rows.length)
  for(const {type,id,name,flags,fields,refs,instances=[],num=0} of rows) {
    int(0);int(type);int(num);str(name);str(id);int(flags)
    const groups=Array.from({length:7},()=>[])
    for (const [k,v] of Object.entries(fields)) {
      const ix=zone==='body'?(typeof v==='boolean'?0:typeof v==='string'?5:Array.isArray(v)?3:1):files.has(k)?6:typeof v==='boolean'?0:typeof v==='string'?5:floats.has(k)?1:2
      groups[ix].push([k,v])
    }
    for(const [i,group] of groups.entries()){
      int(group.length)
      for (const [k,v] of group) {
        str(k)
        if(i===0)parts.push(Buffer.from([+v]))
        else if(i===1)float(v)
        else if(i===3)v.forEach(float)
        else if(i>=5)str(v)
        else int(v)
      }
    }
    int(Object.keys(refs).length)
    for(const [key,list] of Object.entries(refs)){
      str(key);int(list.length)
      for(const [to,x=0,y=0,z=0] of list){str(to);int(x);int(y);int(z)}
    }
    int(instances.length)
    for(const obj of instances){
      str(obj.id);str(obj.kind);obj.pos.forEach(float);obj.rot.forEach(float)
      int(1);str(obj.id+'-S23')
    }
  }
  if(zone===true)int(0)
  return Buffer.concat(parts)
}
assert.equal(new Set(records.map(r=>r.id)).size,records.length)
fs.mkdirSync(dest,{recursive:true})
fs.writeFileSync(path.join(dest,'Fremen.mod'),encode(records))
require('./tabr.cjs')(dest,encode)
// Hand-tuned Scorchlander sliders. This preset contains no textures or other game assets.
const face={'sex female':false,Age:37,'Skin Tone':[.195,.172,.158],
  'hair style':'2622-clothes_v2.mod',beard:'2612-clothes_v2.mod',head:'5346-chareditor.mod',
  'idle stance':'idle_stand_guard','Hair Colour':0,'Hair Saturation':4,'Hair Brightness':8,
  Height:102,Frame:94,'Leg length':101,'Shoulder set':84,Posture:35,'Neck width':105,Neck:104,
  'Arm bulk':101,'Legs bulk':99,Shoulders:105,Chest:103,Waist:94,Stomach:89,Hips:98,
  'Head shape':105,'Head size':101,Jaw:105,Chin:102,'Chin width':103,'Chin protrusion':101,
  'Eye spacing':103,'Eye height':94,'Eye shape':97,'Brow height':96,Brow:110,
  'Nose width':112,'Nose depth':102,'Nose tip':107,Cheekbone:107,Lips:109,'Mouth width':102,
  wide_nose:.29,long_nose:.07,wide_cheekbones:.11,low_brow:.13,narrow_eyes:.13,
  shallow_eyes:-.09,wide_mouth:.08,big_mouth:.09,high_eyes:-.04,tiltdown_brow:.05}
fs.writeFileSync(path.join(dest,'Jamis.bod2'),encode([{type:66,id:'1--INGAME',name:'0',num:1,flags:0,
  fields:face,refs:{race:[['18019-gamedata.base']]}}],'body'))
if(process.argv.includes('--test')){
  fs.mkdirSync('.test',{recursive:true})
  fs.writeFileSync('.test/manifest.json',JSON.stringify({records,targets}))
  // Test fixture only.
  fs.mkdirSync('.test/Scenario',{recursive:true})
  const [world,npc]=targets[0]
  fs.writeFileSync('.test/Scenario/Scenario.mod',encode([{
    type:110,id:dlg(world),name:'Lord Nagata is dead',flags:1,
    fields:{'player involvement':false},refs:{'NPC is':[[dlg(npc),1]]}
  }]))
}
console.log(records.length+' records')
