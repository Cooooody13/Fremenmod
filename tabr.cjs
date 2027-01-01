'use strict'
const fs=require('node:fs'),path=require('node:path')
module.exports=function(dest,encode){
  const dir=path.join(dest,'leveldata'),states=[],instances=[]
  fs.mkdirSync(dir,{recursive:true})
  function house(n,kind,pos,ground,tiltX,tiltZ,name,inside,sign,materials){
    const id=n+'-Fremen-INGAME',squad=(401+n)+'-Fremen.mod',owner='1085-gamedata.base'
    const a=tiltX/2,b=tiltZ/2
    const rot=[Math.cos(a)*Math.cos(b),Math.sin(a)*Math.cos(b),Math.sin(a)*Math.sin(b),Math.cos(a)*Math.sin(b)]
    instances.push({id,kind,pos,rot})
    states.push({type:35,num:n+1,name:'0',id:id+'-S23',flags:0,refs:{},fields:{
      'is public day':true,'is public night':n===1,'is complete':true,locked0:false,broken0:false,'wants lock0':false,
      'is public day0':true,'is public night0':n===1,'is complete0':true,'is inside building':false,destroyed:false,
      'construction progress':materials,'construction progress0':16,'world Y pos':ground+pos[1],
      '0construction mats':materials===40?20:16,'1construction mats':materials===40?20:0,
      version:270,flags:0,state0:0,'lock lvl0':n===1?0:35,gatecode0:-1,floornum:0,
      'squad template':squad,'residents template':squad,'exterior layout name':sign,'interior layout name':inside,
      'owner faction ID':owner,'owner faction ID0':owner,name
    }})
  }
  // World axes in Kenshi units. Relative height places the ramp and steps on the hillside.
  house(1,'727-gamedata.base',[15148,-139,-58400],1176,.02,.05,'The Last Drop','Bar','Bar Sign',40)
  house(2,'3384-TwoStorey.mod',[15335,13,-58645],1234,.073,.085,'Sietch Outfitters','General Shop','Cloth Sign',16)
  // Overlay the existing tower's state only. The original instance, transform and ownership stay intact.
  states.push({type:35,num:5,name:'0',id:'2-Dialogue-INGAME-S23',flags:1,refs:{},
    fields:{'interior layout name':'Thieves','residents template':'96160-Dialogue.mod','squad template':'96160-Dialogue.mod'}})
  const list={type:30,num:1,name:'0',id:'0-buildinglist',flags:0,fields:{},refs:{},instances}
  fs.writeFileSync(path.join(dir,'zone.35.19.zone'),encode([...states,list],true))
}
